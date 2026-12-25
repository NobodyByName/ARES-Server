using Ares.Common.Game.Content;
using Ares.Host.Services;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Tests;

/// <summary>The Bonus stash (the Nomadic Envoys' Stash Expansion) on the real game data and the shipped content.</summary>
public sealed class BonusStashTests : IDisposable
{
    private readonly TestDatabase _database = new();

    private static StashContent Stash => TestCatalog.Content.Stash;

    [Fact]
    public void Every_inventory_has_the_Bonus_stash_slot_holding_its_first_tier()
    {
        InventoryStore store = Create();

        InventoryItem slot = Assert.Single(store.Snapshot.Items, item => item.GameAssetId == Stash.BonusSlotAssetId);
        InventoryItem container = Assert.Single(store.Snapshot.Items, item => item.InstanceId == Assert.Single(slot.Slots));
        Assert.Equal(Stash.FirstBonusContainerAssetId, container.GameAssetId);
        Assert.Equal(Stash.FirstBonusContainerAssetId, store.Inventory.Stash.BonusContainerAssetId);
        ItemDescription served = store.GameData(DateTimeOffset.UnixEpoch).ItemDescriptions.ItemDescriptions.Single(item => item.GameAssetId == container.GameAssetId);
        Assert.Equal(Stash.BonusTiers[0].Upgrade!.Cost, served.Upgrade!.Cost);
        Assert.Empty(served.Upgrade.CostPackage.CostItems);
    }

    [Fact]
    public void An_inventory_without_the_Bonus_stash_gets_it_on_load_and_keeps_its_items()
    {
        InventoryStore store = Create();
        store.Import(store.Inventory with { Stash = store.Inventory.Stash with { BonusContainerAssetId = 0 } }, store.Inventory.Revision);
        IReadOnlyList<OwnedItem> items = store.Inventory.Stash.Items;
        Assert.DoesNotContain(store.Snapshot.Items, item => item.GameAssetId == Stash.BonusSlotAssetId);

        store.InitializeLayout(DateTimeOffset.UnixEpoch);

        Assert.Equal(Stash.FirstBonusContainerAssetId, store.Inventory.Stash.BonusContainerAssetId);
        Assert.Equal(items, store.Inventory.Stash.Items);
    }

    [Fact]
    public void Upgrading_the_Bonus_stash_takes_accepted_items_worth_its_value_and_adds_its_slots_to_the_stash()
    {
        InventoryStore store = Create();
        ItemScrapValueOfferCost cost = (ItemScrapValueOfferCost)Stash.BonusTiers[0].Upgrade!.Cost;
        IReadOnlyList<ItemAmountToConsume> payment = Payment(store, cost);
        InventoryItem container = BonusContainer(store);
        int before = TestCatalog.Real.StashCapacity(store.Inventory.Stash);
        long next = Stash.BonusTiers[1].GameAssetId;

        ServiceReply reply = store.Commit(new InventoryOperationsRequest([new UpgradeItem(container.InstanceId, new UpgradePayment(payment), 0)], ""),
            DateTimeOffset.UnixEpoch);

        Assert.Equal(200, reply.StatusCode);
        Assert.Equal(next, Assert.Single(Assert.IsType<InventoryOperationsResponse>(reply.Body).Changeset.Items.Updated,
            item => item.InstanceId == container.InstanceId).GameAssetId);
        Assert.Equal(next, store.Inventory.Stash.BonusContainerAssetId);
        int added = checked((int)((ItemSlotArray)Stash.BonusTiers[1].SlotConfig!).NumberOfSlots);
        Assert.True(added > 0);
        Assert.Equal(before + added, TestCatalog.Real.StashCapacity(store.Inventory.Stash));
        Assert.Equal(added, BonusContainer(store).Slots.Count);
        Assert.All(payment, paid => Assert.DoesNotContain(store.Inventory.Stash.Items, item => item.InstanceId == paid.ItemInstanceId));
    }

    [Fact]
    public void A_Bonus_stash_upgrade_without_enough_accepted_value_changes_nothing()
    {
        InventoryStore store = Create();
        ItemScrapValueOfferCost cost = (ItemScrapValueOfferCost)Stash.BonusTiers[0].Upgrade!.Cost;
        IReadOnlyList<ItemAmountToConsume> payment = Payment(store, cost);
        string container = BonusContainer(store).InstanceId;
        string duck = store.Inventory.Stash.Items.Single(item => item.Type == ItemTechnicalNames.RubberDuck).InstanceId;
        string saved = _database.InventoryJson;

        (IReadOnlyList<ItemAmountToConsume> Payment, string Error)[] rejected =
        [
            ([.. payment.Skip(1)], "upgrade_cost_not_met"),
            ([], "upgrade_cost_not_met"),
            ([.. payment, new ItemAmountToConsume(duck, 1)], "upgrade_cost_not_met"),
        ];

        Assert.All(rejected, entry =>
        {
            ServiceReply reply = store.Commit(new InventoryOperationsRequest([new UpgradeItem(container, new UpgradePayment(entry.Payment), 0)], ""), DateTimeOffset.UnixEpoch);
            Assert.Equal((400, entry.Error), (reply.StatusCode, Assert.IsType<ErrorResponse>(reply.Body).Error));
        });
        Assert.Equal(saved, _database.InventoryJson);
    }

