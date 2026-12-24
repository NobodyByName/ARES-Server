using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Numerics;
using Ares.Common.Game.Players;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>The objects raiders carry, without a client: who has them, where they fall and what devices take.</summary>
public sealed class WorldCarryablesTests
{
    private const long First = 1;
    private const long Second = 2;
    private const string Crate = "/Game/Test/BP_Crate.BP_Crate_C";
    private const string CellTag = "Carryable.Cell";
    private const double HalfHeight = 90;
    private const double Tick = 1.0 / 30;
    private const double LettingGoSeconds = 0.2;
    private const double CullDistance = 1000;

    private readonly Dictionary<long, CarryRelease?> _raiders = new()
    {
        [First] = Standing(default),
        [Second] = Standing(new Vector3D(0, 300, 0)),
    };

    [Fact]
    public void Only_the_first_to_reach_an_object_gets_it_and_nobody_carries_two()
    {
        WorldCarryables carryables = Raid(null);
        int one = Place(carryables, new Vector3D(100, 0, 0));
        int two = Place(carryables, new Vector3D(150, 0, 0));

        Assert.True(carryables.PickUp(one, First));
        Assert.False(carryables.PickUp(one, Second));
        Assert.False(carryables.PickUp(two, First));
        Assert.Equal((First, 1, false), (carryables.All[one].Carrier, carryables.Hands(First).Changes, carryables.Hands(First).Dropping));
        Assert.Null(carryables.All[two].Carrier);
        Assert.Null(carryables.Hands(Second).Object);
        Assert.Null(carryables.Place("/Game/Test/BP_Unknown.BP_Unknown_C", default, default, default, 0));
        Assert.Contains("BP_Unknown", carryables.Events[^1], StringComparison.Ordinal);
    }

    [Fact]
    public void An_object_put_down_leaves_the_hands_a_moment_later_and_comes_to_rest_on_the_floor()
    {
        WorldCarryables carryables = Raid(World(Ground()));
        int crate = Place(carryables, new Vector3D(100, 0, 20));
        Assert.True(carryables.PickUp(crate, First));
        carryables.Advance(10);
        Assert.Equal(Standing(default).Hands, carryables.All[crate].Location);

        Assert.True(carryables.PutDown(First, 10));
        Assert.False(carryables.PutDown(First, 10.1));
        Assert.Equal((2, true), (carryables.Hands(First).Changes, carryables.Hands(First).Dropping));
        carryables.Advance(10.1);
        Assert.Equal(First, carryables.All[crate].Carrier);

        double rested = Settle(carryables, crate, 10 + LettingGoSeconds);
        Assert.Null(carryables.Hands(First).Object);
        Assert.InRange(rested, 10.4, 14);
        Assert.InRange(carryables.All[crate].Location.Z, 18, 22);
        Assert.InRange(carryables.All[crate].Location.X, 20, 200);

        // It can be picked up again, and out of the air too.
        Assert.True(carryables.PickUp(crate, Second));
        Assert.Equal(1, carryables.Hands(Second).Changes);
        Assert.NotNull(carryables.LetGo(Second, 20));
        Assert.True(carryables.All[crate].Falling);
        carryables.Advance(20.2);
        Assert.InRange(carryables.All[crate].Velocity.Z, -300, -50);
        Assert.True(carryables.PickUp(crate, First));
        carryables.Advance(21);
        Assert.Equal((First, false, default), (carryables.All[crate].Carrier, carryables.All[crate].Falling, carryables.All[crate].Velocity));
    }

    [Fact]
    public void An_object_flies_further_from_a_raider_who_runs_and_less_far_from_one_who_crouches()
    {
        double standing = Thrown(Standing(default));
        double running = Thrown(Standing(default) with { Velocity = new Vector3D(500, 0, 0) });
        double crouched = Thrown(Standing(default) with { Crouched = true });
        Assert.True(crouched < standing);
        Assert.True(running > standing + 100);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(45, 45)]
    [InlineData(89, 70)]
    [InlineData(-60, -5)]
    public void An_object_leaves_along_the_aim_within_limits(double pitch, double thrown)
    {
        Vector3D velocity = (Standing(default) with { Pitch = pitch }).Throw;
        Assert.Equal(100 * Math.Cos(thrown * Math.PI / 180), velocity.X, 6);
        Assert.Equal(100 * Math.Sin(thrown * Math.PI / 180), velocity.Z, 6);
    }

    [Theory]
    [InlineData(0, 32, 17.6)]
    [InlineData(90, -17.6, 32)]
    public void A_raider_holds_an_object_ahead_and_a_little_to_the_right(double yaw, double x, double y)
    {
        Vector3D hands = new CarryRelease(new PickupRelease(default, HalfHeight, yaw), 0, default, false).Hands;
        Assert.Equal((x, y, 120), (Math.Round(hands.X, 6), Math.Round(hands.Y, 6), hands.Z));
    }

