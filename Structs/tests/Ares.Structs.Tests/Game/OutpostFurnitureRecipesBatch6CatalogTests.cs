using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OutpostFurnitureRecipesBatch6CatalogTests
{
    [Fact]
    public void Catalog_contains_the_ten_extracted_furniture_recipes_with_shared_defaults()
    {
        Assert.Equal(10, OutpostFurnitureRecipesBatch6Catalog.All.Length);

        foreach (OutpostFurnitureRecipeBatch6Entry entry in OutpostFurnitureRecipesBatch6Catalog.All)
        {
            Assert.Equal(18, entry.ItemCategory);
            Assert.Equal(6, entry.Purpose);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Null(entry.Weight);
            Assert.Null(entry.MaxStackCount);
            Assert.Equal(["Inventory.ItemType.Recipe.OutpostFurniture"], entry.InventoryItemTypeTags);
            Assert.Equal(["Online.Release.2.0"], entry.Tags);
            Assert.Contains("Item.Drop.Type.FurnitureDesigns", entry.DropTags);
            Assert.Equal("/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A", entry.DefaultPickupMesh);
            Assert.StartsWith("/Game/Pioneer/Items/Outpost/FurnitureRecipes/", entry.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", entry.ItemClass, StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(entry.DialogueObjectTag));
        }
    }

    [Fact]
    public void Only_printed_fabric_chair_sets_can_drop_false()
    {
        OutpostFurnitureRecipeBatch6Entry[] nonDrop =
        [
            .. OutpostFurnitureRecipesBatch6Catalog.All.Where(entry => entry.CanDrop == false),
        ];

        OutpostFurnitureRecipeBatch6Entry only = Assert.Single(nonDrop);
        Assert.Same(OutpostFurnitureRecipesBatch6Catalog.ResSofa01Y150APatterns, only);
        Assert.Equal("Res_Sofa_01_Y150_A_Patterns", only.AssetKey);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.Furniture.PrintedFabricChair", only.DialogueObjectTag);

        foreach (OutpostFurnitureRecipeBatch6Entry entry in OutpostFurnitureRecipesBatch6Catalog.All.Where(e => e != only))
        {
            Assert.Null(entry.CanDrop);
        }
    }

    [Fact]
    public void Rarity_tags_and_dialogue_tags_match_extraction_including_green_grometry_spelling()
    {
        Assert.Equal(["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"], OutpostFurnitureRecipesBatch6Catalog.ResCeilingLamp01A.DropTags);
        Assert.Equal(["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"], OutpostFurnitureRecipesBatch6Catalog.ResChair02A.DropTags);
        Assert.Equal(["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.01Common"], OutpostFurnitureRecipesBatch6Catalog.ResChair03A.DropTags);
        Assert.Equal(["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.02Uncommon"], OutpostFurnitureRecipesBatch6Catalog.ResDrawerMedical01A.DropTags);
        Assert.Equal(["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"], OutpostFurnitureRecipesBatch6Catalog.ResDrawer01A.DropTags);
        Assert.Equal(["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.05Legendary"], OutpostFurnitureRecipesBatch6Catalog.ResPiano01A.DropTags);
        Assert.Equal(["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.02Uncommon"], OutpostFurnitureRecipesBatch6Catalog.ResSofa01Y150A.DropTags);
        Assert.Equal(["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"], OutpostFurnitureRecipesBatch6Catalog.ResSofa01Y150APatterns.DropTags);
        Assert.Equal(["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"], OutpostFurnitureRecipesBatch6Catalog.ResSofa01Y150APatternsGeo.DropTags);

        OutpostFurnitureRecipeBatch6Entry green = OutpostFurnitureRecipesBatch6Catalog.ResSofa01Y150APatternsGreenGrometry;
        Assert.Equal("Res_Sofa_01_Y150_A_Patterns_Green_Grometry", green.AssetKey);
        Assert.Equal("DialogueBucketParameter.Item.Recipe.Furniture.GreenGeometricChair", green.DialogueObjectTag);
        Assert.Equal(["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"], green.DropTags);
    }
}
