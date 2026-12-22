using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>
/// Writes an ARC's capability events and state changes to its fire log. They share one sequence, assigned in the order they
/// are made.
/// </summary>
/// <param name="log">The ARC's fire log.</param>
internal sealed class ArcSignalLog(ArcFireLog log)
{
    private byte _sequence;

    public CapabilityStateChange State(byte capability, CapabilityStatePath state) => new(capability, state, _sequence++);

    public CapabilityEvent Event(CapabilityEventType type, byte capability, ulong target, Vector3D location) => new(type, target, location, capability, _sequence++);

    public void Add(double now, params CapabilityStateChange[] states) => log.Add(new ArcCapabilityStatesMessage(now, states));

    public void Add(double now, CapabilityEvent happened) => log.Add(new ArcCapabilityEventMessage(now, happened));
}

/// <summary>
/// One run after another of an ARC's signal (<see cref="SnitchSignals"/>): its start, the wind-up, the moment it goes out,
/// the wind-down and its stop. It can be cut short before it goes out.
/// </summary>
/// <param name="capability">The signal's capability id.</param>
/// <param name="windUp">Seconds from the wind-up until it goes out.</param>
/// <param name="windDown">Seconds it winds down after it went out.</param>
/// <param name="log">Where its events and states go.</param>
internal sealed class ArcSignal(byte capability, double windUp, double windDown, ArcSignalLog log)
{
    // An update this little before a delay is over counts, so that a delay of whole updates never takes one more.
    private const double TimeTolerance = 0.005;

    private Step _step;
    private double _stepAt;
    private int _sent;
    private Vector3D _location;

    private enum Step
    {
        Idle,
        Starting,
        WindingUp,
        WindingDown,
    }

    /// <summary>Whether it is between two runs.</summary>
    public bool Resting => _step == Step.Idle;

    /// <summary>Whether it runs and has yet to go out.</summary>
    public bool Pending => _step is Step.Starting or Step.WindingUp;

    /// <summary>The target of its run, 0 between runs.</summary>
    public ulong Target { get; private set; }

    /// <summary>Starts a run; the wind-up follows on the next update.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="target">Its target.</param>
    /// <param name="location">Where the target is, in world centimetres.</param>
    public void Start(double now, ulong target, Vector3D location)
    {
        (_step, Target, _location) = (Step.Starting, target, location);
        log.Add(now, log.Event(CapabilityEventType.Start, capability, target, location));
    }

    /// <summary>Moves its run on by one update.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <returns>True at the one update at which it goes out.</returns>
    public bool Advance(double now)
    {
        switch (_step)
        {
            case Step.Starting:
                Enter(now, Step.WindingUp, SnitchSignals.Windup);
                return false;
            case Step.WindingUp when now - _stepAt >= windUp - TimeTolerance:
                Enter(now, Step.WindingDown, SnitchSignals.AfterWindup[0]);
                _sent = 1;
                return true;
            case Step.WindingDown when _sent < SnitchSignals.AfterWindup.Count:
                log.Add(now, log.State(capability, SnitchSignals.AfterWindup[_sent++]));
                return false;
            case Step.WindingDown when now - _stepAt >= windDown - TimeTolerance:
                Stop(now);
                return false;
            default:
                return false;
        }
    }

    /// <summary>Cuts its run short: one that has not gone out never does. Between two runs it does nothing.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    public void Cut(double now)
    {
        if (Pending)
        {
            log.Add(now, log.Event(CapabilityEventType.Reset, capability, 0, _location));
        }

        if (!Resting)
        {
            Stop(now);
        }
    }

    // The last state again with the resting one as one call, the stop event between them in sequence.
    private void Stop(double now)
    {
        CapabilityStateChange last = log.State(capability, SnitchSignals.AfterWindup[^1]);
        CapabilityEvent stop = log.Event(CapabilityEventType.Stop, capability, 0, _location);
        log.Add(now, last, log.State(capability, SnitchSignals.Idle));
        log.Add(now, stop);
        (_step, Target) = (Step.Idle, 0);
    }

    private void Enter(double now, Step step, CapabilityStatePath state)
    {
        log.Add(now, log.State(capability, state));
        (_step, _stepAt) = (step, now);
    }
}
