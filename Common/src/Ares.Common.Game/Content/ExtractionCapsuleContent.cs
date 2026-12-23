using System.Text.Json.Serialization;
using Ares.Common.Game.Raids;

namespace Ares.Common.Game.Content;

/// <summary><c>extraction-capsules.json</c> (see <see cref="ExtractionCapsuleRules"/>).</summary>
internal sealed record ExtractionCapsuleDocument(
    [property: JsonPropertyName("departure")] CapsuleDepartureDocument Departure,
    [property: JsonPropertyName("podProtection")] bool PodProtection,
    [property: JsonPropertyName("noise")] CapsuleNoiseDocument Noise);

/// <summary>When a capsule leaves; null for a time of the game's own.</summary>
internal sealed record CapsuleDepartureDocument(
    [property: JsonPropertyName("openSeconds")] double? OpenSeconds,
    [property: JsonPropertyName("firstPlayerSeconds")] double? FirstPlayerSeconds,
    [property: JsonPropertyName("graceSeconds")] double? GraceSeconds,
    [property: JsonPropertyName("greatestGraceSeconds")] double? GreatestGraceSeconds);

/// <summary>Whether ARCs hear a capsule, and how long they hear it leave.</summary>
internal sealed record CapsuleNoiseDocument(
    [property: JsonPropertyName("enabled")] bool Enabled,
    [property: JsonPropertyName("departureSeconds")] double DepartureSeconds);

/// <summary>Turns <c>extraction-capsules.json</c> into the raid's rules, refusing values out of range.</summary>
internal static class ExtractionCapsuleContent
{
    /// <summary>Checks the file: its sections, and times of zero or more seconds, of which only the departure's may be null.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The rules.</returns>
    public static ExtractionCapsuleRules Rules(ExtractionCapsuleDocument document, Func<string, AresContentException> invalid)
    {
        if (document is not { Departure: { } departure, Noise: { } noise })
        {
            throw invalid("needs departure and noise");
        }

        return new ExtractionCapsuleRules(document.PodProtection, noise.Enabled, Checked(noise.DepartureSeconds, "noise.departureSeconds") ?? 0)
        {
            OpenSeconds = Checked(departure.OpenSeconds, "departure.openSeconds"),
            FirstPlayerSeconds = Checked(departure.FirstPlayerSeconds, "departure.firstPlayerSeconds"),
            GraceSeconds = Checked(departure.GraceSeconds, "departure.graceSeconds"),
            GreatestGraceSeconds = Checked(departure.GreatestGraceSeconds, "departure.greatestGraceSeconds"),
        };

        double? Checked(double? seconds, string field) => seconds is null || (seconds >= 0 && double.IsFinite(seconds.Value))
            ? seconds
            : throw invalid($"{field} must be finite and zero or more");
    }
}
