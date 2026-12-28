using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="ThrowableFinalBatchCatalog"/>.
/// </summary>
public sealed class ThrowableFinalBatchCatalogTests
{
    [Fact]
    public void All_ContainsAllThirteenExtractedItemsWithSharedMetadataAndNullUnresolvedImports()
    {
        ImmutableArray<ThrowableFinalBatchItemDefinition> all = ThrowableFinalBatchCatalog.All;

        Assert.Equal(13, all.Length);
        Assert.Equal(13, all.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (ThrowableFinalBatchItemDefinition item in all)
        {
            Assert.Equal(6, item.ItemCategory);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.True(item.ConsumedOnUse);
            Assert.Equal(["UI.HUD.Throwable"], item.DisplayTags);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.ItemAnimationContainerPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void AbsentFields_RemainExplicitlyNull()
    {
        Assert.Null(ThrowableFinalBatchCatalog.ScatterMissileGrenade.MaxStackCount);
        Assert.Null(ThrowableFinalBatchCatalog.ScatterMissileGrenade.MaterialOverrides);
        Assert.Null(ThrowableFinalBatchCatalog.GlowstickGreen.MaterialOverrides);

        Assert.Null(ThrowableFinalBatchCatalog.CometPart.DropTags);
        Assert.Null(ThrowableFinalBatchCatalog.HornetflamethrowerPart.DropTags);
        Assert.Null(ThrowableFinalBatchCatalog.ShrapnelGrenade.DropTags);

        Assert.Null(ThrowableFinalBatchCatalog.CometPart.StaticLootAvoidGroups);
        Assert.Null(ThrowableFinalBatchCatalog.GlowstickBlue.StaticLootAvoidGroups);
        Assert.Null(ThrowableFinalBatchCatalog.ShrapnelGrenade.StaticLootAvoidGroups);

        Assert.Null(ThrowableFinalBatchCatalog.CometPart.CanDrop);
        Assert.Null(ThrowableFinalBatchCatalog.DoTGrenade.CanDrop);
        Assert.Null(ThrowableFinalBatchCatalog.TarragonPart.CanDrop);

        Assert.Null(ThrowableFinalBatchCatalog.DoTGrenade.Purpose);
        Assert.Null(ThrowableFinalBatchCatalog.Trailblazer.Purpose);
        Assert.Null(ThrowableFinalBatchCatalog.TarragonPart.UnequipTime);
    }

    [Fact]
    public void KeyDecodedValues_MatchExtractedCookedAssets()
    {
        Assert.Equal(12, ThrowableFinalBatchCatalog.CometPart.Purpose);
        Assert.Equal(12, ThrowableFinalBatchCatalog.HornetflamethrowerPart.Purpose);
        Assert.Equal(1, ThrowableFinalBatchCatalog.GlowstickBlue.Purpose);
        Assert.False(ThrowableFinalBatchCatalog.GlowstickBlue.CanDrop);
        Assert.False(ThrowableFinalBatchCatalog.GlowstickGreen.CanDrop);
        Assert.False(ThrowableFinalBatchCatalog.GlowstickRed.CanDrop);
        Assert.False(ThrowableFinalBatchCatalog.GlowstickYellow.CanDrop);
        Assert.False(ThrowableFinalBatchCatalog.ShrapnelGrenade.CanDrop);

        Assert.Equal(2.0, ThrowableFinalBatchCatalog.HomingMissileGrenade.ProjectileSpeedMultiplier);
        Assert.Equal(2.0, ThrowableFinalBatchCatalog.ScatterMissileGrenade.ProjectileSpeedMultiplier);
        Assert.Equal(0.25, ThrowableFinalBatchCatalog.TarragonPart.ReEquipTimeFromItem);
        Assert.Equal(0.3, ThrowableFinalBatchCatalog.TarragonPart.UnequipTimeToItems);
        Assert.Equal(
            "/Game/Pioneer/Audio/Gadgets/Grenades/DA_GrenadeDetonatorSwitch.DA_GrenadeDetonatorSwitch",
            ThrowableFinalBatchCatalog.DoTGrenade.OnUseEffectDataAssetPath);
        Assert.Equal(
            "/Game/Pioneer/Items/Throwable/HomingMissileGrenade_01/DA_Effect_HomingMissileGrenade_GrenadeArmed.DA_Effect_HomingMissileGrenade_GrenadeArmed",
            ThrowableFinalBatchCatalog.HomingMissileGrenade.OnUseEffectDataAssetPath);
        Assert.Equal(
            "/Game/Pioneer/Audio/Gadgets/Grenades/DA_GrenadeArmedPocketNuke.DA_GrenadeArmedPocketNuke",
            ThrowableFinalBatchCatalog.ScatterMissileGrenade.OnUseEffectDataAssetPath);
    }
}
