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

    // The leaves of doors lie here like hatches, above everything the map has, with a floor two metres below them. The first
    // begins here, and the second one ends here.
    private static readonly Vector3D s_hatch = new(0, 0, 50000);

    // The middle of the first hatch.
    private static readonly Vector3D s_middle = s_hatch with { X = 1000 };

    [Fact]
    public void A_press_on_a_door_opens_the_way_through_it_halfway_in_the_raids_collision()
    {
        (RaidWorld raid, int door, _) = RaidWithHatches();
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
        (RaidWorld raid, int door, _) = RaidWithHatches();
        double now = raid.Clock();
        int item = raid.Pickups.Spawn(42, Ducks(), new PickupRelease(s_middle, 90, 0), raid.WorldSeconds(now)).Index;
        now = Settle(raid, item, now);
        WorldPickup resting = raid.Pickups.All[item];
        Assert.InRange(resting.Location.Z, s_hatch.Z - 1, s_hatch.Z + 30);

        // Nothing happens to it while the hatch stays shut.
        raid.Tick(now += 60);
        Assert.Equal(resting, raid.Pickups.All[item]);

        now = Open(raid, door, now);
        WorldPickup falling = raid.Pickups.All[item];
        Assert.True(falling.Falling);
        Assert.True(falling.Revision > resting.Revision);
        Assert.InRange(falling.Location.Z, resting.Location.Z - 10, resting.Location.Z);

        Settle(raid, item, now);
        AssertOnTheFloor(raid.Pickups.All[item].Location);
    }

    /// <summary>It lies on two hatches, most of it on the second: that one still holds it once the first is open.</summary>
    [Fact]
    public void An_item_the_map_placed_across_two_hatches_falls_once_neither_holds_it()
    {
        (RaidWorld raid, int first, int second) = RaidWithHatches();
        double now = raid.Clock();
        int item = raid.Pickups.Place(Ducks(), s_hatch with { X = -3 }, default).Index;
        int beside = raid.Pickups.Place(Ducks(), s_middle with { Z = s_hatch.Z - 200 }, default).Index;
        WorldPickup untouched = raid.Pickups.All[beside];

        now = Open(raid, first, now);
        Assert.True(raid.Pickups.All[item].Falling);
        now = Settle(raid, item, now);
        Assert.InRange(raid.Pickups.All[item].Location.Z, s_hatch.Z - 20, s_hatch.Z + 30);

        now = Open(raid, second, now);
        Settle(raid, item, now);
        AssertOnTheFloor(raid.Pickups.All[item].Location);
        Assert.Equal(untouched, raid.Pickups.All[beside]);
    }

    private static ContainerItem Ducks() => new(InventoryBlackboard.RubberDuckIndex, Guid.NewGuid(), 1, 1);

    private static void AssertOnTheFloor(Vector3D place) => Assert.InRange(place.Z, s_hatch.Z - 201, s_hatch.Z - 170);

    // Presses a door and ticks the raid until its leaf is out of the way; returns when that was.
    private static double Open(RaidWorld raid, int door, double now)
    {
        Assert.True(raid.DoorStates.Press(door, now));
        now += Swing(door);
        raid.Tick(now);
        Assert.True(raid.DoorStates.IsOpen(door));
        return now;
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

    private static double? Ground(RaidWorld raid) => raid.Collision!.GroundHeight(s_middle.X, s_middle.Y, s_middle.Z + 100, 1000, PlacementFlags.BlocksPawn);

    // A raid with a map of only two hatches side by side, which belong to doors a press can open, and the floor.
    private static (RaidWorld Raid, int First, int Second) RaidWithHatches()
    {
        ScriptedPlayer session = new();
        MapCollisionBuilder builder = Builder();
        int slab = builder.AddBody(Body("slab", boxes: [Box(new Vector3(1000, 1000, 5))]));
        foreach ((Door door, double x) in ((Door, double)[])[(session.Door, 1000), (session.HiddenDoor, -1000)])
        {
            int cell = builder.AddCell(door.Cell, []);
            builder.AddPlacement(slab, cell, At(s_hatch.X + x, s_hatch.Y, s_hatch.Z - 5), s_solid);
            builder.MakeDoorPart(TestGameData.Dam.Doors[door.Index].Actor, DoorPartKind.ClosedLeaf);
            builder.AddPlacement(slab, cell, At(s_hatch.X + x, s_hatch.Y, s_hatch.Z - 205), s_solid);
        }

        RaidWorld raid = new ScriptedPlayer(collision: builder.Build()).Raid;
        Assert.False(raid.DoorStates.IsOpen(session.Door.Index) || raid.DoorStates.IsOpen(session.HiddenDoor.Index));
        return (raid, session.Door.Index, session.HiddenDoor.Index);
    }
}
