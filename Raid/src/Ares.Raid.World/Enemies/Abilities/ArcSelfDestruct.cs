using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>Where an ARC is in blowing itself up.</summary>
public enum ArcSelfDestructPhase
{
    /// <summary>Not running: waiting for a target to start on.</summary>
    Idle,

    /// <summary>Leaping at its target; it starts a moment later (<see cref="ArcLeapProfile.StartSeconds"/>).</summary>
    Leaping,

    /// <summary>Started; it winds up on its next update.</summary>
    Starting,

    /// <summary>Winding up, which is its warning.</summary>
    WindingUp,

    /// <summary>Wound up; it activates once it has waited (<see cref="ArcExplosion.ReadySeconds"/>), on its next update at the earliest.</summary>
    Ready,

    /// <summary>Activated: the timer to the explosion runs.</summary>
    Activated,

    /// <summary>Winding down after it was interrupted.</summary>
    WindingDown,

    /// <summary>It blew up.</summary>
    Exploded,
}

/// <summary>
/// An ARC's self-destruct state machine, timed by the raid clock and updated once per distinct time. Close enough to a
/// target it sensed just now, it leaps at it, if its profile has a leap, and a moment later it starts: the start event,
/// then the wind-up on its next update. Wound up it turns ready, for as long as its explosion waits then, and one state per
/// update follows: the activation, its success and its end. It explodes once the explosion's timer has run since the activation, which <see cref="Update"/>
/// reports a single time; after that it never runs again. The ARC no longer steers from its leap or start on. Its death
/// stops it at once, so an ARC that is shot down while it winds up does not explode.
/// Everything clients are told goes to its <see cref="ArcFireLog"/>, state changes before events. State changes and events
/// share one sequence, assigned in the order the state machine makes them.
/// </summary>
public sealed class ArcSelfDestruct : IArcAbility
{
    /// <summary>Name of the log line of each leap of an ARC, once it is over.</summary>
    public const string LeapEventName = "raid_arc_leap";

    // An update this little before a delay is over counts, so that a delay of whole updates never takes one more.
    private const double TimeTolerance = 0.005;

    private readonly ArcFireLog _log;
    private readonly TurretStates _states;
    private readonly ArcSelfDestructProfile _profile;
    private readonly byte _capability;
    private readonly CapabilityStatePath[] _afterActivation;
    private double _lastUpdate = double.NegativeInfinity;
    private double _phaseAt;
    private int _sent;
    private Vector3D _startLocation;

    /// <summary>A self-destruct for one ARC.</summary>
    /// <param name="explosion">The explosion (game data).</param>
    /// <param name="states">The states of its state machine.</param>
    /// <param name="profile">When the ARC starts it.</param>
    /// <param name="log">The ARC's fire log, which it appends to.</param>
    public ArcSelfDestruct(ArcExplosion explosion, TurretStates states, ArcSelfDestructProfile profile, ArcFireLog log)
    {
        Explosion = explosion ?? throw new ArgumentNullException(nameof(explosion));
        _states = states ?? throw new ArgumentNullException(nameof(states));
        _profile = profile ?? throw new ArgumentNullException(nameof(profile));
        _log = log ?? throw new ArgumentNullException(nameof(log));
        _capability = checked((byte)explosion.CapabilityId);
        _afterActivation = [states.Wait, states.PatternEnd];
    }

    /// <summary>The explosion.</summary>
    public ArcExplosion Explosion { get; }

    /// <summary>The ARC's sequence, which its other abilities share.</summary>
    internal ArcCapabilitySequence Sequence { get; init; } = new();

    /// <summary>What moves an ARC that rolls; only one that does leaps.</summary>
    internal ArcRolling? Rolling { get; init; }

    /// <summary>The leap the ARC is on or wants to take for it, or null.</summary>
    internal ArcLeap? CurrentLeap { get; private set; }

    /// <summary>Where it is in its run.</summary>
    public ArcSelfDestructPhase Phase { get; private set; }

