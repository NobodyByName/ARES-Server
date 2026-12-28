using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;

namespace Ares.Structs.Game.World;

/// <summary>A verified keyframe in a float curve referenced by a fallen Emperor hazard Blueprint.</summary>
/// <param name="Time">Time offset along the curve, in seconds.</param>
/// <param name="Value">Curve value at <paramref name="Time"/> (centimetres for translation curves, degrees for rotation curves).</param>
/// <param name="ArriveTangent">Incoming tangent at the keyframe.</param>
/// <param name="LeaveTangent">Outgoing tangent at the keyframe.</param>
public sealed record WalkerCurveKey(double Time, double Value, double ArriveTangent, double LeaveTangent);

/// <summary>A verified float curve asset controlling fallen Emperor hazard motion.</summary>
/// <param name="Package">Unreal package path of the curve asset.</param>
/// <param name="IsCubic">True when the curve uses cubic interpolation; false when linear.</param>
/// <param name="Keys">Ordered keyframes extracted from the cooked asset.</param>
public sealed record WalkerCurve(string Package, bool IsCubic, ImmutableArray<WalkerCurveKey> Keys);

/// <summary>Verified properties of a GameplayEffect paired with a fallen Emperor hazard Blueprint.</summary>
/// <param name="Package">Unreal package path of the GameplayEffect asset.</param>
/// <param name="DurationSeconds">Effect duration in seconds, or null when not serialized in the CDO.</param>
/// <param name="PeriodSeconds">Periodic tick interval in seconds, or null when not serialized in the CDO.</param>
/// <param name="ModifierMagnitude">Modifier magnitude when serialized in the CDO, or null otherwise.</param>
/// <param name="DamageMagnitude">Direct damage magnitude when serialized in the CDO, or null otherwise.</param>
/// <param name="GrantedTags">Gameplay tags granted by the effect.</param>
/// <param name="ImmunityTags">Gameplay tags granting immunity to the effect.</param>
public sealed record WalkerGameplayEffect(
    string Package,
    double? DurationSeconds,
    double? PeriodSeconds,
    double? ModifierMagnitude,
    double? DamageMagnitude,
    ImmutableArray<string> GrantedTags,
    ImmutableArray<string> ImmunityTags);

/// <summary>Verified dimensions of a <c>WalkerLaserBlocker</c> (<c>BP_LaserBlocker</c>) box volume.</summary>
/// <param name="Blueprint">Blueprint package path of the blocker.</param>
/// <param name="BoxExtentCm">Half-extents of <c>BlockerBox</c>, in centimetres.</param>
public sealed record WalkerLaserBlockerDefinition(string Blueprint, Vector3D BoxExtentCm);

/// <summary>Verified definitions for the fallen Emperor laser traps (<c>WalkerLaser</c>); native-only and unset CDO fields stay null.</summary>
/// <param name="NativeClass">Native script super class path.</param>
/// <param name="Blueprints">Blueprint package paths deriving from <paramref name="NativeClass"/>.</param>
/// <param name="DamagePerBeam">Verified <c>DamagePerBeam</c> value from both laser CDOs.</param>
/// <param name="BurnEffect">Paired burn GameplayEffect (<c>GE_Burning</c>).</param>
/// <param name="SweepCurve">Translation sweep curve (<c>C_Collector_Laser_01</c>).</param>
/// <param name="RotationCurve">Rotation curve (<c>C_Collector_Laser_02</c>).</param>
/// <param name="Blocker">Paired laser blocker volume (<c>BP_LaserBlocker</c>).</param>
/// <param name="BeamSoundFadeSeconds">Native/unset CDO field; left null.</param>
/// <param name="BeamSoundStartOffsetMax">Native/unset CDO field; left null.</param>
/// <param name="ClipBeamsAgainstStaticGeometry">Native/unset CDO field; left null.</param>
/// <param name="OnlyDesignatedBlockersClip">Native/unset CDO field; left null.</param>
/// <param name="BeamClipUpdateInterval">Native/unset CDO field; left null.</param>
/// <param name="BeamClipLengthTolerance">Native/unset CDO field; left null.</param>
/// <param name="BeamEmitterAtPositiveAxisEnd">Native/unset CDO field; left null.</param>
public sealed record WalkerLaserDefinition(
    string NativeClass,
    IReadOnlyList<string> Blueprints,
    double DamagePerBeam,
    WalkerGameplayEffect BurnEffect,
    WalkerCurve SweepCurve,
    WalkerCurve RotationCurve,
    WalkerLaserBlockerDefinition Blocker,
    double? BeamSoundFadeSeconds,
    double? BeamSoundStartOffsetMax,
    bool? ClipBeamsAgainstStaticGeometry,
    bool? OnlyDesignatedBlockersClip,
    double? BeamClipUpdateInterval,
    double? BeamClipLengthTolerance,
    bool? BeamEmitterAtPositiveAxisEnd);

