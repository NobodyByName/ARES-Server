using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies extracted batch 10 recipe item definitions and explicit nulls for absent/unresolved fields.</summary>
public sealed class ExtractedRecipesBatch10CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_recipes_with_shared_metadata_and_null_absent_fields()
    {
        Assert.Equal(10, ExtractedRecipesBatch10Catalog.All.Length);
        Assert.Equal(10, ExtractedRecipesBatch10Catalog.All.Select(r => r.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch10Catalog.All.Select(r => r.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch10Catalog.All.Select(r => r.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch10Catalog.All.Select(r => r.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedRecipesBatch10Catalog.All, recipe =>
        {
            Assert.Equal("/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A", recipe.DefaultPickupMesh);
            Assert.Equal(18, recipe.ItemCategory);
            Assert.Equal(2, recipe.DevelopmentAvailability);
            Assert.Equal(["Online.Release.Base"], recipe.Tags);
            Assert.Equal(["Inventory.ItemType.Recipe"], recipe.InventoryItemTypeTags);
            Assert.Equal(-5, recipe.PickupEffectsImportIndex);
            Assert.Equal(-4, recipe.DropEffectsImportIndex);
            Assert.Equal(-13, recipe.PersistenceDataAssetImportIndex);
            Assert.Null(recipe.Weight);
            Assert.Null(recipe.Purpose);
            Assert.Null(recipe.MaxStackCount);
            Assert.Null(recipe.CanDrop);
            Assert.Null(recipe.PickupEffectsPath);
            Assert.Null(recipe.DropEffectsPath);
            Assert.Null(recipe.PersistenceDataAssetPath);
        });
    }

    [Fact]
    public void Weapon_mod_and_firearm_recipes_match_extracted_properties()
    {
        ExtractedRecipeBatch10Definition stableStock02 = ExtractedRecipesBatch10Catalog.RecipeStableStock02;
        Assert.Equal("DialogueBucketParameter.Item.Recipe.StableStockIIRecipe", stableStock02.DialogueObjectTag);
        Assert.Equal(156, stableStock02.SerialSize);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Low"], stableStock02.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe"], stableStock02.StaticLootAvoidGroups);

        ExtractedRecipeBatch10Definition stableStock03 = ExtractedRecipesBatch10Catalog.RecipeStableStock03;
        Assert.Equal("DialogueBucketParameter.Item.Recipe.StableStockIIIRecipe", stableStock03.DialogueObjectTag);
        Assert.Equal(148, stableStock03.SerialSize);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"], stableStock03.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], stableStock03.StaticLootAvoidGroups);

        ExtractedRecipeBatch10Definition tempest = ExtractedRecipesBatch10Catalog.RecipeTempest;
        Assert.Equal("DialogueBucketParameter.Item.Recipe.TempestRecipe", tempest.DialogueObjectTag);
        Assert.Equal(140, tempest.SerialSize);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"], tempest.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe"], tempest.StaticLootAvoidGroups);

        ExtractedRecipeBatch10Definition verticalGrip02 = ExtractedRecipesBatch10Catalog.RecipeVerticalGrip02;
        Assert.Equal("DialogueBucketParameter.Item.Recipe.VerticalGripIIRecipe", verticalGrip02.DialogueObjectTag);
        Assert.Equal(156, verticalGrip02.SerialSize);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Low"], verticalGrip02.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe"], verticalGrip02.StaticLootAvoidGroups);

        ExtractedRecipeBatch10Definition verticalGrip03 = ExtractedRecipesBatch10Catalog.RecipeVerticalGrip03;
        Assert.Equal("DialogueBucketParameter.Item.Recipe.VerticalGripIIIRecipe", verticalGrip03.DialogueObjectTag);
        Assert.Equal(164, verticalGrip03.SerialSize);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Mid"], verticalGrip03.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], verticalGrip03.StaticLootAvoidGroups);

        ExtractedRecipeBatch10Definition vulcano = ExtractedRecipesBatch10Catalog.RecipeVulcano;
        Assert.Equal("DialogueBucketParameter.Item.Recipe.VulcanoRecipe", vulcano.DialogueObjectTag);
        Assert.Equal(140, vulcano.SerialSize);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"], vulcano.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe"], vulcano.StaticLootAvoidGroups);
    }

    [Fact]
    public void Grenade_and_medical_recipes_match_extracted_properties()
    {
        ExtractedRecipeBatch10Definition tagging = ExtractedRecipesBatch10Catalog.RecipeTaggingGrenade;
        Assert.Equal("DialogueBucketParameter.Item.Recipe.TaggingGrenadeRecipe", tagging.DialogueObjectTag);
        Assert.Equal(164, tagging.SerialSize);
        Assert.Equal(["Item.Drop.Category.Area.Electrical", "Item.Drop.Category.Area.Technological", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Low"], tagging.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], tagging.StaticLootAvoidGroups);

        ExtractedRecipeBatch10Definition trigger = ExtractedRecipesBatch10Catalog.RecipeTriggerNade;
        Assert.Equal("DialogueBucketParameter.Item.Recipe.TriggerNadeRecipe", trigger.DialogueObjectTag);
        Assert.Equal(164, trigger.SerialSize);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Mechanical", "Item.Drop.Category.Area.Industrial", "Item.Drop.Tier.Mid"], trigger.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], trigger.StaticLootAvoidGroups);

        ExtractedRecipeBatch10Definition vitaShot = ExtractedRecipesBatch10Catalog.RecipeVitaShot;
        Assert.Equal("DialogueBucketParameter.Item.Recipe.VitaShotRecipe", vitaShot.DialogueObjectTag);
        Assert.Equal(148, vitaShot.SerialSize);
        Assert.Equal(["Item.Drop.Category.Area.Medical", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Mid"], vitaShot.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe"], vitaShot.StaticLootAvoidGroups);

        ExtractedRecipeBatch10Definition vitaSpray = ExtractedRecipesBatch10Catalog.RecipeVitaSpray;
        Assert.Equal("DialogueBucketParameter.Item.Recipe.VitaSprayRecipe", vitaSpray.DialogueObjectTag);
        Assert.Equal(156, vitaSpray.SerialSize);
        Assert.Equal(["Item.Drop.Category.Area.Medical", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Mid"], vitaSpray.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], vitaSpray.StaticLootAvoidGroups);
    }
}
