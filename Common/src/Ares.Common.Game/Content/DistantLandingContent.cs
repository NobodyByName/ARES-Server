using System.Text.Json.Serialization;
using Ares.Common.Game.Raids;

namespace Ares.Common.Game.Content;

/// <summary><c>distant-landings.json</c> (see <see cref="DistantLandingRules"/>).</summary>
internal sealed record DistantLandingDocument(
    [property: JsonPropertyName("landings")] DistantLandingTimingDocument Landings,
    [property: JsonPropertyName("skyLights")] SkyLightsDocument SkyLights,
    [property: JsonPropertyName("smokeColumn")] SmokeColumnDocument SmokeColumn,
    [property: JsonPropertyName("raidEnd")] RaidEndDocument RaidEnd);

/// <summary>When whoever is still in the raid dies.</summary>
internal sealed record RaidEndDocument(
    [property: JsonPropertyName("deathDelaySeconds")] double DeathDelaySeconds);

/// <summary>Whether the lights cross the sky, and when they do it again.</summary>
internal sealed record SkyLightsDocument(
    [property: JsonPropertyName("enabled")] bool Enabled,
    [property: JsonPropertyName("secondFlightSeconds")] SecondFlightDocument SecondFlight);

/// <summary>The part of the raid in which the lights cross the sky again, in seconds from its start.</summary>
internal sealed record SecondFlightDocument(
    [property: JsonPropertyName("min")] double Min,
    [property: JsonPropertyName("max")] double Max);

/// <summary>Whether the landings come, and when their trails start.</summary>
internal sealed record DistantLandingTimingDocument(
    [property: JsonPropertyName("enabled")] bool Enabled,
    [property: JsonPropertyName("startEarlySeconds")] double StartEarlySeconds);

/// <summary>Whether the smoke column stands on the horizon, and how much it can lean.</summary>
internal sealed record SmokeColumnDocument(
    [property: JsonPropertyName("enabled")] bool Enabled,
    [property: JsonPropertyName("greatestTiltDegrees")] double GreatestTiltDegrees);

/// <summary>Turns <c>distant-landings.json</c> into the raid's rules, refusing values out of range.</summary>
internal static class DistantLandingContent
{
    // A column leaning further would lie down.
    private const double SteepestTilt = 90;

    /// <summary>
    /// Checks the file: its four sections, a start of zero or more seconds early, a second flight of the lights between two
    /// times in order, a tilt from 0 to 90 degrees and a death delay of zero or more seconds.
    /// </summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The rules.</returns>
    public static DistantLandingRules Rules(DistantLandingDocument document, Func<string, AresContentException> invalid)
    {
        if (document is not { Landings: { } landings, SkyLights: { SecondFlight: { } second } lights, SmokeColumn: { } smoke, RaidEnd: { } end })
        {
            throw invalid("needs landings, skyLights with secondFlightSeconds, smokeColumn and raidEnd");
        }

        if (!(end.DeathDelaySeconds >= 0 && double.IsFinite(end.DeathDelaySeconds)))
        {
            throw invalid("raidEnd.deathDelaySeconds must be finite and zero or more");
        }

        if (!(second.Min >= 0 && second.Max >= second.Min && double.IsFinite(second.Max)))
        {
            throw invalid("skyLights.secondFlightSeconds needs a min of zero or more and a finite max that is not smaller");
        }

        if (!(landings.StartEarlySeconds >= 0 && double.IsFinite(landings.StartEarlySeconds)))
        {
            throw invalid("landings.startEarlySeconds must be finite and zero or more");
        }

        return smoke.GreatestTiltDegrees is >= 0 and <= SteepestTilt
            ? new DistantLandingRules(landings.Enabled, landings.StartEarlySeconds, lights.Enabled, second.Min, second.Max, smoke.Enabled, smoke.GreatestTiltDegrees)
            {
                DeathDelaySeconds = end.DeathDelaySeconds,
            }
            : throw invalid("smokeColumn.greatestTiltDegrees must be from 0 to 90");
    }
}
