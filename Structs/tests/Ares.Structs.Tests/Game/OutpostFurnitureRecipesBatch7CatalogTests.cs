using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted outpost furniture design definitions in batch 7 and explicit nulls for absent fields.</summary>
public sealed class OutpostFurnitureRecipesBatch7CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_designs_with_absent_fields_null()
    {
        Assert.Equal(10, OutpostFurnitureRecipesBatch7Catalog.All.Length);
        Assert.Equal(10, OutpostFurnitureRecipesBatch7Catalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, OutpostFurnitureRecipesBatch7Catalog.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, OutpostFurnitureRecipesBatch7Catalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(OutpostFurnitureRecipesBatch7Catalog.All, item =>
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
            Assert.Contains("Item.Drop.Type.FurnitureDesigns", item.DropTags);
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
    public void Only_Res_Sofa_03_A_disables_dropping_and_preserves_epic_rarity()
    {
        Assert.False(OutpostFurnitureRecipesBatch7Catalog.Res_Sofa_03_A.CanDrop);
        Assert.Contains("Item.Drop.Rarity.04Epic", OutpostFurnitureRecipesBatch7Catalog.Res_Sofa_03_A.DropTags);

        IEnumerable<OutpostFurnitureRecipeBatch7Definition> others = OutpostFurnitureRecipesBatch7Catalog.All
            .Where(item => !string.Equals(item.Name, nameof(OutpostFurnitureRecipesBatch7Catalog.Res_Sofa_03_A), StringComparison.Ordinal));

        Assert.All(others, item => Assert.Null(item.CanDrop));
    }

    [Fact]
    public void Verbatim_Green_Grometry_spelling_and_table_rarities_match_extracted_json()
    {
        Assert.Equal(
            "Res_Sofa_01_Y300_A_Patterns_Green_Grometry",
            OutpostFurnitureRecipesBatch7Catalog.Res_Sofa_01_Y300_A_Patterns_Green_Grometry.Name);
        Assert.Contains(
            "Green_Grometry",
            OutpostFurnitureRecipesBatch7Catalog.Res_Sofa_01_Y300_A_Patterns_Green_Grometry.DataAssetPackage);
        Assert.Contains(
            "Item.Drop.Rarity.03Rare",
            OutpostFurnitureRecipesBatch7Catalog.Res_Sofa_01_Y300_A_Patterns_Green_Grometry.DropTags);

        Assert.Contains("Item.Drop.Rarity.01Common", OutpostFurnitureRecipesBatch7Catalog.Res_Table_01_A.DropTags);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", OutpostFurnitureRecipesBatch7Catalog.Res_Table_02_A.DropTags);
        Assert.Contains("Item.Drop.Rarity.03Rare", OutpostFurnitureRecipesBatch7Catalog.Res_Table_03_A.DropTags);
    }
}
