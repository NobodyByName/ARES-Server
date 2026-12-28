using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatchTwoCatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        int totalPackages =
            ItemsOutpostBatchTwoCatalog.FurnitureDefinitions.Length +
            ItemsOutpostBatchTwoCatalog.PersistenceDefinitions.Length +
            ItemsOutpostBatchTwoCatalog.UiMetaDataDefinitions.Length;

        int totalExports = totalPackages + ItemsOutpostBatchTwoCatalog.UiMetaDataDefinitions.Length;

        Assert.Equal(25, totalPackages);
        Assert.Equal(34, totalExports);
        Assert.Equal(7, ItemsOutpostBatchTwoCatalog.FurnitureDefinitions.Length);
        Assert.Equal(9, ItemsOutpostBatchTwoCatalog.PersistenceDefinitions.Length);
        Assert.Equal(9, ItemsOutpostBatchTwoCatalog.UiMetaDataDefinitions.Length);
    }

    [Fact]
    public void VerbatimPersistenceAndUiMetaDataFieldsPreserveExtractedValues()
    {
        Assert.All(ItemsOutpostBatchTwoCatalog.PersistenceDefinitions, static p =>
        {
            Assert.StartsWith("Online.Item.OutpostFurniture.", p.IdentifierTagName, StringComparison.Ordinal);
        });

        ItemsOutpostBatch2PersistenceDefinition lamp = Assert.Single(
            ItemsOutpostBatchTwoCatalog.PersistenceDefinitions,
            static p => p.AssetName == "DA_Persistence_OutpostFurniture_Chambers_Lamp_01_A");
        Assert.Equal(20541809, lamp.AssetId);

        ItemsOutpostBatch2PersistenceDefinition shelf03 = Assert.Single(
            ItemsOutpostBatchTwoCatalog.PersistenceDefinitions,
            static p => p.AssetName == "DA_Persistence_OutpostFurniture_Cmr_Shelf_03_A");
        Assert.Equal(-1167553430, shelf03.AssetId);

        ItemsOutpostBatch2PersistenceDefinition light = Assert.Single(
            ItemsOutpostBatchTwoCatalog.PersistenceDefinitions,
            static p => p.AssetName == "DA_Persistence_OutpostFurniture_ConstructionLight_01_A");
        Assert.Equal(-1560296593, light.AssetId);

        ItemsOutpostBatch2UiMetaDataDefinition chambersShelfUi = Assert.Single(
            ItemsOutpostBatchTwoCatalog.UiMetaDataDefinitions,
            static u => u.OuterAssetName == "DA_UIMetaData_OutpostFurniture_Chambers_Shelf_01_A");
        Assert.Null(chambersShelfUi.QualityLevel);
        Assert.Equal("ID_OUTPOST_FURNITURE_CHAMBERS_SHELF_01_A", chambersShelfUi.DisplayNameKey);

        ItemsOutpostBatch2UiMetaDataDefinition chandelierUi = Assert.Single(
            ItemsOutpostBatchTwoCatalog.UiMetaDataDefinitions,
            static u => u.OuterAssetName == "DA_UIMetaData_OutpostFurniture_Chandelier_01_A");
        Assert.Equal(5, chandelierUi.QualityLevel);

        Assert.All(ItemsOutpostBatchTwoCatalog.UiMetaDataDefinitions, static u =>
        {
            Assert.Null(u.OuterProperties);
            Assert.Null(u.PersistenceDataAssetPath);
            Assert.Null(u.DisplayNameSource);
            Assert.Equal("UIOutpostItemMetaDataItem_0", u.InnerExportName);
        });
    }

    [Fact]
    public void FurnitureDefinitionsPreserveSlotsAndNullRefs()
    {
        Assert.All(ItemsOutpostBatchTwoCatalog.FurnitureDefinitions, static f =>
        {
            Assert.Null(f.PersistenceDataAssetPath);
            Assert.Equal(2, f.DevelopmentAvailability);
            Assert.All(f.Slots, static s => Assert.Null(s.SlotDataAssetPath));
        });

        ItemsOutpostBatch2FurnitureDefinition chambersShelf = Assert.Single(
            ItemsOutpostBatchTwoCatalog.FurnitureDefinitions,
            static f => f.AssetName == "DA_OutpostFurniture_Chambers_Shelf_01_A");
        Assert.Equal(12, chambersShelf.Slots.Length);
        Assert.False(chambersShelf.AutomaticallyCalculateSizeTags);
        Assert.True(chambersShelf.OverrideSlotCameraTransformFlag);
        Assert.NotNull(chambersShelf.OverrideSlotCameraTransform);

        ItemsOutpostBatch2FurnitureDefinition cupboard = Assert.Single(
            ItemsOutpostBatchTwoCatalog.FurnitureDefinitions,
            static f => f.AssetName == "DA_OutpostFurniture_Cmr_CupboardCafe_01_A");
        Assert.Equal(16, cupboard.Slots.Length);

        ItemsOutpostBatch2FurnitureDefinition sofa = Assert.Single(
            ItemsOutpostBatchTwoCatalog.FurnitureDefinitions,
            static f => f.AssetName == "DA_OutpostFurniture_Cmr_Sofa_03_A");
        Assert.Equal(3, sofa.Slots.Length);
        Assert.NotNull(sofa.AnimationOffset);
        Assert.Contains("DA_FrontendAnimation_Outpost_Furniture_SofaNoArmrests_00", sofa.CharacterAnimationsPath, StringComparison.Ordinal);

        ItemsOutpostBatch2FurnitureDefinition lampCeiling = Assert.Single(
            ItemsOutpostBatchTwoCatalog.FurnitureDefinitions,
            static f => f.AssetName == "DA_OutpostFurniture_Cmr_LampCeiling_01_A");
        Assert.Equal(1, lampCeiling.ItemType);
        Assert.Null(lampCeiling.MeshPath);
        Assert.NotNull(lampCeiling.ActorClassPath);
    }
}
