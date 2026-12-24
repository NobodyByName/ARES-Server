using System.Numerics;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using static Ares.Raid.Tests.World.Collision.SyntheticMaps;

namespace Ares.Raid.Tests.World;

public sealed class ArcBulletTraceTests
{
    private const float Speed = 40000;
    private const float Range = 80000;
    private const double Gravity = 980;
    private const double Tolerance = 1.5;

    private static readonly PlacementFlags s_bullets = CollisionChannelMask.Of(ArcWeaponDefaults.BulletTraceChannel);

    private static readonly CollisionBody s_wall = Body("wall", boxes: [Box(new Vector3(50, 20000, 20000))]) with
    {
        TraceFlag = CollisionTraceFlag.SimpleAsComplex,
    };

    [Fact]
    public void A_bullet_stops_at_the_first_wall_with_its_normal_and_direction()
    {
        CollisionWorld world = World(s_bullets, null, [5050, 9050]);

        ArcBulletImpact impact = Assert.NotNull(ArcBulletTrace.Trace(world, default, new Vector3(Speed, 0, 0), Range, 1));

        const double Seconds = 5000 / Speed;
        Assert.Equal(5000, impact.Point.X, Tolerance);
        Assert.Equal(-Gravity * Seconds * Seconds / 2, impact.Point.Z, Tolerance);
        Assert.Equal(-1, impact.Normal.X, 1e-4);
        Assert.Equal(1, impact.Direction.Length(), 1e-5);
        Assert.Equal(-Gravity * Seconds / Speed, impact.Direction.Z, 1e-4);
        Assert.Equal(Seconds, impact.Seconds, 1e-5);
    }

    [Fact]
    public void A_bullet_passes_through_what_does_not_block_bullets()
    {
        CollisionWorld world = World(PlacementFlags.BlocksPawn, null, [5050]);

        Assert.Null(ArcBulletTrace.Trace(world, default, new Vector3(Speed, 0, 0), Range, 1));
    }

    [Fact]
    public void A_bullet_fired_into_the_sky_hits_nothing()
    {
        CollisionWorld world = World(s_bullets, -300, [-5050]);
        float component = Speed / MathF.Sqrt(2);

        Assert.Null(ArcBulletTrace.Trace(world, default, new Vector3(component, 0, component), Range, 1));
    }

    [Fact]
    public void Gravity_bends_the_path_over_a_long_range()
    {
        CollisionWorld wall = World(s_bullets, null, [40050]);
        CollisionWorld ground = World(s_bullets, -300, []);

        ArcBulletImpact drop = Assert.NotNull(ArcBulletTrace.Trace(wall, default, new Vector3(Speed, 0, 0), Range, 1));
        ArcBulletImpact landing = Assert.NotNull(ArcBulletTrace.Trace(ground, default, new Vector3(Speed, 0, 0), Range, 1));
        ArcBulletImpact heavier = Assert.NotNull(ArcBulletTrace.Trace(ground, default, new Vector3(Speed, 0, 0), Range, 2));
        ArcBulletImpact straight = Assert.NotNull(ArcBulletTrace.Trace(wall, default, new Vector3(Speed, 0, 0), Range, 0));

        Assert.Equal(-Gravity / 2, drop.Point.Z, Tolerance);
        Assert.Equal(Speed * Math.Sqrt(600 / Gravity), landing.Point.X, 100.0);
        Assert.Equal(-300, landing.Point.Z, Tolerance);
        Assert.Equal(1, landing.Normal.Z, 1e-4);
        Assert.Equal(-Math.Sqrt(600 * Gravity) / Speed, landing.Direction.Z, 1e-3);
        Assert.Equal(Speed * Math.Sqrt(600 / (2 * Gravity)), heavier.Point.X, 100.0);
        Assert.Equal(0, straight.Point.Z, 1e-3);
        Assert.Equal(Vector3.UnitX, straight.Direction);
    }

    [Fact]
    public void A_bullet_stops_at_its_range()
    {
        CollisionWorld world = World(s_bullets, null, [5050]);
        Vector3 velocity = new(Speed, 0, 0);

        Assert.Null(ArcBulletTrace.Trace(world, default, velocity, 4990, 1));
        Assert.Null(ArcBulletTrace.Trace(world, default, velocity, 4990, 0));
        Assert.NotNull(ArcBulletTrace.Trace(world, default, velocity, 5010, 1));
        Assert.Null(ArcBulletTrace.Trace(world, default, velocity, 0, 1));
    }

    // Walls 100 cm thick across the X axis, centred on the given X positions, over an optional flat landscape at the
    // given height that spans 1 km along X from 10 m behind the origin and 1 km along Y.
    private static CollisionWorld World(PlacementFlags flags, short? ground, double[] walls)
    {
        MapCollisionBuilder builder = Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        int body = builder.AddBody(s_wall);
        foreach (double x in walls)
        {
            builder.AddPlacement(body, cell, At(x, 0, 0), flags);
        }

        if (ground is { } height)
        {
            builder.AddHeightField(FlatTile(cell, new Vector3D(-1000, -50000, 0), 5000, 1, 21, height));
        }

        return new CollisionWorld(builder.Build());
    }
}
