using System.Collections.Frozen;
using System.Text.Json.Serialization;
using Ares.Common.Game.Raids;

namespace Ares.Common.Game.Content;

/// <summary><c>map-conditions.json</c> (see <see cref="MapConditionSchedule"/>).</summary>
internal sealed record MapConditionDocument(
    [property: JsonPropertyName("turnMinutes")] int TurnMinutes,
    [property: JsonPropertyName("maps")] IReadOnlyDictionary<string, MapConditionRotationsDocument> Maps);

/// <summary>One of the <c>maps</c> of <c>map-conditions.json</c> (see <see cref="MapConditionRotations"/>).</summary>
internal sealed record MapConditionRotationsDocument(
    [property: JsonPropertyName("regular")] IReadOnlyList<string?> Regular,
    [property: JsonPropertyName("optional")] IReadOnlyList<string?> Optional);

/// <summary>Turns <c>map-conditions.json</c> into the schedule, refusing values out of range.</summary>
internal static class MapConditionContent
{
    private const int LongestTurnMinutes = 7 * 24 * 60;

    /// <summary>Checks the file: a turn from a minute to a week, and no blank condition name. The names are checked against the game data later.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The schedule.</returns>
    public static MapConditionSchedule Schedule(MapConditionDocument document, Func<string, AresContentException> invalid)
    {
        if (document.TurnMinutes is < 1 or > LongestTurnMinutes)
        {
            throw invalid($"turnMinutes must be from 1 to {LongestTurnMinutes}");
        }

        foreach ((string map, MapConditionRotationsDocument? rotations) in document.Maps)
        {
            if (rotations is null || rotations.Regular.Concat(rotations.Optional).Any(name => name is not null && string.IsNullOrWhiteSpace(name)))
            {
                throw invalid($"{map}: needs a regular and an optional list of condition names, with null for a turn without a condition");
            }
        }

        return new MapConditionSchedule(TimeSpan.FromMinutes(document.TurnMinutes),
            document.Maps.ToFrozenDictionary(pair => pair.Key, pair => new MapConditionRotations(pair.Value.Regular, pair.Value.Optional), StringComparer.Ordinal));
    }
}