    [Fact]
    public void An_object_let_go_at_a_wall_falls_on_the_raiders_side_of_it()
    {
        // The wall stands closer than the hands reach.
        WorldCarryables carryables = Raid(World(Ground(), new Slab(new Vector3D(35, 0, 200), new Vector3(5, 1000, 200), 0)));
        int crate = Place(carryables, new Vector3D(-100, 0, 20));
        Assert.True(carryables.PickUp(crate, First));
        Assert.NotNull(carryables.LetGo(First, 10));
        Settle(carryables, crate, 10);
        Assert.InRange(carryables.All[crate].Location.X, -200, 30);
        Assert.InRange(carryables.All[crate].Location.Z, 0, 40);
    }

    [Fact]
    public void On_a_slope_an_object_lies_on_the_surface()
    {
        const double Degrees = 20;
        double top = 20 / Math.Cos(Degrees * Math.PI / 180);
        _raiders[First] = Standing(new Vector3D(0, 0, top));
        WorldCarryables carryables = Raid(World(new Slab(default, new Vector3(3000, 3000, 20), Degrees)));
        int crate = Place(carryables, new Vector3D(100, 0, 20));
        Assert.True(carryables.PickUp(crate, First));
        Assert.NotNull(carryables.LetGo(First, 10));
        Settle(carryables, crate, 10);
        Vector3D rest = carryables.All[crate].Location;
        Assert.InRange(rest.Z - (top - (rest.X * Math.Tan(Degrees * Math.PI / 180))), 15, 40);

        // It lies flat on one of its sides, whichever it tipped onto.
        Rotator turned = carryables.All[crate].Rotation;
        (double sine, double cosine) = Math.SinCos(Degrees * Math.PI / 180);
        Double3 normal = new(sine, 0, cosine);
        Double3[] axes = [new(1, 0, 0), new(0, 1, 0), new(0, 0, 1)];
        Assert.InRange(axes.Max(axis => Math.Abs(Double3.Dot(ArcHoverMath.Rotate(ArcHoverMath.FromRotator(turned), axis), normal))), 0.99, 1.0001);
    }

    [Fact]
    public void What_a_raider_who_is_gone_carried_falls_from_where_it_was()
    {
        WorldCarryables carryables = Raid(World(Ground()));
        int crate = Place(carryables, new Vector3D(100, 0, 20));
        Assert.True(carryables.PickUp(crate, First));
        carryables.Advance(10);
        Vector3D held = carryables.All[crate].Location;
        _raiders[First] = null;
        Assert.NotNull(carryables.LetGo(First, 11));
        Assert.Null(carryables.LetGo(First, 11));
        Settle(carryables, crate, 11);
        Assert.InRange(Math.Abs(carryables.All[crate].Location.X - held.X), 0, 60);
        Assert.InRange(carryables.All[crate].Location.Z, 18, 22);
    }

    [Fact]
    public void A_device_takes_only_what_it_accepts_and_not_what_is_being_put_down()
    {
        WorldCarryables carryables = Raid(null);
        int crate = Place(carryables, default);
        Assert.Null(carryables.Take(First, CellTag));
        Assert.True(carryables.PickUp(crate, First));
        Assert.Null(carryables.HeldBy(First, "Carryable.Other"));
        Assert.Null(carryables.HeldBy(First, "Carryable.Ce"));
        Assert.Equal(crate, carryables.HeldBy(First, "Carryable")?.Index);
        Assert.Equal(crate, carryables.HeldBy(First, CellTag)?.Index);

        Assert.True(carryables.PutDown(First, 10));
        Assert.Null(carryables.Take(First, CellTag));
        Assert.NotNull(carryables.LetGo(First, 10));
        Assert.True(carryables.PickUp(crate, First));
        Assert.Equal(crate, carryables.Take(First, CellTag)?.Index);
        Assert.Equal((true, null), (carryables.All[crate].Destroyed, carryables.All[crate].Carrier));
        Assert.Null(carryables.Hands(First).Object);
        Assert.Empty(carryables.Relevant(default));
        Assert.False(carryables.PickUp(crate, Second));
    }

    [Fact]
    public void The_raid_moves_a_held_object_to_a_place_where_it_stays()
    {
        WorldCarryables carryables = Raid(World(Ground()));
        int crate = Place(carryables, default);
        Vector3D place = new(500, 500, 300);
        Assert.False(carryables.Relocate(First, CellTag, place));
        Assert.True(carryables.PickUp(crate, First));
        Assert.True(carryables.Relocate(First, CellTag, place));
        carryables.Advance(20);
        Assert.Equal((place, false, null), (carryables.All[crate].Location, carryables.All[crate].Falling, carryables.All[crate].Carrier));
        Assert.True(carryables.PickUp(crate, First));
    }