/// <summary>Verified box extents of a fallen Emperor compactor trap, in centimetres.</summary>
/// <param name="KillboxCompactorExtentCm">Half-extents of <c>KillboxCompactor</c>, in centimetres.</param>
/// <param name="KillboxMachineryExtentXCm">X half-extent of <c>KillboxMachinery</c>, in centimetres.</param>
/// <param name="KillboxMachineryExtentYCm">Y half-extent of <c>KillboxMachinery</c>, in centimetres.</param>
/// <param name="KillboxMachineryExtentZCm">Z half-extent of <c>KillboxMachinery</c> in centimetres, or null when not serialized.</param>
/// <param name="TriggerboxExtentXCm">X half-extent of <c>Triggerbox</c>, in centimetres.</param>
/// <param name="TriggerboxExtentYCm">Y half-extent of <c>Triggerbox</c>, in centimetres.</param>
public sealed record WalkerCompactorVolumes(
    Vector3D KillboxCompactorExtentCm,
    double KillboxMachineryExtentXCm,
    double KillboxMachineryExtentYCm,
    double? KillboxMachineryExtentZCm,
    double TriggerboxExtentXCm,
    double TriggerboxExtentYCm);

/// <summary>Verified definitions for the fallen Emperor compactor traps (<c>WalkerCompactor</c>); unset CDO fields stay null.</summary>
/// <param name="NativeClass">Native script super class path.</param>
/// <param name="Blueprints">Blueprint package paths deriving from <paramref name="NativeClass"/>.</param>
/// <param name="KillboxCompactorActivationOffsetSeconds">Verified <c>KillboxCompactorActivationOffset</c> from both CDOs.</param>
/// <param name="KillboxMachineryActivationOffsetSeconds">Verified <c>KillboxMachineryActivationOffset</c> from both CDOs.</param>
/// <param name="PauseTimeSeconds">Not serialized in either CDO; left null.</param>
/// <param name="TravelCurve">Travel curve (<c>C_Collector_Compactor_01</c>).</param>
/// <param name="Volumes01">Collision volumes for <c>BP_Collector_Compactor_01</c>.</param>
/// <param name="Volumes02">Collision volumes for <c>BP_Collector_Compactor_02</c>.</param>
public sealed record WalkerCompactorDefinition(
    string NativeClass,
    IReadOnlyList<string> Blueprints,
    double KillboxCompactorActivationOffsetSeconds,
    double KillboxMachineryActivationOffsetSeconds,
    double? PauseTimeSeconds,
    WalkerCurve TravelCurve,
    WalkerCompactorVolumes Volumes01,
    WalkerCompactorVolumes Volumes02);

/// <summary>Verified definitions for the fallen Emperor electrofield trap (<c>WalkerElectrofield</c>); native-only fields stay null.</summary>
/// <param name="NativeClass">Native script super class path.</param>
/// <param name="Blueprint">Blueprint package path deriving from <paramref name="NativeClass"/>.</param>
/// <param name="StunEffect">Paired stun GameplayEffect (<c>GE_CollectorStun</c>).</param>
/// <param name="BurnEffect">Paired burn GameplayEffect (<c>GE_CollectorBurn_01</c>).</param>
/// <param name="FastRotationCurve">Fast rotation curve (<c>C_Collector_Electrofield_01</c>).</param>
/// <param name="SlowRotationCurve">Slow rotation curve (<c>C_Collector_Electrofield_02</c>).</param>
/// <param name="BlockerDimensionsCm">Verified blocker dimensions, in centimetres.</param>
/// <param name="TriggerHalfHeightCm">Half-height of the trigger capsule, in centimetres.</param>
/// <param name="TriggerRadiusCm">Radius of the trigger capsule, in centimetres.</param>
/// <param name="TriggerRelativeLocationZCm">Relative Z offset of the trigger capsule, in centimetres.</param>
/// <param name="WalkableCollisionProfile">Native-only field; left null.</param>
/// <param name="SpinSymmetryFoldCount">Native-only field; left null.</param>
/// <param name="SpinStartSeconds">Native-only field (<c>ElectrofieldSpinTiming.SpinStart</c>); left null.</param>
/// <param name="WindDownStartSeconds">Native-only field (<c>ElectrofieldSpinTiming.WindDownStart</c>); left null.</param>
public sealed record WalkerElectrofieldDefinition(
    string NativeClass,
    string Blueprint,
    WalkerGameplayEffect StunEffect,
    WalkerGameplayEffect BurnEffect,
    WalkerCurve FastRotationCurve,
    WalkerCurve SlowRotationCurve,
    Vector3D BlockerDimensionsCm,
    double TriggerHalfHeightCm,
    double TriggerRadiusCm,
    double TriggerRelativeLocationZCm,
    string? WalkableCollisionProfile,
    int? SpinSymmetryFoldCount,
    double? SpinStartSeconds,
    double? WindDownStartSeconds);

