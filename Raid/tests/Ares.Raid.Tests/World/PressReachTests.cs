using Ares.Raid.World.Actors;
using Ares.Raid.World.Loot;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>A player opens, breaches, unlocks, searches and picks up only what they stand at.</summary>
public sealed class PressReachTests
{
    // The game's own client starts an interaction from up to this far of its prompt.
    private const double ClientReach = InteractionMovementParameters.StationaryPromptDistance + InteractionMovementParameters.DistanceLeeway;
    private const double PickupReach = InteractionMovementParameters.StandardPromptDistance + InteractionMovementParameters.DistanceLeeway;
    private const double Away = 500;

    [Theory]
    [InlineData(ClientReach, 1)]
    [InlineData(Away, 0)]
    public void A_container_is_searched_only_from_within_reach_of_its_prompt(double distance, int searches)
    {
        ScriptedPlayer session = new();
        LootContainer container = LootTests.Cabinet(session);
        (uint frame, double at) = LootTests.Reach(session, container);
        Vector3D feet = Beside(container.Prompt, distance);

        session.Input(frame, frame + 1, container.Interaction, container.Interaction, feet);
        session.Service(at += 0.1);
        session.Input(frame + 1, frame + 2, container.Interaction, container.Interaction, feet);
        session.Service(at + 0.1);

        Assert.Equal(searches, session.Channels.LootSearches);
        AssertRefused(session, container.Interaction, searches == 0);
    }

