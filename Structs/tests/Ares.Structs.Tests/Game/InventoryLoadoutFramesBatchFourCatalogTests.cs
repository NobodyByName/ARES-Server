using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted loadout frame definitions in batch 4.</summary>
public sealed class InventoryLoadoutFramesBatchFourCatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Single(InventoryLoadoutFramesBatchFourCatalog.Frames);
        Assert.Equal(8, InventoryLoadoutFramesBatchFourCatalog.ContainerItems.Length);
        Assert.Equal(8, InventoryLoadoutFramesBatchFourCatalog.ContainerSlots.Length);
        Assert.Equal(8, InventoryLoadoutFramesBatchFourCatalog.PersistenceAssets.Length);

        int total = InventoryLoadoutFramesBatchFourCatalog.Frames.Length
            + InventoryLoadoutFramesBatchFourCatalog.ContainerItems.Length
            + InventoryLoadoutFramesBatchFourCatalog.ContainerSlots.Length
            + InventoryLoadoutFramesBatchFourCatalog.PersistenceAssets.Length;
        Assert.Equal(25, total);
    }

    [Fact]
    public void FrameAndContainerItemsPreserveSlotCountsAndNullImportRefs()
    {
        InventoryLoadoutFramesBatch4FrameDefinition frame = Assert.Single(InventoryLoadoutFramesBatchFourCatalog.Frames);
        Assert.Equal("DA_Inventory_LF_Combat_T2", frame.Name);
        Assert.Equal(8, frame.ContainersCount);
        Assert.Equal(8, frame.Containers.Length);
        Assert.All(frame.Containers, Assert.Null);
        Assert.Null(frame.PersistenceDataAssetRef);
        Assert.Null(frame.PersistenceDataAssetPath);
        Assert.Equal(2, frame.DevelopmentAvailability);

        (string Name, int Slots)[] expected =
        [
            ("DA_Inventory_LF_Combat_T2_ContainerItem_Armor", 1),
            ("DA_Inventory_LF_Combat_T2_ContainerItem_Auxiliary", 1),
            ("DA_Inventory_LF_Combat_T2_ContainerItem_Backpack", 18),
            ("DA_Inventory_LF_Combat_T2_ContainerItem_Belt", 4),
            ("DA_Inventory_LF_Combat_T2_ContainerItem_Melee", 1),
            ("DA_Inventory_LF_Combat_T2_ContainerItem_SafePocket", 1),
            ("DA_Inventory_LF_Combat_T2_ContainerItem_Weapon1", 1),
            ("DA_Inventory_LF_Combat_T2_ContainerItem_Weapon2", 1),
        ];

        Assert.Equal(
            expected,
            InventoryLoadoutFramesBatchFourCatalog.ContainerItems
                .Select(static x => (x.Name, x.NumSlots))
                .ToArray());

        Assert.All(
            InventoryLoadoutFramesBatchFourCatalog.ContainerItems,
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
    public void ContainerSlotsPreserveAllowedContainersQueryAndAuxiliaryAutoDescription()
    {
        int[] expectedStream = [0, 1, 2, 2, 0, 1];

        Assert.All(
            InventoryLoadoutFramesBatchFourCatalog.ContainerSlots,
            slot =>
            {
                Assert.Null(slot.DefaultContainerRef);
                Assert.Null(slot.DefaultContainerPath);
                Assert.Null(slot.PersistenceDataAssetRef);
                Assert.Null(slot.PersistenceDataAssetPath);
                Assert.Equal(2, slot.DevelopmentAvailability);
                Assert.Equal(expectedStream, slot.AllowedContainersQuery.QueryTokenStream.ToArray());
                Assert.Equal(2, slot.AllowedContainersQuery.TagDictionary.Length);
                Assert.Equal(
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                    slot.AllowedContainersQuery.TagDictionary[0]);
            });

        InventoryLoadoutFramesBatch4ContainerSlotDefinition auxiliary = InventoryLoadoutFramesBatchFourCatalog.ContainerSlots
            .Single(static x => x.Name == "DA_Inventory_LF_Combat_T2_ContainerSlot_Auxiliary");
        Assert.Equal(
            " ALL( Inventory.Structure.LoadoutFrame.Type.Combat_T2,\n Inventory.Structure.LoadoutFrame.ContainerItem.Auxiliary )",
            auxiliary.AllowedContainersQuery.AutoDescription);
        Assert.Equal(
            7,
            InventoryLoadoutFramesBatchFourCatalog.ContainerSlots
                .Count(static x => x.AllowedContainersQuery.AutoDescription is null));
    }

    [Fact]
    public void PersistenceAssetsHaveUniqueNamesTagsAndIds()
    {
        Assert.Equal(
            8,
            InventoryLoadoutFramesBatchFourCatalog.PersistenceAssets
                .Select(static x => x.Name)
                .Distinct(StringComparer.Ordinal)
                .Count());
        Assert.Equal(
            8,
            InventoryLoadoutFramesBatchFourCatalog.PersistenceAssets
                .Select(static x => x.IdentifierTag)
                .Distinct(StringComparer.Ordinal)
                .Count());
        Assert.Equal(
            8,
            InventoryLoadoutFramesBatchFourCatalog.PersistenceAssets
                .Select(static x => x.AssetId)
                .Distinct()
                .Count());
    }
}
