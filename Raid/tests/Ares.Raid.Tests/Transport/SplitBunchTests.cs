using Ares.Raid.Transport;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.Transport;

/// <summary>Bunches the client splits because they do not fit into one packet.</summary>
public sealed class SplitBunchTests
{
    private const int Channel = 3;
    private const int PieceBytes = 10;
    private const int LargestWholeBytes = 64 * 1024;

    /// <summary>Whatever way the network mixes and repeats the pieces, the whole bunch arrives once, between its neighbours.</summary>
    [Fact]
    public void The_pieces_of_a_reliable_bunch_are_joined_in_every_order_they_arrive()
    {
        ChannelBunch before = Reliable(1, 5);
        ChannelBunch[] pieces = [.. Split(Whole(35, 275), 2)];
        ChannelBunch after = Reliable(6, 7);
        ChannelBunch[] sent = [before, .. pieces, after];
        Assert.Equal(4, pieces.Length);

        foreach (int[] order in Orders(sent.Length))
        {
            ReliableReceiver receiver = Receiver();
            List<ChannelBunch> delivered = [];
            foreach (int index in order)
            {
                delivered.AddRange(receiver.Receive(sent[index]));
                Assert.Empty(receiver.Receive(sent[index]));
            }

            Assert.Equal(3, delivered.Count);
            Assert.Equal((before.Payload, after.Payload), (delivered[0].Payload, delivered[2].Payload));
            AssertWhole(Whole(35, 275), delivered[1]);
        }
    }

    [Fact]
    public void A_lost_piece_holds_the_bunch_and_what_follows_until_it_is_sent_again()
    {
        ReliableReceiver receiver = Receiver();
        ChannelBunch[] pieces = [.. Split(Whole(30, 240), 1)];
        Assert.Empty(receiver.Receive(pieces[0]));
        Assert.Empty(receiver.Receive(pieces[2]));
        Assert.Empty(receiver.Receive(Reliable(4, 1)));
        Assert.Empty(receiver.Receive(pieces[0]));

        Assert.Equal([240, 8], receiver.Receive(pieces[1]).Select(bunch => bunch.PayloadBits));
    }

    [Fact]
    public void An_unreliable_bunch_is_joined_from_pieces_that_come_one_packet_after_the_other()
    {
        // Packet sequences wrap at 16384.
        ReliableReceiver receiver = Receiver();
        ChannelBunch whole = Whole(29, 226) with { Name = null };
        ChannelBunch[] pieces = [.. Split(whole, null)];
        Assert.Empty(At(receiver, 16383, pieces[0]));
        Assert.Empty(At(receiver, 0, pieces[1]));
        AssertWhole(whole, Assert.Single(At(receiver, 1, pieces[2])));

        // Several may share a packet, and other traffic between them does no harm.
        Assert.Empty(At(receiver, 5, pieces[0]));
        Assert.Single(At(receiver, 5, Reliable(1, 3)));
        Assert.Empty(At(receiver, 5, pieces[1]));
        Assert.Single(At(receiver, 6, pieces[2]));
    }

    /// <summary>As any unreliable bunch, one with a lost piece is gone, and the next one is complete again.</summary>
    [Theory]
    [InlineData(new[] { 0, 2 }, new[] { 10, 12 })]
    [InlineData(new[] { 1, 2 }, new[] { 11, 12 })]
    [InlineData(new[] { 0, 1 }, new[] { 10, 11 })]
    [InlineData(new[] { 2, 1, 0 }, new[] { 10, 11, 12 })]
    public void An_unreliable_bunch_with_a_lost_piece_is_dropped(int[] arrived, int[] packets)
    {
        ReliableReceiver receiver = Receiver();
        ChannelBunch[] pieces = [.. Split(Whole(30, 240) with { Name = null }, null)];

        // Pieces carry no number: one lost out of the middle shows only in the packets' numbers.
        Assert.All(arrived.Zip(packets), sent => Assert.Empty(At(receiver, sent.Second, pieces[sent.First])));

        Assert.Empty(At(receiver, 20, pieces[0]));
        Assert.Empty(At(receiver, 21, pieces[1]));
        Assert.Equal(240, Assert.Single(At(receiver, 22, pieces[2])).PayloadBits);
    }

