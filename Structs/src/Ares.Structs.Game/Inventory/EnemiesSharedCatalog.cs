using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked aim-assist part setup data asset under <c>/Game/Pioneer/Enemies/Shared/AimAssist/</c>.</summary>
public sealed record AimAssistPartSetupDefinition(
    string Name,
    string DataAssetPath,
    string CategoryTag,
    double? AcquisitionCapsuleRadiusMultiplier,
    double? AcquisitionCapsuleHalfHeightMultiplier,
    double? AcquisitionLostCapsuleRadiusMultiplier,
    double? AcquisitionLostCapsuleHalfHeightMultiplier);

/// <summary>Cooked shared enemy effect data asset (<c>NiagaraSettings</c>, <c>AudioSettings</c>, <c>DecalSettings</c>, <c>CameraShakeSettings</c>, <c>ForceFeedbackSettings</c>).</summary>
public sealed record SharedEnemyEffectDefinition(
    string Name,
    string DataAssetPath,
    bool? NiagaraAttachToComponent,
    int? NiagaraAttachmentRule,
    bool? NiagaraForceDestroyOnStop,
    string? NiagaraSystemPath,
    bool? AudioAttachToComponent,
    int? AudioAttachmentRule,
    int? AudioNormalOffset,
    double? AudioFadeOutTime,
    string? AudioDefaultSoundPath,
    int AudioSurfaceTypeMappingCount,
    bool? DecalAttachToComponent,
    string? DecalMaterialPath,
    bool? EnableCameraShake,
    int? CameraShakeClassImport,
    string? CameraShakeClassPath,
    double? CameraShakeInnerRadius,
    double? CameraShakeOuterRadius,
    string? ForceFeedbackEffectPath,
    string? ForceFeedbackAttenuationPath,
    int? HapticEffectImport,
    string? HapticEffectPath);

/// <summary>Cooked persistence identifier data asset (<c>DA_Persistence_*</c>).</summary>
public sealed record SharedEnemyPersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    long AssetId);

/// <summary>Single attribute health row inside <c>DA_Balancing_C_BasicBot</c>.</summary>
public sealed record EnemyPartHealthDefinition(
    string IdentifierQueryName,
    double Health);

/// <summary>Single grab force row inside <c>DA_Balancing_C_BasicBot</c>.</summary>
public sealed record EnemyForceDataGrabDefinition(
    string IdentifierQueryName,
    double VerySmall,
    double Small,
    double Medium,
    double Heavy,
    double VeryHeavy);

/// <summary>Cooked <c>DA_Balancing_C_BasicBot</c> data asset.</summary>
public sealed record SharedEnemyBalancingDefinition(
    string Name,
    string DataAssetPath,
    string EntryName,
    ImmutableArray<EnemyPartHealthDefinition> AttributeData,
    ImmutableArray<EnemyForceDataGrabDefinition> ForceDataGrabs);

/// <summary>Cooked behavior utility asset (<c>DA_SnitchPinger_ThrowOff_Utility</c>). Secondary <c>BTUtilityCalculationData</c> export is undecoded and left <see langword="null"/>.</summary>
public sealed record SharedEnemyBehaviorUtilityDefinition(
    string Name,
    string DataAssetPath,
    int SpecificSense,
    int TimeSinceSensedKeyCount,
    string? UndecodedUtilityCalculationData);

/// <summary>Cooked empty part scavenge setup asset (<c>Da_PartScavengeSetup_Empty</c>).</summary>
public sealed record PartScavengeSetupDefinition(
    string Name,
    string DataAssetPath,
    int DecodedPropertyCount);

/// <summary>Single part dismemberment entry inside a cooked <c>*_Dismemberment</c> asset.</summary>
public sealed record DismembermentEntryDefinition(
    string UserDescription,
    double ProbabilityOfBreakingOff,
    bool StayAttachedEvenIfDirectlyDestroyed,
    double StaggeredIndirectDestructionProbability,
    double TimeRangeLowerBound,
    double TimeRangeUpperBound);

