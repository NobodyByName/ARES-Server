using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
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

    /// <summary>What stops a player who holds an interaction.</summary>
    public enum HoldEnding
    {
        /// <summary>They die.</summary>
        Death,

        /// <summary>They go down.</summary>
        Knockdown,

        /// <summary>They are stunned.</summary>
        Stun,
    }

    [Fact]
    public void A_raid_without_the_condition_has_no_antennas()
    {
        Raiders raid = new(condition: false);
        Assert.Null(raid.First.Raid.Bunker);
        Assert.Null(raid.First.Raid.Downloads);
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
        raid.StandAt(player, idle.Spot.Location);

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
        raid.StandAt(player, player.Raid.Bunker!.Antennas[1].Spot.Location);
        raid.Press(player, request);
        raid.Run(2);
        raid.Move(player);
        raid.Run(0.3);
        Assert.Equal(CurrentInteractionState.Idle, player.Raid.Bunker.Antennas[1].Request);
        Assert.StartsWith("ready=4 activated=0 opened=False completed=0 cancelled=1", player.Channels.Bunker, StringComparison.Ordinal);
        Assert.Equal(0, player.Raid.Arcs.WavesPending);

        raid.Run(1);
        raid.Press(player, request);
        raid.Run(0.5);
        Assert.Equal(CurrentInteractionState.Ongoing, player.Raid.Bunker.Antennas[1].Request);
    }

    [Fact]
    public void An_antenna_or_a_console_out_of_reach_does_nothing()
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        Vector3D antenna = world.Bunker!.Antennas[0].Spot.Location;
        raid.StandAt(player, antenna with { X = antenna.X + 400 });
        raid.Press(player, HiddenBunkerCatalog.Interaction(0, BunkerAntennaRole.Request));
        raid.Run(1);
        Assert.Null(world.Bunker.Antennas[0].Hold);

        // Near enough for a download to go on, but not to start one.
        Vector3D console = AtConsole(raid, player).Points[0].Location;
        raid.StandAt(player, console with { X = console.X + 400 });
        raid.Press(player, world.DownloadCatalog!.Interaction(0, BunkerDownloadRole.Start));
        raid.Run(1);
        Assert.Null(world.Downloads!.Consoles[0].Hold);
        raid.StandAt(player, console);
        raid.Press(player, world.DownloadCatalog.Interaction(0, BunkerDownloadRole.Start));
        raid.Run(1);
        Assert.NotNull(world.Downloads.Consoles[0].Hold);
    }

    [Theory]
    [InlineData(HoldEnding.Death)]
    [InlineData(HoldEnding.Knockdown)]
    [InlineData(HoldEnding.Stun)]
    public void A_player_who_is_stopped_lets_go(HoldEnding ending)
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        HiddenBunkerStates bunker = player.Raid.Bunker!;
        raid.StandAt(player, bunker.Antennas[0].Spot.Location);
        raid.Press(player, HiddenBunkerCatalog.Interaction(0, BunkerAntennaRole.Request));
        raid.Run(1);
        Assert.NotNull(bunker.Antennas[0].Hold);
        raid.Stop(player, ending);
        raid.Run(0.5);
        Assert.Equal(CurrentInteractionState.Idle, bunker.Antennas[0].Request);
        Assert.StartsWith("ready=4 activated=0 opened=False completed=0 cancelled=1", player.Channels.Bunker, StringComparison.Ordinal);
        Assert.Equal(LastInteractionEvent.Failed, player.Member.Motion!.Interaction?.Event);
    }

    [Theory]
    [InlineData(HoldEnding.Knockdown)]
    [InlineData(HoldEnding.Stun)]
    public void A_hold_that_succeeded_just_before_the_player_is_stopped_ends_as_such(HoldEnding ending)
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        HiddenBunkerStates bunker = world.Bunker!;
        raid.StandAt(player, bunker.Antennas[0].Spot.Location);
        raid.Press(player, HiddenBunkerCatalog.Interaction(0, BunkerAntennaRole.Request));
        raid.Run(1);
        raid.RunTo(bunker.Interaction(BunkerAntennaRole.Request).EndsAt(bunker.Antennas[0].Hold!.Value.PressedAt));
        Assert.Equal(BunkerAntennaState.ConnectionRequested, bunker.Antennas[0].State);

        // No packet of the player arrives before they are stopped, so their own side of the hold is still running.
        Assert.StartsWith("ready=4 activated=0 opened=False completed=0 cancelled=0", player.Channels.Bunker, StringComparison.Ordinal);
        raid.Stop(player, ending);
        raid.ServeWithoutInput(player);
        Assert.StartsWith("ready=4 activated=0 opened=False completed=1 cancelled=0", player.Channels.Bunker, StringComparison.Ordinal);

        // The others see it with the character's next frames.
        raid.Run(0.5);
        Assert.Equal(LastInteractionEvent.Succeeded, player.Member.Motion!.Interaction?.Event);
    }

    [Fact]
    public void A_player_who_disconnects_leaves_the_antenna_to_the_others()
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        ScriptedPlayer other = raid.Join(43);
        HiddenBunkerStates bunker = player.Raid.Bunker!;
        ulong request = HiddenBunkerCatalog.Interaction(0, BunkerAntennaRole.Request);
        raid.StandAt(player, bunker.Antennas[0].Spot.Location);
        raid.StandAt(other, bunker.Antennas[0].Spot.Location);
        raid.Press(other, request);
        raid.Run(1);
        Assert.Equal(43, bunker.Antennas[0].Hold?.Player);
        raid.Disconnect(other);
        Assert.Null(bunker.Antennas[0].Hold);
        raid.Press(player, request);
        raid.Run(1);
        Assert.Equal(player.Member.Id, bunker.Antennas[0].Hold?.Player);
    }

    [Fact]
    public void Of_two_players_who_press_at_once_one_holds_the_antenna()
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        ScriptedPlayer other = raid.Join(43);
        HiddenBunkerStates bunker = player.Raid.Bunker!;
        ulong request = HiddenBunkerCatalog.Interaction(0, BunkerAntennaRole.Request);
        raid.StandAt(player, bunker.Antennas[0].Spot.Location);
        raid.StandAt(other, bunker.Antennas[0].Spot.Location);
        raid.Press(player, request);
        raid.Press(other, request);
        raid.Run(0.5);
        Assert.Equal(player.Member.Id, bunker.Antennas[0].Hold?.Player);

        // The other one moves on, which stops nothing.
        raid.Move(other);
        raid.Run(bunker.Interaction(BunkerAntennaRole.Request).EndsAt(0));
        Assert.Equal(BunkerAntennaState.ConnectionRequested, bunker.Antennas[0].State);
        Assert.StartsWith("ready=4 activated=0 opened=False completed=1 cancelled=0", player.Channels.Bunker, StringComparison.Ordinal);
        Assert.StartsWith("ready=4 activated=0 opened=False completed=0 cancelled=0", other.Channels.Bunker, StringComparison.Ordinal);
    }

    [Fact]
    public void The_raids_end_stops_a_hold()
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        HiddenBunkerStates bunker = player.Raid.Bunker!;
        raid.StandAt(player, bunker.Antennas[0].Spot.Location);
        raid.Press(player, HiddenBunkerCatalog.Interaction(0, BunkerAntennaRole.Request));
        raid.Run(1);
        Assert.NotNull(bunker.Antennas[0].Hold);

        // With no time left the extraction points shut down, and whoever is still there dies.
        Assert.True(player.Operator.SetTimeLeft(0));
        raid.Run(20);
        Assert.True(player.Member.Vitals.IsDead);
        Assert.Equal((BunkerAntennaState.Idle, CurrentInteractionState.Idle, 0),
            (bunker.Antennas[0].State, bunker.Antennas[0].Request, player.Raid.Arcs.WavesPending));
        Assert.StartsWith("ready=4 activated=0 opened=False completed=0 cancelled=1", player.Channels.Bunker, StringComparison.Ordinal);
    }

    [Fact]
    public void Four_antennas_open_the_bunker_and_everyone_is_told()
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        HiddenBunkerStates bunker = world.Bunker!;
        BunkerRelay relay = world.GameData.Map.HiddenBunker!.Relay;
        // The ARCs the antennas bring leave a vanished player alone.
        player.Member.Vanished = true;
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
    public void A_download_runs_while_someone_is_near_and_its_squad_gets_the_data_once()
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        ScriptedPlayer other = raid.Join(43);
        // The Fireballs it brings leave a vanished player alone.
        player.Member.Vanished = true;
        BunkerDownloads downloads = AtConsole(raid, player);
        other.ReportVisible((downloads.Points[0].Cell, true, false));
        raid.Run(1);
        Assert.Equal((8, 8), (player.Channels.ConsolesReady, other.Channels.ConsolesReady));
        int channel = world.Channels.BunkerConsoles.Channel(0);
        Assert.Single(player.Sent, bunch => bunch.Channel == channel && bunch.Opened);

        raid.Press(player, world.DownloadCatalog!.Interaction(0, BunkerDownloadRole.Start));
        raid.Run(downloads.Start.EndsAt(0) + 0.5);
        BunkerConsole downloading = world.Downloads!.Consoles[0];
        Assert.Equal(BunkerDownloadState.Download, downloading.State);
        raid.RunTo(downloading.ChangedAt + downloads.DownloadSeconds + 0.5);
        BunkerConsole done = world.Downloads.Consoles[0];
        int popups = player.Member.Experience.PopupsEnd;
        Assert.Equal(BunkerDownloadState.RetrieveData, done.State);
        Assert.All([player, other], one => Assert.Equal(1, Count(one, world.DownloadCatalog.UpdateBunch(0, channel, downloading, done)!)));

        Assert.Equal(popups + 1, player.Member.Experience.PopupsEnd);
        ulong[] interactions = [.. Enum.GetValues<BunkerDownloadRole>().Select(role => world.DownloadCatalog.Interaction(0, role))];
        raid.Press(player, interactions[(int)BunkerDownloadRole.Retrieve]);
        raid.Run(downloads.Retrieve.EndsAt(0) + 0.5);
        Assert.True(world.Downloads.Consoles[0].Retrieved);
        Assert.Equal((1, 0), (Count(player, Barred(player, interactions)), Count(other, Barred(other, interactions))));
        Assert.EndsWith("consoles=8 retrieved=1", player.Channels.Bunker, StringComparison.Ordinal);
    }

    [Fact]
    public void Every_download_brings_fireballs_that_land_at_its_console()
    {
        Raiders raid = new(solid: true);
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        player.Member.Vanished = true;
        List<string> problems = [];
        for (int console = 0; console < world.Downloads!.Consoles.Count; console++)
        {
            BunkerDownloads downloads = AtConsole(raid, player, console);
            int before = world.Arcs.All.Count;
            raid.Press(player, world.DownloadCatalog!.Interaction(console, BunkerDownloadRole.Start));
            raid.Run(downloads.Start.EndsAt(0) + world.GameData.HiddenBunker.MaxDelaySeconds + 1);
            WorldArc[] fireballs = [.. world.Arcs.All.Skip(before).Where(arc => arc.Class == Arcs.Fireball)];
            double height = downloads.Points[console].Location.Z;
            double[] above = [.. fireballs.Select(arc => arc.Location.Z - height)];
            // On the floor or on something low there.
            if (fireballs.Length is < 2 or > 3 || above.Any(gap => gap is < 0 or > 200))
            {
                problems.Add($"console {console}: {fireballs.Length} Fireballs, {string.Join(", ", above.Select(gap => $"{gap:0}"))} cm above it");
            }
        }

        Assert.Empty(problems);
    }

    [Fact]
    public void A_download_fails_once_nobody_is_near()
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        BunkerDownloads downloads = AtConsole(raid, player);
        raid.Press(player, world.DownloadCatalog!.Interaction(0, BunkerDownloadRole.Start));
        raid.Run(downloads.Start.EndsAt(0) + 5);
        Assert.Equal(BunkerDownloadState.Download, world.Downloads!.Consoles[0].State);
        raid.StandAt(player, player.Member.Spawn.Location);
        Assert.Equal((BunkerDownloadState.Reboot, false), (world.Downloads.Consoles[0].State, world.Downloads.Consoles[0].Retrieved));
    }

    [Fact]
    public void The_character_of_a_disconnected_player_keeps_a_download_going_while_it_lives()
    {
        Raiders raid = new();
        RaidWorld world = raid.First.Raid;
        ScriptedPlayer player = raid.Join(43);
        // The Fireballs leave a vanished player alone.
        player.Member.Vanished = true;
        BunkerDownloads downloads = AtConsole(raid, player);
        raid.Press(player, world.DownloadCatalog!.Interaction(0, BunkerDownloadRole.Start));
        raid.Run(downloads.Start.EndsAt(0) + 1);
        raid.Disconnect(player);
        raid.Run(20);
        Assert.Equal(BunkerDownloadState.Download, world.Downloads!.Consoles[0].State);
        Assert.True(player.Member.Vitals.Kill());
        raid.Run(0.5);
        Assert.Equal(BunkerDownloadState.Reboot, world.Downloads.Consoles[0].State);
    }

    [Fact]
    public void A_player_who_joins_during_a_download_gets_the_console_as_it_is()
    {
        Raiders raid = new();
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        player.Member.Vanished = true;
        BunkerDownloads downloads = AtConsole(raid, player);
        raid.Press(player, world.DownloadCatalog!.Interaction(0, BunkerDownloadRole.Start));
        raid.Run(downloads.Start.EndsAt(0) + 5);

        ScriptedPlayer late = raid.Join(43);
        late.ReportVisible((downloads.Points[0].Cell, true, false));
        raid.Run(1);
        BunkerConsole downloading = world.Downloads!.Consoles[0];
        Assert.Equal(BunkerDownloadState.Download, downloading.State);
        int channel = world.Channels.BunkerConsoles.Channel(0);
        ChannelBunch open = Assert.Single(late.Sent, bunch => bunch.Channel == channel && bunch.Opened);
        Assert.Equal(world.DownloadCatalog.OpenBunch(0, channel, open.Sequence!.Value, downloading).Payload, open.Payload);

        raid.RunTo(downloading.ChangedAt + downloads.DownloadSeconds + 0.5);
        Assert.Equal(1, Count(late, world.DownloadCatalog.UpdateBunch(0, channel, downloading, world.Downloads.Consoles[0])!));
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

    // Opens the bunker, whose locked rooms burn whoever is inside, and puts a player at a console, with its level.
    private static BunkerDownloads AtConsole(Raiders raid, ScriptedPlayer player, int console = 0)
    {
        MapData map = player.Raid.GameData.Map;
        BunkerDownloads downloads = map.HiddenBunker!.Downloads;
        player.Raid.DoorStates.UnlockEntrance(map.Doors.ToList().FindIndex(door => door.Cell == map.HiddenBunker.Relay.DoorCell && door.Actor == map.HiddenBunker.Relay.Door));
        raid.StandAt(player, downloads.Points[console].Location);
        player.ReportVisible((downloads.Points[console].Cell, true, false));
        raid.Run(1);
        return downloads;
    }

    private static ChannelBunch Barred(ScriptedPlayer player, ulong[] interactions) =>
        Bunches.Actor(ChannelLayout.Pawn, player.Raid.State.InteractorBarred(player.Player, interactions).Write);

    private static int Channel(ScriptedPlayer player, int antenna) => player.Raid.Channels.BunkerDevices.Channel(antenna);

    private static ChannelBunch Told(ScriptedPlayer player, BunkerDirection? antenna) =>
        Bunches.Actor(ChannelLayout.Controller, player.Raid.State.BunkerAnnounced(player.Player, antenna).Write);

    private static int Count(ScriptedPlayer player, ChannelBunch expected) => player.Sent.Count(bunch =>
        bunch.Channel == expected.Channel && bunch.PayloadBits == expected.PayloadBits && bunch.Payload.AsSpan().SequenceEqual(expected.Payload));

    // Players of one raid on the map with the bunker, whose inputs and services go on together.
    private sealed class Raiders
    {
        private readonly Dictionary<ScriptedPlayer, uint> _frames = [];
        private readonly Dictionary<ScriptedPlayer, Vector3D> _places = [];
        private readonly List<ScriptedPlayer> _players = [];
        private double _now = 100;

        public Raiders(bool condition = true, bool solid = false)
        {
            RealGameData.Require();
            Assert.SkipWhen(s_raid.Value is null, "the game data has no map with a Hidden Bunker");
            First = new ScriptedPlayer(gameData: s_raid.Value, collision: solid ? Collision(s_raid.Value.Map.WorldName) : null, condition: condition ? RealGameData.Data.MapConditions[Condition] : null);
            Enter(First);
        }

        public ScriptedPlayer First { get; }

        private static MapCollision Collision(string map) => MapCollisionLoader.Load(RealGameData.Directory, map, out string? problem) ?? throw new InvalidOperationException(problem);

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
            player.Input(frame, frame + 3, target, focus: target, position: _places[player]);
            player.Input(frame, frame + 6, position: _places[player]);
            _frames[player] = frame + 6;
        }

        public void Move(ScriptedPlayer player)
        {
            uint frame = _frames[player];
            player.Input(frame, frame + 3, position: _places[player], forward: 127);
            _frames[player] = frame + 3;
        }

        public void StandAt(ScriptedPlayer player, Vector3D place)
        {
            Assert.Equal(AdminRefusal.None, player.Channels.Teleport(place, 0));
            Run(0.2);
            _places[player] = place;
            Run(0.5);
            Assert.False(player.Channels.TeleportPending);
        }

        // Has something happen to a player that ends what they do.
        public void Stop(ScriptedPlayer player, HoldEnding ending) => Assert.True(ending switch
        {
            HoldEnding.Death => player.Member.Vitals.Kill(),
            HoldEnding.Knockdown => player.Member.Vitals.Down(),
            _ => player.Member.Electrification.Electrify(World),
        });

        // One tick in which nothing arrives from the player.
        public void ServeWithoutInput(ScriptedPlayer player)
        {
            _now += Tick;
            player.Service(_now);
        }

        // Ends a player's connection; their character stays where it is.
        public void Disconnect(ScriptedPlayer player)
        {
            _players.Remove(player);
            player.Channels.Closed();
        }

        // Requests an antenna's connection, waits for it and activates the antenna.
        public void Activate(ScriptedPlayer player, int antenna)
        {
            HiddenBunker bunker = player.Raid.GameData.Map.HiddenBunker!;
            StandAt(player, player.Raid.Bunker!.Antennas[antenna].Spot.Location);
            Press(player, HiddenBunkerCatalog.Interaction(antenna, BunkerAntennaRole.Request));
            Run(bunker.Request.EndsAt(0) + bunker.RequestSeconds + 1);
            Press(player, HiddenBunkerCatalog.Interaction(antenna, BunkerAntennaRole.Activate));
            // The character has to have finished before it can be moved to the next antenna.
            Run(bunker.Activation.EndsAt(0) + PlayerChannels.BreachEndingSeconds + 0.5);
            Assert.Equal(BunkerAntennaState.Activated, player.Raid.Bunker.Antennas[antenna].State);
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
                    player.Input(frame, frame + 3, position: _places[player]);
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
            _places[player] = player.Member.Spawn.Location;
            _frames[player] = frame;
            Run(DeliverySeconds);
        }
    }
}
