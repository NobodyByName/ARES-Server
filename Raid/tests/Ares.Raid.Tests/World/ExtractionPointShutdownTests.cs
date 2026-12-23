using Ares.Common.Game;
using Ares.Common.Game.Content;
using Ares.Common.Game.Inventory;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

public sealed class ExtractionPointShutdownTests
{
    // The scripted player's clock when it joins, which starts the raid.
    private const double Start = 100;

    // The raid clock at which players see their time reach zero.
    private static double DisplayedEnd => Start + Round.MaxSessionLength - Round.GracePeriod;

    private static RoundConfiguration Round => TestGameData.Dam.Rounds[0];

    private static double ShutdownSeconds => TestGameData.Elevator.Settings.ShutdownMaxExtractionSeconds;

    private static double DoorsSeconds => TestGameData.Elevator.DoorsSeconds;

    // Seconds from a call to the doors opening.
    private static double ComesIn => TestGameData.CallSeconds + TestGameData.Raid.Settings.ExtractionReadySeconds;

    [Theory]
    [InlineData(95, 900, new[] { 0.0, 300, 600, 900 })]
    [InlineData(150, 900, new[] { 0.0, 281.666667, 563.333333, 845 })]
    [InlineData(95, 1500, new[] { 0.0, 100, 200, 300 })]
    [InlineData(95, 5000, new[] { 0.0, 0, 0, 0 })]
    public void The_first_elevator_shuts_down_at_the_rounds_time_and_the_last_one_when_the_time_is_up(double grace, double first, double[] expected)
    {
        IReadOnlyList<ExtractionPoint> points = [.. new ScriptedPlayer().Raid.Extraction.Points.Take(4)];
        RaidTimer timer = new(TestGameData.Dam.Rounds[0] with { MaxSessionLength = 1895, GracePeriod = grace });
        ExtractionPointShutdowns shutdowns = new(points, new ExtractionStates(points, TestGameData.Raid.Settings), timer, first, 7);
        Assert.Equal(expected, shutdowns.All.Select(shutdown => Math.Round(shutdown.TimeLeft, 6)));
        Assert.Equal(points.Select(point => point.Index), shutdowns.All.Select(shutdown => shutdown.Point.Index).Order());
    }

    [Fact]
    public void A_round_can_leave_only_some_points_in_service()
    {
        IReadOnlyList<ExtractionPoint> points = new ScriptedPlayer().Raid.Extraction.Points;
        RaidTimer timer = new(TestGameData.Dam.Rounds[0]);
        (ExtractionPointShutdowns shutdowns, ExtractionStates states) = Shutdowns(2, 3);
        int[] open = [.. shutdowns.All.Select(shutdown => shutdown.Point.Index)];

        Assert.Equal(2, open.Length);
        Assert.All(points, point => Assert.Equal(open.Contains(point.Index) ? ExtractionState.Closed : ExtractionState.Disabled, states.Get(point.Index).State));
        Assert.Equal(open, Shutdowns(2, 3).Shutdowns.All.Select(shutdown => shutdown.Point.Index));
        Assert.True(Enumerable.Range(0, 20).Select(seed => string.Join(' ', Shutdowns(2, seed).Shutdowns.All.Select(shutdown => shutdown.Point.Index).Order())).Distinct().Count() > 1);

        // The raid is over once those in service are gone, and more points than the map has are all of them.
        shutdowns.Advance(0, 100);
        Assert.True(shutdowns.Over);
        Assert.Equal(points.Count, Shutdowns(points.Count + 1, 3).Shutdowns.All.Count);
        return;

        (ExtractionPointShutdowns Shutdowns, ExtractionStates States) Shutdowns(int inService, int seed)
        {
            ExtractionStates drawn = new(points, TestGameData.Raid.Settings);
            return (new ExtractionPointShutdowns(points, drawn, timer, 900, seed, inService: inService), drawn);
        }
    }

    [Fact]
    public void The_order_is_drawn_for_each_raid()
    {
        IReadOnlyList<ExtractionPoint> points = new ScriptedPlayer().Raid.Extraction.Points;
        RaidTimer timer = new(TestGameData.Dam.Rounds[0]);
        Assert.Equal(Order(5), Order(5));
        Assert.True(Enumerable.Range(0, 20).Select(Order).Distinct().Count() > 1);
        Assert.False(new ExtractionPointShutdowns([], new ExtractionStates([], TestGameData.Raid.Settings), timer, 900, 1).Over);
        return;

        string Order(int seed) => string.Join(' ', new ExtractionPointShutdowns(points, new ExtractionStates(points, TestGameData.Raid.Settings), timer, 900, seed)
            .All.Select(shutdown => shutdown.Point.Index));
    }

