using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class InventoryAssetsStashBatchTwoCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(9, InventoryAssetsStashBatchTwoCatalog.StashContainers.Length);
        Assert.Equal(6, InventoryAssetsStashBatchTwoCatalog.BonusStashPersistence.Length);
        Assert.Equal(5, InventoryAssetsStashBatchTwoCatalog.ExpeditionStashPersistence.Length);
        Assert.Equal(5, InventoryAssetsStashBatchTwoCatalog.SecretStashPersistence.Length);

        HashSet<string> allPackages = InventoryAssetsStashBatchTwoCatalog.StashContainers
            .Select(static x => x.DataAssetPackage)
            .Concat(InventoryAssetsStashBatchTwoCatalog.BonusStashPersistence.Select(static x => x.DataAssetPackage))
            .Concat(InventoryAssetsStashBatchTwoCatalog.ExpeditionStashPersistence.Select(static x => x.DataAssetPackage))
            .Concat(InventoryAssetsStashBatchTwoCatalog.SecretStashPersistence.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void ContainerEntriesPreserveUnresolvedNullsTagsAndNumSlots()
    {
        Assert.All(
            InventoryAssetsStashBatchTwoCatalog.StashContainers,
            static item =>
            {
                Assert.Equal(2, item.DevelopmentAvailability);
                Assert.Null(item.ContentSlotAssetPath);
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Equal(
                    ["Item.Flag.Unique", "Inventory.Structure.StashContainer", "Online.Release.Base"],
                    item.Tags);
            });

        Assert.Equal(136, InventoryAssetsStashBatchTwoCatalog.StashContainers[0].NumSlots);
        Assert.Equal(328, InventoryAssetsStashBatchTwoCatalog.StashContainers[^1].NumSlots);
    }

    [Fact]
    public void PersistenceEntriesPreserveExactIdentifiersAndAssetIds()
    {
        Assert.Equal("Online.Item.Inventory.BonusStashContainer.T0", InventoryAssetsStashBatchTwoCatalog.BonusStashPersistence[0].IdentifierTag);
        Assert.Equal(54581186, InventoryAssetsStashBatchTwoCatalog.BonusStashPersistence[0].AssetId);
        Assert.Equal(282172005, InventoryAssetsStashBatchTwoCatalog.BonusStashPersistence[^1].AssetId);

        Assert.Equal("DA_Persistence_ExpeditionStashContainer_T01", InventoryAssetsStashBatchTwoCatalog.ExpeditionStashPersistence[0].Name);
        Assert.Equal("Online.Item.Inventory.ExpeditionStashContainer.T1", InventoryAssetsStashBatchTwoCatalog.ExpeditionStashPersistence[0].IdentifierTag);
        Assert.Equal(-2018598597, InventoryAssetsStashBatchTwoCatalog.ExpeditionStashPersistence[0].AssetId);
        Assert.Equal("Online.Item.Inventory.ExpeditionStashContainer.T5", InventoryAssetsStashBatchTwoCatalog.ExpeditionStashPersistence[^1].IdentifierTag);
        Assert.Equal(678297130, InventoryAssetsStashBatchTwoCatalog.ExpeditionStashPersistence[^1].AssetId);

        Assert.Equal("Online.Item.Inventory.SecretStashContainer.T0", InventoryAssetsStashBatchTwoCatalog.SecretStashPersistence[0].IdentifierTag);
        Assert.Equal(-627920101, InventoryAssetsStashBatchTwoCatalog.SecretStashPersistence[0].AssetId);
        Assert.Equal("Online.Item.Inventory.SecretStashContainer.T10", InventoryAssetsStashBatchTwoCatalog.SecretStashPersistence[2].IdentifierTag);
        Assert.Equal(-515738777, InventoryAssetsStashBatchTwoCatalog.SecretStashPersistence[2].AssetId);
    }
}
