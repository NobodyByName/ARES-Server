using Ares.Raid.World.Actors;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>A door that is held open, over time.</summary>
public sealed class HeldDoorTests
{
    private const double OpenSeconds = 5;
    private const long First = 42;
    private const long Second = 43;

    private static readonly DoorHold s_outside = new(0.2, 3);
    private static readonly DoorHold s_inside = new(0.2, 1);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void It_opens_after_the_hold_of_its_button_and_closes_by_itself(bool outside)
    {
        DoorStates doors = Doors();
        DoorHold hold = outside ? s_outside : s_inside;
        double ends = hold.EndsAt(100);
        Assert.False(doors.Press(0, 100));
        Assert.Equal(hold, doors.StartHold(0, First, outside, 100));
        Assert.Equal((true, false), (doors.HeldBy(0, First), doors.HeldBy(0, Second)));
        Assert.Equal((true, CurrentInteractionState.Ongoing, DoorOpenState.Closed), (doors.Holding(0), doors.Buttons(0).OpenClose, doors.Get(0).State.Open));
        Assert.Null(doors.StartHold(0, Second, !outside, 101));

        doors.Advance(ends - 0.1);
        Assert.Equal(DoorOpenState.Closed, doors.Get(0).State.Open);
        doors.Advance(ends);
        Assert.Equal((false, DoorOpenState.Opening), (doors.Holding(0), doors.Get(0).State.Open));

        double opened = doors.Get(0).Until!.Value;
        doors.Advance(opened);
        Assert.Equal((DoorOpenState.Open, opened + OpenSeconds), (doors.Get(0).State.Open, doors.Get(0).Until!.Value));
        Assert.Null(doors.StartHold(0, Second, outside, opened + 1));
        doors.Advance(opened + OpenSeconds - 0.1);
        Assert.Equal(DoorOpenState.Open, doors.Get(0).State.Open);
        doors.Advance(opened + OpenSeconds);
        Assert.Equal(DoorOpenState.Closing, doors.Get(0).State.Open);
        doors.Advance(doors.Get(0).Until!.Value);
        Assert.Equal((DoorOpenState.Closed, CurrentInteractionState.Idle), (doors.Get(0).State.Open, doors.Buttons(0).OpenClose));
        Assert.Null(doors.Get(0).Until);
        Assert.NotNull(doors.StartHold(0, Second, outside, 200));
        Assert.Equal((false, true), (doors.HeldBy(0, First), doors.HeldBy(0, Second)));
    }

    [Fact]
    public void A_hold_that_ends_early_leaves_it_closed_for_the_next_player()
    {
        DoorStates doors = Doors();
        Assert.NotNull(doors.StartHold(0, First, true, 100));
        doors.CancelHold(0);
        doors.Advance(s_outside.EndsAt(100) + 1);
        Assert.Equal((false, DoorOpenState.Closed, CurrentInteractionState.Idle), (doors.Holding(0), doors.Get(0).State.Open, doors.Buttons(0).OpenClose));
        Assert.NotNull(doors.StartHold(0, Second, true, 110));
    }

    [Fact]
    public void A_door_players_press_is_not_held()
    {
        DoorStates doors = Doors();
        Assert.Null(doors.StartHold(1, First, true, 100));
        Assert.True(doors.Press(1, 100));
    }

    private static DoorStates Doors() => new(
        [new DoorPlacement("cell", "held") { Held = new HeldDoor(s_outside, s_inside, OpenSeconds) }, new DoorPlacement("cell", "pressed")],
        []);
}
