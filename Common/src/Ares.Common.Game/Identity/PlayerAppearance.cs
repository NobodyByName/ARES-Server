using Ares.Structs.Net.Replication;

namespace Ares.Common.Game.Identity;

/// <summary>
/// A raider's look as the character's skin selection: the hash of the customization item registry it was built
/// against and one registry index per visited slot, in the order the client walks the slots.
/// </summary>
/// <param name="UserId">Tenancy user id of the player.</param>
/// <param name="RegistryHash">Hash of the customization item registry.</param>
/// <param name="SkinIndices">Registry index per slot; 0xFFFF picks the slot's authored default.</param>
public sealed record PlayerAppearance(long UserId, ushort RegistryHash, IReadOnlyList<ushort> SkinIndices)
{
    /// <summary>Most slot indices one selection can hold: the longest array a property delta carries.</summary>
    public const int MaximumSkinIndices = PropertyCodec.MaxArrayElements;

    /// <summary>Same player, registry hash and indices in the same order.</summary>
    /// <param name="other">The other appearance.</param>
    /// <returns>Whether both select the same look for the same player.</returns>
    public bool Equals(PlayerAppearance? other) =>
        other is not null && UserId == other.UserId && RegistryHash == other.RegistryHash && SkinIndices.SequenceEqual(other.SkinIndices);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        HashCode hash = new();
        hash.Add(UserId);
        hash.Add(RegistryHash);
        foreach (ushort index in SkinIndices)
        {
            hash.Add(index);
        }

        return hash.ToHashCode();
    }
}

/// <summary>Validates and freezes the appearances of a reservation.</summary>
public static class PlayerAppearances
{
    /// <summary>Copies the appearances of the reserved players; requests may omit them.</summary>
    /// <param name="players">Reserved tenancy ids.</param>
    /// <param name="appearances">One appearance per reserved player, in any order, or null.</param>
    /// <returns>A read-only copy ordered by user id, or null when omitted.</returns>
    /// <exception cref="InvalidDataException">The list does not hold one non-empty selection per reserved player.</exception>
    public static IReadOnlyList<PlayerAppearance>? ForPlayers(IReadOnlyList<long> players, IReadOnlyList<PlayerAppearance?>? appearances)
    {
        ArgumentNullException.ThrowIfNull(players);
        if (appearances is null)
        {
            return null;
        }

        PlayerAppearance[] copy = [.. appearances.OfType<PlayerAppearance>()];
        if (copy.Length != appearances.Count || copy.Length != players.Count
            || copy.Any(appearance => appearance is not { UserId: > 0, SkinIndices.Count: > 0 and <= PlayerAppearance.MaximumSkinIndices })
            || !copy.Select(appearance => appearance.UserId).Order().SequenceEqual(players.Order()))
        {
            throw new InvalidDataException("Appearances do not match the reserved players");
        }

        return Array.AsReadOnly<PlayerAppearance>([.. copy
            .Select(appearance => appearance with { SkinIndices = Array.AsReadOnly([.. appearance.SkinIndices]) })
            .OrderBy(appearance => appearance.UserId)]);
    }

    /// <summary>Validates and freezes one player's appearance by the rules <see cref="ForPlayers"/> applies to each.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <returns>A read-only copy.</returns>
    /// <exception cref="InvalidDataException">The appearance is missing or not a non-empty selection of a player.</exception>
    public static PlayerAppearance ForPlayer(PlayerAppearance? appearance) =>
        appearance is null ? throw new InvalidDataException("Missing appearance") : ForPlayers([appearance.UserId], [appearance])![0];
}
