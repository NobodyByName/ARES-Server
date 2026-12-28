using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies extracted batch-4 item-skin recipe definitions and explicit null handling for absent/unresolved fields.</summary>
public sealed class ExtractedRecipesBatch4CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_item_skin_recipes_with_shared_metadata_and_null_absent_fields()
    {
        Assert.Equal(10, ExtractedRecipesBatch4Catalog.All.Length);
        Assert.Equal(10, ExtractedRecipesBatch4Catalog.All.Select(r => r.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch4Catalog.All.Select(r => r.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedRecipesBatch4Catalog.All.Select(r => r.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedRecipesBatch4Catalog.All, r =>
        {
            Assert.Equal(18, r.ItemCategory);
            Assert.Equal(2, r.DevelopmentAvailability);
            Assert.Equal("DialogueBucketParameter.Item.Recipe.ItemSkin", r.DialogueObjectTag);
            Assert.EndsWith("/SM_StencilParts_01_A.SM_StencilParts_01_A", r.DefaultPickupMesh, StringComparison.Ordinal);
            Assert.Equal(["Inventory.ItemType.Recipe.ItemSkin"], r.InventoryItemTypeTags);
            Assert.Contains("ItemSkin.ItemType.Recipe", r.Tags);
            Assert.Null(r.Weight);
            Assert.Null(r.Purpose);
            Assert.Null(r.MaxStackCount);
            Assert.Null(r.PickupEffectsPath);
            Assert.Null(r.DropEffectsPath);
            Assert.Null(r.PersistenceDataAssetPath);
            Assert.Null(r.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Can_drop_and_stencil_drop_tags_match_extracted_assets()
    {
        Assert.Null(ExtractedRecipesBatch4Catalog.OrganicIsland.CanDrop);
        Assert.Equal(["Item.Drop.Type.Stencil", "Item.Drop.Rarity.03Rare"], ExtractedRecipesBatch4Catalog.OrganicIsland.DropTags);

        Assert.Null(ExtractedRecipesBatch4Catalog.Tortoise01.CanDrop);
        Assert.Equal(["Item.Drop.Rarity.04Epic", "Item.Drop.Type.Stencil"], ExtractedRecipesBatch4Catalog.Tortoise01.DropTags);
        Assert.Contains("ItemSkin.Identity.Tortoiseshell", ExtractedRecipesBatch4Catalog.Tortoise01.Tags);

        ExtractedRecipeBatch4Definition[] nonDroppable =
        [
            ExtractedRecipesBatch4Catalog.Outlander,
            ExtractedRecipesBatch4Catalog.RelicTerracotta,
            ExtractedRecipesBatch4Catalog.Renzo,
            ExtractedRecipesBatch4Catalog.RustScrape,
            ExtractedRecipesBatch4Catalog.ShrineViridian,
            ExtractedRecipesBatch4Catalog.StationMaster,
            ExtractedRecipesBatch4Catalog.Theraphosa,
            ExtractedRecipesBatch4Catalog.Yeti,
        ];
        Assert.All(nonDroppable, r =>
        {
            Assert.False(r.CanDrop);
            Assert.Equal(["Item.Drop.Type.Recipe.ItemSkin"], r.DropTags);
        });
    }

    [Fact]
    public void Material_overrides_are_present_on_four_and_null_on_six_items()
    {
        Assert.Equal(["/Game/Pioneer/Items/Recipes/ItemSkin_OrganicIsland/MI_OrganicIslandStencil.MI_OrganicIslandStencil"], ExtractedRecipesBatch4Catalog.OrganicIsland.MaterialOverrides!.Value);
        Assert.Equal(["/Game/Pioneer/Items/Recipes/ItemSkin_Outlander/MI_OutlanderStencil.MI_OutlanderStencil"], ExtractedRecipesBatch4Catalog.Outlander.MaterialOverrides!.Value);
        Assert.Equal(["/Game/Pioneer/Items/Recipes/ItemSkin_Renzo/MI_RenzoStencil.MI_RenzoStencil"], ExtractedRecipesBatch4Catalog.Renzo.MaterialOverrides!.Value);
        Assert.Equal(["/Game/Pioneer/Items/Recipes/Shared/StencilParts_01/MI_TortoiseStencil_01_A.MI_TortoiseStencil_01_A"], ExtractedRecipesBatch4Catalog.Tortoise01.MaterialOverrides!.Value);

        ExtractedRecipeBatch4Definition[] withoutOverrides =
        [
            ExtractedRecipesBatch4Catalog.RelicTerracotta,
            ExtractedRecipesBatch4Catalog.RustScrape,
            ExtractedRecipesBatch4Catalog.ShrineViridian,
            ExtractedRecipesBatch4Catalog.StationMaster,
            ExtractedRecipesBatch4Catalog.Theraphosa,
            ExtractedRecipesBatch4Catalog.Yeti,
        ];
        Assert.All(withoutOverrides, r => Assert.Null(r.MaterialOverrides));
    }
}