    [Fact]
    public void A_reliable_and_an_unreliable_bunch_and_other_channels_do_not_mix()
    {
        ReliableReceiver receiver = Receiver();
        receiver.RegisterActor(Channel + 1);
        ChannelBunch[] reliable = [.. Split(Whole(20, 160), 1)];
        ChannelBunch[] unreliable = [.. Split(Whole(18, 144) with { Name = null }, null)];
        ChannelBunch[] other = [.. Split(Whole(16, 128) with { Channel = Channel + 1 }, 1)];

        Assert.All((ChannelBunch[])[reliable[0], unreliable[0], other[0]], piece => Assert.Empty(At(receiver, 1, piece)));

        Assert.Equal([144, 128, 160], ((ChannelBunch[])[unreliable[1], other[1], reliable[1]]).Select(piece => Assert.Single(At(receiver, 2, piece)).PayloadBits));
    }

    /// <summary>A packet that is refused leaves the pieces before it as they were: it is handled on a copy.</summary>
    [Fact]
    public void A_copy_joins_its_own_bunch()
    {
        ReliableReceiver receiver = Receiver();
        ChannelBunch[] pieces = [.. Split(Whole(30, 240), 1)];
        receiver.Receive(pieces[0]);
        ReliableReceiver copy = receiver.Copy();
        copy.Receive(pieces[1]);
        Assert.Single(copy.Receive(pieces[2]));

        Assert.Empty(receiver.Receive(pieces[1]));
        AssertWhole(Whole(30, 240), Assert.Single(receiver.Receive(pieces[2])));
    }

    [Fact]
    public void The_first_piece_opens_the_channel_and_the_last_one_closes_it()
    {
        ReliableReceiver receiver = new(0);
        ChannelBunch[] hello = [.. Split(new ChannelBunch(0, new byte[25], 200) { Name = ChannelName.Control }, 1)];
        Assert.Empty(receiver.Receive(hello[0] with { Opened = true }));
        Assert.Empty(receiver.Receive(hello[1]));
        ChannelBunch opened = Assert.Single(receiver.Receive(hello[2] with { CloseReason = 2 }));

        Assert.Equal((true, 2, 200L), (opened.Opened, opened.CloseReason, opened.PayloadBits));
        Assert.Throws<InvalidPacketException>(() => receiver.Receive(ChannelBunch.Control(4, [1], 8)));
    }

    /// <summary>What reads the whole bunch refuses it for a flag, whichever piece had it.</summary>
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void The_whole_bunch_has_the_flags_of_every_piece(int flagged)
    {
        ReliableReceiver receiver = new(0);
        ChannelBunch[] pieces = [.. Split(new ChannelBunch(0, new byte[25], 200) { Name = ChannelName.Control }, 1)];
        pieces[0] = pieces[0] with { Opened = true };
        pieces[flagged] = pieces[flagged] with { PackageExports = true, MustBeMapped = true, ReplicationPaused = true };

        ChannelBunch whole = Assert.Single(pieces.SelectMany(receiver.Receive));

        Assert.Equal((true, true, true), (whole.PackageExports, whole.MustBeMapped, whole.ReplicationPaused));
    }

    [Fact]
    public void A_channel_that_closes_forgets_its_unfinished_bunch()
    {
        ReliableReceiver receiver = Receiver();
        receiver.Receive(Split(Whole(20, 160), 1).First());
        receiver.CloseActor(Channel);
        receiver.RegisterActor(Channel);
        Assert.Single(receiver.Receive(Reliable(2, 1)));
    }

