using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;
using Ares.Structs.Game.Physics;

namespace Ares.Common.Game.Content;

/// <summary>How a rolling ARC moves (see <see cref="ArcRollingProfile"/>).</summary>
internal sealed record ArcRollingDocument(
    [property: JsonPropertyName("bodyRadius")] double BodyRadius,
    [property: JsonPropertyName("mass")] double Mass,
    [property: JsonPropertyName("hitMultipliers")] ForceClassesDocument HitMultipliers,
    [property: JsonPropertyName("knockSeconds")] double KnockSeconds,
    [property: JsonPropertyName("linearDamping")] double LinearDamping,
    [property: JsonPropertyName("angularDamping")] double AngularDamping,
    [property: JsonPropertyName("bounciness")] double Bounciness,
    [property: JsonPropertyName("maxSlope")] double MaxSlope,
    [property: JsonPropertyName("stepHeight")] double StepHeight,
    [property: JsonPropertyName("turnRate")] double TurnRate,
    [property: JsonPropertyName("grip")] double Grip,
    [property: JsonPropertyName("minTurnFactor")] double MinTurnFactor,
    [property: JsonPropertyName("slopeFactors")] IReadOnlyList<ArcSlopeFactorDocument> SlopeFactors,
    [property: JsonPropertyName("idle")] ArcRollingGaitDocument Idle,
    [property: JsonPropertyName("alert")] ArcRollingGaitDocument Alert,
    [property: JsonPropertyName("chase")] ArcRollingGaitDocument Chase,
    [property: JsonPropertyName("stopBraking")] double StopBraking,
    [property: JsonPropertyName("roam")] ArcRoamDocument Roam,
    [property: JsonPropertyName("search")] ArcRollingSearchDocument Search,
    [property: JsonPropertyName("maxIdleDrop")] double MaxIdleDrop,
    [property: JsonPropertyName("maxChaseDrop")] double MaxChaseDrop,
    [property: JsonPropertyName("stuckSeconds")] double StuckSeconds,
    [property: JsonPropertyName("replanSeconds")] double ReplanSeconds,
    [property: JsonPropertyName("contact")] ArcContactDocument Contact);

/// <summary>A speed of a rolling ARC (see <see cref="ArcRollingGait"/>).</summary>
internal sealed record ArcRollingGaitDocument(
    [property: JsonPropertyName("speed")] double Speed,
    [property: JsonPropertyName("acceleration")] double Acceleration,
    [property: JsonPropertyName("braking")] double Braking);

/// <summary>A share of its speed on a slope (see <see cref="ArcSlopeFactor"/>).</summary>
internal sealed record ArcSlopeFactorDocument(
    [property: JsonPropertyName("degrees")] double Degrees,
    [property: JsonPropertyName("factor")] double Factor);

/// <summary>How a rolling ARC roams (see <see cref="ArcRoamProfile"/>).</summary>
internal sealed record ArcRoamDocument(
    [property: JsonPropertyName("radius")] double Radius,
    [property: JsonPropertyName("minDistance")] double MinDistance,
    [property: JsonPropertyName("maxSeconds")] double MaxSeconds,
    [property: JsonPropertyName("minPauseSeconds")] double MinPauseSeconds,
    [property: JsonPropertyName("maxPauseSeconds")] double MaxPauseSeconds);

/// <summary>How a rolling ARC looks for its target (see <see cref="ArcRollingSearchProfile"/>).</summary>
internal sealed record ArcRollingSearchDocument(
    [property: JsonPropertyName("radius")] double Radius,
    [property: JsonPropertyName("lookSeconds")] double LookSeconds,
    [property: JsonPropertyName("turnSeconds")] double TurnSeconds);

/// <summary>When an ARC blows itself up (see <see cref="ArcSelfDestructProfile"/>).</summary>
internal sealed record ArcSelfDestructDocument(
    [property: JsonPropertyName("triggerDistance")] double TriggerDistance,
    [property: JsonPropertyName("sensedSeconds")] double SensedSeconds,
    [property: JsonPropertyName("windUpExtraSeconds")] double WindUpExtraSeconds,
    [property: JsonPropertyName("carryOnWithoutTarget")] bool CarryOnWithoutTarget);

