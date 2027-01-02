using System.Globalization;
using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>What clients get of a device inside the fallen Emperor; each kind of device has its own members.</summary>
/// <param name="Platform">Where a platform is.</param>
/// <param name="Signal">The signal of the electric field or of a relay.</param>
/// <param name="TurnsSince">Server world time at which the magnet of the field began to turn.</param>
/// <param name="RestsSince">Server world time at which it begins to come to rest.</param>
/// <param name="Exposed">Whether a weak point shows.</param>
/// <param name="Destroyed">Whether a weak point is destroyed.</param>
public readonly record struct EmperorDevice(
    PlatformState Platform = default,
    SignalDevice Signal = default,
    double TurnsSince = EmperorInteriorMembers.NoTime,
    double RestsSince = EmperorInteriorMembers.NoTime,
    bool Exposed = false,
    bool Destroyed = false)
{
    /// <summary>A device as its level has it. The default of this type has other times.</summary>
    public static EmperorDevice Untouched { get; } = new(Exposed: false);
}

/// <summary>
/// What works inside the fallen Emperor in one raid. The lift and the payload magazines go back and forth from the start of the
/// raid to its end and never rest; that they turn back at once is a guess, as the game's files do not say. The electric field
/// comes on when a raider unlocks the gate. When all weak points that show at first are destroyed the others show, and when those
/// are destroyed too the field goes off for good: raiders can then get to the lift over its magnet.
/// Devices are numbered platforms first, then the field, the relays and the weak points.
/// </summary>
public sealed class EmperorInteriorStates : IArrivalParts
{
    private readonly Func<bool> _gateUnlocked;
    private readonly PlatformState[] _platforms;
    private readonly (SignalDevice Signal, bool Done)[] _relays;
    private readonly double[] _health;
    private readonly bool[] _exposed;
    private readonly Dictionary<string, int> _weakPoints;

    // The relay that counts each weak point.
    private readonly int[] _countedBy;

    // Device index by the name its bodies have.
    private readonly Dictionary<string, int> _parts;
    private readonly List<(int Index, DoorPartKind Kind)> _gone = [];
    private SignalDevice _field = new(Required: 0);
    private double _turnsSince = EmperorInteriorMembers.NoTime;
    private double _restsSince = EmperorInteriorMembers.NoTime;
    private double _now;

    /// <summary>Creates those of a raid that begins.</summary>
    /// <param name="design">What works there. Platforms of levels the raid does not have move too, for nobody to see.</param>
    /// <param name="gateUnlocked">Whether the gate was unlocked.</param>
    public EmperorInteriorStates(EmperorInterior design, Func<bool> gateUnlocked)
    {
        Design = design ?? throw new ArgumentNullException(nameof(design));
        _gateUnlocked = gateUnlocked ?? throw new ArgumentNullException(nameof(gateUnlocked));
        _platforms = [.. design.Platforms.Select(platform => Passing(platform.Seconds, 0))];
        _relays = [.. design.Relays.Select(relay => (new SignalDevice(Required: relay.Required), false))];
        _health = [.. design.WeakPoints.Select(point => point.Health)];
        _exposed = [.. design.WeakPoints.Select(point => point.StartsExposed)];
        _weakPoints = design.WeakPoints.Index().ToDictionary(point => point.Item.Actor, point => point.Index, StringComparer.Ordinal);
        _countedBy = [.. design.WeakPoints.Select(point => design.Relays.Index().First(relay => relay.Item.Counts.Contains(point.Actor)).Index)];
        Places = [.. design.WeakPoints.Select(point => point.Location)];

        // Two levels share names, but no raid has both, and no platform is ever in the way.
        _parts = design.Platforms.Index().DistinctBy(platform => platform.Item.Actor).Select(platform => (platform.Item.Actor, Device: platform.Index))
            .Append((design.Field.Actor, Field))
            .Concat(_weakPoints.Select(point => (point.Key, WeakPoint(point.Value))))
            .ToDictionary(StringComparer.Ordinal);
    }

    /// <summary>What works there.</summary>
    public EmperorInterior Design { get; }

    /// <summary>Number of devices.</summary>
    public int Count => WeakPoint(_health.Length);

    /// <summary>Device index of the electric field.</summary>
    public int Field => _platforms.Length;

    /// <summary>Whether the electric field keeps raiders from the lift now.</summary>
    public bool FieldOn => _field.State == SignalState.Active;

    /// <summary>Where each weak point is, in world centimetres.</summary>
    public IReadOnlyList<Vector3D> Places { get; }

    /// <summary>Device index of a relay.</summary>
    /// <param name="relay">Its index in the design.</param>
    /// <returns>The index.</returns>
    public int Relay(int relay) => Field + 1 + relay;

    /// <summary>Device index of a weak point.</summary>
    /// <param name="point">Its index in the design.</param>
    /// <returns>The index.</returns>
    public int WeakPoint(int point) => Relay(_relays.Length) + point;

    /// <summary>What clients get of a device now.</summary>
    /// <param name="device">Its index.</param>
    /// <returns>The view.</returns>
    public EmperorDevice View(int device) => device < Field ? new EmperorDevice(_platforms[device])
        : device == Field ? new EmperorDevice(Signal: _field, TurnsSince: _turnsSince, RestsSince: _restsSince)
        : device < WeakPoint(0) ? new EmperorDevice(Signal: _relays[device - Relay(0)].Signal)
        : new EmperorDevice(Exposed: _exposed[device - WeakPoint(0)], Destroyed: _health[device - WeakPoint(0)] <= 0);

