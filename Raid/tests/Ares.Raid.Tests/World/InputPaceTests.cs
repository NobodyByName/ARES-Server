using Ares.Raid.World;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>
/// A character does no more than the raid's time allows, however fast its client counts its input frames (<see cref="InputPace"/>),
/// and an honest client never waits.
/// </summary>
public sealed class InputPaceTests
{
    private const ulong Reload = 1UL << WeaponProtocol.ReloadDownBit;
    private const uint FramesPerSecond = 30;

    /// <summary>Eight seconds of frames within one second of the raid: a reload of some four seconds is not over.</summary>
    [Theory]
    [InlineData(3U)]
    [InlineData(240U)]
    public void A_client_that_counts_its_frames_too_fast_reloads_no_sooner(uint perPacket)
    {
        (ScriptedPlayer session, uint frame, double at) = Reloading();
        for (uint sent = 0; sent < 8 * FramesPerSecond; sent += perPacket)
        {
            Play(session, ref frame, perPacket);
            session.Service(at += perPacket / (8.0 * FramesPerSecond));
        }

        Assert.Equal(0, session.Channels.ReloadsCompleted);
        Assert.NotNull(session.Channels.InputAhead);
    }

    /// <summary>
    /// The client stalls, or the raid itself stands still (its clock goes on), for eight seconds: the frames of that time arrive in
    /// one burst, or only the newest ones do.
    /// </summary>
    [Theory]
    [InlineData(3U)]
    [InlineData(240U)]
    public void Frames_that_arrive_at_once_after_a_pause_are_all_played(uint perPacket)
    {
        (ScriptedPlayer session, uint frame, double at) = Reloading();
        session.Service(at += 8);
        for (uint sent = 0; sent < 8 * FramesPerSecond; sent += perPacket)
        {
            Play(session, ref frame, perPacket);
            Assert.Equal(frame, session.Channels.InputFrame);
        }

        session.Service(at + 0.1);
        Play(session, ref frame, 3);
        Assert.Equal(1, session.Channels.ReloadsCompleted);
        Assert.Null(session.Channels.InputAhead);
    }

    /// <summary>The machine sleeps for ten seconds, so the raid's clock misses them; the clients play on.</summary>
    [Fact]
    public void Time_that_the_raids_own_clock_missed_counts_for_every_player()
    {
        ScriptedPlayer session = new() { CountsFramesTooFast = true };
        session.Possess(3);
        double at = PlayAlong(session, 3, 100);
        session.Raid.Tick(at);
        uint frame = session.Channels.InputFrame!.Value;

        session.ClockStoodStill = 10;
        session.Raid.Tick(at);
        Play(session, ref frame, 10 * FramesPerSecond);

        Assert.Equal(frame, session.Channels.InputFrame);
        PlayAlong(session, frame, at);
        Assert.Equal("stood still for 10.0 s, players get 10.0 s of input for it", Assert.Single(session.Raid.ClockPauses.Events));
    }

    /// <summary>A time of day that is set only ever gives players time, never takes any, and no more than the most a pause counts for.</summary>
    [Theory]
    [InlineData(-3600, 0)]
    [InlineData(0.5, 0)]
    [InlineData(20, 20)]
    [InlineData(3600, ClockPauses.MostSeconds)]
    public void Setting_the_time_of_day_takes_nothing_from_the_players(double set, double given)
    {
        Queue<double> wall = new([5000, 5000.05 + set, 5000.1 + set]);
        ClockPauses pauses = new(wall.Dequeue);
        pauses.Advance(1);
        Assert.Equal(0, pauses.Missed);

        pauses.Advance(1.05);
        pauses.Advance(1.1);
        Assert.Equal(given, pauses.Missed, 6);
        Assert.Equal(given > 0 ? 1 : 0, pauses.Events.Count);
    }

    /// <summary>The raid stands still, or the connection is slow, right when the client starts to play: its first input is late too.</summary>
    [Fact]
    public void A_first_input_that_arrives_late_holds_nothing_back()
    {
        ScriptedPlayer session = new() { CountsFramesTooFast = true };
        session.Possess(3, after: 6);
        uint frame = 3;
        while (frame < 6 * FramesPerSecond)
        {
            Play(session, ref frame, 3);
        }

        Assert.Equal(frame, session.Channels.InputFrame);
        Assert.Null(session.Channels.InputAhead);
    }

