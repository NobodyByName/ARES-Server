using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted catalog entry for an anti-ARC launcher or its ammo from <c>DA_Item_*</c> and <c>BP_Item_*</c> CDOs.
/// Any field absent from or inherited without override on the cooked asset remains explicitly <see langword="null"/>.
/// </summary>
/// <param name="AssetKey">Asset identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset (<c>DA_Item_*</c>).</param>
/// <param name="ItemClass">Full class path of the item blueprint (<c>BP_Item_*</c>).</param>
/// <param name="ItemActorClass">Full class path of the weapon actor blueprint, or <see langword="null"/> when absent.</param>
/// <param name="Weight">Item weight from <c>DA_Item_*</c>.</param>
/// <param name="MaxStackCount">Maximum stack count from <c>DA_Item_*</c>, or <see langword="null"/> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="BaseQualityLevel">Serialized <c>BaseQualityLevel</c> value, or <see langword="null"/> when absent.</param>
/// <param name="IsUpgradedVariation">Whether this entry is an upgraded variation (<c>bIsUpgradedVariation</c>), or <see langword="null"/> when absent.</param>
/// <param name="EquipTimeSeconds">Equip time in seconds, or <see langword="null"/> when absent.</param>
/// <param name="UnequipTimeSeconds">Unequip time in seconds, or <see langword="null"/> when absent.</param>
/// <param name="UnequipTimeToItemsSeconds">Unequip-to-items time in seconds, or <see langword="null"/> when absent.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>), or <see langword="null"/> when absent.</param>
/// <param name="ConsumedOnUse">Whether use consumes one item (<c>bConsumedOnUse</c>), or <see langword="null"/> when absent.</param>
/// <param name="EnablesZoom">Whether zoom is enabled (<c>bEnablesZoom</c>), or <see langword="null"/> when absent.</param>
/// <param name="EnablesPrediction">Whether client prediction is enabled (<c>bEnablesPrediction</c>).</param>
/// <param name="NonArcImpactDamage">Non-ARC impact damage, or <see langword="null"/> when absent/inherited.</param>
/// <param name="UseBulletSubsystem">Whether the bullet subsystem is used, or <see langword="null"/> when absent/inherited.</param>
/// <param name="BulletRadius">Bullet radius, or <see langword="null"/> when absent/inherited.</param>
/// <param name="BasePhysicalDamage">Base physical damage, or <see langword="null"/> when absent/inherited.</param>
/// <param name="BaseFirePower">Base fire power, or <see langword="null"/> when absent/inherited.</param>
/// <param name="BaseClipSize">Base clip size, or <see langword="null"/> when absent/inherited.</param>
/// <param name="BaseReloadTimeSeconds">Base reload time in seconds, or <see langword="null"/> when absent/inherited.</param>
/// <param name="BaseFireRate">Base fire rate, or <see langword="null"/> when absent/inherited.</param>
/// <param name="BaseBurnRate">Base burn rate, or <see langword="null"/> when absent/inherited.</param>
/// <param name="AiArmorDamageMultiplier">ARC armor damage multiplier, or <see langword="null"/> when absent/inherited.</param>
/// <param name="AiArmorPropagationMultiplier">ARC armor propagation multiplier, or <see langword="null"/> when absent/inherited.</param>
/// <param name="BurstSize">Burst size, or <see langword="null"/> when absent/inherited.</param>
/// <param name="LoopingReloads">Whether looping reloads are enabled, or <see langword="null"/> when absent/inherited.</param>
/// <param name="LoopingReloadEntryTimeSeconds">Looping reload entry time in seconds, or <see langword="null"/> when absent/inherited.</param>
/// <param name="LoopingReloadLoopTimeSeconds">Looping reload loop time in seconds, or <see langword="null"/> when absent/inherited.</param>
/// <param name="LoopingReloadExitTimeSeconds">Looping reload exit time in seconds, or <see langword="null"/> when absent/inherited.</param>
/// <param name="PartialReload">Whether partial reload is enabled, or <see langword="null"/> when absent/inherited.</param>
/// <param name="PartialReloadDurationSeconds">Partial reload duration in seconds, or <see langword="null"/> when absent/inherited.</param>
/// <param name="BaseCameraZoomTimeSeconds">Base camera zoom time in seconds, or <see langword="null"/> when absent/inherited.</param>
/// <param name="ChargeTimerDurationSeconds">Charge timer duration in seconds, or <see langword="null"/> when absent/inherited.</param>
/// <param name="WalkOnSecondaryUse">Whether walking is enabled on secondary use, or <see langword="null"/> when absent/inherited.</param>
/// <param name="Tags">Gameplay tags from <c>DA_Item_*</c>.</param>
/// <param name="DropTags">Drop tags from <c>DA_Item_*</c>.</param>
/// <param name="DisplayTags">HUD display tags from <c>DA_Item_*</c>.</param>
public sealed record LauncherCatalogEntry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string? ItemActorClass,
    double Weight,
    int? MaxStackCount,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int? BaseQualityLevel,
    bool? IsUpgradedVariation,
    double? EquipTimeSeconds,
    double? UnequipTimeSeconds,
    double? UnequipTimeToItemsSeconds,
    bool? CanDrop,
    bool? ConsumedOnUse,
    bool? EnablesZoom,
    bool EnablesPrediction,
    double? NonArcImpactDamage,
    bool? UseBulletSubsystem,
    double? BulletRadius,
    double? BasePhysicalDamage,
    double? BaseFirePower,
    int? BaseClipSize,
    double? BaseReloadTimeSeconds,
    double? BaseFireRate,
    double? BaseBurnRate,
    double? AiArmorDamageMultiplier,
    double? AiArmorPropagationMultiplier,
    int? BurstSize,
    bool? LoopingReloads,
    double? LoopingReloadEntryTimeSeconds,
    double? LoopingReloadLoopTimeSeconds,
    double? LoopingReloadExitTimeSeconds,
    bool? PartialReload,
    double? PartialReloadDurationSeconds,
    double? BaseCameraZoomTimeSeconds,
    double? ChargeTimerDurationSeconds,
    bool? WalkOnSecondaryUse,
    ImmutableArray<string> Tags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> DisplayTags);

