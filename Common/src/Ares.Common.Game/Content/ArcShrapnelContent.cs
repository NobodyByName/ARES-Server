using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>The <c>shrapnel</c> of an ARC's file (see <see cref="ArcShrapnelProfile"/>).</summary>
internal sealed record ArcShrapnelDocument(
    [property: JsonPropertyName("maxDistance")] double MaxDistance,
    [property: JsonPropertyName("sensedSeconds")] double SensedSeconds,
    [property: JsonPropertyName("target")] ArcTargetBodyDocument Target,
    [property: JsonPropertyName("bulletEffectRange")] double BulletEffectRange,
    [property: JsonPropertyName("impactEffectRange")] double ImpactEffectRange);

/// <summary>The size of a player (see <see cref="ArcTargetBody"/>).</summary>
internal sealed record ArcTargetBodyDocument(
    [property: JsonPropertyName("middleHeight")] double MiddleHeight,
    [property: JsonPropertyName("radius")] double Radius,
    [property: JsonPropertyName("halfHeight")] double HalfHeight);

/// <summary>Turns the <c>shrapnel</c> of an ARC's file into its profile.</summary>
internal static class ArcShrapnelContent
{
    /// <summary>Checks when an ARC throws shrapnel.</summary>
    /// <param name="name">The ARC's name.</param>
    /// <param name="row">Its shrapnel block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcShrapnelProfile Profile(string name, ArcShrapnelDocument row, Func<string, AresContentException> invalid)
    {
        ArcTargetBodyDocument target = row.Target ?? throw invalid($"{name} needs shrapnel.target");
        double[] positive = [row.MaxDistance, target.MiddleHeight, target.Radius, target.HalfHeight];
        double[] zeroOrMore = [row.SensedSeconds, row.BulletEffectRange, row.ImpactEffectRange];
        return positive.All(value => value > 0 && double.IsFinite(value)) && zeroOrMore.All(value => value >= 0 && double.IsFinite(value)) && target.HalfHeight >= target.Radius
            ? new ArcShrapnelProfile(row.MaxDistance, row.SensedSeconds, new ArcTargetBody(target.MiddleHeight, target.Radius, target.HalfHeight), row.BulletEffectRange,
                row.ImpactEffectRange)
            : throw invalid($"{name} shrapnel: maxDistance and the target's sizes must be positive, sensedSeconds and the effect ranges zero or more, and the target's halfHeight at least its radius");
    }
}
