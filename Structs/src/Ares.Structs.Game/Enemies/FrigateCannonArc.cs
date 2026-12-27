using Ares.Structs.Game.World;

namespace Ares.Structs.Game.Enemies;

/// <summary>What the Frigate Cannon is: a heavy stationary barrage turret mounted on the Frigate.</summary>
public static class FrigateCannonArc
{
    /// <summary>The main part, its frame, which stands where it is mounted.</summary>
    public const int BodyPartId = 0;

    /// <summary>
    /// The Frigate Cannon. It never moves, so it has no <see cref="ArcBlackboard.TransformSlot"/>, and no
    /// <see cref="ArcBlackboard.CombatRecordSlot"/> either (both -1): the last variable is its gun's dispersion.
    /// </summary>
    public static ArcClass Class { get; } = new(
        "frigate-cannon",
        new ArchetypeClass(
            "/Game/Pioneer/Enemies/Turret/Rose/C_Rose.C_Rose_C",
            "/Game/Pioneer/Enemies/Turret/Rose/C_Rose.Default__C_Rose_C"),
        "DA_EnemyType_Rose",
        ArcBlackboard.Standing,
        ArcAttributeSets.OnePartSet,
        30000,
        new Dictionary<string, TurretStates>(StringComparer.Ordinal) { [FrigateCannonBarrage.StateMachineClass] = FrigateCannonBarrage.States });
}

/// <summary>The Frigate Cannon's barrage: its capability and its state machine.</summary>
public static class FrigateCannonBarrage
{
    /// <summary>The barrage's capability id.</summary>
    public const byte CapabilityId = 0;

    /// <summary>Class path of its state machine.</summary>
    public const string StateMachineClass = "/Game/Pioneer/Enemies/Turret/Rose/Capabilities/SM_Rose_BarrageCapability.SM_Rose_BarrageCapability_C";

    /// <summary>
    /// The states of its flat state machine (<c>Wind Up</c> → <c>Ready</c> → <c>Active</c> → <c>EndingActive</c> → <c>Wind Down</c> → <c>End_1</c>).
    /// </summary>
    public static TurretStates States { get; } = new(
        Windup: new CapabilityStatePath([20]),
        Ready: new CapabilityStatePath([16]),
        Shot: new CapabilityStatePath([12]),
        Wait: new CapabilityStatePath([6]),
        PatternEnd: new CapabilityStatePath([9]),
        Cooldown: new CapabilityStatePath([18]),
        Idle: new CapabilityStatePath([17]),
        Interrupted: new CapabilityStatePath([19]));
}
