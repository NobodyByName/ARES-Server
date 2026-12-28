using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SalvageBatchThirtyFiveCatalog"/>.
/// </summary>
public sealed class SalvageBatchThirtyFiveCatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_items_with_shared_metadata_and_null_unresolved_imports()
    {
        Assert.Equal(10, SalvageBatchThirtyFiveCatalog.All.Length);
        Assert.Equal(10, SalvageBatchThirtyFiveCatalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchThirtyFiveCatalog.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchThirtyFiveCatalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageBatchThirtyFiveItemDefinition item in SalvageBatchThirtyFiveCatalog.All)
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(-5, item.PickupEffectsImport);
            Assert.Equal(-4, item.DropEffectsImport);
            Assert.Equal(-13, item.PersistenceDataAssetImport);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
            Assert.NotEmpty(item.Tags);
            Assert.NotEmpty(item.InventoryItemTypeTags);
            Assert.NotEmpty(item.DialogueObjectTag);
        }
    }

    [Fact]
    public void Absent_fields_remain_explicitly_null()
    {
        SalvageBatchThirtyFiveItemDefinition[] nullCanDropItems =
        [
            SalvageBatchThirtyFiveCatalog.TrinketBoatModelD02,
            SalvageBatchThirtyFiveCatalog.TrinketBoatModelE02,
            SalvageBatchThirtyFiveCatalog.TrinketBreathtakingSnowGlobe,
            SalvageBatchThirtyFiveCatalog.TrinketCoffeePot,
            SalvageBatchThirtyFiveCatalog.TrinketDeflatedFootball,
            SalvageBatchThirtyFiveCatalog.TrinketDogCollar,
            SalvageBatchThirtyFiveCatalog.TrinketEmptyWineBottle,
            SalvageBatchThirtyFiveCatalog.TrinketExpiredRespirator,
        ];

        foreach (SalvageBatchThirtyFiveItemDefinition item in nullCanDropItems)
        {
            Assert.Null(item.CanDrop);
        }

        Assert.False(SalvageBatchThirtyFiveCatalog.TrinketBoatModelE.CanDrop);
        Assert.Null(SalvageBatchThirtyFiveCatalog.TrinketBoatModelE.MaxStackCount);
        Assert.Null(SalvageBatchThirtyFiveCatalog.TrinketBoatModelE.DropTags);
        Assert.Null(SalvageBatchThirtyFiveCatalog.TrinketBoatModelE.StaticLootPlacement);

        Assert.Null(SalvageBatchThirtyFiveCatalog.TrinketBreathtakingSnowGlobe.MaxStackCount);

        Assert.False(SalvageBatchThirtyFiveCatalog.TrinketBurntoutCandles.CanDrop);
        Assert.Null(SalvageBatchThirtyFiveCatalog.TrinketBurntoutCandles.DropTags);
        Assert.Null(SalvageBatchThirtyFiveCatalog.TrinketBurntoutCandles.StaticLootAvoidGroups);
    }

    [Fact]
    public void Key_decoded_values_match_extracted_cooked_assets()
    {
        Assert.Equal(0.5, SalvageBatchThirtyFiveCatalog.TrinketBoatModelD02.Weight);
        Assert.Equal(3, SalvageBatchThirtyFiveCatalog.TrinketBoatModelD02.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item.ShipModel.Velocity", SalvageBatchThirtyFiveCatalog.TrinketBoatModelD02.DialogueObjectTag);
        Assert.Equal(5, SalvageBatchThirtyFiveCatalog.TrinketBoatModelD02.StaticLootPlacement!.Value.Length);

        Assert.Equal(0.5, SalvageBatchThirtyFiveCatalog.TrinketBoatModelE.Weight);
        Assert.Equal("DialogueBucketParameter.Item.ShipModel.Sirena", SalvageBatchThirtyFiveCatalog.TrinketBoatModelE.DialogueObjectTag);

        Assert.Equal(0.5, SalvageBatchThirtyFiveCatalog.TrinketBoatModelE02.Weight);
        Assert.Equal(3, SalvageBatchThirtyFiveCatalog.TrinketBoatModelE02.MaxStackCount);
        Assert.Equal(5, SalvageBatchThirtyFiveCatalog.TrinketBoatModelE02.StaticLootPlacement!.Value.Length);

        Assert.Equal(0.2, SalvageBatchThirtyFiveCatalog.TrinketBreathtakingSnowGlobe.Weight);
        Assert.Equal(7, SalvageBatchThirtyFiveCatalog.TrinketBreathtakingSnowGlobe.StaticLootPlacement!.Value.Length);

        Assert.Equal(0.2, SalvageBatchThirtyFiveCatalog.TrinketBurntoutCandles.Weight);
        Assert.Equal(15, SalvageBatchThirtyFiveCatalog.TrinketBurntoutCandles.MaxStackCount);
        Assert.Equal(2, SalvageBatchThirtyFiveCatalog.TrinketBurntoutCandles.StaticLootPlacement!.Value.Length);

        Assert.Equal(0.3, SalvageBatchThirtyFiveCatalog.TrinketCoffeePot.Weight);
        Assert.Equal(3, SalvageBatchThirtyFiveCatalog.TrinketCoffeePot.MaxStackCount);
        Assert.Equal(3, SalvageBatchThirtyFiveCatalog.TrinketCoffeePot.StaticLootPlacement!.Value.Length);

        Assert.Equal(0.8, SalvageBatchThirtyFiveCatalog.TrinketDeflatedFootball.Weight);
        Assert.Equal(3, SalvageBatchThirtyFiveCatalog.TrinketDeflatedFootball.MaxStackCount);
        Assert.Equal(4, SalvageBatchThirtyFiveCatalog.TrinketDeflatedFootball.StaticLootPlacement!.Value.Length);

        Assert.Equal(0.8, SalvageBatchThirtyFiveCatalog.TrinketDogCollar.Weight);
        Assert.Equal(3, SalvageBatchThirtyFiveCatalog.TrinketDogCollar.MaxStackCount);
        Assert.Equal(5, SalvageBatchThirtyFiveCatalog.TrinketDogCollar.StaticLootPlacement!.Value.Length);

        Assert.Equal(0.2, SalvageBatchThirtyFiveCatalog.TrinketEmptyWineBottle.Weight);
        Assert.Equal(5, SalvageBatchThirtyFiveCatalog.TrinketEmptyWineBottle.MaxStackCount);
        Assert.Equal(5, SalvageBatchThirtyFiveCatalog.TrinketEmptyWineBottle.StaticLootPlacement!.Value.Length);

        Assert.Equal(2.0, SalvageBatchThirtyFiveCatalog.TrinketExpiredRespirator.Weight);
        Assert.Equal(3, SalvageBatchThirtyFiveCatalog.TrinketExpiredRespirator.MaxStackCount);
        Assert.Equal(2, SalvageBatchThirtyFiveCatalog.TrinketExpiredRespirator.StaticLootPlacement!.Value.Length);
        Assert.Equal(["Inventory.ItemType.Misc"], SalvageBatchThirtyFiveCatalog.TrinketExpiredRespirator.InventoryItemTypeTags);
    }
}
