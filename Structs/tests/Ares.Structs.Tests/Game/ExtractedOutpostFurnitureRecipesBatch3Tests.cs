using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted outpost furniture recipe definitions from <c>next-batch-outpost-3.json</c> and explicit nulls.</summary>
public sealed class ExtractedOutpostFurnitureRecipesBatch3Tests
{
    [Fact]
    public void All_contains_ten_distinct_recipes_with_shared_cooked_metadata()
    {
        Assert.Equal(10, ExtractedOutpostFurnitureRecipesBatch3.All.Length);
        Assert.Equal(10, ExtractedOutpostFurnitureRecipesBatch3.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedOutpostFurnitureRecipesBatch3.All.Select(item => item.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedOutpostFurnitureRecipesBatch3.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedOutpostFurnitureRecipesBatch3.All.Select(item => item.DialogueObjectTag).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedOutpostFurnitureRecipesBatch3.All, item =>
        {
            Assert.Equal(
                "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A",
                item.DefaultPickupMesh);
            Assert.Null(item.Weight);
            Assert.Equal(18, item.ItemCategory);
            Assert.Equal(6, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(["Inventory.ItemType.Recipe.OutpostFurniture"], item.InventoryItemTypeTags);
            Assert.Equal(["Online.Release.2.0"], item.Tags);
            Assert.Equal(-5, item.PickupEffectsImport);
            Assert.Equal(-4, item.DropEffectsImport);
            Assert.Equal(-13, item.PersistenceDataAssetImport);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Drop_enabled_recipes_leave_can_drop_null_and_preserve_rarity_tags()
    {
        Assert.Null(ExtractedOutpostFurnitureRecipesBatch3.ConsoleChest01A.CanDrop);
        Assert.NotNull(ExtractedOutpostFurnitureRecipesBatch3.ConsoleChest01A.DropTags);
        Assert.Equal(
            ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"],
            ExtractedOutpostFurnitureRecipesBatch3.ConsoleChest01A.DropTags.Value);

        Assert.Null(ExtractedOutpostFurnitureRecipesBatch3.ConstructionLight01A.CanDrop);
        Assert.NotNull(ExtractedOutpostFurnitureRecipesBatch3.ConstructionLight01A.DropTags);
        Assert.Equal(
            ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.01Common"],
            ExtractedOutpostFurnitureRecipesBatch3.ConstructionLight01A.DropTags.Value);

        Assert.Null(ExtractedOutpostFurnitureRecipesBatch3.FloorLamp02A.CanDrop);
        Assert.NotNull(ExtractedOutpostFurnitureRecipesBatch3.FloorLamp02A.DropTags);
        Assert.Equal(
            ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.04Epic"],
            ExtractedOutpostFurnitureRecipesBatch3.FloorLamp02A.DropTags.Value);

        Assert.Null(ExtractedOutpostFurnitureRecipesBatch3.GlassCeilingLamp01A.CanDrop);
        Assert.NotNull(ExtractedOutpostFurnitureRecipesBatch3.GlassCeilingLamp01A.DropTags);
        Assert.Equal(
            ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.04Epic"],
            ExtractedOutpostFurnitureRecipesBatch3.GlassCeilingLamp01A.DropTags.Value);
    }

    [Fact]
    public void Draped_debris_recipes_are_non_droppable_and_leave_drop_tags_null()
    {
        ExtractedOutpostFurnitureRecipeBatch3Definition[] debrisRecipes =
        [
            ExtractedOutpostFurnitureRecipesBatch3.DebrisDraped01,
            ExtractedOutpostFurnitureRecipesBatch3.DebrisDraped02,
            ExtractedOutpostFurnitureRecipesBatch3.DebrisDraped03,
            ExtractedOutpostFurnitureRecipesBatch3.DebrisDraped04,
            ExtractedOutpostFurnitureRecipesBatch3.DebrisDraped05,
            ExtractedOutpostFurnitureRecipesBatch3.DebrisDraped06,
        ];

        Assert.All(debrisRecipes, item =>
        {
            Assert.False(item.CanDrop);
            Assert.Null(item.DropTags);
        });

        Assert.Equal("DialogueBucketParameter.Item.Recipe.Furniture.DrapedDebrisA", ExtractedOutpostFurnitureRecipesBatch3.DebrisDraped01.DialogueObjectTag);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.Furniture.DrapedDebrisB", ExtractedOutpostFurnitureRecipesBatch3.DebrisDraped02.DialogueObjectTag);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.Furniture.DrapedDebrisC", ExtractedOutpostFurnitureRecipesBatch3.DebrisDraped03.DialogueObjectTag);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.Furniture.DrapedDebrisE", ExtractedOutpostFurnitureRecipesBatch3.DebrisDraped04.DialogueObjectTag);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.Furniture.DrapedDebrisF", ExtractedOutpostFurnitureRecipesBatch3.DebrisDraped05.DialogueObjectTag);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.Furniture.DrapedDebrisG", ExtractedOutpostFurnitureRecipesBatch3.DebrisDraped06.DialogueObjectTag);
    }
}
