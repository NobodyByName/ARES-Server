using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted item skin recipe definitions in batch 3 and explicit nulls for absent fields.</summary>
public sealed class ExtractedItemSkinRecipesBatch3Tests
{
    [Fact]
    public void All_contains_ten_distinct_recipes_with_absent_fields_null()
    {
        Assert.Equal(10, ExtractedItemSkinRecipesBatch3.All.Length);
        Assert.Equal(10, ExtractedItemSkinRecipesBatch3.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedItemSkinRecipesBatch3.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedItemSkinRecipesBatch3.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedItemSkinRecipesBatch3.All, item =>
        {
            Assert.Equal(18, item.ItemCategory);
            Assert.Null(item.Purpose);
            Assert.Null(item.Weight);
            Assert.Null(item.MaxStackCount);
            Assert.Null(item.RecipeDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal("DialogueBucketParameter.Item.Recipe.ItemSkin", item.DialogueObjectTag);
            Assert.Equal("/Game/Pioneer/Items/Recipes/Shared/StencilParts_01/SM_StencilParts_01_A.SM_StencilParts_01_A", item.DefaultPickupMesh);
            Assert.Equal(["Inventory.ItemType.Recipe.ItemSkin"], item.InventoryItemTypeTags);
            Assert.Contains("ItemSkin.ItemType.Recipe", item.Tags);
            Assert.Equal(-13, item.PersistenceDataAssetImport);
            Assert.Equal(-5, item.PickupEffectsImport);
            Assert.Equal(-4, item.DropEffectsImport);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Non_droppable_recipes_match_extracted_flags_and_material_overrides()
    {
        ItemSkinRecipeBatch3Definition[] nonDroppable =
        [
            ExtractedItemSkinRecipesBatch3.Bells,
            ExtractedItemSkinRecipesBatch3.Fulgurite,
            ExtractedItemSkinRecipesBatch3.GreasedIndex,
        ];

        Assert.All(nonDroppable, item =>
        {
            Assert.False(item.CanDrop);
            Assert.Equal(["Item.Drop.Type.Recipe.ItemSkin"], item.DropTags);
        });

        Assert.Equal("/Game/Pioneer/Items/Recipes/ItemSkin_Bells/MI_BellsStencil.MI_BellsStencil", ExtractedItemSkinRecipesBatch3.Bells.MaterialOverridePath);
        Assert.Null(ExtractedItemSkinRecipesBatch3.Fulgurite.MaterialOverridePath);
        Assert.Null(ExtractedItemSkinRecipesBatch3.GreasedIndex.MaterialOverridePath);
        Assert.Contains("Online.Release.2.9", ExtractedItemSkinRecipesBatch3.Fulgurite.Tags);
        Assert.Contains("Online.Release.2.6", ExtractedItemSkinRecipesBatch3.GreasedIndex.Tags);
    }

    [Fact]
    public void Stencil_drop_recipes_match_extracted_rarities_and_material_overrides()
    {
        ItemSkinRecipeBatch3Definition[] stencils =
        [
            ExtractedItemSkinRecipesBatch3.CommonBlue,
            ExtractedItemSkinRecipesBatch3.CommonGreen,
            ExtractedItemSkinRecipesBatch3.CommonRed,
            ExtractedItemSkinRecipesBatch3.CommonYellow,
            ExtractedItemSkinRecipesBatch3.Corto01,
            ExtractedItemSkinRecipesBatch3.DustStrokeCamo,
            ExtractedItemSkinRecipesBatch3.MuralTree,
        ];

        Assert.All(stencils, item =>
        {
            Assert.Null(item.CanDrop);
            Assert.NotNull(item.MaterialOverridePath);
            Assert.Contains("Item.Drop.Type.Stencil", item.DropTags);
        });

        Assert.Contains("Item.Drop.Rarity.02Uncommon", ExtractedItemSkinRecipesBatch3.CommonBlue.DropTags);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", ExtractedItemSkinRecipesBatch3.CommonGreen.DropTags);
        Assert.Contains("Online.Release.2.6", ExtractedItemSkinRecipesBatch3.CommonGreen.Tags);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", ExtractedItemSkinRecipesBatch3.CommonRed.DropTags);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", ExtractedItemSkinRecipesBatch3.CommonYellow.DropTags);
        Assert.Contains("Item.Drop.Rarity.04Epic", ExtractedItemSkinRecipesBatch3.Corto01.DropTags);
        Assert.Contains("Item.Drop.Rarity.03Rare", ExtractedItemSkinRecipesBatch3.DustStrokeCamo.DropTags);
        Assert.Contains("Item.Drop.Rarity.03Rare", ExtractedItemSkinRecipesBatch3.MuralTree.DropTags);
    }
}
