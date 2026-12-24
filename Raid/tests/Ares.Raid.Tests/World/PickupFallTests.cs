using System.Collections.Immutable;
using System.Numerics;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Loot;

namespace Ares.Raid.Tests.World;

public sealed class PickupFallTests
{
    private const double HalfHeight = 90;
    private const int AllSteps = 100000;

    // A rifle lying flat, a tall bottle standing on its origin and a thin plate, as boxes.
    private static readonly PickupBody s_rifle = Box("rifle", new Vector3D(-40, -4, -12), new Vector3D(60, 4, 10));
    private static readonly PickupBody s_bottle = Box("bottle", new Vector3D(-5, -5, 0), new Vector3D(5, 5, 34));
    private static readonly PickupBody s_plate = Box("plate", new Vector3D(-20, -30, -2), new Vector3D(20, 30, 2));

    public static TheoryData<string> Bodies => ["rifle", "bottle", "plate", "unknown"];

    [Theory]
    [MemberData(nameof(Bodies))]
    public void An_item_falls_from_the_height_of_the_characters_middle_bounces_and_comes_to_rest_on_the_ground(string name)
    {
        PickupFall fall = PickupFall.Start(World(Ground()), Body(name), Standing(0));

        // Ahead of the character, turned with it, at rest until gravity takes it.
        Assert.Equal((new Vector3D(Pickups.DropDistance, 0, HalfHeight), new Rotator(0, 0, 0)), (fall.Location, fall.Rotation));
        fall.Advance(0.2, AllSteps);
        Assert.InRange(fall.Velocity.Z, -197, -195);
        Assert.InRange(fall.Location.Z, HalfHeight - 23, HalfHeight - 18);
        Assert.False(fall.Resting);

        double restedAt = Settle(fall);
        Assert.InRange(restedAt, 0.5, 4);
        AssertOnGround(fall, Body(name), _ => 0);
        Assert.InRange(Math.Abs(fall.Location.X - Pickups.DropDistance) + Math.Abs(fall.Location.Y), 0, 80);
        Assert.Equal((default, default), (fall.Velocity, fall.AngularVelocity));

        // From then on nothing changes.
        Vector3D rest = fall.Location;
        fall.Advance(100, AllSteps);
        Assert.Equal(rest, fall.Location);
    }

    [Theory]
    [MemberData(nameof(Bodies))]
    public void On_a_slope_an_item_lies_along_the_surface(string name)
    {
        const double Degrees = 20;
        CollisionWorld world = World(new Slab(new Vector3D(0, 0, 0), new Vector3(2000, 2000, 20), Degrees));
        double top = 20 / Math.Cos(Degrees * Math.PI / 180);
        PickupFall fall = PickupFall.Start(world, Body(name), Standing(top));
        Settle(fall);

        AssertOnGround(fall, Body(name), place => top - (place.X * Math.Tan(Degrees * Math.PI / 180)));
    }

    [Fact]
    public void An_item_that_slides_down_a_steep_slope_stops_at_its_foot()
    {
        const double Degrees = 50;
        double slope = Math.Tan(Degrees * Math.PI / 180);
        double top = 200 + (20 / Math.Cos(Degrees * Math.PI / 180));
        CollisionWorld world = World(Ground(), new Slab(new Vector3D(0, 0, 200), new Vector3(400, 500, 20), Degrees));

        // It leaves the character above the slope, whose foot is about two metres ahead.
        PickupFall fall = PickupFall.Start(world, s_plate, Standing(200));
        Assert.Equal(Pickups.DropDistance, fall.Location.X);
        Settle(fall);

        Assert.InRange(fall.Location.X, (top / slope) - 30, 600);
        AssertOnGround(fall, s_plate, place => Math.Max(0, top - (place.X * slope)));
    }

    [Fact]
    public void On_stairs_an_item_rests_on_the_steps_and_not_in_them()
    {
        Slab[] steps = [.. Enumerable.Range(0, 12).Select(step => new Slab(new Vector3D(60 + (30 * step), 0, -110 - (18 * step)), new Vector3(15, 300, 100), 0)),
            new(new Vector3D(-250, 0, -100), new Vector3(295, 300, 100), 0), new(new Vector3D(700, 0, -326), new Vector3(295, 300, 100), 0)];
        foreach (PickupBody body in new[] { s_rifle, s_bottle, s_plate })
        {
            PickupFall fall = PickupFall.Start(World(steps), body, Standing(0));
            Settle(fall);

            // No corner lies in a step, and some corner touches one.
            Assert.InRange(Corners(fall, body).Min(corner => corner.Z - StepBelow(corner.X)), -3, 3);
        }

        return;

        static double StepBelow(double x) => x < 45 ? 0 : x >= 405 ? -226 : -10 - (18 * Math.Floor((x - 45) / 30));
    }

