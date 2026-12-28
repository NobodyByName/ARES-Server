using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SalvageBatchThirtyThreeCatalog"/>.
/// </summary>
public sealed class SalvageBatchThirtyThreeCatalogTests
{
    [Fact]
    public void All_ContainsAllNineExtractedItemsWithSharedMetadataAndNullUnresolvedImports()
    {
        ImmutableArray<SalvageBatchThirtyThreeItemDefinition> all = SalvageBatchThirtyThreeCatalog.All;

        Assert.Equal(9, all.Length);
        Assert.Equal(9, all.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageBatchThirtyThreeItemDefinition item in all)
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.CanDrop);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void UncommonAscensionModule_PreservesQuestTagAndExplicitNulls()
    {
        Assert.Equal(0.5, SalvageBatchThirtyThreeCatalog.UncommonAscensionModule.Weight);
        Assert.Null(SalvageBatchThirtyThreeCatalog.UncommonAscensionModule.MaxStackCount);
        Assert.Null(SalvageBatchThirtyThreeCatalog.UncommonAscensionModule.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchThirtyThreeCatalog.UncommonAscensionModule.StaticLootPlacement);
        Assert.Equal(["Quest.Groups.Items.AscensionModules"], SalvageBatchThirtyThreeCatalog.UncommonAscensionModule.QuestTags);
        Assert.Equal(["Online.Release.2.0"], SalvageBatchThirtyThreeCatalog.UncommonAscensionModule.Tags);
    }

    [Fact]
    public void StandardSalvageItems_MatchExtractedWeightsStacksAndTags()
    {
        Assert.Equal(3.0, SalvageBatchThirtyThreeCatalog.TurboPump01.Weight);
        Assert.Equal(3, SalvageBatchThirtyThreeCatalog.TurboPump01.MaxStackCount);
        Assert.Equal(0.3, SalvageBatchThirtyThreeCatalog.Vase01.Weight);
        Assert.Equal(0.5, SalvageBatchThirtyThreeCatalog.VintageSteeringWheel01.Weight);
        Assert.Equal(5, SalvageBatchThirtyThreeCatalog.VintageSteeringWheel01.MaxStackCount);
        Assert.Contains("Online.Release.1.33", SalvageBatchThirtyThreeCatalog.VintageSteeringWheel01.Tags);
        Assert.Equal(0.3, SalvageBatchThirtyThreeCatalog.VoltageConverter.Weight);
        Assert.Null(SalvageBatchThirtyThreeCatalog.VoltageConverter.StaticLootAvoidGroups);
        Assert.Equal(2.0, SalvageBatchThirtyThreeCatalog.WaterFilter.Weight);
        Assert.Equal(2.0, SalvageBatchThirtyThreeCatalog.WaterPump.Weight);
        Assert.Equal(0.25, SalvageBatchThirtyThreeCatalog.Wires.Weight);
        Assert.Equal(15, SalvageBatchThirtyThreeCatalog.Wires.MaxStackCount);
        Assert.Equal(0.25, SalvageBatchThirtyThreeCatalog.WovenCloth.Weight);
        Assert.Equal(10, SalvageBatchThirtyThreeCatalog.WovenCloth.MaxStackCount);
    }
}
