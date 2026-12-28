using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted salvage/trinket item definitions in batch 34 and explicit nulls for absent fields.</summary>
public sealed class SalvageBatchThirtyFourCatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_items_with_absent_fields_null()
    {
        Assert.Equal(10, SalvageBatchThirtyFourCatalog.All.Length);
        Assert.Equal(10, SalvageBatchThirtyFourCatalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchThirtyFourCatalog.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchThirtyFourCatalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(SalvageBatchThirtyFourCatalog.All, item =>
        {
            Assert.Equal(0.3, item.Weight);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.CanDrop);
            Assert.Null(item.QuestTags);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.ItemAnimationContainerPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Rubber_ducks_are_category_six_with_Winner01_tag_order_and_Standard_loot_placement()
    {
        SalvageBatchThirtyFourDefinition[] ducks =
        [
            .. SalvageBatchThirtyFourCatalog.All
                .Where(item => item.ItemCategory == 6),
        ];

        Assert.Equal(9, ducks.Length);
        Assert.All(ducks, duck =>
        {
            Assert.Equal(15, duck.MaxStackCount);
            Assert.True(duck.ConsumedOnUse);
            Assert.NotNull(duck.ItemActorClass);
            Assert.NotNull(duck.DisplayTags);
            Assert.Equal(["UI.HUD.Throwable"], duck.DisplayTags.Value);
            Assert.Equal(-6, duck.PickupEffectsImport);
            Assert.Equal(-5, duck.DropEffectsImport);
            Assert.Equal(-8, duck.ItemAnimationContainerImport);
            Assert.Equal(-18, duck.PersistenceDataAssetImport);
            Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_Use_RubberDuck_SqueezeIn.DA_Use_RubberDuck_SqueezeIn", duck.OnUseSecondaryEffectDataAsset);
            Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_Use_RubberDuck_SqueezeOut.DA_Use_RubberDuck_SqueezeOut", duck.OnUseSecondaryEndedEffectDataAsset);
        });

        Assert.Equal(
            ["Inventory.ItemType.Improvised", "Inventory.ItemType.Misc.Trinket", "Inventory.ItemType.Throwable"],
            SalvageBatchThirtyFourCatalog.SalvageRubberDuckWinner01.InventoryItemTypeTags);

        Assert.Equal(
            ["Inventory.ItemType.Throwable", "Inventory.ItemType.Improvised", "Inventory.ItemType.Misc.Trinket"],
            SalvageBatchThirtyFourCatalog.TrinketRubberDuckStandard.InventoryItemTypeTags);

        Assert.Null(SalvageBatchThirtyFourCatalog.TrinketRubberDuckStandard.MaterialOverride);
        Assert.NotNull(SalvageBatchThirtyFourCatalog.TrinketRubberDuckStandard.StaticLootAvoidGroups);
        Assert.NotNull(SalvageBatchThirtyFourCatalog.TrinketRubberDuckStandard.StaticLootPlacementSocketTags);
        Assert.Equal(5, SalvageBatchThirtyFourCatalog.TrinketRubberDuckStandard.StaticLootPlacementSocketTags.Value.Length);
    }

    [Fact]
    public void Trinket_TornBook_is_category_fourteen_with_expected_nulls_and_imports()
    {
        SalvageBatchThirtyFourDefinition book = SalvageBatchThirtyFourCatalog.TrinketTornBook;
        Assert.Equal(14, book.ItemCategory);
        Assert.Equal(5, book.MaxStackCount);
        Assert.Null(book.ItemActorClass);
        Assert.Null(book.MaterialOverride);
        Assert.Null(book.ConsumedOnUse);
        Assert.Null(book.DisplayTags);
        Assert.Null(book.OnUseSecondaryEffectDataAsset);
        Assert.Null(book.OnUseSecondaryEndedEffectDataAsset);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], book.InventoryItemTypeTags);
        Assert.NotNull(book.StaticLootPlacementSocketTags);
        Assert.Equal(4, book.StaticLootPlacementSocketTags.Value.Length);
        Assert.Equal(-5, book.PickupEffectsImport);
        Assert.Equal(-4, book.DropEffectsImport);
        Assert.Null(book.ItemAnimationContainerImport);
        Assert.Equal(-13, book.PersistenceDataAssetImport);
    }
}
