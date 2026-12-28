using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked <c>NiagaraSettings</c> properties for an effects data asset in batch 14.
/// Undecoded <c>SurfaceTypeMappings</c> property-bag values remain explicitly <c>null</c>.
/// </summary>
public sealed record EffectsDataAssetsBatch14NiagaraSettings(
    bool? AttachToComponent,
    int? AttachmentRule,
    string? DefaultNiagaraSystemPath,
    ImmutableArray<string>? SurfaceTypeKeys);

/// <summary>
/// Verified cooked <c>AudioSettings</c> properties for an effects data asset in batch 14.
/// Undecoded <c>SurfaceTypeMappings</c> property-bag values and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record EffectsDataAssetsBatch14AudioSettings(
    bool? AttachToComponent,
    int? AttachmentRule,
    double? NormalOffset,
    string? DefaultSoundPath,
    double? FadeOutTime,
    ImmutableArray<string>? SurfaceTypeKeys);

/// <summary>
/// Verified cooked <c>DecalRadius</c> vector for a decal setting in batch 14.
/// </summary>
public sealed record EffectsDataAssetsBatch14Vector3(double X, double Y, double Z);

/// <summary>
/// Verified cooked <c>DecalSettings</c> properties for an effects data asset in batch 14.
/// Undecoded <c>SurfaceTypeMappings</c> property-bag values and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record EffectsDataAssetsBatch14DecalSettings(
    bool? AttachToComponent,
    string? DefaultDecalMaterialPath,
    EffectsDataAssetsBatch14Vector3? DecalRadius,
    double? RandomScaleFactor,
    double? LifeTime,
    double? FadeOutTime,
    ImmutableArray<string>? SurfaceTypeKeys);

/// <summary>
/// Verified cooked properties for an effects data asset (<c>DA_*</c>) in batch 14.
/// Absent setting groups remain explicitly <c>null</c>.
/// </summary>
public sealed record EffectsDataAssetsBatch14Definition(
    string Name,
    string Category,
    string DataAssetPackage,
    EffectsDataAssetsBatch14NiagaraSettings? NiagaraSettings,
    EffectsDataAssetsBatch14AudioSettings? AudioSettings,
    EffectsDataAssetsBatch14DecalSettings? DecalSettings);

