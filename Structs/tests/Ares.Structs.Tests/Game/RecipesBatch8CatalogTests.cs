using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class RecipesBatch8CatalogTests
{
    [Fact]
    public void Catalog_contains_the_ten_extracted_recipe_items_with_null_absent_fields()
    {
        Assert.Equal(10, RecipesBatch8Catalog.Items.Count);
        Assert.Equal(
            [
                "DA_Item_Recipe_Recipe_IlToro",
                "DA_Item_Recipe_Recipe_JoltMine",
                "DA_Item_Recipe_Recipe_JumpMine",
                "DA_Item_Recipe_Recipe_Jupiter",
                "DA_Item_Recipe_Recipe_LightGunParts",
                "DA_Item_Recipe_Recipe_LightweightStock",
                "DA_Item_Recipe_LootingAugmentT3CustodianRecipe",
                "DA_Item_Recipe_Recipe_LureGrenade",
                "DA_Item_Recipe_Recipe_MediumGunParts",
                "DA_Item_Recipe_Recipe_MediumLMG",
            ],
            RecipesBatch8Catalog.Items.Select(i => i.AssetName));

        foreach (RecipesBatch8ItemDefinition item in RecipesBatch8Catalog.Items)
        {
            Assert.Equal("/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A", item.DefaultPickupMesh);
            Assert.Equal(18, item.ItemCategory);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(["Inventory.ItemType.Recipe"], item.InventoryItemTypeTags);
            Assert.Null(item.Weight);
            Assert.Null(item.MaxStackCount);
            Assert.Null(item.Purpose);
            Assert.StartsWith("/Game/Pioneer/Items/Recipes/", item.DataAssetPath);
            Assert.EndsWith("_C", item.ItemClass);
        }
    }

    [Fact]
    public void Weapon_and_mine_recipes_match_extraction()
    {
        Assert.Equal("DialogueBucketParameter.Item.Recipe.IlToroRecipe", RecipesBatch8Catalog.RecipeIlToro.DialogueObjectTag);
        Assert.Null(RecipesBatch8Catalog.RecipeIlToro.CanDrop);
        Assert.Equal(["Online.Release.Base"], RecipesBatch8Catalog.RecipeIlToro.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Raider", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Low"], RecipesBatch8Catalog.RecipeIlToro.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], RecipesBatch8Catalog.RecipeIlToro.StaticLootAvoidGroups);

        Assert.Equal("DialogueBucketParameter.Item.Recipe.JoltMineRecipe", RecipesBatch8Catalog.RecipeJoltMine.DialogueObjectTag);
        Assert.Null(RecipesBatch8Catalog.RecipeJoltMine.CanDrop);
        Assert.Equal(["Online.Release.Base"], RecipesBatch8Catalog.RecipeJoltMine.Tags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Industrial", "Item.Drop.Category.Area.Mechanical", "Item.Drop.Tier.Low"], RecipesBatch8Catalog.RecipeJoltMine.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], RecipesBatch8Catalog.RecipeJoltMine.StaticLootAvoidGroups);

        Assert.Equal("DialogueBucketParameter.Item.Recipe.JumpMineRecipe", RecipesBatch8Catalog.RecipeJumpMine.DialogueObjectTag);
        Assert.Null(RecipesBatch8Catalog.RecipeJumpMine.CanDrop);
        Assert.Equal(["Online.Release.Base"], RecipesBatch8Catalog.RecipeJumpMine.Tags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Mechanical", "Item.Drop.Category.Area.Industrial", "Item.Drop.Tier.Mid"], RecipesBatch8Catalog.RecipeJumpMine.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], RecipesBatch8Catalog.RecipeJumpMine.StaticLootAvoidGroups);

        Assert.Equal("DialogueBucketParameter.Item.Recipe.JupiterRecipe", RecipesBatch8Catalog.RecipeJupiter.DialogueObjectTag);
        Assert.Null(RecipesBatch8Catalog.RecipeJupiter.CanDrop);
        Assert.Equal(["Online.Release.Base"], RecipesBatch8Catalog.RecipeJupiter.Tags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"], RecipesBatch8Catalog.RecipeJupiter.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe"], RecipesBatch8Catalog.RecipeJupiter.StaticLootAvoidGroups);

        Assert.Equal("DialogueBucketParameter.Item.Recipe.TorrenteRecipe", RecipesBatch8Catalog.RecipeMediumLmg.DialogueObjectTag);
        Assert.Null(RecipesBatch8Catalog.RecipeMediumLmg.CanDrop);
        Assert.Equal(["Online.Release.Base"], RecipesBatch8Catalog.RecipeMediumLmg.Tags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Raider", "Item.Drop.Tier.Mid"], RecipesBatch8Catalog.RecipeMediumLmg.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], RecipesBatch8Catalog.RecipeMediumLmg.StaticLootAvoidGroups);
    }

    [Fact]
    public void Parts_stock_augment_and_lure_grenade_recipes_match_extraction()
    {
        Assert.Equal("DialogueBucketParameter.Item.Recipe.LightGunPartsRecipe", RecipesBatch8Catalog.RecipeLightGunParts.DialogueObjectTag);
        Assert.Null(RecipesBatch8Catalog.RecipeLightGunParts.CanDrop);
        Assert.Equal(["Online.Release.Base"], RecipesBatch8Catalog.RecipeLightGunParts.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Raider", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Low"], RecipesBatch8Catalog.RecipeLightGunParts.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], RecipesBatch8Catalog.RecipeLightGunParts.StaticLootAvoidGroups);

        Assert.Equal("DialogueBucketParameter.Item.Recipe.LightweightStockRecipe", RecipesBatch8Catalog.RecipeLightweightStock.DialogueObjectTag);
        Assert.Null(RecipesBatch8Catalog.RecipeLightweightStock.CanDrop);
        Assert.Equal(["Online.Release.Base"], RecipesBatch8Catalog.RecipeLightweightStock.Tags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Tier.High"], RecipesBatch8Catalog.RecipeLightweightStock.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe"], RecipesBatch8Catalog.RecipeLightweightStock.StaticLootAvoidGroups);

        Assert.Equal("DialogueBucketParameter.Item.Recipe.Augment", RecipesBatch8Catalog.LootingAugmentT3CustodianRecipe.DialogueObjectTag);
        Assert.Null(RecipesBatch8Catalog.LootingAugmentT3CustodianRecipe.CanDrop);
        Assert.Equal(["Online.Release.1.13"], RecipesBatch8Catalog.LootingAugmentT3CustodianRecipe.Tags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Category.Area.Medical", "Item.Drop.Category.Area.Security", "Item.Drop.Tier.Mid"], RecipesBatch8Catalog.LootingAugmentT3CustodianRecipe.DropTags);
        Assert.Null(RecipesBatch8Catalog.LootingAugmentT3CustodianRecipe.StaticLootAvoidGroups);

        Assert.Equal("DialogueBucketParameter.Item.Recipe.LureGrenadeRecipe", RecipesBatch8Catalog.RecipeLureGrenade.DialogueObjectTag);
        Assert.False(RecipesBatch8Catalog.RecipeLureGrenade.CanDrop);
        Assert.Equal(["Online.Release.Base"], RecipesBatch8Catalog.RecipeLureGrenade.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Electrical", "Item.Drop.Category.Area.Technological", "Item.Drop.Type.Recipe"], RecipesBatch8Catalog.RecipeLureGrenade.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], RecipesBatch8Catalog.RecipeLureGrenade.StaticLootAvoidGroups);

        Assert.Equal("DialogueBucketParameter.Item.Recipe.MediumGunPartsRecipe", RecipesBatch8Catalog.RecipeMediumGunParts.DialogueObjectTag);
        Assert.Null(RecipesBatch8Catalog.RecipeMediumGunParts.CanDrop);
        Assert.Equal(["Online.Release.Base"], RecipesBatch8Catalog.RecipeMediumGunParts.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Raider", "Item.Drop.Type.Recipe", "Item.Drop.Tier.Low"], RecipesBatch8Catalog.RecipeMediumGunParts.DropTags);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], RecipesBatch8Catalog.RecipeMediumGunParts.StaticLootAvoidGroups);
    }
}
