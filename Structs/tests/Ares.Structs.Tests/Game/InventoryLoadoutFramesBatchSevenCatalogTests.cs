using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted loadout frame definitions in batch 7.</summary>
public sealed class InventoryLoadoutFramesBatchSevenCatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(2, InventoryLoadoutFramesBatchSevenCatalog.ContainerItems.Length);
        Assert.Equal(8, InventoryLoadoutFramesBatchSevenCatalog.ContainerSlots.Length);
        Assert.Equal(15, InventoryLoadoutFramesBatchSevenCatalog.PersistenceAssets.Length);

        int total = InventoryLoadoutFramesBatchSevenCatalog.ContainerItems.Length
            + InventoryLoadoutFramesBatchSevenCatalog.ContainerSlots.Length
            + InventoryLoadoutFramesBatchSevenCatalog.PersistenceAssets.Length;
        Assert.Equal(25, total);
    }

    [Fact]
    public void ContainerItemsPreserveSlotCountsAndNullImportRefs()
    {
        (string Name, int Slots)[] expected =
        [
            ("DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Weapon1", 1),
            ("DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Weapon2", 1),
        ];

        Assert.Equal(
            expected,
            InventoryLoadoutFramesBatchSevenCatalog.ContainerItems
                .Select(static x => (x.Name, x.NumSlots))
                .ToArray());

        Assert.All(
            InventoryLoadoutFramesBatchSevenCatalog.ContainerItems,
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
            InventoryLoadoutFramesBatchSevenCatalog.ContainerSlots,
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
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                    slot.AllowedContainersQuery.TagDictionary[0]);
            });

        InventoryLoadoutFramesBatch7ContainerSlotDefinition auxiliary = InventoryLoadoutFramesBatchSevenCatalog.ContainerSlots
            .Single(static x => x.Name == "DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Auxiliary");
        Assert.Equal(
            " ALL( Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking,\n Inventory.Structure.LoadoutFrame.ContainerItem.Auxiliary )",
            auxiliary.AllowedContainersQuery.AutoDescription);
        Assert.Equal(
            7,
            InventoryLoadoutFramesBatchSevenCatalog.ContainerSlots
                .Count(static x => x.AllowedContainersQuery.AutoDescription is null));
    }

    [Fact]
    public void PersistenceAssetsHaveUniqueNamesTagsAndIds()
    {
        Assert.Equal(
            15,
            InventoryLoadoutFramesBatchSevenCatalog.PersistenceAssets
                .Select(static x => x.Name)
                .Distinct(StringComparer.Ordinal)
                .Count());
        Assert.Equal(
            15,
            InventoryLoadoutFramesBatchSevenCatalog.PersistenceAssets
                .Select(static x => x.IdentifierTag)
                .Distinct(StringComparer.Ordinal)
                .Count());
        Assert.Equal(
            15,
            InventoryLoadoutFramesBatchSevenCatalog.PersistenceAssets
                .Select(static x => x.AssetId)
                .Distinct()
                .Count());
    }
}
