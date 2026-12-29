using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Pings;

/// <summary>The values the ping calls share, as they are sent.</summary>
internal static class PingWire
{
    private const int TagCountBits = 6;

    /// <summary>Writes a vector of doubles.</summary>
    public static void WriteVector(BitWriter writer, Vector3D value)
    {
        WriteDouble(writer, value.X);
        WriteDouble(writer, value.Y);
        WriteDouble(writer, value.Z);
    }

    /// <summary>Reads a vector of doubles, which must be finite.</summary>
    public static Vector3D ReadVector(BitReader reader) => new(ReadDouble(reader), ReadDouble(reader), ReadDouble(reader));

    /// <summary>Writes a finite number.</summary>
    public static void WriteDouble(BitWriter writer, double value) =>
        writer.WriteBits(BitConverter.DoubleToUInt64Bits(double.IsFinite(value) ? value : throw new InvalidPacketException("Ping numbers must be finite")), 64);

    /// <summary>Reads a finite number.</summary>
    public static double ReadDouble(BitReader reader)
    {
        double value = BitConverter.UInt64BitsToDouble(reader.ReadBits(64));
        return double.IsFinite(value) ? value : throw new InvalidPacketException("Non-finite ping number");
    }

    /// <summary>Writes a text, or the empty text for null.</summary>
    public static void WriteText(BitWriter writer, LocalizedText? text) => (text ?? InvariantText.Empty).Write(writer);

    /// <summary>Reads a text; null for the empty text.</summary>
    public static LocalizedText? ReadText(BitReader reader) => LocalizedText.Read(reader) is var text && text != InvariantText.Empty ? text : null;

    /// <summary>Writes an icon's object path as a soft reference: a set bit, then the path as a string.</summary>
    public static void WriteIcon(BitWriter writer, string path)
    {
        writer.WriteBit(true);
        writer.WriteString(path, PingInformation.MaxIconLength);
    }

    /// <summary>Reads an icon's object path.</summary>
    public static string ReadIcon(BitReader reader) => reader.ReadBit()
        ? reader.ReadString(PingInformation.MaxIconLength)
        : throw new InvalidPacketException("Unsupported form of a soft reference");

    /// <summary>Writes a tag by its network index; no tag has the index after the list's end the engine keeps for it.</summary>
    public static void WriteTag(BitWriter writer, NetGameplayTag? tag, int tagCount) =>
        GameplayTagNetIndex.Write(writer, tag?.Index ?? checked((ushort)(tagCount + 1)), GameplayTagNetIndex.BitsFor(tagCount));

    /// <summary>Reads a tag; null for no tag.</summary>
    public static NetGameplayTag? ReadTag(BitReader reader, int tagCount)
    {
        int bits = GameplayTagNetIndex.BitsFor(tagCount);
        ushort index = GameplayTagNetIndex.Read(reader, bits);
        return index < tagCount ? new NetGameplayTag(index, bits) : null;
    }

    /// <summary>Writes a tag container: a set bit when it is empty, else a clear bit, the count and the tags.</summary>
    public static void WriteTags(BitWriter writer, IReadOnlyList<NetGameplayTag> tags)
    {
        writer.WriteBit(tags.Count == 0);
        if (tags.Count == 0)
        {
            return;
        }

        writer.WriteBits(tags.Count < 1 << TagCountBits ? (uint)tags.Count : throw new InvalidPacketException("Too many ping tags"), TagCountBits);
        foreach (NetGameplayTag tag in tags)
        {
            tag.Write(writer);
        }
    }

    /// <summary>Reads a tag container.</summary>
    public static IReadOnlyList<NetGameplayTag> ReadTags(BitReader reader, int tagCount)
    {
        if (reader.ReadBit())
        {
            return [];
        }

        NetGameplayTag?[] tags = new NetGameplayTag?[(int)reader.ReadBits(TagCountBits)];
        for (int index = 0; index < tags.Length; index++)
        {
            tags[index] = ReadTag(reader, tagCount);
        }

        return [.. tags.OfType<NetGameplayTag>()];
    }
}
