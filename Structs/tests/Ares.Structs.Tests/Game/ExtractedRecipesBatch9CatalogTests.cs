using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted recipe item definitions from <c>next-batch-recipes-9.json</c> and explicit nulls.</summary>
public sealed class ExtractedRecipesBatch9CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_recipes_with_shared_cooked_metadata()
    {
        Assert.Equal(10, ExtractedRecipesBatch9Catalog.All.Length);
        Assert.Equal(10, ExtractedRecipesBatch9Catalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch9Catalog.All.Select(item => item.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch9Catalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch9Catalog.All.Select(item => item.DialogueObjectTag).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedRecipesBatch9Catalog.All, item =>
        {
            Assert.Equal("/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A", item.DefaultPickupMesh);
            Assert.Null(item.Weight);
            Assert.Equal(18, item.ItemCategory);
            Assert.Null(item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(["Inventory.ItemType.Recipe"], item.InventoryItemTypeTags);
            Assert.Equal(["Online.Release.Base"], item.Tags);
            Assert.Equal(-5, item.PickupEffectsImport);
            Assert.Equal(-4, item.DropEffectsImport);
            Assert.Equal(-13, item.PersistenceDataAssetImport);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void First_nine_recipes_leave_can_drop_null_while_snaphook_is_non_droppable()
    {
        ExtractedRecipeBatch9Definition[] nullableCanDrop =
        [
            ExtractedRecipesBatch9Catalog.RecipeMuzzleBrake02,
            ExtractedRecipesBatch9Catalog.RecipeMuzzleBrake03,
            ExtractedRecipesBatch9Catalog.RecipePaddedStock,
            ExtractedRecipesBatch9Catalog.RecipeShotgunChoke02,
            ExtractedRecipesBatch9Catalog.RecipeShotgunChoke03,
            ExtractedRecipesBatch9Catalog.RecipeShotgunSilencer,
            ExtractedRecipesBatch9Catalog.RecipeShowstopper,
            ExtractedRecipesBatch9Catalog.RecipeSilencer01,
            ExtractedRecipesBatch9Catalog.RecipeSilencer02,
        ];

        Assert.All(nullableCanDrop, item => Assert.Null(item.CanDrop));
        Assert.False(ExtractedRecipesBatch9Catalog.RecipeSnapHook.CanDrop);
    }

    [Fact]
    public void Drop_tags_and_avoid_groups_match_extracted_values()
    {
        Assert.Equal(
            ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Low"],
            ExtractedRecipesBatch9Catalog.RecipeMuzzleBrake02.DropTags);
        Assert.Equal(
            ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Mid"],
            ExtractedRecipesBatch9Catalog.RecipeSilencer02.DropTags);
        Assert.Equal(
            ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Industrial", "Item.Drop.Category.Area.Mechanical", "Item.Drop.Tier.Mid"],
            ExtractedRecipesBatch9Catalog.RecipeShowstopper.DropTags);
        Assert.Equal(
            ["Item.Drop.Category.Area.Raider", "Item.Drop.Type.Recipe", "Item.Drop.Tier.High"],
            ExtractedRecipesBatch9Catalog.RecipeSnapHook.DropTags);

        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], ExtractedRecipesBatch9Catalog.RecipeShotgunChoke03.StaticLootAvoidGroups);
        Assert.Equal(["Item.Drop.Type.Recipe"], ExtractedRecipesBatch9Catalog.RecipePaddedStock.StaticLootAvoidGroups);
        Assert.Equal(["Item.Drop.Type.Recipe"], ExtractedRecipesBatch9Catalog.RecipeShotgunSilencer.StaticLootAvoidGroups);
        Assert.Equal(["Item.Drop.Type.Recipe"], ExtractedRecipesBatch9Catalog.RecipeMuzzleBrake03.StaticLootAvoidGroups);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], ExtractedRecipesBatch9Catalog.RecipeShotgunChoke02.StaticLootAvoidGroups);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], ExtractedRecipesBatch9Catalog.RecipeSilencer01.StaticLootAvoidGroups);
    }
}