    [Fact]
    public void A_floor_as_thin_as_a_sheet_stops_an_item_after_a_long_fall()
    {
        CollisionWorld world = World(new Slab(new Vector3D(0, 0, -3000), new Vector3(1000, 1000, 0.5F), 0), new Slab(new Vector3D(0, 0, -4000), new Vector3(1000, 1000, 10), 0));
        foreach (PickupBody body in new[] { s_rifle, s_bottle, s_plate })
        {
            PickupFall fall = PickupFall.Start(world, body, Standing(0));
            Assert.InRange(Settle(fall), 2.4, 6);
            AssertOnGround(fall, body, _ => -2999.5);
        }
    }

    [Fact]
    public void With_a_wall_in_front_the_item_falls_at_the_characters_own_place()
    {
        CollisionWorld world = World(Ground(), new Slab(new Vector3D(100, 0, 100), new Vector3(10, 500, 200), 0));

        PickupFall fall = PickupFall.Start(world, s_rifle, Standing(0));
        Assert.Equal(new Vector3D(0, 0, HalfHeight), fall.Location);
        Settle(fall);

        AssertOnGround(fall, s_rifle, _ => 0);
        Assert.All(Corners(fall, s_rifle), corner => Assert.InRange(corner.X, -200, 92));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Without_ground_below_the_item_lies_at_the_height_of_the_characters_feet(bool collision)
    {
        CollisionWorld? world = collision ? World(new Slab(new Vector3D(-1000, 0, -10), new Vector3(950, 1000, 10), 0)) : null;

        PickupFall fall = PickupFall.Start(world, s_bottle, Standing(0));
        Settle(fall);

        AssertOnGround(fall, s_bottle, _ => 0);
        Assert.InRange(fall.Location.X, 20, 180);
    }

    [Fact]
    public void An_item_that_leaves_the_last_ground_ends_at_the_characters_feet()
    {
        // The only ground below is a steep slide into nothing.
        CollisionWorld world = World(new Slab(new Vector3D(100, 0, -100), new Vector3(60, 200, 5), 60));

        PickupFall fall = PickupFall.Start(world, s_bottle, Standing(0));
        Assert.InRange(Settle(fall), 9.5, 10.5);

        Assert.Equal(new Vector3D(0, 0, 0), fall.Location);
    }

    [Fact]
    public void Next_to_a_hatch_or_elevator_the_item_lands_level_with_the_feet_when_the_map_has_no_ground_there()
    {
        // The map's ground lies 60 cm below what the character stands on.
        CollisionWorld world = World(Ground());
        PickupRelease release = Standing(60) with { OnRaidActor = true };
        PickupFall onActor = PickupFall.Start(world, s_bottle, release);
        PickupFall elsewhere = PickupFall.Start(world, s_bottle, release with { OnRaidActor = false });
        PickupFall onGround = PickupFall.Start(world, s_bottle, Standing(0) with { OnRaidActor = true });
        Settle(onActor);
        Settle(elsewhere);
        Settle(onGround);

        AssertOnGround(onActor, s_bottle, _ => 60);
        AssertOnGround(elsewhere, s_bottle, _ => 0);
        AssertOnGround(onGround, s_bottle, _ => 0);
    }

    [Fact]
    public void In_front_of_a_hatch_the_item_falls_at_the_characters_own_place()
    {
        PickupFall fall = PickupFall.Start(World(Ground()), s_bottle, Standing(0) with { Blocked = true });

        Assert.Equal(new Vector3D(0, 0, HalfHeight), fall.Location);
    }

    [Fact]
    public void Laying_an_item_down_puts_its_lowest_side_on_the_surface_and_tilts_it_with_the_ground()
    {
        CollisionWorld slope = World(new Slab(new Vector3D(0, 0, 0), new Vector3(1000, 1000, 20), 20));
        CollisionHit hit = Assert.NotNull(slope.Raycast(new Vector3D(0, 0, 200), -Vector3.UnitZ, 500, CollisionChannel.WorldDynamic, CollisionComplexity.Simple));

        (Vector3D location, Rotator rotation) = PickupFall.Lay(hit, 0, s_rifle);
        Assert.InRange(Math.Sqrt(Math.Pow(location.X - hit.Point.X, 2) + Math.Pow(location.Z - hit.Point.Z, 2)), 11.9, 12.1);
        Assert.InRange(rotation.Pitch, -20.1, -19.9);

        Assert.Equal((hit.Point, new Rotator(0, 30, 0)), PickupFall.Lay(hit, 30, null));
    }

    [Fact]
    public void A_late_tick_is_caught_up_over_the_next_ones()
    {
        PickupFall fall = PickupFall.Start(World(Ground()), s_bottle, Standing(0));

        fall.Advance(1, 6);
        Assert.InRange(fall.Velocity.Z, -99, -97);
        fall.Advance(1, 6);
        Assert.InRange(fall.Velocity.Z, -197, -195);
    }

    private static PickupBody Body(string name) => name switch { "rifle" => s_rifle, "bottle" => s_bottle, "plate" => s_plate, _ => null! };

    private static PickupBody Box(string name, Vector3D lowest, Vector3D highest)
    {
        ImmutableArray<Vector3D> corners =
        [
            .. from x in new[] { lowest.X, highest.X } from y in new[] { lowest.Y, highest.Y } from z in new[] { lowest.Z, highest.Z } select new Vector3D(x, y, z),
        ];
        Vector3D size = new(highest.X - lowest.X, highest.Y - lowest.Y, highest.Z - lowest.Z);
        return new PickupBody(name, Math.Sqrt((size.X * size.X) + (size.Y * size.Y) + (size.Z * size.Z)) / 2,
            new Vector3D((lowest.X + highest.X) / 2, (lowest.Y + highest.Y) / 2, (lowest.Z + highest.Z) / 2), corners);
    }

    private static PickupRelease Standing(double height) => new(new Vector3D(0, 0, height), HalfHeight, 0);

    private static Slab Ground() => new(new Vector3D(0, 0, -20), new Vector3(3000, 3000, 20), 0);

    // Boxes that block falling items, each turned about the Y axis (positive goes down along X).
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

    // Runs a fall in server ticks until it rests; returns when it did.
    private static double Settle(PickupFall fall)
    {
        double seconds = 0;
        while (!fall.Resting && seconds < 11)
        {
            seconds += 1.0 / 30;
            fall.Advance(seconds, AllSteps);
        }

        Assert.True(fall.Resting);
        return seconds;
    }

    private static IEnumerable<Vector3D> Corners(PickupFall fall, PickupBody body)
    {
        // The engine's rotation matrix of a rotator: where its X, Y and Z axes point.
        (double sinPitch, double cosPitch) = Math.SinCos(fall.Rotation.Pitch * Math.PI / 180);
        (double sinYaw, double cosYaw) = Math.SinCos(fall.Rotation.Yaw * Math.PI / 180);
        (double sinRoll, double cosRoll) = Math.SinCos(fall.Rotation.Roll * Math.PI / 180);
        Vector3D forward = new(cosPitch * cosYaw, cosPitch * sinYaw, sinPitch);
        Vector3D right = new((sinRoll * sinPitch * cosYaw) - (cosRoll * sinYaw), (sinRoll * sinPitch * sinYaw) + (cosRoll * cosYaw), -sinRoll * cosPitch);
        Vector3D up = new(-((cosRoll * sinPitch * cosYaw) + (sinRoll * sinYaw)), (cosYaw * sinRoll) - (cosRoll * sinPitch * sinYaw), cosRoll * cosPitch);
        return body.Points.Select(point => new Vector3D(
            fall.Location.X + (point.X * forward.X) + (point.Y * right.X) + (point.Z * up.X),
            fall.Location.Y + (point.X * forward.Y) + (point.Y * right.Y) + (point.Z * up.Y),
            fall.Location.Z + (point.X * forward.Z) + (point.Y * right.Z) + (point.Z * up.Z)));
    }

    // The item touches the ground with some corner and has none in it, to about the whole centimetres it lies at.
    private static void AssertOnGround(PickupFall fall, PickupBody? body, Func<Vector3D, double> ground)
    {
        if (body is null)
        {
            Assert.InRange(fall.Location.Z - ground(fall.Location), -1, 25);
            return;
        }

        Assert.InRange(Corners(fall, body).Min(corner => corner.Z - ground(corner)), -1.5, 1.5);
    }

    private readonly record struct Slab(Vector3D Center, Vector3 HalfExtents, double Degrees);
}
