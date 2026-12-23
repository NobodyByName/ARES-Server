using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Players at the antennas of the Hidden Bunker, on the map that has it and through their connections.</summary>
public sealed class HiddenBunkerTests
{
    private const string Condition = "HiddenBunker";
    private const double Tick = 0.1;

    // What a client takes to get the antennas, tick by tick.
    private const double DeliverySeconds = 2;

    private static readonly Lazy<RaidGameData?> s_raid = new(() => RealGameData.Data.Maps.FirstOrDefault(candidate => candidate.HiddenBunker is not null) is { } map
        ? new RaidGameData(RealGameData.Data, map, ShippedContent.Value)
        : null, LazyThreadSafetyMode.ExecutionAndPublication);

    [Fact]
    public void A_raid_without_the_condition_has_no_antennas()
    {
        Raiders raid = new(condition: false);
        Assert.Null(raid.First.Raid.Bunker);
        Assert.Equal(0, raid.First.Raid.Channels.BunkerDevices.Count);
        Assert.Equal((0, ""), (raid.First.Channels.AntennasReady, raid.First.Channels.Bunker));
    }

    [Fact]
    public void A_client_gets_every_antenna_wherever_it_stands()
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        Assert.Equal(4, player.Channels.AntennasReady);
        for (int index = 0; index < 4; index++)
        {
            int channel = Channel(player, index);
            BunkerAntenna antenna = player.Raid.Bunker!.Antennas[index];
            ChannelBunch open = Assert.Single(player.Sent, bunch => bunch.Channel == channel && bunch.Opened);
            Assert.Equal(player.Raid.BunkerCatalog!.OpenBunch(index, antenna, channel, open.Sequence!.Value).Payload, open.Payload);
            Assert.Equal(1, Count(player, player.Raid.BunkerCatalog.InteractionBunch(index, antenna, channel)));
        }
    }

    [Fact]
    public void Holding_an_antenna_requests_its_connection_and_calls_arcs()
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        HiddenBunkerStates bunker = player.Raid.Bunker!;
        BunkerAntenna idle = bunker.Antennas[0];
        ulong request = HiddenBunkerCatalog.Interaction(0, BunkerAntennaRole.Request);
        Assert.Equal((0, BunkerAntennaRole.Request), HiddenBunkerCatalog.Find(request, bunker));

        double pressed = raid.World;
        raid.Press(player, request);
        raid.Run(0.5);
        BunkerAntenna held = bunker.Antennas[0];
        Assert.Equal(CurrentInteractionState.Ongoing, held.Request);
        Assert.Equal(1, Count(player, player.Raid.BunkerCatalog!.UpdateBunch(0, Channel(player, 0), idle, held)!));

        raid.RunTo(pressed + bunker.Interaction(BunkerAntennaRole.Request).EndsAt(0) + 0.5);
        BunkerAntenna requested = bunker.Antennas[0];
        Assert.Equal(BunkerAntennaState.ConnectionRequested, requested.State);
        Assert.Equal(1, Count(player, player.Raid.BunkerCatalog.UpdateBunch(0, Channel(player, 0), held, requested)!));
        Assert.StartsWith("ready=4 activated=0 opened=False completed=1 cancelled=0", player.Channels.Bunker, StringComparison.Ordinal);

        // The first wave is on its way, the others wait for their turn.
        BunkerWaves waves = player.Raid.GameData.Map.HiddenBunker!.Waves;
        Assert.Equal(waves.Count - 1, player.Raid.Arcs.WavesPending);
        raid.Run(waves.DelaySeconds * (waves.Count - 1));
        Assert.Equal(0, player.Raid.Arcs.WavesPending);
    }

    [Fact]
    public void A_player_who_moves_lets_go_and_the_next_one_starts_over()
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        ulong request = HiddenBunkerCatalog.Interaction(1, BunkerAntennaRole.Request);
        raid.Press(player, request);
        raid.Run(2);
        raid.Move(player);
        raid.Run(0.3);
        Assert.Equal(CurrentInteractionState.Idle, player.Raid.Bunker!.Antennas[1].Request);
        Assert.StartsWith("ready=4 activated=0 opened=False completed=0 cancelled=1", player.Channels.Bunker, StringComparison.Ordinal);
        Assert.Equal(0, player.Raid.Arcs.WavesPending);

        raid.Run(1);
        raid.Press(player, request);
        raid.Run(0.5);
        Assert.Equal(CurrentInteractionState.Ongoing, player.Raid.Bunker.Antennas[1].Request);
    }

    [Fact]
    public void A_player_who_dies_lets_go()
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        raid.Press(player, HiddenBunkerCatalog.Interaction(0, BunkerAntennaRole.Request));
        raid.Run(1);
        Assert.NotNull(player.Raid.Bunker!.Antennas[0].Hold);
        Assert.True(player.Member.Vitals.Kill());
        raid.Run(0.3);
        Assert.Null(player.Raid.Bunker.Antennas[0].Hold);
    }

    [Fact]
    public void Four_antennas_open_the_bunker_and_everyone_is_told()
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        HiddenBunkerStates bunker = world.Bunker!;
        BunkerRelay relay = world.GameData.Map.HiddenBunker!.Relay;
        player.ReportVisible((relay.Cell, true, false));
        raid.Run(1);
        int relayChannel = world.Channels.BunkerDevices.Channel(4);
        Assert.Single(player.Sent, bunch => bunch.Channel == relayChannel && bunch.Opened);

        for (int index = 0; index < 4; index++)
        {
            raid.Activate(player, index);
            Assert.Equal(1, Count(player, world.BunkerCatalog!.RelayUpdateBunch(relayChannel, index + 1)));
            Assert.Equal(1, Count(player, Told(player, bunker.Antennas[index].Spot.Direction)));
        }

        // A player who joins now has missed those.
        ScriptedPlayer late = raid.Join(43);
        raid.RunTo(bunker.AnnouncedAt!.Value + 0.5);
        Assert.All([player, late], one => Assert.Equal(1, Count(one, Told(one, null))));
        Assert.All(Enum.GetValues<BunkerDirection>(), direction => Assert.Equal(0, Count(late, Told(late, direction))));
        Assert.Equal(4, late.Channels.AntennasReady);

        int door = world.GameData.Map.Doors.ToList().FindIndex(placement => placement.Cell == relay.DoorCell && placement.Actor == relay.Door);
        Assert.Equal(DoorOpenState.Closed, world.DoorStates.Get(door).State.Open);
        raid.RunTo(bunker.OpensAt!.Value + 0.5);
        Assert.True(bunker.Opened);
        Assert.NotEqual(DoorOpenState.Closed, world.DoorStates.Get(door).State.Open);
        BunkerEntrance entrance = world.GameData.Map.Doors[door].Bunker!;
        Assert.Equal(entrance.SecondaryDoors.Length, world.GameData.Map.Doors.Select((placement, index) => (placement, index))
            .Count(other => other.placement.Cell == relay.DoorCell && entrance.SecondaryDoors.Contains(other.placement.Actor)
                && world.DoorStates.Get(other.index).State.Open != DoorOpenState.Closed));
    }

    [Fact]
    public void The_announcement_names_the_antenna()
    {
        Raiders raid = new();
        StableSubobjectContent content = raid.First.Raid.State.BunkerAnnounced(raid.First.Player, BunkerDirection.East);
        Assert.Equal(raid.First.Player.Announcements, content.Guid);
        Assert.Equal("ID_ANNOUNCEMENT_ANTENNA_EAST", HiddenBunkerAnnouncements.Activated(BunkerDirection.East).Key);
        Assert.NotEqual(Bunches.Actor(1, content.Write).Payload, Told(raid.First, null).Payload);
    }

    private static int Channel(ScriptedPlayer player, int antenna) => player.Raid.Channels.BunkerDevices.Channel(antenna);

    private static ChannelBunch Told(ScriptedPlayer player, BunkerDirection? antenna) =>
        Bunches.Actor(ChannelLayout.Controller, player.Raid.State.BunkerAnnounced(player.Player, antenna).Write);

    private static int Count(ScriptedPlayer player, ChannelBunch expected) => player.Sent.Count(bunch =>
        bunch.Channel == expected.Channel && bunch.PayloadBits == expected.PayloadBits && bunch.Payload.AsSpan().SequenceEqual(expected.Payload));

    // Players of one raid on the map with the bunker, whose inputs and services go on together.
    private sealed class Raiders
    {
        private readonly Dictionary<ScriptedPlayer, uint> _frames = [];
        private readonly List<ScriptedPlayer> _players = [];
        private double _now = 100;

        public Raiders(bool condition = true)
        {
            RealGameData.Require();
            Assert.SkipWhen(s_raid.Value is null, "the game data has no map with a Hidden Bunker");
            First = new ScriptedPlayer(gameData: s_raid.Value, condition: condition ? RealGameData.Data.MapConditions[Condition] : null);
            Enter(First);
        }

        public ScriptedPlayer First { get; }

        public double World => First.Raid.WorldSeconds(_now);

        public ScriptedPlayer Join(long id)
        {
            ScriptedPlayer player = new(First, id);
            Enter(player);
            return player;
        }

        public void Press(ScriptedPlayer player, ulong target)
        {
            uint frame = _frames[player];
            player.Input(frame, frame + 3, target, focus: target, position: player.Member.Spawn.Location);
            player.Input(frame, frame + 6, position: player.Member.Spawn.Location);
            _frames[player] = frame + 6;
        }

        public void Move(ScriptedPlayer player)
        {
            uint frame = _frames[player];
            player.Input(frame, frame + 3, position: player.Member.Spawn.Location, forward: 127);
            _frames[player] = frame + 3;
        }

        // Requests an antenna's connection, waits for it and activates the antenna.
        public void Activate(ScriptedPlayer player, int antenna)
        {
            HiddenBunker bunker = player.Raid.GameData.Map.HiddenBunker!;
            Press(player, HiddenBunkerCatalog.Interaction(antenna, BunkerAntennaRole.Request));
            Run(bunker.Request.EndsAt(0) + bunker.RequestSeconds + 1);
            Press(player, HiddenBunkerCatalog.Interaction(antenna, BunkerAntennaRole.Activate));
            Run(bunker.Activation.EndsAt(0) + 1);
            Assert.Equal(BunkerAntennaState.Activated, player.Raid.Bunker!.Antennas[antenna].State);
        }

        public void Run(double seconds) => RunTo(World + seconds);

        public void RunTo(double world)
        {
            while (World < world)
            {
                _now += Tick;
                foreach (ScriptedPlayer player in _players)
                {
                    uint frame = _frames[player];
                    player.Input(frame, frame + 3, position: player.Member.Spawn.Location);
                    _frames[player] = frame + 3;
                    player.Service(_now);
                }
            }
        }

        private void Enter(ScriptedPlayer player)
        {
            player.Possess();
            (uint frame, _now) = player.Settle(30, _now);
            _players.Add(player);
            _frames[player] = frame;
            Run(DeliverySeconds);
        }
    }
}
