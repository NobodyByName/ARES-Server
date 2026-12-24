using System.Text.Json.Serialization;
using Ares.Common.Game.Raids;

namespace Ares.Common.Game.Content;

/// <summary><c>landed-extractors.json</c> (see <see cref="LandedExtractorRules"/>).</summary>
internal sealed record LandedExtractorDocument(
    [property: JsonPropertyName("waves")] ArcWavesDocument Waves,
    [property: JsonPropertyName("waveDistance")] double WaveDistance,
    [property: JsonPropertyName("shutdownSeconds")] double ShutdownSeconds);

/// <summary>Turns <c>landed-extractors.json</c> into the raid's rules, refusing values out of range.</summary>
internal static class LandedExtractorContent
{
    /// <summary>Checks the file.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The rules.</returns>
    public static LandedExtractorRules Rules(LandedExtractorDocument document, Func<string, AresContentException> invalid) =>
        ZeroOrMore(document.WaveDistance) && ZeroOrMore(document.ShutdownSeconds)
            ? new LandedExtractorRules(ArcWaveContent.Rules(document.Waves, invalid), document.WaveDistance, document.ShutdownSeconds)
            : throw invalid("waveDistance and shutdownSeconds must be zero or more");

    private static bool ZeroOrMore(double value) => value >= 0 && double.IsFinite(value);
}
