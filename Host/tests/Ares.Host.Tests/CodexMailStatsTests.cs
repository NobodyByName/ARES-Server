using System.Net;
using System.Text.Json;
using Ares.Common.Game.Inventory;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Backend.Social;

namespace Ares.Host.Tests;

public sealed class CodexMailStatsTests : IAsyncLifetime
{
    private readonly HostHarness _host = HostHarness.Synthetic();

    public ValueTask InitializeAsync() => _host.InitializeAsync();

    public ValueTask DisposeAsync() => _host.DisposeAsync();

    [Fact]
    public async Task Codex_mail_and_player_stats_routes_require_sign_in_and_return_deterministic_skeletons()
    {
        using HttpClient anonymous = _host.Anonymous();
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync(ProgressionPaths.CodexEntries, TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.PostAsync(SocialPaths.InboxMessages, new StringContent("{}"), TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.PostAsync(ProgressionPaths.PlayerStats, new StringContent("{}"), TestContext.Current.CancellationToken)).StatusCode);

        JsonElement codex = await _host.GetJson(ProgressionPaths.CodexEntries);
        Assert.Equal(JsonValueKind.Object, codex.ValueKind);
        Assert.Empty(codex.GetProperty("entries").EnumerateArray());

        using HttpResponseMessage inbox = await _host.Post(SocialPaths.InboxMessages, new { });
        Assert.Equal(HttpStatusCode.OK, inbox.StatusCode);
        Assert.Equal("{}", await inbox.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        using HttpResponseMessage stats = await _host.Post(ProgressionPaths.PlayerStats, new { });
        Assert.Equal(HttpStatusCode.OK, stats.StatusCode);
        Assert.Equal("{}", await stats.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Player_stats_track_raid_outcomes_loot_and_persist_across_reloads()
    {
        DateTimeOffset now = DateTimeOffset.FromUnixTimeSeconds(1_700_000_000);
        using TestDatabase database = new();
        InventoryCatalog catalog = SyntheticHost.Catalog(Path.Combine(database.Directory, "content"));
        InventoryStore store = new(database.Store, TestDatabase.UserId, catalog);
        Assert.Equal(PlayerStats.Empty, store.Inventory.KnownStats);

        string firstTicket = Guid.NewGuid().ToString("D");
        PlayerLoadout firstLoadout = store.Reserve(firstTicket);
        CarriedItem looted = new(CarriedPlaces.Backpack, 0,
            new InventoryItem("looted-duck-1", TestCatalog.Asset(ItemTechnicalNames.RubberDuck), 3, [], OwnedItem.FullDurability, OwnedItem.FullDurability, "", "", 0));
        RaidResult extracted = new(firstTicket, TestDatabase.UserId, firstLoadout.Revision, RaidOutcomes.Extracted, [looted])
        {
            Experience = 250,
            Seconds = 120.5,
        };
        Assert.Equal(RaidSettlement.Saved, store.Settle(extracted, now));
        Assert.Equal(RaidSettlement.NotReserved, store.Settle(extracted, now));

        InventoryStore reloaded = new(database.Store, TestDatabase.UserId, catalog);
        Assert.Equal(new PlayerStats
        {
            RaidsExtracted = 1,
            RaidsLost = 0,
            RaidsReturned = 0,
            SecondsInRaids = 120.5,
            ExperienceEarned = 250,
            ItemsLooted = 1,
            ItemQuantityLooted = 3,
        }, reloaded.Inventory.KnownStats);

        string secondTicket = Guid.NewGuid().ToString("D");
        PlayerLoadout secondLoadout = reloaded.Reserve(secondTicket);
        CarriedItem pocket = new(CarriedPlaces.SafePockets, 0,
            new InventoryItem("pocket-duck-2", TestCatalog.Asset(ItemTechnicalNames.RubberDuck), 2, [], OwnedItem.FullDurability, OwnedItem.FullDurability, "", "", 0));
        RaidResult lost = new(secondTicket, TestDatabase.UserId, secondLoadout.Revision, RaidOutcomes.Lost, [pocket])
        {
            Experience = 50,
            Seconds = 45.0,
        };
        Assert.Equal(RaidSettlement.Saved, reloaded.Settle(lost, now.AddMinutes(5)));

        string thirdTicket = Guid.NewGuid().ToString("D");
        PlayerLoadout thirdLoadout = reloaded.Reserve(thirdTicket);
        RaidResult returned = new(thirdTicket, TestDatabase.UserId, thirdLoadout.Revision, RaidOutcomes.Returned, [])
        {
            Experience = 10,
            Seconds = 15.0,
        };
        Assert.Equal(RaidSettlement.Saved, reloaded.Settle(returned, now.AddMinutes(10)));

        InventoryStore finalReload = new(database.Store, TestDatabase.UserId, catalog);
        Assert.Equal(new PlayerStats
        {
            RaidsExtracted = 1,
            RaidsLost = 1,
            RaidsReturned = 1,
            SecondsInRaids = 180.5,
            ExperienceEarned = 310,
            ItemsLooted = 2,
            ItemQuantityLooted = 5,
        }, finalReload.Inventory.KnownStats);
    }

    [Fact]
    public void Saves_written_without_stats_deserialize_with_empty_defaults()
    {
        const string LegacyJson = """
            {"Revision":1,"Stash":{"ContainerAssetId":0,"Items":[],"BonusContainerAssetId":0},"Loadout":{"Augment":null,"Shield":null,"MainWeapon":null,"SecondaryWeapon":null,"Backpack":{"Items":[]},"QuickUse":{"Items":[]},"SafePockets":{"Items":[]}}}
            """;

        PlayerInventory? deserialized = JsonSerializer.Deserialize<PlayerInventory>(LegacyJson);
        Assert.NotNull(deserialized);
        Assert.Null(deserialized.Stats);
        Assert.Equal(PlayerStats.Empty, deserialized.KnownStats);
    }
}
