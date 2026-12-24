using System.Text.Json.Serialization;
using Ares.Common.Game.Raids;

namespace Ares.Common.Game.Content;

/// <summary><c>hidden-bunker.json</c> (see <see cref="HiddenBunkerRules"/>).</summary>
internal sealed record HiddenBunkerDocument(
    [property: JsonPropertyName("waves")] ArcWavesDocument Waves,
    [property: JsonPropertyName("downloadNoise")] bool DownloadNoise);

/// <summary>Turns <c>hidden-bunker.json</c> into the raid's rules, refusing values out of range.</summary>
internal static class HiddenBunkerContent
{
    /// <summary>Checks the file.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The rules.</returns>
    public static HiddenBunkerRules Rules(HiddenBunkerDocument document, Func<string, AresContentException> invalid) =>
        new(ArcWaveContent.Rules(document.Waves, invalid), document.DownloadNoise);
}
