using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Transport;

/// <summary>A bunch as it is sent.</summary>
/// <param name="Bunch">The bunch, or one part of a larger one.</param>
/// <param name="WireBits">Encoded size.</param>
internal readonly record struct SizedBunch(ChannelBunch Bunch, long WireBits);

/// <summary>
/// Splits reliable bunches that do not fit into one packet, as the engine does. Content is cut into pieces of whole bytes,
/// which the client joins again. Object exports are read bunch by bunch, before anything is joined, so they are never cut:
/// they are divided into bunches that each export some of the objects in full.
/// </summary>
/// <param name="maxPacketBytes">Largest packet.</param>
/// <param name="maxBits">Largest encoded bunch that is sent whole.</param>
internal sealed class BunchSplitter(int maxPacketBytes, long maxBits)
{
    // Payload of every piece but the last, as the engine cuts them.
    private const int PieceBytes = 918;

    /// <summary>The bunch as it is when it fits into one packet, else its parts, with consecutive sequences from its own.</summary>
    /// <param name="bunch">The bunch, with its sequence.</param>
    /// <returns>What to send, in order.</returns>
    /// <exception cref="InvalidPacketException">It is larger than the engine allows, or the export of one object alone does not fit.</exception>
    public IReadOnlyList<SizedBunch> Split(ChannelBunch bunch)
    {
        if (Sized(bunch) is { } whole)
        {
            return [whole];
        }

        if (bunch.PayloadBits > SplitBunch.MaxBytes * 8L)
        {
            throw new InvalidPacketException(FormattableString.Invariant(
                $"Bunch of {bunch.PayloadBits} bits on channel {bunch.Channel} (exports: {bunch.PackageExports}) is larger than the engine's {SplitBunch.MaxBytes} bytes"));
        }

        List<ChannelBunch> parts = bunch.PackageExports ? Exports(bunch) : Pieces(bunch);
        return
        [
            .. parts.Select((part, index) => Sized(part with
            {
                Sequence = (bunch.Sequence + index) % ChannelBunch.SequenceCount,
                Opened = bunch.Opened && index == 0,
                CloseReason = index == parts.Count - 1 ? bunch.CloseReason : null,
            }) ?? throw new InvalidOperationException("A part of a split bunch does not fit into a packet")),
        ];
    }

    // The bunch with its encoded size, or null when it does not fit into a packet.
    private SizedBunch? Sized(ChannelBunch bunch)
    {
        bunch.Validate();

        // The length field of a bunch cannot even hold a payload larger than a packet.
        if (bunch.PayloadBits > maxBits)
        {
            return null;
        }

        BitWriter writer = new();
        bunch.Write(writer, maxPacketBytes);
        return writer.Length <= maxBits ? new SizedBunch(bunch, writer.Length) : null;
    }

    private List<ChannelBunch> Pieces(ChannelBunch bunch)
    {
        BitWriter header = new();
        (bunch with { Payload = [], PayloadBits = 0, Piece = new BunchPiece(true, true) }).Write(header, maxPacketBytes);
        int size = (int)Math.Min(PieceBytes, (maxBits - header.Length) / 8);
        if (size <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bunch), FormattableString.Invariant(
                $"Bunch header of {header.Length} bits leaves no whole byte within the {maxBits}-bit packet limit"));
        }

        List<ChannelBunch> pieces = [];
        for (int start = 0; start * 8L < bunch.PayloadBits; start += size)
        {
            long left = bunch.PayloadBits - (start * 8L);
            long bits = Math.Min(size * 8L, left);
            pieces.Add(bunch with
            {
                Payload = [.. bunch.Payload.AsSpan(start, (int)((bits + 7) / 8))],
                PayloadBits = bits,
                Piece = new BunchPiece(First: start == 0, Last: bits == left),
            });
        }

        return pieces;
    }

    private List<ChannelBunch> Exports(ChannelBunch bunch)
    {
        (ObjectExports exports, IReadOnlyList<ulong> roots) = ObjectExports.Read(new BitReader(bunch.Payload, bunch.PayloadBits));
        List<ChannelBunch> parts = [];
        List<ulong> taken = [];
        foreach (ulong root in roots)
        {
            taken.Add(root);
            ChannelBunch part = Export();
            if (Sized(part) is null && taken.Count > 1)
            {
                taken = [root];
                part = Export();
            }
            else if (taken.Count > 1)
            {
                parts.RemoveAt(parts.Count - 1);
            }

            parts.Add(Sized(part) is not null
                ? part
                : throw new InvalidPacketException(FormattableString.Invariant(
                    $"The export of {exports.Records[root]} alone does not fit into a packet ({part.PayloadBits} bits)")));
        }

        return parts;

        ChannelBunch Export()
        {
            BitWriter writer = new();
            exports.Write(writer, taken);
            return bunch with { Payload = writer.ToArray(), PayloadBits = writer.Length };
        }
    }
}
