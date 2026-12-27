using Ares.Structs.Game.World;

namespace Ares.Structs.Game.Enemies;

/// <summary>What the Hydra is: a stationary tower with three stacked gatling turrets that fires long bursts.</summary>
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
