using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.Replication;

/// <summary>A text the receiver builds by filling in the <c>{0}</c>, <c>{1}</c>… of another one.</summary>
/// <param name="Format">The text to fill in.</param>
/// <param name="Arguments">What to fill in, in order.</param>
public sealed record OrderedFormatText(LocalizedText Format, IReadOnlyList<LocalizedText> Arguments) : LocalizedText
{
    /// <summary>The history type (<c>ETextHistoryType::OrderedFormat</c>).</summary>
    internal const byte HistoryType = 2;

    // ETextFlag::Transient, which the engine gives every text it formats.
    private const uint Transient = 1;

    // EFormatArgumentType::Text.
    private const byte TextArgument = 4;

    private const int MaxArguments = 16;

    private protected override uint Flags => Transient;

    private protected override byte History => HistoryType;

    /// <inheritdoc />
    public bool Equals(OrderedFormatText? other) => other is not null && Format == other.Format && Arguments.SequenceEqual(other.Arguments);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(Format, Arguments.Count);

    /// <summary>Reads the text to fill in and its arguments, each a text.</summary>
    /// <param name="reader">Source.</param>
    /// <param name="depth">How many texts this one is inside of.</param>
    /// <returns>The text.</returns>
    internal static OrderedFormatText ReadHistory(BitReader reader, int depth)
    {
        LocalizedText format = Read(reader, depth + 1);
        uint count = (uint)reader.ReadBits(32);
        if (count > MaxArguments)
        {
            throw new InvalidPacketException("Too many text arguments");
        }

        LocalizedText[] arguments = new LocalizedText[count];
        for (int index = 0; index < arguments.Length; index++)
        {
            arguments[index] = reader.ReadBits(8) == TextArgument ? Read(reader, depth + 1) : throw new InvalidPacketException("Only texts are supported as text arguments");
        }

        return new OrderedFormatText(format, arguments);
    }

    private protected override void WriteHistory(BitWriter writer)
    {
        if (Arguments.Count > MaxArguments)
        {
            throw new InvalidPacketException("Too many text arguments");
        }

        Format.Write(writer);
        writer.WriteBits((uint)Arguments.Count, 32);
        foreach (LocalizedText argument in Arguments)
        {
            writer.WriteBits(TextArgument, 8);
            argument.Write(writer);
        }
    }
}