    /// <summary>The target it started on, 0 while idle.</summary>
    public ulong Target { get; private set; }

    /// <summary>Whether the ARC no longer steers, but stops where it is or lands: from the leap to the explosion or an interruption.</summary>
    public bool HoldsStill => Phase == ArcSelfDestructPhase.Leaping || Started;

    /// <summary>Whether the self-destruct has started and neither exploded nor been interrupted.</summary>
    public bool Started => Phase is ArcSelfDestructPhase.Starting or ArcSelfDestructPhase.WindingUp or ArcSelfDestructPhase.Ready or ArcSelfDestructPhase.Activated;

    ArcAbilityKind IArcAbility.Kind => ArcAbilityKind.SelfDestruct;

    bool IArcAbility.Idle => Phase == ArcSelfDestructPhase.Idle;

    bool IArcAbility.HoldsOthers => HoldsStill;

    // Self-destructs that ran out go off together, once every ARC's was moved on.
    void IArcAbility.Update(double now, WorldArc arc, ArcSituation situation, IArcSurroundings world)
    {
        bool waited = Phase == ArcSelfDestructPhase.Idle;
        if (Update(now, situation))
        {
            world.ExplodeLast(arc, Explosion);
        }

        bool leaping = Phase == ArcSelfDestructPhase.Leaping;
        if (waited && leaping && _profile.Leap is not null && Rolling is not null)
        {
            CurrentLeap = new ArcLeap(Rolling.Ball, _profile.Leap);
        }

        // A ball takes off as soon as it can, and its leap is logged once it is over.
        if (CurrentLeap?.Update(now, situation.TargetLocation ?? situation.Location, leaping, situation.Dead) is not { } went)
        {
            return;
        }

        CurrentLeap = null;
        world.Log(LeapEventName, arc, went, now);
    }

    /// <summary>Moves the state machine on to a time; a time not after the previous update changes nothing.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="situation">The ARC and its target now.</param>
    /// <returns>True at the one update at which it explodes.</returns>
    public bool Update(double now, ArcSituation situation)
    {
        if (!(now > _lastUpdate) || Phase == ArcSelfDestructPhase.Exploded)
        {
            return false;
        }

        _lastUpdate = now;
        switch (Phase)
        {
            case ArcSelfDestructPhase.Idle:
                TryStart(now, situation);
                return false;
            case ArcSelfDestructPhase.Leaping:
                Leap(now, situation);
                return false;
        }

        if (situation.Dead)
        {
            Halt(now);
            return false;
        }

        if (!Started || GoesOn(now, situation))
        {
            return Advance(now);
        }

        Interrupt(now);
        return false;
    }

    // The next step of a run nothing stops; true when it explodes.
    private bool Advance(double now)
    {
        switch (Phase)
        {
            case ArcSelfDestructPhase.Starting:
                Enter(now, ArcSelfDestructPhase.WindingUp, _states.Windup);
                return false;
            case ArcSelfDestructPhase.WindingUp:
                if (Passed(now, Explosion.WindUpSeconds + _profile.WindUpExtraSeconds))
                {
                    Enter(now, ArcSelfDestructPhase.Ready, _states.Ready);
                }

                return false;
            case ArcSelfDestructPhase.Ready:
                if (!Passed(now, Explosion.ReadySeconds))
                {
                    return false;
                }

                Enter(now, ArcSelfDestructPhase.Activated, _states.Shot);
                _sent = 0;
                return false;
            case ArcSelfDestructPhase.Activated:
                if (Passed(now, Explosion.TimerSeconds))
                {
                    Phase = ArcSelfDestructPhase.Exploded;
                    return true;
                }

                if (_sent < _afterActivation.Length)
                {
                    States(now, State(_afterActivation[_sent++]));
                }

                return false;
            default:
                if (Passed(now, Explosion.WindDownSeconds))
                {
                    Stop(now);
                }

                return false;
        }
    }

