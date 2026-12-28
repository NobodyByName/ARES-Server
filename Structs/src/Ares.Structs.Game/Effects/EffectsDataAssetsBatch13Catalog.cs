using System.Collections.Immutable;

namespace Ares.Structs.Game.Effects;

/// <summary>Decoded <c>NiagaraSettings</c> subset from <c>next-batch-effects-dataassets-13.json</c>.</summary>
public sealed record EffectNiagaraSettings(
    bool? UseNiagaraDataChannel,
    string? DefaultNiagaraSystemPath,
    string? NiagaraDataChannelPath,
    string? DataChannelDefaultNiagaraSystemPath);

/// <summary>Decoded <c>AudioSettings</c> subset from <c>next-batch-effects-dataassets-13.json</c>.</summary>
public sealed record EffectAudioSettings(
    string? DefaultSoundPath,
    double? NormalOffset,
    double? FadeOutTime);

/// <summary>Decoded <c>DecalSettings</c> subset from <c>next-batch-effects-dataassets-13.json</c>.</summary>
public sealed record EffectDecalSettings(
    bool? AttachToComponent,
    string? DefaultDecalMaterialPath,
    double? DefaultDecalLifeTime,
    double? DefaultDecalFadeOutTime);

/// <summary>Decoded <c>CameraShakeSettings</c> subset from <c>next-batch-effects-dataassets-13.json</c>. Unresolved import paths remain <see langword="null"/>.</summary>
public sealed record EffectCameraShakeSettings(
    bool? EnableCameraShake,
    int? CameraShakeClassImport,
    string? CameraShakeClassPath,
    double? InnerRadius,
    double? OuterRadius,
    double? Falloff);

/// <summary>Decoded <c>ForceFeedbackSettings</c> subset from <c>next-batch-effects-dataassets-13.json</c>.</summary>
public sealed record EffectForceFeedbackSettings(
    string? ForceFeedbackEffectPath,
    string? AttenuationSettingsPath);

/// <summary>Cooked effect data asset entry from <c>next-batch-effects-dataassets-13.json</c>. Absent setting groups remain <see langword="null"/>.</summary>
public sealed record EffectsDataAssetsBatch13Entry(
    string Name,
    string DataAssetPath,
    string Category,
    EffectNiagaraSettings? NiagaraSettings,
    EffectAudioSettings? AudioSettings,
    EffectDecalSettings? DecalSettings,
    EffectCameraShakeSettings? CameraShakeSettings,
    EffectForceFeedbackSettings? ForceFeedbackSettings);

