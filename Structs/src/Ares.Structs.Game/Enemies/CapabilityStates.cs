using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// A state of a capability's state machine, as the path to it through nested state machines: the state's number at each
/// level, outermost first. The numbers belong to the state machine's class.
/// </summary>
/// <param name="Levels">The state's number at each level.</param>
public sealed record CapabilityStatePath(IReadOnlyList<byte> Levels)
{
    /// <summary>Bits of the number of levels.</summary>
    public const int CountBits = 5;

    /// <summary>Most levels a path holds.</summary>
    public const int MaxLevels = (1 << CountBits) - 1;

    /// <summary>Writes the path: the number of levels, then a byte per level.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (Levels.Count > MaxLevels)
        {
            throw new InvalidPacketException("Capability state path too deep");
        }

        writer.WriteBits((ulong)Levels.Count, CountBits);
        foreach (byte level in Levels)
        {
            writer.WriteByte(level);
        }
    }

    /// <summary>Reads a path.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The path.</returns>
    public static CapabilityStatePath Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        byte[] levels = new byte[(int)reader.ReadBits(CountBits)];
        for (int level = 0; level < levels.Length; level++)
        {
            levels[level] = reader.ReadByte();
        }

        return new CapabilityStatePath(levels);
    }

    /// <summary>Whether two paths lead to the same state.</summary>
    /// <param name="other">The other path.</param>
    /// <returns>True when every level is the same.</returns>
    public bool Equals(CapabilityStatePath? other) => other is not null && Levels.SequenceEqual(other.Levels);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        HashCode hash = new();
        foreach (byte level in Levels)
        {
            hash.Add(level);
        }

        return hash.ToHashCode();
    }

    /// <inheritdoc/>
    public override string ToString() => string.Join('/', Levels);
}

/// <summary>
/// A capability state machine entering a state. Which state a path is depends on the capability's state machine class
/// (<see cref="ArcClass.TurretStates"/>).
/// </summary>
/// <param name="CapabilityId">The capability.</param>
/// <param name="State">The state entered.</param>
/// <param name="Sequence">The service's sequence number for this element (shared with <see cref="CapabilityEvent"/>).</param>
public sealed record CapabilityStateChange(byte CapabilityId, CapabilityStatePath State, byte Sequence)
{
    /// <summary>Writes the state change.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteByte(CapabilityId);
        State.Write(writer);
        writer.WriteByte(Sequence);
    }

    /// <summary>Reads a state change.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The state change.</returns>
    public static CapabilityStateChange Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CapabilityStateChange(reader.ReadByte(), CapabilityStatePath.Read(reader), reader.ReadByte());
    }
}

/// <summary>
/// The states of a turret state machine. A pattern runs Start, <paramref name="Windup"/>, <paramref name="Ready"/>, the
/// procedural activation (a procedural pattern only), then <paramref name="Shot"/> and <paramref name="Wait"/> per shot,
/// <paramref name="PatternEnd"/>, <paramref name="Cooldown"/>, and Stop with <paramref name="Idle"/>; an interrupted
/// pattern enters <paramref name="Interrupted"/>.
/// </summary>
/// <param name="Windup">Winding up after Start: the telegraph and laser run while the guns track the target.</param>
/// <param name="Ready">Wound up: the aim locks on the target's location.</param>
/// <param name="Shot">One shot fired.</param>
/// <param name="Wait">Waiting for the next shot.</param>
/// <param name="PatternEnd">The activation pattern ended.</param>
/// <param name="Cooldown">Winding down after the pattern.</param>
/// <param name="Idle">Not running (sent with Stop).</param>
/// <param name="Interrupted">The pattern was cut short.</param>
public sealed record TurretStates(
    CapabilityStatePath Windup,
    CapabilityStatePath Ready,
    CapabilityStatePath Shot,
    CapabilityStatePath Wait,
    CapabilityStatePath PatternEnd,
    CapabilityStatePath Cooldown,
    CapabilityStatePath Idle,
    CapabilityStatePath Interrupted)
{
    /// <summary>
    /// The states of a weapon that starts its next pattern right after the last, for as long as it may fire. It has no states
    /// for what comes after a pattern: it stops with the Stop event alone.
    /// </summary>
    /// <param name="windup">Its <see cref="Windup"/>.</param>
    /// <param name="ready">Its <see cref="Ready"/>.</param>
    /// <param name="shot">Its <see cref="Shot"/>.</param>
    /// <param name="wait">Its <see cref="Wait"/>.</param>
    /// <param name="patternEnd">Its <see cref="PatternEnd"/>.</param>
    /// <returns>The states.</returns>
    public static TurretStates Looping(CapabilityStatePath windup, CapabilityStatePath ready, CapabilityStatePath shot, CapabilityStatePath wait, CapabilityStatePath patternEnd) =>
        new(windup, ready, shot, wait, patternEnd, patternEnd, patternEnd, patternEnd) { Loops = true };

    /// <summary>Whether the weapon starts its next pattern right after the last (<see cref="Looping"/>).</summary>
    public bool Loops { get; private init; }

    /// <summary>
    /// Whether a pattern cut short stops the weapon at once, in the state it is in, instead of entering <see cref="Interrupted"/>
    /// and winding down.
    /// </summary>
    public bool StopsWhenCut { get; init; }

    /// <summary>
    /// The states of a pattern at a nearer target, for a weapon whose state machine chooses by the target's distance: the
    /// nearest first, one per distance. Empty for any other weapon.
    /// </summary>
    public IReadOnlyList<TurretStates> Nearer { get; init; } = [];

    /// <summary>The states of a pattern with many targets, for a weapon whose state machine chooses by how many its ARC has; null for any other weapon.</summary>
    public TurretStates? Crowded { get; init; }
}
