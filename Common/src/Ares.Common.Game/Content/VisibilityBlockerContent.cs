using System.Collections.Frozen;
using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;

namespace Ares.Common.Game.Content;

/// <summary><c>visibility-blockers.json</c> (see <see cref="VisibilityBlockerRadii"/>).</summary>
internal sealed record VisibilityBlockersDocument(
    [property: JsonPropertyName("defaultRadius")] double DefaultRadius,
    [property: JsonPropertyName("radii")] IReadOnlyDictionary<string, double> Radii);

/// <summary>Turns <c>visibility-blockers.json</c> into blocker radii.</summary>
internal static class VisibilityBlockerContent
{
    /// <summary>
    /// Checks the radii: positive and finite, keys not empty or repeated, and naming tags the game data's blockers use when it
    /// has any and every map is loaded.
    /// </summary>
    /// <param name="document">The file.</param>
    /// <param name="data">The game data: the maps' blocker tags.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The radii.</returns>
    public static VisibilityBlockerRadii Radii(VisibilityBlockersDocument document, GameDataSet data, Func<string, AresContentException> invalid)
    {
        if (document.DefaultRadius <= 0 || !double.IsFinite(document.DefaultRadius))
        {
            throw invalid("defaultRadius must be positive");
        }

        HashSet<string> known = new(data.Maps.SelectMany(map => map.VisibilityBlockers.Tags).Select(VisibilityBlockerRadii.KeyOf), StringComparer.OrdinalIgnoreCase);
        Dictionary<string, double> radii = new(StringComparer.OrdinalIgnoreCase);
        foreach ((string key, double radius) in document.Radii)
        {
            if (string.IsNullOrWhiteSpace(key) || !radii.TryAdd(key, radius))
            {
                throw invalid($"radii has an empty or repeated key '{key}'");
            }

            if (radius <= 0 || !double.IsFinite(radius))
            {
                throw invalid($"the radius of {key} must be positive");
            }

            if (known.Count > 0 && data.OtherMaps.IsEmpty && !known.Contains(key))
            {
                throw invalid($"no visibility blocker of the game data is tagged {key}; tags: {string.Join(", ", known.Order(StringComparer.Ordinal))}");
            }
        }

        return new VisibilityBlockerRadii(document.DefaultRadius, radii.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase));
    }
}
