using Ares.Structs.Game.Physics;

namespace Ares.Structs.Game.Movement;

/// <summary>
/// The knockback node's own blackboard variable. A push adds a transition into it from the movement node that runs
/// (<see cref="PawnTransitionState"/>), its node and its clip node (<see cref="PawnDeathClipState"/>, the plain clip node) in
/// the three lowest free node slots; the node it left ends with that transition, <see cref="KnockbackParameters.EntryTicks"/>
/// later.
/// </summary>
public static class PawnKnockbackState
{
    /// <summary>Descriptor of the knockback node's variable.</summary>
    public const int DescriptorId = 68;

    /// <summary>Field holding the push's direction, the rotation that turns the X axis to it (<c>KnockbackDir</c>).</summary>
    public const int DirectionField = 0;

    /// <summary>Field holding the speed of a <see cref="ForceMagnitude.Custom"/> push (<c>CustomMagnitude</c>); the levels leave it unwritten.</summary>
    public const int CustomSpeedField = 1;

    /// <summary>Field naming the node; every knockback holds <see cref="NodeId"/>.</summary>
    public const int NodeIdField = 2;

    /// <summary>Value of <see cref="NodeIdField"/>.</summary>
    public const ulong NodeId = CharacterGraphLayout.IdBias + (ulong)CharacterGraphNode.Knockback;

    /// <summary>Field holding the knockback's start: <see cref="PawnSlideState.TimeBias"/> plus the simulation time of its first tick.</summary>
    public const int StartTimeField = 3;

    /// <summary>
    /// Field holding the slot of the knockback's clip node variable; a <see cref="ForceMagnitude.Custom"/> push plays no clip
    /// and leaves it unwritten.
    /// </summary>
    public const int ClipSlotField = 4;

    /// <summary>Field holding the push's strength (<see cref="ForceMagnitude"/>, <c>LatestKnockbackMagnitude</c>).</summary>
    public const int StrengthField = 5;

    /// <summary>
    /// The place of an animation's clip node in the knockback's run of the graph: one clip node per side of each level, in level
    /// order, whether the side has an animation or not.
    /// </summary>
    /// <param name="level">The level's index.</param>
    /// <param name="side">The side.</param>
    /// <returns>The place, counted from the run's first clip.</returns>
    public static int ClipIndex(int level, KnockbackSide side) => (level * KnockbackParameters.ClipsPerLevel) + (int)side;
}