    [Fact]
    public void An_elevator_nobody_called_is_disabled_at_its_time_for_the_rest_of_the_raid()
    {
        ScriptedPlayer session = Playing();
        ExtractionPointShutdown first = session.Raid.Shutdowns.All[^1];
        double at = DisplayedEnd - first.TimeLeft;
        session.Raid.Tick(at - 0.1);
        Assert.Equal(ExtractionState.Closed, State(session, first).State);

        session.Raid.Tick(at);
        double world = session.Raid.WorldSeconds(at);
        Assert.Equal(new ExtractionPointState(ExtractionState.Disabled, world) { ShutAt = world }, State(session, first));
        Assert.All(State(session, first).Buttons(first.Point.Model), button => Assert.Equal(CurrentInteractionState.Disabled, button));
        Assert.Null(session.Raid.ExtractionStates.Call(first.Point.Index, TestGameData.CallButton, session.Principal.UserId, world + 1));
        Assert.All(session.Raid.Shutdowns.All.SkipLast(1), other => Assert.Equal(ExtractionState.Closed, State(session, other).State));

        // More time left does not bring it back.
        Assert.True(session.Raid.Timer.SetDisplayedTimeLeft(at, first.TimeLeft + 300));
        session.Raid.Tick(at + 1);
        Assert.Equal(ExtractionState.Disabled, State(session, first).State);
    }

    [Fact]
    public void An_elevator_called_before_its_shutdown_still_comes_and_leaves()
    {
        ExtractionStates states = new(TestGameData.ExtractionPoints(TestGameData.Elevator, 1), TestGameData.Raid.Settings);
        Assert.NotNull(states.Call(0, TestGameData.CallButton, 42, 10));
        states.ShutDown(0, 10.1);
        double ready = 10 + ComesIn;
        states.Advance(ready);
        ExtractionPointState open = states.Get(0);
        Assert.Equal((ExtractionState.Ready, ready), (open.State, open.ChangedAt!.Value));

        double stays = Math.Min(ShutdownSeconds, TestGameData.Raid.Settings.ExtractionSeconds);
        Assert.Equal(new ExtractionTimer(ready, stays + DoorsSeconds), open.Timer(TestGameData.Elevator, TestGameData.Raid.Settings));
        states.Advance(ready + stays - 0.1);
        Assert.Equal(ExtractionState.Ready, states.Get(0).State);
        states.Advance(ready + stays + DoorsSeconds, _ => [42]);
        Assert.Equal((ExtractionState.Disabled, ready + stays + DoorsSeconds), (states.Get(0).State, states.Get(0).ChangedAt!.Value));
        Assert.Equal([42], states.Departure(0)!.Players);
        Assert.Null(states.Call(0, TestGameData.CallButton, 42, ready + 200));
    }

    [Fact]
    public void An_elevator_that_is_ready_when_it_shuts_down_leaves_soon_after()
    {
        ExtractionStates states = new(TestGameData.ExtractionPoints(TestGameData.Elevator, 1), TestGameData.Raid.Settings with { ExtractionSeconds = 100 });
        states.Call(0, TestGameData.CallButton, 42, 0);
        states.Advance(ComesIn);
        states.ShutDown(0, ComesIn + 20);
        states.Advance(ComesIn + 20 + ShutdownSeconds - 0.1);
        Assert.Equal(ExtractionState.Ready, states.Get(0).State);
        states.Advance(ComesIn + 20 + ShutdownSeconds);
        Assert.Equal((ExtractionState.Closing, ComesIn + 20 + ShutdownSeconds), (states.Get(0).State, states.Get(0).ChangedAt!.Value));
    }

