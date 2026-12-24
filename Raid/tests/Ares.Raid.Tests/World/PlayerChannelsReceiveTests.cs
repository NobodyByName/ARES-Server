using Ares.Raid.World.Replication;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>What a client may send on which actor channels.</summary>
public sealed class PlayerChannelsReceiveTests
{
    [Fact]
    public void What_a_client_sends_on_the_channels_of_the_servers_own_actors_is_ignored()
    {
        ScriptedPlayer session = new();
        session.Possess();
        ChannelLayout layout = session.Raid.Channels;
        int[] channels =
        [
            ChannelLayout.GameState, ChannelLayout.Squad, layout.Doors.First, layout.Loot.First, layout.Pickups.First, layout.Arcs.First, layout.Flares.First, layout.Missiles.First,
            layout.Arrivals.First, layout.FirePatches.First, layout.ObservedState(0),
        ];

        foreach (int channel in channels)
        {
            session.Channels.Receive(session.Io, new ChannelBunch(channel, [0], 8));
            session.Channels.Receive(session.Io, new ChannelBunch(channel, [], 0) { Name = ChannelName.Actor, Sequence = 1, CloseReason = 0 });
        }

        Assert.Empty(session.Channels.IgnoredCalls);
        Assert.Empty(session.Channels.UnknownInteractionRequests);
    }

    [Fact]
    public void A_client_cannot_close_the_channel_of_its_own_character()
    {
        ScriptedPlayer session = new();
        session.Possess();

        Assert.Throws<InvalidPacketException>(() =>
            session.Channels.Receive(session.Io, new ChannelBunch(ChannelLayout.Pawn, [], 0) { Name = ChannelName.Actor, Sequence = 1, CloseReason = 0 }));
    }
}
