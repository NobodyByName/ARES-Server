using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class LaunchersCatalogTests
{
    [Fact]
    public void All_contains_the_four_unique_extracted_launcher_and_ammo_entries()
    {
        Assert.Equal(4, LaunchersCatalog.All.Length);
        Assert.Equal(4, LaunchersCatalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(4, LaunchersCatalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());
        foreach (LauncherCatalogEntry e in LaunchersCatalog.All)
        {
            Assert.StartsWith("/Game/Pioneer/Items/Launchers/", e.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemClass, StringComparison.Ordinal);
            Assert.Equal(2, e.DevelopmentAvailability);
            Assert.True(e.EnablesPrediction);
        }
    }

    [Fact]
    public void AntiArcMedium01_and_ascended_variant_match_extracted_values()
    {
        LauncherCatalogEntry medium = LaunchersCatalog.AntiArcMedium01;
        Assert.Equal("Launcher_AntiArc_Medium_01", medium.AssetKey);
        Assert.Equal(7.0, medium.Weight);
        Assert.Equal(1, medium.ItemCategory);
        Assert.Equal(8, medium.Purpose);
        Assert.Equal(1.05, medium.EquipTimeSeconds);
        Assert.Equal(0.45, medium.UnequipTimeSeconds);
        Assert.Equal(0.25, medium.UnequipTimeToItemsSeconds);
        Assert.False(medium.CanDrop);
        Assert.True(medium.EnablesZoom);
        Assert.Equal(20.0, medium.NonArcImpactDamage);
        Assert.True(medium.UseBulletSubsystem);
        Assert.Equal(7.0, medium.BulletRadius);
        Assert.Equal(0.0, medium.BasePhysicalDamage);
        Assert.Equal(15000.0, medium.BaseFirePower);
        Assert.Null(medium.BaseClipSize);
        Assert.Equal(3.0, medium.BaseReloadTimeSeconds);
        Assert.Equal(40.0, medium.BaseFireRate);
        Assert.Equal(0.004644, medium.BaseBurnRate);
        Assert.Equal(2.5, medium.AiArmorDamageMultiplier);
        Assert.Equal(0.0, medium.AiArmorPropagationMultiplier);
        Assert.Equal(1, medium.BurstSize);
        Assert.True(medium.LoopingReloads);
        Assert.Equal(0.3, medium.LoopingReloadEntryTimeSeconds);
        Assert.Equal(1.5, medium.LoopingReloadLoopTimeSeconds);
        Assert.Equal(0.3, medium.LoopingReloadExitTimeSeconds);
        Assert.Equal(0.8, medium.BaseCameraZoomTimeSeconds);
        Assert.Equal(1.0, medium.ChargeTimerDurationSeconds);
        Assert.True(medium.WalkOnSecondaryUse);
        Assert.Contains("Online.Release.Base", medium.Tags);

        LauncherCatalogEntry ascended = LaunchersCatalog.AntiArcMedium01Ascended;
        Assert.Equal("Launcher_AntiArc_Medium_01_Ascended", ascended.AssetKey);
        Assert.Equal(3, ascended.BaseQualityLevel);
        Assert.True(ascended.IsUpgradedVariation);
        Assert.Equal(5.0, ascended.PartialReloadDurationSeconds);
        Assert.Null(ascended.BaseFirePower);
        Assert.Null(ascended.BaseReloadTimeSeconds);
        Assert.Empty(ascended.DropTags);
        Assert.Contains("Item.Flag.Upgraded", ascended.Tags);
        Assert.Contains("Online.Release.2.0", ascended.Tags);
    }

    [Fact]
    public void AntiArcSingleShot01_and_launcher_ammo_match_extracted_values()
    {
        LauncherCatalogEntry single = LaunchersCatalog.AntiArcSingleShot01;
        Assert.Equal("Launcher_AntiArc_SingleShot_01", single.AssetKey);
        Assert.Equal(4.0, single.Weight);
        Assert.Equal(0.65, single.EquipTimeSeconds);
        Assert.Equal(0.4, single.UnequipTimeSeconds);
        Assert.Equal(0.25, single.UnequipTimeToItemsSeconds);
        Assert.Null(single.CanDrop);
        Assert.Equal(7500.0, single.BaseFirePower);
        Assert.Equal(1, single.BaseClipSize);
        Assert.Equal(3.5, single.BaseReloadTimeSeconds);
        Assert.Equal(0.007389, single.BaseBurnRate);
        Assert.True(single.PartialReload);
        Assert.Equal(3.15, single.PartialReloadDurationSeconds);
        Assert.Contains("Online.Release.1.29", single.Tags);

        LauncherCatalogEntry ammo = LaunchersCatalog.LauncherAmmo;
        Assert.Equal("LauncherAmmo", ammo.AssetKey);
        Assert.Null(ammo.ItemActorClass);
        Assert.Equal(0.1, ammo.Weight);
        Assert.Equal(24, ammo.MaxStackCount);
        Assert.Equal(5, ammo.ItemCategory);
        Assert.Equal(7, ammo.Purpose);
        Assert.False(ammo.CanDrop);
        Assert.True(ammo.ConsumedOnUse);
        Assert.Null(ammo.EnablesZoom);
        Assert.Null(ammo.BaseFirePower);
        Assert.Contains("Item.Drop.Type.Ammo.LauncherAmmo", ammo.DropTags);
    }
}
