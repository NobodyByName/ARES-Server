using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatch24CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsSalvageBatch24Catalog.PackageCount);
        Assert.Equal(38, ItemsSalvageBatch24Catalog.ExportCount);
        Assert.Equal(25, ItemsSalvageBatch24Catalog.CompleteExportCount);
        Assert.Equal(13, ItemsSalvageBatch24Catalog.UndecodedExportCount);

        Assert.Equal(12, ItemsSalvageBatch24Catalog.PersistenceEntries.Count);
        Assert.Equal(13, ItemsSalvageBatch24Catalog.UiMetadataEntries.Count);
        Assert.Equal(13, ItemsSalvageBatch24Catalog.UndecodedExports.Count);

        int completeCount = ItemsSalvageBatch24Catalog.PersistenceEntries.Count
            + ItemsSalvageBatch24Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsSalvageBatch24Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsSalvageBatch24Catalog.ExportCount,
            completeCount + ItemsSalvageBatch24Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.All(ItemsSalvageBatch24Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Items/Salvage/", entry.PackagePath, StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
        });

        ItemsSalvageBatch24PersistenceEntry rocketThruster = ItemsSalvageBatch24Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_Salvage_RocketThruster");
        Assert.Equal("Online.Item.Salvage.RocketThruster", rocketThruster.IdentifierTagName);
        Assert.Equal(-1503671306, rocketThruster.AssetId);
    }

    [Fact]
    public void UiMetadataAndUndecodedExportsPreserveNullsAndLocalizationFields()
    {
        Assert.Equal(12, ItemsSalvageBatch24Catalog.UiMetadataEntries.Count(e => e.QualityLevel.HasValue));
        Assert.Equal(1, ItemsSalvageBatch24Catalog.UiMetadataEntries.Count(e => !e.QualityLevel.HasValue));

        Assert.Null(ItemsSalvageBatch24Catalog.UiMetadataEntries.Single(e => e.AssetName == "DA_UIMetaData_Salvage_RuinedAugment").QualityLevel);

        Assert.All(ItemsSalvageBatch24Catalog.UiMetadataEntries, entry =>
        {
            Assert.Equal("UIGameplayItemMetaDataItem_0", entry.ExportName);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.ItemName);
            Assert.Null(entry.ItemName.Source);
            Assert.NotNull(entry.Description);
            Assert.Null(entry.Description.Source);
            Assert.NotEmpty(entry.DisplayTags);
            Assert.NotNull(entry.IconPath);
            Assert.NotNull(entry.BigIconPath);
        });

        Assert.All(ItemsSalvageBatch24Catalog.UndecodedExports, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
            Assert.Equal(14, entry.SerialSize);
        });
    }
}
