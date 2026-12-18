using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Characters;

/// <summary>
/// The ability a client's ability system call is about (<c>ServerTryActivateAbility</c>, <c>ServerEndAbility</c>,
/// <c>ServerCancelAbility</c> on <see cref="CharacterDefaults.AbilitySystem"/>): each names it by its spec handle
/// (<c>FGameplayAbilitySpecHandle</c>) as its first parameter, a presence bit then the handle's 32-bit value. The
/// parameters after it (input state, activation info, prediction key) are not read.
/// </summary>
public static class AbilityCallHandle
{
    private const int HandleBits = 32;

    /// <summary>Reads the spec handle a call names.</summary>
    /// <param name="payload">The call's field payload.</param>
    /// <returns>The handle; 0, which no granted ability has, when the call leaves it out.</returns>
    public static int Read(ActorFieldPayload payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        BitReader reader = new(payload.Payload, payload.PayloadBits);
        if (reader.Remaining < 1)
        {
            throw new InvalidPacketException("Ability call without parameters");
        }

        if (!reader.ReadBit())
        {
            return 0;
        }

        return reader.Remaining >= HandleBits ? unchecked((int)reader.ReadBits(HandleBits)) : throw new InvalidPacketException("Truncated ability spec handle");
    }

    /// <summary>
    /// Reads the prediction key of an activation (<c>ServerTryActivateAbility</c> or
    /// <c>ServerTryActivateAbilityWithEventData</c>): both start with the spec handle, the input state (one bit) and
    /// the prediction key (a presence bit, then the key). The event data after it is not read.
    /// </summary>
    /// <param name="payload">The call's field payload.</param>
    /// <returns>The key; <see cref="PredictionKey.None"/> when the call leaves it out.</returns>
    public static PredictionKey ReadActivationKey(ActorFieldPayload payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        BitReader reader = new(payload.Payload, payload.PayloadBits);
        if (reader.ReadBit())
        {
            _ = reader.ReadBits(HandleBits);
        }

        _ = reader.ReadBit();
        return reader.ReadBit() ? PredictionKey.Read(reader) : PredictionKey.None;
    }
}