    /// <summary>A client counts its frames from its own start: late in a raid, or from a high number.</summary>
    [Theory]
    [InlineData(1U, 0.0)]
    [InlineData(1U, 600.0)]
    [InlineData(5000U, 600.0)]
    public void A_client_keeps_its_pace_from_its_first_frame(uint first, double joinedAfter)
    {
        ScriptedPlayer host = new();
        host.Possess();
        host.Service(100 + joinedAfter);
        ScriptedPlayer session = new(host, 43) { CountsFramesTooFast = true };
        session.Possess(first);
        PlayAlong(session, first, 100 + joinedAfter);
    }

    [Fact]
    public void A_client_that_connects_again_counts_its_frames_anew()
    {
        ScriptedPlayer session = new() { CountsFramesTooFast = true };
        session.Possess(1);
        double at = PlayAlong(session, 1, 100) + 20;
        session.Service(at);

        ScriptedPlayer again = new(session, session.Principal.UserId, reserved: true) { CountsFramesTooFast = true };
        again.Possess(1);
        PlayAlong(again, 1, at);
    }

    /// <summary>
    /// What the client is told of its input names the newest frame that was played, never one that waits, and its character's clock
    /// follows the raid's.
    /// </summary>
    [Fact]
    public void Waiting_frames_are_not_acknowledged_and_leave_the_characters_clock_alone()
    {
        ScriptedPlayer session = new() { CountsFramesTooFast = true };
        session.Possess(3);
        (uint frame, double at) = (3, 100);
        double began = at;
        int acknowledged = 0;
        List<long> offsets = [];
        for (int step = 0; step < 100; step++)
        {
            // Twice as fast as the clock.
            Play(session, ref frame, 3);
            session.Sent.Clear();
            session.Service(at += 0.05);
            double allowed = 3 + InputPace.SlackFrames + ((at - began) * FramesPerSecond * (1 + InputPace.ClockDrift));
            Assert.InRange(session.Channels.InputFrame!.Value, 3, allowed);
            foreach (int told in Acknowledged(session))
            {
                Assert.InRange(told, 3, allowed);
                acknowledged = told;
            }

            if (session.Member.Motion is { } motion)
            {
                offsets.Add(motion.TimeOffset);
            }
        }

        Assert.NotNull(session.Channels.InputAhead);
        Assert.InRange((uint)acknowledged, InputPace.SlackFrames, frame);
        Assert.Equal(0, session.Channels.InputDecodeFailures);
        Assert.InRange(offsets.Max() - offsets.Min(), 0, (InputPace.SlackFrames * PawnBlackboard.TimePerTick) + (2 * PawnBlackboard.TimeOffsetStep));
    }

    [Fact]
    public void What_a_waiting_frame_asks_for_happens_once_when_the_clock_reaches_it()
    {
        ScriptedPlayer session = new() { CountsFramesTooFast = true };
        session.Possess(3);
        foreach (double at in (double[])[100, 103, 106, 110, 121, 121.5, 122])
        {
            session.Service(at);
        }

        // The clock is 22 seconds in, and the press belongs to the 23rd.
        const uint Pressed = 3 + InputPace.SlackFrames + (23 * FramesPerSecond);
        session.Input(3, Pressed, session.Door.Buttons[0]);
        Assert.Equal((3U, 0), (session.Channels.InputFrame, session.Channels.DoorPresses));
        session.Service(122.2);
        session.Input(3, 6);
        Assert.Equal((6U, 0), (session.Channels.InputFrame, session.Channels.DoorPresses));

        session.Service(123);
        session.Channels.Commit();
        Assert.Equal((Pressed, 1), (session.Channels.InputFrame, session.Channels.DoorPresses));
        session.Service(123.1);
        session.Input(Pressed, Pressed + 3);
        Assert.Equal((Pressed + 3, 1, 0), (session.Channels.InputFrame, session.Channels.DoorPresses, session.Channels.InputDecodeFailures));
    }

    /// <summary>Input too far ahead to wait is lost like a packet: the client codes the next against what it knows arrived.</summary>
    [Fact]
    public void Input_too_far_ahead_is_dropped_and_the_player_plays_on()
    {
        ScriptedPlayer session = new() { CountsFramesTooFast = true };
        session.Possess(3);
        session.Input(3, 3 + InputPace.SlackFrames + InputPace.MostWaitingFrames + 1, session.Door.Buttons[0]);
        PlayAlong(session, 3, 100, expectAhead: true);
        Assert.Equal((0, 0), (session.Channels.DoorPresses, session.Channels.InputDecodeFailures));
        Assert.EndsWith("0 held, 1 dropped", session.Channels.InputAhead, StringComparison.Ordinal);
    }

