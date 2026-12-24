using System.Collections.Frozen;
using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Navigation;
using Ares.Raid.World.Sight;
using Ares.Structs.Core;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World.Navigation;

public sealed class BlockerAvoidanceTests
{
    // Bushes have no collision; each is a sphere of the default radius (1 m) times its scale.
    private const string Bush = GameNames.SocketTags.AiVisibilityBlocker + ".Bush_01_A";

    // Flights and paths at 50 m height, a metre above the ground of the octree around the bush, so that its cells there are small.
    private const double Height = 5000;
    private const double GroundTop = 4900;

    private static readonly VisibilityBlockerRadii s_radii = new(100, new Dictionary<string, double>().ToFrozenDictionary(StringComparer.OrdinalIgnoreCase));

    // A 200 m square loop, as in the flight tests.
    private static readonly SplinePathPlacement s_square = new("Square", true)
    {
        Points = [new Vector3D(0, 0, Height), new Vector3D(20000, 0, Height), new Vector3D(20000, 20000, Height), new Vector3D(0, 20000, Height)],
    };

    private static readonly ArcSpawner s_spawner = new("Spawner", "Spawner", "BP_SplineStaticSpawner_AirSmall", new Vector3D(19000, 1000, Height), 0,
        "EGT_StaticWorld_WaspSingle", ["DA_EnemyType_LightDrone_02"], ["Square"], 4500, 2000);

    private static readonly ArcMovementProfile s_profile = ShippedContent.Value.ArcProfiles[Arcs.Wasp].Flight! with { TurnBackChance = 0 };

    [Fact]
    public void A_path_goes_around_a_bush_on_the_straight_way_and_keeps_its_margin()
    {
        Vector3D bush = new(10000, 10000, Height);
        const double Radius = 300;
        CollisionWorld world = World(bush, Radius / 100);
        AirPathfinder finder = new(world.Air!.For(s_profile.BodyRadius)!, ArcPathingProfile.Default, world, s_profile.BodyRadius);
        AirPath path = finder.Find(bush with { X = bush.X - 1500 }, bush with { X = bush.X + 1500 }, 320)!;

        double keep = Radius + s_profile.BodyRadius + ArcPathingProfile.Default.BlockerMargin;
        Assert.InRange(Nearest(path.Points, bush), keep - 1, double.PositiveInfinity);
        Assert.InRange(path.Length, 3000, 6000);

        // Without avoidance the path runs straight through it.
        AirPathfinder ignoring = new(world.Air.For(s_profile.BodyRadius)!, ArcPathingProfile.Default with { AvoidBlockers = false }, world, s_profile.BodyRadius);
        Assert.Equal(0, Nearest(ignoring.Find(bush with { X = bush.X - 1500 }, bush with { X = bush.X + 1500 }, 320)!.Points, bush), 1);
    }

    [Fact]
    public void A_flight_goes_around_a_bush_on_its_route()
    {
        ArcHomePoints homes = ArcRoutes.HomePoints(s_spawner, s_square, 6300);
        Vector3D bush = homes.PointAt(homes.Length / 4);
        const double Radius = 300;
        CollisionWorld world = World(bush, Radius / 100);

        (double nearest, bool passed) = Fly(new ArcFlight(s_profile, homes, 0, s_spawner.GroupSearchRadius, world, 3), bush, 1200);
        Assert.True(passed, "it never came by the bush");
        Assert.InRange(nearest, Radius + s_profile.BodyRadius, double.PositiveInfinity);

        (double through, _) = Fly(new ArcFlight(s_profile with { Pathing = s_profile.Pathing with { AvoidBlockers = false } }, homes, 0, s_spawner.GroupSearchRadius, world, 3),
            bush, 1200);
        Assert.InRange(through, 0, Radius);
    }

    [Fact]
    public void Around_its_home_point_a_flight_pauses_outside_a_bush_there()
    {
        // A bush 16 m wide on the home point: most points it picks around the home point lie in it.
        ArcHomePoints alone = ArcRoutes.HomePoints(s_spawner, null, 6300);
        Vector3D bush = alone.Points[0];
        const double Radius = 800;
        CollisionWorld world = World(bush, Radius / 100);

        (double nearest, bool passed) = Fly(new ArcFlight(s_profile, alone, 0, s_spawner.GroupSearchRadius, world, 5), bush, 600);
        Assert.True(passed);
        Assert.InRange(nearest, Radius + s_profile.BodyRadius, double.PositiveInfinity);

        (double inside, _) = Fly(new ArcFlight(s_profile with { Pathing = s_profile.Pathing with { AvoidBlockers = false } }, alone, 0, s_spawner.GroupSearchRadius, world, 5),
            bush, 600);
        Assert.InRange(inside, 0, Radius);
    }

    // A world without collision but with a bush and, around it, the ground of an octree a metre under the height flown.
    private static CollisionWorld World(Vector3D bush, double scale)
    {
        MapVisibilityBlockers blockers = new(GameBuild.GameDataBuildId, "Test_P", [Bush], [],
            [new VisibilityBlocker(0, MapVisibilityBlockers.BaseMap, new Vector3((float)bush.X, (float)bush.Y, (float)bush.Z), new Vector3((float)scale))]);
        AirNavigationOctree octree = SyntheticOctree.Build(100, 9, new Vector3D(-6400, -6400, 0),
            [(new Vector3D(bush.X - 3000, bush.Y - 3000, 0), new Vector3D(bush.X + 3000, bush.Y + 3000, GroundTop))]);
        return new CollisionWorld(SyntheticMaps.Builder().Build())
        {
            Air = new AirNavigation(new MapAirNavigation(GameBuild.GameDataBuildId, "Test_P", [octree])),
            Blockers = new VisibilityBlockerIndex(blockers, s_radii),
        };
    }

    // Flies for a while: the nearest it came to the bush once it was first clear of it (it may start in it), and whether it
    // came within 20 m.
    private static (double Nearest, bool Passed) Fly(ArcFlight flight, Vector3D bush, int seconds)
    {
        double nearest = double.PositiveInfinity;
        bool left = false;
        bool passed = false;
        flight.Advance(0);
        for (int step = 1; step <= seconds * 10; step++)
        {
            flight.Advance(step / 10.0);
            double distance = ArcRoutes.Distance(flight.Pose.Location, bush);
            left |= distance > 1000;
            passed |= distance < 2000;
            nearest = left ? Math.Min(nearest, distance) : nearest;
        }

        return (nearest, passed);
    }

    // The nearest a polyline comes to a point.
    private static double Nearest(IReadOnlyList<Vector3D> points, Vector3D point) =>
        points.Zip(points.Skip(1)).Min(segment =>
        {
            (Vector3D start, Vector3D end) = segment;
            (double x, double y, double z) = (end.X - start.X, end.Y - start.Y, end.Z - start.Z);
            double squared = (x * x) + (y * y) + (z * z);
            double share = squared > 0 ? Math.Clamp((((point.X - start.X) * x) + ((point.Y - start.Y) * y) + ((point.Z - start.Z) * z)) / squared, 0, 1) : 0;
            return ArcRoutes.Distance(new Vector3D(start.X + (x * share), start.Y + (y * share), start.Z + (z * share)), point);
        });
}
