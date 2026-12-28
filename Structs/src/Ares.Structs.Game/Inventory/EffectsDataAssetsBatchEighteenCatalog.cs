using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked <c>NiagaraSettings</c> properties for an effects data asset in batch 18.
/// Absent optional fields remain explicitly <c>null</c>.
/// </summary>
public sealed record EffectsDataAssetsBatch18NiagaraSettings(
    bool? AttachToComponent,
    int? AttachmentRule,
    string? DefaultNiagaraSystemPath);

/// <summary>
/// Verified cooked <c>AudioSettings</c> properties for an effects data asset in batch 18.
/// Absent optional fields remain explicitly <c>null</c>.
/// </summary>
public sealed record EffectsDataAssetsBatch18AudioSettings(
    bool? AttachToComponent,
    int? AttachmentRule,
    double? NormalOffset,
    string? DefaultSoundPath,
    double? FadeOutTime);

/// <summary>
/// Verified cooked properties for an effects data asset (<c>DA_*</c>) in batch 18.
/// Absent setting groups remain explicitly <c>null</c>.
/// </summary>
public sealed record EffectsDataAssetsBatch18Definition(
    string Name,
    string Category,
    string DataAssetPackage,
    EffectsDataAssetsBatch18NiagaraSettings? NiagaraSettings,
    EffectsDataAssetsBatch18AudioSettings? AudioSettings);

