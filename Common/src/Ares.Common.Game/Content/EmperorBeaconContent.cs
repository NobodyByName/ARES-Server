using System.Text.Json.Serialization;
using Ares.Common.Game.Raids;

namespace Ares.Common.Game.Content;

/// <summary><c>emperor-beacons.json</c> (see <see cref="EmperorBeaconRules"/>).</summary>
internal sealed record EmperorBeaconDocument(
    [property: JsonPropertyName("panels")] BeaconPanelsDocument Panels);

/// <summary>The panels the beacons come from.</summary>
internal sealed record BeaconPanelsDocument(
    [property: JsonPropertyName("callSeconds")] double CallSeconds,
    [property: JsonPropertyName("shutWhenEmptied")] bool ShutWhenEmptied);

/// <summary>Turns <c>emperor-beacons.json</c> into the raid's rules, refusing values out of range.</summary>
internal static class EmperorBeaconContent
{
    /// <summary>Checks the file.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The rules.</returns>
    public static EmperorBeaconRules Rules(EmperorBeaconDocument document, Func<string, AresContentException> invalid)
    {
        BeaconPanelsDocument panels = document.Panels ?? throw invalid("panels is missing");
        return panels.CallSeconds >= 0 && double.IsFinite(panels.CallSeconds)
            ? new EmperorBeaconRules(panels.CallSeconds, panels.ShutWhenEmptied)
            : throw invalid("panels.callSeconds must be zero or more");
    }
}
