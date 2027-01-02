using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>The <c>hazards</c> of an ARC's file (see <see cref="ArcHazardProfile"/>).</summary>
internal sealed record ArcHazardDocument(
    [property: JsonPropertyName("strike")] ArcStrikeDocument Strike,
    [property: JsonPropertyName("alert")] ArcHazardAlertDocument Alert,
    [property: JsonPropertyName("bulletEffectRange")] double BulletEffectRange,
    [property: JsonPropertyName("impactEffectRange")] double ImpactEffectRange);

/// <summary>When an ARC sends its lightning trails (see <see cref="ArcStrikeProfile"/>).</summary>
internal sealed record ArcStrikeDocument(
    [property: JsonPropertyName("sensedSeconds")] double SensedSeconds,
    [property: JsonPropertyName("podRadius")] double PodRadius,
    [property: JsonPropertyName("seekerRadius")] double SeekerRadius,
    [property: JsonPropertyName("avoidDistance")] double AvoidDistance,
    [property: JsonPropertyName("reachedDistance")] double ReachedDistance,
    [property: JsonPropertyName("stopDistance")] double StopDistance,
    [property: JsonPropertyName("targetHeight")] double TargetHeight);

/// <summary>When an ARC tells others whom it knows of (see <see cref="ArcHazardAlertProfile"/>).</summary>
internal sealed record ArcHazardAlertDocument(
    [property: JsonPropertyName("againSeconds")] double AgainSeconds,
    [property: JsonPropertyName("awareness")] double Awareness);

/// <summary>Turns the <c>hazards</c> of an ARC's file into its profile.</summary>
internal static class ArcHazardContent
{
    /// <summary>Checks the block: the radii and how far a seeker looks positive, everything else zero or more.</summary>
    /// <param name="name">The ARC's name.</param>
    /// <param name="row">Its hazards block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcHazardProfile Profile(string name, ArcHazardDocument row, Func<string, AresContentException> invalid)
    {
        if (row is not { Strike: { } strike, Alert: { } alert })
        {
            throw invalid($"{name} hazards needs strike and alert");
        }

        double[] positive = [strike.PodRadius, strike.SeekerRadius, strike.AvoidDistance];
        double[] zeroOrMore =
        [
            strike.SensedSeconds, strike.ReachedDistance, strike.StopDistance, strike.TargetHeight, alert.AgainSeconds, alert.Awareness, row.BulletEffectRange, row.ImpactEffectRange,
        ];
        return positive.All(value => value > 0 && double.IsFinite(value)) && zeroOrMore.All(value => value >= 0 && double.IsFinite(value))
            ? new ArcHazardProfile(
                new ArcStrikeProfile(strike.SensedSeconds, strike.PodRadius, strike.SeekerRadius, strike.AvoidDistance, strike.ReachedDistance, strike.StopDistance, strike.TargetHeight),
                new ArcHazardAlertProfile(alert.AgainSeconds, alert.Awareness), row.BulletEffectRange, row.ImpactEffectRange)
            : throw invalid($"{name} hazards: podRadius, seekerRadius and avoidDistance must be positive, and everything else zero or more");
    }
}
