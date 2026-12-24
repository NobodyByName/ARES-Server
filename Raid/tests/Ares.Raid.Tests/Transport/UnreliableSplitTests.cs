using Ares.Raid.Transport;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.Transport;

/// <summary>Unreliable bunches that do not fit into one packet: they go in pieces, once, in packets that follow one another.</summary>
public sealed class UnreliableSplitTests
{
    private const int Channel = 3;
    private const int Other = 4;
    private const int PieceBits = 918 * 8;
    private const int Budget = (RaidConnections.MaxPacketBytes * 8) - 512;

    private readonly ReliableSender _sender = Sender();
    private int _packet = 1;

    /// <summary>The client puts the bunch together, and only then it counts as arrived.</summary>
    [Theory]
    [InlineData(8000, 2)]
    [InlineData((PieceBits * 2) + 1, 3)]
    [InlineData(64 * 1024 * 8, 72)]
    public void It_arrives_whole(int bits, int count)
    {
        ReliableReceiver client = Client();
        ChannelBunch large = Content(Channel, bits);
        ReliableKey key = _sender.QueueUnreliable(large, UnreliableContent.ArcFrame);

        List<ChannelBunch> received = [];
        List<BunchPiece?> pieces = [];
        while (_sender.Pending(key))
        {
            Assert.True(_sender.PendingInPieces(key));
            Assert.Null(_sender.Arrived(key));
            foreach (ChannelBunch piece in Send())
            {
                Assert.Equal((null, null), (piece.Sequence, piece.Name));
                Assert.True(piece.Piece is { Last: true } || piece.PayloadBits == PieceBits);
                pieces.Add(piece.Piece);
                client.Packet = _packet - 1;
                received.AddRange(client.Receive(piece));
            }

            Answer(received: true);
        }

        Assert.Equal(Enumerable.Range(0, count).Select(index => (BunchPiece?)new BunchPiece(index == 0, index == count - 1)), pieces);
        ChannelBunch whole = Assert.Single(received);
        Assert.Equal(large.PayloadBits, whole.PayloadBits);
        Assert.Equal(large.Payload, whole.Payload);
        Assert.Equal((true, false, false), (_sender.Arrived(key), _sender.Pending(key), _sender.PendingInPieces(key)));
        Assert.Equal(new OversizedBunches(1, bits, Channel), _sender.TakeTimings().UnreliableSplits);
        Assert.Equal(default, _sender.TakeTimings().UnreliableSplits);
    }

    /// <summary>Nothing is resent, and the pieces that are left are not sent at all.</summary>
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void With_one_piece_lost_all_of_it_is(int lost)
    {
        ReliableKey key = _sender.QueueUnreliable(Content(Channel, PieceBits * 3), UnreliableContent.ArcFrame);
        for (int index = 0; index <= lost; index++)
        {
            Assert.Single(Send());
            Answer(received: index != lost);
        }

        Assert.Equal((false, false), (_sender.Arrived(key), _sender.Pending(key)));
        Assert.Empty(Send());
    }

    [Fact]
    public void Its_pieces_that_were_sent_are_answered_together()
    {
        ReliableKey lost = _sender.QueueUnreliable(Content(Channel, PieceBits * 2), UnreliableContent.ArcFrame);
        ReliableKey arrived = _sender.QueueUnreliable(Content(Channel, PieceBits * 2), UnreliableContent.ArcFrame);
        for (int packet = 0; packet < 4; packet++)
        {
            Assert.Single(Send());
        }

        // Of the four packets only the second one was lost.
        _sender.Acknowledge(new NotificationHeader(0, _packet - 1, [0b1011]));
        Assert.Equal((false, true), (_sender.Arrived(lost), _sender.Arrived(arrived)));
        Assert.Equal((false, false), (_sender.Pending(lost), _sender.Pending(arrived)));
    }

    /// <summary>The client joins pieces only from packets that follow one another, so the next piece goes before everything else.</summary>
    [Fact]
    public void Nothing_comes_between_its_pieces()
    {
        _sender.QueueUnreliable(Content(Channel, PieceBits + 6000), UnreliableContent.ArcFrame);
        _sender.QueueUnreliable(Content(Other, PieceBits + 6000), UnreliableContent.ArcFrame);
        Assert.Equal([(Channel, true)], Send().Select(bunch => (bunch.Channel, bunch.Piece!.Value.First)));

        // A reliable bunch queued meanwhile shares the packet of the last piece.
        ReliableSender copy = _sender.Copy();
        copy.Queue(Content(Channel, 100));
        ReliableKey[] next = [.. copy.Select(0, Budget)];
        Assert.Equal([null, 100L], copy.Bunches(next).Select(bunch => bunch.Piece is null ? bunch.PayloadBits : (long?)null));

        ChannelBunch[] following = [.. Send(), .. Send(), .. Send()];
        Assert.Equal([(Channel, false), (Other, true), (Other, false)], following.Select(bunch => (bunch.Channel, bunch.Piece!.Value.First)));
    }

