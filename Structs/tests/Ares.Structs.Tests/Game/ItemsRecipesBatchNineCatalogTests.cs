using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsRecipesBatchNineCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(14, ItemsRecipesBatchNineCatalog.PersistenceEntries.Length);
        Assert.Equal(11, ItemsRecipesBatchNineCatalog.UiMetaDataEntries.Length);

        HashSet<string> allPackages = ItemsRecipesBatchNineCatalog.PersistenceEntries
            .Select(static x => x.DataAssetPackage)
            .Concat(ItemsRecipesBatchNineCatalog.UiMetaDataEntries.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveExactIdentifiersAndAssetIds()
    {
        Assert.Equal("DA_Persistence_Recipe_Recipe_SterilizedBandage", ItemsRecipesBatchNineCatalog.PersistenceEntries[0].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_SterilizedBandage", ItemsRecipesBatchNineCatalog.PersistenceEntries[0].IdentifierTag);
        Assert.Equal(45428375, ItemsRecipesBatchNineCatalog.PersistenceEntries[0].AssetId);

        Assert.Equal("DA_Persistence_Recipe_RemoteFlairRecipe", ItemsRecipesBatchNineCatalog.PersistenceEntries[12].Name);
        Assert.Equal("Online.Item.Recipe.RemoteFlairRecipe", ItemsRecipesBatchNineCatalog.PersistenceEntries[12].IdentifierTag);
        Assert.Equal(1200718905, ItemsRecipesBatchNineCatalog.PersistenceEntries[12].AssetId);

        Assert.Equal("DA_Persistence_Recipe_SmokeGrenadeRecipe", ItemsRecipesBatchNineCatalog.PersistenceEntries[^1].Name);
        Assert.Equal("Online.Item.Recipe.SmokeGrenadeRecipe", ItemsRecipesBatchNineCatalog.PersistenceEntries[^1].IdentifierTag);
        Assert.Equal(-1061946916, ItemsRecipesBatchNineCatalog.PersistenceEntries[^1].AssetId);
    }

    [Fact]
    public void UiMetaDataEntriesPreserveUndecodedNullsTagsAndKeys()
    {
        Assert.All(
            ItemsRecipesBatchNineCatalog.UiMetaDataEntries,
            static item =>
            {
                Assert.Null(item.OuterMetaData);
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.DescriptionNamespace);
                Assert.Null(item.DescriptionKey);
                Assert.Null(item.QualityLevel);
                Assert.Equal("/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes", item.ItemNameNamespace);
                Assert.Equal(["UI.ItemClassification.Category.Recipe"], item.DisplayTags);
                Assert.Equal("/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe", item.IconPath);
                Assert.Equal("/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe", item.BigIconPath);
            });

        Assert.Equal("ID_ITEMNAMES_RECIPES_TAGGING_GRENADE_RECIPE", ItemsRecipesBatchNineCatalog.UiMetaDataEntries[0].ItemNameKey);
        Assert.Equal("ID_ITEMNAMES_RECIPES_RED_GLOWSTICK_RECIPE", ItemsRecipesBatchNineCatalog.UiMetaDataEntries[9].ItemNameKey);
        Assert.Equal("ID_ITEMNAMES_RECIPES_SMOKE_GRENADE_RECIPE", ItemsRecipesBatchNineCatalog.UiMetaDataEntries[^1].ItemNameKey);
    }
}
