using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SalvageBatchThirtyTwoCatalog"/>.
/// </summary>
public sealed class SalvageBatchThirtyTwoCatalogTests
{
    [Fact]
    public void All_ContainsAllTenExtractedItemsWithSharedMetadataAndNullUnresolvedImports()
    {
        ImmutableArray<SalvageBatchThirtyTwoItemDefinition> all = SalvageBatchThirtyTwoCatalog.All;

        Assert.Equal(10, all.Length);
        Assert.Equal(10, all.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageBatchThirtyTwoItemDefinition item in all)
        {
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.ItemAnimationContainerPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void RubberDuckAlien_PreservesCategorySixSecondaryEffectsAndExplicitNulls()
    {
        SalvageBatchThirtyTwoItemDefinition duck = SalvageBatchThirtyTwoCatalog.TrinketRubberDuckAlien;

        Assert.Equal(6, duck.ItemCategory);
        Assert.True(duck.ConsumedOnUse);
        Assert.Equal(0.3, duck.Weight);
        Assert.Equal(15, duck.MaxStackCount);
        Assert.Null(duck.CanDrop);
        Assert.Null(duck.StaticLootAvoidGroups);
        Assert.Null(duck.StaticLootPlacement);
        Assert.Equal(["UI.HUD.Throwable"], duck.DisplayTags);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_Use_RubberDuck_SqueezeIn.DA_Use_RubberDuck_SqueezeIn", duck.OnUseSecondaryEffectPath);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_Use_RubberDuck_SqueezeOut.DA_Use_RubberDuck_SqueezeOut", duck.OnUseSecondaryEndedEffectPath);
        Assert.Contains("Online.Release.1.13", duck.Tags);
    }

    [Fact]
    public void OtherTrinkets_MatchExtractedCanDropWeightsStacksAndNulls()
    {
        Assert.False(SalvageBatchThirtyTwoCatalog.TrinketFoodWrapper.CanDrop);
        Assert.Null(SalvageBatchThirtyTwoCatalog.TrinketFoodWrapper.DropTags);
        Assert.Null(SalvageBatchThirtyTwoCatalog.TrinketFoodWrapper.StaticLootAvoidGroups);

        Assert.False(SalvageBatchThirtyTwoCatalog.TrinketHuskLily.CanDrop);
        Assert.Null(SalvageBatchThirtyTwoCatalog.TrinketHuskLily.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchThirtyTwoCatalog.TrinketHuskLily.StaticLootPlacement);

        Assert.Equal(14, SalvageBatchThirtyTwoCatalog.TrinketFadedPictureFrame.ItemCategory);
        Assert.Equal(15, SalvageBatchThirtyTwoCatalog.TrinketFadedPictureFrame.MaxStackCount);
        Assert.Equal(0.8, SalvageBatchThirtyTwoCatalog.TrinketGarlicPress.Weight);
        Assert.Equal(0.8, SalvageBatchThirtyTwoCatalog.TrinketIceCreamScooper.Weight);
        Assert.Equal(0.2, SalvageBatchThirtyTwoCatalog.TrinketLanceMixTape.Weight);
        Assert.Equal(0.2, SalvageBatchThirtyTwoCatalog.TrinketLightBulb.Weight);
        Assert.Equal(0.2, SalvageBatchThirtyTwoCatalog.TrinketPlayingCards.Weight);
        Assert.Equal(0.8, SalvageBatchThirtyTwoCatalog.TrinketRippedSafetyVest.Weight);
    }
}
