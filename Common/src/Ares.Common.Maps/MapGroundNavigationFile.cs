using System.Collections.Immutable;
using System.Numerics;
using System.Runtime.InteropServices;
using Ares.Structs.Core;

namespace Ares.Common.Maps;

/// <summary>
/// Reads and writes <see cref="MapGroundNavigation"/> in the ARES ground navigation format, version <see cref="FormatVersion"/>.
/// </summary>
/// <remarks>
/// <para>
/// All values are little-endian; strings are an int32 byte count followed by UTF-8; counts are int32; places are three
/// float32. Header: the 8 ASCII bytes <c>ARESGNAV</c>, the format version (int32), the game build id (int32) and the map
/// name. Then the mesh count and, per mesh: its agent's name, radius, height and step height (float64), the vertex count
/// and the vertices (places), the polygon count and each polygon's corner count, height point count, triangle count and
/// area (bytes) and flags (uint16), each corner's vertex and then each corner's neighbour as steps, the height points
/// (places) and the triangles (three bytes each), the passage count and each passage's two corners as steps, and the link
/// count with each link's start and end (places), radius (float32), whether it is two-way (byte, 0 or 1), area (byte) and
/// flags (uint16).
/// </para>
/// <para>
/// A step is the difference to the value before it in its list: the vertex of the corner before, the polygon the corner
/// belongs to for a neighbour (whose step is 0 when there is none), the first corner of the passage before, and a
/// passage's first corner for its second. It is stored with its sign in the lowest bit, seven bits to a byte from the
/// lowest, the top bit set on every byte but the last.
/// </para>
/// <para>
/// Reading checks the magic, then the format version, then the game build, every count, and each mesh's structure
/// (see <see cref="GroundNavigationMesh"/>); the data must be consumed exactly. Failures raise
/// <see cref="MapFileFormatException"/>.
/// </para>
/// </remarks>
public static class MapGroundNavigationFile
{
    /// <summary>The format version this code reads and writes.</summary>
    public const int FormatVersion = 1;

    private const string Format = "ground navigation";
    private const int MaxMeshes = 64;
    private const int MaxElements = 1 << 26;
    private const int PlaceSize = 3 * sizeof(float);
    private const int PolygonSize = 6;
    private const int TriangleSize = 3;
    private const int StepBits = 7;
    private const int LastStepShift = 28;

    private static ReadOnlySpan<byte> Magic => "ARESGNAV"u8;

