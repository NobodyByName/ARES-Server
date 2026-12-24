using Ares.Raid.Transport;
using Ares.Raid.World.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>What the channels of devices the map places send while the client has not acknowledged what went before.</summary>
public sealed class PlacedDeviceChannelsTests
{
    private const int Device = 1;

    private static readonly ChannelRange s_channels = new(20, 2);

    [Fact]
    public void A_change_goes_out_before_the_last_one_arrived()
    {
        ReliableSender sender = new(0);
        RecordedDevices devices = new();
        PlacedDeviceChannels<int> channels = Opened(sender, devices);

        channels.Service(sender, devices, Device, 2, present: true);
        channels.Service(sender, devices, Device, 2, present: true);
        channels.Service(sender, devices, Device, 3, present: true);

        Assert.Equal(["open 1", "update 1 2", "update 2 3"], devices.Sent);
        ReliableKey[] waiting = [.. sender.Select(0, long.MaxValue)];
        Assert.Equal([1, 2, 3], waiting.Select(key => key.Sequence));
        Assert.All(waiting, key => Assert.Equal(s_channels.Channel(Device), key.Channel));
    }

    [Fact]
    public void A_closed_channel_opens_again_only_once_the_client_has_closed_it()
    {
        ReliableSender sender = new(0);
        RecordedDevices devices = new();
        PlacedDeviceChannels<int> channels = Opened(sender, devices);

        channels.Service(sender, devices, Device, 1, present: false);
        for (int service = 0; service < 5; service++)
        {
            channels.Service(sender, devices, Device, 2, present: true);
        }

        Assert.Equal(["open 1"], devices.Sent);
        Assert.False(channels.Has(Device));
    }

    // The channels with the device's just opened, which the client has not acknowledged.
    private static PlacedDeviceChannels<int> Opened(ReliableSender sender, RecordedDevices devices)
    {
        PlacedDeviceChannels<int> channels = new(s_channels);
        channels.Service(sender, devices, Device, 1, present: true);
        channels.Service(sender, devices, Device, 1, present: true);
        Assert.True(channels.Has(Device));
        return channels;
    }

    // Devices whose state is a number and that need no exports.
    private sealed class RecordedDevices : IPlacedDevices<int>
    {
        public List<string> Sent { get; } = [];

        public IReadOnlyList<ChannelBunch> ExportBunches(int device) => [];

        public ChannelBunch OpenBunch(int device, int channel, int sequence, int state)
        {
            Sent.Add($"open {state}");
            return Bunches.Actor(channel, writer => writer.WriteBit(true)) with { Opened = true, Sequence = sequence };
        }

        public ChannelBunch UpdateBunch(int device, int channel, int previous, int state)
        {
            Sent.Add($"update {previous} {state}");
            return Bunches.Actor(channel, writer => writer.WriteBit(true));
        }
    }
}
