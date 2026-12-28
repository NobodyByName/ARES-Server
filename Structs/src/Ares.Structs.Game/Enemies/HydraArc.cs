using Ares.Structs.Game.World;

namespace Ares.Structs.Game.Enemies;

/// <summary>What the Hydra is: a stationary tower with three stacked gatling turrets that fires long bursts.</summary>
/// <remarks>
/// Verified Paks values (<c>DA_Balancing_C_Kebab_Gatling</c>, <c>C_Kebab_Gatling</c>, <c>CSM_Kebab_Gatling_Turret</c>, <c>C_Kebab_SharedBase</c>, <c>DA_Kebab_Perception</c>, <c>BT_Kebab_Shared_Alert</c>, <c>GA_Kebab_GatlingGun</c>, <c>DA_AITemplate_Kebab_Gatling</c>, <c>SK_Kebab_01_Base_PhysicsAsset</c>, <c>SK_KebabGatling_01_B_PhysicsAsset</c>):
/// <list type="bullet">
/// <item>Turn rates (deg/s, same in every state): Top 70, Middle 80, Bottom 90, Frame 75, Head 75, Gatling 30.</item>
/// <item>Turret heights (cm): Bottom 190, Middle 238, Top 293.</item>
/// <item>Targeting &amp; state timing: <c>MaxTargetDistance = 10000</c>, entry-to-ready aim gate <c>AngleDegrees = 15</c> (<c>bFireWhenWithinAngle = true</c>), <c>activeToEndingActiveGracePeriodSeconds = 3</c>, utility ramp <c>1.9s → 0, 2.0s → 1</c>, dispersion active half-angle <c>10°</c>, emerge death delay <c>2.5s</c>.</item>
/// <item>Part HP: Frame 900, Core 800, Joint 480, <c>Weapon.GatlingGun</c> 242, Armor 50, DummyRoot/Indestructible 9999; segment damage 1.7 (<c>Part.Decorator.ID.Segment</c>).</item>
/// <item>Perception (<c>DA_Kebab_Perception</c>): Sight default (<c>Sight_1</c>) <c>SightRadius = 6500</c>, <c>LoseSightRadius = 8000</c>, <c>PeripheralVisionAngleDegrees = 180</c>, <c>MacularVisionAngleDegrees = 180</c>, <c>VerticalPeripheralFactor = 1</c>, <c>MaxAge = 2</c>; Sight alertness=2 (<c>Sight_0</c>) <c>SightRadius = 12000</c>, <c>LoseSightRadius = 15000</c>, <c>PeripheralVisionAngleDegrees = 180</c>, <c>MaxAge = 2</c>; Hearing (<c>Hearing_0</c>) <c>InterestRange = 2</c>, <c>NoiseMasking = 3</c>, <c>bUseLoSHearing = false</c>, <c>MaxAge = 15</c>; Damage <c>StrengthMultiplier = 8</c>, <c>MaxAge = 20</c>; Network <c>StrengthScalar = 0.08</c>, <c>MaxAge = 10</c>; Touch <c>MaxAge = 15</c>.</item>
/// <item>Alert behavior &amp; weapon (<c>BT_Kebab_Shared_Alert</c>, <c>GA_Kebab_GatlingGun</c>): <c>WaitTime = 30</c> s; <c>MuzzleSpeed = 40000</c>, <c>MaxMuzzleDeviationAngleDeg = 10</c>, <c>bPredictTargetMovement = true</c>, <c>ProjectileClass = BP_Projectile_DroneBullets_C</c>, <c>GE_RifleProjectileAbilityDamage_C</c>.</item>
/// <item>AI template (<c>DA_AITemplate_Kebab_Gatling</c>): <c>MinimumHeightAboveGround = 1600.0</c>, <c>FlyingPathFindingMode = 1</c>, <c>FocusingFunction = AIFocusingDefault</c>, <c>TargetingFunction = BP_TargetingDefault_C</c>, <c>AlertnessStateProgram = ASM_Kebab_Shared_C</c>, <c>IdentifiedThreatRequirementOptionsCount = 1</c>, threat thresholds (<c>PotentialThreatRequirement_Floats</c>) <c>0.1/0.5/0.15</c> (<c>InitialGameplayEffects</c> not stored in this asset).</item>
/// <item>Physics (<c>SK_Kebab_01_Base_PhysicsAsset</c> &amp; <c>SK_KebabGatling_01_B_PhysicsAsset</c>): 3 + 19 bodies (<c>SkeletalBodySetup</c>), <c>MassInKgOverride</c> not stored on any body.</item>
/// </list>
/// </remarks>
public static class HydraArc
{
    /// <summary>The frame part, which stands where it spawned and carries the three turrets.</summary>
    public const int FramePartId = 1;

    /// <summary>The top gatling turret part.</summary>
    public const int TopTurretPartId = 4;

    /// <summary>The middle gatling turret part.</summary>
    public const int MidTurretPartId = 9;

    /// <summary>The bottom gatling turret part.</summary>
    public const int BottomTurretPartId = 14;

    /// <summary>
    /// The Hydra. It never moves, so it has no <see cref="ArcBlackboard.TransformSlot"/>, and no
    /// <see cref="ArcBlackboard.CombatRecordSlot"/> either (both -1): the last variable is its gun's dispersion.
    /// </summary>
    public static ArcClass Class { get; } = new(
        "hydra",
        new ArchetypeClass(
            "/Game/Pioneer/Enemies/Kebab/Gatling/C_Kebab_Gatling.C_Kebab_Gatling_C",
            "/Game/Pioneer/Enemies/Kebab/Gatling/C_Kebab_Gatling.Default__C_Kebab_Gatling_C"),
        "DA_EnemyType_Kebab_Gatling",
        ArcBlackboard.Standing,
        ArcAttributeSets.OnePartSet,
        30000,
        new Dictionary<string, TurretStates>(StringComparer.Ordinal) { [HydraGatling.StateMachineClass] = HydraGatling.States });
}

/// <summary>The Hydra's stacked gatling turrets: their capabilities and shared state machine.</summary>
public static class HydraGatling
{
    /// <summary>The top turret's capability id.</summary>
    public const byte TopCapabilityId = 0;

    /// <summary>The middle turret's capability id.</summary>
    public const byte MidCapabilityId = 1;

    /// <summary>The bottom turret's capability id.</summary>
    public const byte BottomCapabilityId = 2;

    /// <summary>Class path of the turrets' shared state machine.</summary>
    public const string StateMachineClass = "/Game/Pioneer/Enemies/Kebab/Gatling/Capabilities/CSM_Kebab_Gatling_Turret.CSM_Kebab_Gatling_Turret_C";

    /// <summary>
    /// The states of its flat state machine (<c>Entry</c> → <c>Ready (Lock Turret)</c> → <c>Active</c> → <c>EndingActive</c> → <c>Wind Down</c> → <c>End</c>).
    /// </summary>
    public static TurretStates States { get; } = new(
        Windup: new CapabilityStatePath([14]),
        Ready: new CapabilityStatePath([15]),
        Shot: new CapabilityStatePath([8]),
        Wait: new CapabilityStatePath([3]),
        PatternEnd: new CapabilityStatePath([5]),
        Cooldown: new CapabilityStatePath([17]),
        Idle: new CapabilityStatePath([16]),
        Interrupted: new CapabilityStatePath([17]));
}
