using System.Numerics;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary><see cref="LootVolumePlacer"/> over a level floor at height 0, 20 m across.</summary>
public sealed class LootVolumePlacerTests
{
    private const int Seeds = 100;

    // The ground's height is where the sweep's sphere touches it, so it is not exact.
    private const double Precision = 0.5;

    private static readonly PlacementFlags s_solid = PlacementFlags.BlocksPawn | CollisionChannelMask.Of(CollisionChannel.Visibility);

    private static readonly DynamicLootVolume s_cylinder = new(DynamicLootVolumeShape.Cylinder, new Vector3D(200, 0, 0), 0, new Vector3D(300, 100, 50));

    // High enough for a tilted floor.
    private static readonly DynamicLootVolume s_tall = new(DynamicLootVolumeShape.Cylinder, new Vector3D(0, 0, 0), 0, new Vector3D(100, 100, 200));

    // Twice as long as it is wide, turned a quarter: long along Y.
    private static readonly DynamicLootVolume s_box = new(DynamicLootVolumeShape.Box, new Vector3D(-400, 0, 0), 90, new Vector3D(200, 100, 50));

    [Fact]
    public void A_container_stands_on_the_ground_inside_its_volume()
    {
        LootVolumePlacer placer = new(Floor(), null);
        for (int seed = 1; seed <= Seeds; seed++)
        {
            Vector3D round = Place(placer, Placement(s_cylinder), seed);
            Assert.True(Math.Pow(round.X - 200, 2) + Math.Pow(round.Y, 2) <= Math.Pow(300 + Precision, 2));
            Assert.Equal(0, round.Z, Precision);

            Vector3D square = Place(placer, Placement(s_box), seed);
            Assert.InRange(square.X, -500 - Precision, -300 + Precision);
            Assert.InRange(square.Y, -200 - Precision, 200 + Precision);
        }
    }

    [Fact]
    public void A_larger_volume_gets_more_of_the_containers()
    {
        LootVolumePlacer placer = new(Floor(), null);
        int inCylinder = Enumerable.Range(1, Seeds).Count(seed => Place(placer, Placement(s_cylinder, s_box), seed).X > -150);

        Assert.InRange(inCylinder, Seeds * 3 / 4, Seeds);
    }

    [Fact]
    public void Nothing_is_placed_without_ground_or_on_ground_that_is_too_steep()
    {
        DynamicLootVolume high = s_cylinder with { Location = new Vector3D(0, 0, 500) };
        Assert.Null(new LootVolumePlacer(Floor(), null).Find(Placement(high), true, new Random(1)));

        LootVolumePlacer slope = new(Floor(tilt: 30), null);
        Assert.Null(slope.Find(Placement(s_tall) with { MaxTilt = 20 }, true, new Random(1)));
        Assert.NotNull(slope.Find(Placement(s_tall), true, new Random(1)));
    }

    [Fact]
    public void A_taken_place_is_left_only_when_the_spawner_asks_for_it()
    {
        // A shelf 25 cm over the whole floor, which the sweep starts below.
        CollisionWorld shelved = Floor(shelf: 25);
        DynamicLootVolume low = s_cylinder with { HalfSize = new Vector3D(300, 100, 12) };
        Assert.Null(new LootVolumePlacer(shelved, null).Find(Placement(low), true, new Random(1)));
        Assert.NotNull(new LootVolumePlacer(shelved, null).Find(Placement(low) with { AvoidOverlap = false }, true, new Random(1)));
    }

    [Fact]
    public void A_container_turns_at_random_stays_straight_or_follows_the_ground()
    {
        LootVolumePlacer placer = new(Floor(tilt: 30), null);
        DynamicLootVolumePlacement placement = Placement(s_tall);
        Assert.True(Enumerable.Range(1, Seeds).Select(seed => placer.Find(placement, true, new Random(seed))!.Value.Rotation.Yaw).Distinct().Count() > Seeds / 2);
        Assert.Equal(default, placer.Find(placement, false, new Random(1))!.Value.Rotation);

        Rotator along = placer.Find(placement with { AlignToGround = true }, true, new Random(1))!.Value.Rotation;
        Assert.Equal(30, Math.Max(Math.Abs(along.Pitch), Math.Abs(along.Roll)), 1.0);
    }

    [Fact]
    public void On_the_navigation_mesh_a_place_is_one_the_mesh_covers()
    {
        // The mesh covers only the half of the cylinder with a positive Y.
        GroundMesh mesh = new(SyntheticGround.Build([SyntheticGround.Rectangle(-1000, 0, 1000, 1000)]));
        LootVolumePlacer placer = new(Floor(), mesh);
        DynamicLootVolumePlacement placement = Placement(s_cylinder) with { OnNavigationMesh = true };
        for (int seed = 1; seed <= Seeds; seed++)
        {
            Assert.True(Place(placer, placement, seed).Y >= -Precision);
        }

        Assert.Null(placer.Find(Placement(s_cylinder with { Location = new Vector3D(0, -900, 0) }) with { OnNavigationMesh = true }, true, new Random(1)));
    }

    private static Vector3D Place(LootVolumePlacer placer, DynamicLootVolumePlacement placement, int seed) => placer.Find(placement, true, new Random(seed))!.Value.Location;

    private static DynamicLootVolumePlacement Placement(params DynamicLootVolume[] volumes) => new(volumes, false, 40, 50, true, false);

    private static CollisionWorld Floor(double tilt = 0, double? shelf = null)
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        int slab = builder.AddBody(SyntheticMaps.Body("slab", boxes: [SyntheticMaps.Box(new Vector3(1000, 1000, 5))]));
        builder.AddPlacement(slab, cell, SyntheticMaps.At(0, 0, tilt == 0 ? -5 : 0, SyntheticMaps.Rotation(tilt, 1, 0, 0)), s_solid);
        if (shelf is { } height)
        {
            builder.AddPlacement(slab, cell, SyntheticMaps.At(0, 0, height + 5), s_solid);
        }

        return new CollisionWorld(builder.Build());
    }
}