    /// <summary>
    /// Whether clients can hear of a device. Of the field they can only once it is on: any other state takes its blocker away,
    /// which no client puts back.
    /// </summary>
    /// <param name="device">Its index.</param>
    /// <returns>True when they can.</returns>
    public bool Told(int device) => device != Field || _turnsSince >= 0;

    /// <summary>Whether something can damage a weak point now.</summary>
    /// <param name="point">Its index in the design.</param>
    /// <returns>True while it shows and is not destroyed.</returns>
    public bool Vulnerable(int point) => _exposed[point] && _health[point] > 0;

    /// <summary>Something damages a weak point. Its relay counts it once it is destroyed.</summary>
    /// <param name="point">Its index in the design.</param>
    /// <param name="damage">The damage.</param>
    /// <param name="world">Server world time.</param>
    public void Hurt(int point, double damage, double world)
    {
        if (!Vulnerable(point) || !(damage > 0))
        {
            return;
        }

        _health[point] -= damage;
        if (_health[point] > 0)
        {
            return;
        }

        _gone.Add((WeakPoint(point), DoorPartKind.Breakable));
        ref SignalDevice relay = ref _relays[_countedBy[point]].Signal;
        relay = relay with { Progress = relay.Progress + 1 };
        if (!relay.Satisfied && relay.Progress >= relay.Required)
        {
            relay = relay with { Satisfied = true, State = SignalState.Active, ChangedAt = world };
        }
    }

    /// <summary>Moves the platforms on, switches the field on once the gate is unlocked, and lets the relays do what they wait for. Call it every tick.</summary>
    /// <param name="world">Server world time.</param>
    public void Advance(double world)
    {
        _now = world;
        for (int platform = 0; platform < _platforms.Length; platform++)
        {
            _platforms[platform] = Passing(Design.Platforms[platform].Seconds, world);
        }

        if (_turnsSince < 0 && _gateUnlocked())
        {
            _field = _field with { Satisfied = true, State = SignalState.Active, ChangedAt = world };
            _turnsSince = world;
        }

        for (int relay = 0; relay < _relays.Length; relay++)
        {
            if (_relays[relay] is { Done: false, Signal: { Satisfied: true, ChangedAt: var since } } && world >= since + Design.Relays[relay].DelaySeconds)
            {
                _relays[relay].Done = Finish(Design.Relays[relay], world);
            }
        }
    }

    /// <summary>What happened to them so far, for the log.</summary>
    /// <returns>The text: the field, and how many weak points each relay counted.</returns>
    public string Describe()
    {
        string field = _turnsSince < 0 ? "waits for the gate" : FieldOn ? "on" : "off";
        return string.Create(CultureInfo.InvariantCulture, $"field={field} counted={string.Join('/', _relays.Select(relay => relay.Signal.Progress))}");
    }

    /// <inheritdoc />
    int? IArrivalParts.Find(string actor) => _parts.TryGetValue(actor, out int device) ? device : null;

    /// <inheritdoc />
    bool IArrivalParts.Stands(int index, DoorPartKind kind)
    {
        // A platform on its way is nowhere: raiders on it are where their clients say.
        if (index < Field)
        {
            return false;
        }

        if (index > Field)
        {
            return Vulnerable(index - WeakPoint(0));
        }

        return kind == DoorPartKind.Breakable ? FieldOn : !FieldOn && _now >= _restsSince;
    }

    /// <inheritdoc />
    IReadOnlyList<(int Index, DoorPartKind Kind)> IArrivalParts.TakeGone()
    {
        if (_gone.Count == 0)
        {
            return [];
        }

        (int Index, DoorPartKind Kind)[] gone = [.. _gone];
        _gone.Clear();
        return gone;
    }

    // Where a platform that never rests is: on one of its ways, which follow each other from the start of the raid.
    private static PlatformState Passing(double seconds, double world)
    {
        double way = Math.Floor(Math.Max(0, world) / seconds);
        return new PlatformState(way % 2 == 0 ? MovablePlatformState.MovingToEnd : MovablePlatformState.MovingToStart, way * seconds, 0);
    }

    // What a relay does once it has counted enough: shows the next weak points, or switches the field off. Returns whether it did:
    // a field that is not on yet has nothing to switch off.
    private bool Finish(EmperorRelay relay, double world)
    {
        foreach (string point in relay.Shows)
        {
            _exposed[_weakPoints[point]] = true;
        }

        if (!relay.Shows.IsEmpty)
        {
            return true;
        }

        if (!FieldOn)
        {
            return false;
        }

        // The magnet comes to rest from the next moment on at which it stands as it did at first.
        double stop = Design.Field.TurnSeconds / Math.Max(Design.Field.Stops, 1);
        _restsSince = _turnsSince + ((Math.Floor((world - _turnsSince) / stop) + 1) * stop);
        _field = _field with { Satisfied = false, State = SignalState.Inactive, ChangedAt = world };
        _gone.Add((Field, DoorPartKind.Breakable));
        return true;
    }
}
