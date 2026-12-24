using System.Buffers.Binary;
using System.Collections.Immutable;
using System.Numerics;
using Ares.Common.Maps;
using Ares.Structs.Core;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Quaternion = System.Numerics.Quaternion;

namespace Ares.Common.Tests;

public sealed class MapCollisionFileTests
{
    private const string MapName = "/Game/Maps/Test/Test_P";

    [Fact]
    public void A_map_round_trips_with_all_its_parts()
    {
        MapCollision map = BuildSampleMap();
        MapCollision read = RoundTrip(map);

        Assert.Equal(GameBuild.GameDataBuildId, read.GameBuildId);
        Assert.Equal(MapName, read.MapName);
        Assert.Equal(map.Cells.Length, read.Cells.Length);
        for (int i = 0; i < map.Cells.Length; i++)
        {
            Assert.Equal(map.Cells[i].PackageName, read.Cells[i].PackageName);
            Assert.Equal(map.Cells[i].DataLayers, read.Cells[i].DataLayers);
        }

        Assert.True(read.Cells[0].IsBaseMap);
        Assert.False(read.Cells[1].IsBaseMap);

        Assert.Equal(map.Bodies.Length, read.Bodies.Length);
        for (int i = 0; i < map.Bodies.Length; i++)
        {
            CollisionBody expected = map.Bodies[i];
            CollisionBody actual = read.Bodies[i];
            Assert.Equal(expected.Name, actual.Name);
            Assert.Equal(expected.Boxes, actual.Boxes);
            Assert.Equal(expected.Spheres, actual.Spheres);
            Assert.Equal(expected.Capsules, actual.Capsules);
            Assert.Equal(expected.ConvexHulls.Length, actual.ConvexHulls.Length);
            for (int hull = 0; hull < expected.ConvexHulls.Length; hull++)
            {
                Assert.Equal(expected.ConvexHulls[hull].Vertices, actual.ConvexHulls[hull].Vertices);
                Assert.Equal(expected.ConvexHulls[hull].Polygons, actual.ConvexHulls[hull].Polygons);
                Assert.Equal(expected.ConvexHulls[hull].PolygonVertexIndices, actual.ConvexHulls[hull].PolygonVertexIndices);
                Assert.Equal(expected.ConvexHulls[hull].Bounds, actual.ConvexHulls[hull].Bounds);
            }

            AssertMeshes(expected.TriangleMeshes, actual.TriangleMeshes);
            Assert.Equal(expected.TraceFlag, actual.TraceFlag);
            AssertMeshes(expected.ComplexMeshes, actual.ComplexMeshes);
        }

        Assert.Equal(
            [CollisionTraceFlag.SimpleAndComplex, CollisionTraceFlag.SimpleAndComplex, CollisionTraceFlag.ComplexAsSimple, CollisionTraceFlag.SimpleAsComplex,
                CollisionTraceFlag.SimpleAndComplex],
            read.Bodies.Select(body => body.TraceFlag));
        Assert.Single(read.Bodies[4].ComplexMeshes);

        Assert.Equal(map.Placements.Length, read.Placements.Length);
        for (int i = 0; i < map.Placements.Length; i++)
        {
            Assert.Equal(map.Placements[i] with { MaterialSurfaces = [] }, read.Placements[i] with { MaterialSurfaces = [] });
            Assert.Equal(map.Placements[i].MaterialSurfaces, read.Placements[i].MaterialSurfaces);
        }

        Assert.Equal(PhysicalSurfaceType.Concrete, read.Placements[0].Surface);
        Assert.Equal([PhysicalSurfaceType.Metal, PhysicalSurfaceType.Wood], read.Placements[2].MaterialSurfaces);
        Assert.Equal(ProjectileChannels, read.Placements[4].Flags);
        Assert.Equal([PhysicalSurfaceType.Wood], read.Placements[4].MaterialSurfaces);
        Assert.Equal([new DoorPart(2, "Door_1", DoorPartKind.Barricade)], read.DoorParts);

        HeightFieldTile tile = Assert.Single(read.HeightFields);
        HeightFieldTile written = map.HeightFields[0];
        Assert.Equal(written.CellIndex, tile.CellIndex);
        Assert.Equal(written.Origin, tile.Origin);
        Assert.Equal((written.SpacingX, written.SpacingY, written.HeightScale), (tile.SpacingX, tile.SpacingY, tile.HeightScale));
        Assert.Equal((written.CountX, written.CountY), (tile.CountX, tile.CountY));
        Assert.Equal(written.Heights, tile.Heights);
        Assert.Equal(written.CellFlags, tile.CellFlags);
        Assert.Equal(written.CellSurfaces, tile.CellSurfaces);
        Assert.Equal(PhysicalSurfaceType.SaltFlat, tile.Surface(1, 0));
    }

