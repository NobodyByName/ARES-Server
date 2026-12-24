using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>How an unarmed ARC scans, alerts and calls others in (see <see cref="ArcReinforcementProfile"/>).</summary>
internal sealed record ArcReinforcementDocument(
    [property: JsonPropertyName("roamRadius")] double RoamRadius,
    [property: JsonPropertyName("scan")] ArcScanDocument Scan,
    [property: JsonPropertyName("alert")] ArcAlertSignalDocument Alert,
    [property: JsonPropertyName("leave")] ArcLeaveDocument Leave,
    [property: JsonPropertyName("call")] ArcCallDocument? Call = null,
    [property: JsonPropertyName("arrival")] ArcArrivalDocument? Arrival = null);

/// <summary>How a scanner sweeps the ground (see <see cref="ArcScanProfile"/>).</summary>
internal sealed record ArcScanDocument(
    [property: JsonPropertyName("coneAngle")] double ConeAngle,
    [property: JsonPropertyName("degreesPerSecond")] double DegreesPerSecond,
    [property: JsonPropertyName("circles")] int Circles,
    [property: JsonPropertyName("circleSize")] double CircleSize,
    [property: JsonPropertyName("response")] double Response,
    [property: JsonPropertyName("stampPerSecond")] double StampPerSecond);

/// <summary>A range of seconds.</summary>
internal sealed record ArcSecondsDocument(
    [property: JsonPropertyName("min")] double Min,
    [property: JsonPropertyName("max")] double Max);

/// <summary>How an ARC alerts the ARCs around its target (see <see cref="ArcAlertSignalProfile"/>).</summary>
internal sealed record ArcAlertSignalDocument(
    [property: JsonPropertyName("windUpSeconds")] double WindUpSeconds,
    [property: JsonPropertyName("windDownSeconds")] double WindDownSeconds,
    [property: JsonPropertyName("repeatSeconds")] ArcSecondsDocument RepeatSeconds,
    [property: JsonPropertyName("range")] double Range,
    [property: JsonPropertyName("awareness")] double Awareness,
    [property: JsonPropertyName("alertsBeforeCall")] int AlertsBeforeCall = 0,
    [property: JsonPropertyName("maxTargetDistance")] double? MaxTargetDistance = null,
    [property: JsonPropertyName("needsSight")] bool NeedsSight = false);

/// <summary>When and how an ARC calls others in (see <see cref="ArcCallProfile"/>).</summary>
internal sealed record ArcCallDocument(
    [property: JsonPropertyName("callsPerArc")] int CallsPerArc,
    [property: JsonPropertyName("maxTargetDistance")] double MaxTargetDistance,
    [property: JsonPropertyName("sensedSeconds")] double SensedSeconds,
    [property: JsonPropertyName("needsOpenSky")] bool NeedsOpenSky,
    [property: JsonPropertyName("holdSeconds")] double HoldSeconds,
    [property: JsonPropertyName("windUpSeconds")] double WindUpSeconds,
    [property: JsonPropertyName("windDownSeconds")] double WindDownSeconds);

/// <summary>How called ARCs arrive (see <see cref="ArcArrivalProfile"/>).</summary>
internal sealed record ArcArrivalDocument(
    [property: JsonPropertyName("delaySeconds")] ArcSecondsDocument DelaySeconds,
    [property: JsonPropertyName("spacing")] double Spacing,
    [property: JsonPropertyName("height")] double Height,
    [property: JsonPropertyName("awareness")] double Awareness,
    [property: JsonPropertyName("groups")] IReadOnlyList<ArcCalledGroupDocument> Groups);

/// <summary>A group a call can bring (see <see cref="ArcCalledGroup"/>): how many of each ARC, by the ARC's name.</summary>
internal sealed record ArcCalledGroupDocument(
    [property: JsonPropertyName("weight")] double Weight,
    [property: JsonPropertyName("arcs")] IReadOnlyDictionary<string, int> Arcs);

/// <summary>How an ARC leaves (see <see cref="ArcLeaveProfile"/>).</summary>
internal sealed record ArcLeaveDocument(
    [property: JsonPropertyName("hoverSpeed")] string HoverSpeed,
    [property: JsonPropertyName("height")] double Height,
    [property: JsonPropertyName("maxSeconds")] double MaxSeconds,
    [property: JsonPropertyName("groupThreat")] int? GroupThreat = null);

