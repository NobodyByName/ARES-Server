using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatch17CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsSalvageBatch17Catalog.PackageCount);
        Assert.Equal(37, ItemsSalvageBatch17Catalog.ExportCount);
        Assert.Equal(25, ItemsSalvageBatch17Catalog.CompleteExportCount);
        Assert.Equal(12, ItemsSalvageBatch17Catalog.UndecodedExportCount);

        Assert.Equal(13, ItemsSalvageBatch17Catalog.PersistenceEntries.Count);
        Assert.Equal(12, ItemsSalvageBatch17Catalog.UiMetadataEntries.Count);
        Assert.Equal(12, ItemsSalvageBatch17Catalog.UndecodedExports.Count);

        int completeCount = ItemsSalvageBatch17Catalog.PersistenceEntries.Count
            + ItemsSalvageBatch17Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsSalvageBatch17Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsSalvageBatch17Catalog.ExportCount,
            completeCount + ItemsSalvageBatch17Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.All(ItemsSalvageBatch17Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Items/Salvage/", entry.PackagePath, StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
        });

        ItemsSalvageBatch17PersistenceEntry key2 = ItemsSalvageBatch17Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_Salvage_MountainCompound_Utilitykey2");
        Assert.Equal("Online.Item.Salvage.MountainCompound_Utilitykey2", key2.IdentifierTagName);
        Assert.Equal(189050774, key2.AssetId);

        ItemsSalvageBatch17PersistenceEntry oldBook = ItemsSalvageBatch17Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_Salvage_OldBook");
        Assert.Equal("Online.Item.Salvage.OldBook", oldBook.IdentifierTagName);
        Assert.Equal(1622100049, oldBook.AssetId);
    }

    [Fact]
    public void UiMetadataAndUndecodedExportsPreserveNullFieldsAndCasing()
    {
        Assert.All(ItemsSalvageBatch17Catalog.UiMetadataEntries, entry =>
        {
            Assert.Equal("UIGameplayItemMetaDataItem_0", entry.ExportName);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.ItemName);
            Assert.Null(entry.ItemName.Source);
            Assert.NotNull(entry.Description);
            Assert.Null(entry.Description.Source);
            Assert.NotNull(entry.QualityLevel);
            Assert.NotEmpty(entry.DisplayTags);
            Assert.NotNull(entry.IconPath);
            Assert.NotNull(entry.BigIconPath);
        });

        ItemsSalvageBatch17UiMetadataEntry key2Ui = ItemsSalvageBatch17Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Salvage_MountainCompound_Utilitykey2");
        Assert.Equal(2, key2Ui.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_STELLA_MONTIS_MEDICAL_STORAGE_KEY", key2Ui.ItemName!.Key);
        Assert.Equal("ID_ITEMDESCRIPTIONS_UNLOCKS_A_DOOR_IN_MEDICAL_RESEARCH_IN_STELLA_MONTIS", key2Ui.Description!.Key);

        Assert.All(ItemsSalvageBatch17Catalog.UndecodedExports, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
            Assert.Equal(14, entry.SerialSize);
        });
    }
}
