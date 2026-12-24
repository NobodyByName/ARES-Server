using Ares.Raid.World.Replication;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>What a client may send on which actor channels.</summary>
public sealed class PlayerChannelsReceiveTests
{
    [Fact]
    public void What_a_client_sends_on_the_channels_of_the_servers_own_actors_is_ignored_and_counted()
    {
        ScriptedPlayer session = new();
        session.Possess();
        int[] channels = ServerChannels(session);

        foreach (int channel in channels)
        {
            session.Channels.Receive(session.Io, new ChannelBunch(channel, [0], 8));
        }

        Assert.Equal(channels.Select(static channel => ($"channel:{channel}", 1)).Order(), session.Channels.IgnoredCalls.Select(static call => (call.Key, call.Value)).Order());
        Assert.Empty(session.Channels.UnknownInteractionRequests);
    }

    [Fact]
    public void A_client_that_closes_the_channel_of_a_server_actor_counts_as_nothing()
    {
        ScriptedPlayer session = new();
        session.Possess();

        foreach (int channel in ServerChannels(session))
        {
            session.Channels.Receive(session.Io, new ChannelBunch(channel, [], 0) { Name = ChannelName.Actor, Sequence = 1, CloseReason = 0 });
        }

        Assert.Empty(session.Channels.IgnoredCalls);
    }

    [Fact]
    public void Nothing_may_come_on_the_channels_of_the_servers_own_actors_before_the_player_actors_open()
    {
        ScriptedPlayer session = new();

        Assert.All(ServerChannels(session), channel =>
        {
            Assert.Throws<InvalidPacketException>(() => session.Channels.Receive(session.Io, new ChannelBunch(channel, [0], 8)));
            Assert.Throws<InvalidPacketException>(() =>
                session.Channels.Receive(session.Io, new ChannelBunch(channel, [], 0) { Name = ChannelName.Actor, Sequence = 1, CloseReason = 0 }));
        });
        Assert.Empty(session.Channels.IgnoredCalls);
    }

    [Fact]
    public void A_client_cannot_close_the_channel_of_its_own_character()
    {
        ScriptedPlayer session = new();
        session.Possess();

        Assert.Throws<InvalidPacketException>(() =>
            session.Channels.Receive(session.Io, new ChannelBunch(ChannelLayout.Pawn, [], 0) { Name = ChannelName.Actor, Sequence = 1, CloseReason = 0 }));
    }

    // A channel of each kind that only the server sends on.
    private static int[] ServerChannels(ScriptedPlayer session)
    {
        ChannelLayout layout = session.Raid.Channels;
        return
        [
            ChannelLayout.GameState, ChannelLayout.Squad, layout.Doors.First, layout.Loot.First, layout.Pickups.First, layout.Arcs.First, layout.Flares.First, layout.Missiles.First,
            layout.Arrivals.First, layout.FirePatches.First, layout.GasClouds.First, layout.ObservedState(0),
        ];
    }
}
