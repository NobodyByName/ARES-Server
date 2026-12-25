using System.Text.Json;
using Ares.Common.Game.Inventory;
using Ares.Common.Game.Quests;
using Ares.Host.Services;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Tests;

public sealed class QuestTests : IDisposable
{
    private const int FirstFootholdId = 1000001;
    private const int ClearerSkiesId = 1000002;
    private const int ScrapRunId = 1000003;

    private readonly TestDatabase _database = new();
    private readonly InventoryCatalog _catalog;

    public QuestTests()
    {
        _catalog = SyntheticHost.Catalog(Path.Combine(_database.Directory, "content"));
    }

    public void Dispose() => _database.Dispose();

    [Fact]
    public void Auto_accepted_quest_starts_active_and_reconcile_is_stable()
    {
        InventoryStore store = Create();
        DateTimeOffset now = DateTimeOffset.UnixEpoch.AddMinutes(5);

        QuestsResponse listed = store.QuestsResponse();
        Assert.Equal([FirstFootholdId, ClearerSkiesId, ScrapRunId], [.. listed.Quests.Select(quest => quest.GameAssetId)]);
        Assert.Equal(QuestStatuses.Active, listed.Quests.Single(quest => quest.GameAssetId == FirstFootholdId).Status);
        Assert.Equal(QuestStatuses.Available, listed.Quests.Single(quest => quest.GameAssetId == ClearerSkiesId).Status);
        Assert.Equal(QuestStatuses.Available, listed.Quests.Single(quest => quest.GameAssetId == ScrapRunId).Status);

        ReconcileResponse first = store.ReconcileQuests(now);
        ReconcileResponse second = store.ReconcileQuests(now.AddSeconds(30));
        string firstJson = JsonSerializer.Serialize(first, BackendJson.Options);
        string secondJson = JsonSerializer.Serialize(second, BackendJson.Options);
        Assert.Equal(firstJson, secondJson);
        Assert.Single(first.Changeset.Quests.Updated);
        Assert.Equal(FirstFootholdId, first.Changeset.Quests.Updated[0].GameAssetId);
    }

    [Fact]
    public void Quest_state_and_progress_persist_across_reloads()
    {
        DateTimeOffset now = DateTimeOffset.UnixEpoch.AddMinutes(10);
        InventoryStore store = Create();

        ServiceReply accepted = store.AcceptQuest(ScrapRunId, now);
        Assert.Equal(200, accepted.StatusCode);
        Assert.Equal(0, store.RecordQuestEvent(new QuestProgressEvent(QuestObjectiveKinds.CollectItem, 2, TargetItem: ItemTechnicalNames.MetalParts), now));

        InventoryStore reloaded = Create();
        QuestState scrap = reloaded.QuestsResponse().Quests.Single(quest => quest.GameAssetId == ScrapRunId);
        Assert.Equal(QuestStatuses.Active, scrap.Status);
        Assert.Equal(2, Assert.Single(scrap.Objectives).Progress);
        Assert.False(Assert.Single(scrap.Objectives).Completed);
    }

    [Fact]
    public void Prerequisites_gate_acceptance_until_completed()
    {
        DateTimeOffset now = DateTimeOffset.UnixEpoch.AddMinutes(15);
        InventoryStore store = Create();

        ServiceReply blocked = store.AcceptQuest(ClearerSkiesId, now);
        Assert.Equal(400, blocked.StatusCode);
        Assert.Equal("quest_prerequisites_not_met", Assert.IsType<ErrorResponse>(blocked.Body).Error);

        Assert.Equal(1, store.RecordQuestEvent(new QuestProgressEvent(QuestObjectiveKinds.ExtractRaid), now));

        ServiceReply allowed = store.AcceptQuest(ClearerSkiesId, now);
        Assert.Equal(200, allowed.StatusCode);
        Assert.Equal(QuestStatuses.Active, Assert.IsType<QuestActionResponse>(allowed.Body).Quest.Status);

        ServiceReply duplicate = store.AcceptQuest(ClearerSkiesId, now);
        Assert.Equal(409, duplicate.StatusCode);
        Assert.Equal("quest_already_accepted", Assert.IsType<ErrorResponse>(duplicate.Body).Error);
    }

