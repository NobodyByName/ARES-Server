using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsRecipesBatchTenCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(12, ItemsRecipesBatchTenCatalog.PersistenceEntries.Length);
        Assert.Equal(12, ItemsRecipesBatchTenCatalog.UiMetaDataEntries.Length);

        HashSet<string> allPackages = ItemsRecipesBatchTenCatalog.PersistenceEntries
            .Select(static x => x.DataAssetPackage)
            .Concat(ItemsRecipesBatchTenCatalog.UiMetaDataEntries.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(24, allPackages.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveExactIdentifiersAndAssetIds()
    {
        Assert.Equal("DA_Persistence_Recipe_Snubnose01Recipe", ItemsRecipesBatchTenCatalog.PersistenceEntries[0].Name);
        Assert.Equal("Online.Item.Recipe.Snubnose01Recipe", ItemsRecipesBatchTenCatalog.PersistenceEntries[0].IdentifierTag);
        Assert.Equal(503000984, ItemsRecipesBatchTenCatalog.PersistenceEntries[0].AssetId);

        Assert.Equal("DA_Persistence_Recipe_UtilityAgumentT3DefensiveRecipe", ItemsRecipesBatchTenCatalog.PersistenceEntries[7].Name);
        Assert.Equal("Online.Item.Recipe.UtilityAgumentT3DefensiveRecipe", ItemsRecipesBatchTenCatalog.PersistenceEntries[7].IdentifierTag);
        Assert.Equal(-1605165530, ItemsRecipesBatchTenCatalog.PersistenceEntries[7].AssetId);

        Assert.Equal("DA_Persistence_Recipe_UtilityAgumentT3HealingRecipe", ItemsRecipesBatchTenCatalog.PersistenceEntries[8].Name);
        Assert.Equal("Online.Item.Recipe.UtilityAgumentT3HealingRecipe", ItemsRecipesBatchTenCatalog.PersistenceEntries[8].IdentifierTag);
        Assert.Equal(-658614890, ItemsRecipesBatchTenCatalog.PersistenceEntries[8].AssetId);

        Assert.Equal("DA_Persistence_Recipe_YellowGlowStickRecipe", ItemsRecipesBatchTenCatalog.PersistenceEntries[^1].Name);
        Assert.Equal("Online.Item.Recipe.YellowGlowStickRecipe", ItemsRecipesBatchTenCatalog.PersistenceEntries[^1].IdentifierTag);
        Assert.Equal(901535629, ItemsRecipesBatchTenCatalog.PersistenceEntries[^1].AssetId);
    }

    [Fact]
    public void UiMetaDataEntriesPreserveUndecodedNullsTagsAndKeys()
    {
        Assert.All(
            ItemsRecipesBatchTenCatalog.UiMetaDataEntries,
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

        ItemsRecipesBatch10UiMetaDataDefinition snubnose = ItemsRecipesBatchTenCatalog.UiMetaDataEntries[0];
        Assert.Equal("ID_ITEMNAMES_RECIPES_BANTAM_RECIPE", snubnose.ItemNameKey);
        Assert.Equal("ID_ITEMDESCRIPTIONS_RECIPES_SNUBNOSERECIPE_DESCRIPTION", snubnose.DescriptionKey);

        ItemsRecipesBatch10UiMetaDataDefinition smokeAugment = ItemsRecipesBatchTenCatalog.UiMetaDataEntries[9];
        Assert.Equal("ID_ITEMNAMES_RECIPES_T3_SMOKE_BLUEPRINT", smokeAugment.ItemNameKey);
        Assert.Equal("ID_ITEMDESCRIPTIONS_RECIPES_T3_SMOKE_AUGMENT_BLUEPRINT", smokeAugment.DescriptionKey);

        ItemsRecipesBatch10UiMetaDataDefinition whiteFlag = ItemsRecipesBatchTenCatalog.UiMetaDataEntries[10];
        Assert.Equal("ID_ITEMNAMES_RECIPES_WHITE_FLAG_RECIPE", whiteFlag.ItemNameKey);
        Assert.Equal("ID_ITEMDESCRIPTIONS_RECIPES_WHITE_FLAG_BLUEPRINT", whiteFlag.DescriptionKey);

        ItemsRecipesBatch10UiMetaDataDefinition yellowGlow = ItemsRecipesBatchTenCatalog.UiMetaDataEntries[^1];
        Assert.Equal("ID_ITEMNAMES_RECIPES_YELLOW_GLOW_STICK_RECIPE", yellowGlow.ItemNameKey);
        Assert.Null(yellowGlow.DescriptionNamespace);
        Assert.Null(yellowGlow.DescriptionKey);
    }
}
