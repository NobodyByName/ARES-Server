using Ares.Host.Services;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Tests;

/// <summary>Inventories holding what a workshop operation needs, and the operation applied to them, with the default content.</summary>
internal static class WorkshopScenarios
{
    internal static void Prepare(InventoryStore store, IEnumerable<ItemAssetAmount> amounts, PlayerWorkshop workshop, IEnumerable<long> unlocks) =>
        store.Import(Holding(store.Inventory, amounts, workshop, unlocks), store.Inventory.Revision);

    // The inventory after one accepted operation, checked like a saved one.
    internal static PlayerInventory Apply(PlayerInventory inventory, InventoryOperation operation, string what, InventoryCatalog? catalog = null)
    {
        catalog ??= TestCatalog.Real;
        Dictionary<string, InventoryItem> before = InventoryProjection.Create(catalog, TestDatabase.UserId, inventory).Snapshot.Items.ToDictionary(item => item.InstanceId);
        AppliedOperations? applied = new InventoryRules(catalog).Apply(inventory, [operation], before, "after", 1, 0, out string rejection);
        Assert.True(applied is not null, $"{what}: {rejection}");
        return InventoryProjection.Create(catalog, TestDatabase.UserId, applied.Inventory).Inventory;
    }

    // The inventory with exactly the given amounts of items, in the largest stash, and the given workshop and recipe unlocks.
    internal static PlayerInventory Holding(PlayerInventory inventory, IEnumerable<ItemAssetAmount> amounts, PlayerWorkshop workshop, IEnumerable<long> unlocks)
    {
        List<OwnedItem> stash = [];
        List<OwnedItem> wallet = [];
        foreach (IGrouping<long, ItemAssetAmount> amount in amounts.GroupBy(price => price.GameAssetId))
        {
            ItemDescription definition = TestCatalog.Definitions.ByAsset[amount.Key];
            for (long remaining = amount.Sum(price => price.Amount); remaining > 0; remaining -= definition.MaxAmount)
            {
                (TestCatalog.Real.IsCurrency(TestCatalog.Real.TechnicalName(amount.Key)) ? wallet : stash).Add(Owned(amount.Key, Math.Min(remaining, definition.MaxAmount)));
            }
        }

        return inventory with
        {
            Stash = inventory.Stash with { ContainerAssetId = TestCatalog.Content.Stash.Tiers[^1].GameAssetId, Items = stash },
            Wallet = wallet,
            Workshop = workshop,
            Unlocks = [.. TestCatalog.Real.UnlockItems.Union(unlocks)],
        };
    }

    internal static OwnedItem Owned(long asset, long quantity) =>
        new(Guid.NewGuid().ToString("D"), TestCatalog.Real.TechnicalName(asset), quantity, 1.0, 1.0, "test", 0);

    internal static IReadOnlyList<ItemUpgradeDescription> Upgrades(long asset) => TestCatalog.Real.Upgrades(asset);

    internal static IReadOnlyList<ItemAssetAmount> Cost(OfferDescription offer) => ((ItemAmountsOfferCost)offer.Cost).ItemAmounts;

    internal static IReadOnlyList<ItemAssetAmount> Cost(ItemUpgradeDescription upgrade) => ((ItemAmountsOfferCost)upgrade.Cost).ItemAmounts;

    internal static string? Error(ServiceReply reply) => (reply.Body as ErrorResponse)?.Error;
}