/// <summary>Cooked dismemberment data asset under <c>/Game/Pioneer/Enemies/Shared/Dismemberment/</c>.</summary>
public sealed record DismembermentSetupDefinition(
    string Name,
    string DataAssetPath,
    double DefaultProbabilityOfBreakingOff,
    double? DefaultTimeRangeUpperBound,
    ImmutableArray<DismembermentEntryDefinition> Definitions);

/// <summary>Cooked <c>DA_LeggedBoss_GaitSetting</c> asset.</summary>
public sealed record GaitSettingDefinition(
    string Name,
    string DataAssetPath,
    double StandardGaitPhaseTime,
    double MaxSpeedDefinition,
    double MinLinearAnimVelocityZ,
    double MaxLinearAnimVelocityX,
    double MaxLinearAnimVelocityY,
    double MaxLinearAnimVelocityZ,
    int BodyMotionImport,
    string? BodyMotionPath,
    int BodyMotionVelocityAdjustmentImport,
    string? BodyMotionVelocityAdjustmentPath,
    bool AutoPhaseLegGroups,
    bool AutoScaleLegPhases,
    int AngularVelocityCurveKeyCount,
    int LinearVelocityCurveKeyCount);

/// <summary>Cooked ground physics movement settings asset (export summary with explicit nulls for absent fields).</summary>
public sealed record GroundPhysicsMovementDefinition(
    string Name,
    string DataAssetPath,
    int ExportCount,
    double? MaxReachableHeight,
    double? MaxComfortableGroundHeight,
    double? MinComfortableGroundHeight,
    double? DurationUntilConsideredStuck,
    int? SurfaceTrackKind,
    double? SurfaceTrackWidthCm,
    double? StabilityAcceptableSettle,
    double? MaximumStabilityVelocity,
    double? StabilityDistance,
    string? AlwaysActivateWithTag,
    bool? AlwaysBalanceRoll,
    double? MaximumTurningVelocity,
    double? PidKp,
    double? PidMaxOutput,
    double? PidIntegralDecay,
    double? CacheDistanceSquared,
    double? SupportPolygonThickness,
    double? AccelerationTime,
    double? DecelerationAmount,
    double? UpwardPushBrakingStrength);

/// <summary>Cooked <c>DA_LeggedBoss_LegStyleSetup</c> asset.</summary>
public sealed record LegStyleSetupDefinition(
    string Name,
    string DataAssetPath,
    int ExportCount,
    int AimingDamperEvaluationMode,
    int GaitRotationalDamperEvaluationMode,
    double BodyPlatformRadius,
    double BodyPlatformStandardLegRestHeightCalculationBasis,
    string LimbSharedIdentifierPrefix,
    ImmutableArray<string> IgnoreSubstrings,
    double UpperLegThickness,
    int GroundAlignmentDefinitionCount,
    string? SpecialFootplantEffectCueTag);

/// <summary>Cooked hover body or hover movement settings asset.</summary>
public sealed record HoverSettingsDefinition(
    string Name,
    string DataAssetPath,
    bool? NormalizeAttitudeToSpread,
    bool? PivotOnCenterOfMass,
    double? ThrustAlongThrusterAxis,
    bool? BalanceMovePush,
    bool? FadeMovePushWhenTipped);

/// <summary>Cooked spawn orchestration repository asset.</summary>
public sealed record SpawnOrchestrationDefinition(
    string Name,
    string DataAssetPath,
    string OrchestratorTag,
    int OrchestratorClassImport,
    string? OrchestratorClassPath,
    bool CopyPoseFromImpostor,
    double SpawnHeightAboveGround);

/// <summary>Cooked thruster motion parameter asset.</summary>
public sealed record ThrusterMotionParamDefinition(
    string Name,
    string DataAssetPath,
    double LowFrequencyNoiseAmplitude,
    double LowFrequencyNoiseFrequency,
    double? ForceInterpolationAlpha,
    int BaseAlertnessThrusterOffsetImport,
    string? BaseAlertnessThrusterOffsetPath);

