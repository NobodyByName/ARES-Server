using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies extracted batch-6 recipe definitions and explicit null handling for absent/unresolved fields.</summary>
public sealed class ExtractedRecipesBatch6CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_recipes_with_shared_metadata_and_null_absent_fields()
    {
        Assert.Equal(10, ExtractedRecipesBatch6Catalog.All.Length);
        Assert.Equal(10, ExtractedRecipesBatch6Catalog.All.Select(r => r.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch6Catalog.All.Select(r => r.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch6Catalog.All.Select(r => r.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedRecipesBatch6Catalog.All, r =>
        {
            Assert.Equal(18, r.ItemCategory);
            Assert.Equal(2, r.DevelopmentAvailability);
            Assert.EndsWith("/SM_Recipes_01_A.SM_Recipes_01_A", r.DefaultPickupMesh, StringComparison.Ordinal);
            Assert.Equal(["Online.Release.Base"], r.Tags);
            Assert.Equal(["Inventory.ItemType.Recipe"], r.InventoryItemTypeTags);
            Assert.False(string.IsNullOrEmpty(r.DialogueObjectTag));
            Assert.Null(r.Weight);
            Assert.Null(r.Purpose);
            Assert.Null(r.MaxStackCount);
            Assert.Null(r.PickupEffectsPath);
            Assert.Null(r.DropEffectsPath);
            Assert.Null(r.PersistenceDataAssetPath);
            Assert.Null(r.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Absent_drop_tags_avoid_groups_and_can_drop_match_extracted_assets()
    {
        Assert.False(ExtractedRecipesBatch6Catalog.RecipeBurletta.CanDrop);
        Assert.Null(ExtractedRecipesBatch6Catalog.RecipeBurletta.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe"], ExtractedRecipesBatch6Catalog.RecipeBurletta.StaticLootAvoidGroups!.Value);

        Assert.False(ExtractedRecipesBatch6Catalog.RecipeDoorBlocker.CanDrop);
        Assert.Equal(["Item.Drop.Category.Area.Electrical", "Item.Drop.Category.Area.Technological", "Item.Drop.Type.Recipe"], ExtractedRecipesBatch6Catalog.RecipeDoorBlocker.DropTags!.Value);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], ExtractedRecipesBatch6Catalog.RecipeDoorBlocker.StaticLootAvoidGroups!.Value);

        Assert.Null(ExtractedRecipesBatch6Catalog.RecipeBlazeGrenade.CanDrop);
        Assert.Null(ExtractedRecipesBatch6Catalog.RecipeBlazeGrenade.StaticLootAvoidGroups);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Mechanical", "Item.Drop.Category.Area.Industrial", "Item.Drop.Tier.Mid"], ExtractedRecipesBatch6Catalog.RecipeBlazeGrenade.DropTags!.Value);

        ExtractedRecipeBatch6Definition[] canDropUnset =
        [
            ExtractedRecipesBatch6Catalog.RecipeBarricadeKit,
            ExtractedRecipesBatch6Catalog.RecipeBlazeGrenade,
            ExtractedRecipesBatch6Catalog.RecipeBobcat,
            ExtractedRecipesBatch6Catalog.RecipeBoltActionMedium,
            ExtractedRecipesBatch6Catalog.RecipeCompensator02,
            ExtractedRecipesBatch6Catalog.RecipeCompensator03,
            ExtractedRecipesBatch6Catalog.RecipeDefib,
            ExtractedRecipesBatch6Catalog.RecipeEqulizer,
        ];
        Assert.All(canDropUnset, r =>
        {
            Assert.Null(r.CanDrop);
            Assert.NotNull(r.DropTags);
        });
    }

    [Fact]
    public void Dialogue_tags_and_avoid_group_sets_match_extracted_assets()
    {
        Assert.Equal("DialogueBucketParameter.Item.Recipe.OspreyRecipe", ExtractedRecipesBatch6Catalog.RecipeBoltActionMedium.DialogueObjectTag);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.EqualizerRecipe", ExtractedRecipesBatch6Catalog.RecipeEqulizer.DialogueObjectTag);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.DefibrillatorRecipe", ExtractedRecipesBatch6Catalog.RecipeDefib.DialogueObjectTag);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.CompensatorIIRecipe", ExtractedRecipesBatch6Catalog.RecipeCompensator02.DialogueObjectTag);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.CompensatorIIIRecipe", ExtractedRecipesBatch6Catalog.RecipeCompensator03.DialogueObjectTag);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], ExtractedRecipesBatch6Catalog.RecipeBarricadeKit.StaticLootAvoidGroups!.Value);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], ExtractedRecipesBatch6Catalog.RecipeBoltActionMedium.StaticLootAvoidGroups!.Value);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], ExtractedRecipesBatch6Catalog.RecipeDefib.StaticLootAvoidGroups!.Value);
        Assert.Equal(["Item.Drop.Type.Recipe"], ExtractedRecipesBatch6Catalog.RecipeBobcat.StaticLootAvoidGroups!.Value);
        Assert.Equal(["Item.Drop.Type.Recipe"], ExtractedRecipesBatch6Catalog.RecipeCompensator02.StaticLootAvoidGroups!.Value);
        Assert.Equal(["Item.Drop.Type.Recipe"], ExtractedRecipesBatch6Catalog.RecipeCompensator03.StaticLootAvoidGroups!.Value);
        Assert.Equal(["Item.Drop.Type.Recipe"], ExtractedRecipesBatch6Catalog.RecipeEqulizer.StaticLootAvoidGroups!.Value);
    }
}
