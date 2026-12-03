using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.GameplayTags;

/// <summary>
/// A gameplay tag sent by its network index (the fast-replication form of <c>FGameplayTag</c>): a set bit, then the
/// index in as many bits as the game's tag count needs. The index is the tag's position in the game's network tag list,
/// so both the index and its bit count belong to one game build. The other form, a clear bit followed by the tag's name,
/// is written by the value codec.
/// </summary>
public static class GameplayTagNetIndex
{
    /// <summary>Most index bits a build can use.</summary>
    public const int MaxBits = 16;

    /// <summary>Writes a tag by its network index.</summary>
    /// <param name="writer">Destination.</param>
    /// <param name="index">The tag's network index.</param>
    /// <param name="bits">Index bits of the game build (1 to <see cref="MaxBits"/>).</param>
    public static void Write(BitWriter writer, ushort index, int bits)
    {
        ArgumentNullException.ThrowIfNull(writer);
        CheckBits(bits);
        if (index >= 1 << bits)
        {
            throw new InvalidPacketException("Gameplay tag index outside its field");
        }

        writer.WriteBit(true);
        writer.WriteBits(index, bits);
    }

    /// <summary>Reads a tag sent by its network index.</summary>
    /// <param name="reader">Source.</param>
    /// <param name="bits">Index bits of the game build (1 to <see cref="MaxBits"/>).</param>
    /// <returns>The tag's network index.</returns>
    public static ushort Read(BitReader reader, int bits)
    {
        ArgumentNullException.ThrowIfNull(reader);
        CheckBits(bits);
        return reader.ReadBit()
            ? (ushort)reader.ReadBits(bits)
            : throw new InvalidPacketException("Expected a gameplay tag sent by its network index");
    }

    private static void CheckBits(int bits)
    {
        if (bits is < 1 or > MaxBits)
        {
            throw new ArgumentOutOfRangeException(nameof(bits), "A gameplay tag index has 1 to 16 bits");
        }
    }
}
