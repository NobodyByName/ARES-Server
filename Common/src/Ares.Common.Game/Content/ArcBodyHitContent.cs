using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>The <c>bodyHits</c> of an ARC's file (see <see cref="ArcBodyHitProfile"/>).</summary>
internal sealed record ArcBodyHitDocument([property: JsonPropertyName("touchDistance")] double TouchDistance);

/// <summary>Turns the <c>bodyHits</c> of an ARC's file into its profile.</summary>
internal static class ArcBodyHitContent
{
    /// <summary>Checks when an ARC's body hits a player.</summary>
    /// <param name="name">The ARC's name.</param>
    /// <param name="row">Its block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcBodyHitProfile Profile(string name, ArcBodyHitDocument row, Func<string, AresContentException> invalid) =>
        row.TouchDistance >= 0 && double.IsFinite(row.TouchDistance) ? new ArcBodyHitProfile(row.TouchDistance) : throw invalid($"{name} bodyHits: touchDistance must be zero or more");
}
