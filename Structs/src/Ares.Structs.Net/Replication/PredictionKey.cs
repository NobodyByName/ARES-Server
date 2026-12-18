using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.Replication;

/// <summary>
/// A gameplay ability prediction key (<c>FPredictionKey</c>): a client numbers each predicted activation, and the server
/// confirms it with the same key. On the wire: a valid bit, a server-initiated bit, then for a valid key its 16-bit
/// number; no base key is sent.
/// </summary>
/// <param name="Current">The key's number; 0 for no key.</param>
/// <param name="ServerInitiated">Whether the server made the key.</param>
public sealed record PredictionKey(short Current, bool ServerInitiated = false)
{
    private const int CurrentBits = 16;

    /// <summary>No key.</summary>
    public static PredictionKey None { get; } = new(0);

    /// <summary>Whether the key names a prediction.</summary>
    public bool Valid => Current > 0;

    /// <summary>Writes the key.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteBit(Valid);
        writer.WriteBit(ServerInitiated);
        if (Valid)
        {
            writer.WriteBits(unchecked((ushort)Current), CurrentBits);
        }
    }

    /// <summary>Reads a key.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The key.</returns>
    public static PredictionKey Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        bool valid = reader.ReadBit();
        bool serverInitiated = reader.ReadBit();
        if (!valid)
        {
            return serverInitiated ? new PredictionKey(0, true) : None;
        }

        short current = unchecked((short)reader.ReadBits(CurrentBits));
        return current > 0 ? new PredictionKey(current, serverInitiated) : throw new InvalidPacketException("A valid prediction key has a positive number");
    }
}