    [Fact]
    public void Clients_get_every_elevators_shutdown_time_once()
    {
        ScriptedPlayer session = Playing();
        ValueCodec values = new(GameReplication.Catalog, [], session.Raid.Extraction.Points.ToDictionary(point => point.Guid, point => point.ActorClass));
        PropertyLayout layout = new(GameReplication.Catalog, ClassPaths.ExtractionPointInfoComponent);
        ChannelBunch bunch = Assert.Single(session.Sent, bunch => bunch is { Channel: ChannelLayout.GameState, Opened: false, PackageExports: false } && IsComponent(bunch));
        StableSubobjectContent content = StableSubobjectContent.Read(new BitReader(bunch.Payload, bunch.PayloadBits));
        Assert.Equal(session.Raid.State.ShutdownInfo, content.Guid);
        Assert.Contains(session.Sent[..session.Sent.IndexOf(bunch)], named => named.PackageExports
            && ObjectExports.Read(new BitReader(named.Payload, named.PayloadBits)).Roots.Contains(content.Guid));

        IReadOnlyList<object?> list = Assert.IsType<IReadOnlyList<object?>>(
            new PropertyCodec(values).Decode(layout, content.Content, swapActorRoles: false)[PropertyNames.ExtractionPointInfoList], exactMatch: false);
        Assert.Equal(
            session.Raid.Shutdowns.All.Select(shutdown => ((object?)shutdown.Point.Guid, (object?)shutdown.TimeLeft)),
            list.Select(item => (Dictionary<string, object?>)item!).Select(item => (item[PropertyNames.ExtractionPoint], item[PropertyNames.TimeLeftAfterShutdown])));
    }

    [Fact]
    public void Each_shutdown_is_announced_once_ahead_of_time()
    {
        ScriptedPlayer session = Playing();
        List<string> expected = [];
        foreach (ExtractionPointShutdown shutdown in session.Raid.Shutdowns.All.Reverse())
        {
            double at = DisplayedEnd - shutdown.WarnedAt;
            session.Service(at - 0.1);
            Assert.Equal(expected, Warnings(session));

            // The first service names the component and the sound to the client, the next one calls it.
            session.Service(at);
            session.Service(at + 0.1);
            session.Service(at + 0.2);
            expected.Add(shutdown.Point.Placement.TitleKey);
            Assert.Equal(expected, Warnings(session));
        }
    }

    [Fact]
    public void The_warning_carries_the_rounds_sound()
    {
        const ulong Sound = 3;
        ScriptedPlayer session = Playing();
        StableSubobjectContent content = session.Raid.State.ShutdownWarned(session.Player, session.Raid.Shutdowns.All[0], Sound);
        Dictionary<string, object?> data = Data(session, content, new Dictionary<ulong, string> { [Sound] = WorldImports.SoundClass(session.Raid.State.Replication.Catalog) });
        Assert.Equal(Sound, data[PropertyNames.Audio]);
        Assert.Equal(TestGameData.Dam.Rounds[0].ExtractionShutdownSound is not null, session.Raid.ShutdownSound != 0);
    }

    [Fact]
    public void The_raid_ends_with_its_time_when_nobody_called_the_last_elevator()
    {
        ScriptedPlayer session = Playing();
        session.Raid.Tick(DisplayedEnd - 0.1);
        Assert.False(session.Member.Vitals.IsDead);
        session.Raid.Tick(DisplayedEnd);
        Assert.True(session.Raid.Shutdowns.Over);
        Assert.Equal(PlayerDeathCause.TimeExpired, session.Member.Vitals.Death?.Cause);
        Assert.Equal(RaidOutcomes.Lost, session.Member.End?.Outcome);
    }

    [Fact]
    public void The_time_since_the_last_elevator_is_gone_counts_from_then()
    {
        IReadOnlyList<ExtractionPoint> points = new ScriptedPlayer().Raid.Extraction.Points;
        RaidTimer timer = new(TestGameData.Dam.Rounds[0]);
        ExtractionPointShutdowns shutdowns = new(points, new ExtractionStates(points, TestGameData.Raid.Settings), timer, 900, 7);
        shutdowns.Advance(1, 50);
        Assert.Null(shutdowns.OverFor(50));
        shutdowns.Advance(0, 51);
        Assert.Equal(0, shutdowns.OverFor(51));
        shutdowns.Advance(-2, 53);
        Assert.Equal(2, shutdowns.OverFor(53));
    }

