using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World.Navigation;

public sealed class ArcFlightPathingTests
{
    // A 200 m square loop at 50 m height, as in the flight tests.
    private static readonly SplinePathPlacement s_square = new("Square", true)
    {
        Points = [new Vector3D(0, 0, 5000), new Vector3D(20000, 0, 5000), new Vector3D(20000, 20000, 5000), new Vector3D(0, 20000, 5000)],
    };

    private static readonly ArcSpawner s_spawner = new("Spawner", "Spawner", "BP_SplineStaticSpawner_AirSmall", new Vector3D(19000, 1000, 4000), 0,
        "EGT_StaticWorld_WaspSingle", ["DA_EnemyType_LightDrone_02"], ["Square"], 4500, 2000);

    [Fact]
    public void With_air_navigation_it_flies_around_a_tree_on_its_route_and_smoothly()
    {
        // A tree 8 m wide and 20 m tall on the route; the octree holds it Grown by a voxel, as the game's does.
        ArcMovementProfile profile = ShippedContent.Value.ArcProfiles[Arcs.Wasp].Flight! with { TurnBackChance = 0 };
        ArcHomePoints homes = ArcRoutes.HomePoints(s_spawner, s_square, 6300);
        Vector3D tree = homes.PointAt(homes.Length / 4);
        const double Half = 400;
        const double Height = 1000;
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("/Game/Pioneer/Environment/South/Forest/Vegetation/Tree_01/SM_Tree.SM_Tree",
            boxes: [SyntheticMaps.Box(new System.Numerics.Vector3((float)Half, (float)Half, (float)Height))])), cell, SyntheticMaps.At(tree.X, tree.Y, tree.Z),
            CollisionChannelMask.Of(GameCollisionChannels.Minion), PhysicalSurfaceType.Wood);
        const double Grown = Half + 100;
        AirNavigationOctree octree = SyntheticOctree.Build(100, 9, new Vector3D(-6400, -6400, 0),
            [(new Vector3D(tree.X - Grown, tree.Y - Grown, tree.Z - Height - 100), new Vector3D(tree.X + Grown, tree.Y + Grown, tree.Z + Height + 100))]);
        CollisionWorld world = new(builder.Build()) { Air = new AirNavigation(new MapAirNavigation(GameBuild.GameDataBuildId, "Test_P", [octree])) };

        ArcFlight flight = new(profile, homes, 0, s_spawner.GroupSearchRadius, world, 3);
        bool passed = false;
        double fastestTurn = 0;
        double lastYaw = flight.Pose.Yaw;
        flight.Advance(0);
        for (int step = 1; step <= 1200 * 10; step++)
        {
            flight.Advance(step / 10.0);
            Vector3D at = flight.Pose.Location;
            Assert.False(Math.Abs(at.X - tree.X) < Half + profile.BodyRadius && Math.Abs(at.Y - tree.Y) < Half + profile.BodyRadius
                && Math.Abs(at.Z - tree.Z) < Height + profile.BodyRadius, $"inside the tree at {at}");
            passed |= Math.Abs(at.X - tree.X) < 2000 && Math.Abs(at.Y - tree.Y) < 2000;
            double speed = Math.Sqrt((flight.Pose.Velocity.X * flight.Pose.Velocity.X) + (flight.Pose.Velocity.Y * flight.Pose.Velocity.Y));
            if (speed > 150)
            {
                fastestTurn = Math.Max(fastestTurn, Math.Abs(Math.IEEERemainder(flight.Pose.Yaw - lastYaw, 2 * Math.PI)) * 10 * 180 / Math.PI);
            }

            lastYaw = flight.Pose.Yaw;
        }

        Assert.True(passed, "it never came by the tree");
        Assert.Equal(0, flight.Detours);
        Assert.InRange(fastestTurn, 0, profile.TurnRate * 180 / Math.PI * 1.01);
    }

    [Fact]
    public void Without_air_navigation_the_flight_is_the_same_as_before()
    {
        ArcMovementProfile profile = ShippedContent.Value.ArcProfiles[Arcs.Wasp].Flight!;
        ArcHomePoints homes = ArcRoutes.HomePoints(s_spawner, s_square, 6300);
        CollisionWorld bare = new(SyntheticMaps.Builder().Build());
        CollisionWorld open = new(SyntheticMaps.Builder().Build())
        {
            Air = new AirNavigation(new MapAirNavigation(GameBuild.GameDataBuildId, "Test_P", [SyntheticOctree.Build(100, 9, new Vector3D(-6400, -6400, 0), [])])),
        };
        ArcFlight without = new(profile, homes, 2, 4500, bare, 7);
        ArcFlight with = new(profile, homes, 2, 4500, open, 7);
        without.Advance(0);
        with.Advance(0);
        for (int step = 1; step <= 3000; step++)
        {
            without.Advance(step / 10.0);
            with.Advance(step / 10.0);
        }

        // In open air the octree changes nothing.
        Assert.Equal(without.Pose, with.Pose);
    }
}
