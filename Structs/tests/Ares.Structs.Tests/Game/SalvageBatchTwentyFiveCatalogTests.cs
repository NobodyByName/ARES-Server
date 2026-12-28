using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SalvageBatchTwentyFiveCatalog"/>.
/// </summary>
public sealed class SalvageBatchTwentyFiveCatalogTests
{
    [Fact]
    public void All_ContainsAllTenExtractedItemsWithSharedMetadataAndNullUnresolvedImports()
    {
        ImmutableArray<SalvageBatchTwentyFiveItemDefinition> all = SalvageBatchTwentyFiveCatalog.All;

        Assert.Equal(10, all.Length);
        Assert.Equal(10, all.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageBatchTwentyFiveItemDefinition item in all)
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void SpecialItems_PreserveExplicitCanDropAndNullFields()
    {
        Assert.False(SalvageBatchTwentyFiveCatalog.RubberBand01.CanDrop);
        Assert.Null(SalvageBatchTwentyFiveCatalog.RubberBand01.StaticLootAvoidGroups);

        Assert.False(SalvageBatchTwentyFiveCatalog.RuinedAugment.CanDrop);
        Assert.Null(SalvageBatchTwentyFiveCatalog.RuinedAugment.MaxStackCount);
        Assert.Null(SalvageBatchTwentyFiveCatalog.RuinedAugment.DropTags);
        Assert.Null(SalvageBatchTwentyFiveCatalog.RuinedAugment.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwentyFiveCatalog.RuinedAugment.StaticLootPlacement);

        Assert.Null(SalvageBatchTwentyFiveCatalog.RunnerPart.CanDrop);
        Assert.Null(SalvageBatchTwentyFiveCatalog.RunnerPart.DropTags);
        Assert.Null(SalvageBatchTwentyFiveCatalog.RunnerPart.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwentyFiveCatalog.RunnerPart.StaticLootPlacement);
        Assert.Equal(["Online.Release.1.2"], SalvageBatchTwentyFiveCatalog.RunnerPart.Tags);
    }

    [Fact]
    public void StandardSalvageItems_MatchExtractedWeightsStacksAndTags()
    {
        Assert.Equal(0.3, SalvageBatchTwentyFiveCatalog.Rope.Weight);
        Assert.Equal(5, SalvageBatchTwentyFiveCatalog.Rope.MaxStackCount);
        Assert.Null(SalvageBatchTwentyFiveCatalog.Rope.StaticLootAvoidGroups);
        Assert.Equal(0.3, SalvageBatchTwentyFiveCatalog.Rosary01.Weight);
        Assert.Equal(1.5, SalvageBatchTwentyFiveCatalog.RotaryEncoder.Weight);
        Assert.Equal(["Online.Release.1.2"], SalvageBatchTwentyFiveCatalog.RotaryEncoder.Tags);
        Assert.Equal(0.1, SalvageBatchTwentyFiveCatalog.Rubber.Weight);
        Assert.Equal(50, SalvageBatchTwentyFiveCatalog.Rubber.MaxStackCount);
        Assert.Equal(2.0, SalvageBatchTwentyFiveCatalog.RubberPad.Weight);
        Assert.Equal(0.8, SalvageBatchTwentyFiveCatalog.RustedBolts.Weight);
        Assert.Equal(3.0, SalvageBatchTwentyFiveCatalog.RustedGear.Weight);
    }
}
