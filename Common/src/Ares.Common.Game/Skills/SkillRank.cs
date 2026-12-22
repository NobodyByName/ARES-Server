using System.Text.Json.Serialization;
using Ares.Structs.Game.Skills;

namespace Ares.Common.Game.Skills;

/// <summary>A skill a player has unlocked: Host stores it, and it travels with the player's loadout to the raid.</summary>
/// <param name="SkillAssetId">Asset id of the skill.</param>
/// <param name="Rank">Points spent on it, from 1.</param>
public sealed record SkillRank(
    [property: JsonPropertyName("skill")] long SkillAssetId,
    [property: JsonPropertyName("rank")] int Rank);

/// <summary>Checks and copies of a player's skill ranks.</summary>
public static class SkillRanks
{
    /// <summary>Most skills a player can have unlocked: the levelable and the on/off ones the client's skill state can hold.</summary>
    public const int Maximum = 2 * CharacterSkillRegistry.Capacity;

    /// <summary>The points spent on <paramref name="ranks"/>.</summary>
    public static int Spent(IReadOnlyList<SkillRank> ranks)
    {
        ArgumentNullException.ThrowIfNull(ranks);
        return ranks.Sum(skill => skill.Rank);
    }

    /// <summary>The rank of skill <paramref name="skillAssetId"/> in <paramref name="ranks"/>; 0 when it is not unlocked.</summary>
    public static int RankOf(this IReadOnlyList<SkillRank> ranks, long skillAssetId)
    {
        ArgumentNullException.ThrowIfNull(ranks);
        return ranks.FirstOrDefault(skill => skill.SkillAssetId == skillAssetId)?.Rank ?? 0;
    }

    /// <summary>A read-only copy of <paramref name="ranks"/>.</summary>
    /// <exception cref="InvalidDataException">There are none (null) or more than <see cref="Maximum"/>, a skill appears twice, or a rank is below 1.</exception>
    public static IReadOnlyList<SkillRank> Copy(IReadOnlyList<SkillRank>? ranks) =>
        ranks is { Count: <= Maximum } && ranks.All(skill => skill is { SkillAssetId: not 0, Rank: >= 1 }) && ranks.DistinctBy(skill => skill.SkillAssetId).Count() == ranks.Count
            ? Array.AsReadOnly<SkillRank>([.. ranks])
            : throw new InvalidDataException("Invalid skill ranks");
}
