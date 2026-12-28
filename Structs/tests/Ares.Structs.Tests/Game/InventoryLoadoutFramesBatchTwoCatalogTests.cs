using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted loadout frame definitions in batch 2.</summary>
public sealed class InventoryLoadoutFramesBatchTwoCatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Single(InventoryLoadoutFramesBatchTwoCatalog.Frames);
        Assert.Equal(6, InventoryLoadoutFramesBatchTwoCatalog.ContainerItems.Length);
        Assert.Equal(6, InventoryLoadoutFramesBatchTwoCatalog.ContainerSlots.Length);
        Assert.Equal(12, InventoryLoadoutFramesBatchTwoCatalog.PersistenceAssets.Length);

        int total = InventoryLoadoutFramesBatchTwoCatalog.Frames.Length
            + InventoryLoadoutFramesBatchTwoCatalog.ContainerItems.Length
            + InventoryLoadoutFramesBatchTwoCatalog.ContainerSlots.Length
            + InventoryLoadoutFramesBatchTwoCatalog.PersistenceAssets.Length;
        Assert.Equal(25, total);
    }

    [Fact]
    public void FrameAndContainerItemsPreserveSlotCountsAndNullImportRefs()
    {
        InventoryLoadoutFramesBatch2FrameDefinition frame = Assert.Single(InventoryLoadoutFramesBatchTwoCatalog.Frames);
        Assert.Equal("DA_Inventory_LF_Combat_FreeLoadout", frame.Name);
        Assert.Equal(6, frame.ContainersCount);
        Assert.Equal(6, frame.Containers.Length);
        Assert.All(frame.Containers, Assert.Null);
        Assert.Null(frame.PersistenceDataAssetRef);
        Assert.Null(frame.PersistenceDataAssetPath);
        Assert.Equal(2, frame.DevelopmentAvailability);

        (string Name, int Slots)[] expected =
        [
            ("DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Armor", 1),
            ("DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Backpack", 12),
            ("DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Belt", 4),
            ("DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Melee", 1),
            ("DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Weapon1", 1),
            ("DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Weapon2", 1),
        ];

        Assert.Equal(
            expected,
            InventoryLoadoutFramesBatchTwoCatalog.ContainerItems
                .Select(static x => (x.Name, x.NumSlots))
                .ToArray());

        Assert.All(
            InventoryLoadoutFramesBatchTwoCatalog.ContainerItems,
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
    public void ContainerSlotsPreserveAllowedContainersQueryAndNullImportRefs()
    {
        int[] expectedStream = [0, 1, 2, 2, 0, 1];

        Assert.All(
            InventoryLoadoutFramesBatchTwoCatalog.ContainerSlots,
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
                    "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                    slot.AllowedContainersQuery.TagDictionary[0]);
            });
    }

    [Fact]
    public void PersistenceAssetsHaveUniqueNamesTagsAndIds()
    {
        Assert.Equal(
            12,
            InventoryLoadoutFramesBatchTwoCatalog.PersistenceAssets
                .Select(static x => x.Name)
                .Distinct(StringComparer.Ordinal)
                .Count());
        Assert.Equal(
            12,
            InventoryLoadoutFramesBatchTwoCatalog.PersistenceAssets
                .Select(static x => x.IdentifierTag)
                .Distinct(StringComparer.Ordinal)
                .Count());
        Assert.Equal(
            12,
            InventoryLoadoutFramesBatchTwoCatalog.PersistenceAssets
                .Select(static x => x.AssetId)
                .Distinct()
                .Count());
    }
}
