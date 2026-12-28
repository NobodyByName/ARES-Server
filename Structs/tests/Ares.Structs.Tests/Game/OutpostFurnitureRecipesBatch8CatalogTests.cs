using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OutpostFurnitureRecipesBatch8Catalog"/>.
/// </summary>
public sealed class OutpostFurnitureRecipesBatch8CatalogTests
{
    [Fact]
    public void All_ContainsAllTenExtractedItemsWithSharedMetadataAndExplicitNulls()
    {
        ImmutableArray<OutpostFurnitureRecipeBatch8Definition> all = OutpostFurnitureRecipesBatch8Catalog.All;

        Assert.Equal(10, all.Length);
        Assert.Equal(10, all.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (OutpostFurnitureRecipeBatch8Definition item in all)
        {
            Assert.Equal(18, item.ItemCategory);
            Assert.Equal(6, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(["Online.Release.2.0"], item.Tags);
            Assert.Equal(["Inventory.ItemType.Recipe.OutpostFurniture"], item.InventoryItemTypeTags);
            Assert.Equal(
                "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/SM_FurnitureRecipes_01_A.SM_FurnitureRecipes_01_A",
                item.DefaultPickupMesh);

            Assert.Null(item.MaterialOverrides);
            Assert.Null(item.CanDrop);
            Assert.Null(item.Weight);
            Assert.Null(item.MaxStackCount);
            Assert.Null(item.StaticLootAvoidGroups);
            Assert.Null(item.StaticLootPlacement);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void DropTags_MatchExtractedRarityDistribution()
    {
        Assert.Equal(7, OutpostFurnitureRecipesBatch8Catalog.All.Count(i => i.DropTags.Contains("Item.Drop.Rarity.01Common")));
        Assert.Equal(2, OutpostFurnitureRecipesBatch8Catalog.All.Count(i => i.DropTags.Contains("Item.Drop.Rarity.02Uncommon")));
        Assert.Equal(1, OutpostFurnitureRecipesBatch8Catalog.All.Count(i => i.DropTags.Contains("Item.Drop.Rarity.03Rare")));

        Assert.Equal(
            ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.02Uncommon"],
            OutpostFurnitureRecipesBatch8Catalog.RsrCabinetS02ABlue.DropTags);
        Assert.Equal(
            ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.02Uncommon"],
            OutpostFurnitureRecipesBatch8Catalog.RsrCeilingLight01A.DropTags);
        Assert.Equal(
            ["Item.Drop.Type.FurnitureDesigns", "Item.Drop.Rarity.03Rare"],
            OutpostFurnitureRecipesBatch8Catalog.SmResCloset01A.DropTags);
    }

    [Fact]
    public void DialogueObjectTags_MatchExtractedCookedAssets()
    {
        Assert.Equal(
            "DialogueBucketParameter.Item.Recipe.Furniture.SturdyLabCabinet",
            OutpostFurnitureRecipesBatch8Catalog.RsrCabinetM02X100cmB.DialogueObjectTag);
        Assert.Equal(
            "DialogueBucketParameter.Item.Recipe.Furniture.SturdyLabCabinetWide",
            OutpostFurnitureRecipesBatch8Catalog.RsrCabinetM02X200cmB.DialogueObjectTag);
        Assert.Equal(
            "DialogueBucketParameter.Item.Recipe.Furniture.FacultyCloset",
            OutpostFurnitureRecipesBatch8Catalog.SmResCloset01A.DialogueObjectTag);
        Assert.Equal(
            "DialogueBucketParameter.Item.Recipe.Furniture.StudyTVStand",
            OutpostFurnitureRecipesBatch8Catalog.SmResTvUnit01A.DialogueObjectTag);
    }
}