/// <summary>
/// Effects data assets batch 18 (final 22 packages / 22 complete <c>ScriptImport:8161d736ce20790</c>
/// exports: 7 <c>Items</c>, 1 <c>Snow</c>, 3 <c>Trails</c>, 3 <c>Water</c>, 8 <c>Weapons</c>;
/// 0 remaining of 516 total) extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets
/// under <c>/Game/Pioneer/Effects/DataAssets/</c>.
/// </summary>
public static class EffectsDataAssetsBatchEighteenCatalog
{
    /// <summary>All 22 extracted effects data asset definitions in batch 18.</summary>
    public static ImmutableArray<EffectsDataAssetsBatch18Definition> All { get; } =
    [
        new(
            Name: "DA_StopUseMoss",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_StopUseMoss",
            NiagaraSettings: null,
            AudioSettings: new(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Interactables/Scavenging/Scavenge_Plant_Complete.Scavenge_Plant_Complete",
                FadeOutTime: 1)),
        new(
            Name: "DA_TarragonPart_Burst",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_TarragonPart_Burst",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Weapons/Throwable/NS_TarragonPart_Burst.NS_TarragonPart_Burst"),
            AudioSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/Grenades/ScatterGrenade/ScatterGrenade_Activate.ScatterGrenade_Activate",
                FadeOutTime: null)),
        new(
            Name: "DA_VitaShot_UseSuccess",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_VitaShot_UseSuccess",
            NiagaraSettings: null,
            AudioSettings: new(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/VitaShot/VitaShot_UseSuccess.VitaShot_UseSuccess",
                FadeOutTime: 1)),
        new(
            Name: "DA_WhiteFlagPlant",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_WhiteFlagPlant",
            NiagaraSettings: null,
            AudioSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/WhiteFlag/WhiteFlag_Plant.WhiteFlag_Plant",
                FadeOutTime: null)),
        new(
            Name: "DA_Zipline_Break",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/DA_Zipline_Break",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Items/NS_Zipline_Break.NS_Zipline_Break"),
            AudioSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                NormalOffset: 30,
                DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/Tether/TetherLineBreak.TetherLineBreak",
                FadeOutTime: null)),
        new(
            Name: "DA_Maglock_Beam",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/Maglock/DA_Maglock_Beam",
            NiagaraSettings: new(
                AttachToComponent: true,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Items/GravityGun/NS_GravityGun.NS_GravityGun"),
            AudioSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Weapons/Launcher/Abilities/MagLock.MagLock",
                FadeOutTime: 0.10000000149011612)),
        new(
            Name: "DA_Maglock_BeamBreak",
            Category: "Items",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Items/Maglock/DA_Maglock_BeamBreak",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Items/GravityGun/NS_GravityGun_Broken.NS_GravityGun_Broken"),
            AudioSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Weapons/Launcher/Abilities/MagLock_End.MagLock_End",
                FadeOutTime: null)),
        new(
            Name: "DA_BranchOverlapSnow",
            Category: "Snow",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Snow/DA_BranchOverlapSnow",
            NiagaraSettings: new(
                AttachToComponent: true,
                AttachmentRule: 2,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Prototype/TreeSnowEffects/NS_BushSnow.NS_BushSnow"),
            AudioSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Effects/Snow/Snow_FallFromBush.Snow_FallFromBush",
                FadeOutTime: null)),
        new(
            Name: "DA_GrenadeTrail_Chonk_Mortar",
            Category: "Trails",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Trails/DA_GrenadeTrail_Chonk_Mortar",
            NiagaraSettings: new(
                AttachToComponent: true,
                AttachmentRule: 2,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Enemies/Peppermint/NS_Peppermint_GrenadeTrail.NS_Peppermint_GrenadeTrail"),
            AudioSettings: null),
        new(
            Name: "DA_GrenadeTrail_EMP",
            Category: "Trails",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Trails/DA_GrenadeTrail_EMP",
            NiagaraSettings: new(
                AttachToComponent: true,
                AttachmentRule: 2,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Weapons/Trails/NS_GrenadeTrail_EMP.NS_GrenadeTrail_EMP"),
            AudioSettings: null),
        new(
            Name: "DA_ProjectileTrail_Rose",
            Category: "Trails",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Trails/DA_ProjectileTrail_Rose",
            NiagaraSettings: new(
                AttachToComponent: true,
                AttachmentRule: 2,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Enemies/Frigate/NS_Frigate_MainGun_ProjectileTrail.NS_Frigate_MainGun_ProjectileTrail"),
            AudioSettings: null),
        new(
            Name: "DA_EnterWater_Default",
            Category: "Water",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Water/DA_EnterWater_Default",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Materials/PSN_EnterWater.PSN_EnterWater"),
            AudioSettings: new(
                AttachToComponent: true,
                AttachmentRule: null,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/PhysicsObjects/Water/WaterSplash.WaterSplash",
                FadeOutTime: null)),
        new(
            Name: "DA_EnterWater_Projectile",
            Category: "Water",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Water/DA_EnterWater_Projectile",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Water/NS_WaterSplash_XSmall.NS_WaterSplash_XSmall"),
            AudioSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Weapons/Projectiles/BulletImpacts/BulletImpact_Water.BulletImpact_Water",
                FadeOutTime: null)),
        new(
            Name: "DA_ExitWater_Default",
            Category: "Water",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Water/DA_ExitWater_Default",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Materials/PSN_ExitWater.PSN_ExitWater"),
            AudioSettings: new(
                AttachToComponent: true,
                AttachmentRule: 2,
                NormalOffset: null,
                DefaultSoundPath: "/Game/Pioneer/Audio/Character/Movement/Footstep/Water/Character_Movement_ExitWater.Character_Movement_ExitWater",
                FadeOutTime: null)),
        new(
            Name: "DA_Projectile_Trail_BullcrabTaser",
            Category: "Weapons",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Weapons/Trails/DA_Projectile_Trail_BullcrabTaser",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Weapons/Trails/NS_Projectile_Trail_BullcrabTaser.NS_Projectile_Trail_BullcrabTaser"),
            AudioSettings: null),
        new(
            Name: "DA_Projectile_Trail_HandgunBullets_02",
            Category: "Weapons",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Weapons/Trails/DA_Projectile_Trail_HandgunBullets_02",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Weapons/Trails/PSN_Projectile_Trail_SniperBullets.PSN_Projectile_Trail_SniperBullets"),
            AudioSettings: null),
        new(
            Name: "DA_Projectile_Trail_LightDroneBullets",
            Category: "Weapons",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Weapons/Trails/DA_Projectile_Trail_LightDroneBullets",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Weapons/Trails/PSN_Projectile_Trail_LightDroneBullets.PSN_Projectile_Trail_LightDroneBullets"),
            AudioSettings: null),
        new(
            Name: "DA_Projectile_Trail_RifleBullets",
            Category: "Weapons",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Weapons/Trails/DA_Projectile_Trail_RifleBullets",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Weapons/Trails/PSN_Projectile_Trail_RifleBullets.PSN_Projectile_Trail_RifleBullets"),
            AudioSettings: null),
        new(
            Name: "DA_Projectile_Trail_SMGBullets",
            Category: "Weapons",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Weapons/Trails/DA_Projectile_Trail_SMGBullets",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Weapons/Trails/PSN_Projectile_Trail_SMGBullets.PSN_Projectile_Trail_SMGBullets"),
            AudioSettings: null),
        new(
            Name: "DA_Projectile_Trail_ShotgunPellets",
            Category: "Weapons",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Weapons/Trails/DA_Projectile_Trail_ShotgunPellets",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Weapons/Trails/PSN_Projectile_Trail_ShotgunPellets.PSN_Projectile_Trail_ShotgunPellets"),
            AudioSettings: null),
        new(
            Name: "DA_Projectile_Trail_SniperBullets",
            Category: "Weapons",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Weapons/Trails/DA_Projectile_Trail_SniperBullets",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Weapons/Trails/PSN_Projectile_Trail_SniperBullets.PSN_Projectile_Trail_SniperBullets"),
            AudioSettings: null),
        new(
            Name: "DA_Projectile_Trail_HandgunBullets",
            Category: "Weapons",
            DataAssetPackage: "/Game/Pioneer/Effects/DataAssets/Weapons/trails/DA_Projectile_Trail_HandgunBullets",
            NiagaraSettings: new(
                AttachToComponent: null,
                AttachmentRule: null,
                DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Weapons/Trails/PSN_Projectile_Trail_RifleBullets.PSN_Projectile_Trail_RifleBullets"),
            AudioSettings: null),
    ];
}
