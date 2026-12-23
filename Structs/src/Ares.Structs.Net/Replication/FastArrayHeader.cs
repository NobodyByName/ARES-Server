using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.Replication;

/// <summary>
/// What a fast array's change starts with, before its removed and changed elements. This game's header has one more bit
/// after the base replication key than the stock engine's.
/// </summary>
/// <param name="ArrayKey">The array's replication key after the change.</param>
/// <param name="BaseKey">The key the client last received; -1 for the array's first state.</param>
/// <param name="Removed">Number of removed elements.</param>
/// <param name="Changed">Number of added or changed elements.</param>
public readonly record struct FastArrayHeader(int ArrayKey, int BaseKey, int Removed, int Changed)
{
    /// <summary>Writes the header.</summary>
    /// <param name="writer">Destination.</param>
    /// <param name="deltaStruct">Whether the elements follow in the delta-struct form.</param>
    public void Write(BitWriter writer, bool deltaStruct)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteBit(deltaStruct);
        writer.WriteInt32(ArrayKey);
        writer.WriteInt32(BaseKey);
        writer.WriteBit(false);
        writer.WriteInt32(Removed);
        writer.WriteInt32(Changed);
    }
}
