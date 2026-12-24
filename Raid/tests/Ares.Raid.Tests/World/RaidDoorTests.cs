using System.Numerics;
using Ares.Common.Maps;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Inventory;
using static Ares.Raid.Tests.World.Collision.SyntheticMaps;

namespace Ares.Raid.Tests.World;

/// <summary>What a door's state does to the rest of its raid.</summary>
public sealed class RaidDoorTests
{
    // What stops characters and items.
    private static readonly PlacementFlags s_solid = PlacementFlags.BlocksPawn | CollisionChannelMask.Of(CollisionChannel.WorldDynamic);

    // The door's leaf lies here like a hatch, above everything the map has, with a floor two metres below it.
    private static readonly Vector3D s_hatch = new(0, 0, 50000);

    [Fact]
    public void A_press_on_a_door_opens_the_way_through_it_halfway_in_the_raids_collision()
    {
        (RaidWorld raid, int door) = RaidWithHatch();
        double now = raid.Clock();
        Assert.Equal(s_hatch.Z, Ground(raid));

        Assert.True(raid.DoorStates.Press(door, now));
        raid.Tick(now + Swing(door) - 0.1);
        Assert.Equal(s_hatch.Z, Ground(raid));
        raid.Tick(now + Swing(door));
        Assert.Equal(s_hatch.Z - 200, Ground(raid));

        raid.Tick(now += 100);
        Assert.True(raid.DoorStates.Press(door, now));
        raid.Tick(now + Swing(door));
        Assert.Equal(s_hatch.Z, Ground(raid));
    }

    [Fact]
    public void An_item_on_a_hatch_falls_when_it_opens_under_it()
    {
        (RaidWorld raid, int door) = RaidWithHatch();
        double now = raid.Clock();
        ContainerItem ducks = new(InventoryBlackboard.RubberDuckIndex, Guid.NewGuid(), 1, 1);
        int item = raid.Pickups.Spawn(42, ducks, new PickupRelease(s_hatch, 90, 0), raid.WorldSeconds(now)).Index;
        now = Settle(raid, item, now);
        WorldPickup resting = raid.Pickups.All[item];
        Assert.InRange(resting.Location.Z, s_hatch.Z - 1, s_hatch.Z + 30);

        // Nothing happens to it while the hatch stays shut.
        raid.Tick(now += 60);
        Assert.Equal(resting, raid.Pickups.All[item]);

        // The items of a tick move before its doors do.
        Assert.True(raid.DoorStates.Press(door, now));
        raid.Tick(now += Swing(door));
        raid.Tick(now);
        WorldPickup falling = raid.Pickups.All[item];
        Assert.True(falling.Falling);
        Assert.True(falling.Revision > resting.Revision);
        Assert.InRange(falling.Location.Z, resting.Location.Z - 10, resting.Location.Z);

        Settle(raid, item, now);
        Assert.InRange(raid.Pickups.All[item].Location.Z, s_hatch.Z - 201, s_hatch.Z - 170);
    }

    // How long a door's leaf stays where it was once the door is pressed: half the time it moves, in seconds, and a bit.
    private static double Swing(int door) => ((TestGameData.Dam.Doors[door].OpeningSeconds ?? 2) / 2) + 1e-6;

    // Ticks the raid until the pickup rests; returns when it did.
    private static double Settle(RaidWorld raid, int item, double now)
    {
        double end = now + 11;
        do
        {
            raid.Tick(now += 1.0 / 30);
        }
        while (raid.Pickups.All[item].Falling && now < end);

        Assert.False(raid.Pickups.All[item].Falling);
        return now;
    }

    private static double? Ground(RaidWorld raid) => raid.Collision!.GroundHeight(s_hatch.X, s_hatch.Y, s_hatch.Z + 100, 1000, PlacementFlags.BlocksPawn);

    // A raid with a map of only that hatch, which belongs to a door a press can open, and the floor.
    private static (RaidWorld Raid, int Door) RaidWithHatch()
    {
        Door door = new ScriptedPlayer().Door;
        MapCollisionBuilder builder = Builder();
        int cell = builder.AddCell(door.Cell, []);
        int slab = builder.AddBody(Body("slab", boxes: [Box(new Vector3(500, 500, 5))]));
        builder.AddPlacement(slab, cell, At(s_hatch.X, s_hatch.Y, s_hatch.Z - 5), s_solid);
        builder.MakeDoorPart(TestGameData.Dam.Doors[door.Index].Actor, DoorPartKind.ClosedLeaf);
        builder.AddPlacement(slab, cell, At(s_hatch.X, s_hatch.Y, s_hatch.Z - 205), s_solid);
        RaidWorld raid = new ScriptedPlayer(collision: builder.Build()).Raid;
        Assert.False(raid.DoorStates.IsOpen(door.Index));
        return (raid, door.Index);
    }
}
