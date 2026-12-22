using System.Buffers.Binary;
using System.Numerics;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Structs.Core;

namespace Ares.Common.Tests;

public sealed class MapGroundNavigationFileTests
{
    private const string MapName = "Test_P";

    // Two squares side by side, and a third with a rise in its middle beyond a passage.
    private static readonly GroundNavigationMesh s_mesh = WithHeights(SyntheticGround.Build(
        [SyntheticGround.Rectangle(0, 0, 100, 100), SyntheticGround.Rectangle(100, 0, 200, 100), SyntheticGround.Rectangle(200, 20, 300, 80, 15.5f)],
        [new GroundPassage(6, 8)],
        [new GroundLink(new Vector3(1, 2, 3), new Vector3(-4, 5e5f, 6), 200, false, 2, 0x8000), new GroundLink(default, Vector3.One, 0, true, 5, 1)]));

    [Fact]
    public void Meshes_round_trip_ordered_by_agent()
    {
        GroundNavigationMesh small = new(s_mesh.Agent with { Name = "A" }, [], [], [], [], [], [], [], []);
        using MemoryStream stream = new();
        MapGroundNavigationFile.Write(stream, new MapGroundNavigation(GameBuild.GameDataBuildId, MapName, [s_mesh, small]));
        stream.Position = 0;
        MapGroundNavigation read = MapGroundNavigationFile.Read(stream);

        Assert.Equal(MapName, read.MapName);
        Assert.Equal(GameBuild.GameDataBuildId, read.GameBuildId);
        Assert.Equal(["A", SyntheticGround.Agent], read.Meshes.Select(mesh => mesh.Agent.Name));
        Assert.Empty(read.For("A")!.Polygons);
        Assert.Null(read.For("B"));
        GroundNavigationMesh actual = read.For(SyntheticGround.Agent)!;
        Assert.Equal(s_mesh.Agent, actual.Agent);
        Assert.Equal(s_mesh.Vertices, actual.Vertices);
        Assert.Equal(s_mesh.Polygons, actual.Polygons);
        Assert.Equal(s_mesh.CornerVertices, actual.CornerVertices);
        Assert.Equal(s_mesh.CornerNeighbours, actual.CornerNeighbours);
        Assert.Equal(s_mesh.HeightPoints, actual.HeightPoints);
        Assert.Equal(s_mesh.Triangles, actual.Triangles);
        Assert.Equal(s_mesh.Passages, actual.Passages);
        Assert.Equal(s_mesh.Links, actual.Links);
    }

    [Fact]
    public void A_mesh_must_fit_together()
    {
        Assert.Equal([GroundNavigationMesh.NoNeighbour, GroundNavigationMesh.NoNeighbour, 1, GroundNavigationMesh.NoNeighbour], s_mesh.CornerNeighbours[..4]);
        Assert.Throws<ArgumentException>(() => With(s_mesh, corners: [.. s_mesh.CornerVertices.SetItem(3, 99)]));
        Assert.Throws<ArgumentException>(() => With(s_mesh, neighbours: [.. s_mesh.CornerNeighbours.SetItem(0, 3)]));
        Assert.Throws<ArgumentException>(() => With(s_mesh, neighbours: [.. s_mesh.CornerNeighbours.SetItem(0, 0)]));
        Assert.Throws<ArgumentException>(() => With(s_mesh, neighbours: [.. s_mesh.CornerNeighbours, 0]));
        Assert.Throws<ArgumentException>(() => With(s_mesh, triangles: [.. s_mesh.Triangles.SetItem(0, new GroundTriangle(0, 1, 5))]));
        Assert.Throws<ArgumentException>(() => With(s_mesh, passages: [new GroundPassage(0, 12)]));
        Assert.Throws<ArgumentException>(() => new MapGroundNavigation(GameBuild.GameDataBuildId, MapName, [s_mesh, s_mesh]));
    }

    [Fact]
    public void A_ground_navigation_file_names_why_it_cannot_be_read()
    {
        using MemoryStream stream = new();
        MapGroundNavigationFile.Write(stream, new MapGroundNavigation(GameBuild.GameDataBuildId, MapName, [s_mesh]));
        byte[] bytes = stream.ToArray();

        Assert.Equal(MapFileError.GameBuildMismatch, Read(bytes, GameBuild.GameDataBuildId + 1));
        byte[] version = (byte[])bytes.Clone();
        BinaryPrimitives.WriteInt32LittleEndian(version.AsSpan(8), MapGroundNavigationFile.FormatVersion + 1);
        Assert.Equal(MapFileError.UnsupportedFormatVersion, Read(version, GameBuild.GameDataBuildId));
        byte[] magic = (byte[])bytes.Clone();
        magic[0] = (byte)'X';
        Assert.Equal(MapFileError.WrongFormat, Read(magic, GameBuild.GameDataBuildId));
        Assert.Equal(MapFileError.Malformed, Read([.. bytes, 0], GameBuild.GameDataBuildId));

        // Cut anywhere after the header, the file ends early.
        int header = 8 + 4 + 4 + 4 + MapName.Length;
        Assert.All(Enumerable.Range(header, bytes.Length - header), length => Assert.Equal(MapFileError.Truncated, Read(bytes[..length], GameBuild.GameDataBuildId)));
        return;

        static MapFileError Read(byte[] data, int build) =>
            Assert.Throws<MapFileFormatException>(() => MapGroundNavigationFile.Read(new MemoryStream(data), build)).Error;
    }

    private static GroundNavigationMesh WithHeights(GroundNavigationMesh mesh) =>
        new(mesh.Agent, mesh.Vertices, mesh.Polygons.SetItem(2, mesh.Polygons[2] with { HeightPointCount = 1, TriangleCount = 4 }), mesh.CornerVertices, mesh.CornerNeighbours,
            [new Vector3(250, 50, 40)], [new GroundTriangle(0, 1, 4), new GroundTriangle(1, 2, 4), new GroundTriangle(2, 3, 4), new GroundTriangle(3, 0, 4)], mesh.Passages, mesh.Links);

    private static GroundNavigationMesh With(GroundNavigationMesh mesh, int[]? corners = null, int[]? neighbours = null, GroundTriangle[]? triangles = null, GroundPassage[]? passages = null) =>
        new(mesh.Agent, mesh.Vertices, mesh.Polygons, corners is null ? mesh.CornerVertices : [.. corners], neighbours is null ? mesh.CornerNeighbours : [.. neighbours],
            mesh.HeightPoints, triangles is null ? mesh.Triangles : [.. triangles], passages is null ? mesh.Passages : [.. passages], mesh.Links);
}
