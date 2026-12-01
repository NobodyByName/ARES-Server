using System.Collections.Immutable;
using System.Numerics;
using Ares.Structs.Core;

namespace Ares.Common.Maps;

/// <summary>
/// Reads and writes <see cref="MapVisibilityBlockers"/> in the ARES visibility blocker format, version
/// <see cref="FormatVersion"/>.
/// </summary>
/// <remarks>
/// <para>
/// All values are little-endian; strings are an int32 byte count followed by UTF-8; counts are int32. Header: the 8
/// ASCII bytes <c>ARESVBLK</c>, the format version (int32), the game build id (int32) and the map name. Then the tag
/// count and tags, the data layer count and data layers, the blocker count and, per blocker (28 bytes): its tag index
/// (uint16), its data layer index (int16, −1 for the base map), its location and its scale (three float32 each).
/// </para>
/// <para>
/// Reading checks the magic, then the format version, then the game build, every count and index; the data must be
/// consumed exactly. Failures raise <see cref="MapFileFormatException"/>.
/// </para>
/// </remarks>
public static class MapVisibilityBlockersFile
{
    /// <summary>The format version this code reads and writes.</summary>
    public const int FormatVersion = 1;

    private const string Format = "visibility blocker";
    private const int MaxBlockers = 1 << 24;

    private static ReadOnlySpan<byte> Magic => "ARESVBLK"u8;

    /// <summary>Writes a map's blockers to a stream.</summary>
    /// <exception cref="ArgumentException">There are more tags or data layers than the format can index.</exception>
    public static void Write(Stream stream, MapVisibilityBlockers blockers)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentNullException.ThrowIfNull(blockers);
        if (blockers.Tags.Length > ushort.MaxValue + 1 || blockers.DataLayers.Length > short.MaxValue)
        {
            throw new ArgumentException("Too many tags or data layers for the format.", nameof(blockers));
        }

        using BinaryWriter writer = new(stream, MapFileEncoding.Utf8, leaveOpen: true);
        MapFileEncoding.WriteHeader(writer, Magic, FormatVersion, blockers.GameBuildId, blockers.MapName);
        WriteNames(writer, blockers.Tags);
        WriteNames(writer, blockers.DataLayers);
        writer.Write(blockers.Blockers.Length);
        foreach (VisibilityBlocker blocker in blockers.Blockers)
        {
            writer.Write((ushort)blocker.Tag);
            writer.Write((short)blocker.DataLayer);
            writer.Write(blocker.Location.X);
            writer.Write(blocker.Location.Y);
            writer.Write(blocker.Location.Z);
            writer.Write(blocker.Scale.X);
            writer.Write(blocker.Scale.Y);
            writer.Write(blocker.Scale.Z);
        }
    }

    /// <summary>Reads a map's blockers written for the current game build (<see cref="GameBuild.GameDataBuildId"/>).</summary>
    /// <exception cref="MapFileFormatException">The stream does not hold valid visibility blockers for this build.</exception>
    public static MapVisibilityBlockers Read(Stream stream) => Read(stream, GameBuild.GameDataBuildId);

    /// <summary>Reads a map's blockers, requiring them to be written for a given game build.</summary>
    /// <exception cref="MapFileFormatException">The stream does not hold valid visibility blockers for that build.</exception>
    public static MapVisibilityBlockers Read(Stream stream, int expectedGameBuildId)
    {
        ArgumentNullException.ThrowIfNull(stream);
        MapFileReader reader = new(MapFileEncoding.ReadAll(stream), Format);
        (int gameBuildId, string mapName) = reader.Header(Magic, FormatVersion, expectedGameBuildId);
        ImmutableArray<string> tags = ReadNames(reader, "tags", ushort.MaxValue + 1);
        ImmutableArray<string> layers = ReadNames(reader, "data layers", short.MaxValue);
        int count = reader.Count("blockers", MaxBlockers);
        ImmutableArray<VisibilityBlocker>.Builder blockers = ImmutableArray.CreateBuilder<VisibilityBlocker>(count);
        for (int index = 0; index < count; index++)
        {
            int tag = reader.UInt16("blockers");
            int layer = reader.Int16("blockers");
            Vector3 location = new(reader.Single("blockers"), reader.Single("blockers"), reader.Single("blockers"));
            Vector3 scale = new(reader.Single("blockers"), reader.Single("blockers"), reader.Single("blockers"));
            blockers.Add(new VisibilityBlocker(tag, layer, location, scale));
        }

        reader.End();
        try
        {
            return new MapVisibilityBlockers(gameBuildId, mapName, tags, layers, blockers.MoveToImmutable());
        }
        catch (ArgumentException error)
        {
            throw reader.Malformed("blockers", error.Message);
        }
    }

    private static void WriteNames(BinaryWriter writer, ImmutableArray<string> names)
    {
        writer.Write(names.Length);
        foreach (string name in names)
        {
            MapFileEncoding.WriteString(writer, name);
        }
    }

    private static ImmutableArray<string> ReadNames(MapFileReader reader, string part, int max)
    {
        int count = reader.Count(part, max);
        ImmutableArray<string>.Builder names = ImmutableArray.CreateBuilder<string>(count);
        for (int index = 0; index < count; index++)
        {
            names.Add(reader.String(part));
        }

        return names.MoveToImmutable();
    }
}
