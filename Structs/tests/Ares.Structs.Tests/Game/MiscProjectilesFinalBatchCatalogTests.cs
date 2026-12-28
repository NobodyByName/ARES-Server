using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="MiscProjectilesFinalBatchCatalog"/>.
/// </summary>
public sealed class MiscProjectilesFinalBatchCatalogTests
{
    [Fact]
    public void All_ContainsAllEightExtractedItemsWithNullUnresolvedImports()
    {
        ImmutableArray<MiscProjectilesFinalBatchItemDefinition> all = MiscProjectilesFinalBatchCatalog.All;

        Assert.Equal(8, all.Length);
        Assert.Equal(8, all.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (MiscProjectilesFinalBatchItemDefinition item in all)
        {
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.ItemAnimationContainerPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void AmmoItems_MatchExtractedStackSizesWeightsAndPickupAmounts()
    {
        Assert.Equal(5, MiscProjectilesFinalBatchCatalog.EnergyAmmo.MaxStackCount);
        Assert.Equal(0.3, MiscProjectilesFinalBatchCatalog.EnergyAmmo.Weight);
        Assert.Equal(new MiscProjectilesPickupAmountSettings(1, null, 5), MiscProjectilesFinalBatchCatalog.EnergyAmmo.PickupAmountSettings);
        Assert.Equal(new MiscProjectilesVector3(2.0, 2.0, 2.0), MiscProjectilesFinalBatchCatalog.EnergyAmmo.PickupMeshScale);
        Assert.False(MiscProjectilesFinalBatchCatalog.EnergyAmmo.CanDrop);

        Assert.Equal(60, MiscProjectilesFinalBatchCatalog.HeavyAmmo.MaxStackCount);
        Assert.Equal(0.05, MiscProjectilesFinalBatchCatalog.HeavyAmmo.Weight);
        Assert.Equal(new MiscProjectilesPickupAmountSettings(1, 3, 6), MiscProjectilesFinalBatchCatalog.HeavyAmmo.PickupAmountSettings);

        Assert.Equal(100, MiscProjectilesFinalBatchCatalog.LightAmmo.MaxStackCount);
        Assert.Equal(0.017, MiscProjectilesFinalBatchCatalog.LightAmmo.Weight);
        Assert.Equal(new MiscProjectilesPickupAmountSettings(1, 10, 20), MiscProjectilesFinalBatchCatalog.LightAmmo.PickupAmountSettings);
        Assert.Equal(["Item.Classification.Light", "Item.Classification.Rifle"], MiscProjectilesFinalBatchCatalog.LightAmmo.Classifications);

        Assert.Equal(80, MiscProjectilesFinalBatchCatalog.MediumAmmo.MaxStackCount);
        Assert.Equal(0.025, MiscProjectilesFinalBatchCatalog.MediumAmmo.Weight);
        Assert.Equal(new MiscProjectilesPickupAmountSettings(1, 8, 16), MiscProjectilesFinalBatchCatalog.MediumAmmo.PickupAmountSettings);

        Assert.Equal(20, MiscProjectilesFinalBatchCatalog.ShotgunAmmo.MaxStackCount);
        Assert.Equal(0.085, MiscProjectilesFinalBatchCatalog.ShotgunAmmo.Weight);
        Assert.Equal(new MiscProjectilesPickupAmountSettings(1, 4, 8), MiscProjectilesFinalBatchCatalog.ShotgunAmmo.PickupAmountSettings);
    }

    [Fact]
    public void NonAmmoItems_MatchExtractedValuesAndExplicitNulls()
    {
        Assert.Equal(20, MiscProjectilesFinalBatchCatalog.Unarmed.ItemCategory);
        Assert.Equal(2, MiscProjectilesFinalBatchCatalog.Unarmed.Purpose);
        Assert.False(MiscProjectilesFinalBatchCatalog.Unarmed.CanDrop);
        Assert.Null(MiscProjectilesFinalBatchCatalog.Unarmed.Weight);
        Assert.Null(MiscProjectilesFinalBatchCatalog.Unarmed.MaxStackCount);

        Assert.Equal(9, MiscProjectilesFinalBatchCatalog.SnapHook.ItemCategory);
        Assert.Equal(5.0, MiscProjectilesFinalBatchCatalog.SnapHook.Weight);
        Assert.Equal(0.04, MiscProjectilesFinalBatchCatalog.SnapHook.DurabilityConsumedOnUse);
        Assert.True(MiscProjectilesFinalBatchCatalog.SnapHook.EnablesZoom);
        Assert.Null(MiscProjectilesFinalBatchCatalog.SnapHook.CanDrop);
        Assert.Null(MiscProjectilesFinalBatchCatalog.SnapHook.MaxStackCount);

        Assert.Equal(14, MiscProjectilesFinalBatchCatalog.BrokenTransmitter.ItemCategory);
        Assert.Equal(12, MiscProjectilesFinalBatchCatalog.BrokenTransmitter.Purpose);
        Assert.Equal(0.5, MiscProjectilesFinalBatchCatalog.BrokenTransmitter.Weight);
        Assert.Equal(8, MiscProjectilesFinalBatchCatalog.BrokenTransmitter.MaxStackCount);
        Assert.Equal(["Online.Release.2.0"], MiscProjectilesFinalBatchCatalog.BrokenTransmitter.Tags);
        Assert.Null(MiscProjectilesFinalBatchCatalog.BrokenTransmitter.DropTags);
        Assert.Null(MiscProjectilesFinalBatchCatalog.BrokenTransmitter.CanDrop);
    }
}
