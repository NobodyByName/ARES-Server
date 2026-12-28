using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatch6CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsOutpostBatch6Catalog.PackageCount);
        Assert.Equal(33, ItemsOutpostBatch6Catalog.ExportCount);
        Assert.Equal(25, ItemsOutpostBatch6Catalog.CompleteExportCount);
        Assert.Equal(8, ItemsOutpostBatch6Catalog.UndecodedExportCount);

        Assert.Equal(9, ItemsOutpostBatch6Catalog.PersistenceEntries.Count);
        Assert.Equal(8, ItemsOutpostBatch6Catalog.FurnitureEntries.Count);
        Assert.Equal(8, ItemsOutpostBatch6Catalog.UiMetadataEntries.Count);
        Assert.Equal(8, ItemsOutpostBatch6Catalog.UndecodedExports.Count);

        int completeCount = ItemsOutpostBatch6Catalog.PersistenceEntries.Count
            + ItemsOutpostBatch6Catalog.FurnitureEntries.Count
            + ItemsOutpostBatch6Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsOutpostBatch6Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsOutpostBatch6Catalog.ExportCount,
            completeCount + ItemsOutpostBatch6Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimIds()
    {
        ItemsOutpostBatch6PersistenceEntry floorLamp = ItemsOutpostBatch6Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_FloorLamp_02_A");
        Assert.Equal("Online.Item.OutpostFurniture.FloorLamp_02_A", floorLamp.IdentifierTagName);
        Assert.Equal(1488541747, floorLamp.AssetId);

        ItemsOutpostBatch6PersistenceEntry offerings = ItemsOutpostBatch6Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_OfferingsConsole");
        Assert.Equal("Online.Item.OutpostFurniture.OfferingsConsole", offerings.IdentifierTagName);
        Assert.Equal(150493492, offerings.AssetId);

        ItemsOutpostBatch6PersistenceEntry gvtLamp = ItemsOutpostBatch6Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_Gvt_LampCeiling_01_A");
        Assert.Equal("Online.Item.OutpostFurniture.Gvt_LampCeiling_01_A", gvtLamp.IdentifierTagName);
        Assert.Equal(-1382689142, gvtLamp.AssetId);
    }

    [Fact]
    public void FurnitureEntriesPreserveSlotsTransformsAndNullAbsentValues()
    {
        Assert.All(ItemsOutpostBatch6Catalog.FurnitureEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Contains("Online.Release.2.0", entry.Tags);
            Assert.All(entry.Slots, slot => Assert.Null(slot.SlotDataAsset));
        });

        Assert.Equal(5, ItemsOutpostBatch6Catalog.FurnitureEntries.Count(e => e.AutomaticallyCalculateSizeTags == false));
        Assert.Equal(3, ItemsOutpostBatch6Catalog.FurnitureEntries.Count(e => e.AutomaticallyCalculateSizeTags is null));

        ItemsOutpostBatch6FurnitureEntry sofa01 = ItemsOutpostBatch6Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Gvt_Sofa_01_A");
        Assert.Null(sofa01.ItemType);
        Assert.NotNull(sofa01.MeshPath);
        Assert.Null(sofa01.ActorClassPath);
        Assert.Equal(3, sofa01.Slots.Count);
        Assert.NotNull(sofa01.OffsetTransform);
        Assert.NotNull(sofa01.SlotAlignment);
        Assert.Equal(5, sofa01.RandomYawRange);
        Assert.NotNull(sofa01.AnimationOffset);
        Assert.NotNull(sofa01.CharacterAnimationsPath);

        ItemsOutpostBatch6FurnitureEntry sofa02 = ItemsOutpostBatch6Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Gvt_Sofa_02_A");
        Assert.Equal(1, sofa02.ItemType);
        Assert.NotNull(sofa02.ActorClassPath);
        Assert.Equal(3, sofa02.Slots.Count);

        ItemsOutpostBatch6FurnitureEntry sofa03 = ItemsOutpostBatch6Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Gvt_Sofa_03_A");
        Assert.Equal(4, sofa03.Slots.Count);
        Assert.Equal(15, sofa03.RandomYawRange);
        Assert.Null(sofa03.SlotAlignment);

        ItemsOutpostBatch6FurnitureEntry winterTable = ItemsOutpostBatch6Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_ProjectWinter_Table_01_A");
        Assert.Equal(14, winterTable.Slots.Count);
    }

    [Fact]
    public void UiMetadataEntriesPreserveQualityLevelsAndEmptySourcesAsNull()
    {
        Assert.All(ItemsOutpostBatch6Catalog.UiMetadataEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.DisplayName);
            Assert.Null(entry.DisplayName.Source);
            Assert.NotNull(entry.IconPath);
        });

        ItemsOutpostBatch6UiMetadataEntry offerings = ItemsOutpostBatch6Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_OutpostFurniture_OfferingsConsole");
        Assert.Equal(5, offerings.QualityLevel);
        Assert.Contains("UI.ItemClassification.Category.Furniture.Tables", offerings.DisplayTags);

        ItemsOutpostBatch6UiMetadataEntry floorLamp = ItemsOutpostBatch6Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_OutpostFurniture_FloorLamp_02_A");
        Assert.Equal(4, floorLamp.QualityLevel);
        Assert.Contains("UI.ItemClassification.Category.Furniture.Lighting", floorLamp.DisplayTags);
    }

    [Fact]
    public void UndecodedOuterExportsRemainExplicitlyNull()
    {
        Assert.All(ItemsOutpostBatch6Catalog.UndecodedExports, entry =>
        {
            Assert.Null(entry.Properties);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
        });
    }
}