/// <summary>
/// Verified fallen Emperor (<c>LI_Walker_01_Int_04</c>) hazard definitions extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640)
/// assets. Native-only and unset CDO fields are intentionally left null.
/// </summary>
public static class WalkerInteriorHazards
{
    /// <summary>Interior level package that places the fallen Emperor hazards.</summary>
    public const string SourceLevel = "/Game/Pioneer/Environment/POI/FrozenTrail/Walker_01/LI_Walker_01_Int_04";

    /// <summary>Paired electrofield burn GameplayEffect (<c>GE_CollectorBurn_01</c>).</summary>
    public static WalkerGameplayEffect CollectorBurn01 { get; } = new(
        Package: "/Game/Pioneer/Core/Gameplay/StatusEffects/GE_CollectorBurn_01",
        DurationSeconds: 1.0,
        PeriodSeconds: 0.1,
        ModifierMagnitude: 0.5,
        DamageMagnitude: null,
        GrantedTags: ["Status.Burning", "GameplayCue.StatusEffect.Burning", "Metadata.CanDamageTeam"],
        ImmunityTags: []);

    /// <summary>Paired laser burn GameplayEffect (<c>GE_Burning</c>).</summary>
    public static WalkerGameplayEffect Burning { get; } = new(
        Package: "/Game/Pioneer/Core/Gameplay/StatusEffects/GE_Burning",
        DurationSeconds: 1.5,
        PeriodSeconds: 0.1,
        ModifierMagnitude: 1.125,
        DamageMagnitude: null,
        GrantedTags: ["Status.Burning", "GameplayCue.StatusEffect.Burning", "Metadata.CanDamageTeam"],
        ImmunityTags: []);

    /// <summary>Paired electrofield stun GameplayEffect (<c>GE_CollectorStun</c>).</summary>
    public static WalkerGameplayEffect CollectorStun { get; } = new(
        Package: "/Game/Pioneer/Core/Gameplay/StatusEffects/GE_CollectorStun",
        DurationSeconds: 2.0,
        PeriodSeconds: 0.1,
        ModifierMagnitude: null,
        DamageMagnitude: null,
        GrantedTags:
        [
            "Status.Electrified",
            "Status.Block.EquipItem",
            "GameplayCue.StatusEffect.Electrified",
            "Ability.Block.ContextInteract",
            "Ability.Block.ContextMovement",
            "Ability.Block.Crouch",
            "Ability.Block.DodgeRoll",
            "Ability.Block.FirePrimary",
            "Ability.Block.FireSecondary",
            "Ability.Block.ItemUse",
            "Ability.Block.Jump",
            "Ability.Block.Reload",
            "Ability.Block.Sprint",
        ],
        ImmunityTags: ["Status.Immunity.DirectStun", "Status.Immunity.Electrified"]);

    /// <summary>Paired explosive payload GameplayEffect (<c>GE_WalkerPayload_Explosive</c>).</summary>
    public static WalkerGameplayEffect WalkerPayloadExplosive { get; } = new(
        Package: "/Game/Pioneer/Environment/POI/FrozenTrail/Walker_01/CarrierCoupler/GE_WalkerPayload_Explosive",
        DurationSeconds: null,
        PeriodSeconds: null,
        ModifierMagnitude: null,
        DamageMagnitude: 60.0,
        GrantedTags: [],
        ImmunityTags: []);

    /// <summary>Verified laser trap definition (<c>WalkerLaser</c>).</summary>
    public static WalkerLaserDefinition Laser { get; } = new(
        NativeClass: WalkerInteriorClasses.LaserClass,
        Blueprints: WalkerInteriorClasses.Lasers,
        DamagePerBeam: 5.0,
        BurnEffect: Burning,
        SweepCurve: new WalkerCurve(
            Package: "/Game/Pioneer/Interactables/MovingPlatforms/Collector/C_Collector_Laser_01",
            IsCubic: true,
            Keys:
            [
                new WalkerCurveKey(0.0, 0.0, 0.0, 0.0),
                new WalkerCurveKey(3.0, 580.0, 0.0, 0.0),
                new WalkerCurveKey(8.0, 0.0, 0.0, 0.0),
            ]),
        RotationCurve: new WalkerCurve(
            Package: "/Game/Pioneer/Interactables/MovingPlatforms/Collector/C_Collector_Laser_02",
            IsCubic: false,
            Keys:
            [
                new WalkerCurveKey(0.0, 0.0, 0.0, 0.0),
                new WalkerCurveKey(25.0, 360.0, 0.0, 0.0),
            ]),
        Blocker: new WalkerLaserBlockerDefinition(
            Blueprint: "/Game/Pioneer/Interactables/MovingPlatforms/Collector/BP_LaserBlocker",
            BoxExtentCm: new Vector3D(160.0, 60.0, 60.0)),
        BeamSoundFadeSeconds: null,
        BeamSoundStartOffsetMax: null,
        ClipBeamsAgainstStaticGeometry: null,
        OnlyDesignatedBlockersClip: null,
        BeamClipUpdateInterval: null,
        BeamClipLengthTolerance: null,
        BeamEmitterAtPositiveAxisEnd: null);

