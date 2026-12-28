using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted loadout frame definitions in batch 6.</summary>
public sealed class InventoryLoadoutFramesBatchSixCatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Single(InventoryLoadoutFramesBatchSixCatalog.Frames);
        Assert.Equal(6, InventoryLoadoutFramesBatchSixCatalog.ContainerItems.Length);
        Assert.Single(InventoryLoadoutFramesBatchSixCatalog.ContainerSlots);
        Assert.Equal(17, InventoryLoadoutFramesBatchSixCatalog.PersistenceAssets.Length);

        int total = InventoryLoadoutFramesBatchSixCatalog.Frames.Length
            + InventoryLoadoutFramesBatchSixCatalog.ContainerItems.Length
            + InventoryLoadoutFramesBatchSixCatalog.ContainerSlots.Length
            + InventoryLoadoutFramesBatchSixCatalog.PersistenceAssets.Length;
        Assert.Equal(25, total);
    }

    [Fact]
    public void FlankingFrameAndContainerItemsPreserveSlotCountsAndNullImportRefs()
    {
        InventoryLoadoutFramesBatch6FrameDefinition frame = Assert.Single(InventoryLoadoutFramesBatchSixCatalog.Frames);
        Assert.Equal("DA_Inventory_LF_Combat_T3_Flanking", frame.Name);
        Assert.Equal(8, frame.ContainersCount);
        Assert.Equal(8, frame.Containers.Length);
        Assert.All(frame.Containers, Assert.Null);
        Assert.Null(frame.PersistenceDataAssetRef);
        Assert.Null(frame.PersistenceDataAssetPath);
        Assert.Equal(2, frame.DevelopmentAvailability);

        (string Name, int Slots)[] expected =
        [
            ("DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Armor", 1),
            ("DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Auxiliary", 3),
            ("DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Backpack", 20),
            ("DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Belt", 5),
            ("DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Melee", 1),
            ("DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_SafePocket", 2),
        ];

        Assert.Equal(
            expected,
            InventoryLoadoutFramesBatchSixCatalog.ContainerItems
                .Select(static x => (x.Name, x.NumSlots))
                .ToArray());

        Assert.All(
            InventoryLoadoutFramesBatchSixCatalog.ContainerItems,
            static item =>
            {
                Assert.Null(item.ContentSlotAssetRef);
                Assert.Null(item.ContentSlotAssetPath);
                Assert.Null(item.PersistenceDataAssetRef);
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Equal(2, item.DevelopmentAvailability);
            });
    }

    [Fact]
    public void AggressiveWeapon2SlotPreservesAllowedContainersQueryAndNullImportRefs()
    {
        InventoryLoadoutFramesBatch6ContainerSlotDefinition slot = Assert.Single(InventoryLoadoutFramesBatchSixCatalog.ContainerSlots);
        Assert.Equal("DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Weapon2", slot.Name);
        Assert.Null(slot.DefaultContainerRef);
        Assert.Null(slot.DefaultContainerPath);
        Assert.Null(slot.PersistenceDataAssetRef);
        Assert.Null(slot.PersistenceDataAssetPath);
        Assert.Equal(2, slot.DevelopmentAvailability);
        Assert.Equal([0, 1, 2, 2, 0, 1], slot.AllowedContainersQuery.QueryTokenStream.ToArray());
        Assert.Equal(
            [
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2",
            ],
            slot.AllowedContainersQuery.TagDictionary.ToArray());
        Assert.Null(slot.AllowedContainersQuery.AutoDescription);
    }

    [Fact]
    public void PersistenceAssetsHaveUniqueNamesTagsAndIds()
    {
        Assert.Equal(
            17,
            InventoryLoadoutFramesBatchSixCatalog.PersistenceAssets
                .Select(static x => x.Name)
                .Distinct(StringComparer.Ordinal)
                .Count());
        Assert.Equal(
            17,
            InventoryLoadoutFramesBatchSixCatalog.PersistenceAssets
                .Select(static x => x.IdentifierTag)
                .Distinct(StringComparer.Ordinal)
                .Count());
        Assert.Equal(
            17,
            InventoryLoadoutFramesBatchSixCatalog.PersistenceAssets
                .Select(static x => x.AssetId)
                .Distinct()
                .Count());
    }
}
