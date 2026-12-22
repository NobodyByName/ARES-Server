using Ares.Common.Game.Experience;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Services.Content;

/// <summary>
/// The level groups Host serves and where a player stands in them: the player level, which follows from the player's total
/// experience, and rounds played, which ARES does not count. Levels grant no rewards.
/// </summary>
public sealed class LevelTracks
{
    /// <summary>The largest amount of a tracking item, and so the most experience a player can have.</summary>
    public const long MaximumAmount = int.MaxValue;

    private const int RoundsPlayedGroupId = 1000004;
    private const int PlayerLevelGroupId = 1000005;

    private readonly ExperienceLevels _levels;

    /// <summary>Builds the level groups.</summary>
    /// <param name="levels">The player level curve.</param>
    /// <param name="experienceItemAssetId">Asset id of the experience item, by which the client finds the player level group.</param>
    public LevelTracks(ExperienceLevels levels, long experienceItemAssetId)
    {
        ArgumentNullException.ThrowIfNull(levels);
        _levels = levels;
        ExperienceItemAssetId = experienceItemAssetId;
        Groups =
        [
            Group(RoundsPlayedGroupId, "Local progression 1", SyncedLevelTrackingItems.RoundsPlayed, [new LevelDefinition(1, RoundsPlayedGroupId, 0, 0, new UnknownReward())]),
            Group(PlayerLevelGroupId, "Player level", experienceItemAssetId,
            [
                .. levels.Totals.Select((total, index) =>
                    new LevelDefinition(index + 1, PlayerLevelGroupId, total, index == 0 ? total : total - levels.Totals[index - 1], new UnknownReward())),
            ]),
        ];
    }

    /// <summary>Asset id of the item whose owned amount is a player's total experience.</summary>
    public long ExperienceItemAssetId { get; }

    /// <summary>The level groups, in serving order.</summary>
    public IReadOnlyList<LevelGroup> Groups { get; }

    /// <summary>The state of every level group for a player with <paramref name="experience"/> in total.</summary>
    public IReadOnlyList<LevelState> States(long experience) =>
    [
        new(RoundsPlayedGroupId, 1, 0, []),
        new(PlayerLevelGroupId, _levels.At(experience), experience, []),
    ];

    /// <summary>The player level <paramref name="experience"/> in total reaches, and the total the next one needs (null at the last level).</summary>
    public (int Level, long? NextTotal) PlayerLevel(long experience)
    {
        int level = _levels.At(experience);
        return (level, level < _levels.Totals.Length ? _levels.Totals[level] : null);
    }

    private static LevelGroup Group(int id, string name, long trackingItem, IReadOnlyList<LevelDefinition> levels) =>
        new(id, name, trackingItem, trackingItem, new UnknownTrackingPlayerStat(), levels);
}
