using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>The doors inside the fallen Emperor, which open by themselves for raiders on one of their sides and stay open.</summary>
public sealed class SensorDoorTests
{
    private const double Seconds = 3;

    private static readonly TriggerBox s_near = new(new Vector3D(100, 0, 0), default, new Vector3D(50, 50, 50));
    private static readonly TriggerBox s_far = new(new Vector3D(900, 0, 0), default, new Vector3D(50, 50, 50));

    [Fact]
    public void One_opens_for_the_first_raider_near_it_and_stays_open()
    {
        StrongBox<bool> near = new();
        DoorStates doors = new([Door("One", s_near), Door("Other", s_far)], []) { RaiderIn = box => near.Value && box == s_near };
        doors.Advance(10);
        Assert.Equal(DoorOpenState.Closed, doors.Get(0).State.Open);
        Assert.Equal(CurrentInteractionState.Disabled, doors.Buttons(0).OpenClose);
        Assert.False(doors.Press(0, 10));

        near.Value = true;
        doors.Advance(11);
        Assert.Equal(DoorOpenState.Opening, doors.Get(0).State.Open);
        near.Value = false;
        doors.Advance(11 + Seconds);
        Assert.Equal((DoorOpenState.Open, DoorOpenState.Closed), (doors.Get(0).State.Open, doors.Get(1).State.Open));

        near.Value = true;
        doors.Advance(600);
        Assert.Equal(DoorOpenState.Open, doors.Get(0).State.Open);
        Assert.Equal(CurrentInteractionState.Disabled, doors.Buttons(0).OpenClose);
    }

    [Fact]
    public void One_that_needs_power_reacts_only_once_it_has_it()
    {
        DoorStates doors = new([Door("One", s_near, needPower: true)], []) { RaiderIn = _ => true };
        doors.Advance(10);
        Assert.Equal(DoorOpenState.Closed, doors.Get(0).State.Open);
        doors.PowerFromRelay(0, opens: false);
        doors.Advance(11);
        Assert.Equal(DoorOpenState.Opening, doors.Get(0).State.Open);
    }

    [Fact]
    public void One_of_a_level_the_raid_does_not_have_never_opens()
    {
        DoorStates doors = new([Door("One", s_near) with { DataLayer = "/Game/Other" }], ["/Game/This"]) { RaiderIn = _ => true };
        doors.Advance(10);
        doors.Advance(20);
        Assert.Equal(DoorOpenState.Closed, doors.Get(0).State.Open);
    }

    /// <summary>Every door of every way has leaves that leave the doorway, so that raiders get through, and boxes on one side only.</summary>
    [RealDataFact]
    public void The_doorways_of_the_Emperor_are_free_once_their_doors_are_open()
    {
        MapData map = RealMaps.Game(GameNames.Maps.PendolaPass).Map;
        (DoorPlacement Door, int Index)[] sensing = [.. map.Doors.Index().Where(door => door.Item.Sensors is not null).Select(door => (door.Item, door.Index))];
        Assert.SkipWhen(sensing.Length == 0, "the game data is older than the doors inside the Emperor");
        Assert.Equal(51, sensing.Length);
        Assert.All(sensing, door => Assert.Equal(Seconds, door.Door.OpeningSeconds));
        Assert.Equal(3, sensing.Count(door => door.Door.Sensors!.NeedPower));
        CollisionTrees trees = RealMaps.Trees(GameNames.Maps.PendolaPass);
        foreach (string? layer in sensing.Select(door => door.Door.DataLayer).Distinct())
        {
            string[] layers = layer is null ? [] : [layer];
            (DoorPlacement Door, int Index)[] here = [.. sensing.Where(door => door.Door.DataLayer == layer)];
            StrongBox<bool> open = new();
            DoorStates states = new(map.Doors, layers) { RaiderIn = _ => open.Value };
            CollisionWorld world = new(trees, layers) { Doors = new DoorCollision(trees.Map, map.Doors, states) };
            states.Advance(10);
            Assert.All(here, door => Assert.False(Free(world, door.Door), $"{door.Door.Actor} shut"));
            foreach ((_, int index) in here.Where(door => door.Door.Sensors!.NeedPower))
            {
                states.PowerFromRelay(index, opens: false);
            }

            open.Value = true;
            states.Advance(20);
            states.Advance(20 + Seconds);
            Assert.All(here, door => Assert.True(Free(world, door.Door), $"{door.Door.Actor} open"));
        }
    }

    [RealDataFact]
    public void A_raider_on_the_right_side_opens_one_for_everybody()
    {
        ScriptedRaiders raid = new(new ScriptedPlayer(gameData: RealMaps.Game(GameNames.Maps.PendolaPass)) { Member = { Vanished = true } });
        RaidWorld world = raid.First.Raid;
        ImmutableArray<DoorPlacement> doors = world.GameData.Map.Doors;
        int index = doors.Index().FirstOrDefault(door => door.Item is { Sensors.NeedPower: false, DataLayer: null }, (-1, default)).Index;
        Assert.SkipWhen(index < 0, "the game data is older than the doors inside the Emperor");
        ScriptedPlayer other = raid.Join(43);
        other.ReportVisible((doors[index].Cell, true, false));
        TriggerBox box = doors[index].Sensors!.Boxes[0];
        Vector3D middle = doors[index].StopsClosing!.Box.Center;
        Vector3D wrong = new((2 * middle.X) - box.Center.X, (2 * middle.Y) - box.Center.Y, (2 * middle.Z) - box.Center.Z);
        raid.StandAt(raid.First, wrong);
        raid.Run(1);
        Assert.Equal(DoorOpenState.Closed, world.DoorStates.Get(index).State.Open);
        raid.StandAt(raid.First, box.Center);
        raid.Run(Seconds + 1);
        Assert.Equal(DoorOpenState.Open, world.DoorStates.Get(index).State.Open);
        int channel = world.Channels.Doors.Channel(index);
        Assert.Equal(3, other.Sent.Count(bunch => bunch.Channel == channel));
    }

    // Whether something as wide as a raider gets through the doorway, from 120 cm before it to 120 cm behind it. The two exits are
    // hatches in the floor. An open leaf stands in the middle of its doorway, so the way can be beside it.
    private static bool Free(CollisionWorld world, DoorPlacement door)
    {
        Double3 middle = door.StopsClosing is { } stop ? Double3.From(stop.Box.Center)
            : Double3.From(door.ButtonPlaces!.Exterior) with { Z = door.Sensors!.Boxes[0].Center.Z };
        Double3 step = (Double3.From(door.Sensors!.Boxes[0].Center) - middle).Normalized() * 120;
        return ((Double3[])[default, new Double3(100, 0, 0), new Double3(-100, 0, 0), new Double3(0, 100, 0), new Double3(0, -100, 0)]).Any(beside =>
            world.SweepSphere((middle + beside + step).ToVector3D(), (middle + beside - step).ToVector3D(), 30, PlacementFlags.BlocksPawn) is null);
    }

    private static DoorPlacement Door(string actor, TriggerBox box, bool needPower = false) =>
        new("/Game/Cell", actor) { OpeningSeconds = Seconds, StartAsPowered = !needPower, Sensors = new DoorSensors([box], needPower) };
}
