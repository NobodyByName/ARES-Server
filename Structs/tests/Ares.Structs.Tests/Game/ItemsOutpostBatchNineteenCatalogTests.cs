using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatchNineteenCatalogTests
{
    [Fact]
    public void ContainsAllTwentyFivePackagesWithExpectedExportCounts()
    {
        Assert.Equal(12, ItemsOutpostBatchNineteenCatalog.PersistenceEntries.Count);
        Assert.Equal(13, ItemsOutpostBatchNineteenCatalog.UiMetadataEntries.Count);
        Assert.All(
            ItemsOutpostBatchNineteenCatalog.UiMetadataEntries,
            entry =>
            {
                Assert.Null(entry.OuterExportImportRef);
                Assert.Null(entry.PersistenceDataAssetTargetPath);
                Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.OuterExportStatus);
                Assert.Null(entry.ItemName.Source);
            });
    }

    [Fact]
    public void PreservesCabinetAndCrossBatchUiMetadataValues()
    {
        ItemsOutpostBatchNineteenUiMetadataEntry cab200 =
            ItemsOutpostBatchNineteenCatalog.UiMetadataEntries.Single(
                e => e.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_Rsr_Cabinet_M_02_X200cm_B");
        Assert.Equal(1, cab200.QualityLevel);
        Assert.Equal("ID_OUTPOST_FURNITURE_RECIPE_RSR_CABINET_M_02_X200CM_B", cab200.ItemName.Key);

        ItemsOutpostBatchNineteenPersistenceEntry cabBlue =
            ItemsOutpostBatchNineteenCatalog.PersistenceEntries.Single(
                e => e.AssetName == "DA_Persistence_OutpostFurnitureRecipe_Rsr_Cabinet_S_02_A_Blue");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.Rsr_Cabinet_S_02_A_Blue", cabBlue.IdentifierTagName);
        Assert.Equal(1990928664, cabBlue.AssetId);

        ItemsOutpostBatchNineteenPersistenceEntry sctChair =
            ItemsOutpostBatchNineteenCatalog.PersistenceEntries.Single(
                e => e.AssetName == "DA_Persistence_OutpostFurnitureRecipe_Sct_Chair_01_A");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.Sct_Chair_01_A", sctChair.IdentifierTagName);
        Assert.Equal(-1452719935, sctChair.AssetId);
    }

    [Fact]
    public void PreservesQualityLevelsAcrossRecipeCategories()
    {
        ItemsOutpostBatchNineteenUiMetadataEntry closet =
            ItemsOutpostBatchNineteenCatalog.UiMetadataEntries.Single(
                e => e.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_SM_Res_Closet_01_A");
        Assert.Equal(3, closet.QualityLevel);

        ItemsOutpostBatchNineteenUiMetadataEntry light =
            ItemsOutpostBatchNineteenCatalog.UiMetadataEntries.Single(
                e => e.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_Rsr_CeilingLight_01_A");
        Assert.Equal(2, light.QualityLevel);

        ItemsOutpostBatchNineteenUiMetadataEntry stool =
            ItemsOutpostBatchNineteenCatalog.UiMetadataEntries.Single(
                e => e.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_Rsr_Stool_01_A");
        Assert.Equal(1, stool.QualityLevel);
    }
}