/// <summary>
/// Effects data assets batch 14 (25 packages / 25 complete <c>ScriptImport:8161d736ce20790</c>
/// exports: 2 <c>Impacts</c> and 23 <c>Items</c>; 97 remaining) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Effects/DataAssets/</c>.
/// </summary>
public static class EffectsDataAssetsBatchFourteenCatalog
{
    /// <summary>All 25 extracted effects data asset definitions in batch 14.</summary>
    public static ImmutableArray<EffectsDataAssetsBatch14Definition> All { get; } =
    [
        new(
            Name: "DA_Impacts_Taser",
            Category: "Impacts",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_Taser",
            NiagaraSettings: new EffectsDataAssetsBatch14NiagaraSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NS_Impact_Default.NS_Impact_Default",
                SurfaceTypeKeys: ["SurfaceType1", "SurfaceType2", "SurfaceType3", "SurfaceType4", "SurfaceType5", "SurfaceType6", "SurfaceType7", "SurfaceType8", "SurfaceType9", "SurfaceType10", "SurfaceType11", "SurfaceType12", "SurfaceType14", "SurfaceType15", "SurfaceType17", "SurfaceType18", "SurfaceType19", "SurfaceType20", "SurfaceType21", "SurfaceType22", "SurfaceType23", "SurfaceType24", "SurfaceType25", "SurfaceType26", "SurfaceType27", "SurfaceType30", "SurfaceType31", "SurfaceType32", "SurfaceType33", "SurfaceType34", "SurfaceType35", "SurfaceType36", "SurfaceType28", "SurfaceType29", "SurfaceType37", "SurfaceType38"]),
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                NormalOffset: 15,
                DefaultSoundPath: "/Game/Pioneer/Audio/Weapons/Projectiles/BulletImpacts/BulletImpact_Taser.BulletImpact_Taser",
                FadeOutTime: 4,
                SurfaceTypeKeys: null),
            DecalSettings: new EffectsDataAssetsBatch14DecalSettings(
                AttachToComponent: false,
                DefaultDecalMaterialPath: "/Game/Pioneer/Items/Projectiles/Shared/Blockout/projectile_materials/M_ProjectileImpactDecal_Generic.M_ProjectileImpactDecal_Generic",
                DecalRadius: new EffectsDataAssetsBatch14Vector3(2, 5, 5),
                RandomScaleFactor: 2,
                LifeTime: 25,
                FadeOutTime: 2,
                SurfaceTypeKeys: ["SurfaceType9", "SurfaceType1", "SurfaceType2", "SurfaceType3", "SurfaceType5", "SurfaceType6", "SurfaceType7", "SurfaceType8", "SurfaceType11", "SurfaceType12", "SurfaceType18", "SurfaceType14", "SurfaceType15", "SurfaceType25", "SurfaceType21", "SurfaceType19", "SurfaceType20", "SurfaceType22", "SurfaceType23", "SurfaceType24", "SurfaceType26", "SurfaceType30", "SurfaceType17", "SurfaceType37", "SurfaceType38", "SurfaceType10"])),
        new(
            Name: "DA_Impacts_Tiny",
            Category: "Impacts",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_Tiny",
            NiagaraSettings: new EffectsDataAssetsBatch14NiagaraSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NS_Impact_Default.NS_Impact_Default",
                SurfaceTypeKeys: ["SurfaceType1", "SurfaceType2", "SurfaceType3", "SurfaceType4", "SurfaceType5", "SurfaceType6", "SurfaceType7", "SurfaceType8", "SurfaceType9", "SurfaceType10", "SurfaceType11", "SurfaceType12", "SurfaceType14", "SurfaceType15", "SurfaceType17", "SurfaceType18", "SurfaceType19", "SurfaceType20", "SurfaceType21", "SurfaceType22", "SurfaceType23", "SurfaceType24", "SurfaceType25", "SurfaceType26", "SurfaceType27", "SurfaceType30", "SurfaceType31", "SurfaceType32", "SurfaceType33", "SurfaceType34", "SurfaceType35", "SurfaceType36", "SurfaceType28", "SurfaceType29", "SurfaceType13", "SurfaceType37", "SurfaceType38"]),
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                NormalOffset: 15,
                DefaultSoundPath: "/Game/Pioneer/Audio/Weapons/Projectiles/BulletImpacts/BulletImpact.BulletImpact",
                FadeOutTime: 4,
                SurfaceTypeKeys: ["SurfaceType14", "SurfaceType6", "SurfaceType15", "SurfaceType24", "SurfaceType22", "SurfaceType11", "SurfaceType9", "SurfaceType8", "SurfaceType16", "SurfaceType7", "SurfaceType28", "SurfaceType29", "SurfaceType30", "SurfaceType1", "SurfaceType25", "SurfaceType26", "SurfaceType32", "SurfaceType27", "SurfaceType34", "SurfaceType35", "SurfaceType2", "SurfaceType23", "SurfaceType18", "SurfaceType21", "SurfaceType33", "SurfaceType31", "SurfaceType13", "SurfaceType37", "SurfaceType36", "SurfaceType12", "SurfaceType19", "SurfaceType20"]),
            DecalSettings: new EffectsDataAssetsBatch14DecalSettings(
                AttachToComponent: false,
                DefaultDecalMaterialPath: "/Game/Pioneer/Items/Projectiles/Shared/Blockout/projectile_materials/M_ProjectileImpactDecal_Generic.M_ProjectileImpactDecal_Generic",
                DecalRadius: new EffectsDataAssetsBatch14Vector3(6, 3.125, 3.125),
                RandomScaleFactor: 2,
                LifeTime: 50,
                FadeOutTime: 2,
                SurfaceTypeKeys: ["SurfaceType9", "SurfaceType1", "SurfaceType2", "SurfaceType3", "SurfaceType5", "SurfaceType6", "SurfaceType7", "SurfaceType8", "SurfaceType11", "SurfaceType12", "SurfaceType18", "SurfaceType14", "SurfaceType15", "SurfaceType25", "SurfaceType21", "SurfaceType19", "SurfaceType20", "SurfaceType22", "SurfaceType23", "SurfaceType24", "SurfaceType26", "SurfaceType30", "SurfaceType17", "SurfaceType27", "SurfaceType34", "SurfaceType35", "SurfaceType33", "SurfaceType32", "SurfaceType37", "SurfaceType38", "SurfaceType10"])),
        new(
            Name: "DA_AdrenalineShot_UseSuccess",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_AdrenalineShot_UseSuccess",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/AdrenalineShot/AdrenalineShot_UseSuccess.AdrenalineShot_UseSuccess",
                FadeOutTime: 1,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_AmmoCrate_Deploy",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_AmmoCrate_Deploy",
            NiagaraSettings: null,
            AudioSettings: null,
            DecalSettings: null),
        new(
            Name: "DA_ArmourPatcher_Complete",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_ArmourPatcher_Complete",
            NiagaraSettings: new EffectsDataAssetsBatch14NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Items/NS_Armor_Recharge.NS_Armor_Recharge",
                SurfaceTypeKeys: null),
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/ShieldCharger/ShieldCharger_Complete.ShieldCharger_Complete",
                FadeOutTime: 3,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_ArmourPatcher_OverTime_Complete",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_ArmourPatcher_OverTime_Complete",
            NiagaraSettings: new EffectsDataAssetsBatch14NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Items/NS_Armor_Recharge.NS_Armor_Recharge",
                SurfaceTypeKeys: null),
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/ShieldCharger/ShieldChargerSmall_Complete.ShieldChargerSmall_Complete",
                FadeOutTime: 3,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_ArmourPatcher_OverTime_FullyCharged",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_ArmourPatcher_OverTime_FullyCharged",
            NiagaraSettings: new EffectsDataAssetsBatch14NiagaraSettings(
                AttachToComponent: true,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Items/NS_Armor_Recharge.NS_Armor_Recharge",
                SurfaceTypeKeys: null),
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/ShieldCharger/ShieldCharge_Overtime_FullyCharged.ShieldCharge_Overtime_FullyCharged",
                FadeOutTime: 3,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Barricade_Damaged",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Barricade_Damaged",
            NiagaraSettings: new EffectsDataAssetsBatch14NiagaraSettings(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Items/NS_Barricade_Damaged.NS_Barricade_Damaged",
                SurfaceTypeKeys: null),
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: null,
                AttachmentRule: 2,
                NormalOffset: 50,
                DefaultSoundPath: "/Game/Pioneer/Audio/Destruction/Destruction_Barricade_Partial.Destruction_Barricade_Partial",
                FadeOutTime: 3,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_ConsumeFruit_Complete",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_ConsumeFruit_Complete",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/Fruits/Consume_Fruit_Complete.Consume_Fruit_Complete",
                FadeOutTime: 1,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Defibrillator_Complete",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Defibrillator_Complete",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/Defib/Defib_UseSuccess.Defib_UseSuccess",
                FadeOutTime: 4,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Drink_Complete",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Drink_Complete",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Character/Ingest/Drink_Complete.Drink_Complete",
                FadeOutTime: 2,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_ARCAlloy",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_ARCAlloy",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_ARCAlloy.Grab_ARCAlloy",
                FadeOutTime: 1,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_ARCCircuitry",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_ARCCircuitry",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_ARCCurcuitry.Grab_ARCCurcuitry",
                FadeOutTime: 1,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_ARCCore",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_ARCCore",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_ARCCore.Grab_ARCCore",
                FadeOutTime: null,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_ARCCoreBig",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_ARCCoreBig",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_ARCPowerCoreBig.Grab_ARCPowerCoreBig",
                FadeOutTime: null,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_AdvancedElectricalComponents",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_AdvancedElectricalComponents",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_AdvancedElectricalComponents.Grab_AdvancedElectricalComponents",
                FadeOutTime: null,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_AirFilter",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_AirFilter",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_AirFilter.Grab_AirFilter",
                FadeOutTime: null,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_Ammo_Energy",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Ammo_Energy",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Ammo_Energy.Grab_Ammo_Energy",
                FadeOutTime: null,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_Ammo_Heavy",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Ammo_Heavy",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Ammo_Heavy.Grab_Ammo_Heavy",
                FadeOutTime: null,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_Ammo_Launcher",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Ammo_Launcher",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Ammo_Launcher.Grab_Ammo_Launcher",
                FadeOutTime: null,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_Ammo_Light",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Ammo_Light",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Ammo_Light.Grab_Ammo_Light",
                FadeOutTime: null,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_Ammo_Medium",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Ammo_Medium",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Ammo_Medium.Grab_Ammo_Medium",
                FadeOutTime: null,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_Ammo_Shotgun",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Ammo_Shotgun",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Ammo_Shotgun.Grab_Ammo_Shotgun",
                FadeOutTime: null,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_Apple",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Apple",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Apple.Grab_Apple",
                FadeOutTime: null,
                SurfaceTypeKeys: null),
            DecalSettings: null),
        new(
            Name: "DA_Grab_ArmorPatcher",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_ArmorPatcher",
            NiagaraSettings: null,
            AudioSettings: new EffectsDataAssetsBatch14AudioSettings(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_ArmorPatcher.Grab_ArmorPatcher",
                FadeOutTime: null,
                SurfaceTypeKeys: null),
            DecalSettings: null),
    ];
}
