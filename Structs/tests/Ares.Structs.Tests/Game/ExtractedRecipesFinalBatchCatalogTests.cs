using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ExtractedRecipesFinalBatchCatalogTests
{
    [Fact]
    public void All_contains_fifteen_unique_extracted_recipe_items()
    {
        Assert.Equal(15, ExtractedRecipesFinalBatchCatalog.All.Length);
        Assert.Equal(15, ExtractedRecipesFinalBatchCatalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(15, ExtractedRecipesFinalBatchCatalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());
        Assert.All(ExtractedRecipesFinalBatchCatalog.All, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/Recipes/", e.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemClass, StringComparison.Ordinal);
            Assert.Equal("/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A", e.DefaultPickupMesh);
            Assert.StartsWith("DialogueBucketParameter.Item.Recipe.", e.DialogueObjectTag, StringComparison.Ordinal);
            Assert.Equal(18, e.ItemCategory);
            Assert.Null(e.Purpose);
            Assert.Equal(2, e.DevelopmentAvailability);
            Assert.Null(e.Weight);
            Assert.Null(e.MaxStackCount);
            Assert.Equal(["Inventory.ItemType.Recipe"], e.InventoryItemTypeTags);
        });
    }

    [Fact]
    public void CanDrop_drop_tags_avoid_groups_and_exact_spellings_match_extracted_values()
    {
        Assert.False(ExtractedRecipesFinalBatchCatalog.RecipeWolfpack.CanDrop);
        Assert.Null(ExtractedRecipesFinalBatchCatalog.RecipeWolfpack.DropTags);
        Assert.NotNull(ExtractedRecipesFinalBatchCatalog.RecipeWolfpack.StaticLootAvoidGroups);
        Assert.Equal(["Item.Drop.Type.Recipe"], ExtractedRecipesFinalBatchCatalog.RecipeWolfpack.StaticLootAvoidGroups!.Value);

        Assert.False(ExtractedRecipesFinalBatchCatalog.SurgeCoilRecipe.CanDrop);
        Assert.False(ExtractedRecipesFinalBatchCatalog.TimedMineRecipe.CanDrop);
        Assert.False(ExtractedRecipesFinalBatchCatalog.TrailBlazerRecipe.CanDrop);
        Assert.False(ExtractedRecipesFinalBatchCatalog.WhiteFlagRecipe.CanDrop);

        Assert.Null(ExtractedRecipesFinalBatchCatalog.RedGlowstickRecipe.CanDrop);
        Assert.Null(ExtractedRecipesFinalBatchCatalog.SmokeGrenadeRecipe.CanDrop);
        Assert.Null(ExtractedRecipesFinalBatchCatalog.Snubnose01Recipe.CanDrop);
        Assert.Null(ExtractedRecipesFinalBatchCatalog.TacticalAugmentT3RevivalRecipe.CanDrop);
        Assert.Null(ExtractedRecipesFinalBatchCatalog.TetherGrenadeRecipe.CanDrop);
        Assert.Null(ExtractedRecipesFinalBatchCatalog.TetherGunRecipe.CanDrop);
        Assert.Null(ExtractedRecipesFinalBatchCatalog.UtilityAgumentT3DefensiveRecipe.CanDrop);
        Assert.Null(ExtractedRecipesFinalBatchCatalog.UtilityAgumentT3HealingRecipe.CanDrop);
        Assert.Null(ExtractedRecipesFinalBatchCatalog.UtilityAugmentT3SmokeRecipe.CanDrop);
        Assert.Null(ExtractedRecipesFinalBatchCatalog.YellowGlowStickRecipe.CanDrop);

        Assert.Equal("UtilityAgumentT3DefensiveRecipe", ExtractedRecipesFinalBatchCatalog.UtilityAgumentT3DefensiveRecipe.AssetKey);
        Assert.Equal("UtilityAgumentT3HealingRecipe", ExtractedRecipesFinalBatchCatalog.UtilityAgumentT3HealingRecipe.AssetKey);
        Assert.Equal("UtilityAugmentT3SmokeRecipe", ExtractedRecipesFinalBatchCatalog.UtilityAugmentT3SmokeRecipe.AssetKey);

        Assert.All(
            ExtractedRecipesFinalBatchCatalog.All.Where(e => e.AssetKey != "Recipe_Wolfpack"),
            e =>
            {
                Assert.NotNull(e.DropTags);
                Assert.Contains("Item.Drop.Type.Recipe", e.DropTags!.Value);
                Assert.Null(e.StaticLootAvoidGroups);
            });
    }
}
