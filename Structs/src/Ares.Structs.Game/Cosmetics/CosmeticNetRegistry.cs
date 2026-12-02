namespace Ares.Structs.Game.Cosmetics;

/// <summary>
/// The character visual net registry a skin selection is encoded against: every non-developer cosmetic item
/// (<see cref="CosmeticItem"/>) with a non-zero asset id, ordered by asset id; an item's net index is its position. A
/// selection carries the registry's 16-bit hash, and the client ignores a selection whose hash differs from its own.
/// </summary>
public static class CosmeticNetRegistry
{
    /// <summary>The index a selection sends for a slot to leave it at its default item; no registry item has it.</summary>
    public const ushort DefaultIndex = ushort.MaxValue;

    /// <summary>The most items a registry can hold, so that every net index fits 16 bits and differs from <see cref="DefaultIndex"/>.</summary>
    public const int MaxCount = DefaultIndex;

    /// <summary>
    /// The registry hash of the items with asset ids <paramref name="assetIds"/>, in net index order: each id's low and
    /// then high 32 bits combined into a running hash (Jenkins <c>HashCombine</c>, from 0), whose halves are then XORed.
    /// </summary>
    public static ushort Hash(IEnumerable<long> assetIds)
    {
        ArgumentNullException.ThrowIfNull(assetIds);
        uint hash = assetIds.Select(assetId => unchecked((ulong)assetId))
            .Aggregate(0u, (current, bits) => HashCombine(HashCombine(current, (uint)bits), (uint)(bits >> 32)));

        return unchecked((ushort)(hash ^ (hash >> 16)));
    }

    /// <summary>The engine's <c>HashCombine</c>: Bob Jenkins' 96-bit mix of the two values and the golden ratio.</summary>
    private static uint HashCombine(uint a, uint c)
    {
        unchecked
        {
            // The mix starts by adding the golden ratio to a and subtracting it again.
            uint b = 0x9E3779B9;
            a -= c;
            a ^= c >> 13;
            b -= c;
            b -= a;
            b ^= a << 8;
            c -= a;
            c -= b;
            c ^= b >> 13;
            a -= b;
            a -= c;
            a ^= c >> 12;
            b -= c;
            b -= a;
            b ^= a << 16;
            c -= a;
            c -= b;
            c ^= b >> 5;
            a -= b;
            a -= c;
            a ^= c >> 3;
            b -= c;
            b -= a;
            b ^= a << 10;
            c -= a;
            c -= b;
            c ^= b >> 15;
            return c;
        }
    }
}
