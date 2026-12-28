using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies extracted batch-7 recipe definitions and explicit null handling for absent/unresolved fields.</summary>
public sealed class ExtractedRecipesBatch7CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_recipes_with_shared_metadata_and_null_absent_fields()
    {
        Assert.Equal(10, ExtractedRecipesBatch7Catalog.All.Length);
        Assert.Equal(10, ExtractedRecipesBatch7Catalog.All.Select(r => r.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch7Catalog.All.Select(r => r.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch7Catalog.All.Select(r => r.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedRecipesBatch7Catalog.All, r =>
        {
            Assert.Equal(18, r.ItemCategory);
            Assert.Equal(2, r.DevelopmentAvailability);
            Assert.EndsWith("/SM_Recipes_01_A.SM_Recipes_01_A", r.DefaultPickupMesh, StringComparison.Ordinal);
            Assert.Equal(["Online.Release.Base"], r.Tags);
            Assert.Equal(["Inventory.ItemType.Recipe"], r.InventoryItemTypeTags);
            Assert.False(string.IsNullOrEmpty(r.DialogueObjectTag));
            Assert.NotEmpty(r.DropTags);
            Assert.NotEmpty(r.StaticLootAvoidGroups);
            Assert.Null(r.CanDrop);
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
    public void Extended_mag_recipes_share_expected_tier_drop_tags_and_avoid_groups()
    {
        ExtractedRecipeBatch7Definition[] tier2Mags =
        [
            ExtractedRecipesBatch7Catalog.RecipeExtendedLightMag02,
            ExtractedRecipesBatch7Catalog.RecipeExtendedMediumMag02,
            ExtractedRecipesBatch7Catalog.RecipeExtendedShotgunMag02,
        ];
        Assert.All(tier2Mags, r =>
        {
            Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Low"], r.DropTags);
            Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], r.StaticLootAvoidGroups);
        });

        ExtractedRecipeBatch7Definition[] tier3Mags =
        [
            ExtractedRecipesBatch7Catalog.RecipeExtendedLightMag03,
            ExtractedRecipesBatch7Catalog.RecipeExtendedMediumMag03,
            ExtractedRecipesBatch7Catalog.RecipeExtendedShotgunMag03,
        ];
        Assert.All(tier3Mags, r =>
        {
            Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"], r.DropTags);
            Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], r.StaticLootAvoidGroups);
        });
    }

    [Fact]
    public void Barrel_trap_gun_parts_and_pistol_recipes_match_extracted_tags()
    {
        Assert.Equal("DialogueBucketParameter.Item.Recipe.ExtendedBarrelRecipe", ExtractedRecipesBatch7Catalog.RecipeExtendedBarrel.DialogueObjectTag);
        Assert.Equal(["Item.Drop.Type.Recipe"], ExtractedRecipesBatch7Catalog.RecipeExtendedBarrel.StaticLootAvoidGroups);

        Assert.Equal("DialogueBucketParameter.Item.Recipe.RemoteRaiderFlareRecipe", ExtractedRecipesBatch7Catalog.RecipeFlareTrap.DialogueObjectTag);
        Assert.Equal(["Item.Drop.Type.Recipe"], ExtractedRecipesBatch7Catalog.RecipeFlareTrap.StaticLootAvoidGroups);
        Assert.Equal(["Item.Drop.Category.Area.Electrical", "Item.Drop.Category.Area.Technological", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Low"], ExtractedRecipesBatch7Catalog.RecipeFlareTrap.DropTags);

        Assert.Equal("DialogueBucketParameter.Item.Recipe.HeavyGunPartsRecipe", ExtractedRecipesBatch7Catalog.RecipeHeavyGunParts.DialogueObjectTag);
        Assert.Equal(["Item.Drop.Category.Area.Raider", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Low"], ExtractedRecipesBatch7Catalog.RecipeHeavyGunParts.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], ExtractedRecipesBatch7Catalog.RecipeHeavyGunParts.StaticLootAvoidGroups);

        Assert.Equal("DialogueBucketParameter.Item.Recipe.VenatorRecipe", ExtractedRecipesBatch7Catalog.RecipeHiPowerPistol.DialogueObjectTag);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Raider", "Item.Drop.Tier.Mid"], ExtractedRecipesBatch7Catalog.RecipeHiPowerPistol.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], ExtractedRecipesBatch7Catalog.RecipeHiPowerPistol.StaticLootAvoidGroups);
    }
}
