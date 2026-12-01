using System.Buffers.Binary;
using System.Collections.Immutable;
using System.Numerics;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Structs.Core;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Common.Tests;

public sealed class MapNavigationFileTests
{
    private const string MapName = "Test_P";

    [Fact]
    public void Octrees_round_trip_ordered_by_voxel_size()
    {
        AirNavigationOctree fine = SyntheticOctree.Build(100, 4, new Vector3D(-800, -800, 0), [(new Vector3D(-100, -100, 0), new Vector3D(250, 120, 900))], "Fine");
        AirNavigationOctree coarse = SyntheticOctree.Build(250, 3, new Vector3D(0, 0, -1000), [(new Vector3D(0, 0, -1000), new Vector3D(2000, 2000, 0))], "Coarse");
        MapAirNavigation navigation = new(GameBuild.GameDataBuildId, MapName, [coarse, fine]);
        Assert.Equal(["Fine", "Coarse"], navigation.Octrees.Select(octree => octree.Name));

        using MemoryStream stream = new();
        MapAirNavigationFile.Write(stream, navigation);
        stream.Position = 0;
        MapAirNavigation read = MapAirNavigationFile.Read(stream);

        Assert.Equal(MapName, read.MapName);
        Assert.Equal(GameBuild.GameDataBuildId, read.GameBuildId);
        Assert.Equal(2, read.Octrees.Length);
        foreach ((AirNavigationOctree expected, AirNavigationOctree actual) in navigation.Octrees.Zip(read.Octrees))
        {
            Assert.Equal(expected.Name, actual.Name);
            Assert.Equal(expected.VoxelSize, actual.VoxelSize);
            Assert.Equal(expected.Depth, actual.Depth);
            Assert.Equal(expected.Origin, actual.Origin);
            Assert.Equal(expected.BoundsSize, actual.BoundsSize);
            Assert.Equal(expected.RootSize, actual.RootSize);
            Assert.Equal(expected.FirstChildren, actual.FirstChildren);
            Assert.Equal(expected.ChildMasks, actual.ChildMasks);
            Assert.Equal(expected.Bricks, actual.Bricks);
        }

        Assert.Same(read.Octrees[0], read.For(60));
        Assert.Same(read.Octrees[0], read.For(100));
        Assert.Same(read.Octrees[1], read.For(200));
        Assert.Same(read.Octrees[1], read.For(1000));
        Assert.Null(new MapAirNavigation(GameBuild.GameDataBuildId, MapName, []).For(60));
    }

    [Fact]
    public void An_octree_must_reach_each_node_and_brick_once()
    {
        AirNavigationOctree tree = SyntheticOctree.Build(100, 3, default, [(new Vector3D(0, 0, 0), new Vector3D(150, 150, 150))]);
        Assert.Throws<ArgumentException>(() => new AirNavigationOctree("Bad", 100, default, 3, default, 0, tree.FirstChildren, tree.ChildMasks, [.. tree.Bricks, 0]));
        Assert.Throws<ArgumentException>(() => new AirNavigationOctree("Bad", 100, default, 3, default, 0, [.. tree.FirstChildren, 0], [.. tree.ChildMasks, 0], tree.Bricks));
        ImmutableArray<int> pointing = tree.FirstChildren.SetItem(0, 1000);
        Assert.Throws<ArgumentException>(() => new AirNavigationOctree("Bad", 100, default, 3, default, 0, pointing, tree.ChildMasks, tree.Bricks));
        Assert.Throws<ArgumentOutOfRangeException>(() => new AirNavigationOctree("Bad", 100, default, 1, default, 0, [0], [0], []));
    }