    [Fact]
    public void Items_fill_the_Bonus_stash_slots_after_the_stash_container_slots()
    {
        InventoryStore store = Create();
        long next = Stash.BonusTiers[1].GameAssetId;
        PlayerInventory upgraded = store.Inventory with { Stash = store.Inventory.Stash with { BonusContainerAssetId = next } };
        store.Import(TestStash.Full(upgraded), store.Inventory.Revision);

        Assert.Equal(TestCatalog.Real.StashCapacity(store.Inventory.Stash), store.Inventory.Stash.Items.Count);
        Assert.NotEmpty(BonusContainer(store).Slots);
        Assert.All(BonusContainer(store).Slots, slot => Assert.Single(store.Snapshot.Items.Single(item => item.InstanceId == slot).Slots));
        Assert.Throws<InvalidDataException>(() => store.Import(TestStash.Full(upgraded) with
        {
            Stash = TestStash.Full(upgraded).Stash with { BonusContainerAssetId = Stash.FirstBonusContainerAssetId },
        }, store.Inventory.Revision));
    }

    [Fact]
    public void The_Bonus_stash_upgrade_values_are_the_operators_and_need_one_per_upgrade()
    {
        StashUpgradePrices prices = new(Stash, StashUpgradePrices.Of(Stash).Coins, [.. Stash.BonusTiers.SkipLast(1).Select((_, index) => 1000L + index)]);
        InventoryCatalog catalog = new(TestCatalog.Data, TestCatalog.Content, prices);

        ItemDescription served = catalog.GameData(DateTimeOffset.UnixEpoch).ItemDescriptions.ItemDescriptions.Single(item => item.GameAssetId == Stash.FirstBonusContainerAssetId);
        Assert.Equal(1000, Assert.IsType<ItemScrapValueOfferCost>(served.Upgrade!.Cost).Value);
        Assert.Throws<ArgumentException>(() => new StashUpgradePrices(Stash, StashUpgradePrices.Of(Stash).Coins, [1]));
        Assert.Throws<ArgumentException>(() => new StashUpgradePrices(Stash, StashUpgradePrices.Of(Stash).Coins, [.. prices.BonusValues.Select(_ => 0L)]));
    }

    private static InventoryItem BonusContainer(InventoryStore store)
    {
        // The store builds a new snapshot at every read, so one is read for both lookups.
        IReadOnlyList<InventoryItem> items = store.Snapshot.Items;
        string containerId = items.Single(item => item.GameAssetId == Stash.BonusSlotAssetId).Slots[0];
        return items.Single(item => item.InstanceId == containerId);
    }

    // Adds stacks of the first accepted item until they are worth the cost's value, and names them all as the payment.
    private static IReadOnlyList<ItemAmountToConsume> Payment(InventoryStore store, ItemScrapValueOfferCost cost)
    {
        long asset = cost.ItemIds.First(id => TestCatalog.Definitions.AssetIds.Values.Contains(id) && TestCatalog.Real.ScrapValue(id, 1.0, 1) > 0);
        string type = TestCatalog.Definitions.AssetIds.Single(pair => pair.Value == asset).Key;
        long unit = TestCatalog.Real.ScrapValue(asset, 1.0, 1);
        long max = TestCatalog.Definitions.ByAsset[asset].Stackable ? TestCatalog.Definitions.ByAsset[asset].MaxAmount : 1;
        HashSet<string> existing = [.. store.Inventory.Stash.Items.Select(item => item.InstanceId)];
        for (long left = (cost.Value + unit - 1) / unit; left > 0; left -= max)
        {
            store.AddItem(type, DateTimeOffset.UnixEpoch, Math.Min(left, max));
        }

        return [.. store.Inventory.Stash.Items.Where(item => !existing.Contains(item.InstanceId)).Select(item => new ItemAmountToConsume(item.InstanceId, item.Quantity))];
    }

    private InventoryStore Create()
    {
        InventoryStore store = new(_database.Store, TestDatabase.UserId, TestCatalog.Real);
        store.InitializeLayout(DateTimeOffset.UnixEpoch);
        return store;
    }

    public void Dispose() => _database.Dispose();
}