    [Fact]
    public void A_tile_without_surface_types_reads_back_as_default_everywhere()
    {
        MapCollisionBuilder builder = new(GameBuild.GameDataBuildId, MapName);
        int cell = builder.AddCell("/Game/Maps/Test/Cell_0", []);
        builder.AddHeightField(new HeightFieldTile(cell, default, 100, 100, 1, 2, 2, [0, 0, 0, 0], [HeightFieldCellFlags.DiagonalFromLowCorner]));

        HeightFieldTile tile = Assert.Single(RoundTrip(builder.Build()).HeightFields);

        Assert.True(tile.CellSurfaces.IsEmpty);
        Assert.Equal(HeightFieldCellFlags.DiagonalFromLowCorner, tile.Cell(0, 0));
        Assert.Equal(PhysicalSurfaceType.Default, tile.Surface(0, 0));
        Assert.Equal(PhysicalSurfaceType.Default, tile.SurfaceAt(50, 50));
    }

    [Fact]
    public void A_triangle_takes_the_surface_type_of_its_material_slot()
    {
        TriangleMesh mesh = MeshBody("/Game/Props/Ramp").TriangleMeshes[0];
        BodyPlacement placement = new(0, 0, default, Quaternion.Identity, Vector3.One, PlacementFlags.BlocksPawn, default)
        {
            Surface = PhysicalSurfaceType.Concrete,
            MaterialSurfaces = [PhysicalSurfaceType.Metal, PhysicalSurfaceType.Wood],
        };

        Assert.Equal(PhysicalSurfaceType.Wood, placement.TriangleSurface(mesh, 0));
        Assert.Equal(PhysicalSurfaceType.Metal, placement.TriangleSurface(mesh, 1));
        Assert.Equal(PhysicalSurfaceType.Concrete, (placement with { MaterialSurfaces = [PhysicalSurfaceType.Metal] }).TriangleSurface(mesh, 0));
    }

    [Fact]
    public void Placements_store_their_transform_but_not_their_bounds()
    {
        MapCollision map = BuildSampleMap();
        byte[] bytes = Serialize(map);
        int tag = bytes.AsSpan().IndexOf("PLAC"u8);

        long length = BinaryPrimitives.ReadInt64LittleEndian(bytes.AsSpan(tag + 4));

        // Body, cell, flags, translation, rotation, scale, surface type, slot count, then one byte per slot.
        Assert.Equal(sizeof(int) + (69 * map.Placements.Length) + map.Placements.Sum(placement => placement.MaterialSurfaces.Length), length);
    }

    [Fact]
    public void The_same_body_is_shared_by_name_and_another_one_under_that_name_is_refused()
    {
        MapCollisionBuilder builder = new(GameBuild.GameDataBuildId, MapName);
        int first = builder.AddBody(BoxBody("/Game/Props/Crate"));
        int again = builder.AddBody(BoxBody("/Game/Props/Crate"));

        Assert.Equal(first, again);
        Assert.Throws<ArgumentException>(() => builder.AddBody(SphereBody("/Game/Props/Crate")));
        Assert.Equal(1, builder.BodyCount);

        int hull = builder.AddBody(HullBody("/Game/Props/Wedge"));
        Assert.Equal(hull, builder.AddBody(HullBody("/Game/Props/Wedge")));
        int mesh = builder.AddBody(MeshBody("/Game/Props/Ramp"));
        Assert.Equal(mesh, builder.AddBody(MeshBody("/Game/Props/Ramp")));
        Assert.Throws<ArgumentException>(() => builder.AddBody(MeshBody("/Game/Props/Ramp") with { TraceFlag = CollisionTraceFlag.ComplexAsSimple }));
        Assert.Throws<ArgumentException>(() => builder.AddBody(HullBody("/Game/Props/Ramp")));
        Assert.True(builder.TryGetBody("/Game/Props/Crate", out int found));
        Assert.Equal(first, found);
        Assert.False(builder.TryGetBody("/Game/Props/Barrel", out _));
    }

