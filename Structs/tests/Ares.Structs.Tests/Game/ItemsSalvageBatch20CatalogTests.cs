using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatch20CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsSalvageBatch20Catalog.PackageCount);
        Assert.Equal(37, ItemsSalvageBatch20Catalog.ExportCount);
        Assert.Equal(25, ItemsSalvageBatch20Catalog.CompleteExportCount);
        Assert.Equal(12, ItemsSalvageBatch20Catalog.UndecodedExportCount);

        Assert.Equal(13, ItemsSalvageBatch20Catalog.PersistenceEntries.Count);
        Assert.Equal(12, ItemsSalvageBatch20Catalog.UiMetadataEntries.Count);
        Assert.Equal(12, ItemsSalvageBatch20Catalog.UndecodedExports.Count);

        int completeCount = ItemsSalvageBatch20Catalog.PersistenceEntries.Count
            + ItemsSalvageBatch20Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsSalvageBatch20Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsSalvageBatch20Catalog.ExportCount,
            completeCount + ItemsSalvageBatch20Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.All(ItemsSalvageBatch20Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Items/Salvage/", entry.PackagePath, StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
        });

        ItemsSalvageBatch20PersistenceEntry brokenCompass = ItemsSalvageBatch20Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_Salvage_Quest_BrokenCompass");
        Assert.False(string.IsNullOrWhiteSpace(brokenCompass.IdentifierTagName));

        ItemsSalvageBatch20PersistenceEntry lidar = ItemsSalvageBatch20Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_Salvage_Quest_LiDARScanner");
        Assert.False(string.IsNullOrWhiteSpace(lidar.IdentifierTagName));
    }

    [Fact]
    public void UiMetadataAndUndecodedExportsPreserveNullQualityLevelsAndFields()
    {
        Assert.All(ItemsSalvageBatch20Catalog.UiMetadataEntries, entry =>
        {
            Assert.Equal("UIGameplayItemMetaDataItem_0", entry.ExportName);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Null(entry.QualityLevel);
            Assert.NotNull(entry.ItemName);
            Assert.Null(entry.ItemName.Source);
            Assert.NotNull(entry.Description);
            Assert.Null(entry.Description.Source);
            Assert.NotEmpty(entry.DisplayTags);
            Assert.NotNull(entry.IconPath);
            Assert.NotNull(entry.BigIconPath);
        });

        Assert.All(ItemsSalvageBatch20Catalog.UndecodedExports, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
            Assert.Equal(14, entry.SerialSize);
        });
    }
}
