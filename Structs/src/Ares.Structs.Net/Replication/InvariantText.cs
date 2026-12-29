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

    /// <summary>No text at all, as an unset one is sent: without flags and without a string.</summary>
    public static InvariantText Empty { get; } = new("");

    private protected override uint Flags => Text.Length == 0 ? 0 : CultureInvariant;

    private protected override byte History => HistoryType;

    /// <summary>Reads the text itself, after the 32-bit flag saying it is there.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The text; <see cref="Empty"/> when it is not there.</returns>
    internal static InvariantText ReadHistory(BitReader reader) => reader.ReadBits(32) switch
    {
        0 => Empty,
        1 => new InvariantText(reader.ReadString()),
        _ => throw new InvalidPacketException("Text with an invalid string flag"),
    };

    private protected override void WriteHistory(BitWriter writer)
    {
        writer.WriteBits(Text.Length == 0 ? 0U : 1U, 32);
        if (Text.Length == 0)
        {
            return;
        }

        writer.WriteString(Text);
    }
}