/// <summary>
/// Verified catalog definitions for extracted anti-ARC launchers and launcher ammo (batch 1) from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent or inherited fields remain explicitly <see langword="null"/>.
/// </summary>
public static class LaunchersCatalog
{
    /// <summary>Anti-ARC Medium Launcher (<c>DA_Item_Launcher_AntiArc_Medium_01</c>).</summary>
    public static LauncherCatalogEntry AntiArcMedium01 { get; } = new LauncherCatalogEntry(
        AssetKey: "Launcher_AntiArc_Medium_01",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/DA_Item_Launcher_AntiArc_Medium_01",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/BP_Item_Launcher_AntiArc_Medium_01.BP_Item_Launcher_AntiArc_Medium_01_C",
        ItemActorClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/BP_WeaponActor_Launcher_AntiArc_Medium_01.BP_WeaponActor_Launcher_AntiArc_Medium_01_C",
        Weight: 7.0,
        MaxStackCount: null,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        BaseQualityLevel: null,
        IsUpgradedVariation: null,
        EquipTimeSeconds: 1.05,
        UnequipTimeSeconds: 0.45,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: false,
        ConsumedOnUse: null,
        EnablesZoom: true,
        EnablesPrediction: true,
        NonArcImpactDamage: 20.0,
        UseBulletSubsystem: true,
        BulletRadius: 7.0,
        BasePhysicalDamage: 0.0,
        BaseFirePower: 15000.0,
        BaseClipSize: null,
        BaseReloadTimeSeconds: 3.0,
        BaseFireRate: 40.0,
        BaseBurnRate: 0.004644,
        AiArmorDamageMultiplier: 2.5,
        AiArmorPropagationMultiplier: 0.0,
        BurstSize: 1,
        LoopingReloads: true,
        LoopingReloadEntryTimeSeconds: 0.3,
        LoopingReloadLoopTimeSeconds: 1.5,
        LoopingReloadExitTimeSeconds: 0.3,
        PartialReload: null,
        PartialReloadDurationSeconds: null,
        BaseCameraZoomTimeSeconds: 0.8,
        ChargeTimerDurationSeconds: 1.0,
        WalkOnSecondaryUse: true,
        Tags: ["Online.Release.Base", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.LauncherAntiArcMedium01"],
        DropTags: ["Item.Drop.Rarity.04Epic", "Item.Drop.Type.Equipment.Weapon.Firearm"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"]);

    /// <summary>Anti-ARC Medium Launcher Ascended (<c>DA_Item_Launcher_AntiArc_Medium_01_Ascended</c>).</summary>
    public static LauncherCatalogEntry AntiArcMedium01Ascended { get; } = new LauncherCatalogEntry(
        AssetKey: "Launcher_AntiArc_Medium_01_Ascended",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/DA_Item_Launcher_AntiArc_Medium_01_Ascended",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/BP_Item_Launcher_AntiArc_Medium_01_Ascended.BP_Item_Launcher_AntiArc_Medium_01_Ascended_C",
        ItemActorClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/BP_WeaponActor_Launcher_AntiArc_Medium_01.BP_WeaponActor_Launcher_AntiArc_Medium_01_C",
        Weight: 7.0,
        MaxStackCount: null,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        BaseQualityLevel: 3,
        IsUpgradedVariation: true,
        EquipTimeSeconds: 1.05,
        UnequipTimeSeconds: 0.45,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: false,
        ConsumedOnUse: null,
        EnablesZoom: true,
        EnablesPrediction: true,
        NonArcImpactDamage: null,
        UseBulletSubsystem: null,
        BulletRadius: null,
        BasePhysicalDamage: null,
        BaseFirePower: null,
        BaseClipSize: null,
        BaseReloadTimeSeconds: null,
        BaseFireRate: null,
        BaseBurnRate: null,
        AiArmorDamageMultiplier: null,
        AiArmorPropagationMultiplier: null,
        BurstSize: null,
        LoopingReloads: null,
        LoopingReloadEntryTimeSeconds: null,
        LoopingReloadLoopTimeSeconds: null,
        LoopingReloadExitTimeSeconds: null,
        PartialReload: null,
        PartialReloadDurationSeconds: 5.0,
        BaseCameraZoomTimeSeconds: null,
        ChargeTimerDurationSeconds: null,
        WalkOnSecondaryUse: null,
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.LauncherAntiArcMedium01"],
        DropTags: [],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"]);

    /// <summary>Anti-ARC Single-Shot Launcher (<c>DA_Item_Launcher_AntiArc_SingleShot_01</c>).</summary>
    public static LauncherCatalogEntry AntiArcSingleShot01 { get; } = new LauncherCatalogEntry(
        AssetKey: "Launcher_AntiArc_SingleShot_01",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/DA_Item_Launcher_AntiArc_SingleShot_01",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/BP_Item_Launcher_AntiArc_SingleShot_01.BP_Item_Launcher_AntiArc_SingleShot_01_C",
        ItemActorClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/BP_WeaponActor_Launcher_AntiArc_SingleShot_01.BP_WeaponActor_Launcher_AntiArc_SingleShot_01_C",
        Weight: 4.0,
        MaxStackCount: null,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        BaseQualityLevel: null,
        IsUpgradedVariation: null,
        EquipTimeSeconds: 0.65,
        UnequipTimeSeconds: 0.4,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        ConsumedOnUse: null,
        EnablesZoom: true,
        EnablesPrediction: true,
        NonArcImpactDamage: 20.0,
        UseBulletSubsystem: true,
        BulletRadius: 7.0,
        BasePhysicalDamage: 0.0,
        BaseFirePower: 7500.0,
        BaseClipSize: 1,
        BaseReloadTimeSeconds: 3.5,
        BaseFireRate: 40.0,
        BaseBurnRate: 0.007389,
        AiArmorDamageMultiplier: 2.5,
        AiArmorPropagationMultiplier: 0.0,
        BurstSize: 1,
        LoopingReloads: null,
        LoopingReloadEntryTimeSeconds: 0.3,
        LoopingReloadLoopTimeSeconds: 1.5,
        LoopingReloadExitTimeSeconds: 0.3,
        PartialReload: true,
        PartialReloadDurationSeconds: 3.15,
        BaseCameraZoomTimeSeconds: 0.8,
        ChargeTimerDurationSeconds: 1.0,
        WalkOnSecondaryUse: true,
        Tags: ["Online.Release.1.29"],
        DropTags: ["Item.Drop.Type.Equipment.Weapon.Firearm", "Item.Drop.Rarity.03Rare"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"]);

    /// <summary>Launcher Ammo (<c>DA_Item_LauncherAmmo</c>).</summary>
    public static LauncherCatalogEntry LauncherAmmo { get; } = new LauncherCatalogEntry(
        AssetKey: "LauncherAmmo",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Shared/Projectiles/LauncherAmmo/DA_Item_LauncherAmmo",
        ItemClass: "/Game/Pioneer/Items/Launchers/Shared/Projectiles/LauncherAmmo/BP_Item_LauncherAmmo.BP_Item_LauncherAmmo_C",
        ItemActorClass: null,
        Weight: 0.1,
        MaxStackCount: 24,
        ItemCategory: 5,
        Purpose: 7,
        DevelopmentAvailability: 2,
        BaseQualityLevel: null,
        IsUpgradedVariation: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        UnequipTimeToItemsSeconds: null,
        CanDrop: false,
        ConsumedOnUse: true,
        EnablesZoom: null,
        EnablesPrediction: true,
        NonArcImpactDamage: null,
        UseBulletSubsystem: null,
        BulletRadius: null,
        BasePhysicalDamage: null,
        BaseFirePower: null,
        BaseClipSize: null,
        BaseReloadTimeSeconds: null,
        BaseFireRate: null,
        BaseBurnRate: null,
        AiArmorDamageMultiplier: null,
        AiArmorPropagationMultiplier: null,
        BurstSize: null,
        LoopingReloads: null,
        LoopingReloadEntryTimeSeconds: null,
        LoopingReloadLoopTimeSeconds: null,
        LoopingReloadExitTimeSeconds: null,
        PartialReload: null,
        PartialReloadDurationSeconds: null,
        BaseCameraZoomTimeSeconds: null,
        ChargeTimerDurationSeconds: null,
        WalkOnSecondaryUse: null,
        Tags: ["Online.Release.Base"],
        DropTags: ["Item.Drop.Tier.High", "Item.Drop.Type.Ammo.LauncherAmmo"],
        DisplayTags: []);

    /// <summary>All four extracted launcher and ammo definitions in batch 1.</summary>
    public static ImmutableArray<LauncherCatalogEntry> All { get; } =
    [
        AntiArcMedium01,
        AntiArcMedium01Ascended,
        AntiArcSingleShot01,
        LauncherAmmo,
    ];
}
