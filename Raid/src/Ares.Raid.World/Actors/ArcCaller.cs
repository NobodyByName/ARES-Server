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

    /// <summary>Its last call went out and it leaves.</summary>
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
    double SensedAt, Func<bool> UnderOpenSky);

/// <summary>
/// The scanner, the alert and the call of an ARC that calls others in (<see cref="ArcReinforcementProfile"/>), timed by the
/// raid clock and updated once per distinct time. The scanner runs from the first update on and shows the ARC's alertness.
/// While the ARC fights a player its alert repeats; once enough alerts went out and the target is in reach under open sky,
/// it holds still for a while and calls. Losing its target or the part the call needs cuts the call short, and so does its
/// death; a call that was cut short may be tried again. After its last call it leaves. What a finished call shows clients
/// is assumed to be what a finished alert shows them. Everything clients are told goes to the ARC's <see cref="ArcFireLog"/>.
/// </summary>
public sealed class ArcCaller
{
    private readonly ArcSignalLog _log;
    private readonly ArcSignal _alert;
    private readonly ArcSignal _call;
    private readonly Random _random;
    private double _lastUpdate = double.NegativeInfinity;
    private double _heldSince;
    private double _nextAlertAt = double.NegativeInfinity;
    private ulong _heldFor;
    private CapabilityStatePath? _scanning;
    private int _alerts;
    private int _calls;

    /// <summary>The caller of one ARC.</summary>
    /// <param name="profile">How it alerts and calls.</param>
    /// <param name="log">The ARC's fire log, which it appends to.</param>
    /// <param name="seed">Seed of its waits.</param>
    public ArcCaller(ArcReinforcementProfile profile, ArcFireLog log, int seed)
    {
        Profile = profile ?? throw new ArgumentNullException(nameof(profile));
        ArgumentNullException.ThrowIfNull(log);
        _log = new ArcSignalLog(log);
        _alert = new ArcSignal(SnitchSignals.AlertCapabilityId, profile.Alert.WindUpSeconds, profile.Alert.WindDownSeconds, _log);
        _call = new ArcSignal(SnitchSignals.CallCapabilityId, profile.Call.WindUpSeconds, profile.Call.WindDownSeconds, _log);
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
        if (Phase == ArcCallerPhase.Leaving)
        {
            // Its last call winds down while it already leaves.
            _call.Advance(now);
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
            ArcCallerPhase.Holding => Hold(now, situation),
            ArcCallerPhase.Calling => Call(now, situation),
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
            _log.Add(now, _log.Event(CapabilityEventType.Start, SnitchScanner.CapabilityId, 0, default));
        }

        _scanning = wanted;
        _log.Add(now, _log.State(SnitchScanner.CapabilityId, wanted));
    }

    // Fighting a target it can place, it calls as soon as it may, and alerts until then.
    private ArcCallerOutcome Watch(double now, ArcCallerSituation situation)
    {
        if (!Fights(situation) || situation.TargetLocation is not { } location || !_alert.Resting)
        {
            return ArcCallerOutcome.None;
        }

        if (MayCall(now, situation))
        {
            (Phase, _heldSince, _heldFor) = (ArcCallerPhase.Holding, now, situation.Target);
        }
        else if (situation.CanAlert && now >= _nextAlertAt)
        {
            ArcAlertSignalProfile alert = Profile.Alert;
            _nextAlertAt = now + alert.MinRepeatSeconds + (_random.NextDouble() * (alert.MaxRepeatSeconds - alert.MinRepeatSeconds));
            _alert.Start(now, situation.Target, location);
        }

        return ArcCallerOutcome.None;
    }

    private ArcCallerOutcome Hold(double now, ArcCallerSituation situation)
    {
        if (!CanGoOn(situation) || situation.TargetLocation is not { } location)
        {
            Phase = ArcCallerPhase.Watching;
        }
        else if (now - _heldSince >= Profile.Call.HoldSeconds)
        {
            Phase = ArcCallerPhase.Calling;
            _call.Start(now, situation.Target, location);
        }

        return ArcCallerOutcome.None;
    }

    private ArcCallerOutcome Call(double now, ArcCallerSituation situation)
    {
        if (_call.Pending && !CanGoOn(situation))
        {
            _call.Cut(now);
            Phase = ArcCallerPhase.Watching;
            return ArcCallerOutcome.Interrupted;
        }

        if (_call.Advance(now))
        {
            _calls++;
            Phase = _calls >= Profile.Call.CallsPerArc ? ArcCallerPhase.Leaving : ArcCallerPhase.Calling;
            return ArcCallerOutcome.Called;
        }

        if (_call.Resting)
        {
            Phase = ArcCallerPhase.Watching;
        }

        return ArcCallerOutcome.None;
    }

    // Its death stops its signals at once: a call that has not gone out never does.
    private ArcCallerOutcome Halt(double now)
    {
        bool cut = _call.Pending;
        _alert.Cut(now);
        _call.Cut(now);
        Phase = ArcCallerPhase.Watching;
        return cut ? ArcCallerOutcome.Interrupted : ArcCallerOutcome.None;
    }

    private bool MayCall(double now, ArcCallerSituation situation)
    {
        ArcCallProfile call = Profile.Call;
        return _calls < call.CallsPerArc && situation.CanCall && (_alerts >= Profile.Alert.AlertsBeforeCall || !situation.CanAlert)
            && situation.TargetDistance <= call.MaxTargetDistance && now - situation.SensedAt <= call.SensedSeconds && (!call.NeedsOpenSky || situation.UnderOpenSky());
    }

    // Whether it still fights the target it stopped for, with the part its call needs.
    private bool CanGoOn(ArcCallerSituation situation) => situation.CanCall && Fights(situation) && situation.Target == _heldFor;

    private static bool Fights(ArcCallerSituation situation) => situation.Alertness >= ArcAiState.Combat && situation.Target != 0;
}
