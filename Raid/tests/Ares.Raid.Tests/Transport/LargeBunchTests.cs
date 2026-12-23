using Ares.Raid.Transport;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.Transport;

/// <summary>Bunches the server sends that do not fit into one packet.</summary>
public sealed class LargeBunchTests
{
    private const int Channel = 3;
    private const int PieceBits = 918 * 8;
    private const int LargestBunchBits = (RaidConnections.MaxPacketBytes * 8) - 512;
    private const int LargestWholeBytes = 64 * 1024;

    /// <summary>All but the last piece hold whole bytes, and the client puts together what the server queued.</summary>
    [Theory]
    [InlineData(8000, 2)]
    [InlineData(PieceBits * 2, 2)]
    [InlineData((PieceBits * 2) + 1, 3)]
    [InlineData((PieceBits * 2) - 1, 2)]
    [InlineData(LargestWholeBytes * 8, 72)]
    public void A_large_bunch_arrives_whole(int bits, int count)
    {
        ReliableSender sender = Sender();
        ReliableReceiver client = Client();
        ChannelBunch large = Content(bits);

        ReliableKey key = sender.Queue(large);
        ReliableKey after = sender.Queue(Content(8));
        ChannelBunch[] sent = Waiting(sender);

        Assert.Equal(count + 1, sent.Length);
        Assert.All(sent[..^2], piece => Assert.Equal(PieceBits, piece.PayloadBits));
        Assert.Equal([.. Enumerable.Range(0, count).Select(index => (BunchPiece?)new BunchPiece(index == 0, index == count - 1)), null], sent.Select(piece => piece.Piece));
        Assert.Equal(Enumerable.Range(2, count + 1), sent.Select(piece => piece.Sequence!.Value));
        Assert.Equal((1 + count, 2 + count), (key.Sequence, after.Sequence));
        ChannelBunch[] received = [.. sent.SelectMany(client.Receive)];
        Assert.Equal([bits, 8L], received.Select(bunch => bunch.PayloadBits));
        Assert.Equal(large.Payload, received[0].Payload);
    }

    /// <summary>The largest bunch that fits goes out as it is, one bit more makes two pieces.</summary>
    [Fact]
    public void What_fits_into_a_packet_is_not_split()
    {
        BitWriter header = new();
        (Content(0) with { Sequence = 2 }).Write(header, RaidConnections.MaxPacketBytes);
        int largest = LargestBunchBits - (int)header.Length;
        ReliableSender sender = Sender();

        sender.Queue(Content(largest));
        Assert.Equal(Content(largest).Payload, Assert.Single(Waiting(sender)).Payload);
        Assert.Equal((null, 2), (Waiting(sender)[0].Piece, Waiting(sender)[0].Sequence));

        sender.Queue(Content(largest + 1));
        Assert.Equal(3, Waiting(sender).Length);
    }

    [Fact]
    public void The_sequences_of_the_pieces_wrap()
    {
        ReliableSender sender = new(ChannelBunch.SequenceCount - 2);
        sender.Queue(Content(8) with { Opened = true });
        sender.Queue(Content(PieceBits * 3));

        ChannelBunch[] sent = Waiting(sender);
        Assert.Equal([1023, 0, 1, 2], sent.Select(piece => piece.Sequence!.Value));
        Assert.Equal(3, sender.NextSequence(Channel));

        // The client puts them in order by their sequences, whatever order they arrive in.
        ReliableReceiver client = new(ChannelBunch.SequenceCount - 2);
        client.RegisterActor(Channel);
        Assert.Single(client.Receive(sent[0] with { Opened = false }));
        Assert.Empty(client.Receive(sent[3]));
        Assert.Empty(client.Receive(sent[2]));
        Assert.Equal(Content(PieceBits * 3).Payload, Assert.Single(client.Receive(sent[1])).Payload);
    }

    /// <summary>A piece that never fits would wait forever, so it fits beside the longest acknowledgements a packet can carry.</summary>
    [Fact]
    public void A_piece_fits_into_a_packet_with_the_longest_acknowledgements()
    {
        ReliableSender sender = Sender();
        sender.Queue(Content(PieceBits * 2));
        uint[] history = [.. Enumerable.Repeat(uint.MaxValue, NotificationHeader.MaxHistoryWords)];
        BitWriter writer = new();
        new ConnectionPacket(new NotificationHeader(16383, 16383, history), [Waiting(sender)[0]]).Write(writer, fromServer: true, RaidConnections.MaxPacketBytes);

        byte[] datagram = new ConnectionEnvelope(1, 1, writer.ToArray(), writer.Length) { ServerTimeMs = 1 }.Encode(fromServer: true);
        Assert.InRange(datagram.Length, PieceBits / 8, RaidConnections.MaxPacketBytes);
    }

