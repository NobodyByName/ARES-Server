using System.Collections.Immutable;
using System.Runtime.InteropServices;
using Ares.Structs.Core;
using Ares.Structs.Core.Geometry;

namespace Ares.Common.Maps;

/// <summary>
/// Reads and writes <see cref="MapAirNavigation"/> in the ARES air navigation format, version <see cref="FormatVersion"/>.
/// </summary>
/// <remarks>
/// <para>
/// All values are little-endian; strings are an int32 byte count followed by UTF-8; counts are int32. Header: the 8
/// ASCII bytes <c>ARESANAV</c>, the format version (int32), the game build id (int32) and the map name. Then the octree
/// count and, per octree: its name, voxel size (int32), depth (int32), origin (three float64), bounds size (three
/// int32), <see cref="AirNavigationOctree.Unknown0"/> (int32), the node count, each node's first child (int32), each
/// node's child mask (byte), the brick count and the bricks (bytes).
/// </para>
/// <para>
/// Reading checks the magic, then the format version, then the game build, every count, and each octree's structure
/// (see <see cref="AirNavigationOctree"/>); the data must be consumed exactly. Failures raise
/// <see cref="MapFileFormatException"/>.
/// </para>
/// </remarks>
public static class MapAirNavigationFile
{
    /// <summary>The format version this code reads and writes.</summary>
    public const int FormatVersion = 1;

    private const string Format = "air navigation";
    private const int MaxOctrees = 64;
    private const int MaxElements = 1 << 28;

    private static ReadOnlySpan<byte> Magic => "ARESANAV"u8;

    /// <summary>Writes a map's octrees to a stream.</summary>
    public static void Write(Stream stream, MapAirNavigation navigation)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentNullException.ThrowIfNull(navigation);
        using BinaryWriter writer = new(stream, MapFileEncoding.Utf8, leaveOpen: true);
        MapFileEncoding.WriteHeader(writer, Magic, FormatVersion, navigation.GameBuildId, navigation.MapName);
        writer.Write(navigation.Octrees.Length);
        foreach (AirNavigationOctree octree in navigation.Octrees)
        {
            MapFileEncoding.WriteString(writer, octree.Name);
            writer.Write(octree.VoxelSize);
            writer.Write(octree.Depth);
            writer.Write(octree.Origin.X);
            writer.Write(octree.Origin.Y);
            writer.Write(octree.Origin.Z);
            writer.Write(checked((int)octree.BoundsSize.X));
            writer.Write(checked((int)octree.BoundsSize.Y));
            writer.Write(checked((int)octree.BoundsSize.Z));
            writer.Write(octree.Unknown0);
            writer.Write(octree.FirstChildren.Length);
            writer.Write(MemoryMarshal.AsBytes(octree.FirstChildren.AsSpan()));
            writer.Write(octree.ChildMasks.AsSpan());
            writer.Write(octree.Bricks.Length);
            writer.Write(octree.Bricks.AsSpan());
        }
    }

    /// <summary>Reads a map's octrees written for the current game build (<see cref="GameBuild.GameDataBuildId"/>).</summary>
    /// <exception cref="MapFileFormatException">The stream does not hold valid air navigation for this build.</exception>
    public static MapAirNavigation Read(Stream stream) => Read(stream, GameBuild.GameDataBuildId);

    /// <summary>Reads a map's octrees, requiring them to be written for a given game build.</summary>
    /// <exception cref="MapFileFormatException">The stream does not hold valid air navigation for that build.</exception>
    public static MapAirNavigation Read(Stream stream, int expectedGameBuildId)
    {
        ArgumentNullException.ThrowIfNull(stream);
        MapFileReader reader = new(MapFileEncoding.ReadAll(stream), Format);
        (int gameBuildId, string mapName) = reader.Header(Magic, FormatVersion, expectedGameBuildId);
        int count = reader.Count("octree", MaxOctrees);
        List<AirNavigationOctree> octrees = [];
        for (int index = 0; index < count; index++)
        {
            string name = reader.String("octree");
            int voxelSize = reader.Int32("octree");
            int depth = reader.Int32("octree");
            Vector3D origin = new(reader.Double("octree"), reader.Double("octree"), reader.Double("octree"));
            Vector3D bounds = new(reader.Int32("octree"), reader.Int32("octree"), reader.Int32("octree"));
            int unknown0 = reader.Int32("octree");
            int nodeCount = reader.Count("octree nodes", MaxElements);
            ImmutableArray<int> firstChildren = [.. MemoryMarshal.Cast<byte, int>(reader.Bytes(nodeCount * sizeof(int), "octree nodes"))];
            ImmutableArray<byte> childMasks = [.. reader.Bytes(nodeCount, "octree nodes")];
            int brickCount = reader.Count("octree bricks", MaxElements);
            ImmutableArray<byte> bricks = [.. reader.Bytes(brickCount, "octree bricks")];
            try
            {
                octrees.Add(new AirNavigationOctree(name, voxelSize, origin, depth, bounds, unknown0, firstChildren, childMasks, bricks));
            }
            catch (ArgumentException error)
            {
                throw reader.Malformed("octree", error.Message);
            }
        }

        reader.End();
        return new MapAirNavigation(gameBuildId, mapName, octrees);
    }
}