/// <summary>
/// Verified catalog of all 42 newly extracted cooked <c>DA_*</c> assets under <c>/Game/Pioneer/Enemies/Shared/</c>
/// from <c>next-batch-enemies-shared.json</c>. Absent, unresolved, and undecoded fields remain explicitly <see langword="null"/>.
/// </summary>
public static class EnemiesSharedCatalog
{
    /// <summary>All 6 aim-assist part setup assets.</summary>
    public static ImmutableArray<AimAssistPartSetupDefinition> AimAssistParts { get; } =
    [
        new("DA_AimAssistPartSetup_Frame", "/Game/Pioneer/Enemies/Shared/AimAssist/DA_AimAssistPartSetup_Frame", "Part.Decorator.ID.Frame", 1.0, 1.0, 1.25, 1.25),
        new("DA_AimAssistPartSetup_Thruster", "/Game/Pioneer/Enemies/Shared/AimAssist/DA_AimAssistPartSetup_Thruster", "Part.Decorator.ID.Thruster", null, null, 1.5, null),
        new("DA_AimAssist_PartSetup_Core", "/Game/Pioneer/Enemies/Shared/AimAssist/DA_AimAssist_PartSetup_Core", "Part.Decorator.ID.Core", null, null, 1.5, null),
        new("DA_AimAssist_PartSetup_Critical", "/Game/Pioneer/Enemies/Shared/AimAssist/DA_AimAssist_PartSetup_Critical", "Part.Decorator.Group.Critical", null, null, 1.5, null),
        new("DA_AimAssist_PartSetup_Leg", "/Game/Pioneer/Enemies/Shared/AimAssist/DA_AimAssist_PartSetup_Leg", "Part.Decorator.ID.Leg", null, null, 1.5, null),
        new("DA_AimAssist_PartSetup_Weakpoint", "/Game/Pioneer/Enemies/Shared/AimAssist/DA_AimAssist_PartSetup_Weakpoint", "Part.Decorator.Group.Weakpoint", null, null, 1.5, null),
    ];

