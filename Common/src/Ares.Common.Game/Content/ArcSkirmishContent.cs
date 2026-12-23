using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>The <c>skirmish</c> of an ARC's crawling block (see <see cref="ArcSkirmishProfile"/>).</summary>
internal sealed record ArcSkirmishDocument(
    [property: JsonPropertyName("minDistance")] double MinDistance,
    [property: JsonPropertyName("maxDistance")] double MaxDistance,
    [property: JsonPropertyName("facingAngle")] double FacingAngle,
    [property: JsonPropertyName("targetHeight")] double TargetHeight,
    [property: JsonPropertyName("patienceSeconds")] double PatienceSeconds,
    [property: JsonPropertyName("moveSeconds")] double MoveSeconds,
    [property: JsonPropertyName("hide")] ArcHideDocument Hide);

/// <summary>Where a crawling ARC hides after it shot (see <see cref="ArcHideProfile"/>).</summary>
internal sealed record ArcHideDocument(
    [property: JsonPropertyName("chance")] double Chance,
    [property: JsonPropertyName("minDistance")] double MinDistance,
    [property: JsonPropertyName("maxDistance")] double MaxDistance,
    [property: JsonPropertyName("minSeconds")] double MinSeconds,
    [property: JsonPropertyName("maxSeconds")] double MaxSeconds);

/// <summary>Turns the <c>skirmish</c> of an ARC's file into its profile.</summary>
internal static class ArcSkirmishContent
{
    /// <summary>Checks how a crawling ARC fights with its gun.</summary>
    /// <param name="name">The ARC's name.</param>
    /// <param name="row">Its skirmish block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcSkirmishProfile Skirmish(string name, ArcSkirmishDocument row, Func<string, AresContentException> invalid)
    {
        ArcHideDocument hide = row.Hide ?? throw invalid($"{name} needs crawling.skirmish.hide");
        bool valid = row.PatienceSeconds > 0 && row.MoveSeconds > 0 && row.TargetHeight >= 0 && row.FacingAngle is > 0 and <= 180
            && Ordered(row.MinDistance, row.MaxDistance) && row.MaxDistance > 0
            && hide.Chance is >= 0 and <= 1 && Ordered(hide.MinDistance, hide.MaxDistance) && hide.MaxDistance > 0 && Ordered(hide.MinSeconds, hide.MaxSeconds);
        return valid
            ? new ArcSkirmishProfile(row.MinDistance, row.MaxDistance, row.FacingAngle, row.TargetHeight, row.PatienceSeconds, row.MoveSeconds,
                new ArcHideProfile(hide.Chance, hide.MinDistance, hide.MaxDistance, hide.MinSeconds, hide.MaxSeconds))
            : throw invalid($"{name} skirmish: patienceSeconds, moveSeconds and the maxDistances must be positive, targetHeight zero or more, facingAngle above 0 and at most 180, "
                + "chance from 0 to 1, and each min zero or more and at most its max");
    }

    private static bool Ordered(double least, double most) => least >= 0 && least <= most && double.IsFinite(most);
}
