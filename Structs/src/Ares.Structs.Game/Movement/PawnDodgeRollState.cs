namespace Ares.Structs.Game.Movement;

/// <summary>
/// The dodge roll's own blackboard variables: the roll node's and the one of the clip node it plays. Both are added on
/// the tick the roll is pressed, in the two lowest free node slots, and the ground node ends on that tick. The roll's
/// last tick adds a transition back to ground movement (<see cref="PawnTransitionState"/>) and a new ground node; both
/// roll variables end together with that transition.
/// </summary>
public static class PawnDodgeRollState
{
    /// <summary>Descriptor of the roll node's variable.</summary>
    public const int DescriptorId = 56;

    /// <summary>Descriptor of the roll's clip node variable.</summary>
    public const int ClipDescriptorId = 55;

    /// <summary>Unknown field of the roll node; the client stores <see cref="UnknownField0Value"/> in every roll.</summary>
    public const int UnknownField0 = 0;

    /// <summary>Value of <see cref="UnknownField0"/> in every roll.</summary>
    public const ulong UnknownField0Value = CharacterGraphLayout.IdBias + (ulong)CharacterGraphNode.DodgeRoll;

    /// <summary>Field holding the roll's start: <see cref="PawnSlideState.TimeBias"/> plus the simulation time of the press tick.</summary>
    public const int StartTimeField = 1;

    /// <summary>
    /// Field holding when the body touches the ground: <see cref="PawnSlideState.TimeBias"/> plus the time units after
    /// the roll's start (see <see cref="ContactTime"/>).
    /// </summary>
    public const int ContactTimeField = 2;

    /// <summary>Field holding the roll node's flags.</summary>
    public const int FlagsField = 3;

    /// <summary>Flag set once the roll has reached its <see cref="ContactTimeField"/>.</summary>
    public const ulong BodyContactFlag = 1UL << 1;

    /// <summary>Field holding the slot of the roll's clip node variable.</summary>
    public const int ClipSlotField = 4;

    /// <summary>Field of the clip node holding the roll's fixed heading.</summary>
    public const int ClipOrientationField = 0;

    /// <summary>Unknown field of the clip node; its value depends on the roll variant (<see cref="ClipUnknownField1Value"/>).</summary>
    public const int ClipUnknownField1 = 1;

    /// <summary>
    /// The value of <see cref="ClipUnknownField1"/> for a roll variant: the id of the variant's clip in the graph's
    /// <see cref="CharacterGraphClips.DodgeRoll"/> run, which holds one clip per variant in <see cref="DodgeRollKind"/> order.
    /// </summary>
    /// <param name="kind">The roll variant.</param>
    /// <param name="firstClipId">The stored id of the run's first clip.</param>
    /// <returns>The stored value.</returns>
    public static ulong ClipUnknownField1Value(DodgeRollKind kind, ulong firstClipId) =>
        Enum.IsDefined(kind) ? firstClipId + (ulong)kind : throw new ArgumentOutOfRangeException(nameof(kind));

    /// <summary>The roll variant a stored <see cref="ClipUnknownField1"/> value belongs to, or null for none.</summary>
    /// <param name="value">The stored value.</param>
    /// <param name="firstClipId">The stored id of the first clip of the graph's <see cref="CharacterGraphClips.DodgeRoll"/> run.</param>
    /// <returns>The variant.</returns>
    public static DodgeRollKind? KindOf(ulong value, ulong firstClipId) =>
        Enum.GetValues<DodgeRollKind>().Select(kind => (DodgeRollKind?)kind).FirstOrDefault(kind => ClipUnknownField1Value(kind!.Value, firstClipId) == value);

    /// <summary>
    /// Time units from the roll's start to the body's contact with the ground: one tick plus the contact time of the
    /// animation at its play rate.
    /// </summary>
    /// <param name="contactAnimationSeconds">Animation time at which the body touches the ground.</param>
    /// <param name="speed">Animation play rate.</param>
    /// <returns>The time units.</returns>
    public static ulong ContactTime(double contactAnimationSeconds, double speed) =>
        PawnBlackboard.TimePerTick + (ulong)Math.Round(contactAnimationSeconds / speed * PawnBlackboard.TimePerSecond, MidpointRounding.ToEven);
}
