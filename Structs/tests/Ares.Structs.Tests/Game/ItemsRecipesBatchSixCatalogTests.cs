using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsRecipesBatchSixCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(14, ItemsRecipesBatchSixCatalog.PersistenceEntries.Length);
        Assert.Equal(11, ItemsRecipesBatchSixCatalog.UiMetaDataEntries.Length);

        HashSet<string> allPackages = ItemsRecipesBatchSixCatalog.PersistenceEntries
            .Select(static x => x.DataAssetPackage)
            .Concat(ItemsRecipesBatchSixCatalog.UiMetaDataEntries.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveExactIdentifiersAndAssetIds()
    {
        Assert.Equal("DA_Persistence_Recipe_Recipe_ExtendedBarrel", ItemsRecipesBatchSixCatalog.PersistenceEntries[0].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_ExtendedBarrel", ItemsRecipesBatchSixCatalog.PersistenceEntries[0].IdentifierTag);
        Assert.Equal(1934437826, ItemsRecipesBatchSixCatalog.PersistenceEntries[0].AssetId);

        Assert.Equal("DA_Persistence_Recipe_Recipe_ExtendedShotgunMag_03", ItemsRecipesBatchSixCatalog.PersistenceEntries[8].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_ExtendedShotgunMag_03", ItemsRecipesBatchSixCatalog.PersistenceEntries[8].IdentifierTag);
        Assert.Equal(-2118305709, ItemsRecipesBatchSixCatalog.PersistenceEntries[8].AssetId);

        Assert.Equal("DA_Persistence_Recipe_Recipe_HiPowerPistol", ItemsRecipesBatchSixCatalog.PersistenceEntries[^1].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_HiPowerPistol", ItemsRecipesBatchSixCatalog.PersistenceEntries[^1].IdentifierTag);
        Assert.Equal(1282834879, ItemsRecipesBatchSixCatalog.PersistenceEntries[^1].AssetId);
    }

    [Fact]
    public void UiMetaDataEntriesPreserveUndecodedNullsTagsAndKeys()
    {
        Assert.All(
            ItemsRecipesBatchSixCatalog.UiMetaDataEntries,
            static item =>
            {
                Assert.Null(item.OuterMetaData);
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.QualityLevel);
                Assert.Equal("/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes", item.ItemNameNamespace);
                Assert.Equal(["UI.ItemClassification.Category.Recipe"], item.DisplayTags);
                Assert.Equal("/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe", item.IconPath);
                Assert.Equal("/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe", item.BigIconPath);
            });

        ItemsRecipesBatch6UiMetaDataDefinition equlizer = ItemsRecipesBatchSixCatalog.UiMetaDataEntries[0];
        Assert.Equal("ID_ITEMNAMES_RECIPES_EQULIZER_RECIPE", equlizer.ItemNameKey);
        Assert.Null(equlizer.DescriptionNamespace);
        Assert.Null(equlizer.DescriptionKey);

        ItemsRecipesBatch6UiMetaDataDefinition extendedBarrel = ItemsRecipesBatchSixCatalog.UiMetaDataEntries[1];
        Assert.Equal("ID_ITEMNAMES_RECIPES_EXTENDEDBARREL_03", extendedBarrel.ItemNameKey);
        Assert.Equal("ID_ITEMDESCRIPTIONS_RECIPES_EXTENDEDBARREL_03", extendedBarrel.DescriptionKey);

        ItemsRecipesBatch6UiMetaDataDefinition shotgunMag03 = ItemsRecipesBatchSixCatalog.UiMetaDataEntries[7];
        Assert.Equal("ID_ITEMNAME_RECIPE_EXTENDEDSHOTGUNMAG_03", shotgunMag03.ItemNameKey);
        Assert.Null(shotgunMag03.DescriptionNamespace);
        Assert.Null(shotgunMag03.DescriptionKey);
    }
}
