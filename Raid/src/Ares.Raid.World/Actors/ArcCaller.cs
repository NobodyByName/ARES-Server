using Ares.Common.Game.Enemies;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>What an ARC that calls others in is doing.</summary>
public enum ArcCallerPhase
{
    /// <summary>It scans, and alerts the ARCs around its target while it fights one.</summary>
    Watching,

    /// <summary>It hovers in place, about to call.</summary>
    Holding,

    /// <summary>It calls, from the start of the call to its end.</summary>
    Calling,

    /// <summary>Its last call went out, or its group is gone, and it leaves.</summary>
    Leaving,
}

/// <summary>What an ARC's signals did at an update.</summary>
public enum ArcCallerOutcome
{
    /// <summary>Nothing went out.</summary>
    None,

    /// <summary>Its alert went out to the ARCs around its target.</summary>
    Alerted,

    /// <summary>Its call went out: others come.</summary>
    Called,

    /// <summary>Its call was cut short before it went out.</summary>
    Interrupted,
}

/// <summary>What an ARC's caller knows of the ARC and its target at an update.</summary>
/// <param name="Dead">Whether the ARC is a wreck.</param>
/// <param name="CanAlert">Whether the part its alert needs is unbroken.</param>
/// <param name="CanCall">Whether the part its call needs is unbroken.</param>
/// <param name="Alertness">Its alertness.</param>
/// <param name="Target">Its target's <see cref="ArcAiState.TargetComponentName"/> component, 0 for none.</param>
/// <param name="TargetLocation">Where it knows its target to be, in world centimetres; null when it does not.</param>
/// <param name="TargetDistance">Distance to there, measured level, in centimetres.</param>
/// <param name="SensedAt">Raid clock at which it last sensed its target, in seconds.</param>
/// <param name="UnderOpenSky">Finds out whether nothing is above it.</param>
public readonly record struct ArcCallerSituation(bool Dead, bool CanAlert, bool CanCall, int Alertness, ulong Target, Vector3D? TargetLocation, double TargetDistance,
    double SensedAt, Func<bool> UnderOpenSky)
{
    /// <summary>Straight distance to where it knows its target to be, in centimetres.</summary>
    public double TargetRange { get; init; }

    /// <summary>Whether it sees its target.</summary>
    public bool SeesTarget { get; init; }

    /// <summary>
    /// How dangerous the other ARCs of its group are together (<see cref="ArcThreat"/>), when its way of leaving asks for it;
    /// counted no further than past what it leaves at.
    /// </summary>
    public int GroupThreat { get; init; }

    /// <summary>Whether the ARC that called it to its side is gone.</summary>
    public bool Abandoned { get; init; }
}

/// <summary>
/// The scanner, the alert and the call of an unarmed ARC (<see cref="ArcReinforcementProfile"/>), timed by the raid clock and
/// updated once per distinct time. The scanner runs from the first update on and shows the ARC's alertness. While the ARC
/// fights a player its alert repeats; one that can call does so once enough alerts went out and the target is in reach
/// under open sky: it holds still for a while and calls. Losing its target or the part the call needs cuts the call short,
/// and so does its death; a call that was cut short may be tried again. After its last call it leaves, and one that only
/// accompanies others leaves when it fights without them, or once the ARC that called it is gone. What a finished call shows clients is assumed to be what a
/// finished alert shows them. Everything clients are told goes to the ARC's <see cref="ArcFireLog"/>.
/// </summary>
public sealed class ArcCaller
{
    private readonly ArcSignalLog _log;
    private readonly byte _scanner;
    private readonly ArcSignal _alert;
    private readonly ArcSignal? _call;
    private readonly Random _random;
    private double _lastUpdate = double.NegativeInfinity;
    private double _heldSince;
    private double _nextAlertAt = double.NegativeInfinity;
    private ulong _heldFor;
    private CapabilityStatePath? _scanning;
    private int _alerts;
    private int _calls;

    /// <summary>The caller of one ARC.</summary>
    /// <param name="signals">The capabilities it alerts and calls with.</param>
    /// <param name="profile">How it alerts and calls.</param>
    /// <param name="log">The ARC's fire log, which it appends to.</param>
    /// <param name="seed">Seed of its waits.</param>
    public ArcCaller(ArcSignals signals, ArcReinforcementProfile profile, ArcFireLog log, int seed)
    {
        ArgumentNullException.ThrowIfNull(signals);
        Profile = profile ?? throw new ArgumentNullException(nameof(profile));
        ArgumentNullException.ThrowIfNull(log);
        _log = new ArcSignalLog(log);
        _scanner = signals.ScannerCapabilityId;
        _alert = new ArcSignal(signals.Alert, profile.Alert.WindUpSeconds, profile.Alert.WindDownSeconds, _log);
        _call = signals.Call is { } ability && profile.Call is { } call ? new ArcSignal(ability, call.WindUpSeconds, call.WindDownSeconds, _log) : null;
        _random = new Random(seed);
    }

    /// <summary>How it alerts and calls.</summary>
    public ArcReinforcementProfile Profile { get; }

    /// <summary>What it is doing.</summary>
    public ArcCallerPhase Phase { get; private set; }

    /// <summary>Whether the ARC hovers in place: from before its call to the call's end.</summary>
    public bool HoldsStill => Phase is ArcCallerPhase.Holding or ArcCallerPhase.Calling;

