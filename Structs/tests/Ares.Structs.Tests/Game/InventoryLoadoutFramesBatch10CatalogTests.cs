using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="InventoryLoadoutFramesBatch10Catalog"/>.
/// </summary>
public sealed class InventoryLoadoutFramesBatch10CatalogTests
{
    [Fact]
    public void PersistenceEntries_ContainsTwelveEntriesWithVerbatimAssetIds()
    {
        ImmutableArray<InventoryLoadoutFramesBatch10PersistenceEntry> entries = InventoryLoadoutFramesBatch10Catalog.PersistenceEntries;

        Assert.Equal(12, entries.Length);
        Assert.Equal(12, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(1129923159, entries.Single(e => e.Name == "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Belt").AssetId);
        Assert.Equal(-119273512, entries.Single(e => e.Name == "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Gadget").AssetId);
        Assert.Equal(1968366773, entries.Single(e => e.Name == "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Melee").AssetId);
        Assert.Equal(-1356651917, entries.Single(e => e.Name == "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_SafePocket").AssetId);
        Assert.Equal(-1129262472, entries.Single(e => e.Name == "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Weapon1").AssetId);
        Assert.Equal(-344103425, entries.Single(e => e.Name == "DA_Persistence_Inventory_LF_Looting_FreeLoadout").AssetId);
        Assert.Equal(-1573505189, entries.Single(e => e.Name == "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerItem_Weapon2").AssetId);
    }

    [Fact]
    public void LoadoutFrameItemEntries_ContainsFreeLoadoutWithSixContainersAndNullImports()
    {
        InventoryLoadoutFramesBatch10LoadoutFrameItemEntry entry = Assert.Single(InventoryLoadoutFramesBatch10Catalog.LoadoutFrameItemEntries);

        Assert.Equal("DA_Inventory_LF_Looting_FreeLoadout", entry.Name);
        Assert.Equal(105, entry.SerialSize);
        Assert.Equal(2, entry.DevelopmentAvailability);
        Assert.Null(entry.PersistenceDataAsset);
        Assert.Equal(new[] { 2, 3, 4, 6, 7, 9 }, entry.Containers.Select(c => c.Type));
        Assert.All(entry.Containers, c => Assert.Null(c.ContainerSlotDataAsset));
        Assert.Equal(5, entry.Tags.Length);
        Assert.Contains("Inventory.Structure.LoadoutFrame.Item", entry.Tags);
        Assert.Contains("Inventory.Structure.LoadoutFrame.Type.Looting_FreeLoadout", entry.Tags);
    }

    [Fact]
    public void ContainerItemAndSlotEntries_PreserveNumSlotsQueriesAndNullImports()
    {
        ImmutableArray<InventoryLoadoutFramesBatch10ContainerItemEntry> items = InventoryLoadoutFramesBatch10Catalog.ContainerItemEntries;
        ImmutableArray<InventoryLoadoutFramesBatch10ContainerSlotEntry> slots = InventoryLoadoutFramesBatch10Catalog.ContainerSlotEntries;

        Assert.Equal(6, items.Length);
        Assert.Equal(6, slots.Length);
        Assert.Equal(14, items.Single(i => i.Name.EndsWith("_Backpack", StringComparison.Ordinal)).NumSlots);
        Assert.Equal(4, items.Single(i => i.Name.EndsWith("_Belt", StringComparison.Ordinal)).NumSlots);
        Assert.All(items.Where(i => !i.Name.EndsWith("_Backpack", StringComparison.Ordinal) && !i.Name.EndsWith("_Belt", StringComparison.Ordinal)), i => Assert.Equal(1, i.NumSlots));
        Assert.All(items, i =>
        {
            Assert.Equal(67, i.SerialSize);
            Assert.Equal(2, i.DevelopmentAvailability);
            Assert.Null(i.ContentSlotAsset);
            Assert.Null(i.PersistenceDataAsset);
        });

        Assert.All(slots, s =>
        {
            Assert.Equal(99, s.SerialSize);
            Assert.Equal(2, s.DevelopmentAvailability);
            Assert.Null(s.DefaultContainer);
            Assert.Null(s.PersistenceDataAsset);
            Assert.Equal(new[] { 0, 1, 2, 2, 0, 1 }, s.AllowedContainersQuery.QueryTokenStream);
            Assert.Equal(2, s.AllowedContainersQuery.TagDictionary.Length);
        });
    }
}
