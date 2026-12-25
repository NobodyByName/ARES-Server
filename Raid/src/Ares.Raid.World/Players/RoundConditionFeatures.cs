using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// Gameplay-rule flags derived from a round configuration's content query for map conditions whose dedicated world actors
/// are not yet present in the extracted game data.
/// </summary>
/// <param name="UncoveredCaches">Whether the round carries <see cref="RoundConfigurationAssets.CacheThemAllContentTag"/>.</param>
/// <param name="ProspectingProbes">Whether the round carries <see cref="RoundConfigurationAssets.ProbeHeistContentTag"/>.</param>
/// <param name="HuskGraveyard">Whether the round carries <see cref="RoundConfigurationAssets.HuskusPocusContentTag"/>.</param>
/// <param name="Beachcombing">Whether the round carries <see cref="RoundConfigurationAssets.BuriedTreasureContentTag"/>.</param>
public sealed record RoundConditionFeatures(
    bool UncoveredCaches,
    bool ProspectingProbes,
    bool HuskGraveyard,
    bool Beachcombing)
{
    /// <summary>No special map-condition flags enabled.</summary>
    public static RoundConditionFeatures None { get; } = new(false, false, false, false);

    /// <summary>Whether any of the tracked map-condition flags is active.</summary>
    public bool HasAny => UncoveredCaches || ProspectingProbes || HuskGraveyard || Beachcombing;

    /// <summary>Derives the flags for a round configuration.</summary>
    /// <param name="round">The round configuration, or null for a regular raid with no override.</param>
    /// <returns>The active flags.</returns>
    public static RoundConditionFeatures Of(RoundConfiguration? round) =>
        round is null
            ? None
            : new RoundConditionFeatures(
                UncoveredCaches: round.ContentQuery.Matches([RoundConfigurationAssets.CacheThemAllContentTag]),
                ProspectingProbes: round.ContentQuery.Matches([RoundConfigurationAssets.ProbeHeistContentTag]),
                HuskGraveyard: round.ContentQuery.Matches([RoundConfigurationAssets.HuskusPocusContentTag]),
                Beachcombing: round.ContentQuery.Matches([RoundConfigurationAssets.BuriedTreasureContentTag]));
}
