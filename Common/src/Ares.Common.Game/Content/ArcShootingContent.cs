using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>The <c>shooting</c> of an ARC's file (see <see cref="ArcShootingProfile"/>).</summary>
internal sealed record ArcShootingDocument(
    [property: JsonPropertyName("start")] ArcShootingStartDocument Start,
    [property: JsonPropertyName("timing")] ArcShootingTimingDocument Timing,
    [property: JsonPropertyName("interrupt")] ArcShootingInterruptDocument Interrupt,
    [property: JsonPropertyName("aim")] ArcShootingAimDocument Aim,
    [property: JsonPropertyName("target")] ArcShootingTargetDocument Target,
    [property: JsonPropertyName("audience")] ArcShootingAudienceDocument Audience,
    [property: JsonPropertyName("grenades")] ArcGrenadeDocument? Grenades = null,
    [property: JsonPropertyName("missiles")] ArcMissileLaunchDocument? Missiles = null);

/// <summary>When an ARC starts a pattern.</summary>
internal sealed record ArcShootingStartDocument(
    [property: JsonPropertyName("firstDelaySeconds")] ArcShootingRangeDocument FirstDelaySeconds,
    [property: JsonPropertyName("reengageSeconds")] double ReengageSeconds,
    [property: JsonPropertyName("sightRequired")] bool SightRequired,
    [property: JsonPropertyName("maxDistance")] double MaxDistance,
    [property: JsonPropertyName("maxTiltDegrees")] double MaxTiltDegrees,
    [property: JsonPropertyName("minDistance")] double MinDistance = 0,
    [property: JsonPropertyName("holdsPosition")] bool HoldsPosition = false,
    [property: JsonPropertyName("maxFacingDegrees")] double MaxFacingDegrees = ArcShootingProfile.AnyFacingDegrees,
    [property: JsonPropertyName("minPitchDegrees")] double MinPitchDegrees = -ArcShootingProfile.AnyPitchDegrees,
    [property: JsonPropertyName("maxPitchDegrees")] double MaxPitchDegrees = ArcShootingProfile.AnyPitchDegrees);

/// <summary>A range of values.</summary>
internal sealed record ArcShootingRangeDocument(
    [property: JsonPropertyName("min")] double Min,
    [property: JsonPropertyName("max")] double Max);

/// <summary>Time added to the weapon's own wind-up and wind-down.</summary>
internal sealed record ArcShootingTimingDocument(
    [property: JsonPropertyName("windUpExtraSeconds")] double WindUpExtraSeconds,
    [property: JsonPropertyName("windDownExtraSeconds")] double WindDownExtraSeconds);

/// <summary>What cuts a pattern short besides losing the target, the weapon or its life.</summary>
internal sealed record ArcShootingInterruptDocument(
    [property: JsonPropertyName("onSightLossInWindUp")] bool OnSightLossInWindUp,
    [property: JsonPropertyName("onSightLossInBurst")] bool OnSightLossInBurst,
    [property: JsonPropertyName("sightLossGraceSeconds")] double SightLossGraceSeconds);

/// <summary>Where an ARC aims and how its bullets spread.</summary>
internal sealed record ArcShootingAimDocument(
    [property: JsonPropertyName("height")] double Height,
    [property: JsonPropertyName("spreadDegrees")] double SpreadDegrees,
    [property: JsonPropertyName("trackInBurst")] bool TrackInBurst,
    [property: JsonPropertyName("stampPerSecond")] double StampPerSecond);

/// <summary>The capsule a bullet must pass through to count as reaching its target.</summary>
internal sealed record ArcShootingTargetDocument(
    [property: JsonPropertyName("radius")] double Radius,
    [property: JsonPropertyName("halfHeight")] double HalfHeight);

/// <summary>Which clients see an ARC's bullets and impacts.</summary>
internal sealed record ArcShootingAudienceDocument(
    [property: JsonPropertyName("bulletEffectRange")] double BulletEffectRange,
    [property: JsonPropertyName("impactEffectRange")] double ImpactEffectRange);

/// <summary>How an ARC's grenades bounce (see <see cref="ArcGrenadeProfile"/>).</summary>
internal sealed record ArcGrenadeDocument(
    [property: JsonPropertyName("radius")] double Radius,
    [property: JsonPropertyName("bounciness")] double Bounciness,
    [property: JsonPropertyName("friction")] double Friction);

/// <summary>How an ARC's missiles that find their target by themselves leave (see <see cref="ArcMissileLaunchProfile"/>).</summary>
internal sealed record ArcMissileLaunchDocument(
    [property: JsonPropertyName("sockets")] string Sockets,
    [property: JsonPropertyName("speed")] double Speed);

/// <summary>Turns the <c>shooting</c> of an ARC's file into its shooting profile.</summary>
internal static class ArcShootingContent
{
    private const double MaxAngle = 180;
    private const double MaxGrenadeRadius = 100;
    private const double MaxMissileSpeed = 30000;

