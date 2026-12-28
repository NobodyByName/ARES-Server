using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted recipe item definitions from <c>next-batch-recipes-1.json</c> and explicit nulls.</summary>
public sealed class ExtractedRecipesBatch1Tests
{
    [Fact]
    public void All_contains_ten_distinct_recipes_with_absent_fields_explicitly_null()
    {
        Assert.Equal(10, ExtractedRecipesBatch1.All.Length);
        Assert.Equal(10, ExtractedRecipesBatch1.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch1.All.Select(item => item.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch1.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedRecipesBatch1.All, item =>
        {
            Assert.Equal("/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A", item.DefaultPickupMesh);
            Assert.Equal(18, item.ItemCategory);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(["Inventory.ItemType.Recipe"], item.InventoryItemTypeTags);
            Assert.Equal(-5, item.PickupEffectsImport);
            Assert.Equal(-4, item.DropEffectsImport);
            Assert.Equal(-13, item.PersistenceDataAssetImport);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.Weight);
            Assert.Null(item.Purpose);
            Assert.Null(item.MaxStackCount);
            Assert.Null(item.TrailingUnverifiedPayload);
            Assert.NotEmpty(item.DropTags);
            Assert.NotEmpty(item.Tags);
        });
    }

    [Fact]
    public void Non_droppable_recipes_match_extracted_flags_and_release_tags()
    {
        Assert.False(ExtractedRecipesBatch1.AdvancedCameraRecipe.CanDrop);
        Assert.Equal(["Online.Release.2.0"], ExtractedRecipesBatch1.AdvancedCameraRecipe.Tags);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.AdvancedCamera", ExtractedRecipesBatch1.AdvancedCameraRecipe.DialogueObjectTag);

        Assert.False(ExtractedRecipesBatch1.Banjo.CanDrop);
        Assert.Equal(["Online.Release.2.0"], ExtractedRecipesBatch1.Banjo.Tags);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.Banjo", ExtractedRecipesBatch1.Banjo.DialogueObjectTag);

        Assert.False(ExtractedRecipesBatch1.CantoRecipe.CanDrop);
        Assert.Equal(["Online.Release.1.22"], ExtractedRecipesBatch1.CantoRecipe.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Raider", "Item.Drop.Type.Recipe"], ExtractedRecipesBatch1.CantoRecipe.DropTags);

        Assert.False(ExtractedRecipesBatch1.ChargeRifleRecipe.CanDrop);
        Assert.Equal(["Online.Release.1.2"], ExtractedRecipesBatch1.ChargeRifleRecipe.Tags);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.AphelionBlueprint", ExtractedRecipesBatch1.ChargeRifleRecipe.DialogueObjectTag);
    }

    [Fact]
    public void Remaining_recipes_match_extracted_drop_tags_and_null_can_drop()
    {
        ExtractedRecipeItemDefinition[] droppableUnspecified =
        [
            ExtractedRecipesBatch1.AssaultRifleHeavyRecipe,
            ExtractedRecipesBatch1.BattlerifleLight01Recipe,
            ExtractedRecipesBatch1.BlueGlowstickRecipe,
            ExtractedRecipesBatch1.CollectorKey,
            ExtractedRecipesBatch1.CombatAgumentIIIFlankingRecipe,
            ExtractedRecipesBatch1.CombatAgumentT3AggressiveRecipe,
        ];

        Assert.All(droppableUnspecified, item => Assert.Null(item.CanDrop));

        Assert.Equal(
            ["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Raider", "Item.Drop.Tier.High"],
            ExtractedRecipesBatch1.AssaultRifleHeavyRecipe.DropTags);
        Assert.Equal(
            "DialogueBucketParameter.Item.Recipe.Stiletto",
            ExtractedRecipesBatch1.BattlerifleLight01Recipe.DialogueObjectTag);
        Assert.Equal(5, ExtractedRecipesBatch1.BlueGlowstickRecipe.DropTags.Length);
        Assert.Equal(
            "DialogueBucketParameter.Item.Recipe.EmperorGatewayConduit",
            ExtractedRecipesBatch1.CollectorKey.DialogueObjectTag);
        Assert.Equal(
            ExtractedRecipesBatch1.CombatAgumentIIIFlankingRecipe.DropTags,
            ExtractedRecipesBatch1.CombatAgumentT3AggressiveRecipe.DropTags);
    }
}
