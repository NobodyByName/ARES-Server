using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OutpostFurnitureRecipesFinalBatchCatalogTests
{
    [Fact]
    public void Catalog_contains_the_final_thirteen_outpost_furniture_recipes()
    {
        Assert.Equal(13, OutpostFurnitureRecipesFinalBatchCatalog.Items.Count);
        Assert.Equal(13, OutpostFurnitureRecipesFinalBatchCatalog.ByTechnicalName.Count);

        string[] expectedNames =
        [
            "Stash_01_C",
            "Stash_01_D",
            "VenetianDresser_01_A",
            "Wardrobe_01_B",
            "Wardrobe_01_C",
            "Wardrobe_01_D",
            "WeaponDisplay_01_A",
            "WeaponDisplay_01_B",
            "WeaponDisplay_01_C",
            "WeatherMonitor_01_Chair",
            "WeatherMonitor_01_Table",
            "Wrh_Chair_01_A",
            "Wrh_Drawers_01_A",
        ];

        foreach (string name in expectedNames)
        {
            OutpostFurnitureRecipeFinalBatchItemDefinition item = Assert.Contains(name, OutpostFurnitureRecipesFinalBatchCatalog.ByTechnicalName);
            Assert.Null(item.Weight);
            Assert.Null(item.MaxStackCount);
            Assert.Equal(18, item.ItemCategory);
            Assert.Equal(6, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(["Inventory.ItemType.Recipe.OutpostFurniture"], item.InventoryItemTypeTags);
            Assert.Equal(["Online.Release.2.0"], item.Tags);
            Assert.False(string.IsNullOrWhiteSpace(item.ItemClass));
            Assert.False(string.IsNullOrWhiteSpace(item.DialogueObjectTag));
        }
    }

    [Fact]
    public void Non_droppable_recipes_have_can_drop_false_and_null_drop_tags()
    {
        string[] nonDroppable =
        [
            "Stash_01_C",
            "Stash_01_D",
            "WeaponDisplay_01_A",
            "WeaponDisplay_01_B",
            "WeaponDisplay_01_C",
        ];

        foreach (string name in nonDroppable)
        {
            OutpostFurnitureRecipeFinalBatchItemDefinition item = OutpostFurnitureRecipesFinalBatchCatalog.ByTechnicalName[name];
            Assert.False(item.CanDrop);
            Assert.Null(item.DropTags);
        }
    }

    [Fact]
    public void Droppable_recipes_keep_can_drop_null_and_match_rarity_drop_tags()
    {
        (string Name, string RarityTag)[] expected =
        [
            ("VenetianDresser_01_A", "Item.Drop.Rarity.04Epic"),
            ("Wardrobe_01_B", "Item.Drop.Rarity.01Common"),
            ("Wardrobe_01_C", "Item.Drop.Rarity.03Rare"),
            ("Wardrobe_01_D", "Item.Drop.Rarity.04Epic"),
            ("WeatherMonitor_01_Chair", "Item.Drop.Rarity.01Common"),
            ("WeatherMonitor_01_Table", "Item.Drop.Rarity.02Uncommon"),
            ("Wrh_Chair_01_A", "Item.Drop.Rarity.01Common"),
            ("Wrh_Drawers_01_A", "Item.Drop.Rarity.02Uncommon"),
        ];

        foreach ((string name, string rarityTag) in expected)
        {
            OutpostFurnitureRecipeFinalBatchItemDefinition item = OutpostFurnitureRecipesFinalBatchCatalog.ByTechnicalName[name];
            Assert.Null(item.CanDrop);
            Assert.NotNull(item.DropTags);
            Assert.Equal(["Item.Drop.Type.FurnitureDesigns", rarityTag], item.DropTags);
        }
    }
}
