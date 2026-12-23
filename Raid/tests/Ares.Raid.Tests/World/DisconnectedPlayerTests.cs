using Ares.Raid.World.Actors;
using Ares.Raid.World.Loot;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;
using static Ares.Raid.Tests.World.MultiplayerTests;
using static Ares.Raid.Tests.World.ShownInteractNode;
using static Ares.Raid.Tests.World.ShownInteractor;

namespace Ares.Raid.Tests.World;

/// <summary>What goes on, and what the others see, of a character whose player lost the connection.</summary>
public sealed class DisconnectedPlayerTests
{
    /// <summary>The hatch lets nobody out who left the game while climbing in, and is free for the others.</summary>
    [Fact]
    public void Nobody_leaves_through_a_hatch_after_they_disconnected()
    {
        (ScriptedPlayer session, uint frame, double at) = HatchTests.AtHatches(withKey: true);
        Hatch hatch = session.Raid.Hatches.Hatches[0];
        session.Input(frame, frame + 3, hatch.Unlock, focus: hatch.Unlock);
        session.Service(at);
        session.Service(at += TestGameData.Dam.ExtractionHatch.Unlock.EndsAt(0) + 0.1);
        session.Service(at += 0.1);
        session.Input(frame + 3, frame + 6, hatch.Extraction, focus: hatch.Extraction);
        session.Service(at += 0.1);
        Assert.Equal(CurrentInteractionState.Ongoing, session.Raid.HatchStates.Get(0).Extract);

        session.Channels.Closed();

        Assert.Equal(CurrentInteractionState.Idle, session.Raid.HatchStates.Get(0).Extract);
        session.Raid.HatchStates.Advance(session.Raid.WorldSeconds(at + TestGameData.Dam.ExtractionHatch.Extract.EndsAt(0) + 1));
        Assert.Null(session.Raid.HatchStates.Departure(session.Principal.UserId));
        Assert.False(session.Member.Departed);
    }

    [Fact]
    public void An_elevators_switch_is_let_go_when_its_player_disconnects()
    {
        ScriptedPlayer session = new();
        session.Possess();
        foreach (double at in (double[])[100.0, 106.0, 121.0, 121.5, 122.0, 122.5, 123.0, 123.5])
        {
            session.Service(at);
        }

        ExtractionPoint point = session.Raid.Extraction.Points[0];
        List<ExtractionButton> buttons = [.. TestGameData.Elevator.Buttons];
        ulong descend = point.Buttons[buttons.FindIndex(button => button.Role == ExtractionButtonRole.Descend)];
        int summon = buttons.FindIndex(button => button.Role == ExtractionButtonRole.Summon);
        Assert.NotNull(session.Raid.ExtractionStates.Call(point.Index, summon, 43, session.Raid.WorldSeconds(123.5)));
        double ready = 123.5 + TestGameData.CallSeconds + TestGameData.Raid.Settings.ExtractionReadySeconds + 0.1;
        session.Service(ready);
        ExtractionPointPlacement placement = TestGameData.Dam.ExtractionPoints[point.Index];
        Vector3D zone = placement.Rotation.Rotate(TestGameData.Elevator.ZoneLocation);
        Vector3D inside = new(placement.Location.X + zone.X, placement.Location.Y + zone.Y, placement.Location.Z + zone.Z);
        session.Input(30, 33, focus: descend, position: inside);
        session.Service(ready + 0.5);
        session.Input(33, 36, descend, focus: descend, position: inside);
        session.Service(ready + 0.6);
        Assert.NotNull(session.Raid.ExtractionStates.Get(point.Index).Descent);

        session.Channels.Closed();

        Assert.Null(session.Raid.ExtractionStates.Get(point.Index).Descent);
        Assert.Equal(ExtractionState.Ready, session.Raid.ExtractionStates.Get(point.Index).State);
    }

