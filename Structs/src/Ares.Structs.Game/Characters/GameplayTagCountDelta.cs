using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Structs.Game.Characters;

/// <summary>
/// A change of the tags a character's ability system shows other clients: the payload of its custom delta field
/// <c>GameplayTagCountContainer</c> (on <see cref="CharacterDefaults.AbilitySystem"/>). On the wire: a set bit, two clear
/// bits, the number of removed tags in seven bits and each removed tag in its network index form
/// (<see cref="GameplayTagNetIndex"/>); a clear bit, the number of added tags in seven bits and each added tag in that form
/// followed by a clear bit. What the clear bits can hold is not known; only these forms are read.
/// </summary>
/// <param name="Removed">The tags the character loses.</param>
/// <param name="Added">The tags the character gains.</param>
public sealed record GameplayTagCountDelta(IReadOnlyList<NetGameplayTag> Removed, IReadOnlyList<NetGameplayTag> Added)
{
    private const int CountBits = 7;
    private const int UnknownRemovedPrefixBits = 2;

    /// <summary>Writes the change.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(Removed);
        ArgumentNullException.ThrowIfNull(Added);
        if (Removed.Count >= 1 << CountBits || Added.Count >= 1 << CountBits)
        {
            throw new InvalidPacketException("Too many tags in one tag count change");
        }

        writer.WriteBit(true);
        writer.WriteBits(0, UnknownRemovedPrefixBits);
        writer.WriteBits((ulong)Removed.Count, CountBits);
        foreach (NetGameplayTag tag in Removed)
        {
            tag.Write(writer);
        }

        writer.WriteBit(false);
        writer.WriteBits((ulong)Added.Count, CountBits);
        foreach (NetGameplayTag tag in Added)
        {
            tag.Write(writer);
            writer.WriteBit(false);
        }
    }

    /// <summary>Reads a change in the form <see cref="Write"/> writes.</summary>
    /// <param name="reader">Source.</param>
    /// <param name="tagBits">Index bits of the game build's network tag list (<see cref="GameplayTagNetIndex.BitsFor"/>).</param>
    /// <returns>The change.</returns>
    public static GameplayTagCountDelta Read(BitReader reader, int tagBits)
    {
        ArgumentNullException.ThrowIfNull(reader);
        if (!reader.ReadBit() || reader.ReadBits(UnknownRemovedPrefixBits) != 0)
        {
            throw new InvalidPacketException("Unsupported tag count change");
        }

        NetGameplayTag[] removed = new NetGameplayTag[(int)reader.ReadBits(CountBits)];
        for (int index = 0; index < removed.Length; index++)
        {
            removed[index] = NetGameplayTag.Read(reader, tagBits);
        }

        if (reader.ReadBit())
        {
            throw new InvalidPacketException("Unsupported tag count change");
        }

        NetGameplayTag[] added = new NetGameplayTag[(int)reader.ReadBits(CountBits)];
        for (int index = 0; index < added.Length; index++)
        {
            added[index] = NetGameplayTag.Read(reader, tagBits);
            if (reader.ReadBit())
            {
                throw new InvalidPacketException("Unsupported tag count change");
            }
        }

        return new GameplayTagCountDelta(removed, added);
    }
}