/// <summary>Turns the <c>rolling</c> and <c>selfDestruct</c> of an ARC's file into profiles.</summary>
internal static class ArcRollingContent
{
    /// <summary>Checks a rolling ARC's movement.</summary>
    /// <param name="name">The ARC's name.</param>
    /// <param name="row">Its rolling block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcRollingProfile Rolling(string name, ArcRollingDocument row, Func<string, AresContentException> invalid)
    {
        ArcRollingGaitDocument[] gaits = [row.Idle, row.Alert, row.Chase];
        double[] positive =
        [
            row.BodyRadius, row.Mass, row.TurnRate, row.Grip, row.StopBraking, row.StuckSeconds, row.ReplanSeconds, row.Roam.Radius, row.Roam.MaxSeconds,
            row.Search.Radius, row.Search.TurnSeconds, .. gaits.SelectMany(gait => new[] { gait.Speed, gait.Acceleration, gait.Braking }),
        ];
        double[] zeroOrMore =
        [
            row.KnockSeconds, row.LinearDamping, row.AngularDamping, row.StepHeight, row.MaxIdleDrop, row.MaxChaseDrop, row.Roam.MinDistance, row.Roam.MinPauseSeconds,
            row.Search.LookSeconds, row.HitMultipliers.VerySmall, row.HitMultipliers.Small, row.HitMultipliers.Medium, row.HitMultipliers.Heavy,
            row.HitMultipliers.VeryHeavy, .. row.SlopeFactors.Select(factor => factor.Factor),
        ];
        if (positive.Any(value => value <= 0 || !double.IsFinite(value)) || zeroOrMore.Any(value => value < 0 || !double.IsFinite(value))
            || row.Bounciness is not (>= 0 and <= 1) || row.MinTurnFactor is not (> 0 and <= 1) || row.MaxSlope is not (> 0 and < 90))
        {
            throw invalid($"{name} rolling: speeds, accelerations, radii, mass, turnRate, grip and times must be positive, multipliers, damping, drops, pauses and "
                + "stepHeight zero or more, bounciness from 0 to 1, minTurnFactor above 0 and at most 1, maxSlope between 0 and 90");
        }

        if (row.Roam.MinDistance >= row.Roam.Radius || !(row.Roam.MaxPauseSeconds >= row.Roam.MinPauseSeconds) || !double.IsFinite(row.Roam.MaxPauseSeconds))
        {
            throw invalid($"{name} roam: minDistance must be below radius, and maxPauseSeconds at least minPauseSeconds");
        }

        if (row.SlopeFactors.Zip(row.SlopeFactors.Skip(1)).Any(pair => !(pair.First.Degrees < pair.Second.Degrees)))
        {
            throw invalid($"{name}: slopeFactors must go from the steepest way down to the steepest way up");
        }

        return new ArcRollingProfile(row.BodyRadius, row.Mass,
            new Dictionary<ForceMagnitude, double>
            {
                [ForceMagnitude.VerySmall] = row.HitMultipliers.VerySmall,
                [ForceMagnitude.Small] = row.HitMultipliers.Small,
                [ForceMagnitude.Medium] = row.HitMultipliers.Medium,
                [ForceMagnitude.Heavy] = row.HitMultipliers.Heavy,
                [ForceMagnitude.VeryHeavy] = row.HitMultipliers.VeryHeavy,
            },
            row.KnockSeconds, row.LinearDamping, row.AngularDamping, row.Bounciness, row.MaxSlope, row.StepHeight, row.TurnRate, row.Grip, row.MinTurnFactor,
            [.. row.SlopeFactors.Select(factor => new ArcSlopeFactor(factor.Degrees, factor.Factor))], Gait(row.Idle), Gait(row.Alert), Gait(row.Chase), row.StopBraking,
            new ArcRoamProfile(row.Roam.Radius, row.Roam.MinDistance, row.Roam.MaxSeconds, row.Roam.MinPauseSeconds, row.Roam.MaxPauseSeconds),
            new ArcRollingSearchProfile(row.Search.Radius, row.Search.LookSeconds, row.Search.TurnSeconds), row.MaxIdleDrop, row.MaxChaseDrop, row.StuckSeconds,
            row.ReplanSeconds, ArcContent.Contact(name, row.Contact, invalid));
    }

    /// <summary>Checks when an ARC blows itself up.</summary>
    /// <param name="name">The ARC's name.</param>
    /// <param name="row">Its self-destruct block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcSelfDestructProfile SelfDestruct(string name, ArcSelfDestructDocument row, Func<string, AresContentException> invalid) =>
        row.TriggerDistance > 0 && double.IsFinite(row.TriggerDistance) && row.SensedSeconds >= 0 && double.IsFinite(row.SensedSeconds)
            && row.WindUpExtraSeconds >= 0 && double.IsFinite(row.WindUpExtraSeconds)
            ? new ArcSelfDestructProfile(row.TriggerDistance, row.SensedSeconds, row.WindUpExtraSeconds, row.CarryOnWithoutTarget)
            : throw invalid($"{name} selfDestruct: triggerDistance must be positive, sensedSeconds and windUpExtraSeconds zero or more");

    private static ArcRollingGait Gait(ArcRollingGaitDocument row) => new(row.Speed, row.Acceleration, row.Braking);
}
