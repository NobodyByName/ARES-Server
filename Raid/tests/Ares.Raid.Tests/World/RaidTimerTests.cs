using Ares.Common.Game.Inventory;
using Ares.Raid.World;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

public sealed class RaidTimerTests
{
    // The scripted player's clock when it joins, which starts the raid.
    private const double Start = 100;

    // The raid clock at which players see their time reach zero, and at which the raid ends.
    private static double DisplayedEnd => End - Round.GracePeriod;
    private static double End => Start + Round.MaxSessionLength;

    private static RoundConfiguration Round => TestGameData.Dam.Rounds[0];

    [Fact]
    public void The_timer_runs_from_its_first_start_to_the_end_of_the_grace_period()
    {
        RaidTimer timer = new(Round with { MaxSessionLength = 1000, GracePeriod = 100 });
        Assert.Equal((false, 0.0, 1000.0, 900.0), (timer.Started, timer.Elapsed(50), timer.TimeLeft(50), timer.DisplayedTimeLeft(50)));

        timer.Start(50);
        timer.Start(70);
        Assert.Equal((true, 30.0, 970.0, 870.0), (timer.Started, timer.Elapsed(80), timer.TimeLeft(80), timer.DisplayedTimeLeft(80)));
        Assert.Equal((-50.0, false), (timer.DisplayedTimeLeft(1000), timer.Expired(1000)));
        Assert.Equal((1000.0, 0.0, true), (timer.Elapsed(1050), timer.TimeLeft(1050), timer.Expired(1050)));
        Assert.Equal(1000, timer.Elapsed(5000));
    }

    [Fact]
    public void The_time_players_see_can_be_set_within_the_raids_length()
    {
        RaidTimer timer = new(Round with { MaxSessionLength = 1000, GracePeriod = 100 });
        Assert.True(timer.SetDisplayedTimeLeft(50, 300));
        Assert.Equal((true, 300.0, 400.0, 290.0), (timer.Started, timer.DisplayedTimeLeft(50), timer.TimeLeft(50), timer.DisplayedTimeLeft(60)));
        Assert.All([-1, 900.5, double.NaN], seconds => Assert.False(timer.SetDisplayedTimeLeft(60, seconds)));
        Assert.Equal(290, timer.DisplayedTimeLeft(60));
        Assert.True(timer.SetDisplayedTimeLeft(60, 900));
        Assert.Equal(0, timer.Elapsed(60));
    }

    [Fact]
    public void A_round_whose_grace_period_leaves_no_time_is_refused()
    {
        Assert.Throws<ArgumentException>(() => new RaidTimer(Round with { MaxSessionLength = 95, GracePeriod = 95 }));
        Assert.Throws<ArgumentException>(() => new RaidTimer(Round with { GracePeriod = -1 }));
    }

    [Fact]
    public void The_game_state_carries_the_time_left()
    {
        ScriptedPlayer session = new();
        session.Possess();
        session.Service(Start + 10);
        session.Service(Start + 20);

        Dictionary<string, object?> update = Decode(session, session.Sent.Last(IsWorldTime));
        double left = Round.MaxSessionLength - 20;
        Assert.Equal((left, left), (update["StageInfo.TimeLeft"], update[PropertyNames.CurrentStageTimer]));
        Assert.Equal(20.0, update[PropertyNames.ReplicatedWorldTimeSecondsDouble]);
        Assert.Equal(Round.MaxSessionLength, session.Raid.State.GameState.Properties["StageInfo.TimeLeft"]);
        Assert.Equal(Round.GracePeriod, session.Raid.State.GameState.Properties["StageInfo.GraceTime"]);
        Assert.Equal(Round.MaxSessionLength, session.Raid.State.GameState.Properties[PropertyNames.StartStageTimer]);
    }

    [Fact]
    public void The_world_time_goes_out_ten_times_a_second_between_server_ticks()
    {
        ScriptedPlayer session = new();
        session.Possess();
        session.Service(Start + 10);
        int before = WorldTimes(session).Count;

        // Ten seconds of 30 Hz ticks: a tenth of a second is not a whole number of ticks once rounded, the rate still holds.
        for (int tick = 1; tick <= 300; tick++)
        {
            session.Service(Start + 10 + (tick / 30.0));
        }

        List<double> times = WorldTimes(session)[before..];
        Assert.InRange(times.Count, 99, 101);
        Assert.All(times.Zip(times.Skip(1)), pair => Assert.InRange(pair.Second - pair.First, 0.06, 0.14));

        // A gap is not made up for: one update, then the cadence again.
        session.Service(Start + 25);
        session.Service(Start + 25.05);
        session.Service(Start + 25.11);
        Assert.Equal([25.0, 25.11], WorldTimes(session)[(before + times.Count)..].Select(time => Math.Round(time, 3)));
    }

    [Fact]
    public void A_lost_world_time_is_not_sent_again()
    {
        ScriptedPlayer session = new();
        session.Possess();
        session.Service(Start + 10);
        session.LoseNextPacket = true;
        session.Service(Start + 10.2);
        session.Service(Start + 10.25);
        session.Service(Start + 10.35);

        Assert.Equal([10.0, 10.2, 10.35], WorldTimes(session)[^3..].Select(time => Math.Round(time, 3)));
    }

