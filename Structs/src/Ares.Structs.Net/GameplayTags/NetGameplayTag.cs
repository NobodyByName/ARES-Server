using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.GameplayTags;

/// <summary>
/// A gameplay tag by its network index, with the index width of the game build whose network tag list numbers it
/// (<see cref="GameplayTagNetIndex"/>).
/// </summary>
/// <param name="Index">The tag's position in the network tag list.</param>
/// <param name="Bits">Index bits of the list (<see cref="GameplayTagNetIndex.BitsFor"/>).</param>
public readonly record struct NetGameplayTag(ushort Index, int Bits)
{
    /// <summary>Writes the tag in its network index form.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer) => GameplayTagNetIndex.Write(writer, Index, Bits);

    /// <summary>Reads a tag sent in its network index form.</summary>
    /// <param name="reader">Source.</param>
    /// <param name="bits">Index bits of the game build.</param>
    /// <returns>The tag.</returns>
    public static NetGameplayTag Read(BitReader reader, int bits) => new(GameplayTagNetIndex.Read(reader, bits), bits);
}
