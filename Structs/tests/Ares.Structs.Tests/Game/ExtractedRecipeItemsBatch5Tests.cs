using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted recipe item definitions in batch 5 and explicit nulls for absent fields.</summary>
public sealed class ExtractedRecipeItemsBatch5Tests
{
    [Fact]
    public void All_contains_ten_distinct_recipes_with_absent_fields_null()
    {
        Assert.Equal(10, ExtractedRecipeItemsBatch5.All.Length);
        Assert.Equal(10, ExtractedRecipeItemsBatch5.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipeItemsBatch5.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipeItemsBatch5.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedRecipeItemsBatch5.All, item =>
        {
            Assert.Equal(18, item.ItemCategory);
            Assert.Null(item.Purpose);
            Assert.Null(item.Weight);
            Assert.Null(item.MaxStackCount);
            Assert.Null(item.RecipeDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal("/Game/Pioneer/Items/Recipes/Shared/SM_Recipes_01_A.SM_Recipes_01_A", item.DefaultPickupMesh);
            Assert.Equal(["Inventory.ItemType.Recipe"], item.InventoryItemTypeTags);
            Assert.Contains("Item.Drop.Type.Recipe", item.DropTags);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Non_droppable_recipes_match_extracted_flags_and_imports()
    {
        RecipeItemBatch5Definition[] nonDroppable =
        [
            ExtractedRecipeItemsBatch5.LoneWolfRecipe,
            ExtractedRecipeItemsBatch5.PoweredDescenderRecipe,
            ExtractedRecipeItemsBatch5.Recipe_AntiARCLauncher,
            ExtractedRecipeItemsBatch5.Recipe_AssaultRifleBurst,
            ExtractedRecipeItemsBatch5.Recipe_AssaultRifleLowTier,
        ];

        Assert.All(nonDroppable, item => Assert.False(item.CanDrop));

        Assert.Equal(-13, ExtractedRecipeItemsBatch5.LoneWolfRecipe.PersistenceDataAssetImport);
        Assert.Equal(-5, ExtractedRecipeItemsBatch5.LoneWolfRecipe.PickupEffectsImport);
        Assert.Equal(-4, ExtractedRecipeItemsBatch5.LoneWolfRecipe.DropEffectsImport);
        Assert.Contains("Online.Release.1.2", ExtractedRecipeItemsBatch5.LoneWolfRecipe.Tags);

        Assert.Contains("Online.Release.1.26", ExtractedRecipeItemsBatch5.PoweredDescenderRecipe.Tags);

        Assert.Equal(-7, ExtractedRecipeItemsBatch5.Recipe_AntiARCLauncher.PersistenceDataAssetImport);
        Assert.Null(ExtractedRecipeItemsBatch5.Recipe_AntiARCLauncher.PickupEffectsImport);
        Assert.Null(ExtractedRecipeItemsBatch5.Recipe_AntiARCLauncher.DropEffectsImport);

        Assert.Equal(-7, ExtractedRecipeItemsBatch5.Recipe_AssaultRifleBurst.PersistenceDataAssetImport);
        Assert.Null(ExtractedRecipeItemsBatch5.Recipe_AssaultRifleBurst.PickupEffectsImport);
        Assert.Null(ExtractedRecipeItemsBatch5.Recipe_AssaultRifleBurst.DropEffectsImport);
        Assert.Contains("Item.Drop.Category.Area.Raider", ExtractedRecipeItemsBatch5.Recipe_AssaultRifleBurst.DropTags);

        Assert.Equal(-11, ExtractedRecipeItemsBatch5.Recipe_AssaultRifleLowTier.PersistenceDataAssetImport);
        Assert.Equal(-4, ExtractedRecipeItemsBatch5.Recipe_AssaultRifleLowTier.PickupEffectsImport);
        Assert.Null(ExtractedRecipeItemsBatch5.Recipe_AssaultRifleLowTier.DropEffectsImport);
    }

    [Fact]
    public void Droppable_recipes_match_extracted_drop_tags_and_avoid_groups()
    {
        RecipeItemBatch5Definition[] droppable =
        [
            ExtractedRecipeItemsBatch5.LauncherAntiARCSingleShot01Recipe,
            ExtractedRecipeItemsBatch5.LootingAgumentIIIDBNORecipe,
            ExtractedRecipeItemsBatch5.Recipe_AngledGrip_02,
            ExtractedRecipeItemsBatch5.Recipe_AngledGrip_03,
            ExtractedRecipeItemsBatch5.Recipe_Anvil,
        ];

        Assert.All(droppable, item => Assert.Null(item.CanDrop));

        Assert.Null(ExtractedRecipeItemsBatch5.LauncherAntiARCSingleShot01Recipe.StaticLootAvoidGroups);
        Assert.Contains("Online.Release.1.29", ExtractedRecipeItemsBatch5.LauncherAntiARCSingleShot01Recipe.Tags);

        Assert.Null(ExtractedRecipeItemsBatch5.LootingAgumentIIIDBNORecipe.StaticLootAvoidGroups);
        Assert.Contains("Item.Drop.Category.Area.Medical", ExtractedRecipeItemsBatch5.LootingAgumentIIIDBNORecipe.DropTags);
        Assert.Contains("Item.Drop.Category.Area.Security", ExtractedRecipeItemsBatch5.LootingAgumentIIIDBNORecipe.DropTags);

        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], ExtractedRecipeItemsBatch5.Recipe_AngledGrip_02.StaticLootAvoidGroups);
        Assert.Equal(["Item.Drop.Type.Recipe"], ExtractedRecipeItemsBatch5.Recipe_AngledGrip_03.StaticLootAvoidGroups);
        Assert.Equal(-7, ExtractedRecipeItemsBatch5.Recipe_AngledGrip_03.PersistenceDataAssetImport);
        Assert.Null(ExtractedRecipeItemsBatch5.Recipe_AngledGrip_03.PickupEffectsImport);
        Assert.Null(ExtractedRecipeItemsBatch5.Recipe_AngledGrip_03.DropEffectsImport);
        Assert.Equal(["Item.Drop.Type.Recipe", "Item.Drop.Type.Equipment"], ExtractedRecipeItemsBatch5.Recipe_Anvil.StaticLootAvoidGroups);
    }
}