    [Fact]
    public void An_air_navigation_file_names_why_it_cannot_be_read()
    {
        using MemoryStream stream = new();
        MapAirNavigationFile.Write(stream, new MapAirNavigation(GameBuild.GameDataBuildId, MapName, [SyntheticOctree.Build(100, 2, default, [])]));
        byte[] bytes = stream.ToArray();

        Assert.Equal(MapFileError.GameBuildMismatch, Read(bytes, GameBuild.GameDataBuildId + 1));
        byte[] version = (byte[])bytes.Clone();
        BinaryPrimitives.WriteInt32LittleEndian(version.AsSpan(8), MapAirNavigationFile.FormatVersion + 1);
        Assert.Equal(MapFileError.UnsupportedFormatVersion, Read(version, GameBuild.GameDataBuildId));
        byte[] magic = (byte[])bytes.Clone();
        magic[0] = (byte)'X';
        Assert.Equal(MapFileError.WrongFormat, Read(magic, GameBuild.GameDataBuildId));
        Assert.Equal(MapFileError.Truncated, Read(bytes[..^1], GameBuild.GameDataBuildId));
        Assert.Equal(MapFileError.Malformed, Read([.. bytes, 0], GameBuild.GameDataBuildId));
        return;

        static MapFileError Read(byte[] data, int build) =>
            Assert.Throws<MapFileFormatException>(() => MapAirNavigationFile.Read(new MemoryStream(data), build)).Error;
    }

    [Fact]
    public void Visibility_blockers_round_trip_with_their_tags_and_data_layers()
    {
        MapVisibilityBlockers blockers = new(GameBuild.GameDataBuildId, MapName, ["Socket.AIVisibilityBlocker.Bush_01_A", "Socket.AIVisibilityBlocker.Sphere.Small"],
            ["DL_Night"], [new VisibilityBlocker(1, MapVisibilityBlockers.BaseMap, new Vector3(1.5f, -2, 3e5f), Vector3.One), new VisibilityBlocker(0, 0, new Vector3(10, 20, 30), new Vector3(2, 2, 1))]);
        using MemoryStream stream = new();
        MapVisibilityBlockersFile.Write(stream, blockers);
        Assert.Equal(28 * 2, stream.Length - Header(blockers));
        stream.Position = 0;
        MapVisibilityBlockers read = MapVisibilityBlockersFile.Read(stream);

        Assert.Equal(blockers.Tags, read.Tags);
        Assert.Equal(blockers.DataLayers, read.DataLayers);
        Assert.Equal(blockers.Blockers, read.Blockers);
        Assert.Throws<ArgumentException>(() => new MapVisibilityBlockers(GameBuild.GameDataBuildId, MapName, ["Tag"], [], [new VisibilityBlocker(1, MapVisibilityBlockers.BaseMap, default, Vector3.One)]));
        Assert.Throws<ArgumentException>(() => new MapVisibilityBlockers(GameBuild.GameDataBuildId, MapName, ["Tag"], [], [new VisibilityBlocker(0, 0, default, Vector3.One)]));
        Assert.Throws<ArgumentException>(() => new MapVisibilityBlockers(GameBuild.GameDataBuildId, MapName, ["Tag", "Tag"], [], []));
        return;

        // The size of everything before the records: header, names and the record count.
        static long Header(MapVisibilityBlockers value) =>
            8 + 4 + 4 + 4 + value.MapName.Length + 4 + value.Tags.Sum(tag => 4 + tag.Length) + 4 + value.DataLayers.Sum(layer => 4 + layer.Length) + 4;
    }

    [RealDataFact]
    public void The_dam_has_its_air_navigation_octrees_and_visibility_blockers()
    {
        MapData dam = RealGameData.Data.Names.Dam;
        Assert.NotEmpty(dam.AirNavigation.Octrees);
        AirNavigationOctree wasp = dam.AirNavigation.For(60)!;
        Assert.Equal(OctreeNavigationMembers.DefaultVoxelSize, wasp.VoxelSize);
        Assert.InRange(wasp.Depth, 8, 14);
        Assert.InRange(wasp.FirstChildren.Length, 100_000, 5_000_000);
        Assert.True(dam.AirNavigation.Octrees.Length >= 2 && dam.AirNavigation.Octrees[^1].VoxelSize > wasp.VoxelSize);

        Assert.InRange(dam.VisibilityBlockers.Blockers.Length, 30_000, 60_000);
        Assert.All(dam.VisibilityBlockers.Tags, tag => Assert.StartsWith(Structs.Game.GameNames.SocketTags.AiVisibilityBlocker + ".", tag, StringComparison.OrdinalIgnoreCase));
        Assert.Contains(dam.VisibilityBlockers.Tags, tag => tag.EndsWith(".Bush_01_A", StringComparison.Ordinal));
        Assert.Contains(dam.VisibilityBlockers.Blockers, blocker => blocker.DataLayer == MapVisibilityBlockers.BaseMap);
    }
}