    [Fact]
    public void Ten_five_and_two_minutes_left_are_each_announced_once()
    {
        ScriptedPlayer session = new();
        session.Possess();
        session.Service(Start + 1);
        session.Service(DisplayedEnd - 600.1);
        Assert.Empty(Announced(session));

        List<string> expected = [];
        foreach ((double left, string name, string dialogue) in ((double, string, string)[])[(600, "TenMinutes", "Ten"), (297, "FiveMinutes", "Five"), (117, "TwoMinutes", "Two")])
        {
            session.Service(DisplayedEnd - left - 0.2);
            session.Service(DisplayedEnd - left - 0.1);
            Assert.Equal(expected, Announced(session));

            // The first service names the component to the client, the next one calls it.
            session.Service(DisplayedEnd - left);
            session.Service(DisplayedEnd - left + 0.1);
            session.Service(DisplayedEnd - left + 0.2);
            expected.Add($"GameMode.Salvage.Announcement.StageTimer.{name} DialogueObject.Time.{dialogue}");
            Assert.Equal(expected, Announced(session));
        }

        session.Service(DisplayedEnd + 1);
        Assert.Equal(3, Announced(session).Count);
    }

    [Fact]
    public void A_late_client_is_not_told_of_the_times_already_passed()
    {
        ScriptedPlayer session = new();
        Assert.True(session.Channels.SetTimeLeft(250));
        session.Possess();
        session.Service(Start + 1);
        session.Service(Start + 2);
        Assert.Empty(Announced(session));

        session.Service(Start + 133);
        session.Service(Start + 133.1);
        Assert.Equal(["GameMode.Salvage.Announcement.StageTimer.TwoMinutes DialogueObject.Time.Two"], Announced(session));
    }

    [Fact]
    public void Setting_the_time_left_announces_only_the_last_time_it_passes()
    {
        ScriptedPlayer session = new();
        session.Possess();
        session.Service(Start + 1);
        Assert.True(session.Channels.SetTimeLeft(297));
        session.Service(Start + 1.1);
        session.Service(Start + 1.2);
        Assert.Equal(["GameMode.Salvage.Announcement.StageTimer.FiveMinutes DialogueObject.Time.Five"], Announced(session));
        Assert.False(session.Channels.SetTimeLeft(session.Channels.LongestTimeLeft + 1));
    }

    [Fact]
    public void A_raider_still_in_the_raid_dies_when_its_grace_period_is_over()
    {
        ScriptedPlayer session = new();
        session.Possess();
        session.Settle(30, Start);

        // An elevator that was called, and that nobody has seen leave, keeps the raid going.
        Assert.NotNull(session.Raid.ExtractionStates.Call(session.Raid.Shutdowns.All[0].Point.Index, TestGameData.CallButton, session.Principal.UserId, 1));
        session.Raid.Tick(End - 0.1);
        Assert.False(session.Member.Vitals.IsDead);

        session.Raid.Tick(End);
        Assert.Equal(PlayerDeathCause.TimeExpired, session.Member.Vitals.Death?.Cause);
        Assert.Equal(RaidOutcomes.Lost, session.Member.End?.Outcome);
    }

    // The announcements of the time left the client was sent: their tag and their dialogue's.
    private static List<string> Announced(ScriptedPlayer session)
    {
        List<string> announced = [];
        foreach (ChannelBunch bunch in session.Sent.Where(bunch => bunch is { Channel: ChannelLayout.Controller, Opened: false, PackageExports: false }))
        {
            BitReader peek = new(bunch.Payload, bunch.PayloadBits);
            peek.ReadBit();
            if (peek.ReadBit())
            {
                continue;
            }

            StableSubobjectContent content = StableSubobjectContent.Read(new BitReader(bunch.Payload, bunch.PayloadBits));
            if (content.Guid != session.Player.Announcements)
            {
                continue;
            }

            Assert.Contains(session.Sent[..session.Sent.IndexOf(bunch)], named => named.PackageExports
                && ObjectExports.Read(new BitReader(named.Payload, named.PayloadBits)).Roots.Contains(session.Player.Announcements));
            RpcCodec calls = session.Raid.State.Replication.Calls();
            if (calls.ReadFields(ClassPaths.GameModeAnnouncementComponent, content.Content, RpcDirection.Client)[0].Field.Name != FunctionNames.ClientOnStageTimeAnnouncement)
            {
                continue;
            }

            Dictionary<string, object?> parameters = calls.ReadCall(ClassPaths.GameModeAnnouncementComponent, content.Content, RpcDirection.Client).Parameters;
            IReadOnlyDictionary<string, object> data = Assert.IsType<IReadOnlyDictionary<string, object>>(parameters[PropertyNames.Data], exactMatch: false);
            Assert.Equal((StageTimeAnnouncements.Format, 3.0, 0UL), (data[PropertyNames.Format], data[PropertyNames.Timeout], data[PropertyNames.Priority]));
            announced.Add($"{((GameplayTag)data[PropertyNames.Tag]).Name} {((GameplayTag)data[PropertyNames.AdditionalTag]).Name}");
        }

        return announced;
    }

    // The game state's only unreliable updates carry the world time.
    private static bool IsWorldTime(ChannelBunch bunch) => bunch is { Channel: ChannelLayout.GameState, Sequence: null };

    private static Dictionary<string, object?> Decode(ScriptedPlayer session, ChannelBunch update)
    {
        ReplicationCatalog catalog = session.Raid.State.Replication.Catalog;
        PropertyCodec codec = new(new ValueCodec(catalog, [KnownEnums.NetRole, KnownEnums.GamePhase]));
        PropertyLayout layout = new(catalog, session.Raid.State.GameState.ClassPath);
        return codec.Decode(layout, ActorContentBlock.Read(new BitReader(update.Payload, update.PayloadBits)), swapActorRoles: false);
    }

    // The world times the player was sent, in order.
    private static List<double> WorldTimes(ScriptedPlayer session) =>
        [.. session.Sent.Where(IsWorldTime).Select(bunch => Assert.IsType<double>(Decode(session, bunch)[PropertyNames.ReplicatedWorldTimeSecondsDouble]))];
}
