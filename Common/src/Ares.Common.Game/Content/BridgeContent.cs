using System.Text.Json.Serialization;
using Ares.Common.Game.Raids;

namespace Ares.Common.Game.Content;

/// <summary><c>bridges.json</c> (see <see cref="BridgeRules"/>).</summary>
internal sealed record BridgeDocument(
    [property: JsonPropertyName("canBeRaised")] bool CanBeRaised,
    [property: JsonPropertyName("leverSeconds")] double LeverSeconds);

/// <summary>Turns <c>bridges.json</c> into the raid's rules, refusing values out of range.</summary>
internal static class BridgeContent
{
    // The shortest and the longest time a lever stays down, in seconds. A client needs a moment to show it go down and up.
    private const int ShortestLever = 1;
    private const int LongestLever = 600;

    /// <summary>Checks the file.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The rules.</returns>
    public static BridgeRules Rules(BridgeDocument document, Func<string, AresContentException> invalid) =>
        document.LeverSeconds is >= ShortestLever and <= LongestLever
            ? new BridgeRules(document.CanBeRaised, document.LeverSeconds)
            : throw invalid($"leverSeconds must be from {ShortestLever} to {LongestLever}");
}
