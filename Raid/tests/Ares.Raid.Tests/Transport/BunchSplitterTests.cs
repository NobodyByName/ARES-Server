using Ares.Raid.Transport;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.Transport;

public sealed class BunchSplitterTests
{
    [Fact]
    public void Split_throws_when_header_leaves_no_whole_byte_for_payload()
    {
        BunchSplitter splitter = new(maxPacketBytes: 1024, maxBits: 32);
        ChannelBunch bunch = new(1, [1, 2, 3, 4], 32) { Name = ChannelName.Actor, Opened = true, Sequence = 1 };

        Assert.Throws<ArgumentOutOfRangeException>(() => splitter.Split(bunch));
    }

    [Fact]
    public void Split_splits_payload_when_at_least_one_byte_fits_after_header()
    {
        BunchSplitter splitter = new(maxPacketBytes: 1024, maxBits: 200);
        byte[] payload = [.. Enumerable.Range(0, 64).Select(i => (byte)i)];
        ChannelBunch bunch = new(1, payload, payload.Length * 8L) { Name = ChannelName.Actor, Opened = true, Sequence = 1 };

        IReadOnlyList<SizedBunch> parts = splitter.Split(bunch);

        Assert.True(parts.Count > 1);
        Assert.Equal(payload, parts.SelectMany(part => part.Bunch.Payload).ToArray());
    }
}