    [Fact]
    public void Whoever_is_left_dies_the_contents_delay_after_the_last_elevator_is_gone()
    {
        string directory = Path.Combine(Path.GetTempPath(), "ares-raid-end-" + Guid.NewGuid().ToString("N"));
        try
        {
            ShippedContent.CopyTo(directory);
            string file = Path.Combine(directory, AresContent.DistantLandingsFile);
            File.WriteAllText(file, File.ReadAllText(file).Replace("\"deathDelaySeconds\": 0", "\"deathDelaySeconds\": 4", StringComparison.Ordinal));
            ScriptedPlayer session = Playing(gameData: new RaidGameData(TestGameData.Data, TestGameData.Dam, AresContent.Load(directory)));
            session.Raid.Tick(DisplayedEnd);
            Assert.True(session.Raid.Shutdowns.Over);
            session.Raid.Tick(DisplayedEnd + 3.9);
            Assert.False(session.Member.Vitals.IsDead);
            session.Raid.Tick(DisplayedEnd + 4);
            Assert.Equal(PlayerDeathCause.TimeExpired, session.Member.Vitals.Death?.Cause);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void A_raid_can_start_as_if_it_had_already_run()
    {
        const int Elapsed = 1200;
        double full = Round.MaxSessionLength - Round.GracePeriod;
        ScriptedPlayer session = new(gameData: new RaidGameData(TestGameData.Data, TestGameData.Dam, ShippedContent.Value, RaidSettings.Default with { StartElapsedSeconds = Elapsed }));
        Assert.Equal(Elapsed, session.Raid.WorldSeconds(Start));
        Assert.Equal(full - Elapsed, session.Raid.Timer.DisplayedTimeLeft(Start));
        session.Raid.Tick(Start);
        Assert.Equal(0, session.Raid.Landings.BeganAt);
        Assert.All(session.Raid.Shutdowns.All, shutdown =>
            Assert.Equal(shutdown.TimeLeft >= full - Elapsed, State(session, shutdown).State == ExtractionState.Disabled));
        Assert.Contains(session.Raid.Shutdowns.All, shutdown => State(session, shutdown).State == ExtractionState.Disabled);
        Assert.Empty(session.Raid.Landings.Starts);

        // The end comes at its time, and the raid's displayed time is the most that can be gone.
        Assert.False(session.Raid.Timer.Expired(Start + full - Elapsed));
        ScriptedPlayer last = new(gameData: new RaidGameData(TestGameData.Data, TestGameData.Dam, ShippedContent.Value,
            RaidSettings.Default with { StartElapsedSeconds = RaidSettings.MaxStartElapsedSeconds }));
        Assert.InRange(last.Raid.Timer.DisplayedTimeLeft(Start), 0, full);
    }

    [Fact]
    public void The_raid_goes_on_until_a_called_last_elevator_has_left_and_whoever_it_takes_survives()
    {
        ScriptedPlayer session = Playing(raid => Inside(raid.Shutdowns.All[0].Point));
        ScriptedPlayer late = new(session, 43);
        late.Possess();
        ExtractionPoint last = session.Raid.Shutdowns.All[0].Point;
        double calledAt = DisplayedEnd - 1;
        late.Settle(30, calledAt - 1);
        session.Raid.Tick(calledAt);
        Assert.Equal([session.Principal.UserId], session.Raid.PlayersInside(last.Index));
        Assert.NotNull(session.Raid.ExtractionStates.Call(last.Index, TestGameData.CallButton, session.Principal.UserId, session.Raid.WorldSeconds(calledAt)));

        double left = calledAt + ComesIn + Math.Min(ShutdownSeconds, TestGameData.Raid.Settings.ExtractionSeconds) + DoorsSeconds;
        foreach (double time in (double[])[DisplayedEnd, calledAt + ComesIn, left - 0.1])
        {
            session.Raid.Tick(time);
            session.Service(time);
            Assert.False(session.Raid.Shutdowns.Over);
            Assert.False(session.Member.Vitals.IsDead || late.Member.Vitals.IsDead);
        }

        // The elevator has left: the player inside is out, the one still in the raid is not.
        session.Raid.Tick(left + 0.01);
        session.Service(left + 0.01);
        session.Raid.Tick(left + 0.05);
        Assert.True(session.Raid.Shutdowns.Over);
        Assert.False(session.Member.Vitals.IsDead);
        Assert.Equal(RaidOutcomes.Extracted, session.Member.End?.Outcome);
        Assert.Equal(PlayerDeathCause.TimeExpired, late.Member.Vitals.Death?.Cause);
    }

    // A player in the raid, standing where they spawned or at a given place, who has every elevator.
    private static ScriptedPlayer Playing(Func<RaidWorld, Vector3D>? position = null, RaidGameData? gameData = null)
    {
        ScriptedPlayer session = new(gameData: gameData);
        session.Possess();
        foreach (double at in (double[])[100.0, 106.0, 121.0, 121.5, 122.0, 122.5, 123.0, 123.5, 124.0])
        {
            session.Service(at);
        }

        session.Settle(30, 125, position?.Invoke(session.Raid));
        return session;
    }

    private static ExtractionPointState State(ScriptedPlayer session, ExtractionPointShutdown shutdown) => session.Raid.ExtractionStates.Get(shutdown.Point.Index);

    private static Vector3D Inside(ExtractionPoint point)
    {
        Vector3D offset = point.Placement.Rotation.Rotate(TestGameData.Elevator.ZoneLocation);
        return new Vector3D(point.Placement.Location.X + offset.X, point.Placement.Location.Y + offset.Y, point.Placement.Location.Z + offset.Z);
    }

    // Whether an actor channel's bunch starts with content of one of the actor's components named by its path.
    private static bool IsComponent(ChannelBunch bunch)
    {
        BitReader reader = new(bunch.Payload, bunch.PayloadBits);
        reader.ReadBit();
        return !reader.ReadBit() && NetGuid.Read(reader) != 0 && reader.ReadBit();
    }

    private static Dictionary<string, object?> Data(ScriptedPlayer session, StableSubobjectContent content, Dictionary<ulong, string> sounds)
    {
        (string function, Dictionary<string, object?> parameters) = session.Raid.State.Replication.Calls(sounds)
            .ReadCall(ClassPaths.GameModeAnnouncementComponent, content.Content, RpcDirection.Client);
        Assert.Equal(FunctionNames.ClientOnWorldActivityAnnouncement, function);
        return Assert.IsType<IReadOnlyDictionary<string, object>>(parameters[PropertyNames.AnnouncementData], exactMatch: false)
            .ToDictionary(pair => pair.Key, object? (pair) => pair.Value);
    }

    // The elevators the client was warned about, by their title.
    private static List<string> Warnings(ScriptedPlayer session)
    {
        List<string> warnings = [];
        foreach (ChannelBunch bunch in session.Sent.Where(bunch => bunch is { Channel: ChannelLayout.Controller, Opened: false, PackageExports: false } && IsComponent(bunch)))
        {
            StableSubobjectContent content = StableSubobjectContent.Read(new BitReader(bunch.Payload, bunch.PayloadBits));
            RpcCodec calls = session.Raid.State.Replication.Calls();
            if (content.Guid != session.Player.Announcements
                || calls.ReadFields(ClassPaths.GameModeAnnouncementComponent, content.Content, RpcDirection.Client)[0].Field.Name != FunctionNames.ClientOnWorldActivityAnnouncement)
            {
                continue;
            }

            Dictionary<string, object?> data = Data(session, content, session.Raid.ShutdownSound == 0 ? []
                : new Dictionary<ulong, string> { [session.Raid.ShutdownSound] = WorldImports.SoundClass(session.Raid.State.Replication.Catalog) });
            Assert.Equal(
                (10.0, 90.0, session.Raid.ShutdownSound, true, true),
                (data[PropertyNames.DisplayTime], data[PropertyNames.Eta], data[PropertyNames.Audio], data[PropertyNames.PlayDialogue], data[PropertyNames.DisplayTimeInSeconds]));
            Assert.Equal((new GameplayTag(ExtractionShutdowns.WarningTag), new GameplayTag("")), (data[PropertyNames.Tag], data[PropertyNames.AdditionalTag]));
            Assert.Equal(ExtractionShutdowns.WarningTitle, data[PropertyNames.Title]);
            OrderedFormatText text = Assert.IsType<OrderedFormatText>(data[PropertyNames.TextFormat]);
            string title = Assert.IsType<StringTableText>(text.Arguments[0]).Key;
            Assert.Equal(ExtractionShutdowns.WarningText(title), text);
            warnings.Add(title);
        }

        return warnings;
    }
}
