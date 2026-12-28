using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsRecipesBatchFiveCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(14, ItemsRecipesBatchFiveCatalog.PersistenceEntries.Length);
        Assert.Equal(11, ItemsRecipesBatchFiveCatalog.UiMetaDataEntries.Length);

        HashSet<string> allPackages = ItemsRecipesBatchFiveCatalog.PersistenceEntries
            .Select(static x => x.DataAssetPackage)
            .Concat(ItemsRecipesBatchFiveCatalog.UiMetaDataEntries.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveExactIdentifiersAndAssetIds()
    {
        Assert.Equal("DA_Persistence_Recipe_Recipe_ArmorPatcher", ItemsRecipesBatchFiveCatalog.PersistenceEntries[0].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_ArmorPatcher", ItemsRecipesBatchFiveCatalog.PersistenceEntries[0].IdentifierTag);
        Assert.Equal(2120959862, ItemsRecipesBatchFiveCatalog.PersistenceEntries[0].AssetId);

        Assert.Equal("DA_Persistence_Recipe_CombatAugmentT3ReloaderRecipe", ItemsRecipesBatchFiveCatalog.PersistenceEntries[8].Name);
        Assert.Equal("Online.Item.Recipe.CombatAugmentT3Reloader", ItemsRecipesBatchFiveCatalog.PersistenceEntries[8].IdentifierTag);
        Assert.Equal(275983354, ItemsRecipesBatchFiveCatalog.PersistenceEntries[8].AssetId);

        Assert.Equal("DA_Persistence_Recipe_Recipe_Equlizer", ItemsRecipesBatchFiveCatalog.PersistenceEntries[^1].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_Equlizer", ItemsRecipesBatchFiveCatalog.PersistenceEntries[^1].IdentifierTag);
        Assert.Equal(2060851155, ItemsRecipesBatchFiveCatalog.PersistenceEntries[^1].AssetId);
    }

    [Fact]
    public void UiMetaDataEntriesPreserveUndecodedNullsTagsAndKeys()
    {
        Assert.All(
            ItemsRecipesBatchFiveCatalog.UiMetaDataEntries,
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

        Assert.Equal("ID_ITEMNAMES_RECIPES_RECIPE_ASSAULTRIFLEBURST_01", ItemsRecipesBatchFiveCatalog.UiMetaDataEntries[0].ItemNameKey);
        Assert.Equal("ID_ITEMNAMES_RECIPES_COMPENSATOR_III_RECIPE", ItemsRecipesBatchFiveCatalog.UiMetaDataEntries[8].ItemNameKey);
        Assert.Equal("ID_ITEMNAMES_RECIPES_DOOR_BLOCKER_RECIPE", ItemsRecipesBatchFiveCatalog.UiMetaDataEntries[^1].ItemNameKey);
    }
}
