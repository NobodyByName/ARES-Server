namespace Ares.Structs.Game.Movement;

/// <summary>
/// The zipline ride's own blackboard variable (<c>UPendulumRideZiplineNode</c>). A ride starts with no transition: its
/// variable takes the lowest free node slot and the ground node's variable ends on the same tick. The ride's last tick
/// adds a transition back to ground movement (<see cref="CharacterGraphTransitionKind.ZiplineExit"/>) and a new ground node in the
/// lowest free slots; the ride's variable ends together with that transition.
/// </summary>
public static class PawnZiplineState
{
    /// <summary>Descriptor of the ride's variable.</summary>
    public const int DescriptorId = 80;

    /// <summary>Field holding the X of <c>ZiplineVelocity</c> (Y and Z follow); the ride never writes it, so it stays zero.</summary>
    public const int VelocityXField = 0;

    /// <summary>Field naming the ride's node data (biased like the times).</summary>
    public const int NodeDataField = 3;

    /// <summary>Value of <see cref="NodeDataField"/> in every ride.</summary>
    public const ulong NodeDataValue = CharacterGraphLayout.IdBias + (ulong)CharacterGraphNode.Zipline;

    /// <summary>Field holding the ride's start: <see cref="PawnSlideState.TimeBias"/> plus the simulation time of its first tick.</summary>
    public const int StartTimeField = 4;

    /// <summary>Field holding the ride's flags.</summary>
    public const int FlagsField = 5;

    /// <summary>Flag <c>bNeedsEntryHelp</c>: the hands were past a line end on the first tick and are pulled back onto it.</summary>
    public const ulong NeedsEntryHelpFlag = 1UL << 0;

    /// <summary>Flag <c>bShouldDetach</c>: the ride lets go of the line.</summary>
    public const ulong ShouldDetachFlag = 1UL << 1;

    /// <summary>Flag <c>bHasStartedDetaching</c>: the ride has left the line.</summary>
    public const ulong HasStartedDetachingFlag = 1UL << 2;

    /// <summary>Flag <c>bJumped</c>: the rider jumped off.</summary>
    public const ulong JumpedFlag = 1UL << 3;

    /// <summary>Flag <c>bAllowFallDamage</c>: the ride's catch phase (and opposing motion) lets the ground node's landing rules apply.</summary>
    public const ulong AllowFallDamageFlag = 1UL << 4;

    /// <summary>Unknown one-byte field; every ride keeps its default <see cref="UnknownField6Value"/>.</summary>
    public const int UnknownField6 = 6;

    /// <summary>Value of <see cref="UnknownField6"/> in every ride.</summary>
    public const ulong UnknownField6Value = 254;

    /// <summary>Field holding the travel direction (<c>ETraversableLineTravelDirection</c>: 1 away from the line start, 2 back towards it).</summary>
    public const int TravelDirectionField = 7;

    /// <summary>Field holding the ridden line actor (<c>ZipLineObj</c>), as the id the client knows it by.</summary>
    public const int LineField = 8;
}
