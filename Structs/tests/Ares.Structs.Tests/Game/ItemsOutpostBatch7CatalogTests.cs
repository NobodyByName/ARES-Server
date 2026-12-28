using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatch7CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsOutpostBatch7Catalog.PackageCount);
        Assert.Equal(34, ItemsOutpostBatch7Catalog.ExportCount);
        Assert.Equal(25, ItemsOutpostBatch7Catalog.CompleteExportCount);
        Assert.Equal(9, ItemsOutpostBatch7Catalog.UndecodedExportCount);

        Assert.Equal(8, ItemsOutpostBatch7Catalog.PersistenceEntries.Count);
        Assert.Equal(8, ItemsOutpostBatch7Catalog.FurnitureEntries.Count);
        Assert.Equal(9, ItemsOutpostBatch7Catalog.UiMetadataEntries.Count);
        Assert.Equal(9, ItemsOutpostBatch7Catalog.UndecodedExports.Count);

        int completeCount = ItemsOutpostBatch7Catalog.PersistenceEntries.Count
            + ItemsOutpostBatch7Catalog.FurnitureEntries.Count
            + ItemsOutpostBatch7Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsOutpostBatch7Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsOutpostBatch7Catalog.ExportCount,
            completeCount + ItemsOutpostBatch7Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimIds()
    {
        ItemsOutpostBatch7PersistenceEntry bed01 = ItemsOutpostBatch7Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Outpost_Furniture_RaiderDen_Bed_01_Persistence");
        Assert.Equal("Online.Outpost.Furniture.RaiderDen_Bed_01", bed01.IdentifierTagName);
        Assert.Equal(-1004600142, bed01.AssetId);

        ItemsOutpostBatch7PersistenceEntry shelves03 = ItemsOutpostBatch7Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_RaiderDen_Shelves_03");
        Assert.Equal("Online.Item.OutpostFurniture.RaiderDen_Shelves_03", shelves03.IdentifierTagName);
        Assert.Equal(1841777015, shelves03.AssetId);
    }

    [Fact]
    public void FurnitureEntriesPreserveSlotsOverridesAndNullAbsentValues()
    {
        Assert.All(ItemsOutpostBatch7Catalog.FurnitureEntries, entry =>
        {
            Assert.Equal(1, entry.ItemType);
            Assert.NotNull(entry.ActorClassPath);
            Assert.NotNull(entry.SlotAlignment);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Contains("Online.Release.2.0", entry.Tags);
            Assert.All(entry.Slots, slot => Assert.Null(slot.SlotDataAsset));
        });

        Assert.Equal(4, ItemsOutpostBatch7Catalog.FurnitureEntries.Count(e => e.AutomaticallyCalculateSizeTags == false));
        Assert.Equal(4, ItemsOutpostBatch7Catalog.FurnitureEntries.Count(e => e.AutomaticallyCalculateSizeTags is null));

        ItemsOutpostBatch7FurnitureEntry bed01 = ItemsOutpostBatch7Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_Outpost_Furniture_RaiderDen_Bed_01");
        Assert.NotNull(bed01.OverrideSlotCameraTransform);
        Assert.Empty(bed01.Slots);

        ItemsOutpostBatch7FurnitureEntry bed02 = ItemsOutpostBatch7Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_Outpost_Furniture_RaiderDen_Bed_02");
        Assert.Null(bed02.OverrideSlotCameraTransformFlag);
        Assert.Null(bed02.OverrideSlotCameraTransform);

        ItemsOutpostBatch7FurnitureEntry shelves01 = ItemsOutpostBatch7Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_RaiderDen_Shelves_01");
        Assert.Equal(2, shelves01.Slots.Count);
        Assert.NotNull(shelves01.OffsetTransform);
        Assert.NotNull(shelves01.OverrideSlotCameraTransform);

        ItemsOutpostBatch7FurnitureEntry shelves02 = ItemsOutpostBatch7Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_RaiderDen_Shelves_02");
        Assert.Equal(3, shelves02.Slots.Count);

        ItemsOutpostBatch7FurnitureEntry shelves03 = ItemsOutpostBatch7Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_RaiderDen_Shelves_03");
        Assert.Equal(6, shelves03.Slots.Count);

        ItemsOutpostBatch7FurnitureEntry shelves04 = ItemsOutpostBatch7Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_RaiderDen_Shelves_04");
        Assert.Equal(7, shelves04.Slots.Count);
    }

    [Fact]
    public void UiMetadataEntriesPreserveQualityLevelsAndEmptySourcesAsNull()
    {
        Assert.All(ItemsOutpostBatch7Catalog.UiMetadataEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.DisplayName);
            Assert.Null(entry.DisplayName.Source);
            Assert.NotNull(entry.IconPath);
        });

        ItemsOutpostBatch7UiMetadataEntry winterTable = ItemsOutpostBatch7Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_OutpostFurniture_ProjectWinter_Table_01_A");
        Assert.Equal(2, winterTable.QualityLevel);
        Assert.Contains("UI.ItemClassification.Category.Furniture.Tables", winterTable.DisplayTags);

        Assert.Equal(4, ItemsOutpostBatch7Catalog.UiMetadataEntries.Count(e => e.DisplayTags.Contains("UI.ItemClassification.Category.Furniture.Beds")));
        Assert.Equal(4, ItemsOutpostBatch7Catalog.UiMetadataEntries.Count(e => e.DisplayTags.Contains("UI.ItemClassification.Category.Furniture.Storage")));
    }

    [Fact]
    public void UndecodedOuterExportsRemainExplicitlyNull()
    {
        Assert.All(ItemsOutpostBatch7Catalog.UndecodedExports, entry =>
        {
            Assert.Null(entry.Properties);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
        });
    }
}