    /// <summary>What waiting input is coded against stays known until the clock reaches it, however many frames are played meanwhile.</summary>
    [Fact]
    public void Input_that_waited_long_is_read_against_the_frame_it_was_coded_for()
    {
        ScriptedPlayer session = new() { CountsFramesTooFast = true };
        session.Possess(3);
        double at = PlayAlong(session, 3, 100);
        uint frame = session.Channels.InputFrame!.Value;
        uint coded = frame;
        uint pressed = frame + 180;
        session.Input(coded, pressed, session.Door.Buttons[0]);
        Assert.Equal(frame, session.Channels.InputFrame);
        while (frame < coded + 120)
        {
            session.Service(at += 0.1);
            Play(session, ref frame, 3);
            Assert.Equal((frame, 0), (session.Channels.InputFrame, session.Channels.DoorPresses));
        }

        session.Service(at + 5);
        session.Channels.Commit();
        Assert.Equal((pressed, 1, 0), (session.Channels.InputFrame, session.Channels.DoorPresses, session.Channels.InputDecodeFailures));
    }

    /// <summary>Only the frames that waiting input is coded against are kept, not all that came after them.</summary>
    [Fact]
    public void Waiting_input_does_not_make_the_raid_keep_every_frame()
    {
        InputHistory input = new();
        InputPace pace = new();
        input.Read(ScriptedPlayer.StandingPayload(0, 300));
        pace.Start(300, 0);
        Assert.True(pace.Holds(ScriptedPlayer.StandingPayload(0, 300 + InputPace.SlackFrames + 100), input, 0));
        for (uint old = 3; old < 300; old += 3)
        {
            input.Read(ScriptedPlayer.StandingPayload(0, old), pace.Needs);
        }

        Assert.InRange(input.Count, 1, 70);
        Assert.False(pace.Holds(ScriptedPlayer.StandingPayload(200, 300 + InputPace.SlackFrames + 101), input, 0));
    }

    // Twenty seconds of frames as the clock goes, every one played as it comes; returns the time after them.
    private static double PlayAlong(ScriptedPlayer session, uint frame, double at, bool expectAhead = false)
    {
        for (int step = 0; step < 200; step++)
        {
            session.Service(at += 0.1);
            Play(session, ref frame, 3);
            Assert.Equal(frame, session.Channels.InputFrame);
        }

        Assert.Equal(expectAhead, session.Channels.InputAhead is not null);
        return at;
    }

    // A player whose reload has just started.
    private static (ScriptedPlayer Session, uint Frame, double At) Reloading()
    {
        ScriptedPlayer session = new(loadout: WeaponTests.WithWeapons()) { CountsFramesTooFast = true };
        session.Possess();
        WeaponTests.Empty(session.Member.Inventory);
        (uint frame, double at) = session.Settle(30, 100);
        for (int step = 0; step < 20; step++)
        {
            Play(session, ref frame, 3);
            session.Service(at += 0.1);
        }

        session.Input(frame, frame + 3, position: session.Member.Spawn.Location, weaponFlags: Reload);
        session.Service(at += 0.1);
        Assert.Equal(0, session.Channels.ReloadsCompleted);
        return (session, frame + 3, at);
    }

    // Standing input, coded against the newest frame the client knows arrived.
    private static void Play(ScriptedPlayer session, ref uint frame, uint count)
    {
        Vector3D place = session.Member.Spawn.Location;
        session.Input(session.Channels.InputFrame!.Value, frame + count, position: place);
        frame += count;
    }

    // The input frames the raid's last packets acknowledged.
    private static IEnumerable<int> Acknowledged(ScriptedPlayer session)
    {
        PropertyCodec codec = new(new ValueCodec(GameReplication.Catalog, [KnownEnums.NetRole], session.Raid.State.Objects([])));
        PropertyLayout layout = new(GameReplication.Catalog, PlayerClasses.CorrectionComponentClass);
        foreach (ChannelBunch bunch in session.Sent.Where(bunch => bunch is { Channel: ChannelLayout.Controller, Opened: false, PackageExports: false, PayloadBits: > 2 }))
        {
            BitReader header = new(bunch.Payload, bunch.PayloadBits);
            header.ReadBit();
            if (header.ReadBit() || NetGuid.Read(header) != session.Player.Correction)
            {
                continue;
            }

            StableSubobjectContent content = StableSubobjectContent.Read(new BitReader(bunch.Payload, bunch.PayloadBits));
            yield return Assert.IsType<int>(codec.Decode(layout, content.Content)[PropertyNames.RepServerProcessedLatestInputFrame]);
        }
    }
}