    private void TryStart(double now, ArcSituation situation)
    {
        if (situation.Dead || !Works(situation) || !InReach(now, situation))
        {
            return;
        }

        Target = situation.Target;
        if (_profile.Leap is null)
        {
            Start(now, situation);
            return;
        }

        (Phase, _phaseAt) = (ArcSelfDestructPhase.Leaping, now);
    }

    // On its leap clients know nothing of it yet, so one cut short just ends.
    private void Leap(double now, ArcSituation situation)
    {
        if (situation.Dead || !GoesOn(now, situation))
        {
            Idle();
        }
        else if (Passed(now, _profile.Leap?.StartSeconds ?? 0))
        {
            Start(now, situation);
        }
    }

    // The start event names where its target is; when it lost it on its leap, where the ARC is.
    private void Start(double now, ArcSituation situation)
    {
        (Phase, _startLocation) = (ArcSelfDestructPhase.Starting, situation.TargetLocation ?? situation.Location);
        Events(now, Event(CapabilityEventType.Start, Target));
    }

    private bool GoesOn(double now, ArcSituation situation) => Works(situation) && (_profile.CarryOnWithoutTarget || InReach(now, situation));

    // Whether enough parts of the explosion are unbroken, and nothing else the ARC does is in its way.
    private bool Works(ArcSituation situation) => !situation.Held && ArcExplosionRules.Works(Explosion, situation.Health);

    // Whether it has a target it sensed lately within its trigger distance: the one it started on once it runs.
    private bool InReach(double now, ArcSituation situation) =>
        situation.Target != 0 && (Phase == ArcSelfDestructPhase.Idle || situation.Target == Target)
        && now - situation.SensedAt <= _profile.SensedSeconds && situation.Distance <= _profile.TriggerDistance;

    // Cut short: the reset event and the interrupted state, then the wind-down.
    private void Interrupt(double now)
    {
        CapabilityEvent reset = Event(CapabilityEventType.Reset, 0);
        Enter(now, ArcSelfDestructPhase.WindingDown, _states.Interrupted);
        Events(now, reset);
    }

    // Its death stops it at once: a run that has not been cut short is, in the same update.
    private void Halt(double now)
    {
        if (Phase == ArcSelfDestructPhase.WindingDown)
        {
            Stop(now);
            return;
        }

        CapabilityEvent reset = Event(CapabilityEventType.Reset, 0);
        CapabilityStateChange interrupted = State(_states.Interrupted);
        CapabilityEvent stop = Event(CapabilityEventType.Stop, 0);
        States(now, interrupted, State(_states.Idle));
        Events(now, reset, stop);
        Idle();
    }

    // Wound down: the interrupted state again with idle as one call, the stop event between them in sequence.
    private void Stop(double now)
    {
        CapabilityStateChange interrupted = State(_states.Interrupted);
        CapabilityEvent stop = Event(CapabilityEventType.Stop, 0);
        States(now, interrupted, State(_states.Idle));
        Events(now, stop);
        Idle();
    }

    private void Idle() => (Phase, Target) = (ArcSelfDestructPhase.Idle, 0);

    private void Enter(double now, ArcSelfDestructPhase phase, CapabilityStatePath state)
    {
        States(now, State(state));
        (Phase, _phaseAt) = (phase, now);
    }

    private bool Passed(double now, double seconds) => now - _phaseAt >= seconds - TimeTolerance;

    private CapabilityStateChange State(CapabilityStatePath state) => new(_capability, state, Sequence.Next());

    private CapabilityEvent Event(CapabilityEventType type, ulong target) => new(type, target, _startLocation, _capability, Sequence.Next());

    private void States(double now, params CapabilityStateChange[] states) => _log.Add(new ArcCapabilityStatesMessage(now, states));

    private void Events(double now, params CapabilityEvent[] events)
    {
        foreach (CapabilityEvent element in events)
        {
            _log.Add(new ArcCapabilityEventMessage(now, element));
        }
    }
}