/// <summary>
/// Verified catalog of all 25 cooked assets (25 complete <c>ScriptImport:8161d736ce20790</c> exports)
/// in <c>next-batch-effects-dataassets-13.json</c> from <c>/Game/Pioneer/Effects/DataAssets/</c> (3 <c>Gameplay</c>, 22 <c>Impacts</c>; 122 remaining).
/// Absent optional settings and unresolved import paths remain explicitly <see langword="null"/>.
/// </summary>
public static class EffectsDataAssetsBatch13Catalog
{
    /// <summary>All 25 effect data asset entries in batch 13.</summary>
    public static ImmutableArray<EffectsDataAssetsBatch13Entry> Entries { get; } =
    [
        new("DA_WalkerPayload_Explosion", "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_WalkerPayload_Explosion", "Gameplay", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Gameplay/NS_WalkerPayload_Explosion.NS_WalkerPayload_Explosion", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/Explosions/Explosion_Large.Explosion_Large", 100d, null), new EffectDecalSettings(false, "/Game/Pioneer/Effects/Materials/Generic/Decals/MI_FX_VolumeScorchMarkDecal_TimedExplosive.MI_FX_VolumeScorchMarkDecal_TimedExplosive", 30d, 5d), new EffectCameraShakeSettings(true, -2, null, 500d, 2500d, 10d), null),
        new("DA_WalkerPayload_Ticking", "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_WalkerPayload_Ticking", "Gameplay", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Gameplay/NS_WalkerPayload_Ticking.NS_WalkerPayload_Ticking", null, null), null, null, null, null),
        new("DA_WalkerPayload_Windup", "/Game/Pioneer/Effects/DataAssets/Gameplay/DA_WalkerPayload_Windup", "Gameplay", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Gameplay/NS_WalkerPayload_Windup.NS_WalkerPayload_Windup", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/Interactables/Collector/Collector_Payload_Windup.Collector_Payload_Windup", null, null), null, null, null),
        new("DA_Impact_Character", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impact_Character", "Impacts", new EffectNiagaraSettings(null, null, null, null), new EffectAudioSettings("/Game/Pioneer/Audio/Character/Movement/Foley/Collision/Ragdoll/Ragdoll_Impact_Generic.Ragdoll_Impact_Generic", 30d, null), null, null, null),
        new("DA_Impact_DroneLanding", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impact_DroneLanding", "Impacts", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Enemies/Drone/PSN_Drone_LandingImpact.PSN_Drone_LandingImpact", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/Drones/Drone_AirDrop/Drone_AirDrop_Impact.Drone_AirDrop_Impact", 20d, 2d), null, null, null),
        new("DA_Impact_DroneLanding_Heavy", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impact_DroneLanding_Heavy", "Impacts", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Enemies/Drone/PSN_Drone_LandingImpact.PSN_Drone_LandingImpact", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/Drones/Drone_AirDrop/DroneHeavy_AirDrop_Impact.DroneHeavy_AirDrop_Impact", 20d, 1d), null, null, null),
        new("DA_Impact_DroneLanding_Light", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impact_DroneLanding_Light", "Impacts", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Enemies/Drone/PSN_Drone_LandingImpact.PSN_Drone_LandingImpact", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/Drones/Drone_AirDrop/Drone_AirDrop_Impact.Drone_AirDrop_Impact", 20d, 1d), null, null, null),
        new("DA_Impact_Redirection_Debris_Landing", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impact_Redirection_Debris_Landing", "Impacts", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Enemies/Drone/NS_Redirection_Debris_LandingImpact.NS_Redirection_Debris_LandingImpact", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/Drones/Drone_AirDrop/Drone_AirDrop_Impact.Drone_AirDrop_Impact", 150d, 2d), null, null, null),
        new("DA_Impact_Redirection_SupplyDrop_Landing", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impact_Redirection_SupplyDrop_Landing", "Impacts", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Enemies/Drone/NS_Redirection_SupplyDrop_LandingImpact.NS_Redirection_SupplyDrop_LandingImpact", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/Drones/Drone_AirDrop/DroneHeavy_AirDrop_Impact.DroneHeavy_AirDrop_Impact", 150d, 2d), new EffectDecalSettings(null, "/Game/Pioneer/Effects/Materials/Generic/Decals/MI_FX_GrenadeScorchMark.MI_FX_GrenadeScorchMark", null, null), null, null),
        new("DA_Impact_XRounds", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impact_XRounds", "Impacts", new EffectNiagaraSettings(true, "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NS_Impact_XRounds.NS_Impact_XRounds", "/Game/Pioneer/Effects/DataChannels/NDC_BulletImpacts.NDC_BulletImpacts", "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NDC/NS_NDC_Impact_XRounds.NS_NDC_Impact_XRounds"), new EffectAudioSettings("/Game/Pioneer/Audio/Explosions/ExplosiveBullets/ExplosiveBulletImpact.ExplosiveBulletImpact", 30d, 10d), new EffectDecalSettings(false, "/Game/Pioneer/Effects/Materials/Generic/Decals/MI_FX_ScorchMark_XRounds.MI_FX_ScorchMark_XRounds", null, 5d), new EffectCameraShakeSettings(true, -2, null, 200d, null, null), new EffectForceFeedbackSettings("/Game/Pioneer/Effects/ForceFeedback/FFE_Short.FFE_Short", "/Game/Pioneer/Effects/ForceFeedback/FFE_Attenuation_Short.FFE_Attenuation_Short")),
        new("DA_Impacts_AntiArcLauncher_NonArc", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_AntiArcLauncher_NonArc", "Impacts", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Weapons/Projectiles/NS_BounceProjectile_AntiArcLauncher.NS_BounceProjectile_AntiArcLauncher", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/Weapons/Projectiles/BulletImpacts/40mmShell_Dud_Impact.40mmShell_Dud_Impact", 15d, 5d), new EffectDecalSettings(false, "/Game/Pioneer/Items/Projectiles/Shared/Blockout/projectile_materials/M_ProjectileImpactDecal_Generic.M_ProjectileImpactDecal_Generic", 50d, 2d), null, null),
        new("DA_Impacts_BeamRifle", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_BeamRifle", "Impacts", new EffectNiagaraSettings(true, "/Game/Pioneer/Effects/Systems/Materials/Impact/PSN_Impact_BeamRifle.PSN_Impact_BeamRifle", "/Game/Pioneer/Effects/DataChannels/NDC_BulletImpacts.NDC_BulletImpacts", "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NDC/NS_NDC_Impact_BeamRifle.NS_NDC_Impact_BeamRifle"), new EffectAudioSettings("/Game/Pioneer/Audio/Weapons/Projectiles/BulletImpacts/BulletImpact_BeamRifle.BulletImpact_BeamRifle", 15d, 4d), new EffectDecalSettings(false, "/Game/Pioneer/Effects/Materials/Decals/BulletImpacts/MI_FX_ImpactDecal_Beam_Manmade.MI_FX_ImpactDecal_Beam_Manmade", 50d, 2d), null, null),
        new("DA_Impacts_Default", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_Default", "Impacts", new EffectNiagaraSettings(true, "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NS_Impact_Default.NS_Impact_Default", "/Game/Pioneer/Effects/DataChannels/NDC_BulletImpacts.NDC_BulletImpacts", "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NDC/NS_NDC_Impact_Default.NS_NDC_Impact_Default"), new EffectAudioSettings("/Game/Pioneer/Audio/Weapons/Projectiles/BulletImpacts/BulletImpact.BulletImpact", 15d, 4d), new EffectDecalSettings(false, "/Game/Pioneer/Items/Projectiles/Shared/Blockout/projectile_materials/M_ProjectileImpactDecal_Generic.M_ProjectileImpactDecal_Generic", 50d, 2d), null, null),
        new("DA_Impacts_EnergyShotgun", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_EnergyShotgun", "Impacts", null, new EffectAudioSettings("/Game/Pioneer/Audio/Weapons/Projectiles/BulletImpacts/BulletImpact_EnergyShotgun.BulletImpact_EnergyShotgun", 15d, 1d), null, null, null),
        new("DA_Impacts_HeavyDrone_FocusBeam", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_HeavyDrone_FocusBeam", "Impacts", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Enemies/HeavyDroneLaser/NS_HeavyDroneLaser_FocusBeam_Impact.NS_HeavyDroneLaser_FocusBeam_Impact", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/Weapons/Laser/Laser_HeavyDrone_Impact_Rapid.Laser_HeavyDrone_Impact_Rapid", 100d, 1d), null, null, null),
        new("DA_Impacts_HeavyDrone_Laser", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_HeavyDrone_Laser", "Impacts", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Enemies/HeavyDroneLaser/NS_HeavyDroneLaser_MainLaser_Impact.NS_HeavyDroneLaser_MainLaser_Impact", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/Weapons/Laser/Laser_HeavyDrone_Impact.Laser_HeavyDrone_Impact", 100d, 4d), null, null, null),
        new("DA_Impacts_Incendiary", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_Incendiary", "Impacts", new EffectNiagaraSettings(true, "/Game/Pioneer/Effects/Systems/Materials/Impact/New/Incendiary/NS_Impact_Default_Incendiary.NS_Impact_Default_Incendiary", "/Game/Pioneer/Effects/DataChannels/NDC_BulletImpacts.NDC_BulletImpacts", "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NDC/NS_NDC_Impact_Default.NS_NDC_Impact_Default"), new EffectAudioSettings("/Game/Pioneer/Audio/Weapons/Projectiles/BulletImpacts/Incendiary/BulletImpact_Incendiary.BulletImpact_Incendiary", 15d, 4d), new EffectDecalSettings(false, "/Game/Pioneer/Items/Projectiles/Shared/Blockout/projectile_materials/M_ProjectileImpactDecal_Generic.M_ProjectileImpactDecal_Generic", 50d, 2d), null, null),
        new("DA_Impacts_Incendiary_FireAddon", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_Incendiary_FireAddon", "Impacts", new EffectNiagaraSettings(true, null, "/Game/Pioneer/Effects/DataChannels/NDC_BulletImpacts.NDC_BulletImpacts", "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NDC/NS_NDC_Impact_FireAddon.NS_NDC_Impact_FireAddon"), null, null, null, null),
        new("DA_Impacts_Large", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_Large", "Impacts", new EffectNiagaraSettings(true, "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NS_Impact_Default.NS_Impact_Default", "/Game/Pioneer/Effects/DataChannels/NDC_BulletImpacts.NDC_BulletImpacts", "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NDC/NS_NDC_Impact_Default.NS_NDC_Impact_Default"), new EffectAudioSettings("/Game/Pioneer/Audio/Weapons/Projectiles/BulletImpacts/BulletImpact.BulletImpact", 15d, 4d), new EffectDecalSettings(false, "/Game/Pioneer/Items/Projectiles/Shared/Blockout/projectile_materials/M_ProjectileImpactDecal_Generic.M_ProjectileImpactDecal_Generic", 50d, 2d), null, null),
        new("DA_Impacts_Laser", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_Laser", "Impacts", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Enemies/Peppermint/NS_Peppermint_Impact_Laser.NS_Peppermint_Impact_Laser", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/Weapons/Laser/Laser_Large_Impact.Laser_Large_Impact", 100d, 1d), null, null, null),
        new("DA_Impacts_Laser_FocusBeam", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_Laser_FocusBeam", "Impacts", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Enemies/Peppermint/NS_Peppermint_Impact_Laser_FocusBeam.NS_Peppermint_Impact_Laser_FocusBeam", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/Weapons/Laser/Laser_Large_Impact.Laser_Large_Impact", 100d, 1d), null, null, null),
        new("DA_Impacts_NoDamage", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_NoDamage", "Impacts", new EffectNiagaraSettings(true, "/Game/Pioneer/Effects/Systems/Materials/Impact/Prototype/PSN_HitIndicator_EnemyNoDamage.PSN_HitIndicator_EnemyNoDamage", "/Game/Pioneer/Effects/DataChannels/NDC_EnemyHitIndicator.NDC_EnemyHitIndicator", "/Game/Pioneer/Effects/Systems/Materials/Impact/Prototype/NS_NDC_HitIndicator_EnemyNoDamage.NS_NDC_HitIndicator_EnemyNoDamage"), new EffectAudioSettings("/Game/Pioneer/Audio/Weapons/Projectiles/BulletImpacts/HitIndicator_NoDamage.HitIndicator_NoDamage", null, 4d), null, null, null),
        new("DA_Impacts_Rock", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_Rock", "Impacts", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NoGlow/NS_Impact_Default_NoGlow.NS_Impact_Default_NoGlow", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/PhysicsObjects/Rock/RockCollision_Dirt.RockCollision_Dirt", null, null), null, null, null),
        new("DA_Impacts_Simple_Rock", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_Simple_Rock", "Impacts", new EffectNiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NoGlow/NS_Impact_Default_NoGlow.NS_Impact_Default_NoGlow", null, null), new EffectAudioSettings("/Game/Pioneer/Audio/PhysicsObjects/Rock/Physics_Rock_Impact_Generic.Physics_Rock_Impact_Generic", null, null), null, null, null),
        new("DA_Impacts_Sniper", "/Game/Pioneer/Effects/DataAssets/Impacts/DA_Impacts_Sniper", "Impacts", new EffectNiagaraSettings(true, "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NS_Impact_Default.NS_Impact_Default", "/Game/Pioneer/Effects/DataChannels/NDC_BulletImpacts.NDC_BulletImpacts", "/Game/Pioneer/Effects/Systems/Materials/Impact/New/NDC/NS_NDC_Impact_Default.NS_NDC_Impact_Default"), new EffectAudioSettings("/Game/Pioneer/Audio/Weapons/Projectiles/BulletImpacts/BulletImpact_Sniper.BulletImpact_Sniper", 15d, 4d), new EffectDecalSettings(false, "/Game/Pioneer/Items/Projectiles/Shared/Blockout/projectile_materials/M_ProjectileImpactDecal_Generic.M_ProjectileImpactDecal_Generic", 50d, 2d), null, null),
    ];
}
