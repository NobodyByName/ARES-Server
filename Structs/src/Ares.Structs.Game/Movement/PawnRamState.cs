namespace Ares.Structs.Game.Movement;

/// <summary>
/// The ram node's own blackboard variable. Like a dodge roll, a ram adds its node and its clip node
/// (<see cref="PawnDeathClipState"/>, the plain clip node) on the tick it is pressed, in the two lowest free node slots, and the
/// ground node ends on that tick. What it hits adds a transition inside the node (<see cref="PawnTransitionState"/>) and the
/// clip node of the reaction; the transition ends together with the ram's own clip.
/// </summary>
public static class PawnRamState
{
    /// <summary>Descriptor of the ram node's variable.</summary>
    public const int DescriptorId = 79;

    /// <summary>Field naming the node; every ram holds <see cref="NodeId"/>.</summary>
    public const int NodeIdField = 0;

    /// <summary>Value of <see cref="NodeIdField"/>.</summary>
    public const ulong NodeId = CharacterGraphLayout.IdBias + (ulong)CharacterGraphNode.Ram;

    /// <summary>Field holding the ram's start: <see cref="PawnSlideState.TimeBias"/> plus the simulation time of the press tick.</summary>
    public const int StartTimeField = 1;

    /// <summary>
    /// Field holding when the ram hit someone (<c>LastImpactTick</c>): <see cref="PawnSlideState.TimeBias"/> plus the time since
    /// the ram's start. It stays at the field's default before.
    /// </summary>
    public const int ImpactTimeField = 2;

    /// <summary>Field holding the ram node's flags.</summary>
    public const int FlagsField = 3;

    /// <summary>Flag of a ram that plays a reaction (<c>bPlayingHitReaction</c>).</summary>
    public const ulong ReactingFlag = 1UL << 0;

    /// <summary>Flag of a weak ram (<c>bIsWeakRam</c>).</summary>
    public const ulong WeakFlag = 1UL << 1;

    /// <summary>Flag of a ram that took the last of the character's stamina (<c>bIsExhaustingRam</c>).</summary>
    public const ulong ExhaustingFlag = 1UL << 2;

    /// <summary>Field holding the slot of the ram's clip node variable, or of the transition into its reaction.</summary>
    public const int ClipSlotField = 4;
}