    /// <summary>Moves it on to a time; a time not after the previous update changes nothing.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="situation">The ARC and its target now.</param>
    /// <returns>What went out.</returns>
    public ArcCallerOutcome Update(double now, ArcCallerSituation situation)
    {
        if (!(now > _lastUpdate))
        {
            return ArcCallerOutcome.None;
        }

        _lastUpdate = now;
        if (situation.Dead)
        {
            return Halt(now);
        }

        Scan(now, situation.Alertness);
        if (situation.Abandoned && Phase != ArcCallerPhase.Leaving)
        {
            _alert.Cut(now);
            _call?.Cut(now);
            Phase = ArcCallerPhase.Leaving;
        }

        if (Phase == ArcCallerPhase.Leaving)
        {
            // Its last call winds down while it already leaves.
            _call?.Advance(now);
            return ArcCallerOutcome.None;
        }

        if (_alert.Pending && !situation.CanAlert)
        {
            _alert.Cut(now);
        }

        bool alerted = _alert.Advance(now);
        _alerts += alerted ? 1 : 0;
        ArcCallerOutcome called = Phase switch
        {
            ArcCallerPhase.Holding when _call is not null && Profile.Call is { } profile => Hold(now, situation, _call, profile),
            ArcCallerPhase.Calling when _call is not null && Profile.Call is { } profile => Call(now, situation, _call, profile),
            _ => Watch(now, situation),
        };
        return called == ArcCallerOutcome.None && alerted ? ArcCallerOutcome.Alerted : called;
    }

    // The scanner's start at the first update, then its state whenever the alertness changes.
    private void Scan(double now, int alertness)
    {
        CapabilityStatePath wanted = alertness switch
        {
            >= ArcAiState.Combat => SnitchScanner.Combat,
            ArcAiState.Alert => SnitchScanner.Alert,
            _ => SnitchScanner.Idle,
        };
        if (_scanning == wanted)
        {
            return;
        }

        if (_scanning is null)
        {
            _log.Add(now, _log.Event(CapabilityEventType.Start, _scanner, 0, default));
        }

        _scanning = wanted;
        _log.Add(now, _log.State(_scanner, wanted));
    }

    // Fighting without the ARCs it accompanies, it leaves; fighting a target it can place, it calls as soon as it may, and
    // alerts until then.
    private ArcCallerOutcome Watch(double now, ArcCallerSituation situation)
    {
        if (!Fights(situation) || !_alert.Resting)
        {
            return ArcCallerOutcome.None;
        }

        if (situation.GroupThreat <= Profile.Leave.GroupThreat)
        {
            Phase = ArcCallerPhase.Leaving;
        }
        else if (situation.TargetLocation is { } location)
        {
            Tell(now, situation, location);
        }

        return ArcCallerOutcome.None;
    }

    // Gets ready to call when it may, and else alerts when it is time to.
    private void Tell(double now, ArcCallerSituation situation, Vector3D location)
    {
        ArcAlertSignalProfile alert = Profile.Alert;
        if (MayCall(now, situation))
        {
            (Phase, _heldSince, _heldFor) = (ArcCallerPhase.Holding, now, situation.Target);
        }
        else if (situation.CanAlert && now >= _nextAlertAt && situation.TargetRange <= alert.MaxTargetDistance && (situation.SeesTarget || !alert.NeedsSight))
        {
            _nextAlertAt = now + alert.MinRepeatSeconds + (_random.NextDouble() * (alert.MaxRepeatSeconds - alert.MinRepeatSeconds));
            _alert.Start(now, situation.Target, location);
        }
    }

    private ArcCallerOutcome Hold(double now, ArcCallerSituation situation, ArcSignal call, ArcCallProfile profile)
    {
        if (!CanGoOn(situation) || situation.TargetLocation is not { } location)
        {
            Phase = ArcCallerPhase.Watching;
        }
        else if (now - _heldSince >= profile.HoldSeconds)
        {
            Phase = ArcCallerPhase.Calling;
            call.Start(now, situation.Target, location);
        }

        return ArcCallerOutcome.None;
    }

    private ArcCallerOutcome Call(double now, ArcCallerSituation situation, ArcSignal call, ArcCallProfile profile)
    {
        if (call.Pending && !CanGoOn(situation))
        {
            call.Cut(now);
            Phase = ArcCallerPhase.Watching;
            return ArcCallerOutcome.Interrupted;
        }

        if (call.Advance(now))
        {
            _calls++;
            Phase = _calls >= profile.CallsPerArc ? ArcCallerPhase.Leaving : ArcCallerPhase.Calling;
            return ArcCallerOutcome.Called;
        }

        if (call.Resting)
        {
            Phase = ArcCallerPhase.Watching;
        }

        return ArcCallerOutcome.None;
    }

    // Its death stops its signals at once: a call that has not gone out never does.
    private ArcCallerOutcome Halt(double now)
    {
        bool cut = _call is { Pending: true };
        _alert.Cut(now);
        _call?.Cut(now);
        Phase = ArcCallerPhase.Watching;
        return cut ? ArcCallerOutcome.Interrupted : ArcCallerOutcome.None;
    }

    private bool MayCall(double now, ArcCallerSituation situation) =>
        _call is not null && Profile.Call is { } call && _calls < call.CallsPerArc && situation.CanCall
        && (_alerts >= Profile.Alert.AlertsBeforeCall || !situation.CanAlert) && situation.TargetDistance <= call.MaxTargetDistance
        && now - situation.SensedAt <= call.SensedSeconds && (!call.NeedsOpenSky || situation.UnderOpenSky());

    // Whether it still fights the target it stopped for, with the part its call needs.
    private bool CanGoOn(ArcCallerSituation situation) => situation.CanCall && Fights(situation) && situation.Target == _heldFor;

    private static bool Fights(ArcCallerSituation situation) => situation.Alertness >= ArcAiState.Combat && situation.Target != 0;
}
