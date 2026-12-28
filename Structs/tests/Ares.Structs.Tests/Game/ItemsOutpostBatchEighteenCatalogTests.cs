using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatchEighteenCatalogTests
{
    [Fact]
    public void ContainsAllTwentyFivePackagesWithExpectedExportCounts()
    {
        Assert.Equal(13, ItemsOutpostBatchEighteenCatalog.PersistenceEntries.Count);
        Assert.Equal(12, ItemsOutpostBatchEighteenCatalog.UiMetadataEntries.Count);
        Assert.All(
            ItemsOutpostBatchEighteenCatalog.UiMetadataEntries,
            entry =>
            {
                Assert.Null(entry.OuterExportImportRef);
                Assert.Null(entry.PersistenceDataAssetTargetPath);
                Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.OuterExportStatus);
                Assert.Null(entry.ItemName.Source);
            });
    }

    [Fact]
    public void PreservesVerbatimGrometrySpellingAndAssetIds()
    {
        ItemsOutpostBatchEighteenPersistenceEntry y150 =
            ItemsOutpostBatchEighteenCatalog.PersistenceEntries.Single(
                e => e.AssetName == "DA_Persistence_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns_Green_Grometry");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.Res_Sofa_01_Y150_A_Patterns_Green_Grometry", y150.IdentifierTagName);
        Assert.Equal(-1379349900, y150.AssetId);

        ItemsOutpostBatchEighteenPersistenceEntry y300 =
            ItemsOutpostBatchEighteenCatalog.PersistenceEntries.Single(
                e => e.AssetName == "DA_Persistence_OutpostFurnitureRecipe_Res_Sofa_01_Y300_A_Patterns_Green_Grometry");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.Res_Sofa_01_Y300_A_Patterns_Green_Grometry", y300.IdentifierTagName);
        Assert.Equal(1935108407, y300.AssetId);

        ItemsOutpostBatchEighteenUiMetadataEntry y150Ui =
            ItemsOutpostBatchEighteenCatalog.UiMetadataEntries.Single(
                e => e.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns_Green_Grometry");
        Assert.Equal(3, y150Ui.QualityLevel);
        Assert.Equal("ID_OUTPOST_FURNITURE_RECIPE_RES_SOFA_01_Y150_A_PATTERNS_GREEN_GROMETRY", y150Ui.ItemName.Key);
    }

    [Fact]
    public void PreservesQualityLevelsAcrossRecipeCategories()
    {
        ItemsOutpostBatchEighteenUiMetadataEntry sofa3 =
            ItemsOutpostBatchEighteenCatalog.UiMetadataEntries.Single(
                e => e.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_Res_Sofa_03_A");
        Assert.Equal(4, sofa3.QualityLevel);

        ItemsOutpostBatchEighteenUiMetadataEntry table1 =
            ItemsOutpostBatchEighteenCatalog.UiMetadataEntries.Single(
                e => e.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_Res_Table_01_A");
        Assert.Equal(1, table1.QualityLevel);

        ItemsOutpostBatchEighteenUiMetadataEntry table2 =
            ItemsOutpostBatchEighteenCatalog.UiMetadataEntries.Single(
                e => e.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_Res_Table_02_A");
        Assert.Equal(2, table2.QualityLevel);

        ItemsOutpostBatchEighteenUiMetadataEntry cabinet =
            ItemsOutpostBatchEighteenCatalog.UiMetadataEntries.Single(
                e => e.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_Rsr_Cabinet_M_02_X100cm_B");
        Assert.Equal(1, cabinet.QualityLevel);
    }
}
