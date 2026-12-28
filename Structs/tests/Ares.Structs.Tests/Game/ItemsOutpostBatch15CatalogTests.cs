using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatch15CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsOutpostBatch15Catalog.PackageCount);
        Assert.Equal(38, ItemsOutpostBatch15Catalog.ExportCount);
        Assert.Equal(25, ItemsOutpostBatch15Catalog.CompleteExportCount);
        Assert.Equal(13, ItemsOutpostBatch15Catalog.UndecodedExportCount);

        Assert.Equal(12, ItemsOutpostBatch15Catalog.PersistenceEntries.Count);
        Assert.Equal(13, ItemsOutpostBatch15Catalog.UiMetadataEntries.Count);
        Assert.Equal(13, ItemsOutpostBatch15Catalog.UndecodedExports.Count);

        int completeCount = ItemsOutpostBatch15Catalog.PersistenceEntries.Count
            + ItemsOutpostBatch15Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsOutpostBatch15Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsOutpostBatch15Catalog.ExportCount,
            completeCount + ItemsOutpostBatch15Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimTagsAndAssetIds()
    {
        Assert.All(ItemsOutpostBatch15Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Items/Outpost/", entry.PackagePath, StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
        });

        ItemsOutpostBatch15PersistenceEntry first = ItemsOutpostBatch15Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurnitureRecipe_DebrisDraped_01");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.DebrisDraped_01", first.IdentifierTagName);
        Assert.Equal(-342323638, first.AssetId);
    }

    [Fact]
    public void UiMetadataAndUndecodedExportsPreserveNullFieldsAndQualityCounts()
    {
        Assert.Equal(7, ItemsOutpostBatch15Catalog.UiMetadataEntries.Count(e => e.QualityLevel.HasValue));
        Assert.Equal(6, ItemsOutpostBatch15Catalog.UiMetadataEntries.Count(e => !e.QualityLevel.HasValue));

        Assert.All(ItemsOutpostBatch15Catalog.UiMetadataEntries, entry =>
        {
            Assert.Equal("UIGameplayItemMetaDataItem_0", entry.ExportName);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.IconPath);
            Assert.NotNull(entry.BigIconPath);
            Assert.NotNull(entry.ItemName);
            Assert.Null(entry.ItemName.Source);
            Assert.NotEmpty(entry.DisplayTags);
        });

        Assert.All(ItemsOutpostBatch15Catalog.UndecodedExports, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
            Assert.True(entry.SerialSize > 0);
        });
    }
}
