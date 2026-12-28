using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OutpostFurnitureRecipesBatch4CatalogTests
{
    [Fact]
    public void All_contains_ten_unique_extracted_outpost_furniture_recipes()
    {
        Assert.Equal(10, OutpostFurnitureRecipesBatch4Catalog.All.Length);
        Assert.Equal(10, OutpostFurnitureRecipesBatch4Catalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, OutpostFurnitureRecipesBatch4Catalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());
        Assert.All(OutpostFurnitureRecipesBatch4Catalog.All, e =>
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
        });
    }

    [Fact]
    public void CanDrop_drop_tags_and_release_tags_match_extracted_values()
    {
        Assert.Null(OutpostFurnitureRecipesBatch4Catalog.GvtChair01.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch4Catalog.GvtChair02A.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch4Catalog.GvtLampCeiling01A.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch4Catalog.GvtSofa01A.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch4Catalog.GvtSofa02A.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch4Catalog.GvtSofa03A.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch4Catalog.HorChair01A.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch4Catalog.HmeStool01A.CanDrop);
        Assert.False(OutpostFurnitureRecipesBatch4Catalog.OfferingsConsole.CanDrop);
        Assert.Null(OutpostFurnitureRecipesBatch4Catalog.ProjectWinterTable01A.CanDrop);

        Assert.Null(OutpostFurnitureRecipesBatch4Catalog.OfferingsConsole.DropTags);
        Assert.Equal(["Online.Release.2.3"], OutpostFurnitureRecipesBatch4Catalog.OfferingsConsole.Tags);

        Assert.All(
            OutpostFurnitureRecipesBatch4Catalog.All.Where(e => e.AssetKey != "OfferingsConsole"),
            e =>
            {
                Assert.NotNull(e.DropTags);
                Assert.Contains("Item.Drop.Type.FurnitureDesigns", e.DropTags!.Value);
                Assert.Equal(["Online.Release.2.0"], e.Tags);
            });

        Assert.Contains("Item.Drop.Rarity.01Common", OutpostFurnitureRecipesBatch4Catalog.GvtChair01.DropTags!.Value);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", OutpostFurnitureRecipesBatch4Catalog.GvtLampCeiling01A.DropTags!.Value);
        Assert.Contains("Item.Drop.Rarity.03Rare", OutpostFurnitureRecipesBatch4Catalog.GvtSofa03A.DropTags!.Value);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", OutpostFurnitureRecipesBatch4Catalog.ProjectWinterTable01A.DropTags!.Value);
    }
}