    [Fact]
    public void A_negative_non_uniform_scale_is_kept_and_its_bounds_mirror_the_body()
    {
        MapCollisionBuilder builder = new(GameBuild.GameDataBuildId, MapName);
        int cell = builder.AddCell("/Game/Maps/Test/Cell_0", []);
        int body = builder.AddBody(HullBody("/Game/Props/Wedge"));
        builder.AddPlacement(body, cell, new Transform(Ares.Structs.Core.Geometry.Quaternion.Identity, new Vector3D(250000.5, -1000, 30), new Vector3D(-2, 1, 0.5)), PlacementFlags.BlocksPawn);

        BodyPlacement placement = Assert.Single(RoundTrip(builder.Build()).Placements);

        Assert.Equal(new Vector3(-2, 1, 0.5f), placement.Scale);
        Assert.Equal(new Vector3D(250000.5, -1000, 30), placement.Translation);
        Assert.Equal(new Vector3(-20, 0, 0), placement.Bounds.Minimum);
        Assert.Equal(new Vector3(0, 10, 5), placement.Bounds.Maximum);
        Assert.Equal(new Vector3D(249980.5, -1000, 30), placement.WorldMinimum);
    }

    [Fact]
    public void Bounds_contain_complex_meshes()
    {
        MapCollisionBuilder builder = new(GameBuild.GameDataBuildId, MapName);
        int cell = builder.AddCell("/Game/Maps/Test/Cell_0", []);
        int body = builder.AddBody(ArchBody("/Game/Props/Arch"));
        builder.AddPlacement(body, cell, new Transform(Ares.Structs.Core.Geometry.Quaternion.Identity, default, Vector3D.One), PlacementFlags.BlocksPawn);

        BodyPlacement placement = Assert.Single(RoundTrip(builder.Build()).Placements);

        // The box reaches 10 high; the complex mesh 200.
        Assert.Equal(new Vector3(-10, -10, 0), placement.Bounds.Minimum);
        Assert.Equal(new Vector3(100, 100, 200), placement.Bounds.Maximum);
    }

    [Fact]
    public void Unknown_trace_flags_and_complex_meshes_a_body_does_not_use_are_refused()
    {
        MapCollisionBuilder builder = new(GameBuild.GameDataBuildId, MapName);
        CollisionBody arch = ArchBody("/Game/Props/Arch");

        Assert.Throws<ArgumentException>(() => builder.AddBody(arch with { TraceFlag = CollisionTraceFlag.UseDefault }));
        Assert.Throws<ArgumentException>(() => builder.AddBody(arch with { TraceFlag = (CollisionTraceFlag)4 }));
        Assert.Throws<ArgumentException>(() => builder.AddBody(arch with { TraceFlag = CollisionTraceFlag.SimpleAsComplex }));
        Assert.Throws<ArgumentException>(() => builder.AddBody(arch with { ComplexMeshes = default }));
        Assert.Equal(0, builder.AddBody(arch with { Boxes = [] }));
    }

    [Fact]
    public void Any_channel_is_a_placement_flag()
    {
        Assert.Equal(PlacementFlags.BlocksPawn, CollisionChannelMask.Of(GameCollisionChannels.PlayerPawn));
        Assert.Equal(PlacementFlags.BlocksClimbable, CollisionChannelMask.Of(GameCollisionChannels.Climbable));
        Assert.Equal((PlacementFlags)0x8000_0000, CollisionChannelMask.Of(CollisionChannel.GameTraceChannel18));
        Assert.True(ProjectileChannels.Blocks(GameCollisionChannels.AiTraceProjectile));
        Assert.False(ProjectileChannels.Blocks(GameCollisionChannels.PlayerPawn));
        Assert.Throws<ArgumentOutOfRangeException>(() => CollisionChannelMask.Of((CollisionChannel)32));
    }

