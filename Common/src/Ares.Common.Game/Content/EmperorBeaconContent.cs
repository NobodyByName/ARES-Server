using System.Text.Json.Serialization;
using Ares.Common.Game.Raids;

namespace Ares.Common.Game.Content;

/// <summary><c>emperor-beacons.json</c> (see <see cref="EmperorBeaconRules"/>).</summary>
internal sealed record EmperorBeaconDocument(
    [property: JsonPropertyName("panels")] BeaconPanelsDocument Panels,
    [property: JsonPropertyName("debris")] BeaconDebrisDocument Debris);

/// <summary>The panels the beacons come from.</summary>
internal sealed record BeaconPanelsDocument(
    [property: JsonPropertyName("callSeconds")] double CallSeconds,
    [property: JsonPropertyName("shutWhenEmptied")] bool ShutWhenEmptied);

/// <summary>The debris that comes down before a drop.</summary>
internal sealed record BeaconDebrisDocument(
    [property: JsonPropertyName("fallHeight")] double FallHeight);

/// <summary>Turns <c>emperor-beacons.json</c> into the raid's rules, refusing values out of range.</summary>
internal static class EmperorBeaconContent
{
    // From where debris can come down, in centimetres above its beacon.
    private const int LowestFall = 1000;
    private const int HighestFall = 100000;

    /// <summary>Checks the file.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The rules.</returns>
    public static EmperorBeaconRules Rules(EmperorBeaconDocument document, Func<string, AresContentException> invalid)
    {
        BeaconPanelsDocument panels = document.Panels ?? throw invalid("panels is missing");
        BeaconDebrisDocument debris = document.Debris ?? throw invalid("debris is missing");
        if (panels.CallSeconds < 0 || !double.IsFinite(panels.CallSeconds))
        {
            throw invalid("panels.callSeconds must be zero or more");
        }

        return debris.FallHeight is >= LowestFall and <= HighestFall
            ? new EmperorBeaconRules(panels.CallSeconds, panels.ShutWhenEmptied, debris.FallHeight)
            : throw invalid($"debris.fallHeight must be from {LowestFall} to {HighestFall}");
    }
}
