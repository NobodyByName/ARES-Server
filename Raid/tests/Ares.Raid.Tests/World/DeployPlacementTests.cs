using System.Numerics;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

/// <summary>Where a raider can put an item down.</summary>
public sealed class DeployPlacementTests
{
    private const double Eyes = 160;
    private const double Height = 20;

    private static readonly DeployPlacementRules s_rules = new(400, AlignWithAim: true, GroundTrace: 100);

    [Fact]
    public void An_item_lands_where_the_raider_aims_and_faces_the_same_way()
    {
        DeployPlacement place = Assert.NotNull(Find(World(Ground()), new Rotator(-45, 90, 0)));

        Assert.InRange(place.Location.Y, Eyes - 1, Eyes + 1);
        Assert.InRange(place.Location.Z, -0.1, 0.1);
        Assert.Equal(new Rotator(0, 90, 0), place.Rotation);
    }

    /// <summary>A level aim ends 400 cm ahead in the air, and the floor counts only within a metre below that.</summary>
    [Theory]
    [InlineData(90, true)]
    [InlineData(110, false)]
    public void Past_the_reach_an_item_lands_on_the_floor_below_the_end_of_it(double eyes, bool found)
    {
        DeployPlacement? place = Find(World(Ground()), default, eyes: eyes);

        Assert.Equal(found, place is not null);
        if (place is { } there)
        {
            Assert.InRange(there.Location.X, 399, 401);
        }

        Assert.Null(Find(World(Ground()), default, s_rules with { GroundTrace = 0 }, eyes));
    }

    [Theory]
    [InlineData(40, true)]
    [InlineData(50, false)]
    public void Steep_ground_is_refused(double degrees, bool found)
    {
        CollisionWorld world = World(new Slab(default, new Vector3(1000, 1000, 1), degrees));

        Assert.Equal(found, Find(world, new Rotator(-90, 0, 0)) is not null);
        Assert.NotNull(Find(world, new Rotator(-90, 0, 0), s_rules with { LevelOnly = false }));
    }

    [Fact]
    public void An_item_that_aligns_to_its_surface_stands_square_on_it()
    {
        CollisionWorld world = World(new Slab(default, new Vector3(1000, 1000, 1), 30));
        DeployPlacement place = Assert.NotNull(Find(world, new Rotator(-90, 0, 0), s_rules with { AlignToSurface = true, AlignWithAim = false }));

        Vector3D up = place.Rotation.Rotate(new Vector3D(0, 0, 1));
        Assert.InRange(up.Z, 0.86, 0.87);
        Assert.InRange(Math.Abs(up.X), 0.49, 0.51);
    }

    [Theory]
    [InlineData(15, false)]
    [InlineData(40, true)]
    public void An_item_needs_room_above_it(double ceiling, bool found)
    {
        // A low board over the place, which the raider looks under from the side.
        CollisionWorld world = World(Ground(), new Slab(new Vector3D(300, 0, ceiling + 1), new Vector3(20, 200, 1), 0));

        Assert.Equal(found, Find(world, new Rotator(-Math.Atan2(12, 300) * 180 / Math.PI, 0, 0), eyes: 12) is not null);
    }

    [Theory]
    [InlineData(160, false)]
    [InlineData(300, true)]
    public void An_item_is_not_put_into_a_character(double away, bool found) =>
        Assert.Equal(found, Find(World(Ground()), new Rotator(-45, 0, 0), characters: new Vector3D(away, 0, 92)) is not null);

    /// <summary>The end of the reach is past a wall top, and the floor behind that wall is out of sight.</summary>
    [Fact]
    public void A_floor_out_of_sight_is_refused()
    {
        Slab wall = new(new Vector3D(380, 0, 40), new Vector3(5, 500, 40), 0);

        Assert.NotNull(Find(World(Ground()), default, eyes: 95));
        Assert.Null(Find(World(Ground(), wall), default, eyes: 95));
    }

    /// <summary>While the button is held, the raider may back off a metre more than the reach, whatever they look at.</summary>
    [Theory]
    [InlineData(490, null, true)]
    [InlineData(510, null, false)]
    [InlineData(490, 40, true)]
    [InlineData(490, 0, false)]
    public void The_place_stays_as_long_as_the_raider_is_near_and_nobody_steps_on_it(double away, int? character, bool allowed)
    {
        CollisionWorld world = World(Ground());
        DeployPlacement place = Assert.NotNull(Find(world, new Rotator(-45, 0, 0)));
        Vector3D eyes = place.Location with { X = place.Location.X - away, Z = Eyes };
        Vector3D[] characters = character is { } beside ? [place.Location with { Y = place.Location.Y + (2 * beside), Z = 92 }] : [];

        Assert.Equal(allowed, place.StillAllowed(world, eyes, s_rules, Height, characters));
    }

    private static DeployPlacement? Find(CollisionWorld world, Rotator aim, DeployPlacementRules? rules = null, double eyes = Eyes, params Vector3D[] characters) =>
        DeployPlacement.Find(world, new Vector3D(0, 0, eyes), aim, rules ?? s_rules, Height, characters);

    internal static Slab Ground() => new(new Vector3D(0, 0, -20), new Vector3(3000, 3000, 20), 0);

    // Boxes that block sight, projectiles and sound, each turned about the Y axis.
    internal static CollisionWorld World(params Slab[] slabs)
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        foreach (Slab slab in slabs)
        {
            int body = builder.AddBody(SyntheticMaps.Body($"slab {slab}", boxes: [SyntheticMaps.Box(slab.HalfExtents)]) with { TraceFlag = CollisionTraceFlag.SimpleAsComplex });
            builder.AddPlacement(body, cell, SyntheticMaps.At(slab.Center.X, slab.Center.Y, slab.Center.Z, SyntheticMaps.Rotation(slab.Degrees, 0, 1, 0)),
                CollisionChannelMask.Of(CollisionChannel.Visibility) | CollisionChannelMask.Of(GameCollisionChannels.AiTraceProjectile) | CollisionChannelMask.Of(GameCollisionChannels.AudioOcclusion));
        }

        return new CollisionWorld(builder.Build());
    }

    internal readonly record struct Slab(Vector3D Center, Vector3 HalfExtents, double Degrees);
}
