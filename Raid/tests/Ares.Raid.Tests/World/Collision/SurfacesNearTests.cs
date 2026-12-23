using System.Numerics;
using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using static Ares.Raid.Tests.World.Collision.SyntheticMaps;
using NumericsQuaternion = System.Numerics.Quaternion;

namespace Ares.Raid.Tests.World.Collision;

public sealed class SurfacesNearTests
{
    private const PlacementFlags Pawn = PlacementFlags.BlocksPawn;

    private readonly SurfacePlane[] _surfaces = new SurfacePlane[8];

    [Fact]
    public void A_sphere_in_a_corner_finds_the_floor_and_the_wall_nearest_first()
    {
        MapCollisionBuilder builder = Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        builder.AddPlacement(builder.AddBody(Body("wall", boxes: [Box(new Vector3(10, 1000, 1000))])), cell, At(110, 0, 0), Pawn);
        builder.AddPlacement(builder.AddBody(Body("floor", hulls: [BoxHull(new Vector3(-1000, -1000, -10), new Vector3(1000, 1000, 0))])), cell, At(0, 0, 0), Pawn);
        CollisionWorld world = new(builder.Build());

        Assert.Equal(2, world.SurfacesNear(new Vector3D(75, 0, 50), NumericsQuaternion.Identity, 30, 30, 25, Pawn, _surfaces));
        AssertSurface(new Vector3D(100, 0, 50), -Vector3.UnitX, -5, _surfaces[0]);
        AssertSurface(new Vector3D(75, 0, 0), Vector3.UnitZ, 20, _surfaces[1]);

        Assert.Equal(1, world.SurfacesNear(new Vector3D(75, 0, 50), NumericsQuaternion.Identity, 30, 30, 15, Pawn, _surfaces));
        Assert.Equal(0, world.SurfacesNear(new Vector3D(0, 0, 50), NumericsQuaternion.Identity, 30, 30, 15, Pawn, _surfaces));
    }

    [Fact]
    public void Only_the_nearest_surfaces_are_kept_when_there_is_no_room_for_all()
    {
        MapCollisionBuilder builder = Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        builder.AddPlacement(builder.AddBody(Body("wall", boxes: [Box(new Vector3(10, 1000, 1000))])), cell, At(110, 0, 0), Pawn);
        builder.AddPlacement(builder.AddBody(Body("floor", boxes: [Box(new Vector3(1000, 1000, 10))])), cell, At(0, 0, -10), Pawn);
        CollisionWorld world = new(builder.Build());
        SurfacePlane[] one = new SurfacePlane[1];

        Assert.Equal(1, world.SurfacesNear(new Vector3D(50, 0, 40), NumericsQuaternion.Identity, 30, 30, 25, Pawn, one));
        AssertSurface(new Vector3D(50, 0, 0), Vector3.UnitZ, 10, one[0]);
    }

    [Fact]
    public void A_flat_landscape_is_one_surface_that_also_pushes_up_what_lies_below_it()
    {
        MapCollisionBuilder builder = Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        builder.AddHeightField(FlatTile(cell, default, 100, 1, 9, 0));
        CollisionWorld world = new(builder.Build());

        Assert.Equal(1, world.SurfacesNear(new Vector3D(290, 310, 60), NumericsQuaternion.Identity, 40, 40, 60, Pawn, _surfaces));
        AssertSurface(new Vector3D(290, 310, 0), Vector3.UnitZ, 20, _surfaces[0]);

        Assert.Equal(1, world.SurfacesNear(new Vector3D(320, 340, -10), NumericsQuaternion.Identity, 40, 40, 5, Pawn, _surfaces));
        AssertSurface(new Vector3D(320, 340, 0), Vector3.UnitZ, -50, _surfaces[0]);
    }

    private static void AssertSurface(Vector3D point, Vector3 normal, double gap, SurfacePlane surface)
    {
        Assert.Equal(gap, surface.Gap, 0.01);
        Assert.True((surface.Normal - normal).Length() < 0.001, $"normal {surface.Normal}");
        Assert.True(Math.Abs(((surface.Point.X - point.X) * normal.X) + ((surface.Point.Y - point.Y) * normal.Y) + ((surface.Point.Z - point.Z) * normal.Z)) < 0.01, $"point {surface.Point}");
    }
}