    [Fact]
    public void A_small_last_piece_never_goes_before_the_first_one()
    {
        _sender.QueueUnreliable(Content(Channel, PieceBits + 500), UnreliableContent.ArcFrame);
        Assert.Empty(_sender.Select(0, 2000));

        // With room enough both go in one packet, in order.
        Assert.Equal([true, false], _sender.Bunches(_sender.Select(0, 10_000)).Select(bunch => bunch.Piece!.Value.First));
    }

    [Fact]
    public void A_packet_without_the_next_piece_ends_it()
    {
        ReliableKey key = _sender.QueueUnreliable(Content(Channel, PieceBits * 2), UnreliableContent.ArcFrame);
        Assert.Single(Send());
        ReliableSender copy = _sender.Copy();
        _sender.Sent(_packet++, [], 0);

        Assert.Equal((false, false), (_sender.Arrived(key), _sender.Pending(key)));
        Assert.Empty(Send());
        Assert.Single(copy.Select(0, Budget));
    }

    [Fact]
    public void Closing_the_channel_drops_what_is_left_of_it()
    {
        ReliableKey begun = _sender.QueueUnreliable(Content(Channel, PieceBits * 2), UnreliableContent.ArcFrame);
        ReliableKey unsent = _sender.QueueUnreliable(Content(Channel, PieceBits * 2), UnreliableContent.ArcFrame);
        Assert.Single(Send());
        _sender.Queue(Content(Channel, 8) with { CloseReason = 0 });

        Assert.Equal((false, false), (_sender.Arrived(begun), _sender.Arrived(unsent)));
        Assert.Equal(0, Assert.Single(Send()).CloseReason);
        Answer(received: true);
        Assert.Empty(Send());
    }

    /// <summary>One that finds no room for all of its pieces is not begun, and room comes back once the pieces are answered.</summary>
    [Fact]
    public void Its_pieces_count_towards_what_may_wait()
    {
        ReliableKey first = _sender.QueueUnreliable(Content(Channel, 64 * 1024 * 8), UnreliableContent.ArcFrame);
        for (int count = 1; count < 7; count++)
        {
            Assert.True(_sender.Pending(_sender.QueueUnreliable(Content(Channel, 64 * 1024 * 8), UnreliableContent.ArcFrame)));
        }

        // 504 of 512 wait.
        Assert.False(_sender.Pending(_sender.QueueUnreliable(Content(Channel, PieceBits * 9), UnreliableContent.CharacterFrame)));
        Assert.True(_sender.Pending(_sender.QueueUnreliable(Content(Channel, PieceBits * 8), UnreliableContent.CharacterFrame)));
        Assert.False(_sender.Pending(_sender.QueueUnreliable(Content(Channel, 8), UnreliableContent.Stamina)));
        DeliveryTimings timings = _sender.TakeTimings();
        Assert.Equal((2, 8), (timings.CrowdedOut, timings.UnreliableSplits.Count));
        Assert.Equal([(UnreliableContent.CharacterFrame, 1), (UnreliableContent.Stamina, 1)], timings.Dropped!.OrderBy(entry => entry.Key).Select(entry => (entry.Key, entry.Value)));

        Assert.Single(Send());
        Answer(received: false);
        Assert.False(_sender.Arrived(first));
        Assert.True(_sender.Pending(_sender.QueueUnreliable(Content(Channel, 64 * 1024 * 8), UnreliableContent.ArcFrame)));
    }

    // Sends the next packet, empty or not; its bunches.
    private IReadOnlyList<ChannelBunch> Send()
    {
        IReadOnlyList<ReliableKey> selected = _sender.Select(0, Budget);
        IReadOnlyList<ChannelBunch> bunches = _sender.Bunches(selected);
        _sender.Sent(_packet++, selected, 0);
        return bunches;
    }

    // The client's answer to the last packet; it received those before.
    private void Answer(bool received) => _sender.Acknowledge(new NotificationHeader(0, _packet - 1, [received ? uint.MaxValue : uint.MaxValue - 1]));

    // A sender whose two actor channels the client has open.
    private static ReliableSender Sender()
    {
        ReliableSender sender = new(0);
        ReliableKey[] opened = [.. ((int[])[Channel, Other]).Select(channel => sender.Queue(Content(channel, 8) with { Opened = true }))];
        sender.Sent(0, opened, 0);
        sender.Acknowledge(new NotificationHeader(0, 0, [1]));
        return sender;
    }

    private static ReliableReceiver Client()
    {
        ReliableReceiver client = new(0);
        client.RegisterActor(Channel);
        client.Receive(Content(Channel, 8) with { Sequence = 1 });
        return client;
    }

    private static ChannelBunch Content(int channel, int bits)
    {
        BitWriter writer = new();
        for (int bit = 0; bit < bits; bit++)
        {
            writer.WriteBit(bit % 7 is 0 or 2 or 3);
        }

        return new ChannelBunch(channel, writer.ToArray(), bits) { Name = ChannelName.Actor };
    }
}
