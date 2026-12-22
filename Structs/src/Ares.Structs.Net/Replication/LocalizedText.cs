using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.Replication;

/// <summary>
/// A text (<c>FText</c>) the receiver shows in its own language: its flags, the type of its history and what that history
/// needs to build the text. The codecs support the kinds derived from this one.
/// </summary>
public abstract record LocalizedText
{
    private const int MaxDepth = 4;

    /// <summary>The text's flags (<c>ETextFlag</c>).</summary>
    private protected abstract uint Flags { get; }

    /// <summary>The type of the text's history (<c>ETextHistoryType</c>).</summary>
    private protected abstract byte History { get; }

    /// <summary>Writes the text.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteBits(Flags, 32);
        writer.WriteBits(History, 8);
        WriteHistory(writer);
    }

    /// <summary>Reads a text.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The text.</returns>
    /// <exception cref="InvalidPacketException">The text is of a kind that is not supported.</exception>
    public static LocalizedText Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return Read(reader, 0);
    }

    /// <summary>Writes what the text's history needs.</summary>
    /// <param name="writer">Destination.</param>
    private protected abstract void WriteHistory(BitWriter writer);

    /// <summary>Reads a text inside another one.</summary>
    /// <param name="reader">Source.</param>
    /// <param name="depth">How many texts it is inside of.</param>
    /// <returns>The text.</returns>
    private protected static LocalizedText Read(BitReader reader, int depth)
    {
        if (depth >= MaxDepth)
        {
            throw new InvalidPacketException("Texts nested too deeply");
        }

        _ = reader.ReadBits(32);
        return (byte)reader.ReadBits(8) switch
        {
            StringTableText.HistoryType => StringTableText.ReadHistory(reader),
            OrderedFormatText.HistoryType => OrderedFormatText.ReadHistory(reader, depth),
            InvariantText.HistoryType => InvariantText.ReadHistory(reader),
            _ => throw new InvalidPacketException("Unsupported kind of text"),
        };
    }
}
