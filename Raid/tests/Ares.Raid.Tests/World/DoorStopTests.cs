using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>Doors that do not close on anyone, such as one that takes four seconds to close.</summary>
public sealed class DoorStopTests
{
    private const double Seconds = 4;
    private const double Closes = 100;
    private const double Moment = 1e-6;
    private const double Tick = 1.0 / 30;

    private static readonly TriggerBox s_box = new(new Vector3D(0, 0, 100), new Rotator(0, 90, 0), new Vector3D(50, 100, 100));

    private bool _inTheWay;

    /// <summary>It goes back the way it came, which takes as long as it has been closing; its leaf is in the way only past the middle.</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void A_closing_door_opens_again_for_someone_in_its_way(double after)
    {
        DoorStates door = Closing(true);
        double touched = Closes + after;
        _inTheWay = true;
        door.Advance(touched);
        Assert.Equal(DoorOpenState.Closing, door.Get(0).State.Open);

        // It opens again even when they were gone at once.
        _inTheWay = false;
        double back = touched + DoorClasses.ReopeningDelaySeconds + Moment;
        double closing = back - Closes;
        door.Advance(back);
        Assert.Equal((DoorOpenState.Opening, closing < Seconds / 2), (door.Get(0).State.Open, door.IsOpen(0)));

        double end = back + closing;
        if (closing > Seconds / 2)
        {
            door.Advance(end - (Seconds / 2) - Tick);
            Assert.False(door.IsOpen(0));
            door.Advance(end - (Seconds / 2) + Tick);
        }

        Assert.True(door.IsOpen(0));
        door.Advance(end - Tick);
        Assert.Equal(DoorOpenState.Opening, door.Get(0).State.Open);
        door.Advance(end + Tick);
        Assert.Equal((DoorOpenState.Open, true, null), (door.Get(0).State.Open, door.IsOpen(0), door.Get(0).Until));
    }

    [Fact]
    public void A_door_stopped_at_the_last_moment_closes_and_then_opens_all_the_way()
    {
        const double Touched = Closes + Seconds - (DoorClasses.ReopeningDelaySeconds / 2);
        const double Opens = Touched + DoorClasses.ReopeningDelaySeconds + Moment;
        DoorStates door = Closing(true);
        _inTheWay = true;
        door.Advance(Touched);
        door.Advance(Closes + Seconds + Moment);
        Assert.Equal((DoorOpenState.Closed, false), (door.Get(0).State.Open, door.IsOpen(0)));

        door.Advance(Opens);
        Assert.Equal((DoorOpenState.Opening, Opens + Seconds), (door.Get(0).State.Open, door.Get(0).Until));
        door.Advance(Opens + Seconds);
        Assert.Equal((DoorOpenState.Open, true), (door.Get(0).State.Open, door.IsOpen(0)));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void A_door_closes_when_nobody_is_in_its_way_and_without_a_box_on_anyone(bool stops, bool inTheWay)
    {
        DoorStates door = Closing(stops);
        _inTheWay = inTheWay;
        door.Advance(Closes + 1);
        door.Advance(Closes + Seconds);

        // Someone who comes once it is closed does not open it either.
        _inTheWay = true;
        door.Advance(Closes + Seconds + 1);
        door.Advance(Closes + Seconds + 5);
        Assert.Equal((DoorOpenState.Closed, false), (door.Get(0).State.Open, door.IsOpen(0)));
    }

    /// <summary>The box is 2 m long across X and 1 m wide across Y; bodies reach into it before their middle does.</summary>
    /// <summary>The capsule lies along X: a line of 2 m with 50 cm around it, a metre above the feet. A body is 40 cm wide on each side.</summary>
    [Theory]
    [InlineData(185, 0, true)]
    [InlineData(195, 0, false)]
    [InlineData(0, 85, true)]
    [InlineData(0, 95, false)]
    [InlineData(165, 65, false)]
    public void A_body_touches_a_capsule_with_any_part_of_it(double x, double y, bool touches)
    {
        TriggerCapsule capsule = new(new Vector3D(0, 0, 100), new Rotator(90, 0, 0), HalfLength: 100, Radius: 50);
        Assert.Equal(touches, capsule.Touches(new Vector3D(x, y, 0), PlayerStartCapsule.Group));
        Assert.False(capsule.Touches(new Vector3D(x, y, 160), PlayerStartCapsule.Group));
    }

    /// <summary>The box is 2 m long across X and 1 m wide across Y; bodies reach into it before their middle does.</summary>
    [Theory]
    [InlineData(110, 0, true)]
    [InlineData(200, 0, false)]
    [InlineData(0, 60, true)]
    [InlineData(0, 110, false)]
    public void A_body_touches_a_box_with_any_part_of_it(double x, double y, bool touches)
    {
        Assert.Equal(touches, s_box.Touches(new Vector3D(x, y, 0), PlayerStartCapsule.Group));
        Assert.Equal(touches, s_box.Touches(new Vector3D(x, y, 100), 30));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_raid_keeps_its_doors_from_closing_on_players_and_arcs(bool isPlayer)
    {
        ScriptedPlayer session = new();
        RaidWorld raid = session.Raid;
        int door = Enumerable.Range(0, TestGameData.Dam.Doors.Length)
            .FirstOrDefault(index => TestGameData.Dam.Doors[index].StopsClosing is { Arcs: true } && raid.DoorStates.Usable(index), -1);
        Assert.SkipWhen(door < 0, "The game data was extracted before it had the boxes of the doors");
        DoorPlacement placement = TestGameData.Dam.Doors[door];
        Vector3D middle = placement.StopsClosing!.Box.Center;
        double seconds = placement.OpeningSeconds ?? 2;
        session.Possess();
        (_, double now) = isPlayer ? session.Settle(30, 101, middle) : session.Settle(30, 101);
        Assert.True(raid.DoorStates.Press(door, now));
        Run(seconds + 1);
        WorldArc? arc = isPlayer ? null : raid.Arcs.Spawn(Arcs.Turret, middle, default);

        Assert.True(raid.DoorStates.Press(door, now));
        Run(DoorClasses.ReopeningDelaySeconds + (2 * Tick));
        Assert.Equal(DoorOpenState.Opening, raid.DoorStates.Get(door).State.Open);

        Run(seconds + 1);
        if (arc is null)
        {
            session.Member.Leave();
        }
        else
        {
            Assert.True(raid.Arcs.Kill(arc));
        }

        Assert.True(raid.DoorStates.Press(door, now));
        Run(seconds + 1);
        Assert.Equal(DoorOpenState.Closed, raid.DoorStates.Get(door).State.Open);
        return;

        void Run(double length)
        {
            for (double end = now + length; now < end;)
            {
                raid.Tick(now += Tick);
            }
        }
    }

    // A door that was open and starts to close.
    private DoorStates Closing(bool stops)
    {
        DoorPlacement placement = new("/Game/Cell", "Door") { StartAsOpened = true, OpeningSeconds = Seconds, StopsClosing = stops ? new DoorStop(s_box, false) : null };
        DoorStates door = new([placement], []) { InTheWay = _ => _inTheWay };
        Assert.True(door.Press(0, Closes));
        return door;
    }
}
