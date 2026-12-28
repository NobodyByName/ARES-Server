using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatchSixteenCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(13, ItemsOutpostBatchSixteenCatalog.PersistenceItems.Length);
        Assert.Equal(12, ItemsOutpostBatchSixteenCatalog.UiMetaDataItems.Length);
    }

    [Fact]
    public void OuterErrorsAndUnresolvedReferencesRemainNull()
    {
        Assert.All(ItemsOutpostBatchSixteenCatalog.UiMetaDataItems, item =>
        {
            Assert.Equal(ItemsOutpostBatchSixteenCatalog.UiMetaDataSchemaError, item.OuterSchemaStatus);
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
        ItemsOutpostBatch16PersistenceItem sofa02 = Assert.Single(ItemsOutpostBatchSixteenCatalog.PersistenceItems, static x => x.AssetName == "DA_Persistence_OutpostFurnitureRecipe_Gvt_Sofa_02_A");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.Gvt_Sofa_02_A", sofa02.IdentifierTag);
        Assert.Equal(393222286, sofa02.AssetId);

        ItemsOutpostBatch16UiMetaDataItem consoleUi = Assert.Single(ItemsOutpostBatchSixteenCatalog.UiMetaDataItems, static x => x.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_OfferingsConsole");
        Assert.Equal(5, consoleUi.QualityLevel);
        Assert.Equal("UI.ItemClassification.Category.Recipe.OutpostFurniture", consoleUi.DisplayTags[0]);

        ItemsOutpostBatch16UiMetaDataItem bed04Ui = Assert.Single(ItemsOutpostBatchSixteenCatalog.UiMetaDataItems, static x => x.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_RaiderDen_Bed_04");
        Assert.Equal(4, bed04Ui.QualityLevel);

        ItemsOutpostBatch16PersistenceItem trailing = Assert.Single(ItemsOutpostBatchSixteenCatalog.PersistenceItems, static x => x.AssetName == "DA_Persistence_OutpostFurnitureRecipe_RaiderDen_Shelves_02");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.RaiderDen_Shelves_02", trailing.IdentifierTag);
        Assert.Equal(2088452509, trailing.AssetId);
    }
}
