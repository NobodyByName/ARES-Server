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
    [property: JsonPropertyName("wheel")] ArcWheelDocument Wheel,
    [property: JsonPropertyName("head")] ArcRollingHeadDocument Head,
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

/// <summary>What makes a rolling ARC move like a wheel (see <see cref="ArcWheelProfile"/>).</summary>
internal sealed record ArcWheelDocument(
    [property: JsonPropertyName("friction")] double Friction,
    [property: JsonPropertyName("driveGain")] double DriveGain,
    [property: JsonPropertyName("effortGain")] double EffortGain,
    [property: JsonPropertyName("slopeAssist")] double SlopeAssist,
    [property: JsonPropertyName("slowAngle")] double SlowAngle,
    [property: JsonPropertyName("spotTurnAngle")] double SpotTurnAngle,
    [property: JsonPropertyName("pushHeight")] double PushHeight,
    [property: JsonPropertyName("balanceSeconds")] double BalanceSeconds,
    [property: JsonPropertyName("balanceRate")] double BalanceRate,
    [property: JsonPropertyName("balanceLag")] double BalanceLag,
    [property: JsonPropertyName("looseLean")] double LooseLean,
    [property: JsonPropertyName("looseSeconds")] double LooseSeconds,
    [property: JsonPropertyName("stopSpring")] double StopSpring,
    [property: JsonPropertyName("stopDamping")] double StopDamping);

/// <summary>How a rolling ARC's head turns (see <see cref="ArcRollingHeadProfile"/>).</summary>
internal sealed record ArcRollingHeadDocument(
    [property: JsonPropertyName("turnRate")] double TurnRate,
    [property: JsonPropertyName("flipAngle")] double FlipAngle,
    [property: JsonPropertyName("flipSpeed")] double FlipSpeed,
    [property: JsonPropertyName("easeSeconds")] double EaseSeconds,
    [property: JsonPropertyName("forwardTip")] double ForwardTip,
    [property: JsonPropertyName("swaySeconds")] double SwaySeconds,
    [property: JsonPropertyName("swayDamping")] double SwayDamping,
    [property: JsonPropertyName("tip")] double Tip,
    [property: JsonPropertyName("tipSeconds")] double TipSeconds);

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
    [property: JsonPropertyName("maxPauseSeconds")] double MaxPauseSeconds,
    [property: JsonPropertyName("openSeconds")] double OpenSeconds = 0);

/// <summary>How a rolling ARC looks for its target (see <see cref="ArcRollingSearchProfile"/>).</summary>
internal sealed record ArcRollingSearchDocument(
    [property: JsonPropertyName("radius")] double Radius,
    [property: JsonPropertyName("lookSeconds")] double LookSeconds,
    [property: JsonPropertyName("turnSeconds")] double TurnSeconds,
    [property: JsonPropertyName("watchesFirst")] bool WatchesFirst = false);

/// <summary>When an ARC blows itself up (see <see cref="ArcSelfDestructProfile"/>).</summary>
internal sealed record ArcSelfDestructDocument(
    [property: JsonPropertyName("triggerDistance")] double TriggerDistance,
    [property: JsonPropertyName("sensedSeconds")] double SensedSeconds,
    [property: JsonPropertyName("windUpExtraSeconds")] double WindUpExtraSeconds,
    [property: JsonPropertyName("carryOnWithoutTarget")] bool CarryOnWithoutTarget,
    [property: JsonPropertyName("leap")] ArcLeapDocument? Leap = null);

/// <summary>How an ARC leaps at its target before it blows itself up (see <see cref="ArcLeapProfile"/>).</summary>
internal sealed record ArcLeapDocument(
    [property: JsonPropertyName("forwardSpeed")] double ForwardSpeed,
    [property: JsonPropertyName("upSpeed")] double UpSpeed,
    [property: JsonPropertyName("startSeconds")] double StartSeconds);

