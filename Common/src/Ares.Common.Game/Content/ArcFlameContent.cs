using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>The <c>flame</c> of an ARC's file (see <see cref="ArcFlameProfile"/>).</summary>
internal sealed record ArcFlameDocument(
    [property: JsonPropertyName("start")] ArcFlameStartDocument Start,
    [property: JsonPropertyName("timing")] ArcFlameTimingDocument Timing,
    [property: JsonPropertyName("aim")] ArcFlameAimDocument Aim,
    [property: JsonPropertyName("target")] ArcShootingTargetDocument Target,
    [property: JsonPropertyName("burn")] ArcFlameBurnDocument Burn,
    [property: JsonPropertyName("groundFire")] ArcGroundFireDocument? GroundFire = null);

/// <summary>When an ARC starts a pattern of flames.</summary>
internal sealed record ArcFlameStartDocument(
    [property: JsonPropertyName("firstDelaySeconds")] ArcShootingRangeDocument FirstDelaySeconds,
    [property: JsonPropertyName("reengageSeconds")] ArcShootingRangeDocument ReengageSeconds,
    [property: JsonPropertyName("sightRequired")] bool SightRequired,
    [property: JsonPropertyName("maxDistance")] double MaxDistance,
    [property: JsonPropertyName("maxTiltDegrees")] double MaxTiltDegrees);

/// <summary>Time added to the flamethrower's own wind-up and wind-down, until a flame can touch anyone, and out of sight that cuts a pattern short.</summary>
internal sealed record ArcFlameTimingDocument(
    [property: JsonPropertyName("windUpExtraSeconds")] double WindUpExtraSeconds,
    [property: JsonPropertyName("windDownExtraSeconds")] double WindDownExtraSeconds,
    [property: JsonPropertyName("hitDelaySeconds")] double HitDelaySeconds,
    [property: JsonPropertyName("sightLossSeconds")] double? SightLossSeconds = null);

/// <summary>Where an ARC aims its flame and how fast the flame follows.</summary>
internal sealed record ArcFlameAimDocument(
    [property: JsonPropertyName("height")] double Height,
    [property: JsonPropertyName("turnRate")] double TurnRate,
    [property: JsonPropertyName("stampPerSecond")] double StampPerSecond);

/// <summary>What a flame's burn does besides its effect's own damage.</summary>
internal sealed record ArcFlameBurnDocument(
    [property: JsonPropertyName("shieldBypass")] double ShieldBypass);

/// <summary>How the fire of a dead ARC spreads (see <see cref="ArcGroundFireProfile"/>).</summary>
internal sealed record ArcGroundFireDocument(
    [property: JsonPropertyName("ballRadius")] double BallRadius,
    [property: JsonPropertyName("pitchDegrees")] ArcShootingRangeDocument PitchDegrees,
    [property: JsonPropertyName("bounciness")] double Bounciness);

/// <summary>Turns the <c>flame</c> of an ARC's file into its flame profile.</summary>
internal static class ArcFlameContent
{
    private const double MaxAngle = 180;
    private const double StraightUp = 90;

    /// <summary>
    /// Checks an ARC's flame: ranges whose minimum is at most their maximum, a tilt up to 180 degrees, and every number
    /// finite and zero or more.
    /// </summary>
    /// <param name="name">The ARC's name.</param>
    /// <param name="row">Its flame block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcFlameProfile Profile(string name, ArcFlameDocument row, Func<string, AresContentException> invalid)
    {
        ArcFlameStartDocument start = row.Start ?? throw invalid($"{name} needs flame.start");
        ArcShootingRangeDocument first = start.FirstDelaySeconds ?? throw invalid($"{name} needs flame.start.firstDelaySeconds");
        ArcShootingRangeDocument again = start.ReengageSeconds ?? throw invalid($"{name} needs flame.start.reengageSeconds");
        ArcFlameTimingDocument timing = row.Timing ?? throw invalid($"{name} needs flame.timing");
        ArcFlameAimDocument aim = row.Aim ?? throw invalid($"{name} needs flame.aim");
        ArcShootingTargetDocument target = row.Target ?? throw invalid($"{name} needs flame.target");
        ArcFlameBurnDocument burn = row.Burn ?? throw invalid($"{name} needs flame.burn");
        double[] values =
        [
            first.Min, first.Max, again.Min, again.Max, start.MaxDistance, start.MaxTiltDegrees, timing.WindUpExtraSeconds, timing.WindDownExtraSeconds, timing.HitDelaySeconds,
            aim.Height, aim.TurnRate, aim.StampPerSecond, target.Radius, target.HalfHeight, burn.ShieldBypass, timing.SightLossSeconds ?? 0,
        ];
        if (values.Any(value => !(value >= 0) || !double.IsFinite(value)) || first.Min > first.Max || again.Min > again.Max || start.MaxTiltDegrees > MaxAngle)
        {
            throw invalid($"{name}: every flame number must be finite and zero or more, each min at most its max, and start.maxTiltDegrees at most {MaxAngle}");
        }

        return new ArcFlameProfile(first.Min, first.Max, again.Min, again.Max, start.SightRequired, start.MaxDistance, start.MaxTiltDegrees, timing.WindUpExtraSeconds,
            timing.WindDownExtraSeconds, timing.HitDelaySeconds, aim.Height, aim.TurnRate, aim.StampPerSecond, target.Radius, target.HalfHeight, burn.ShieldBypass)
        {
            SightLossSeconds = timing.SightLossSeconds,
            GroundFire = row.GroundFire is { } fire ? GroundFire(name, fire, invalid) : null,
        };
    }

    private static ArcGroundFireProfile GroundFire(string name, ArcGroundFireDocument row, Func<string, AresContentException> invalid)
    {
        ArcShootingRangeDocument pitch = row.PitchDegrees ?? throw invalid($"{name} needs flame.groundFire.pitchDegrees");
        return row.BallRadius > 0 && double.IsFinite(row.BallRadius) && pitch.Min >= 0 && pitch.Min <= pitch.Max && pitch.Max <= StraightUp && row.Bounciness is >= 0 and <= 1
            ? new ArcGroundFireProfile(row.BallRadius, pitch.Min, pitch.Max, row.Bounciness)
            : throw invalid($"{name}: flame.groundFire needs a positive ballRadius, pitchDegrees from 0 to {StraightUp} with min at most max, and a bounciness from 0 to 1");
    }
}