    /// <summary>Verified compactor trap definition (<c>WalkerCompactor</c>).</summary>
    public static WalkerCompactorDefinition Compactor { get; } = new(
        NativeClass: WalkerInteriorClasses.CompactorClass,
        Blueprints: WalkerInteriorClasses.Compactors,
        KillboxCompactorActivationOffsetSeconds: 3.0,
        KillboxMachineryActivationOffsetSeconds: 5.5,
        PauseTimeSeconds: null,
        TravelCurve: new WalkerCurve(
            Package: "/Game/Pioneer/Interactables/MovingPlatforms/Collector/C_Collector_Compactor_01",
            IsCubic: true,
            Keys:
            [
                new WalkerCurveKey(0.0, 0.0, 0.0, 0.0),
                new WalkerCurveKey(30.0, 945.0, 8.68565e-06, 8.68565e-06),
            ]),
        Volumes01: new WalkerCompactorVolumes(
            KillboxCompactorExtentCm: new Vector3D(100.0, 3060.0, 700.0),
            KillboxMachineryExtentXCm: 150.0,
            KillboxMachineryExtentYCm: 2320.0,
            KillboxMachineryExtentZCm: 100.0,
            TriggerboxExtentXCm: 950.0,
            TriggerboxExtentYCm: 3100.0),
        Volumes02: new WalkerCompactorVolumes(
            KillboxCompactorExtentCm: new Vector3D(150.0, 3060.0, 150.0),
            KillboxMachineryExtentXCm: 296.131,
            KillboxMachineryExtentYCm: 2320.0,
            KillboxMachineryExtentZCm: null,
            TriggerboxExtentXCm: 950.0,
            TriggerboxExtentYCm: 3100.0));

    /// <summary>Verified electrofield trap definition (<c>WalkerElectrofield</c>).</summary>
    public static WalkerElectrofieldDefinition Electrofield { get; } = new(
        NativeClass: WalkerInteriorClasses.ElectrofieldClass,
        Blueprint: WalkerInteriorClasses.Electrofields[0],
        StunEffect: CollectorStun,
        BurnEffect: CollectorBurn01,
        FastRotationCurve: new WalkerCurve(
            Package: "/Game/Pioneer/Interactables/MovingPlatforms/Collector/C_Collector_Electrofield_01",
            IsCubic: false,
            Keys:
            [
                new WalkerCurveKey(0.0, 0.0, 0.0, 0.0),
                new WalkerCurveKey(2.0, 360.0, 0.0, 0.0),
            ]),
        SlowRotationCurve: new WalkerCurve(
            Package: "/Game/Pioneer/Interactables/MovingPlatforms/Collector/C_Collector_Electrofield_02",
            IsCubic: true,
            Keys:
            [
                new WalkerCurveKey(0.0, 0.0, 128.034, 128.034),
                new WalkerCurveKey(12.0, 360.0, 1.11931e-05, 1.11931e-05),
            ]),
        BlockerDimensionsCm: new Vector3D(1400.0, 700.0, 600.0),
        TriggerHalfHeightCm: 3000.0,
        TriggerRadiusCm: 950.0,
        TriggerRelativeLocationZCm: 2050.0,
        WalkableCollisionProfile: null,
        SpinSymmetryFoldCount: null,
        SpinStartSeconds: null,
        WindDownStartSeconds: null);

    /// <summary>Verified piston lift travel curve (<c>C_Collector_Piston_01</c>).</summary>
    public static WalkerCurve PistonCurve { get; } = new(
        Package: "/Game/Pioneer/Interactables/MovingPlatforms/Collector/C_Collector_Piston_01",
        IsCubic: true,
        Keys:
        [
            new WalkerCurveKey(0.0, 0.0, -113.199, 0.0),
            new WalkerCurveKey(8.0, -1800.0, 0.0, 0.0),
        ]);
}