    /// <summary>All 16 shared enemy effect/targeting-laser/audio/stun assets.</summary>
    public static ImmutableArray<SharedEnemyEffectDefinition> Effects { get; } =
    [
        new("DA_Shader_SmallRollbot_FlamethrowerAudio", "/Game/Pioneer/Enemies/Shared/Audio/DA_Shader_SmallRollbot_FlamethrowerAudio", true, 2, true, null, true, null, null, null, "/Game/Pioneer/Audio/Drones/RollBot/Rollbot_FlameThrower.Rollbot_FlameThrower", 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_Flare_TargetingLaser_Gatlinger", "/Game/Pioneer/Enemies/Shared/DA_Flare_TargetingLaser_Gatlinger", true, null, null, "/Game/Pioneer/Effects/Systems/Enemies/Generic/NS_DroneFlareAndLaser_Gatlinger.NS_DroneFlareAndLaser_Gatlinger", null, null, null, null, null, 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_Flare_TargetingLaser_Heavy", "/Game/Pioneer/Enemies/Shared/DA_Flare_TargetingLaser_Heavy", true, null, null, "/Game/Pioneer/Effects/Systems/Enemies/Generic/NS_DroneFlareAndLaser_Heavy.NS_DroneFlareAndLaser_Heavy", null, null, null, null, null, 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_Flare_TargetingLaser_Small", "/Game/Pioneer/Enemies/Shared/DA_Flare_TargetingLaser_Small", true, null, null, "/Game/Pioneer/Effects/Systems/Enemies/Generic/NS_DroneFlareAndLaser_Small.NS_DroneFlareAndLaser_Small", null, null, null, null, null, 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_Flare_TargetingLaser_Turret", "/Game/Pioneer/Enemies/Shared/DA_Flare_TargetingLaser_Turret", true, null, null, "/Game/Pioneer/Effects/Systems/Enemies/Generic/NS_DroneFlareAndLaser_Kebab.NS_DroneFlareAndLaser_Kebab", null, null, null, null, null, 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_TargetingLaser_Deadeye", "/Game/Pioneer/Enemies/Shared/DA_TargetingLaser_Deadeye", true, null, null, "/Game/Pioneer/Effects/Systems/Enemies/Generic/NS_TargetLaser_Deadeye.NS_TargetLaser_Deadeye", true, null, null, null, "/Game/Pioneer/Audio/Weapons/Laser/Laser_HeavyDrone_DeadEye_Prepare_Target.Laser_HeavyDrone_DeadEye_Prepare_Target", 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_TargetingLaser_Frigate_Barrage", "/Game/Pioneer/Enemies/Shared/DA_TargetingLaser_Frigate_Barrage", true, null, null, "/Game/Pioneer/Effects/Systems/Enemies/Frigate/NS_Frigate_MainGun_TargetingLaser_Windup.NS_Frigate_MainGun_TargetingLaser_Windup", true, null, null, null, "/Game/Pioneer/Audio/Drones/Frigate/Frigate_Targeting_Eye.Frigate_Targeting_Eye", 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_TargetingLaser_Frigate_Targeting_Main", "/Game/Pioneer/Enemies/Shared/DA_TargetingLaser_Frigate_Targeting_Main", true, null, null, "/Game/Pioneer/Effects/Systems/Enemies/Frigate/NS_Frigate_MainGun_TargetingLaser_MainLight.NS_Frigate_MainGun_TargetingLaser_MainLight", true, null, null, null, null, 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_TargetingLaser_Frigate_Targeting_Windup", "/Game/Pioneer/Enemies/Shared/DA_TargetingLaser_Frigate_Targeting_Windup", true, null, null, null, true, null, null, null, "/Game/Pioneer/Audio/Weapons/EnemyWeapons/Frigate_Cannon/Frigate_Cannon_Targeting_Ground.Frigate_Cannon_Targeting_Ground", 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_TargetingLaser_Spread", "/Game/Pioneer/Enemies/Shared/DA_TargetingLaser_Spread", true, 2, null, "/Game/Pioneer/Effects/Systems/Enemies/Generic/NS_TargetLaser_LongRange.NS_TargetLaser_LongRange", null, null, null, null, null, 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_TargetingLaser_SpreadSlow_Attach", "/Game/Pioneer/Enemies/Shared/DA_TargetingLaser_SpreadSlow_Attach", true, null, null, "/Game/Pioneer/Effects/Systems/Enemies/Generic/NS_TargetLaser_SpreadSlow.NS_TargetLaser_SpreadSlow", true, null, null, null, "/Game/Pioneer/Audio/Weapons/Laser/Laser_Prepare_Peppermint.Laser_Prepare_Peppermint", 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_TargetingLaser_SpreadSlow_Attach_HeavyDroneLaser", "/Game/Pioneer/Enemies/Shared/DA_TargetingLaser_SpreadSlow_Attach_HeavyDroneLaser", true, null, null, "/Game/Pioneer/Effects/Systems/Enemies/Generic/NS_TargetLaser_SpreadSlow.NS_TargetLaser_SpreadSlow", true, null, null, 5.0, "/Game/Pioneer/Audio/Weapons/Laser/Laser_HeavyDrone_Laser_Prepare.Laser_HeavyDrone_Laser_Prepare", 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_FX_Shared_MissileDetonation", "/Game/Pioneer/Enemies/Shared/Effects/DA_FX_Shared_MissileDetonation", null, null, null, "/Game/Pioneer/Effects/Systems/Explosion/NS_Explosion_HE_MissileDrone.NS_Explosion_HE_MissileDrone", null, null, 100, null, "/Game/Pioneer/Audio/Explosions/Explosion_Medium.Explosion_Medium", 1, false, "/Game/Pioneer/Effects/Materials/Decals/MI_FX_Scorched_Decal_01.MI_FX_Scorched_Decal_01", true, -2, null, 300.0, 3000.0, "/Game/Pioneer/Effects/ForceFeedback/FFE_Long.FFE_Long", "/Game/Pioneer/Effects/ForceFeedback/FFE_Attenuation_Short.FFE_Attenuation_Short", -4, null),
        new("DA_LaserEffect", "/Game/Pioneer/Enemies/Shared/Effects/DA_LaserEffect", true, null, null, "/Game/Pioneer/Effects/Systems/Enemies/Peppermint/NS_Peppermint_MainLaser.NS_Peppermint_MainLaser", true, null, null, 0.10000000149011612, "/Game/Pioneer/Audio/Weapons/Laser/Laser_Large_Fire.Laser_Large_Fire", 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_SharedRifleEffect", "/Game/Pioneer/Enemies/Shared/Effects/DA_SharedRifleEffect", true, null, null, "/Game/Pioneer/Effects/Systems/Weapons/Muzzleflashes/Generic/NS_Muzzleflash_Drone_Small.NS_Muzzleflash_Drone_Small", null, null, null, null, null, 0, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_StunEffectDataAsset", "/Game/Pioneer/Enemies/Shared/StyleDrivers/StunStyleDrivers/DA_StunEffectDataAsset", true, 0, null, "/Game/Pioneer/Effects/Systems/Items/Stun/PSN_StunEffect_01.PSN_StunEffect_01", true, 0, null, null, "/Game/Pioneer/Audio/GamePlayEffects/Stun/StunEffect_LightDrone.StunEffect_LightDrone", 36, null, null, null, null, null, null, null, null, null, null, null),
    ];