    /// <summary>
    /// Checks an ARC's shooting: a first delay range and distances whose minimum is at most their maximum, angles up to 180 degrees, and
    /// every other number finite and zero or more.
    /// </summary>
    /// <param name="name">The ARC's name.</param>
    /// <param name="row">Its shooting block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcShootingProfile Profile(string name, ArcShootingDocument row, Func<string, AresContentException> invalid)
    {
        ArcShootingStartDocument start = row.Start ?? throw invalid($"{name} needs start");
        ArcShootingRangeDocument first = start.FirstDelaySeconds ?? throw invalid($"{name} needs start.firstDelaySeconds");
        ArcShootingTimingDocument timing = row.Timing ?? throw invalid($"{name} needs timing");
        ArcShootingInterruptDocument interrupt = row.Interrupt ?? throw invalid($"{name} needs interrupt");
        ArcShootingAimDocument aim = row.Aim ?? throw invalid($"{name} needs aim");
        ArcShootingTargetDocument target = row.Target ?? throw invalid($"{name} needs target");
        ArcShootingAudienceDocument audience = row.Audience ?? throw invalid($"{name} needs audience");
        if (!ZeroOrMore(first.Min, first.Max, start.ReengageSeconds, start.MinDistance, start.MaxDistance, timing.WindUpExtraSeconds, timing.WindDownExtraSeconds,
                interrupt.SightLossGraceSeconds, aim.Height, aim.StampPerSecond, target.Radius, target.HalfHeight, audience.BulletEffectRange, audience.ImpactEffectRange)
            || first.Min > first.Max || start.MinDistance > start.MaxDistance)
        {
            throw invalid($"{name}: start.firstDelaySeconds needs a min of at most its max, start.minDistance at most start.maxDistance, and every shooting number must be finite and zero or more");
        }

        if (start.MaxTiltDegrees is not (>= 0 and <= MaxAngle) || start.MaxFacingDegrees is not (>= 0 and <= MaxAngle) || aim.SpreadDegrees is not (>= 0 and <= MaxAngle))
        {
            throw invalid($"{name}: start.maxTiltDegrees, start.maxFacingDegrees and aim.spreadDegrees must be from 0 to {MaxAngle}");
        }

        if (!(start.MinPitchDegrees >= -ArcShootingProfile.AnyPitchDegrees && start.MinPitchDegrees < start.MaxPitchDegrees
            && start.MaxPitchDegrees <= ArcShootingProfile.AnyPitchDegrees))
        {
            throw invalid($"{name}: start.minPitchDegrees must be below start.maxPitchDegrees, both from -{ArcShootingProfile.AnyPitchDegrees} to {ArcShootingProfile.AnyPitchDegrees}");
        }

        return new ArcShootingProfile(first.Min, first.Max, start.ReengageSeconds, start.SightRequired, start.MaxDistance, start.MaxTiltDegrees, timing.WindUpExtraSeconds,
            timing.WindDownExtraSeconds, interrupt.OnSightLossInWindUp, interrupt.OnSightLossInBurst, interrupt.SightLossGraceSeconds, aim.Height, aim.SpreadDegrees,
            aim.TrackInBurst, aim.StampPerSecond, target.Radius, target.HalfHeight, audience.BulletEffectRange, audience.ImpactEffectRange)
        {
            MinDistance = start.MinDistance,
            HoldsPosition = start.HoldsPosition,
            MaxFacingDegrees = start.MaxFacingDegrees,
            MinPitchDegrees = start.MinPitchDegrees,
            MaxPitchDegrees = start.MaxPitchDegrees,
            Grenades = row.Grenades is { } grenades ? Bouncing(name, grenades, invalid) : null,
            Missiles = row.Missiles is { } missiles ? Leaving(name, missiles, invalid) : null,
        };
    }

    private static ArcGrenadeProfile Bouncing(string name, ArcGrenadeDocument row, Func<string, AresContentException> invalid) =>
        row.Radius is > 0 and <= MaxGrenadeRadius && row.Bounciness is >= 0 and <= 1 && ZeroOrMore(row.Friction)
            ? new ArcGrenadeProfile(row.Radius, row.Bounciness, row.Friction)
            : throw invalid($"{name}: shooting.grenades needs a radius above 0 and up to {MaxGrenadeRadius}, a bounciness from 0 to 1 and a friction of zero or more");

    private static ArcMissileLaunchProfile Leaving(string name, ArcMissileLaunchDocument row, Func<string, AresContentException> invalid) =>
        !string.IsNullOrWhiteSpace(row.Sockets) && row.Speed is > 0 and <= MaxMissileSpeed
            ? new ArcMissileLaunchProfile(row.Sockets, row.Speed)
            : throw invalid($"{name}: shooting.missiles needs the name of its sockets and a speed above 0 and up to {MaxMissileSpeed}");

    private static bool ZeroOrMore(params ReadOnlySpan<double> values)
    {
        foreach (double value in values)
        {
            if (!(value >= 0) || !double.IsFinite(value))
            {
                return false;
            }
        }

        return true;
    }
}
