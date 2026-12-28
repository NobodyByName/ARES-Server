using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class InventoryAssetsStashBatchOneCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(6, InventoryAssetsStashBatchOneCatalog.BonusStashContainers.Length);
        Assert.Equal(5, InventoryAssetsStashBatchOneCatalog.ExpeditionStashContainers.Length);
        Assert.Equal(11, InventoryAssetsStashBatchOneCatalog.SecretStashContainers.Length);
        Assert.Equal(3, InventoryAssetsStashBatchOneCatalog.StashContainers.Length);

        HashSet<string> allPackages = InventoryAssetsStashBatchOneCatalog.BonusStashContainers
            .Concat(InventoryAssetsStashBatchOneCatalog.ExpeditionStashContainers)
            .Concat(InventoryAssetsStashBatchOneCatalog.SecretStashContainers)
            .Concat(InventoryAssetsStashBatchOneCatalog.StashContainers)
            .Select(static x => x.DataAssetPackage)
            .ToHashSet();
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void AllEntriesPreserveUnresolvedNullsAndExactNumSlots()
    {
        Assert.All(
            InventoryAssetsStashBatchOneCatalog.BonusStashContainers
                .Concat(InventoryAssetsStashBatchOneCatalog.ExpeditionStashContainers)
                .Concat(InventoryAssetsStashBatchOneCatalog.SecretStashContainers)
                .Concat(InventoryAssetsStashBatchOneCatalog.StashContainers),
            static item =>
            {
                Assert.Equal(2, item.DevelopmentAvailability);
                Assert.Null(item.ContentSlotAssetPath);
                Assert.Null(item.PersistenceDataAssetPath);
            });

        Assert.Null(InventoryAssetsStashBatchOneCatalog.BonusStashT0.NumSlots);
        Assert.Equal(60, InventoryAssetsStashBatchOneCatalog.BonusStashT5.NumSlots);
        Assert.Equal(12, InventoryAssetsStashBatchOneCatalog.ExpeditionStashT01.NumSlots);
        Assert.Equal(60, InventoryAssetsStashBatchOneCatalog.ExpeditionStashT05.NumSlots);

        InventoryAssetsStashBatch1Definition secretT0 = InventoryAssetsStashBatchOneCatalog.SecretStashContainers[0];
        Assert.Equal("DA_Inventory_SecretStashContainer_T0", secretT0.Name);
        Assert.Null(secretT0.NumSlots);

        InventoryAssetsStashBatch1Definition secretT10 = InventoryAssetsStashBatchOneCatalog.SecretStashContainers[2];
        Assert.Equal("DA_Inventory_SecretStashContainer_T10", secretT10.Name);
        Assert.Equal(10, secretT10.NumSlots);

        Assert.Equal(64, InventoryAssetsStashBatchOneCatalog.StashContainers[0].NumSlots);
        Assert.Equal(88, InventoryAssetsStashBatchOneCatalog.StashContainers[1].NumSlots);
        Assert.Equal(112, InventoryAssetsStashBatchOneCatalog.StashContainers[2].NumSlots);
    }

    [Fact]
    public void TagsPreserveExactReleaseTagsAndCookedOrder()
    {
        Assert.Equal(
            ["Item.Flag.Unique", "Online.Release.1.26", "Inventory.Structure.StashContainer.Bonus"],
            InventoryAssetsStashBatchOneCatalog.BonusStashT2.Tags);
        Assert.Contains("Online.Release.1.7", InventoryAssetsStashBatchOneCatalog.ExpeditionStashT01.Tags);
        Assert.Contains("Online.Release.1.26", InventoryAssetsStashBatchOneCatalog.SecretStashContainers[0].Tags);
        Assert.Contains("Online.Release.Base", InventoryAssetsStashBatchOneCatalog.StashContainers[0].Tags);
    }
}