    /// <summary>A channel is open for the client, or closed, once it has the whole bunch that says so.</summary>
    [Fact]
    public void The_first_piece_opens_the_channel_and_the_last_one_closes_it()
    {
        ReliableSender sender = new(10);
        ReliableKey opening = sender.Queue(Content(PieceBits * 3) with { Opened = true, MustBeMapped = true });
        ChannelBunch[] pieces = Waiting(sender);
        Assert.Equal([true, false, false], pieces.Select(piece => piece.Opened));
        Assert.All(pieces, piece => Assert.True(piece.MustBeMapped));

        // The first two pieces arrive, the last one is lost.
        IReadOnlyList<ReliableKey> keys = Keys(sender);
        sender.Sent(10, [.. keys.Take(2)], 0);
        sender.Sent(11, [keys[2]], 0);
        sender.Acknowledge(new NotificationHeader(0, 11, [2]));
        Assert.DoesNotContain(Channel, sender.OpenAcknowledged);
        Assert.True(sender.Pending(opening));
        Assert.Equal([opening], Keys(sender));
        sender.Sent(12, [opening], 0);
        sender.Acknowledge(new NotificationHeader(1, 12, [1]));
        Assert.Contains(Channel, sender.OpenAcknowledged);
        Assert.False(sender.Pending(opening));

        sender.Queue(Content(PieceBits * 2) with { CloseReason = 1 });
        Assert.Equal([null, 1], Waiting(sender).Select(piece => piece.CloseReason));
        Assert.Throws<InvalidPacketException>(() => sender.Queue(Content(8)));
    }

    /// <summary>The client reads object exports before it joins any pieces, so every bunch exports its objects in full.</summary>
    [Fact]
    public void Large_exports_are_divided_by_object()
    {
        ulong[] roots = [.. Enumerable.Range(1, 40).Select(index => (ulong)((index * 2) + 1))];
        ObjectExports exports = Exports(roots, 60);
        ReliableSender sender = new(10);

        ReliableKey key = sender.Queue(Exported(exports, roots));
        ChannelBunch[] sent = Waiting(sender);

        Assert.InRange(sent.Length, 2, 5);
        Assert.Equal(10 + sent.Length, key.Sequence);
        Assert.All(sent, bunch => Assert.True(bunch is { PackageExports: true, Piece: null }));
        (ObjectExports Exports, IReadOnlyList<ulong> Roots)[] read = [.. sent.Select(bunch => ObjectExports.Read(new BitReader(bunch.Payload, bunch.PayloadBits)))];
        Assert.Equal(roots, read.SelectMany(part => part.Roots));
        Assert.All(read.SelectMany(part => part.Exports.Records), record => Assert.Equal(exports.Records[record.Key], record.Value));
    }

    [Fact]
    public void An_object_whose_export_does_not_fit_is_named()
    {
        ulong[] roots = [3, 5];
        ReliableSender sender = new(10);
        InvalidPacketException error = Assert.Throws<InvalidPacketException>(() => sender.Queue(Exported(Exports(roots, 1000), roots)));
        Assert.Contains("/Game/3/", error.Message, StringComparison.Ordinal);
        Assert.Empty(Waiting(sender));
    }

    [Fact]
    public void A_bunch_above_the_engines_limit_is_refused_and_named()
    {
        ReliableSender sender = Sender();
        InvalidPacketException error = Assert.Throws<InvalidPacketException>(() => sender.Queue(Content((LargestWholeBytes * 8) + 1)));
        Assert.Contains("524289 bits on channel 3", error.Message, StringComparison.Ordinal);
        Assert.Empty(Waiting(sender));
        Assert.Equal(2, sender.NextSequence(Channel));
    }

