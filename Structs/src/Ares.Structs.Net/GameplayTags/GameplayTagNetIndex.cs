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

    /// <summary>Most tags a network tag list can hold; the engine reserves index 65535 as no tag.</summary>
    public const int MaxTags = ushort.MaxValue - 1;

    /// <summary>
    /// Index bits of a network tag list of <paramref name="tagCount"/> tags: the engine numbers them from 0 and keeps
    /// <paramref name="tagCount"/> + 1 as its invalid index, and sends as many bits as that number's base-2 logarithm
    /// rounded up.
    /// </summary>
    /// <param name="tagCount">Tags in the list (1 to <see cref="MaxTags"/>).</param>
    /// <returns>The bit count.</returns>
    public static int BitsFor(int tagCount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(tagCount, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(tagCount, MaxTags);
        int bits = 0;
        while (1 << bits < tagCount + 1)
        {
            bits++;
        }

        return bits;
    }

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