/// <summary>When and how fast an ARC charges at its target (see <see cref="ArcRamProfile"/>).</summary>
internal sealed record ArcRamDocument(
    [property: JsonPropertyName("minDistance")] double MinDistance,
    [property: JsonPropertyName("maxDistance")] double MaxDistance,
    [property: JsonPropertyName("gait")] ArcRollingGaitDocument? Gait = null,
    [property: JsonPropertyName("repeats")] bool Repeats = false,
    [property: JsonPropertyName("restSeconds")] double RestSeconds = 0,
    [property: JsonPropertyName("awayDistance")] double AwayDistance = 0);

/// <summary>Turns the <c>rolling</c>, <c>ram</c> and <c>selfDestruct</c> of an ARC's file into profiles.</summary>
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
            row.Search.Radius, row.Search.TurnSeconds, row.Head.TurnRate, row.Head.FlipSpeed, row.Head.EaseSeconds, row.Head.TipSeconds, .. gaits.SelectMany(gait => new[] { gait.Speed, gait.Acceleration, gait.Braking }),
        ];
        double[] zeroOrMore =
        [
            row.KnockSeconds, row.LinearDamping, row.AngularDamping, row.StepHeight, row.MaxIdleDrop, row.MaxChaseDrop, row.Roam.MinDistance, row.Roam.MinPauseSeconds,
            row.Search.LookSeconds, row.Head.ForwardTip, row.Head.Tip, row.HitMultipliers.VerySmall, row.HitMultipliers.Small, row.HitMultipliers.Medium, row.HitMultipliers.Heavy,
            row.HitMultipliers.VeryHeavy, .. row.SlopeFactors.Select(factor => factor.Factor),
        ];
        if (positive.Any(value => value <= 0 || !double.IsFinite(value)) || zeroOrMore.Any(value => value < 0 || !double.IsFinite(value))
            || row.Bounciness is not (>= 0 and <= 1) || row.MinTurnFactor is not (> 0 and <= 1) || row.MaxSlope is not (> 0 and < 90) || row.Head.FlipAngle is not (>= 90 and <= 180))
        {
            throw invalid($"{name} rolling: speeds, accelerations, radii, mass, turnRate, grip and times must be positive, multipliers, damping, drops, pauses, tips and "
                + "stepHeight zero or more, bounciness from 0 to 1, minTurnFactor above 0 and at most 1, maxSlope between 0 and 90, "
                + "flipAngle from 90 to 180");
        }

        if (row.Head.SwaySeconds is not (>= 0.3 and <= 10) || row.Head.SwayDamping is not (>= 0 and <= 1))
        {
            throw invalid($"{name} head: swaySeconds must be from 0.3 to 10 and swayDamping from 0 to 1");
        }

        ArcWheelDocument wheel = row.Wheel;
        if (new[] { wheel.DriveGain, wheel.BalanceSeconds, wheel.BalanceRate, wheel.BalanceLag, wheel.LooseSeconds, wheel.StopDamping }.Any(value => value <= 0 || !double.IsFinite(value))
            || new[] { wheel.Friction, wheel.EffortGain, wheel.PushHeight, wheel.StopSpring }.Any(value => value < 0 || !double.IsFinite(value))
            || wheel.SlopeAssist is not (>= 0 and <= 1) || wheel.LooseLean is not (>= 0 and <= 30)
            || !(wheel.SlowAngle >= 0 && wheel.SlowAngle < row.Head.FlipAngle) || !(wheel.SpotTurnAngle >= 0 && wheel.SpotTurnAngle <= row.Head.FlipAngle))
        {
            throw invalid($"{name} wheel: driveGain, balanceSeconds, balanceRate, balanceLag, looseSeconds and stopDamping must be positive, friction, effortGain, "
                + "pushHeight and stopSpring zero or more, slopeAssist from 0 to 1, looseLean from 0 to 30, slowAngle below flipAngle and spotTurnAngle at most that");
        }

        if (row.Roam.MinDistance >= row.Roam.Radius || !(row.Roam.MaxPauseSeconds >= row.Roam.MinPauseSeconds) || !double.IsFinite(row.Roam.MaxPauseSeconds))
        {
            throw invalid($"{name} roam: minDistance must be below radius, and maxPauseSeconds at least minPauseSeconds");
        }

        if (!(row.Roam.OpenSeconds >= 0 && row.Roam.OpenSeconds <= row.Roam.MaxPauseSeconds))
        {
            throw invalid($"{name} roam: openSeconds must be zero or more and at most maxPauseSeconds");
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
            new ArcWheelProfile(wheel.Friction, wheel.DriveGain, wheel.EffortGain, wheel.SlopeAssist, wheel.SlowAngle, wheel.SpotTurnAngle, wheel.PushHeight, wheel.BalanceSeconds, wheel.BalanceRate, wheel.BalanceLag,
                wheel.LooseLean, wheel.LooseSeconds, wheel.StopSpring, wheel.StopDamping),
            new ArcRollingHeadProfile(row.Head.TurnRate, row.Head.FlipAngle, row.Head.FlipSpeed, row.Head.EaseSeconds, row.Head.ForwardTip, row.Head.SwaySeconds,
                row.Head.SwayDamping, row.Head.Tip, row.Head.TipSeconds),
            [.. row.SlopeFactors.Select(factor => new ArcSlopeFactor(factor.Degrees, factor.Factor))], Gait(row.Idle), Gait(row.Alert), Gait(row.Chase), row.StopBraking,
            new ArcRoamProfile(row.Roam.Radius, row.Roam.MinDistance, row.Roam.MaxSeconds, row.Roam.MinPauseSeconds, row.Roam.MaxPauseSeconds) { OpenSeconds = row.Roam.OpenSeconds },
            new ArcRollingSearchProfile(row.Search.Radius, row.Search.LookSeconds, row.Search.TurnSeconds) { WatchesFirst = row.Search.WatchesFirst }, row.MaxIdleDrop, row.MaxChaseDrop, row.StuckSeconds,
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
            && row.Leap is null or { ForwardSpeed: >= 0 and < double.PositiveInfinity, UpSpeed: > 0 and < double.PositiveInfinity, StartSeconds: >= 0 and < double.PositiveInfinity }
            ? new ArcSelfDestructProfile(row.TriggerDistance, row.SensedSeconds, row.WindUpExtraSeconds, row.CarryOnWithoutTarget,
                row.Leap is { } leap ? new ArcLeapProfile(leap.ForwardSpeed, leap.UpSpeed, leap.StartSeconds) : null)
            : throw invalid($"{name} selfDestruct: triggerDistance must be positive, sensedSeconds and windUpExtraSeconds zero or more, the leap's "
                + "upSpeed positive, its forwardSpeed and startSeconds zero or more");

    /// <summary>Checks when and how fast an ARC charges.</summary>
    /// <param name="name">The ARC's name.</param>
    /// <param name="row">Its ram block.</param>
    /// <param name="walking">How it walks, for a walking ARC: it charges as fast as it goes after its target.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcRamProfile Ram(string name, ArcRamDocument row, ArcWalkingDocument? walking, Func<string, AresContentException> invalid) =>
        (row.Gait ?? (walking is null ? null : new ArcRollingGaitDocument(walking.ChaseSpeed, walking.Acceleration, walking.Acceleration))) is { } gait
            && row.RestSeconds >= 0 && double.IsFinite(row.RestSeconds) && row.MinDistance >= 0 && row.MaxDistance > row.MinDistance && double.IsFinite(row.MaxDistance) && row.AwayDistance >= 0 && row.AwayDistance <= row.MaxDistance
            && new[] { gait.Speed, gait.Acceleration, gait.Braking }.All(value => value > 0 && double.IsFinite(value))
            ? new ArcRamProfile(row.MinDistance, row.MaxDistance, Gait(gait)) { Repeats = row.Repeats, RestSeconds = row.RestSeconds, AwayDistance = row.AwayDistance }
            : throw invalid($"{name} ram: minDistance and restSeconds must be zero or more, maxDistance above it, awayDistance from zero to maxDistance, and the gait's speed, acceleration and braking positive");

    private static ArcRollingGait Gait(ArcRollingGaitDocument row) => new(row.Speed, row.Acceleration, row.Braking);
}
