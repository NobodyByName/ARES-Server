using System.Buffers.Binary;
using System.Text;

namespace Ares.Common.Maps;

/// <summary>
/// The parts the ARES map data formats share: little-endian values, strings as an int32 byte count followed by UTF-8,
/// and a header of an 8-byte ASCII magic, the format version (int32), the game build id (int32) and the map name.
/// </summary>
internal static class MapFileEncoding
{
    /// <summary>The longest string a reader accepts, in bytes.</summary>
    public const int MaxStringLength = 4096;

    public static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    /// <summary>Writes the header.</summary>
    public static void WriteHeader(BinaryWriter writer, ReadOnlySpan<byte> magic, int version, int gameBuildId, string mapName)
    {
        RequireLittleEndian();
        writer.Write(magic);
        writer.Write(version);
        writer.Write(gameBuildId);
        WriteString(writer, mapName);
    }

    /// <summary>Writes a string: its UTF-8 byte count, then the bytes.</summary>
    public static void WriteString(BinaryWriter writer, string value)
    {
        byte[] bytes = Utf8.GetBytes(value);
        writer.Write(bytes.Length);
        writer.Write(bytes);
    }

    /// <summary>Reads a whole stream into memory.</summary>
    public static byte[] ReadAll(Stream stream)
    {
        RequireLittleEndian();
        using MemoryStream copy = new();
        stream.CopyTo(copy);
        return copy.ToArray();
    }

    private static void RequireLittleEndian()
    {
        if (!BitConverter.IsLittleEndian)
        {
            throw new PlatformNotSupportedException("Map data files need a little-endian machine.");
        }
    }
}

/// <summary>Reads the values of a map data file held in memory, failing with <see cref="MapFileFormatException"/>.</summary>
internal sealed class MapFileReader
{
    private readonly byte[] _data;
    private readonly string _format;
    private int _offset;

    /// <summary>A reader at the start of <paramref name="data"/>, a file of the format named <paramref name="format"/>.</summary>
    public MapFileReader(byte[] data, string format)
    {
        _data = data;
        _format = format;
    }

    /// <summary>Bytes left after the current position.</summary>
    public int Remaining => _data.Length - _offset;

    /// <summary>
    /// Reads and checks the header: the magic, then the format version, then the game build.
    /// </summary>
    /// <returns>The game build id and the map name.</returns>
    public (int GameBuildId, string MapName) Header(ReadOnlySpan<byte> magic, int version, int expectedGameBuildId)
    {
        if (Remaining < magic.Length || !_data.AsSpan(0, magic.Length).SequenceEqual(magic))
        {
            throw new MapFileFormatException(MapFileError.WrongFormat, $"Not {Article()} {_format} file.");
        }

        _offset = magic.Length;
        int found = Int32("header");
        if (found != version)
        {
            throw new MapFileFormatException(MapFileError.UnsupportedFormatVersion, $"{Capitalized()} format version {found} is not supported (expected {version}).");
        }

        int build = Int32("header");
        return build != expectedGameBuildId
            ? throw new MapFileFormatException(MapFileError.GameBuildMismatch, $"{Capitalized()} file is for game build {build}, expected {expectedGameBuildId}.")
            : (build, String("header"));
    }

    /// <summary>A byte.</summary>
    public byte Byte(string part) => Take(1, part)[0];

    /// <summary>An int16.</summary>
    public short Int16(string part) => BinaryPrimitives.ReadInt16LittleEndian(Take(sizeof(short), part));

    /// <summary>A uint16.</summary>
    public ushort UInt16(string part) => BinaryPrimitives.ReadUInt16LittleEndian(Take(sizeof(ushort), part));

    /// <summary>An int32.</summary>
    public int Int32(string part) => BinaryPrimitives.ReadInt32LittleEndian(Take(sizeof(int), part));

    /// <summary>A float32.</summary>
    public float Single(string part) => BinaryPrimitives.ReadSingleLittleEndian(Take(sizeof(float), part));

    /// <summary>A float64.</summary>
    public double Double(string part) => BinaryPrimitives.ReadDoubleLittleEndian(Take(sizeof(double), part));

    /// <summary>A count: an int32 from zero to <paramref name="max"/>.</summary>
    public int Count(string part, int max)
    {
        int count = Int32(part);
        return count >= 0 && count <= max ? count : throw Malformed(part, $"invalid count {count}");
    }

    /// <summary>A string: an int32 byte count, then UTF-8.</summary>
    public string String(string part)
    {
        int length = Int32(part);
        if (length is <= 0 or > MapFileEncoding.MaxStringLength)
        {
            throw Malformed(part, $"invalid string length {length}");
        }

        try
        {
            return MapFileEncoding.Utf8.GetString(Take(length, part));
        }
        catch (DecoderFallbackException)
        {
            throw Malformed(part, "a string is not valid UTF-8");
        }
    }

    /// <summary>The next <paramref name="count"/> bytes.</summary>
    public ReadOnlySpan<byte> Bytes(int count, string part) => Take(count, part);

    /// <summary>Fails unless the whole file was read.</summary>
    public void End()
    {
        if (Remaining != 0)
        {
            throw Malformed("end", $"{Remaining} bytes after the last section");
        }
    }

    /// <summary>The error for inconsistent content.</summary>
    public MapFileFormatException Malformed(string part, string problem) =>
        new(MapFileError.Malformed, $"{Capitalized()} file is malformed ({part}): {problem}.");

    private ReadOnlySpan<byte> Take(int count, string part)
    {
        if (count < 0 || count > Remaining)
        {
            throw new MapFileFormatException(MapFileError.Truncated, $"{Capitalized()} file ends early ({part}).");
        }

        ReadOnlySpan<byte> span = _data.AsSpan(_offset, count);
        _offset += count;
        return span;
    }

    private string Article() => "aeiou".Contains(char.ToLowerInvariant(_format[0]), StringComparison.Ordinal) ? $"an {_format}" : $"a {_format}";

    private string Capitalized() => char.ToUpperInvariant(_format[0]) + _format[1..];
}
