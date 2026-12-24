namespace Ares.Structs.Game.Movement;

/// <summary>
/// The death node (<c>UPendulumDeathAnimationNodeData</c>) and the transitions around it and the downed node. A character
/// that gets the downed status leaves its movement node for the death node, which plays one death animation (picked from
/// the death animation database by the killing hit, see <see cref="DeathAnimationTable"/>) along a fixed heading with its
/// root motion; once the animation is over the character, still downed and near the ground, goes on to the downed node.
/// Each transition blends the facing from the node it leaves into the node it enters over its blend ticks, and lasts its
/// duration ticks before it ends together with the node it left.
/// </summary>
public static class DeathMovementParameters
{
    /// <summary>
    /// Frames before the end of its animation at which the death node hands over: it raises its finished state when its
    /// animation reaches its last frames minus this lead.
    /// </summary>
    public const int ClipFinishLeadFrames = 2;

    /// <summary>
    /// Frames the death node plays when the server has no death animation database: the length of the database's
    /// catch-all standing animation, during which the character is held.
    /// </summary>
    public const int FallbackClipFrames = 85;

    /// <summary>
    /// Distance from the feet to the ground above which the death node treats the character as falling (rough movement
    /// mode air, gravity applies); the downed node takes over only within it.
    /// </summary>
    public const double NearGroundDistance = DownedMovementParameters.NearGroundDistance;

    /// <summary>Ticks a movement node's transition into the death node blends the facing over (0.1 s).</summary>
    public const int EntryBlendTicks = 3;

    /// <summary>Ticks a movement node's transition into the death node lasts (0.5 s).</summary>
    public const int EntryTicks = 15;

    /// <summary>Ticks the transition from the death node into the downed node blends the facing over (0.2 s).</summary>
    public const int DownedBlendTicks = 6;

    /// <summary>Ticks the transition from the death node into the downed node lasts (0.5 s).</summary>
    public const int DownedTicks = 15;

    /// <summary>Ticks the transition from the downed node back to ground movement blends the facing over (0.5 s).</summary>
    public const int RevivedBlendTicks = 15;

    /// <summary>Ticks the transition from the downed node back to ground movement lasts (0.5 s).</summary>
    public const int RevivedTicks = 15;

    /// <summary>Ticks the transition from the downed node into the death node blends the facing over: none.</summary>
    public const int DiedAgainBlendTicks = 0;

    /// <summary>Ticks the transition from the downed node into the death node lasts (0.2 s).</summary>
    public const int DiedAgainTicks = 6;

    /// <summary>
    /// Ticks, counted from the death node's first one, during which the movement state still shows the stance the
    /// character had; it shows <see cref="CharacterStance.Stand"/> from the next one to the end of the downed node.
    /// </summary>
    public const int MovementStanceKeptTicks = 2;

    /// <summary>
    /// Speed of the character's last movement above which it gives the death animation's heading; a slower character
    /// keeps its facing.
    /// </summary>
    public const double HeadingSpeed = 10;

    /// <summary>The damage causer tag the death node scores a character killed by a fall with.</summary>
    public const string KilledByFallTag = "Ability.Landing.Heavy";
}

/// <summary>
/// The death node's own blackboard variable: its start steering angle, its node id, its start and the slot of the clip
/// node it plays (see <see cref="PawnDeathClipState"/>).
/// </summary>
public static class PawnDeathNodeState
{
    /// <summary>Descriptor of the death node's variable.</summary>
    public const int DescriptorId = 53;

    /// <summary>Field holding the start steering angle, an 8-bit angle from -180 to 180 degrees (see <see cref="SteeringAngle"/>).</summary>
    public const int SteeringAngleField = 0;

    /// <summary>Field holding the node's id, <see cref="NodeId"/>.</summary>
    public const int NodeIdField = 1;

    /// <summary>Field holding the node's start: <see cref="PawnSlideState.TimeBias"/> plus the simulation time of its first tick.</summary>
    public const int StartTimeField = 2;

    /// <summary>Field holding the slot of the clip node variable the node plays.</summary>
    public const int ClipSlotField = 3;

    /// <summary>The stored id of the death node.</summary>
    public const ulong NodeId = CharacterGraphLayout.IdBias + (ulong)CharacterGraphNode.Death;

    /// <summary>The stored start steering angle: the heading in 256 steps over the turn, 128 for zero.</summary>
    /// <param name="degrees">The heading in degrees.</param>
    /// <returns>The stored value.</returns>
    public static ulong SteeringAngle(double degrees)
    {
        double wrapped = Math.IEEERemainder(degrees, 360);
        return (ulong)Math.Clamp(Math.Round((wrapped / 360 * 256) + 128), 0, 255);
    }
}

/// <summary>The blackboard variable of the clip node the death node plays (a fixed-orientation clip node).</summary>
public static class PawnDeathClipState
{
    /// <summary>Descriptor of the clip node variable.</summary>
    public const int DescriptorId = 58;

    /// <summary>Field holding the fixed heading the clip's root motion plays along.</summary>
    public const int OrientationField = 0;

    /// <summary>Field holding the clip's id: <see cref="CharacterGraphLayout.IdBias"/> plus the clip node's index.</summary>
    public const int ClipIdField = 1;

    /// <summary>
    /// Field holding the animation time the clip starts at, in time units (<see cref="PawnBlackboard.TimePerSecond"/>) added to
    /// the field's default. The time runs from the start of the node that plays the clip, so a clip that starts later has a
    /// negative one.
    /// </summary>
    public const int ClipTimeOffsetField = 2;
}

/// <summary>
/// The downed node's temporary variable (<c>UDBNOToDeathQueryData</c>) that sends a downed character back to the death
/// node: it is set on the tick the character goes down again while it stands up.
/// </summary>
public static class PawnDiedAgainState
{
    /// <summary>Descriptor of the variable.</summary>
    public const int DescriptorId = 28;

    /// <summary>Field holding its flags.</summary>
    public const int FlagsField = 0;

    /// <summary>Flag set when the character went down again (<c>bDiedAgain</c>).</summary>
    public const ulong DiedAgainFlag = 1;
}