    /// <summary>The second slab is a hatch that is told to be gone while it still stands: what lay on it falls and comes to rest on it again.</summary>
    [Fact]
    public void Only_objects_that_lay_on_what_is_gone_fall()
    {
        WorldCarryables carryables = Raid(World(Ground(), new Slab(new Vector3D(1000, 0, 200), new Vector3(100, 100, 5), 0)));
        int untouched = Place(carryables, new Vector3D(1000, 0, 225));
        int beside = Place(carryables, new Vector3D(500, 0, 20));
        int held = Place(carryables, new Vector3D(1050, 50, 225));
        _raiders[First] = Standing(new Vector3D(960, 60, 205));
        Assert.True(carryables.PickUp(held, First));

        carryables.DropFrom([0], 10);
        Assert.True(carryables.All[beside].Falling);
        Assert.False(carryables.All[untouched].Falling);
        Settle(carryables, beside, 10);

        int placed = carryables.All[untouched].Revision;
        carryables.DropFrom([1], 30);
        Assert.Equal((true, placed + 1), (carryables.All[untouched].Falling, carryables.All[untouched].Revision));
        Assert.False(carryables.All[beside].Falling || carryables.All[held].Falling);
        Settle(carryables, untouched, 30);
        Assert.InRange(carryables.All[untouched].Location.Z, 223, 227);
        Assert.Equal(First, carryables.All[held].Carrier);
    }

    [Fact]
    public void Players_get_the_objects_within_the_operators_distance_nearest_first()
    {
        WorldCarryables carryables = Raid(null);
        int far = Place(carryables, new Vector3D(900, 0, 0));
        int near = Place(carryables, new Vector3D(100, 0, 0));
        Place(carryables, new Vector3D(CullDistance + 1, 0, 0));

        Assert.Equal([near, far], carryables.Relevant(default).Select(carryable => carryable.Index));
    }

    // How far ahead of the raider the crate comes to rest.
    private double Thrown(CarryRelease release)
    {
        _raiders[First] = release;
        WorldCarryables carryables = Raid(World(Ground()));
        int crate = Place(carryables, default);
        Assert.True(carryables.PickUp(crate, First));
        Assert.NotNull(carryables.LetGo(First, 10));
        Settle(carryables, crate, 10);
        return carryables.All[crate].Location.X;
    }

    // Runs the raid until the object lies still; returns when.
    private static double Settle(WorldCarryables carryables, int index, double at)
    {
        double end = at + 12;
        do
        {
            carryables.Advance(at += Tick);
        }
        while ((carryables.All[index].Falling || carryables.All[index].Carrier is not null) && at < end);

        Assert.False(carryables.All[index].Falling);
        return at;
    }

    private static int Place(WorldCarryables carryables, Vector3D location)
    {
        WorldCarryable? placed = carryables.Place(Crate, location, default, default, 0);
        Assert.NotNull(placed);
        return placed.Index;
    }

    private WorldCarryables Raid(CollisionWorld? collision) =>
        new([new CarryableDefinition(Crate, [CellTag], Box(20))], new CarryingRules(LettingGoSeconds, CullDistance, FrozenSet<string>.Empty), collision)
        {
            Carrier = id => _raiders.GetValueOrDefault(id),
        };

    private static CarryRelease Standing(Vector3D feet) => new(new PickupRelease(feet, HalfHeight, 0), 0, default, false);

    private static PickupBody Box(double half)
    {
        ImmutableArray<Vector3D> corners =
        [
            .. from x in new[] { -half, half } from y in new[] { -half, half } from z in new[] { -half, half } select new Vector3D(x, y, z),
        ];
        return new PickupBody("crate", half * Math.Sqrt(3), default, corners);
    }

    private static Slab Ground() => new(new Vector3D(0, 0, -20), new Vector3(3000, 3000, 20), 0);

    // Boxes that block falling objects, each turned about the Y axis (positive goes down along X).
    private static CollisionWorld World(params Slab[] slabs)
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        foreach (Slab slab in slabs)
        {
            int body = builder.AddBody(SyntheticMaps.Body($"slab {slab}", boxes: [SyntheticMaps.Box(slab.HalfExtents)]));
            builder.AddPlacement(body, cell, SyntheticMaps.At(slab.Center.X, slab.Center.Y, slab.Center.Z, SyntheticMaps.Rotation(slab.Degrees, 0, 1, 0)),
                CollisionChannelMask.Of(CollisionChannel.WorldDynamic));
        }

        return new CollisionWorld(builder.Build());
    }

    private readonly record struct Slab(Vector3D Center, Vector3 HalfExtents, double Degrees);
}
