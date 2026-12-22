using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.Replication;

/// <summary>A text given as an entry of a string table: the receiver shows the entry in its own language.</summary>
/// <param name="Table">Object path of the string table.</param>
/// <param name="Key">Key of the entry.</param>
public sealed record StringTableText(string Table, string Key) : LocalizedText
{
    /// <summary>The history type (<c>ETextHistoryType::StringTableEntry</c>).</summary>
    internal const byte HistoryType = 11;

    private protected override uint Flags => 0;

    private protected override byte History => HistoryType;

    /// <summary>Reads the table's name and the entry's key.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The text.</returns>
    internal static StringTableText ReadHistory(BitReader reader)
    {
        NetworkName table = NetworkName.Read(reader);
        return table.Number == 0 ? new StringTableText(table.Text, reader.ReadString()) : throw new InvalidPacketException("Numbered string table names are not supported");
    }

    private protected override void WriteHistory(BitWriter writer)
    {
        new NetworkName(Table, 0).Write(writer);
        writer.WriteString(Key);
    }
}
