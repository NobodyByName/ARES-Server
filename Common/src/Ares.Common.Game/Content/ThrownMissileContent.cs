using System.Text.Json.Serialization;
using Ares.Common.Game.Players;

namespace Ares.Common.Game.Content;

/// <summary><c>thrown-missiles.json</c> (see <see cref="ThrownMissileRules"/>).</summary>
internal sealed record ThrownMissileDocument(
    [property: JsonPropertyName("lifetimeSeconds")] double LifetimeSeconds,
    [property: JsonPropertyName("seekerAimsAfterSeconds")] double SeekerAimsAfterSeconds);

/// <summary>Turns <c>thrown-missiles.json</c> into the rules of the missiles throwables send.</summary>
internal static class ThrownMissileContent
{
    /// <summary>Checks the file: a missile lives for a while, and no wait is negative.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The rules.</returns>
    public static ThrownMissileRules Rules(ThrownMissileDocument document, Func<string, AresContentException> invalid)
    {
        if (document.LifetimeSeconds is not (> 0 and <= 300))
        {
            throw invalid("lifetimeSeconds must be more than 0 and at most 300");
        }

        return document.SeekerAimsAfterSeconds is >= 0 and <= 300
            ? new ThrownMissileRules(document.LifetimeSeconds, document.SeekerAimsAfterSeconds)
            : throw invalid("seekerAimsAfterSeconds must be from 0 to 300");
    }
}
