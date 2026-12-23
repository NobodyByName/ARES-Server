using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Characters;

/// <summary>A granted ability in the ability component's list.</summary>
/// <param name="ReplicationId">Element replication id (unique in the list).</param>
/// <param name="Handle">Ability spec handle.</param>
/// <param name="Ability">Exported class default object of the ability.</param>
public readonly record struct GrantedAbility(int ReplicationId, int Handle, ulong Ability);

/// <summary>
/// The ability component's granted abilities (<c>ActivatableAbilities</c>), a fast array sent through its own
/// delta serializer.
/// </summary>
public static class ActivatableAbilities
{
    /// <summary>Largest number of abilities in one update.</summary>
    public const int MaxAbilities = 64;

    private const int NoIndex = -1;

    /// <summary>Writes the field payload of the list's first state: every ability added, at level 0 with no input.</summary>
    /// <param name="writer">Destination.</param>
    /// <param name="abilities">The abilities.</param>
    public static void WriteInitial(BitWriter writer, IReadOnlyList<GrantedAbility> abilities)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(abilities);
        if (abilities.Count is < 1 or > MaxAbilities || abilities.Any(ability => ability.Ability < 3 || !NetGuid.IsStatic(ability.Ability)))
        {
            throw new InvalidPacketException("Invalid ability list");
        }

        new FastArrayHeader(ArrayKey: 1, BaseKey: NoIndex, Removed: 0, Changed: abilities.Count).Write(writer, deltaStruct: false);
        foreach (GrantedAbility ability in abilities)
        {
            writer.WriteInt32(ability.ReplicationId);
            writer.WriteInt32(ability.Handle);
            NetGuid.Write(writer, ability.Ability);
            writer.WriteInt32(0); // Level.
            writer.WriteInt32(NoIndex); // Input id.
            NetGuid.Write(writer, 0); // Source object.
            writer.WriteBit(true); // No dynamic ability tags.
            writer.WriteBits(0, 16); // Replicated instances.
        }
    }
}