    /// <summary>A bunch whose pieces do not all find room is refused whole.</summary>
    [Fact]
    public void Pieces_count_towards_the_send_window()
    {
        ReliableSender sender = Sender();
        for (int count = 0; count < 3; count++)
        {
            sender.Queue(Content(LargestWholeBytes * 8));
        }

        // 216 of 255 wait.
        Assert.Throws<ReliableOverflowException>(() => sender.Queue(Content(LargestWholeBytes * 8)));
        Assert.Equal((216, 218), (Keys(sender).Count, sender.NextSequence(Channel)));
        sender.Queue(Content(PieceBits * 39));
        Assert.Throws<ReliableOverflowException>(() => sender.Queue(Content(8)));
    }

    /// <summary>All channels together have a window too: 1024 bunches.</summary>
    [Fact]
    public void Pieces_count_towards_the_window_of_all_channels()
    {
        ReliableSender sender = new(0);
        for (int channel = 1; channel <= 5; channel++)
        {
            sender.Queue(Content(8) with { Channel = channel, Opened = true });
            for (int count = 0; count < (channel == 5 ? 2 : 3); count++)
            {
                sender.Queue(Content(LargestWholeBytes * 8) with { Channel = channel });
            }
        }

        // 1013 wait, 145 of them on the last channel.
        Assert.Throws<ReliableOverflowException>(() => sender.Queue(Content(LargestWholeBytes * 8) with { Channel = 5 }));
        sender.Queue(Content(PieceBits * 11) with { Channel = 5 });
        Assert.Throws<ReliableOverflowException>(() => sender.Queue(Content(8) with { Channel = 5 }));
    }

    [Fact]
    public void A_large_bunch_shorter_than_it_says_is_refused()
    {
        ReliableSender sender = Sender();
        Assert.Throws<InvalidPacketException>(() => sender.Queue(Content(8) with { PayloadBits = PieceBits * 2 }));
        Assert.Empty(Waiting(sender));
    }

    [Fact]
    public void Split_bunches_are_counted_for_the_log()
    {
        ReliableSender sender = Sender();
        sender.Queue(Content(8));
        Assert.Equal(default, sender.TakeTimings().Splits);
        sender.Queue(Content(20000));
        sender.Queue(Content(9000));

        Assert.Equal(new OversizedBunches(2, 20000, Channel), sender.Copy().TakeTimings().Splits);
        Assert.Equal(new OversizedBunches(2, 20000, Channel), sender.TakeTimings().Splits);
        Assert.Equal(default, sender.TakeTimings().Splits);
    }

    // A sender whose actor channel the client has open; the channel's next bunch has sequence 2.
    private static ReliableSender Sender()
    {
        ReliableSender sender = new(0);
        ReliableKey opened = sender.Queue(Content(8) with { Opened = true });
        sender.Sent(0, [opened], 0);
        sender.Acknowledge(new NotificationHeader(0, 0, [1]));
        return sender;
    }

    // A client that has received the channel's first bunch.
    private static ReliableReceiver Client()
    {
        ReliableReceiver client = new(0);
        client.RegisterActor(Channel);
        client.Receive(Content(8) with { Sequence = 1 });
        return client;
    }

    private static ChannelBunch Content(int bits)
    {
        BitWriter writer = new();
        for (int bit = 0; bit < bits; bit++)
        {
            writer.WriteBit(bit % 7 is 0 or 2 or 3);
        }

        return new ChannelBunch(Channel, writer.ToArray(), bits) { Name = ChannelName.Actor };
    }

    // Everything the sender would send now, whatever the number of packets.
    private static IReadOnlyList<ReliableKey> Keys(ReliableSender sender)
    {
        ReliableSender copy = sender.Copy();
        List<ReliableKey> keys = [];
        for (int packet = 2000; copy.Select(0, LargestBunchBits) is { Count: > 0 } selected; packet++)
        {
            copy.Sent(packet, selected, 0);
            keys.AddRange(selected);
        }

        return [.. keys.OrderBy(key => key.Sequence)];
    }

    private static ChannelBunch[] Waiting(ReliableSender sender) => [.. sender.Bunches(Keys(sender))];

    // Objects with a path of their own each.
    private static ObjectExports Exports(ulong[] roots, int length) =>
        new([.. roots.Select(guid => new StaticObjectExport(guid, 0, $"/Game/{guid}/".PadRight(length, 'x'), (uint)guid, true))]);

    private static ChannelBunch Exported(ObjectExports exports, ulong[] roots)
    {
        BitWriter writer = new();
        exports.Write(writer, roots);
        return new ChannelBunch(0, writer.ToArray(), writer.Length) { Name = ChannelName.Control, PackageExports = true };
    }
}
