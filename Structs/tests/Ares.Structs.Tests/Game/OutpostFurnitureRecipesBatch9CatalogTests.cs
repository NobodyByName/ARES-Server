using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted outpost furniture design definitions in batch 9 and explicit nulls for absent fields.</summary>
public sealed class OutpostFurnitureRecipesBatch9CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_designs_with_absent_fields_null()
    {
        Assert.Equal(10, OutpostFurnitureRecipesBatch9Catalog.All.Length);
        Assert.Equal(10, OutpostFurnitureRecipesBatch9Catalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, OutpostFurnitureRecipesBatch9Catalog.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, OutpostFurnitureRecipesBatch9Catalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(OutpostFurnitureRecipesBatch9Catalog.All, item =>
        {
            Assert.Equal(18, item.ItemCategory);
            Assert.Equal(6, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.Weight);
            Assert.Null(item.MaxStackCount);
            Assert.Null(item.RecipeDataAsset);
            Assert.Equal("/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A", item.DefaultPickupMesh);
            Assert.Equal(["Inventory.ItemType.Recipe.OutpostFurniture"], item.InventoryItemTypeTags);
            Assert.Equal(["Online.Release.2.0"], item.Tags);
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
    public void Non_droppable_designs_and_null_drop_tags_match_extracted_json()
    {
        Assert.False(OutpostFurnitureRecipesBatch9Catalog.SM_Wrh_Desk_01_A.CanDrop);
        Assert.NotNull(OutpostFurnitureRecipesBatch9Catalog.SM_Wrh_Desk_01_A.DropTags);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", OutpostFurnitureRecipesBatch9Catalog.SM_Wrh_Desk_01_A.DropTags.Value);

        Assert.False(OutpostFurnitureRecipesBatch9Catalog.Stash_01_A.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch9Catalog.Stash_01_A.DropTags);

        Assert.False(OutpostFurnitureRecipesBatch9Catalog.Stash_01_B.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch9Catalog.Stash_01_B.DropTags);
    }

    [Fact]
    public void Droppable_designs_preserve_unset_can_drop_and_rarities()
    {
        OutpostFurnitureRecipeBatch9Definition[] uncommon =
        [
            OutpostFurnitureRecipesBatch9Catalog.SM_Rsr_Cabinet_M_02_X100cm_A,
            OutpostFurnitureRecipesBatch9Catalog.SM_Rsr_Cabinet_M_02_X200cm_A,
            OutpostFurnitureRecipesBatch9Catalog.Sct_Chair_01_A,
            OutpostFurnitureRecipesBatch9Catalog.Shelves_02_A,
            OutpostFurnitureRecipesBatch9Catalog.Shelves_02_B,
        ];

        Assert.All(uncommon, item =>
        {
            Assert.Null(item.CanDrop);
            Assert.NotNull(item.DropTags);
            Assert.Contains("Item.Drop.Type.FurnitureDesigns", item.DropTags.Value);
            Assert.Contains("Item.Drop.Rarity.02Uncommon", item.DropTags.Value);
        });

        OutpostFurnitureRecipeBatch9Definition[] epic =
        [
            OutpostFurnitureRecipesBatch9Catalog.Sofa_01_A,
            OutpostFurnitureRecipesBatch9Catalog.South_Forest_Bush_Holly_01_C,
        ];

        Assert.All(epic, item =>
        {
            Assert.Null(item.CanDrop);
            Assert.NotNull(item.DropTags);
            Assert.Contains("Item.Drop.Type.FurnitureDesigns", item.DropTags.Value);
            Assert.Contains("Item.Drop.Rarity.04Epic", item.DropTags.Value);
        });
    }
}
