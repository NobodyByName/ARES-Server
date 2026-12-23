using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Transport;

/// <summary>The pieces of a split bunch do not fit together; the connection cannot continue.</summary>
/// <param name="message">What is wrong with them.</param>
public sealed class BrokenSplitBunchException(string message) : InvalidPacketException(message);

/// <summary>
/// A split bunch of which the last piece has not arrived. It never changes, so the copies of a connection's state share it.
/// </summary>
internal sealed class SplitBunch
{
    /// <summary>Largest whole bunch in bytes: the engine's own limit (net.MaxConstructedPartialBunchSizeBytes), for what a client sends and what it takes.</summary>
    public const int MaxBytes = 64 * 1024;

    // The first piece, with the flags of every piece so far.
    private readonly ChannelBunch _first;
    private readonly byte[] _payload;

    private SplitBunch(ChannelBunch first, byte[] payload, int packet) => (_first, _payload, Packet) = (first, payload, packet);

    /// <summary>Sequence of the packet that brought the newest piece.</summary>
    public int Packet { get; }

    /// <summary>Begins with the first piece.</summary>
    /// <param name="first">The piece.</param>
    /// <param name="packet">Sequence of the packet it came in.</param>
    /// <returns>The split bunch.</returns>
    public static SplitBunch Begin(ChannelBunch first, int packet) => new SplitBunch(first, [], packet).With(first, packet);

    /// <summary>The split bunch with its next piece, which is not the last one.</summary>
    /// <param name="piece">The piece.</param>
    /// <param name="packet">Sequence of the packet it came in.</param>
    /// <returns>The longer split bunch.</returns>
    public SplitBunch With(ChannelBunch piece, int packet) => piece.PayloadBits % 8 == 0
        ? new SplitBunch(Flagged(_first, piece), Joined(piece), packet)
        : throw new BrokenSplitBunchException("Only the last piece of a split bunch may end within a byte");

    /// <summary>The whole bunch: as the first piece opened the channel and the last one closes it, with the flags of every piece.</summary>
    /// <param name="last">The last piece.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch Whole(ChannelBunch last) => Flagged(last, _first) with
    {
        Payload = Joined(last),
        PayloadBits = (_payload.Length * 8L) + last.PayloadBits,
        Opened = _first.Opened,
        Name = _first.Name,
        Piece = null,
    };

    // A piece that also has the flags of another one.
    private static ChannelBunch Flagged(ChannelBunch piece, ChannelBunch other) => piece with
    {
        PackageExports = piece.PackageExports || other.PackageExports,
        MustBeMapped = piece.MustBeMapped || other.MustBeMapped,
        ReplicationPaused = piece.ReplicationPaused || other.ReplicationPaused,
    };

    private byte[] Joined(ChannelBunch piece)
    {
        int bytes = (int)((piece.PayloadBits + 7) / 8);
        return _payload.Length + bytes <= MaxBytes
            ? [.. _payload, .. piece.Payload.AsSpan(0, bytes)]
            : throw new BrokenSplitBunchException("Split bunch longer than the engine allows");
    }
}
