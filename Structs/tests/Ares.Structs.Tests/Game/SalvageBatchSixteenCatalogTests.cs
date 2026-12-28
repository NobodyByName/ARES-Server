using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SalvageBatchSixteenCatalog"/>.
/// </summary>
public sealed class SalvageBatchSixteenCatalogTests
{
    [Fact]
    public void All_ContainsAllTenExtractedItemsWithSharedMetadataAndNullUnresolvedImports()
    {
        ImmutableArray<SalvageBatchSixteenItemDefinition> all = SalvageBatchSixteenCatalog.All;

        Assert.Equal(10, all.Length);
        Assert.Equal(10, all.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageBatchSixteenItemDefinition item in all)
        {
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.CanDrop);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.ItemAnimationContainerPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void ThrowableSalvageParts_UseItemCategorySixAndExplicitNulls()
    {
        Assert.Equal(6, SalvageBatchSixteenCatalog.MatSnitchPart.ItemCategory);
        Assert.True(SalvageBatchSixteenCatalog.MatSnitchPart.ConsumedOnUse);
        Assert.Equal(["UI.HUD.Throwable"], SalvageBatchSixteenCatalog.MatSnitchPart.DisplayTags);
        Assert.Null(SalvageBatchSixteenCatalog.MatSnitchPart.DropTags);
        Assert.Null(SalvageBatchSixteenCatalog.MatSnitchPart.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchSixteenCatalog.MatSnitchPart.StaticLootPlacement);

        Assert.Equal(6, SalvageBatchSixteenCatalog.MatWaspPart.ItemCategory);
        Assert.True(SalvageBatchSixteenCatalog.MatWaspPart.ConsumedOnUse);
        Assert.Equal(["UI.HUD.Throwable"], SalvageBatchSixteenCatalog.MatWaspPart.DisplayTags);
        Assert.Null(SalvageBatchSixteenCatalog.MatWaspPart.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchSixteenCatalog.MatWaspPart.StaticLootPlacement);
    }

    [Fact]
    public void StandardSalvageItems_MatchExtractedWeightsStacksAndReleaseTags()
    {
        Assert.Equal(14, SalvageBatchSixteenCatalog.MatTickDamagedPart.ItemCategory);
        Assert.Equal(0.25, SalvageBatchSixteenCatalog.MatTickDamagedPart.Weight);
        Assert.Equal(0.5, SalvageBatchSixteenCatalog.MatTickPart.Weight);
        Assert.Equal(10, SalvageBatchSixteenCatalog.MechanicalComponents.MaxStackCount);
        Assert.Equal(3.0, SalvageBatchSixteenCatalog.MedicalKitBroken01.Weight);
        Assert.Equal(5, SalvageBatchSixteenCatalog.MediumGunParts.MaxStackCount);
        Assert.Equal(0.8, SalvageBatchSixteenCatalog.MetalBrackets.Weight);
        Assert.Equal(1.5, SalvageBatchSixteenCatalog.Microscope.Weight);
        Assert.Equal(["Online.Release.1.2"], SalvageBatchSixteenCatalog.Microscope.Tags);
        Assert.Equal(1.5, SalvageBatchSixteenCatalog.MiniCentrifuge.Weight);
        Assert.Equal(["Online.Release.1.2"], SalvageBatchSixteenCatalog.MiniCentrifuge.Tags);
    }
}
