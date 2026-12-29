using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Structs.Game.Enemies;

/// <summary>What the Sentinel is: a long-range gun that stands where it spawned and fires single heavy shots.</summary>
public static class SentinelArc
{
    /// <summary>The body part, its frame. Dead, it lets go of what the Sentinel stood on and falls, and it is searched where it is.</summary>
    public const int BodyPartId = 0;

    /// <summary>The head part, which comes off its wreck.</summary>
    public const int HeadPartId = 4;

    /// <summary>The canister on its arm, its weak point.</summary>
    public const int CanisterPartId = 6;

    /// <summary>Kind of the body part in the name of its search interaction (<see cref="Arcs.PartInteractionName"/>).</summary>
    public const string BodyPartKind = "Scavengeable Part";

    /// <summary>
    /// The Sentinel. It never moves, so it has no <see cref="ArcBlackboard.TransformSlot"/>, and no
    /// <see cref="ArcBlackboard.CombatRecordSlot"/> either (both -1): the last variable is its gun's dispersion.
    /// </summary>
    public static ArcClass Class { get; } = new(
        "sentinel",
        new ArchetypeClass(
            "/Game/Pioneer/Enemies/Sniper/C_Sniper.C_Sniper_C",
            "/Game/Pioneer/Enemies/Sniper/C_Sniper.Default__C_Sniper_C"),
        "DA_EnemyType_Sniper",
        ArcBlackboard.Standing,
        ArcAttributeSets.OnePartSet,
        30000,
        new Dictionary<string, TurretStates>(StringComparer.Ordinal) { [SentinelRifle.StateMachineClass] = SentinelRifle.States })
    {
        // It does not live on once its canister blew up.
        ChainedParts = new Dictionary<int, IReadOnlyList<int>> { [CanisterPartId] = [BodyPartId] },
        SearchedPart = (BodyPartKind, BodyPartId),
        WreckBody = new ArcPieceBody(default, Quaternion.Identity, new Vector3D(4.7, 0, 23), 23),

        // Its head is the server's only for the moment it comes off in: its place stays where that was.
        Pieces = [new ArcPiece(HeadPartId, new ArcPieceBody(new Vector3D(-39.7, -1.1, 118.6), Quaternion.Identity, new Vector3D(8.9, 0, 4.4), 22)) { Held = new ArcPieceHold(1, 1, 0, 0) }],
    };
}

/// <summary>The Sentinel's rifle: its capability and its state machine.</summary>
public static class SentinelRifle
{
    /// <summary>The rifle's capability id.</summary>
    public const byte CapabilityId = 0;

    /// <summary>Class path of its state machine.</summary>
    public const string StateMachineClass = "/Game/Pioneer/Enemies/Sniper/Capabilities/CSM_Sniper_Projectile.CSM_Sniper_Projectile_C";

    /// <summary>
    /// The states of its state machine. It winds up in one of three states, by how its aim swipes over the target;
    /// <see cref="TurretStates.Windup"/> is the one that locks on the target without a swipe.
    /// </summary>
    public static TurretStates States { get; } = new(
        Windup: new CapabilityStatePath([31, 2]),
        Ready: new CapabilityStatePath([31, 18]),
        Shot: new CapabilityStatePath([31, 19]),
        Wait: new CapabilityStatePath([31, 42]),
        PatternEnd: new CapabilityStatePath([31, 17]),
        Cooldown: new CapabilityStatePath([31, 21]),
        Idle: new CapabilityStatePath([31, 30]),
        Interrupted: new CapabilityStatePath([31, 21]));
}
