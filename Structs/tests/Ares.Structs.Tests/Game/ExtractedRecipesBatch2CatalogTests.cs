using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies extracted batch-2 recipe definitions and explicit null handling for absent/unresolved fields.</summary>
public sealed class ExtractedRecipesBatch2CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_recipes_with_shared_metadata_and_null_absent_fields()
    {
        Assert.Equal(10, ExtractedRecipesBatch2Catalog.All.Length);
        Assert.Equal(10, ExtractedRecipesBatch2Catalog.All.Select(r => r.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch2Catalog.All.Select(r => r.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch2Catalog.All.Select(r => r.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedRecipesBatch2Catalog.All, r =>
        {
            Assert.Equal(18, r.ItemCategory);
            Assert.Equal(2, r.DevelopmentAvailability);
            Assert.False(string.IsNullOrEmpty(r.DialogueObjectTag));
            Assert.NotEmpty(r.DropTags);
            Assert.NotEmpty(r.Tags);
            Assert.NotEmpty(r.InventoryItemTypeTags);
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
    public void Non_droppable_recipes_and_item_skin_recipe_match_extracted_properties()
    {
        Assert.False(ExtractedRecipesBatch2Catalog.CrashPadRecipe.CanDrop);
        Assert.False(ExtractedRecipesBatch2Catalog.GasMineRecipe.CanDrop);
        Assert.False(ExtractedRecipesBatch2Catalog.ImpulseMineRecipe.CanDrop);
        Assert.False(ExtractedRecipesBatch2Catalog.ItemSkinBanshee.CanDrop);

        ExtractedRecipeBatch2Definition[] droppableUnset =
        [
            ExtractedRecipesBatch2Catalog.ComplexGunPartsRecipe,
            ExtractedRecipesBatch2Catalog.DolabraRecipe,
            ExtractedRecipesBatch2Catalog.ExtendedBarrel02Recipe,
            ExtractedRecipesBatch2Catalog.FireworksBoxBlueprint,
            ExtractedRecipesBatch2Catalog.GrapplingHookRecipe,
            ExtractedRecipesBatch2Catalog.GreenGlowstickRecipe,
        ];
        Assert.All(droppableUnset, r =>
        {
            Assert.Null(r.CanDrop);
            Assert.EndsWith("/SM_Recipes_01_A.SM_Recipes_01_A", r.DefaultPickupMesh, StringComparison.Ordinal);
            Assert.Equal(["Inventory.ItemType.Recipe"], r.InventoryItemTypeTags);
        });

        ExtractedRecipeBatch2Definition banshee = ExtractedRecipesBatch2Catalog.ItemSkinBanshee;
        Assert.EndsWith("/SM_StencilParts_01_A.SM_StencilParts_01_A", banshee.DefaultPickupMesh, StringComparison.Ordinal);
        Assert.Equal(["Item.Drop.Type.Recipe.ItemSkin"], banshee.DropTags);
        Assert.Equal(["ItemSkin.ItemType.Recipe", "ItemSkin.Identity.Banshee", "Online.Release.2.0"], banshee.Tags);
        Assert.Equal(["Inventory.ItemType.Recipe.ItemSkin"], banshee.InventoryItemTypeTags);
    }

    [Fact]
    public void Area_and_tier_drop_tags_match_extracted_assets()
    {
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Security", "Item.Drop.Tier.High"], ExtractedRecipesBatch2Catalog.ComplexGunPartsRecipe.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"], ExtractedRecipesBatch2Catalog.DolabraRecipe.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Low"], ExtractedRecipesBatch2Catalog.ExtendedBarrel02Recipe.DropTags);
        Assert.Equal(5, ExtractedRecipesBatch2Catalog.GreenGlowstickRecipe.DropTags.Length);
        Assert.Equal(["Online.Release.2.0"], ExtractedRecipesBatch2Catalog.GrapplingHookRecipe.Tags);
        Assert.Equal(["Online.Release.1.7"], ExtractedRecipesBatch2Catalog.FireworksBoxBlueprint.Tags);
    }
}
