using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsRecipesBatchEightCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(15, ItemsRecipesBatchEightCatalog.PersistenceEntries.Length);
        Assert.Equal(10, ItemsRecipesBatchEightCatalog.UiMetaDataEntries.Length);

        HashSet<string> allPackages = ItemsRecipesBatchEightCatalog.PersistenceEntries
            .Select(static x => x.DataAssetPackage)
            .Concat(ItemsRecipesBatchEightCatalog.UiMetaDataEntries.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveExactIdentifiersAndAssetIds()
    {
        Assert.Equal("DA_Persistence_Recipe_Recipe_PaddedStock", ItemsRecipesBatchEightCatalog.PersistenceEntries[0].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_PaddedStock", ItemsRecipesBatchEightCatalog.PersistenceEntries[0].IdentifierTag);
        Assert.Equal(542524924, ItemsRecipesBatchEightCatalog.PersistenceEntries[0].AssetId);

        Assert.Equal("DA_Persistence_Recipe_Recipe_Showstopper", ItemsRecipesBatchEightCatalog.PersistenceEntries[8].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_Showstopper", ItemsRecipesBatchEightCatalog.PersistenceEntries[8].IdentifierTag);
        Assert.Equal(-828855343, ItemsRecipesBatchEightCatalog.PersistenceEntries[8].AssetId);

        Assert.Equal("DA_Persistence_Recipe_Recipe_SnapHook", ItemsRecipesBatchEightCatalog.PersistenceEntries[12].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_SnapHook", ItemsRecipesBatchEightCatalog.PersistenceEntries[12].IdentifierTag);
        Assert.Equal(2132104320, ItemsRecipesBatchEightCatalog.PersistenceEntries[12].AssetId);

        Assert.Equal("DA_Persistence_Recipe_Recipe_StableStock_03", ItemsRecipesBatchEightCatalog.PersistenceEntries[^1].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_StableStock_03", ItemsRecipesBatchEightCatalog.PersistenceEntries[^1].IdentifierTag);
        Assert.Equal(-692617228, ItemsRecipesBatchEightCatalog.PersistenceEntries[^1].AssetId);
    }

    [Fact]
    public void UiMetaDataEntriesPreserveUndecodedNullsTagsAndKeys()
    {
        Assert.All(
            ItemsRecipesBatchEightCatalog.UiMetaDataEntries,
            static item =>
            {
                Assert.Null(item.OuterMetaData);
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.DescriptionNamespace);
                Assert.Null(item.DescriptionKey);
                Assert.Null(item.QualityLevel);
                Assert.Null(item.RecipeReference);
                Assert.Equal("/Game/Pioneer/UI/Localization/ST_ItemNames_Recipes.ST_ItemNames_Recipes", item.ItemNameNamespace);
                Assert.Equal(["UI.ItemClassification.Category.Recipe"], item.DisplayTags);
                Assert.Equal("/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe", item.IconPath);
                Assert.Equal("/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe", item.BigIconPath);
            });

        Assert.Equal("ID_ITEMNAMES_RECIPES_PADDED_STOCK_RECIPE", ItemsRecipesBatchEightCatalog.UiMetaDataEntries[0].ItemNameKey);
        Assert.Equal("ID_ITEMNAMES_RECIPES_SILENCER_I_RECIPE", ItemsRecipesBatchEightCatalog.UiMetaDataEntries[5].ItemNameKey);
        Assert.Equal("ID_ITEMNAMES_RECIPES_SNAP_HOOK_RECIPE", ItemsRecipesBatchEightCatalog.UiMetaDataEntries[7].ItemNameKey);
        Assert.Equal("ID_ITEMNAMES_RECIPES_STABLE_STOCK_III_RECIPE", ItemsRecipesBatchEightCatalog.UiMetaDataEntries[^1].ItemNameKey);
    }
}
