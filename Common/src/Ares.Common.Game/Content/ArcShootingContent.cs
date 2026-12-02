using System.Collections.Frozen;
using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>One ARC's shooting in <c>arc-shooting.json</c> (see <see cref="ArcShootingProfile"/>).</summary>
internal sealed record ArcShootingDocument(
    [property: JsonPropertyName("start")] ArcShootingStartDocument Start,
    [property: JsonPropertyName("timing")] ArcShootingTimingDocument Timing,
    [property: JsonPropertyName("interrupt")] ArcShootingInterruptDocument Interrupt,
    [property: JsonPropertyName("aim")] ArcShootingAimDocument Aim,
    [property: JsonPropertyName("target")] ArcShootingTargetDocument Target,
    [property: JsonPropertyName("audience")] ArcShootingAudienceDocument Audience);

/// <summary>When an ARC starts a pattern.</summary>
internal sealed record ArcShootingStartDocument(
    [property: JsonPropertyName("firstDelaySeconds")] ArcShootingRangeDocument FirstDelaySeconds,
    [property: JsonPropertyName("reengageSeconds")] double ReengageSeconds,
    [property: JsonPropertyName("sightRequired")] bool SightRequired,
    [property: JsonPropertyName("maxTiltDegrees")] double MaxTiltDegrees);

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

/// <summary>Turns <c>arc-shooting.json</c> into shooting profiles, one for each ARC the servers spawn.</summary>
internal static class ArcShootingContent
{
    private const double MaxAngle = 180;

    /// <summary>
    /// Checks the profiles: known ARCs, a first delay range whose minimum is at most its maximum, angles up to 180
    /// degrees, and every other number finite and zero or more.
    /// </summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profiles by ARC.</returns>
    public static FrozenDictionary<ArcClass, ArcShootingProfile> Profiles(IReadOnlyDictionary<string, ArcShootingDocument> document, Func<string, AresContentException> invalid)
    {
        Dictionary<ArcClass, ArcShootingProfile> profiles = [];
        foreach ((string name, ArcShootingDocument? entry) in document)
        {
            ArcClass arc = Arcs.Find(name) ?? throw invalid($"names {name}, which is not an ARC the servers spawn");
            ArcShootingDocument row = entry ?? throw invalid($"{name} is null");
            ArcShootingStartDocument start = row.Start ?? throw invalid($"{name} needs start");
            ArcShootingRangeDocument first = start.FirstDelaySeconds ?? throw invalid($"{name} needs start.firstDelaySeconds");
            ArcShootingTimingDocument timing = row.Timing ?? throw invalid($"{name} needs timing");
            ArcShootingInterruptDocument interrupt = row.Interrupt ?? throw invalid($"{name} needs interrupt");
            ArcShootingAimDocument aim = row.Aim ?? throw invalid($"{name} needs aim");
            ArcShootingTargetDocument target = row.Target ?? throw invalid($"{name} needs target");
            ArcShootingAudienceDocument audience = row.Audience ?? throw invalid($"{name} needs audience");
            if (!ZeroOrMore(first.Min, first.Max, start.ReengageSeconds, timing.WindUpExtraSeconds, timing.WindDownExtraSeconds, interrupt.SightLossGraceSeconds, aim.Height,
                    aim.StampPerSecond, target.Radius, target.HalfHeight, audience.BulletEffectRange, audience.ImpactEffectRange)
                || first.Min > first.Max)
            {
                throw invalid($"{name}: start.firstDelaySeconds needs a min of at most its max, and every shooting number must be finite and zero or more");
            }

            if (start.MaxTiltDegrees is not (>= 0 and <= MaxAngle) || aim.SpreadDegrees is not (>= 0 and <= MaxAngle))
            {
                throw invalid($"{name}: start.maxTiltDegrees and aim.spreadDegrees must be from 0 to {MaxAngle}");
            }

            profiles[arc] = new ArcShootingProfile(first.Min, first.Max, start.ReengageSeconds, start.SightRequired, start.MaxTiltDegrees, timing.WindUpExtraSeconds,
                timing.WindDownExtraSeconds, interrupt.OnSightLossInWindUp, interrupt.OnSightLossInBurst, interrupt.SightLossGraceSeconds, aim.Height, aim.SpreadDegrees,
                aim.TrackInBurst, aim.StampPerSecond, target.Radius, target.HalfHeight, audience.BulletEffectRange, audience.ImpactEffectRange);
        }

        return Arcs.All.FirstOrDefault(arc => !profiles.ContainsKey(arc)) is { } unprofiled
            ? throw invalid($"has no profile for {unprofiled.Name}")
            : profiles.ToFrozenDictionary();
    }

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