/// <summary>When an ARC calls which others to its side while it fights (see <see cref="ArcBackupProfile"/>).</summary>
internal sealed record ArcBackupDocument(
    [property: JsonPropertyName("firstSeconds")] double FirstSeconds,
    [property: JsonPropertyName("enoughDestroyed")] int EnoughDestroyed,
    [property: JsonPropertyName("againSeconds")] double AgainSeconds,
    [property: JsonPropertyName("windUpSeconds")] double WindUpSeconds,
    [property: JsonPropertyName("windDownSeconds")] double WindDownSeconds,
    [property: JsonPropertyName("roamRadius")] double RoamRadius,
    [property: JsonPropertyName("arrival")] ArcArrivalDocument Arrival);

/// <summary>Turns the <c>reinforcement</c> and the <c>backup</c> of an ARC's file into its profiles.</summary>
internal static class ArcReinforcementContent
{
    // Most ARCs one group holds.
    private const int MaxGroupSize = 32;

    /// <summary>Checks how an ARC scans, alerts and calls others in.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="row">Its reinforcement block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcReinforcementProfile Profile(ArcClass arc, ArcReinforcementDocument row, Func<string, AresContentException> invalid)
    {
        string name = arc.Name;
        ArcScanDocument scan = row.Scan;
        ArcAlertSignalDocument alert = row.Alert;
        if (arc.Signals is not { } signals)
        {
            throw invalid($"{name} has reinforcement, but nothing to scan and alert with");
        }

        if (row.Call is null != row.Arrival is null || row.Call is null != signals.Call is null)
        {
            throw invalid(signals.Call is null ? $"{name} reinforcement: {name} calls no other ARCs in, so it has no call and no arrival" : $"{name} reinforcement: needs call and arrival");
        }

        if (!Positive(row.RoamRadius))
        {
            throw invalid($"{name} reinforcement: roamRadius must be positive");
        }

        if (scan.ConeAngle is not (> 0 and < 80) || !Positive(scan.DegreesPerSecond) || scan.Circles < 1 || !ZeroOrMore(scan.CircleSize) || !Positive(scan.Response)
            || !ZeroOrMore(scan.StampPerSecond))
        {
            throw invalid($"{name} scan: coneAngle must be between 0 and 80, degreesPerSecond, circles and response positive, circleSize and stampPerSecond zero or more");
        }

        if (!Positive(alert.WindUpSeconds) || !Positive(alert.WindDownSeconds) || !Ordered(alert.RepeatSeconds) || !ZeroOrMore(alert.Range) || !IsAwareness(alert.Awareness)
            || alert.AlertsBeforeCall < 0 || (alert.MaxTargetDistance is { } reach && !Positive(reach)))
        {
            throw invalid($"{name} alert: wind-up, wind-down and maxTargetDistance must be positive, repeatSeconds zero or more with max at least min, range and alertsBeforeCall "
                + $"zero or more, awareness from 0 to {ArcAiState.FullAwareness}");
        }

        int leaveSpeed = ArcContent.SpeedIndex(row.Leave.HoverSpeed);
        return leaveSpeed >= 0 && Positive(row.Leave.Height) && Positive(row.Leave.MaxSeconds) && row.Leave.GroupThreat is null or >= 0
            ? new ArcReinforcementProfile(row.RoamRadius,
                new ArcScanProfile(scan.ConeAngle, scan.DegreesPerSecond, scan.Circles, scan.CircleSize, scan.Response, scan.StampPerSecond),
                new ArcAlertSignalProfile(alert.WindUpSeconds, alert.WindDownSeconds, alert.RepeatSeconds.Min, alert.RepeatSeconds.Max, alert.Range, alert.Awareness, alert.AlertsBeforeCall)
                {
                    MaxTargetDistance = alert.MaxTargetDistance ?? double.PositiveInfinity,
                    NeedsSight = alert.NeedsSight,
                },
                row.Call is { } call ? Call(name, call, invalid) : null,
                row.Arrival is { } arrival ? Arrival(name, arrival, invalid) : null,
                new ArcLeaveProfile(leaveSpeed, row.Leave.Height, row.Leave.MaxSeconds) { GroupThreat = row.Leave.GroupThreat })
            : throw invalid($"{name} leave: hoverSpeed must name a speed ({ArcContent.SpeedNameList}), height and maxSeconds must be positive, groupThreat zero or more");
    }