    [Fact]
    public void Bounds_contain_rotated_shapes_and_scale_spheres_by_the_largest_component()
    {
        MapCollisionBuilder builder = new(GameBuild.GameDataBuildId, MapName);
        int cell = builder.AddCell("/Game/Maps/Test/Cell_0", []);
        int body = builder.AddBody(SphereBody("/Game/Props/Ball"));
        Ares.Structs.Core.Geometry.Quaternion quarterTurn = new(0, 0, Math.Sqrt(0.5), Math.Sqrt(0.5));
        builder.AddPlacement(body, cell, new Transform(quarterTurn, default, new Vector3D(1, 3, 1)), PlacementFlags.BlocksClimbable);

        BodyPlacement placement = Assert.Single(builder.Build().Placements);

        // The sphere's centre (10, 0, 0) lands at (0, 10, 0); its radius 5 grows to 15.
        Assert.InRange(placement.Bounds.Minimum.X, -15.001f, -14.999f);
        Assert.InRange(placement.Bounds.Maximum.Y, 24.999f, 25.001f);
        Assert.InRange(placement.Bounds.Maximum.Z, 14.999f, 15.001f);
    }

    [Fact]
    public void A_landscape_field_becomes_a_tile_in_landscape_axes()
    {
        // 3 rows (landscape X reversed) × 3 columns (landscape Y); height = 10·x + y.
        HeightFieldSample[] samples = new HeightFieldSample[9];
        for (int x = 0; x < 3; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                samples[((2 - x) * 3) + y] = new HeightFieldSample((short)((10 * x) + y), 0, 0);
            }
        }

        // Grid cell (0, 0) is the field cell of row 1, column 0: shared first corner, first triangle a hole.
        samples[3] = samples[3] with { MaterialIndex0 = 0x80 | HeightFieldSample.HoleMaterial };
        HeightField field = new(3, 3, 0, 0, 0, default, 0, 22, [.. samples]);

        samples[4] = samples[4] with { MaterialIndex0 = 1, MaterialIndex1 = 1 };
        HeightFieldTile tile = HeightFieldTile.FromLandscape(0, field with { Samples = [.. samples] }, new Vector3D(100, 200, 300), 100, 100, 2,
            [PhysicalSurfaceType.Stone, PhysicalSurfaceType.SaltFlat]);

        Assert.Equal(21, tile.Height(2, 1));
        Assert.Equal(new Vector3D(300, 300, 342), tile.SamplePosition(2, 1));
        Assert.Equal(HeightFieldCellFlags.LowYTriangleHole, tile.Cell(0, 0));
        Assert.Equal(HeightFieldCellFlags.DiagonalFromLowCorner, tile.Cell(1, 0));