    /// <summary>Writes a map's meshes to a stream.</summary>
    public static void Write(Stream stream, MapGroundNavigation navigation)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentNullException.ThrowIfNull(navigation);
        using BinaryWriter writer = new(stream, MapFileEncoding.Utf8, leaveOpen: true);
        MapFileEncoding.WriteHeader(writer, Magic, FormatVersion, navigation.GameBuildId, navigation.MapName);
        writer.Write(navigation.Meshes.Length);
        foreach (GroundNavigationMesh mesh in navigation.Meshes)
        {
            WriteMesh(writer, mesh);
        }
    }

    /// <summary>Reads a map's meshes written for the current game build (<see cref="GameBuild.GameDataBuildId"/>).</summary>
    /// <exception cref="MapFileFormatException">The stream does not hold valid ground navigation for this build.</exception>
    public static MapGroundNavigation Read(Stream stream) => Read(stream, GameBuild.GameDataBuildId);

    /// <summary>Reads a map's meshes, requiring them to be written for a given game build.</summary>
    /// <exception cref="MapFileFormatException">The stream does not hold valid ground navigation for that build.</exception>
    public static MapGroundNavigation Read(Stream stream, int expectedGameBuildId)
    {
        ArgumentNullException.ThrowIfNull(stream);
        MapFileReader reader = new(MapFileEncoding.ReadAll(stream), Format);
        (int gameBuildId, string mapName) = reader.Header(Magic, FormatVersion, expectedGameBuildId);
        int count = reader.Count("mesh", MaxMeshes);
        List<GroundNavigationMesh> meshes = [];
        try
        {
            for (int index = 0; index < count; index++)
            {
                meshes.Add(ReadMesh(reader));
            }

            reader.End();
            return new MapGroundNavigation(gameBuildId, mapName, meshes);
        }
        catch (ArgumentException error)
        {
            throw reader.Malformed("mesh", error.Message);
        }
    }

    private static void WriteMesh(BinaryWriter writer, GroundNavigationMesh mesh)
    {
        MapFileEncoding.WriteString(writer, mesh.Agent.Name);
        writer.Write(mesh.Agent.Radius);
        writer.Write(mesh.Agent.Height);
        writer.Write(mesh.Agent.StepHeight);
        writer.Write(mesh.Vertices.Length);
        writer.Write(MemoryMarshal.AsBytes(mesh.Vertices.AsSpan()));
        writer.Write(mesh.Polygons.Length);
        foreach (GroundPolygon polygon in mesh.Polygons)
        {
            writer.Write(polygon.CornerCount);
            writer.Write(polygon.HeightPointCount);
            writer.Write(polygon.TriangleCount);
            writer.Write(polygon.Area);
            writer.Write(polygon.Flags);
        }

        int before = 0;
        foreach (int vertex in mesh.CornerVertices)
        {
            WriteStep(writer, vertex - before);
            before = vertex;
        }

        for (int index = 0; index < mesh.Polygons.Length; index++)
        {
            foreach (int neighbour in mesh.CornerNeighbours.AsSpan(mesh.Polygons[index].FirstCorner, mesh.Polygons[index].CornerCount))
            {
                WriteStep(writer, neighbour == GroundNavigationMesh.NoNeighbour ? 0 : neighbour - index);
            }
        }

        writer.Write(MemoryMarshal.AsBytes(mesh.HeightPoints.AsSpan()));
        writer.Write(MemoryMarshal.AsBytes(mesh.Triangles.AsSpan()));
        writer.Write(mesh.Passages.Length);
        before = 0;
        foreach (GroundPassage passage in mesh.Passages)
        {
            WriteStep(writer, passage.Corner - before);
            WriteStep(writer, passage.OtherCorner - passage.Corner);
            before = passage.Corner;
        }

        writer.Write(mesh.Links.Length);
        foreach (GroundLink link in mesh.Links)
        {
            WritePlace(writer, link.Start);
            WritePlace(writer, link.End);
            writer.Write(link.Radius);
            writer.Write(link.TwoWay);
            writer.Write(link.Area);
            writer.Write(link.Flags);
        }
    }

    private static GroundNavigationMesh ReadMesh(MapFileReader reader)
    {
        GroundAgent agent = new(reader.String("mesh"), reader.Double("mesh"), reader.Double("mesh"), reader.Double("mesh"));
        ImmutableArray<Vector3> vertices = ReadPlaces(reader, reader.Count("vertices", MaxElements), "vertices");
        (GroundPolygon[] polygons, int corners, int heightPointCount, int triangleCount) = ReadPolygons(reader);
        int[] cornerVertices = new int[corners];
        int before = 0;
        for (int corner = 0; corner < corners; corner++)
        {
            before = cornerVertices[corner] = unchecked(before + ReadStep(reader, "corners"));
        }

        int[] cornerNeighbours = new int[corners];
        for (int index = 0; index < polygons.Length; index++)
        {
            foreach (ref int neighbour in cornerNeighbours.AsSpan(polygons[index].FirstCorner, polygons[index].CornerCount))
            {
                int step = ReadStep(reader, "neighbours");
                neighbour = step == 0 ? GroundNavigationMesh.NoNeighbour : unchecked(index + step);
            }
        }

        ImmutableArray<Vector3> heightPoints = ReadPlaces(reader, heightPointCount, "height points");
        ImmutableArray<GroundTriangle> triangles = [.. MemoryMarshal.Cast<byte, GroundTriangle>(reader.Bytes(triangleCount * TriangleSize, "triangles"))];
        int passageCount = reader.Count("passages", MaxElements);
        List<GroundPassage> passages = [];
        before = 0;
        for (int index = 0; index < passageCount; index++)
        {
            before = unchecked(before + ReadStep(reader, "passages"));
            passages.Add(new GroundPassage(before, unchecked(before + ReadStep(reader, "passages"))));
        }

        int linkCount = reader.Count("links", MaxElements);
        List<GroundLink> links = [];
        for (int index = 0; index < linkCount; index++)
        {
            links.Add(new GroundLink(ReadPlace(reader, "links"), ReadPlace(reader, "links"), reader.Single("links"), ReadFlag(reader, "links"), reader.Byte("links"),
                reader.UInt16("links")));
        }

        return new GroundNavigationMesh(agent, vertices, ImmutableCollectionsMarshal.AsImmutableArray(polygons), ImmutableCollectionsMarshal.AsImmutableArray(cornerVertices),
            ImmutableCollectionsMarshal.AsImmutableArray(cornerNeighbours), heightPoints, triangles, [.. passages], [.. links]);
    }

    // The polygons, and how many corners, height points and triangles they have together.
    private static (GroundPolygon[] Polygons, int Corners, int HeightPoints, int Triangles) ReadPolygons(MapFileReader reader)
    {
        int count = reader.Count("polygons", MaxElements);
        ReadOnlySpan<byte> stored = reader.Bytes(count * PolygonSize, "polygons");
        GroundPolygon[] polygons = new GroundPolygon[count];
        (int corners, int heightPoints, int triangles) = (0, 0, 0);
        for (int index = 0; index < count; index++)
        {
            ReadOnlySpan<byte> polygon = stored.Slice(index * PolygonSize, PolygonSize);
            polygons[index] = new GroundPolygon(corners, polygon[0], heightPoints, polygon[1], triangles, polygon[2], polygon[3], MemoryMarshal.Read<ushort>(polygon[4..]));
            (corners, heightPoints, triangles) = (corners + polygon[0], heightPoints + polygon[1], triangles + polygon[2]);
            if (corners > MaxElements || heightPoints > MaxElements || triangles > MaxElements)
            {
                throw reader.Malformed("polygons", "too many corners, height points or triangles");
            }
        }

        // Every corner takes at least a byte for its vertex and one for its neighbour.
        return corners <= reader.Remaining / 2
            ? (polygons, corners, heightPoints, triangles)
            : throw new MapFileFormatException(MapFileError.Truncated, "Ground navigation file ends early (corners).");
    }

    private static ImmutableArray<Vector3> ReadPlaces(MapFileReader reader, int count, string part) =>
        [.. MemoryMarshal.Cast<byte, Vector3>(reader.Bytes(count * PlaceSize, part))];

    private static void WritePlace(BinaryWriter writer, Vector3 place)
    {
        writer.Write(place.X);
        writer.Write(place.Y);
        writer.Write(place.Z);
    }

    private static Vector3 ReadPlace(MapFileReader reader, string part) => new(reader.Single(part), reader.Single(part), reader.Single(part));

    private static bool ReadFlag(MapFileReader reader, string part)
    {
        byte value = reader.Byte(part);
        return value <= 1 ? value == 1 : throw reader.Malformed(part, $"invalid flag {value}");
    }

    private static void WriteStep(BinaryWriter writer, int step) => writer.Write7BitEncodedInt((step << 1) ^ (step >> 31));

    private static int ReadStep(MapFileReader reader, string part)
    {
        uint value = 0;
        for (int shift = 0; shift <= LastStepShift; shift += StepBits)
        {
            byte next = reader.Byte(part);
            value |= (next & 0x7Fu) << shift;
            if ((next & 0x80) == 0)
            {
                return (int)(value >> 1) ^ -(int)(value & 1);
            }
        }

        throw reader.Malformed(part, "a step is longer than five bytes");
    }
}