    /// <summary>Checks when an ARC calls which others to its side.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="row">Its backup block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcBackupProfile Backup(ArcClass arc, ArcBackupDocument row, Func<string, AresContentException> invalid)
    {
        if (arc.Backup is null || row.Arrival is null)
        {
            throw invalid(arc.Backup is null ? $"{arc.Name} has backup, but nothing to call with" : $"{arc.Name} backup: needs arrival");
        }

        ArcArrivalProfile arrival = Arrival(arc.Name, row.Arrival, invalid);
        return ZeroOrMore(row.FirstSeconds) && ZeroOrMore(row.AgainSeconds) && Positive(row.WindUpSeconds) && Positive(row.WindDownSeconds) && Positive(row.RoamRadius)
            && row.EnoughDestroyed >= 1 && arrival.Groups.All(group => row.EnoughDestroyed <= group.Arcs.Count)
                ? new ArcBackupProfile(row.FirstSeconds, row.EnoughDestroyed, row.AgainSeconds, row.WindUpSeconds, row.WindDownSeconds, row.RoamRadius, arrival)
                : throw invalid($"{arc.Name} backup: firstSeconds and againSeconds must be zero or more, wind-up, wind-down and roamRadius positive, and enoughDestroyed from 1 to the size "
                    + "of its smallest group");
    }

    private static ArcCallProfile Call(string name, ArcCallDocument call, Func<string, AresContentException> invalid)
    {
        if (call.CallsPerArc < 0 || !Positive(call.MaxTargetDistance) || !ZeroOrMore(call.SensedSeconds) || !ZeroOrMore(call.HoldSeconds) || !Positive(call.WindUpSeconds)
            || !Positive(call.WindDownSeconds))
        {
            throw invalid($"{name} call: maxTargetDistance, wind-up and wind-down must be positive, callsPerArc, sensedSeconds and holdSeconds zero or more");
        }

        return new ArcCallProfile(call.CallsPerArc, call.MaxTargetDistance, call.SensedSeconds, call.NeedsOpenSky, call.HoldSeconds, call.WindUpSeconds, call.WindDownSeconds);
    }

    private static ArcArrivalProfile Arrival(string name, ArcArrivalDocument arrival, Func<string, AresContentException> invalid)
    {
        if (!Ordered(arrival.DelaySeconds) || !Positive(arrival.Spacing) || !ZeroOrMore(arrival.Height) || !IsAwareness(arrival.Awareness) || arrival.Groups.Count == 0)
        {
            throw invalid($"{name} arrival: delaySeconds must be zero or more with max at least min, spacing positive, height zero or more, awareness from 0 to "
                + $"{ArcAiState.FullAwareness}, and groups at least one");
        }

        return new ArcArrivalProfile(arrival.DelaySeconds.Min, arrival.DelaySeconds.Max, arrival.Spacing, arrival.Height, arrival.Awareness,
            [.. arrival.Groups.Select(group => Group(name, group, invalid))]);
    }

    private static ArcCalledGroup Group(string name, ArcCalledGroupDocument row, Func<string, AresContentException> invalid)
    {
        if (row.Arcs.Keys.FirstOrDefault(arc => Arcs.Find(arc) is null) is { } unknown)
        {
            throw invalid($"{name} arrival: a group names {unknown}, which is no ARC the server spawns");
        }

        return Positive(row.Weight) && row.Arcs.Count > 0 && row.Arcs.Values.All(count => count is > 0 and <= MaxGroupSize) && row.Arcs.Values.Sum() <= MaxGroupSize
            ? new ArcCalledGroup(row.Weight, [.. row.Arcs.SelectMany(arc => Enumerable.Repeat(Arcs.Find(arc.Key)!, arc.Value))])
            : throw invalid($"{name} arrival: a group needs a positive weight and 1 to {MaxGroupSize} ARCs");
    }

    private static bool Positive(double value) => value > 0 && double.IsFinite(value);

    private static bool ZeroOrMore(double value) => value >= 0 && double.IsFinite(value);

    private static bool IsAwareness(double value) => value is >= 0 and <= ArcAiState.FullAwareness;

    private static bool Ordered(ArcSecondsDocument? range) => range is not null && ZeroOrMore(range.Min) && double.IsFinite(range.Max) && range.Max >= range.Min;
}
