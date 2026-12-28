using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatch10CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsOutpostBatch10Catalog.PackageCount);
        Assert.Equal(34, ItemsOutpostBatch10Catalog.ExportCount);
        Assert.Equal(25, ItemsOutpostBatch10Catalog.CompleteExportCount);
        Assert.Equal(9, ItemsOutpostBatch10Catalog.UndecodedExportCount);

        Assert.Equal(8, ItemsOutpostBatch10Catalog.PersistenceEntries.Count);
        Assert.Equal(8, ItemsOutpostBatch10Catalog.FurnitureEntries.Count);
        Assert.Equal(9, ItemsOutpostBatch10Catalog.UiMetadataEntries.Count);
        Assert.Equal(9, ItemsOutpostBatch10Catalog.UndecodedExports.Count);

        int completeCount = ItemsOutpostBatch10Catalog.PersistenceEntries.Count
            + ItemsOutpostBatch10Catalog.FurnitureEntries.Count
            + ItemsOutpostBatch10Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsOutpostBatch10Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsOutpostBatch10Catalog.ExportCount,
            completeCount + ItemsOutpostBatch10Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimTagsAndAssetIds()
    {
        Assert.All(ItemsOutpostBatch10Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Items/Outpost/", entry.PackagePath, StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
        });

        ItemsOutpostBatch10PersistenceEntry cabM02X100A = ItemsOutpostBatch10Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X100cm_A");
        Assert.Equal("Online.Item.OutpostFurniture.SM_Rsr_Cabinet_M_02_X100cm_A", cabM02X100A.IdentifierTagName);
        Assert.Equal(-373735433, cabM02X100A.AssetId);

        ItemsOutpostBatch10PersistenceEntry cabM02X200A = ItemsOutpostBatch10Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A");
        Assert.Equal("Online.Item.OutpostFurniture.SM_Rsr_Cabinet_M_02_X200cm_A", cabM02X200A.IdentifierTagName);
        Assert.Equal(41179326, cabM02X200A.AssetId);

        ItemsOutpostBatch10PersistenceEntry ceilingLight = ItemsOutpostBatch10Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_Rsr_CeilingLight_01_A");
        Assert.Equal("Online.Item.OutpostFurniture.Rsr_CeilingLight_01_A", ceilingLight.IdentifierTagName);
        Assert.Equal(61134851, ceilingLight.AssetId);

        ItemsOutpostBatch10PersistenceEntry stool = ItemsOutpostBatch10Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_Rsr_Stool_01_A");
        Assert.Equal("Online.Item.OutpostFurniture.Rsr_Stool_01_A", stool.IdentifierTagName);
        Assert.Equal(-2121770441, stool.AssetId);
    }

    [Fact]
    public void FurnitureEntriesPreserveSlotsTransformsAndNullAbsentFields()
    {
        Assert.All(ItemsOutpostBatch10Catalog.FurnitureEntries, entry =>
        {
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Contains("Online.Release.2.0", entry.Tags);
            Assert.All(entry.Slots, slot => Assert.Null(slot.SlotDataAsset));
        });

        ItemsOutpostBatch10FurnitureEntry cabS02Blue = ItemsOutpostBatch10Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Rsr_Cabinet_S_02_A_Blue");
        Assert.Null(cabS02Blue.ItemType);
        Assert.Null(cabS02Blue.ActorClassPath);
        Assert.NotNull(cabS02Blue.OffsetTransform);
        Assert.Null(cabS02Blue.OffsetTransform.Rotation);
        Assert.Null(cabS02Blue.OffsetTransform.Scale3D);
        Assert.Equal(new ItemsOutpostBatch10Vector3(48, 0, 0), cabS02Blue.OffsetTransform.Translation);
        Assert.Equal(new ItemsOutpostBatch10Vector3(-0.8, 0, 0), cabS02Blue.SlotAlignment);
        Assert.Equal(5, cabS02Blue.RandomYawRange);
        Assert.Equal(2, cabS02Blue.Slots.Count);

        ItemsOutpostBatch10FurnitureEntry cabM02X200A = ItemsOutpostBatch10Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Rsr_Cabinet_M_02_X200cm_A");
        Assert.Equal(4, cabM02X200A.Slots.Count);
        Assert.Equal(2, cabM02X200A.RandomYawRange);

        ItemsOutpostBatch10FurnitureEntry ceilingLight = ItemsOutpostBatch10Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Rsr_CeilingLight_01_A");
        Assert.Equal(1, ceilingLight.ItemType);
        Assert.Null(ceilingLight.MeshPath);
        Assert.NotNull(ceilingLight.ActorClassPath);
        Assert.EndsWith(".BP_Rsr_CeilingLight_01_A_Outpost_C", ceilingLight.ActorClassPath, StringComparison.Ordinal);
        Assert.Empty(ceilingLight.Slots);

        ItemsOutpostBatch10FurnitureEntry stool = ItemsOutpostBatch10Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Rsr_Stool_01_A");
        Assert.False(stool.AutomaticallyCalculateSizeTags);
        Assert.Null(stool.OffsetTransform);
        Assert.Null(stool.SlotAlignment);
        Assert.Null(stool.RandomYawRange);
        Assert.Empty(stool.Slots);
        Assert.NotNull(stool.MeshPath);
    }

    [Fact]
    public void UiMetadataAndUndecodedExportsPreserveNullFields()
    {
        Assert.All(ItemsOutpostBatch10Catalog.UiMetadataEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.IconPath);
            Assert.NotNull(entry.DisplayName);
            Assert.Equal("StringTableEntry", entry.DisplayName.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", entry.DisplayName.Namespace);
            Assert.False(string.IsNullOrWhiteSpace(entry.DisplayName.Key));
            Assert.Null(entry.DisplayName.Source);
            Assert.NotEmpty(entry.DisplayTags);
            Assert.NotNull(entry.QualityLevel);
        });

        ItemsOutpostBatch10UiMetadataEntry lighting = ItemsOutpostBatch10Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_OutpostFurniture_Rsr_CeilingLight_01_A");
        Assert.Contains("UI.ItemClassification.Category.Furniture.Lighting", lighting.DisplayTags);
        Assert.Equal(2, lighting.QualityLevel);

        ItemsOutpostBatch10UiMetadataEntry seating = ItemsOutpostBatch10Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_OutpostFurniture_Rsr_Stool_01_A");
        Assert.Contains("UI.ItemClassification.Category.Furniture.Seating", seating.DisplayTags);
        Assert.Equal(1, seating.QualityLevel);

        Assert.All(ItemsOutpostBatch10Catalog.UndecodedExports, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
            Assert.True(entry.SerialSize > 0);
        });
    }
}
