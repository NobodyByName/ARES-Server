using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>The <c>shotgun</c> of an ARC's file (see <see cref="ArcShotgunProfile"/>).</summary>
internal sealed record ArcShotgunDocument(
    [property: JsonPropertyName("maxDistance")] double MaxDistance,
    [property: JsonPropertyName("sensedSeconds")] double SensedSeconds);

/// <summary>Turns the <c>shotgun</c> of an ARC's file into its profile.</summary>
internal static class ArcShotgunContent
{
    /// <summary>Checks when an ARC fires its shotgun.</summary>
    /// <param name="name">The ARC's name.</param>
    /// <param name="row">Its shotgun block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcShotgunProfile Profile(string name, ArcShotgunDocument row, Func<string, AresContentException> invalid) =>
        row.MaxDistance > 0 && double.IsFinite(row.MaxDistance) && row.SensedSeconds >= 0 && double.IsFinite(row.SensedSeconds)
            ? new ArcShotgunProfile(row.MaxDistance, row.SensedSeconds)
            : throw invalid($"{name} shotgun: maxDistance must be positive and sensedSeconds zero or more");
}