    [Fact]
    public void Claim_grants_rewards_atomically_and_prevents_double_claiming()
    {
        DateTimeOffset now = DateTimeOffset.UnixEpoch.AddMinutes(20);
        InventoryStore store = Create();

        ServiceReply tooEarly = store.ClaimQuest(FirstFootholdId, now);
        Assert.Equal(400, tooEarly.StatusCode);
        Assert.Equal("quest_not_completed", Assert.IsType<ErrorResponse>(tooEarly.Body).Error);

        Assert.Equal(1, store.RecordQuestEvent(new QuestProgressEvent(QuestObjectiveKinds.ExtractRaid), now));

        long xpBefore = store.Inventory.Experience;
        long coinsBefore = CoinAmount(store.Inventory);

        ServiceReply claimed = store.ClaimQuest(FirstFootholdId, now);
        Assert.Equal(200, claimed.StatusCode);
        QuestActionResponse action = Assert.IsType<QuestActionResponse>(claimed.Body);
        Assert.Equal(QuestStatuses.Claimed, action.Quest.Status);
        Assert.Equal(xpBefore + 250, store.Inventory.Experience);
        Assert.Equal(coinsBefore + 500, CoinAmount(store.Inventory));

        ServiceReply doubleClaim = store.ClaimQuest(FirstFootholdId, now.AddSeconds(5));
        Assert.Equal(409, doubleClaim.StatusCode);
        Assert.Equal("quest_already_claimed", Assert.IsType<ErrorResponse>(doubleClaim.Body).Error);
        Assert.Equal(xpBefore + 250, store.Inventory.Experience);
        Assert.Equal(coinsBefore + 500, CoinAmount(store.Inventory));
    }

    [Fact]
    public void Raid_settlement_advances_extract_complete_and_collect_objectives()
    {
        DateTimeOffset now = DateTimeOffset.UnixEpoch.AddMinutes(25);
        InventoryStore store = Create();
        Assert.Equal(200, store.AcceptQuest(ScrapRunId, now).StatusCode);

        string ticket = Guid.NewGuid().ToString("D");
        PlayerLoadout loadout = store.Reserve(ticket);
        long metalAssetId = store.Catalog.Items.AssetIds[ItemTechnicalNames.MetalParts];
        CarriedItem loot = new(
            CarriedPlaces.Backpack,
            0,
            new InventoryItem(Guid.NewGuid().ToString("D"), metalAssetId, 3, [], 1.0, 1.0, string.Empty, "raid-loot", now.ToUnixTimeMilliseconds()));
        RaidResult result = new(ticket, TestDatabase.UserId, loadout.Revision, RaidOutcomes.Extracted, [loot]) { Experience = 100, Seconds = 120 };

        Assert.Equal(RaidSettlement.Saved, store.Settle(result, now));

        QuestsResponse after = store.QuestsResponse();
        QuestState foothold = after.Quests.Single(quest => quest.GameAssetId == FirstFootholdId);
        QuestState scrap = after.Quests.Single(quest => quest.GameAssetId == ScrapRunId);
        Assert.Equal(QuestStatuses.Completed, foothold.Status);
        Assert.Equal(QuestStatuses.Completed, scrap.Status);
        Assert.Equal(3, Assert.Single(scrap.Objectives).Progress);
    }

    private InventoryStore Create()
    {
        InventoryStore store = new(_database.Store, TestDatabase.UserId, _catalog);
        store.InitializeLayout(DateTimeOffset.UnixEpoch);
        return store;
    }

    private static long CoinAmount(PlayerInventory inventory) =>
        inventory.Wallet.Where(item => item.Type == ItemTechnicalNames.Coins).Sum(item => item.Quantity);
}
