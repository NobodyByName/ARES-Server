using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ExtractedOutpostFurnitureRecipesBatch2Tests
{
    private const string SharedPickupMesh =
        "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A";

    [Fact]
    public void Catalog_contains_all_ten_distinct_recipes()
    {
        Assert.Equal(10, ExtractedOutpostFurnitureRecipesBatch2.All.Length);
        Assert.Equal(10, ExtractedOutpostFurnitureRecipesBatch2.All.Select(static x => x.Name).Distinct().Count());
        Assert.Equal(10, ExtractedOutpostFurnitureRecipesBatch2.All.Select(static x => x.DataAssetPackage).Distinct().Count());
        Assert.Equal(10, ExtractedOutpostFurnitureRecipesBatch2.All.Select(static x => x.DialogueObjectTag).Distinct().Count());
    }

    [Fact]
    public void All_entries_match_shared_cooked_metadata_and_leave_absent_fields_null()
    {
        foreach (ExtractedOutpostFurnitureRecipeBatch2Definition item in ExtractedOutpostFurnitureRecipesBatch2.All)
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

    [Fact]
    public void Chambers_shelf_sets_can_drop_false_and_omits_drop_tags()
    {
        ExtractedOutpostFurnitureRecipeBatch2Definition shelf = ExtractedOutpostFurnitureRecipesBatch2.ChambersShelf01A;
        Assert.False(shelf.CanDrop);
        Assert.Null(shelf.DropTags);
        Assert.Equal(112, shelf.SerialSize);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.Furniture.ChambersShelf", shelf.DialogueObjectTag);
    }

    [Theory]
    [InlineData("Chambers_Lamp_01_A", "Item.Drop.Rarity.02Uncommon")]
    [InlineData("Chandelier_01_A", "Item.Drop.Rarity.05Legendary")]
    [InlineData("Cmr_Chair_01_A", "Item.Drop.Rarity.01Common")]
    [InlineData("Cmr_Chair_03_A", "Item.Drop.Rarity.01Common")]
    [InlineData("Cmr_CupboardCafe_01_A", "Item.Drop.Rarity.02Uncommon")]
    [InlineData("Cmr_LampCeiling_01_A", "Item.Drop.Rarity.03Rare")]
    [InlineData("Cmr_Shelf_03_A", "Item.Drop.Rarity.03Rare")]
    [InlineData("Cmr_Sofa_03_A", "Item.Drop.Rarity.04Epic")]
    [InlineData("Cmr_Table_02_A", "Item.Drop.Rarity.04Epic")]
    public void Droppable_recipes_have_expected_rarity_tags_and_unset_can_drop(string name, string expectedRarityTag)
    {
        ExtractedOutpostFurnitureRecipeBatch2Definition item =
            ExtractedOutpostFurnitureRecipesBatch2.All.Single(x => x.Name == name);

        Assert.Null(item.CanDrop);
        Assert.NotNull(item.DropTags);
        Assert.Equal(["Item.Drop.Type.FurnitureDesigns", expectedRarityTag], item.DropTags.Value);
        Assert.Equal(129, item.SerialSize);
    }
}
