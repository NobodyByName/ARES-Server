using System.Text.Json.Serialization;
using Ares.Common.Game.Raids;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary><c>hidden-bunker.json</c> (see <see cref="HiddenBunkerRules"/>).</summary>
internal sealed record HiddenBunkerDocument(
    [property: JsonPropertyName("waves")] BunkerWavesDocument Waves,
    [property: JsonPropertyName("downloadNoise")] bool DownloadNoise);

/// <summary>How the ARCs that come for whoever uses a device of the Hidden Bunker arrive.</summary>
internal sealed record BunkerWavesDocument(
    [property: JsonPropertyName("enabled")] bool Enabled,
    [property: JsonPropertyName("delaySeconds")] ArcSecondsDocument DelaySeconds,
    [property: JsonPropertyName("spacing")] double Spacing,
    [property: JsonPropertyName("height")] double Height,
    [property: JsonPropertyName("awareness")] double Awareness,
    [property: JsonPropertyName("roamRadius")] double RoamRadius);

/// <summary>Turns <c>hidden-bunker.json</c> into the raid's rules, refusing values out of range.</summary>
internal static class HiddenBunkerContent
{
    /// <summary>Checks the file.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The rules.</returns>
    public static HiddenBunkerRules Rules(HiddenBunkerDocument document, Func<string, AresContentException> invalid)
    {
        if (document is not { Waves: { DelaySeconds: { } delay } waves })
        {
            throw invalid("needs waves with delaySeconds");
        }

        if (!ZeroOrMore(delay.Min) || !double.IsFinite(delay.Max) || delay.Max < delay.Min)
        {
            throw invalid("waves.delaySeconds must be zero or more, with max at least min");
        }

        if (!Positive(waves.Spacing) || !ZeroOrMore(waves.Height) || !Positive(waves.RoamRadius))
        {
            throw invalid("waves.spacing and waves.roamRadius must be positive, waves.height zero or more");
        }

        return waves.Awareness is >= 0 and <= ArcAiState.FullAwareness
            ? new HiddenBunkerRules(waves.Enabled, delay.Min, delay.Max, waves.Spacing, waves.Height, waves.Awareness, waves.RoamRadius, document.DownloadNoise)
            : throw invalid($"waves.awareness must be from 0 to {ArcAiState.FullAwareness}");
    }

    private static bool Positive(double value) => value > 0 && double.IsFinite(value);

    private static bool ZeroOrMore(double value) => value >= 0 && double.IsFinite(value);
}
