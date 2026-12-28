using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OutpostFurnitureRecipesBatch5CatalogTests
{
    private const string SharedPickupMesh =
        "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A";

    [Fact]
    public void Catalog_contains_all_ten_distinct_recipes()
    {
        Assert.Equal(10, OutpostFurnitureRecipesBatch5Catalog.All.Length);
        Assert.Equal(10, OutpostFurnitureRecipesBatch5Catalog.All.Select(static x => x.Name).Distinct().Count());
        Assert.Equal(10, OutpostFurnitureRecipesBatch5Catalog.All.Select(static x => x.DataAssetPackage).Distinct().Count());
        Assert.Equal(10, OutpostFurnitureRecipesBatch5Catalog.All.Select(static x => x.DialogueObjectTag).Distinct().Count());
    }

    [Fact]
    public void All_entries_match_shared_cooked_metadata_and_leave_absent_fields_null()
    {
        foreach (OutpostFurnitureRecipeBatch5Definition item in OutpostFurnitureRecipesBatch5Catalog.All)
        {
            Assert.True(item.DataAssetReadComplete);
            Assert.Equal(SharedPickupMesh, item.DefaultPickupMesh);
            Assert.Equal(18, item.ItemCategory);
            Assert.Equal(6, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(-5, item.PickupEffectsImport);
            Assert.Equal(-4, item.DropEffectsImport);
            Assert.Equal(-13, item.PersistenceDataAssetImport);
            Assert.Equal(["Online.Release.2.0"], item.Tags);
            Assert.Equal(["Inventory.ItemType.Recipe.OutpostFurniture"], item.InventoryItemTypeTags);
            Assert.Null(item.Weight);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Theory]
    [InlineData("RaiderDen_Bed_01", "DialogueBucketParameter.Item.Recipe.Furniture.BatteredDenBed")]
    [InlineData("RaiderDen_Bed_02", "DialogueBucketParameter.Item.Recipe.Furniture.SturdyDenBed")]
    [InlineData("RaiderDen_Bed_03", "DialogueBucketParameter.Item.Recipe.Furniture.PolishedDenBed")]
    [InlineData("RaiderDen_Bed_04", "DialogueBucketParameter.Item.Recipe.Furniture.OrnateDenBed")]
    [InlineData("RaiderDen_Shelves_01", "DialogueBucketParameter.Item.Recipe.Furniture.BatteredDenShelf")]
    [InlineData("RaiderDen_Shelves_02", "DialogueBucketParameter.Item.Recipe.Furniture.SturdyDenShelf")]
    [InlineData("RaiderDen_Shelves_03", "DialogueBucketParameter.Item.Recipe.Furniture.PolishedDenShelf")]
    [InlineData("RaiderDen_Shelves_04", "DialogueBucketParameter.Item.Recipe.Furniture.OrnateDenShelf")]
    public void Raider_den_recipes_set_can_drop_false_and_omit_drop_tags(string name, string expectedDialogueTag)
    {
        OutpostFurnitureRecipeBatch5Definition item =
            OutpostFurnitureRecipesBatch5Catalog.All.Single(x => x.Name == name);

        Assert.False(item.CanDrop);
        Assert.Null(item.DropTags);
        Assert.Equal(112, item.SerialSize);
        Assert.Equal(expectedDialogueTag, item.DialogueObjectTag);
    }

    [Theory]
    [InlineData("RST_Table_01_A", "Item.Drop.Rarity.03Rare", "DialogueBucketParameter.Item.Recipe.Furniture.RestaurantTable")]
    [InlineData("Res_Armchair_01_A", "Item.Drop.Rarity.05Legendary", "DialogueBucketParameter.Item.Recipe.Furniture.StudyArmchair")]
    public void Droppable_recipes_have_expected_rarity_tags_and_unset_can_drop(
        string name,
        string expectedRarityTag,
        string expectedDialogueTag)
    {
        OutpostFurnitureRecipeBatch5Definition item =
            OutpostFurnitureRecipesBatch5Catalog.All.Single(x => x.Name == name);

        Assert.Null(item.CanDrop);
        Assert.NotNull(item.DropTags);
        Assert.Equal(["Item.Drop.Type.FurnitureDesigns", expectedRarityTag], item.DropTags.Value);
        Assert.Equal(expectedDialogueTag, item.DialogueObjectTag);
        Assert.Equal(129, item.SerialSize);
    }
}
