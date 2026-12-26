using Ares.Common.Game.Inventory;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Tests;

public sealed class InventoryProjectionTests
{
    [Fact]
    public void Client_projection_preserves_owned_item_state_and_selects_carried_items_for_raid()
    {
        OwnedItem stash = new("stash-duck", ItemTechnicalNames.RubberDuck, 3, 0.5, 1, "stash-version", 100);
        OwnedItem carried = new("carried-duck", ItemTechnicalNames.RubberDuck, 2, 0.25, 1, "carried-version", 200) { Slot = 0 };
        PlayerInventory inventory = PlayerInventory.Empty with
        {
            Stash = new PlayerStash(TestCatalog.StashContainer, [stash]),
            Loadout = PlayerInventory.Empty.Loadout with { Backpack = new PlayerItemContainer([carried]) },
        };
        InventorySnapshot snapshot = InventoryProjection.Create(TestCatalog.Real, TestDatabase.UserId, inventory).Snapshot;
        InventoryItem projected = Assert.Single(snapshot.Items, item => item.InstanceId == carried.InstanceId);
        Assert.Equal(TestCatalog.Asset(ItemTechnicalNames.RubberDuck), projected.GameAssetId);
        Assert.Equal(carried.Quantity, projected.Amount);
        Assert.Equal(carried.Durability, projected.Durability);
        Assert.Equal(carried.MaxDurability, projected.MaxDurability);
        Assert.Equal(carried.ETag, projected.ETag);
        Assert.Equal(carried.UpdatedAt, projected.UpdatedAt);
        PlayerLoadout loadout = InventorySnapshots.Loadout(snapshot);
        Assert.Contains(loadout.Items, item => item.InstanceId == carried.InstanceId);
        Assert.DoesNotContain(loadout.Items, item => item.InstanceId == stash.InstanceId);
    }

    [Fact]
    public void Stash_slots_keep_items_ordered_by_type_then_instance_id()
    {
        OwnedItem c = new("id-c", ItemTechnicalNames.RubberDuck, 1, 1, 1, "v1", 10);
        OwnedItem b = new("id-b", ItemTechnicalNames.RubberDuck, 1, 1, 1, "v1", 10);
        OwnedItem a = new("id-a", ItemTechnicalNames.AssortedSeeds, 1, 1, 1, "v1", 10);
        PlayerInventory inventory = PlayerInventory.Empty with { Stash = new PlayerStash(TestCatalog.StashContainer, [c, a, b]) };

        InventorySnapshot snapshot = InventoryProjection.Create(TestCatalog.Real, TestDatabase.UserId, inventory).Snapshot;
        InventoryItem stash = Assert.Single(snapshot.Items, item => item.GameAssetId == TestCatalog.StashContainer);
        Dictionary<string, InventoryItem> byId = snapshot.Items.ToDictionary(item => item.InstanceId, StringComparer.Ordinal);
        string[] placed = [.. stash.Slots.Take(3).Select(slotId => Assert.Single(byId[slotId].Slots))];

        Assert.Equal([a.InstanceId, b.InstanceId, c.InstanceId], placed);
    }

    [Fact]
    public void A_larger_stash_tier_keeps_the_container_and_existing_slot_identities()
    {
        PlayerInventory inventory = PlayerInventory.Empty with { Stash = new PlayerStash(TestCatalog.StashContainer, []) };
        long next = TestStash.Next(TestCatalog.StashContainer);
        InventorySnapshot before = InventoryProjection.Create(TestCatalog.Real, TestDatabase.UserId, inventory).Snapshot;
        InventorySnapshot expanded = InventoryProjection.Create(TestCatalog.Real, TestDatabase.UserId, inventory with { Stash = inventory.Stash with { ContainerAssetId = next } }).Snapshot;
        InventoryItem originalStash = Assert.Single(before.Items, item => item.GameAssetId == TestCatalog.StashContainer);
        InventoryItem expandedStash = Assert.Single(expanded.Items, item => item.GameAssetId == next);
        Assert.Equal(originalStash.InstanceId, expandedStash.InstanceId);
        Assert.Equal(88, expandedStash.Slots.Count);
        Assert.Equal(originalStash.Slots, expandedStash.Slots.Take(originalStash.Slots.Count));
        Assert.True(InventorySnapshots.Same(InventorySnapshots.Loadout(before), InventorySnapshots.Loadout(expanded)));
    }
}