    [Fact]
    public void A_search_ends_for_the_others_when_its_player_disconnects()
    {
        ScriptedPlayer searcher = new();
        ScriptedPlayer watcher = new(searcher, 43);
        LootContainer container = LootTests.Cabinet(searcher);
        (uint frame, double at) = LootTests.Reach(searcher, container);
        (_, at) = LootTests.Reach(watcher, container, at);
        (int channel, Dictionary<int, PendulumSlot> seen) = Watch(watcher, searcher, ref frame, ref at, container.Prompt);
        searcher.Input(frame, frame + 1, container.Interaction, container.Interaction, container.Prompt);
        frame++;
        for (int step = 0; step < 5; step++)
        {
            searcher.Service(at += 0.1);
            searcher.Input(frame, frame + 1, focus: container.Interaction, position: container.Prompt);
            frame++;
            seen = WatchedFrame(watcher, channel, at, seen) ?? seen;
        }

        Assert.Equal(1, searcher.Channels.LootSearches);
        Assert.InRange(Interactor(seen).Event, LastInteractionEvent.AlignmentStarted, LastInteractionEvent.Started);

        searcher.Channels.Closed();
        for (int step = 0; step < 5; step++)
        {
            seen = WatchedFrame(watcher, channel, at += 0.1, seen) ?? seen;
        }

        ShownInteractor ended = Interactor(seen);
        Assert.Equal((LastInteractionEvent.Failed, false), (ended.Event, ended.Tagged));
        Assert.Null(WatchedFrame(watcher, channel, at + 0.1, seen));
    }

    /// <summary>
    /// Nobody holds the barricade any more: it stays, and the character stops pulling at it. When the barricade was gone before the
    /// raid gave the silent client up, the breach succeeded.
    /// </summary>
    [Theory]
    [InlineData(0, LastInteractionEvent.Failed)]
    [InlineData(20, LastInteractionEvent.Succeeded)]
    public void A_breach_ends_with_its_player_who_disconnects(double silentFor, LastInteractionEvent end)
    {
        ScriptedPlayer watcher = new();
        ScriptedPlayer breacher = new(watcher, 43);
        Door barricaded = breacher.Raid.Doors.Doors.First(door => TestGameData.Dam.Doors[door.Index].StartAsSealed);
        watcher.Possess();
        breacher.Possess();
        watcher.ReportVisible((barricaded.Cell, true, false));
        breacher.ReportVisible((barricaded.Cell, true, false));
        (_, double at) = watcher.Settle(30, 101);
        Vector3D start = Assert.NotNull(breacher.Raid.Doors.PlaceOf(barricaded.Breach));
        (uint frame, at) = breacher.Settle(30, at, start);
        (int channel, Dictionary<int, PendulumSlot> seen) = Watch(watcher, breacher, ref frame, ref at, start);
        breacher.Input(frame, frame + 1, barricaded.Breach, barricaded.Breach, start);
        frame++;
        for (int step = 0; step < 25; step++)
        {
            breacher.Service(at += 0.1);
            breacher.Input(frame, frame + 1, focus: barricaded.Breach, position: start);
            frame++;
            seen = WatchedFrame(watcher, channel, at, seen) ?? seen;
        }

        Assert.True(breacher.Raid.DoorStates.Breaching(barricaded.Index));
        Assert.NotNull(ShownNode(seen).Container);

        for (double silent = 0; silent < silentFor; silent += 0.1)
        {
            seen = WatchedFrame(watcher, channel, at += 0.1, seen) ?? seen;
        }

        breacher.Channels.Closed();
        for (int step = 0; step < 120; step++)
        {
            seen = WatchedFrame(watcher, channel, at += 0.1, seen) ?? seen;
        }

        Assert.False(breacher.Raid.DoorStates.Breaching(barricaded.Index));
        Assert.Equal(end == LastInteractionEvent.Failed, breacher.Raid.DoorStates.Breachable(barricaded.Index));
        Assert.Equal(end, Interactor(seen).Event);
        Assert.Null(ShownNode(seen).Container);
    }
}