    [Fact]
    public void Pieces_that_do_not_fit_together_end_the_connection()
    {
        ChannelBunch[] pieces = [.. Split(Whole(30, 240), 1)];
        AssertBroken(pieces[1] with { Sequence = 1 });
        AssertBroken(pieces[2] with { Sequence = 1 });
        AssertBroken(pieces[0], Reliable(2, 1));
        AssertBroken(pieces[0], pieces[0] with { Sequence = 2 });
        AssertBroken(pieces[0] with { PayloadBits = 79 });
        AssertBroken(pieces[0], pieces[1] with { PayloadBits = 79 });
        AssertBroken(pieces[0] with { Name = null, Sequence = null, PayloadBits = 79 });
        return;

        static void AssertBroken(params ChannelBunch[] sent)
        {
            ReliableReceiver receiver = Receiver();
            Assert.All(sent[..^1], bunch => Assert.Empty(receiver.Receive(bunch)));
            Assert.Throws<BrokenSplitBunchException>(() => receiver.Receive(sent[^1]));
        }
    }

    /// <summary>A client cannot fill the server's memory: a bunch grows to the engine's limit and no further.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_split_bunch_is_bounded(bool reliable)
    {
        const int Large = 1000;
        ReliableReceiver receiver = Receiver();
        ChannelBunch piece = new(Channel, new byte[Large], Large * 8) { Name = reliable ? ChannelName.Actor : null };
        int sent = 0;
        while ((sent + 1) * Large <= LargestWholeBytes)
        {
            Assert.Empty(At(receiver, sent, Next(false)));
            sent++;
        }

        // The rest fits exactly, one byte more does not.
        int rest = LargestWholeBytes - (sent * Large);
        Assert.Throws<BrokenSplitBunchException>(() => At(receiver.Copy(), sent, Next(true) with { PayloadBits = (rest * 8) + 1 }));
        Assert.Equal(LargestWholeBytes * 8L, Assert.Single(At(receiver, sent, Next(true) with { PayloadBits = rest * 8 })).PayloadBits);
        return;

        ChannelBunch Next(bool last) => piece with { Sequence = reliable ? sent + 1 : null, Piece = new BunchPiece(sent == 0, last) };
    }

    // A receiver with one open actor channel, whose first reliable bunch has sequence 1.
    private static ReliableReceiver Receiver()
    {
        ReliableReceiver receiver = new(0);
        receiver.RegisterActor(Channel);
        return receiver;
    }

    private static IReadOnlyList<ChannelBunch> At(ReliableReceiver receiver, int packet, ChannelBunch bunch)
    {
        receiver.Packet = packet;
        return receiver.Receive(bunch);
    }

    private static ChannelBunch Reliable(int sequence, byte value) => new(Channel, [value], 8) { Name = ChannelName.Actor, Sequence = sequence };

    private static ChannelBunch Whole(int bytes, long bits) => new(Channel, [.. Enumerable.Range(1, bytes).Select(value => (byte)value)], bits) { Name = ChannelName.Actor };

    // As the client splits a bunch: reliable pieces numbered from a sequence, unreliable ones without.
    private static IEnumerable<ChannelBunch> Split(ChannelBunch whole, int? sequence)
    {
        byte[][] parts = [.. whole.Payload.Chunk(PieceBytes)];
        return parts.Select((part, index) => whole with
        {
            Payload = part,
            PayloadBits = Math.Min(part.Length * 8L, whole.PayloadBits - (index * PieceBytes * 8L)),
            Sequence = sequence + index,
            Piece = new BunchPiece(index == 0, index == parts.Length - 1),
        });
    }

    private static void AssertWhole(ChannelBunch expected, ChannelBunch actual)
    {
        Assert.Equal((expected.Channel, expected.Name, expected.PayloadBits, null, false, null), (actual.Channel, actual.Name, actual.PayloadBits, actual.Piece, actual.Opened, actual.CloseReason));
        Assert.Equal(expected.Payload, actual.Payload);
    }

    private static IEnumerable<int[]> Orders(int count) => count == 0
        ? [[]]
        : Orders(count - 1).SelectMany(order => Enumerable.Range(0, count).Select(at => (int[])[.. order[..at], count - 1, .. order[at..]]));
}
