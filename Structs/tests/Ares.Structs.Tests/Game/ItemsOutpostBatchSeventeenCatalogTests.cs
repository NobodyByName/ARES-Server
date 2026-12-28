using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatchSeventeenCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(12, ItemsOutpostBatchSeventeenCatalog.PersistenceItems.Length);
        Assert.Equal(13, ItemsOutpostBatchSeventeenCatalog.UiMetaDataItems.Length);
    }

    [Fact]
    public void OuterErrorsAndUnresolvedReferencesRemainNull()
    {
        Assert.All(ItemsOutpostBatchSeventeenCatalog.UiMetaDataItems, item =>
        {
            Assert.Equal(ItemsOutpostBatchSeventeenCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
            Assert.Null(item.OuterProperties);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.NotNull(item.ItemName);
            Assert.Null(item.ItemName.Source);
            Assert.NotNull(item.IconPath);
            Assert.NotNull(item.BigIconPath);
            Assert.Single(item.DisplayTags);
        });
    }

    [Fact]
    public void KeyVerbatimAssetNamesAndValuesArePreserved()
    {
        ItemsOutpostBatch17UiMetaDataItem shelves02Ui = Assert.Single(ItemsOutpostBatchSeventeenCatalog.UiMetaDataItems, static x => x.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_RaiderDen_Shelves_02");
        Assert.Equal(2, shelves02Ui.QualityLevel);
        Assert.Equal("ID_OUTPOST_FURNITURE_RECIPE_RAIDERDEN_SHELVES_02", shelves02Ui.ItemName?.Key);

        ItemsOutpostBatch17UiMetaDataItem pianoUi = Assert.Single(ItemsOutpostBatchSeventeenCatalog.UiMetaDataItems, static x => x.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_Res_Piano_01_A");
        Assert.Equal(5, pianoUi.QualityLevel);

        ItemsOutpostBatch17PersistenceItem geoPersistence = Assert.Single(ItemsOutpostBatchSeventeenCatalog.PersistenceItems, static x => x.AssetName == "DA_Persistence_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns_Geo");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.Res_Sofa_01_Y150_A_Patterns_Geo", geoPersistence.IdentifierTag);
        Assert.Equal(427544984, geoPersistence.AssetId);

        ItemsOutpostBatch17UiMetaDataItem geoUi = Assert.Single(ItemsOutpostBatchSeventeenCatalog.UiMetaDataItems, static x => x.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_Res_Sofa_01_Y150_A_Patterns_Geo");
        Assert.Equal(3, geoUi.QualityLevel);
    }
}
