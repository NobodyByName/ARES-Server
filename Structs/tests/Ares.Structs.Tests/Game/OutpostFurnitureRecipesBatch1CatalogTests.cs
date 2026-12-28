using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OutpostFurnitureRecipesBatch1CatalogTests
{
    [Fact]
    public void All_contains_ten_unique_extracted_outpost_furniture_recipes()
    {
        Assert.Equal(10, OutpostFurnitureRecipesBatch1Catalog.All.Length);
        Assert.Equal(10, OutpostFurnitureRecipesBatch1Catalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, OutpostFurnitureRecipesBatch1Catalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());
        Assert.All(OutpostFurnitureRecipesBatch1Catalog.All, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/Outpost/FurnitureRecipes/", e.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemClass, StringComparison.Ordinal);
            Assert.Equal("/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A", e.DefaultPickupMesh);
            Assert.Equal(18, e.ItemCategory);
            Assert.Equal(6, e.Purpose);
            Assert.Equal(2, e.DevelopmentAvailability);
            Assert.Null(e.Weight);
            Assert.Null(e.MaxStackCount);
            Assert.Null(e.EquipTimeSeconds);
            Assert.Null(e.UnequipTimeSeconds);
            Assert.Contains("Item.Drop.Type.FurnitureDesigns", e.DropTags);
        });
    }

    [Fact]
    public void CanDrop_and_release_tags_match_extracted_values()
    {
        Assert.False(OutpostFurnitureRecipesBatch1Catalog.AlpineWardrobe01.CanDrop);
        Assert.False(OutpostFurnitureRecipesBatch1Catalog.AntiqueItalianSofa01A.CanDrop);
        Assert.False(OutpostFurnitureRecipesBatch1Catalog.BarTable01A.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch1Catalog.BarStool01A.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch1Catalog.BirdCageProjectTable01A.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch1Catalog.BirdCageProjectTable02A.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch1Catalog.CaLampFloor02A.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch1Catalog.CafeteriaTable01A.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch1Catalog.CastIronStove.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch1Catalog.ChambersBedTable01A.CanDrop);

        Assert.Equal(["Online.Release.2.9"], OutpostFurnitureRecipesBatch1Catalog.AntiqueItalianSofa01A.Tags);
        Assert.Equal(["Online.Release.2.9"], OutpostFurnitureRecipesBatch1Catalog.CastIronStove.Tags);
        Assert.Contains("Item.Drop.Rarity.04Epic", OutpostFurnitureRecipesBatch1Catalog.AlpineWardrobe01.DropTags);
        Assert.Contains("Item.Drop.Rarity.03Rare", OutpostFurnitureRecipesBatch1Catalog.ChambersBedTable01A.DropTags);
        Assert.Contains("Item.Drop.Rarity.01Common", OutpostFurnitureRecipesBatch1Catalog.CafeteriaTable01A.DropTags);
    }
}
