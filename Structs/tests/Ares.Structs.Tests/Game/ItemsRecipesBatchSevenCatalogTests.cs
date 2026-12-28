using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsRecipesBatchSevenCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(13, ItemsRecipesBatchSevenCatalog.PersistenceEntries.Length);
        Assert.Equal(12, ItemsRecipesBatchSevenCatalog.UiMetaDataEntries.Length);

        HashSet<string> allPackages = ItemsRecipesBatchSevenCatalog.PersistenceEntries
            .Select(static x => x.DataAssetPackage)
            .Concat(ItemsRecipesBatchSevenCatalog.UiMetaDataEntries.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveExactIdentifiersAndAssetIds()
    {
        Assert.Equal("DA_Persistence_Recipe_Recipe_IlToro", ItemsRecipesBatchSevenCatalog.PersistenceEntries[0].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_IlToro", ItemsRecipesBatchSevenCatalog.PersistenceEntries[0].IdentifierTag);
        Assert.Equal(464538122, ItemsRecipesBatchSevenCatalog.PersistenceEntries[0].AssetId);

        Assert.Equal("DA_Persistence_Recipe_LootingAugmentT3CustodianRecipe", ItemsRecipesBatchSevenCatalog.PersistenceEntries[6].Name);
        Assert.Equal("Online.Item.Recipe.LootingT3CustodianRecipe", ItemsRecipesBatchSevenCatalog.PersistenceEntries[6].IdentifierTag);
        Assert.Equal(920673300, ItemsRecipesBatchSevenCatalog.PersistenceEntries[6].AssetId);

        Assert.Equal("DA_Persistence_Recipe_Recipe_MuzzleBrake_03", ItemsRecipesBatchSevenCatalog.PersistenceEntries[^1].Name);
        Assert.Equal("Online.Item.Recipe.Recipe_MuzzleBrake_03", ItemsRecipesBatchSevenCatalog.PersistenceEntries[^1].IdentifierTag);
        Assert.Equal(-1697595116, ItemsRecipesBatchSevenCatalog.PersistenceEntries[^1].AssetId);
    }

    [Fact]
    public void UiMetaDataEntriesPreserveUndecodedNullsTagsAndKeys()
    {
        Assert.All(
            ItemsRecipesBatchSevenCatalog.UiMetaDataEntries,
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

        Assert.Equal("ID_ITEMNAMES_RECIPES_IL_TORO_RECIPE", ItemsRecipesBatchSevenCatalog.UiMetaDataEntries[0].ItemNameKey);
        Assert.Equal("ID_ITEMNAMES_RECIPES_AUGMENT_LOOTING_T3_CUSTODIAN", ItemsRecipesBatchSevenCatalog.UiMetaDataEntries[6].ItemNameKey);
        Assert.Equal("ID_ITEMNAMES_RECIPES_MUZZLE_BRAKE_III_RECIPE", ItemsRecipesBatchSevenCatalog.UiMetaDataEntries[^1].ItemNameKey);
    }
}