    /// <summary>The client measures from the middle of its character, the reported place is at the feet.</summary>
    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(0, ClientReach - 1, true)]
    [InlineData(0, ClientReach + 1, false)]
    [InlineData(ClientReach - 1, 0, true)]
    [InlineData(ClientReach + 1, 0, false)]
    public void An_open_container_closes_once_the_middle_of_its_raider_is_out_of_reach(double beside, double below, bool open)
    {
        ScriptedPlayer session = new();
        LootContainer container = LootTests.Cabinet(session);
        (uint frame, double at) = LootTests.Reach(session, container);
        session.Input(frame, frame + 3, container.Interaction, container.Interaction, container.Prompt);
        session.Service(at);
        session.Input(frame + 3, frame + 6, focus: container.Interaction, position: container.Prompt);
        session.Service(at += container.Class.AlignmentSeconds + container.Class.HoldSeconds);
        Assert.NotNull(session.Member.Inventory.OpenLoot);

        Vector3D middle = new(container.Prompt.X + beside, container.Prompt.Y, container.Prompt.Z - below);
        session.Input(frame + 6, frame + 9, focus: container.Interaction, position: middle with { Z = middle.Z - PlayerStartCapsule.Group.HalfHeight });
        session.Service(at + 0.1);
        Assert.Equal(open, session.Member.Inventory.OpenLoot is not null);
    }

    [Theory]
    [InlineData(ClientReach, true)]
    [InlineData(Away, false)]
    public void A_door_is_opened_only_from_within_reach_of_its_button(double distance, bool opened)
    {
        ScriptedPlayer session = new();
        session.Possess();
        (uint frame, double at) = session.Settle(30, 101);
        Door door = session.Door;

        Press(session, door.Buttons[1], distance, frame, at);

        Assert.Equal(opened ? DoorOpenState.Opening : DoorOpenState.Closed, session.Raid.DoorStates.Get(door.Index).State.Open);
        AssertRefused(session, door.Buttons[1], !opened);
    }

    [Theory]
    [InlineData(ClientReach, true)]
    [InlineData(Away, false)]
    public void A_barricade_is_breached_only_from_within_reach_of_its_button(double distance, bool breaching)
    {
        ScriptedPlayer session = new();
        Door barricaded = session.Raid.Doors.Doors.First(door => TestGameData.Dam.Doors[door.Index].StartAsSealed);
        session.Possess();
        session.ReportVisible((barricaded.Cell, true, false));
        (uint frame, double at) = session.Settle(30, 101);

        Press(session, barricaded.Breach, distance, frame, at);

        Assert.Equal(breaching, session.Raid.DoorStates.Breaching(barricaded.Index));
        AssertRefused(session, barricaded.Breach, !breaching);
    }

    [Fact]
    public void An_open_door_is_closed_only_from_within_reach_of_its_button()
    {
        ScriptedPlayer session = new();
        session.Possess();
        (uint frame, double at) = session.Settle(30, 101);
        Door door = session.Door;
        Press(session, door.Buttons[0], ClientReach, frame, at);
        session.Service(at += 3);
        Assert.Equal(DoorOpenState.Open, session.Raid.DoorStates.Get(door.Index).State.Open);

        Press(session, door.Buttons[1], Away, frame + 2, at);
        Assert.Equal(DoorOpenState.Open, session.Raid.DoorStates.Get(door.Index).State.Open);
        AssertRefused(session, door.Buttons[1], refused: true);

        Press(session, door.Buttons[1], ClientReach, frame + 4, at + 0.2);
        Assert.Equal(DoorOpenState.Closing, session.Raid.DoorStates.Get(door.Index).State.Open);
    }

    /// <summary>The refused client gets a frame without its focus, which ends its own attempt; in reach the button works again.</summary>
    [Fact]
    public void A_refused_press_takes_the_focus_away_until_the_player_is_in_reach()
    {
        ScriptedPlayer session = new();
        session.Possess();
        ulong button = session.Door.Buttons[1];
        Vector3D place = Assert.NotNull(session.Raid.Doors.PlaceOf(button));
        Vector3D far = Beside(place, Away);
        (uint frame, double at) = session.Settle(30, 101, far);
        Hold(null, far);
        int focused = session.Channels.BlackboardFrames;
        Assert.Equal(ScriptedPlayer.SettledFrames + 1, focused);

        Hold(button, far);
        Assert.Equal(focused + 1, session.Channels.BlackboardFrames);
        Assert.Equal(DoorOpenState.Closed, session.Raid.DoorStates.Get(session.Door.Index).State.Open);

        Hold(button, Beside(place, ClientReach));
        Assert.Equal(1, session.Channels.DoorPresses);
        return;

        void Hold(ulong? press, Vector3D feet)
        {
            for (int step = 0; step < 10; step++)
            {
                session.Input(frame, frame + 1, press, button, feet);
                session.Service(at += 0.1);
                frame++;
            }
        }
    }

    [Fact]
    public void A_button_held_while_walking_up_to_a_container_starts_the_search()
    {
        ScriptedPlayer session = new();
        LootContainer container = LootTests.Cabinet(session);
        (uint frame, double at) = LootTests.Reach(session, container);
        foreach (double distance in (double[])[Away, Away, ClientReach, ClientReach])
        {
            session.Input(frame, frame + 1, container.Interaction, container.Interaction, Beside(container.Prompt, distance));
            session.Service(at += 0.1);
            frame++;
        }

        Assert.Equal(1, session.Channels.LootSearches);
        AssertRefused(session, container.Interaction, refused: true);
    }

    [Theory]
    [InlineData(PickupReach, 1)]
    [InlineData(Away, 0)]
    public void A_pickup_is_taken_only_from_within_reach(double distance, int taken)
    {
        (ScriptedPlayer session, WorldPickup pickup, uint frame, double at) = AtPickup();

        session.Input(frame, frame + 1, pickup.Interaction, pickup.Interaction, Beside(pickup.Location, distance));
        session.Service(at);

        Assert.Equal(taken, session.Channels.PickupsTaken);
        AssertRefused(session, pickup.Interaction, taken == 0);
    }

    /// <summary>The client measures from the middle of its character, the reported place is at the feet.</summary>
    [Fact]
    public void A_pickup_on_a_shelf_is_taken_from_below()
    {
        (ScriptedPlayer session, WorldPickup pickup, uint frame, double at) = AtPickup();
        Vector3D below = pickup.Location with { Z = pickup.Location.Z - PickupReach - PlayerStartCapsule.Group.HalfHeight };

        session.Input(frame, frame + 1, pickup.Interaction, pickup.Interaction, below);
        session.Service(at);

        Assert.Equal(1, session.Channels.PickupsTaken);
        AssertRefused(session, pickup.Interaction, refused: false);
    }

    /// <summary>The press arrives with the frame it was made in, however far the player has run since.</summary>
    [Fact]
    public void A_press_in_passing_counts_from_where_the_player_was()
    {
        (ScriptedPlayer session, WorldPickup pickup, uint frame, double at) = AtPickup();

        session.Input(frame, frame + 1, pickup.Interaction, pickup.Interaction, Beside(pickup.Location, PickupReach));
        session.Input(frame + 1, frame + 2, position: Beside(pickup.Location, Away));
        session.Service(at);

        Assert.Equal(1, session.Channels.PickupsTaken);
        AssertRefused(session, pickup.Interaction, refused: false);
    }

    [Fact]
    public void A_button_held_while_walking_up_to_a_pickup_takes_it()
    {
        (ScriptedPlayer session, WorldPickup pickup, uint frame, double at) = AtPickup();
        foreach (double distance in (double[])[Away, Away, PickupReach, PickupReach])
        {
            session.Input(frame, frame + 1, pickup.Interaction, pickup.Interaction, Beside(pickup.Location, distance));
            session.Service(at += 0.1);
            frame++;
        }

        Assert.Equal(1, session.Channels.PickupsTaken);
        AssertRefused(session, pickup.Interaction, refused: true);
    }

    /// <summary>A client is behind: it still shows a falling pickup higher up, and its player may press it there.</summary>
    [Fact]
    public void A_falling_pickup_is_taken_from_where_the_client_still_shows_it()
    {
        const double Lag = 0.4;
        (ScriptedPlayer session, WorldPickup resting, uint frame, double at) = AtPickup();
        Vector3D feet = session.Member.Spawn.Location;
        int index = session.Raid.Pickups.Drop(1, 0, Duck(), new PickupRelease(feet with { X = feet.X + 1000 }, HalfHeight: 5000, Yaw: 0), session.Raid.WorldSeconds(at)).Index;
        Assert.NotEqual(resting.Index, index);
        for (int step = 0; step < 20 && !session.Channels.HasPickup(index); step++)
        {
            session.Input(frame, frame + 3, position: feet);
            session.Service(at += 0.1);
            frame += 3;
        }

        WorldPickup falling = session.Raid.Pickups.All[index];
        Assert.True(session.Channels.HasPickup(index) && falling.Falling);
        double behind = -falling.Velocity.Z * Lag;
        Assert.True(behind > 100, $"it falls at {falling.Velocity.Z} cm/s");

        session.Input(frame, frame + 1, falling.Interaction, falling.Interaction, falling.Location with { Z = falling.Location.Z + behind + PickupReach });

        Assert.Equal(1, session.Channels.PickupsTaken);
        AssertRefused(session, falling.Interaction, refused: false);
    }

    /// <summary>
    /// The two open/close buttons are on either side of the door, the others by one of them: no place is just the door's own.
    /// A Harvester's doors are left out: they have only those two, right on the door.
    /// </summary>
    [Fact]
    public void The_buttons_of_every_door_are_on_both_sides_of_it()
    {
        ScriptedPlayer session = new();
        Assert.All(session.Raid.Doors.Doors.Where(door => session.Raid.DoorStates.Held(door.Index) is null), door =>
        {
            Vector3D[] sides = [.. door.Buttons.Select(PlaceOf)];
            Assert.InRange(Distance(sides[0], sides[1]), 80, 250);
            Assert.InRange(sides.Min(side => Distance(side, PlaceOf(door.Breach))), 0, 250);
            if (door.Unlock is { } unlock)
            {
                Assert.InRange(sides.Min(side => Distance(side, PlaceOf(unlock))), 0, 250);
            }
        });
        return;

        Vector3D PlaceOf(ulong button) => Assert.NotNull(session.Raid.Doors.PlaceOf(button));
    }

    // A player whose client has an item that lies where they started.
    private static (ScriptedPlayer Session, WorldPickup Pickup, uint Frame, double At) AtPickup()
    {
        ScriptedPlayer session = new();
        Vector3D feet = session.Member.Spawn.Location;
        WorldPickup pickup = session.Raid.Pickups.Place(Duck(), feet, default);
        session.Possess();
        (uint frame, double at) = session.Settle(30, 101);
        for (int step = 0; step < 300 && !session.Channels.HasPickup(pickup.Index); step++)
        {
            session.Input(frame, frame + 3, position: feet);
            session.Service(at);
            (frame, at) = (frame + 3, at + 0.1);
        }

        Assert.True(session.Channels.HasPickup(pickup.Index));
        return (session, pickup, frame, at);
    }

    private static ContainerItem Duck() => new(checked((ushort)TestGameData.RubberDuck.UsableIndex), Guid.NewGuid(), 1, 1);

    // A press, held for one more frame.
    private static void Press(ScriptedPlayer session, ulong button, double distance, uint frame, double at)
    {
        Vector3D feet = Beside(Assert.NotNull(session.Raid.Doors.PlaceOf(button)), distance);
        session.Input(frame, frame + 1, button, button, feet);
        session.Input(frame + 1, frame + 2, button, button, feet);
        session.Service(at + 0.1);
    }

    // The log names a refused press once, however long it is held.
    private static void AssertRefused(ScriptedPlayer session, ulong target, bool refused)
    {
        if (refused)
        {
            Assert.Contains($"0x{target:x} ", Assert.Single(session.Channels.RefusedInteractionRequests), StringComparison.Ordinal);
        }
        else
        {
            Assert.Empty(session.Channels.RefusedInteractionRequests);
        }
    }

    private static Vector3D Beside(Vector3D place, double distance) => place with { X = place.X + distance };

    private static double Distance(Vector3D a, Vector3D b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2) + Math.Pow(a.Z - b.Z, 2));
}