    /// <summary>All 3 shared enemy/projectile persistence ID definitions.</summary>
    public static ImmutableArray<SharedEnemyPersistenceDefinition> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Enemy_BasicBot", "/Game/Pioneer/Enemies/Shared/BasicBot/DA_Persistence_Enemy_BasicBot", "Online.Enemy.BasicBot", 1304063152),
        new("DA_Persistence_BarrageMissile", "/Game/Pioneer/Enemies/Shared/Projectiles/HomingMissile/BarrageMissile/DA_Persistence_BarrageMissile", "Online.Item.Payload.Launcher.BarrageMissile", 900527783),
        new("DA_Persistence_HomingMissile", "/Game/Pioneer/Enemies/Shared/Projectiles/HomingMissile/DA_Persistence_HomingMissile", "Online.Item.Payload.Launcher.HomingMissile", 1180461632),
    ];

    /// <summary>Balancing definition for <c>DA_Balancing_C_BasicBot</c>.</summary>
    public static SharedEnemyBalancingDefinition BasicBotBalancing { get; } = new(
        Name: "DA_Balancing_C_BasicBot",
        DataAssetPath: "/Game/Pioneer/Enemies/Shared/BasicBot/DA_Balancing_C_BasicBot",
        EntryName: "C_BasicBot",
        AttributeData:
        [
            new EnemyPartHealthDefinition("Part.Decorator.ID.Frame", 100.0),
            new EnemyPartHealthDefinition("Part.Decorator.ID.Leg", 50.0),
        ],
        ForceDataGrabs:
        [
            new EnemyForceDataGrabDefinition("Part.Decorator.ID.Frame", 1.0, 1.0, 1.0, 1.0, 1.0),
            new EnemyForceDataGrabDefinition("Part.Decorator.ID.Leg", 2.0, 3.0, 4.0, 5.0, 6.0),
        ]);

    /// <summary>Behavior utility definition for <c>DA_SnitchPinger_ThrowOff_Utility</c> (undecoded secondary export is <see langword="null"/>).</summary>
    public static SharedEnemyBehaviorUtilityDefinition SnitchPingerThrowOffUtility { get; } = new(
        Name: "DA_SnitchPinger_ThrowOff_Utility",
        DataAssetPath: "/Game/Pioneer/Enemies/Shared/Behavior/SnitchPinger/DA_SnitchPinger_ThrowOff_Utility",
        SpecificSense: 6,
        TimeSinceSensedKeyCount: 2,
        UndecodedUtilityCalculationData: null);

    /// <summary>Empty part scavenge setup (<c>Da_PartScavengeSetup_Empty</c>).</summary>
    public static PartScavengeSetupDefinition EmptyPartScavengeSetup { get; } = new(
        Name: "Da_PartScavengeSetup_Empty",
        DataAssetPath: "/Game/Pioneer/Enemies/Shared/Da_PartScavengeSetup_Empty",
        DecodedPropertyCount: 0);

    /// <summary>Both dismemberment setup assets.</summary>
    public static ImmutableArray<DismembermentSetupDefinition> DismembermentSetups { get; } =
    [
        new(
            "DA_GenericMediumSizedLegged_Dismemberment",
            "/Game/Pioneer/Enemies/Shared/Dismemberment/DA_GenericMediumSizedLegged_Dismemberment",
            0.6,
            null,
            [
                new DismembermentEntryDefinition("Frame", 0.0, false, 0.5, 0.2, 3.3),
                new DismembermentEntryDefinition("Leg Part", 0.5, false, 0.5, 0.2, 3.3),
                new DismembermentEntryDefinition("Head", 0.0, true, 0.5, 0.2, 3.3),
                new DismembermentEntryDefinition("HeadPivot", 0.0, true, 0.0, 0.2, 3.3),
            ]),
        new(
            "DA_LeggedBoss_Dismemberment",
            "/Game/Pioneer/Enemies/Shared/Dismemberment/DA_LeggedBoss_Dismemberment",
            0.5,
            3.0,
            [
                new DismembermentEntryDefinition("Frame", 0.0, true, 0.0, 0.2, 5.2),
                new DismembermentEntryDefinition("Leg Part", 0.5, false, 1.0, 2.0, 6.5),
                new DismembermentEntryDefinition("Scavengeable Part - CORE", 1.0, false, 1.0, 0.2, 4.0),
                new DismembermentEntryDefinition("Head", 0.0, true, 1.0, 0.2, 1.0),
                new DismembermentEntryDefinition("Extra HatchFrame", 0.0, true, 0.0, 0.2, 3.3),
            ]),
    ];

    /// <summary>Gait settings for <c>DA_LeggedBoss_GaitSetting</c>.</summary>
    public static GaitSettingDefinition LeggedBossGaitSetting { get; } = new(
        Name: "DA_LeggedBoss_GaitSetting",
        DataAssetPath: "/Game/Pioneer/Enemies/Shared/GaitSystem/DA_LeggedBoss_GaitSetting",
        StandardGaitPhaseTime: 1.6,
        MaxSpeedDefinition: 900.0,
        MinLinearAnimVelocityZ: 40.0,
        MaxLinearAnimVelocityX: 30.0,
        MaxLinearAnimVelocityY: 80.0,
        MaxLinearAnimVelocityZ: 222.0,
        BodyMotionImport: -3,
        BodyMotionPath: null,
        BodyMotionVelocityAdjustmentImport: -4,
        BodyMotionVelocityAdjustmentPath: null,
        AutoPhaseLegGroups: true,
        AutoScaleLegPhases: true,
        AngularVelocityCurveKeyCount: 4,
        LinearVelocityCurveKeyCount: 6);

    /// <summary>Both ground physics movement settings assets.</summary>
    public static ImmutableArray<GroundPhysicsMovementDefinition> GroundPhysicsMovements { get; } =
    [
        new(
            "DA_LeggedBoss_GroundPhysicsMovementSettings",
            "/Game/Pioneer/Enemies/Shared/GaitSystem/DA_LeggedBoss_GroundPhysicsMovementSettings",
            8,
            1460.0,
            990.0,
            400.0,
            1000.0,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            25.0,
            1.5,
            1.2,
            0.15),
        new(
            "DA_SmallBall_GroundPhysicsMovementSettings",
            "/Game/Pioneer/Enemies/Shared/Movement/DA_SmallBall_GroundPhysicsMovementSettings",
            6,
            100.0,
            null,
            null,
            3.0,
            3,
            30.0,
            0.2,
            2.4,
            120.0,
            "Animation.Constructable.Rollbot.Unfold",
            true,
            3.2,
            1.3,
            2000.0,
            0.2,
            400.0,
            null,
            null,
            null,
            null),
    ];

    /// <summary>Leg style setup for <c>DA_LeggedBoss_LegStyleSetup</c>.</summary>
    public static LegStyleSetupDefinition LeggedBossLegStyleSetup { get; } = new(
        Name: "DA_LeggedBoss_LegStyleSetup",
        DataAssetPath: "/Game/Pioneer/Enemies/Shared/GaitSystem/DA_LeggedBoss_LegStyleSetup",
        ExportCount: 3,
        AimingDamperEvaluationMode: 4,
        GaitRotationalDamperEvaluationMode: 7,
        BodyPlatformRadius: 500.0,
        BodyPlatformStandardLegRestHeightCalculationBasis: 800.0,
        LimbSharedIdentifierPrefix: "UpperLeg_01",
        IgnoreSubstrings: ["Armor", "Insides", "Hydraulics"],
        UpperLegThickness: 90.0,
        GroundAlignmentDefinitionCount: 4,
        SpecialFootplantEffectCueTag: "GameplayCue.Explosion.Stomp.Heavy");

    /// <summary>All 3 hover body/movement settings assets.</summary>
    public static ImmutableArray<HoverSettingsDefinition> HoverSettings { get; } =
    [
        new("DA_Legacy_HoverBodySettings", "/Game/Pioneer/Enemies/Shared/Movement/DA_Legacy_HoverBodySettings", false, null, null, null, null),
        new("DA_Legacy_HoverMovementSettings", "/Game/Pioneer/Enemies/Shared/Movement/DA_Legacy_HoverMovementSettings", null, false, 0.0, false, false),
        new("DA_Standard_HoverMovementSettings", "/Game/Pioneer/Enemies/Shared/Movement/DA_Standard_HoverMovementSettings", null, null, null, null, null),
    ];

    /// <summary>Both spawn orchestration repository assets.</summary>
    public static ImmutableArray<SpawnOrchestrationDefinition> SpawnOrchestrations { get; } =
    [
        new("DA_BigFlyingDrone_SpawnOrchestrationRepository", "/Game/Pioneer/Enemies/Shared/Spawning/DA_BigFlyingDrone_SpawnOrchestrationRepository", "Spawn.Orchestration.Style.SoftLanding", -2, null, false, 200.0),
        new("DA_SmallFlyingDrone_SpawnOrchestrationRepository", "/Game/Pioneer/Enemies/Shared/Spawning/DA_SmallFlyingDrone_SpawnOrchestrationRepository", "Spawn.Orchestration.Style.SoftLanding", -2, null, false, 110.0),
    ];

    /// <summary>All 3 thruster motion parameter assets.</summary>
    public static ImmutableArray<ThrusterMotionParamDefinition> ThrusterMotionParams { get; } =
    [
        new("DA_ThrusterMotionParam_HeavyDrone", "/Game/Pioneer/Enemies/Shared/StyleDrivers/ThrusterStyleDrivers/DA_ThrusterMotionParam_HeavyDrone", 0.8999999761581421, 0.33000001311302185, 0.6, -2, null),
        new("DA_ThrusterMotionParam_HeavyDroneLaser", "/Game/Pioneer/Enemies/Shared/StyleDrivers/ThrusterStyleDrivers/DA_ThrusterMotionParam_HeavyDroneLaser", 0.8999999761581421, 0.33000001311302185, 0.6, -2, null),
        new("DA_ThrusterMotionParam_LightDrone", "/Game/Pioneer/Enemies/Shared/StyleDrivers/ThrusterStyleDrivers/DA_ThrusterMotionParam_LightDrone", 0.8999999761581421, 0.33000001311302185, null, -2, null),
    ];
}
