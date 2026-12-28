using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatch5CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsOutpostBatch5Catalog.PackageCount);
        Assert.Equal(38, ItemsOutpostBatch5Catalog.ExportCount);
        Assert.Equal(25, ItemsOutpostBatch5Catalog.CompleteExportCount);
        Assert.Equal(13, ItemsOutpostBatch5Catalog.UndecodedExportCount);

        Assert.Equal(6, ItemsOutpostBatch5Catalog.PersistenceEntries.Count);
        Assert.Equal(6, ItemsOutpostBatch5Catalog.FurnitureEntries.Count);
        Assert.Equal(13, ItemsOutpostBatch5Catalog.UiMetadataEntries.Count);
        Assert.Equal(13, ItemsOutpostBatch5Catalog.UndecodedExports.Count);

        int completeCount = ItemsOutpostBatch5Catalog.PersistenceEntries.Count
            + ItemsOutpostBatch5Catalog.FurnitureEntries.Count
            + ItemsOutpostBatch5Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsOutpostBatch5Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsOutpostBatch5Catalog.ExportCount,
            completeCount + ItemsOutpostBatch5Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimIds()
    {
        ItemsOutpostBatch5PersistenceEntry debris01 = ItemsOutpostBatch5Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_DebrisDraped_01");
        Assert.Equal("Online.Item.OutpostFurniture.DebrisDraped_01", debris01.IdentifierTagName);
        Assert.Equal(-980443450, debris01.AssetId);

        ItemsOutpostBatch5PersistenceEntry debris04 = ItemsOutpostBatch5Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_DebrisDraped_04");
        Assert.Equal("Online.Item.OutpostFurniture.DebrisDraped_04", debris04.IdentifierTagName);
        Assert.Equal(2022667991, debris04.AssetId);
    }

    [Fact]
    public void FurnitureEntriesPreserveDecodedFieldsAndNullAbsentValues()
    {
        Assert.All(ItemsOutpostBatch5Catalog.FurnitureEntries, entry =>
        {
            Assert.Equal(1, entry.ItemType);
            Assert.NotNull(entry.ActorClassPath);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Contains("Outpost.Furniture.Junk", entry.Tags);
            Assert.Contains("Online.Release.2.0", entry.Tags);
        });

        ItemsOutpostBatch5FurnitureEntry debris03 = ItemsOutpostBatch5Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_DebrisDraped_03");
        Assert.Null(debris03.AutomaticallyCalculateSizeTags);
        Assert.Equal(5, ItemsOutpostBatch5Catalog.FurnitureEntries.Count(e => e.AutomaticallyCalculateSizeTags == false));
    }

    [Fact]
    public void UiMetadataEntriesPreserveQualityLevelsAndNullDebrisRatings()
    {
        Assert.All(ItemsOutpostBatch5Catalog.UiMetadataEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.DisplayName);
            Assert.Null(entry.DisplayName.Source);
        });

        ItemsOutpostBatch5UiMetadataEntry resTable03 = ItemsOutpostBatch5Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Outpost_Furniture_Res_Table_03_A");
        Assert.Equal(3, resTable03.QualityLevel);

        Assert.Equal(7, ItemsOutpostBatch5Catalog.UiMetadataEntries.Count(e => e.QualityLevel is not null));
        Assert.Equal(6, ItemsOutpostBatch5Catalog.UiMetadataEntries.Count(e => e.QualityLevel is null));
        Assert.All(
            ItemsOutpostBatch5Catalog.UiMetadataEntries.Where(e => e.AssetName.Contains("DebrisDraped", StringComparison.Ordinal)),
            entry =>
            {
                Assert.Null(entry.QualityLevel);
                Assert.Contains("UI.ItemClassification.Category.Furniture.Decoration", entry.DisplayTags);
            });
    }

    [Fact]
    public void UndecodedOuterExportsRemainExplicitlyNull()
    {
        Assert.All(ItemsOutpostBatch5Catalog.UndecodedExports, entry =>
        {
            Assert.Null(entry.Properties);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
        });
    }
}
