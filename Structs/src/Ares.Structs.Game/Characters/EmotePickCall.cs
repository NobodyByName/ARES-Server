using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Characters;

/// <summary>
/// The emote a client picks with <c>Server_SetEmoteData</c> on the emote component: a presence bit, then the index into
/// the character's emote list (32 bits), then one more bit the client always sends after it (<see cref="UnknownTrailingBits"/>).
/// </summary>
public static class EmotePickCall
{
    /// <summary>Bits the client sends after the index; their meaning is unknown and they were 0 in every call seen.</summary>
    public const int UnknownTrailingBits = 1;

    private const int IndexBits = 32;

    /// <summary>Reads the picked index.</summary>
    /// <param name="payload">The call's field payload.</param>
    /// <returns>The index; 0 when the call leaves it out.</returns>
    public static int Read(ActorFieldPayload payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        BitReader reader = new(payload.Payload, payload.PayloadBits);
        int index = reader.ReadBit() ? unchecked((int)reader.ReadBits(IndexBits)) : 0;
        return reader.Remaining <= UnknownTrailingBits ? index : throw new InvalidPacketException("Trailing emote pick bits");
    }
}