        // Field row 1, column 1 is grid cell (0, 1); a cell whose one triangle is a hole takes the other's material.
        Assert.Equal(PhysicalSurfaceType.SaltFlat, tile.Surface(0, 1));
        Assert.Equal(PhysicalSurfaceType.Stone, tile.Surface(0, 0));
        Assert.Equal(PhysicalSurfaceType.SaltFlat, tile.SurfaceAt(150, 350));
    }

    [Fact]
    public void A_landscape_cell_whose_triangles_have_different_materials_is_refused()
    {
        HeightFieldSample[] samples = [.. Enumerable.Repeat(new HeightFieldSample(0, 0x80, 0), 4)];
        samples[0] = samples[0] with { MaterialIndex1 = 1 };
        HeightField field = new(2, 2, 0, 0, 0, default, 0, 22, [.. samples]);

        Assert.Throws<ArgumentException>(() =>
            HeightFieldTile.FromLandscape(0, field, default, 100, 100, 1, [PhysicalSurfaceType.Stone, PhysicalSurfaceType.Sand]));
    }

    [Fact]
    public void Another_format_version_is_refused()
    {
        byte[] bytes = Serialize(BuildSampleMap());
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(8), MapCollisionFile.FormatVersion + 1);

        MapCollisionFormatException exception = Assert.Throws<MapCollisionFormatException>(() => MapCollisionFile.Read(new MemoryStream(bytes)));
        Assert.Equal(MapCollisionFileError.UnsupportedFormatVersion, exception.Error);
    }

    [Fact]
    public void Another_game_build_is_refused()
    {
        byte[] bytes = Serialize(BuildSampleMap());

        MapCollisionFormatException exception = Assert.Throws<MapCollisionFormatException>(() => MapCollisionFile.Read(new MemoryStream(bytes), GameBuild.GameDataBuildId + 1));
        Assert.Equal(MapCollisionFileError.GameBuildMismatch, exception.Error);
    }

    [Fact]
    public void Other_data_is_not_a_map_collision_file()
    {
        MapCollisionFormatException exception = Assert.Throws<MapCollisionFormatException>(() => MapCollisionFile.Read(new MemoryStream([.. "not a map file"u8])));
        Assert.Equal(MapCollisionFileError.NotAMapCollisionFile, exception.Error);
    }

    [Fact]
    public void A_truncated_file_is_refused_wherever_it_ends()
    {
        byte[] bytes = Serialize(BuildSampleMap());
        for (int length = 0; length < bytes.Length; length++)
        {
            MemoryStream stream = new(bytes, 0, length);
            MapCollisionFormatException exception = Assert.Throws<MapCollisionFormatException>(() => MapCollisionFile.Read(stream));
            Assert.True(
                exception.Error is MapCollisionFileError.Truncated || (length < 8 && exception.Error is MapCollisionFileError.NotAMapCollisionFile),
                $"Length {length}: {exception.Error}");
        }
    }

    [Fact]
    public void An_index_outside_the_map_is_refused()
    {
        MapCollisionBuilder builder = new(GameBuild.GameDataBuildId, MapName);
        int cell = builder.AddCell("/Game/Maps/Test/Cell_0", []);
        Transform identity = new(Ares.Structs.Core.Geometry.Quaternion.Identity, default, Vector3D.One);

        Assert.Throws<ArgumentException>(() => builder.AddPlacement(0, cell, identity, PlacementFlags.BlocksPawn));
        int body = builder.AddBody(BoxBody("/Game/Props/Crate"));
        Assert.Throws<ArgumentException>(() => builder.AddPlacement(body, cell + 1, identity, PlacementFlags.BlocksPawn));
    }

    [Fact]
    public void A_door_part_is_a_placement_of_the_map_and_named_once()
    {
        MapCollisionBuilder builder = new(GameBuild.GameDataBuildId, MapName);
        Assert.Throws<InvalidOperationException>(() => builder.MakeDoorPart("Door_1", DoorPartKind.Barricade));
        builder.AddPlacement(builder.AddBody(BoxBody("/Game/Props/Plank")), builder.AddCell("/Game/Maps/Test/Cell_0", []),
            new Transform(Ares.Structs.Core.Geometry.Quaternion.Identity, default, Vector3D.One), PlacementFlags.BlocksPawn);
        builder.MakeDoorPart("Door_1", DoorPartKind.Barricade);
        Assert.Throws<InvalidOperationException>(() => builder.MakeDoorPart("Door_2", DoorPartKind.Barricade));
        Assert.Equal([new DoorPart(0, "Door_1", DoorPartKind.Barricade)], builder.Build().DoorParts);

        // The reader checks the placement too: the part, just before its door's name, made to name one after the last.
        byte[] data = Serialize(builder.Build());
        int name = data.AsSpan().IndexOf("Door_1"u8);
        BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(name - (2 * sizeof(int))), 1);
        MapCollisionFormatException error = Assert.Throws<MapCollisionFormatException>(() => MapCollisionFile.Read(new MemoryStream(data)));
        Assert.Equal(MapCollisionFileError.Malformed, error.Error);
        Assert.Contains("placement 1 of 1", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Hulls_with_shared_or_too_few_polygons_and_shapes_outside_their_bounds_are_refused()
    {
        ConvexHull wedge = HullBody("/Game/Props/Wedge").ConvexHulls[0];
        TriangleMesh ramp = MeshBody("/Game/Props/Ramp").TriangleMeshes[0];
        HullPolygon last = wedge.Polygons[^1];
        ConvexHull[] invalidHulls =
        [
            wedge with { Polygons = wedge.Polygons.SetItem(4, last with { FirstIndex = 10 }) },
            wedge with { Polygons = [.. wedge.Polygons.Add(last)] },
            wedge with { Polygons = wedge.Polygons[..3] },
            wedge with { Bounds = new BoundingBox(Vector3.Zero, new Vector3(5, 10, 10)) },
        ];
        MapCollisionBuilder builder = new(GameBuild.GameDataBuildId, MapName);
        foreach (ConvexHull hull in invalidHulls)
        {
            Assert.Throws<ArgumentException>(() => builder.AddBody(new CollisionBody("/Game/Props/Bad", [], [], [], [hull], [])));
        }

        TriangleMesh shrunk = ramp with { Bounds = new BoundingBox(Vector3.Zero, new Vector3(100, 100, 40)) };
        Assert.Throws<ArgumentException>(() => builder.AddBody(new CollisionBody("/Game/Props/Bad", [], [], [], [], [shrunk])));

        // The reader applies the same rules: the last polygon of a stored wedge made to start inside the one before it.
        byte[] data = Serialize(BuildSampleMap());
        byte[] lastRange = [.. BitConverter.GetBytes(last.FirstIndex), .. BitConverter.GetBytes(last.IndexCount)];
        int at = data.AsSpan().IndexOf(lastRange);
        BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(at), 10);
        MapCollisionFormatException error = Assert.Throws<MapCollisionFormatException>(() => MapCollisionFile.Read(new MemoryStream(data)));
        Assert.Contains("sharing", error.Message, StringComparison.Ordinal);
    }

    private static PlacementFlags ProjectileChannels =>
        CollisionChannelMask.Of(GameCollisionChannels.PlayerTraceProjectile) | CollisionChannelMask.Of(GameCollisionChannels.AiTraceProjectile);

    private static void AssertMeshes(ImmutableArray<TriangleMesh> expected, ImmutableArray<TriangleMesh> actual)
    {
        Assert.Equal(expected.Length, actual.Length);
        for (int mesh = 0; mesh < expected.Length; mesh++)
        {
            Assert.Equal(expected[mesh].Vertices, actual[mesh].Vertices);
            Assert.Equal(expected[mesh].Indices, actual[mesh].Indices);
            Assert.Equal(expected[mesh].MaterialIndices, actual[mesh].MaterialIndices);
            Assert.Equal(expected[mesh].Bounds, actual[mesh].Bounds);
        }
    }

    private static MapCollision BuildSampleMap()
    {
        MapCollisionBuilder builder = new(GameBuild.GameDataBuildId, MapName);
        int baseCell = builder.AddCell("/Game/Maps/Test/Cell_0", []);
        int layerCell = builder.AddCell("/Game/Maps/Test/Cell_1", ["Coldsnap", "Night"]);
        int box = builder.AddBody(BoxBody("/Game/Props/Crate"));
        int hull = builder.AddBody(HullBody("/Game/Props/Wedge"));
        int mesh = builder.AddBody(MeshBody("/Game/Props/Ramp") with { TraceFlag = CollisionTraceFlag.ComplexAsSimple });
        int sphere = builder.AddBody(SphereBody("/Game/Props/Ball") with { TraceFlag = CollisionTraceFlag.SimpleAsComplex });
        int arch = builder.AddBody(ArchBody("/Game/Props/Arch"));
        Ares.Structs.Core.Geometry.Quaternion yaw = new(0, 0, Math.Sin(0.3), Math.Cos(0.3));
        builder.AddPlacement(box, baseCell, new Transform(yaw, new Vector3D(-123456.789, 98765.4321, -50.25), Vector3D.One), PlacementFlags.BlocksPawn | PlacementFlags.BlocksClimbable,
            PhysicalSurfaceType.Concrete);
        builder.AddPlacement(hull, baseCell, new Transform(yaw, new Vector3D(10, 20, 30), new Vector3D(-1, 2, 3)), PlacementFlags.BlocksPawn);
        builder.AddPlacement(mesh, layerCell, new Transform(Ares.Structs.Core.Geometry.Quaternion.Identity, default, Vector3D.One), PlacementFlags.BlocksClimbable,
            PhysicalSurfaceType.Metal, [PhysicalSurfaceType.Metal, PhysicalSurfaceType.Wood]);
        builder.MakeDoorPart("Door_1", DoorPartKind.Barricade);
        builder.AddPlacement(sphere, layerCell, new Transform(yaw, new Vector3D(1, 1, 1), new Vector3D(0.5, 0.5, 0.5)), PlacementFlags.None);
        builder.AddPlacement(arch, baseCell, new Transform(yaw, new Vector3D(5, 6, 7), Vector3D.One), ProjectileChannels, PhysicalSurfaceType.Concrete,
            [PhysicalSurfaceType.Wood]);
        builder.AddHeightField(new HeightFieldTile(
            baseCell,
            new Vector3D(-50400, 25200, -1000),
            100,
            100,
            250f / 128,
            3,
            2,
            [-32768, 0, 32767, 5, 6, 7],
            [HeightFieldCellFlags.DiagonalFromLowCorner, HeightFieldCellFlags.HighYTriangleHole],
            [PhysicalSurfaceType.GravelFine, PhysicalSurfaceType.SaltFlat]));
        return builder.Build();
    }

    private static CollisionBody BoxBody(string name) =>
        new(
            name,
            [new CollisionBox(new Vector3(0, 0, 50), Quaternion.CreateFromYawPitchRoll(0.1f, 0.2f, 0.3f), new Vector3(50, 40, 50))],
            [],
            [new CollisionCapsule(new Vector3(0, 0, 120), Quaternion.Identity, 20, 30)],
            [],
            []);

    private static CollisionBody SphereBody(string name) =>
        new(name, [], [new CollisionSphere(new Vector3(10, 0, 0), 5)], [], [], []);

    private static CollisionBody HullBody(string name)
    {
        // A wedge: the triangle (0,0,0), (10,0,0), (0,10,0) extruded to Z = 10.
        ImmutableArray<Vector3> vertices =
        [
            new(0, 0, 0), new(10, 0, 0), new(0, 10, 0),
            new(0, 0, 10), new(10, 0, 10), new(0, 10, 10),
        ];
        ImmutableArray<HullPolygon> polygons =
        [
            new(new Plane(0, 0, -1, 0), 0, 3),
            new(new Plane(0, 0, 1, -10), 3, 3),
            new(new Plane(0, -1, 0, 0), 6, 4),
            new(new Plane(-1, 0, 0, 0), 10, 4),
            new(new Plane(Vector3.Normalize(new Vector3(1, 1, 0)), -10 / MathF.Sqrt(2)), 14, 4),
        ];
        ImmutableArray<byte> indices = [0, 2, 1, 3, 4, 5, 0, 1, 4, 3, 0, 3, 5, 2, 1, 2, 5, 4];
        ConvexHull hull = new(vertices, polygons, indices, new BoundingBox(Vector3.Zero, new Vector3(10, 10, 10)));
        return new CollisionBody(name, [], [], [], [hull], []);
    }

    private static CollisionBody MeshBody(string name)
    {
        TriangleMesh mesh = new(
            [new Vector3(0, 0, 0), new Vector3(100, 0, 0), new Vector3(0, 100, 50), new Vector3(100, 100, 50)],
            [0, 1, 2, 2, 1, 3],
            [1, 0],
            new BoundingBox(Vector3.Zero, new Vector3(100, 100, 50)));
        return new CollisionBody(name, [], [], [], [], [mesh]);
    }

    /// <summary>A small box as simple collision and a tall ramp as complex collision.</summary>
    private static CollisionBody ArchBody(string name)
    {
        TriangleMesh complex = new(
            [new Vector3(0, 0, 0), new Vector3(100, 0, 0), new Vector3(0, 100, 200)],
            [0, 1, 2],
            [0],
            new BoundingBox(Vector3.Zero, new Vector3(100, 100, 200)));
        return new CollisionBody(name, [new CollisionBox(new Vector3(0, 0, 5), Quaternion.Identity, new Vector3(10, 10, 5))], [], [], [], [])
        {
            ComplexMeshes = [complex],
        };
    }

    private static byte[] Serialize(MapCollision map)
    {
        using MemoryStream stream = new();
        MapCollisionFile.Write(stream, map);
        return stream.ToArray();
    }

    private static MapCollision RoundTrip(MapCollision map) => MapCollisionFile.Read(new MemoryStream(Serialize(map)));
}
