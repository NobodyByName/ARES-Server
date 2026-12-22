using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.Replication;

/// <summary>A text that is the same in every language.</summary>
/// <param name="Text">The text.</param>
public sealed record InvariantText(string Text) : LocalizedText
{
    /// <summary>The history type (<c>ETextHistoryType::None</c>, -1).</summary>
    internal const byte HistoryType = 255;

    // ETextFlag::CultureInvariant.
    private const uint CultureInvariant = 2;

    private protected override uint Flags => CultureInvariant;

    private protected override byte History => HistoryType;

    /// <summary>Reads the text itself, after the 32-bit flag saying it is there.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The text.</returns>
    internal static InvariantText ReadHistory(BitReader reader) =>
        reader.ReadBits(32) == 1 ? new InvariantText(reader.ReadString()) : throw new InvalidPacketException("Text without a history or a string");

    private protected override void WriteHistory(BitWriter writer)
    {
        writer.WriteBits(1, 32);
        writer.WriteString(Text);
    }
}
