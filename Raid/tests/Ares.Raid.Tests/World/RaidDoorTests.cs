using System.Numerics;
using Ares.Common.Maps;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using static Ares.Raid.Tests.World.Collision.SyntheticMaps;
using Quaternion = Ares.Structs.Core.Geometry.Quaternion;

namespace Ares.Raid.Tests.World;

/// <summary>What a door's state does to the rest of its raid.</summary>
public sealed class RaidDoorTests
{
    private const double Step = 1.0 / 30;

    // What stops characters, items and ARCs.
    private static readonly PlacementFlags s_solid = PlacementFlags.BlocksPawn | CollisionChannelMask.Of(CollisionChannel.WorldDynamic)
        | CollisionChannelMask.Of(GameCollisionChannels.Minion);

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

    [Fact]
    public void A_carried_object_on_a_hatch_falls_when_it_opens_under_it()
    {
        (RaidWorld raid, int door, _) = RaidWithHatches();
        double now = raid.Clock();
        WorldCarryable? placed = raid.Carryables.Place(TestGameData.Data.Carryables[0].Class, s_middle with { Z = s_hatch.Z + 100 }, default, new Vector3D(0, 0, -1),
            raid.WorldSeconds(now));
        Assert.NotNull(placed);
        now = Run(raid, now, 12);
        WorldCarryable resting = raid.Carryables.All[placed.Index];
        Assert.False(resting.Falling);
        Assert.InRange(resting.Location.Z, s_hatch.Z - 1, s_hatch.Z + 90);

        now = Open(raid, door, now);
        Assert.True(raid.Carryables.All[placed.Index].Falling);
        Run(raid, now, 12);
        Assert.False(raid.Carryables.All[placed.Index].Falling);
        Assert.InRange(raid.Carryables.All[placed.Index].Location.Z, s_hatch.Z - 201, resting.Location.Z - 100);
    }

    /// <summary>One that flew, one that rolled, one that crawled, one that stood and one that walked, each with the pieces that came off it.</summary>
    [Theory]
    [InlineData("Wasp")]
    [InlineData("Fireball")]
    [InlineData("Tick")]
    [InlineData("Turret")]
    [InlineData("Leaper")]
    public void A_wreck_on_a_hatch_and_its_pieces_fall_when_it_opens(string name)
    {
        (RaidWorld raid, int door, _) = RaidWithHatches();
        double now = raid.Clock();
        WorldArc arc = Spawn(raid, name);
        Assert.True(raid.Arcs.Kill(arc));
        now = Run(raid, now, 25);
        Assert.True(raid.Arcs.WreckAtRest(arc));
        double[] lay = Heights(raid, arc);
        Assert.All(lay, height => Assert.InRange(height, s_hatch.Z - 60, s_hatch.Z + 200));

        now = Open(raid, door, now);
        Run(raid, now, 25);
        Assert.True(raid.Arcs.WreckAtRest(arc));
        Assert.All(Heights(raid, arc).Zip(lay), heights => Assert.InRange(heights.First, s_hatch.Z - 260, heights.Second - 100));
    }

    [Fact]
    public void A_leg_that_fell_off_onto_a_hatch_falls_when_it_opens()
    {
        (RaidWorld raid, int door, _) = RaidWithHatches();
        double now = raid.Clock();
        Double3 lies = Double3.From(s_middle) + new Double3(0, 0, 100);
        ArcFallingLimb limb = new(lies, lies + new Double3(300, 0, 0), Quaternion.Identity, default, raid.Collision, 0);
        Fall(limb);
        Assert.InRange(limb.Location.Z, s_hatch.Z, s_hatch.Z + 30);

        Assert.True(raid.DoorStates.Press(door, now));
        raid.DoorStates.Advance(now + Swing(door));
        IReadOnlyList<int> gone = raid.Collision!.Doors!.TakeGone();
        Assert.False(limb.DropFrom([]));
        Assert.True(limb.DropFrom(gone));
        Fall(limb);
        AssertOnTheFloor(limb.Location.ToVector3D());

        // It no longer lies there.
        Assert.False(limb.DropFrom(gone));
        return;

        static void Fall(ArcFallingLimb limb)
        {
            for (double fallen = 0; !limb.AtRest && fallen < 25; fallen += Step)
            {
                limb.Step(Step);
            }

            Assert.True(limb.AtRest);
        }
    }

    [Fact]
    public void A_ball_that_sleeps_on_a_hatch_falls_when_it_opens()
    {
        (RaidWorld raid, int door, _) = RaidWithHatches();
        double now = raid.Clock();
        WorldArc ball = Spawn(raid, "Fireball");
        now = Run(raid, now, 10);
        Assert.True(raid.Arcs.Sleeps(ball));
        double lay = raid.Arcs.Pose(ball).Location.Z;

        now = Open(raid, door, now);
        Run(raid, now, 5);
        Assert.InRange(raid.Arcs.Pose(ball).Location.Z, lay - 205, lay - 195);
    }

    private static ContainerItem Ducks() => new(InventoryBlackboard.RubberDuckIndex, Guid.NewGuid(), 1, 1);

    private static WorldArc Spawn(RaidWorld raid, string name)
    {
        ArcClass type = Arcs.Find(name)!;
        if (type == Arcs.Leaper && !TestGameData.Raid.Data.ArcWalkers.ByClass.ContainsKey(type.Class.Class))
        {
            Assert.Skip($"The game data was extracted before it had the {name}");
        }

        return raid.Arcs.Spawn(type, s_middle with { Z = s_hatch.Z + 200 }, default)!;
    }

    // How high a wreck and each piece that came off it lie; the entry of a piece that is the clients' to move keeps its last place.
    private static double[] Heights(RaidWorld raid, WorldArc arc) =>
    [
        raid.Arcs.Pose(arc).Location.Z,
        .. raid.Arcs.Health(arc)!.Debris.Entries.Where(entry => entry.UnknownState == ArcDebrisEntry.WreckState).Select(entry => entry.Location.Z),
    ];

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

    private static double Run(RaidWorld raid, double now, double seconds)
    {
        for (double end = now + seconds; now < end;)
        {
            raid.Tick(now += Step);
        }

        return now;
    }

    // Ticks the raid until the pickup rests; returns when it did.
    private static double Settle(RaidWorld raid, int item, double now)
    {
        double end = now + 11;
        do
        {
            raid.Tick(now += Step);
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
