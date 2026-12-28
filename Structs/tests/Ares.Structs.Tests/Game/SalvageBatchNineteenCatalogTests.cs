using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SalvageBatchNineteenCatalog"/>.
/// </summary>
public sealed class SalvageBatchNineteenCatalogTests
{
    [Fact]
    public void All_ContainsAllTenExtractedItemsWithSharedMetadataAndNullUnresolvedImports()
    {
        ImmutableArray<SalvageBatchNineteenItemDefinition> all = SalvageBatchNineteenCatalog.All;

        Assert.Equal(10, all.Length);
        Assert.Equal(10, all.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageBatchNineteenItemDefinition item in all)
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
    public void SpecialItems_PreserveCategorySevenAndExplicitNulls()
    {
        Assert.Equal(7, SalvageBatchNineteenCatalog.PopPart.ItemCategory);
        Assert.Equal(1, SalvageBatchNineteenCatalog.PopPart.InputReleasedEndUseReason);
        Assert.True(SalvageBatchNineteenCatalog.PopPart.ConsumedOnUse);
        Assert.Equal(["UI.HUD.SimpleItemWithContextAndCount"], SalvageBatchNineteenCatalog.PopPart.DisplayTags);
        Assert.Null(SalvageBatchNineteenCatalog.PopPart.CanDrop);
        Assert.Null(SalvageBatchNineteenCatalog.PopPart.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchNineteenCatalog.PopPart.StaticLootPlacement);

        Assert.False(SalvageBatchNineteenCatalog.PlasticTrash.CanDrop);
        Assert.Null(SalvageBatchNineteenCatalog.PlasticTrash.DropTags);
        Assert.Null(SalvageBatchNineteenCatalog.PlasticTrash.StaticLootAvoidGroups);

        Assert.Null(SalvageBatchNineteenCatalog.PortableTv.MaxStackCount);
        Assert.Null(SalvageBatchNineteenCatalog.PortableTv.CanDrop);
    }

    [Fact]
    public void StandardSalvageItems_MatchExtractedWeightsStacksAndTags()
    {
        Assert.Equal(0.1, SalvageBatchNineteenCatalog.Plastic.Weight);
        Assert.Equal(50, SalvageBatchNineteenCatalog.Plastic.MaxStackCount);
        Assert.Equal(0.2, SalvageBatchNineteenCatalog.PlasticTrash.Weight);
        Assert.Equal(5, SalvageBatchNineteenCatalog.PlasticTrash.MaxStackCount);
        Assert.Equal(0.8, SalvageBatchNineteenCatalog.PollutedAirFilter.Weight);
        Assert.Equal(3, SalvageBatchNineteenCatalog.PollutedAirFilter.MaxStackCount);
        Assert.Equal(3.0, SalvageBatchNineteenCatalog.PortableTv.Weight);
        Assert.Equal(0.3, SalvageBatchNineteenCatalog.PosterNature01.Weight);
        Assert.Equal(0.4, SalvageBatchNineteenCatalog.PottedPlant.Weight);
        Assert.Equal(2, SalvageBatchNineteenCatalog.PottedPlant.MaxStackCount);
        Assert.Contains("Online.Release.2.0", SalvageBatchNineteenCatalog.PottedPlant.Tags);
        Assert.Equal(0.3, SalvageBatchNineteenCatalog.Pottery01.Weight);
        Assert.Equal(2.0, SalvageBatchNineteenCatalog.PowerBank.Weight);
        Assert.Equal(2.0, SalvageBatchNineteenCatalog.PowerCable.Weight);
        Assert.Null(SalvageBatchNineteenCatalog.PottedPlant.StaticLootAvoidGroups);
    }
}
