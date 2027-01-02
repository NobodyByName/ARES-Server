using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The devices inside the fallen Emperor as clients get them, by device index (<see cref="EmperorInteriorStates"/>). Its levels
/// place them: each is named by its path there. A destroyed weak point goes away.
/// </summary>
public sealed class EmperorInteriorCatalog : IPlacedDevices<EmperorDevice>
{
    private readonly ReplicationContext _replication;
    private readonly EmperorInterior _design;
    private readonly ObjectExports _exports;
    private readonly string[] _levels;
    private readonly ulong[] _actors;

    // Id of the signal component of the field and of each relay, from the field's device on.
    private readonly ulong[] _signals;
    private readonly int _field;
    private readonly int _weakPoints;
    private readonly Dictionary<ulong, int> _byActor;

    private EmperorInteriorCatalog(ReplicationContext replication, MapPaths paths, EmperorInterior design)
    {
        _replication = replication;
        _design = design;
        _field = design.Platforms.Length;
        _weakPoints = _field + 1 + design.Relays.Length;
        (string Level, string Actor)[] placed =
        [
            .. design.Platforms.Select(platform => (platform.Cell, platform.Actor)),
            (design.Cell, design.Field.Actor),
            .. design.Relays.Select(relay => (design.Cell, relay.Actor)),
            .. design.WeakPoints.Select(point => (design.Cell, point.Actor)),
        ];
        _levels = [.. placed.Select(device => device.Level)];
        _actors = [.. placed.Select(device => paths.MapObject(paths.Level(device.Level), device.Actor))];
        _signals = [.. _actors[_field.._weakPoints].Select(actor => paths.MapObject(actor, SignalCircuitClasses.SignalComponent))];
        _byActor = _actors.Index().Skip(_weakPoints).ToDictionary(actor => actor.Item, actor => actor.Index - _weakPoints);
        _exports = paths.Exports();
    }

    /// <summary>The devices of a map.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>The catalog, or null on a map without the Emperor.</returns>
    public static EmperorInteriorCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        return map.EmperorInterior is { } design ? new EmperorInteriorCatalog(replication, paths, design) : null;
    }

    /// <summary>Number of devices.</summary>
    public int Count => _actors.Length;

    /// <summary>Level that places a device.</summary>
    /// <param name="device">Its index.</param>
    /// <returns>The level.</returns>
    public string Level(int device) => _levels[device];

    /// <summary>Network id of a device.</summary>
    /// <param name="device">Its index.</param>
    /// <returns>The id.</returns>
    public ulong Actor(int device) => _actors[device];

    /// <summary>The weak point a network id belongs to.</summary>
    /// <param name="actor">The id.</param>
    /// <returns>Its index in the design, or null when it is none.</returns>
    public int? WeakPoint(ulong actor) => _byActor.TryGetValue(actor, out int point) ? point : null;

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches(int device) => [Bunches.Exports(_exports, Named(device))];

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches(int device, IReadOnlyDictionary<string, string> levels) => [Bunches.Exports(_exports, Named(device), levels)];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, EmperorDevice state)
    {
        Dictionary<string, object?> values = Changes(device, null, state);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        return new StaticActorInitialization(new StaticActorReference(_actors[device]), [_replication.Encode(Class(device), values)])
        {
            Components = [.. Signal(device, null, state)],
        }.ToBunch(channel, sequence);
    }

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int device, int channel, EmperorDevice previous, EmperorDevice state) => Bunches.Actor(channel, writer =>
    {
        if (Changes(device, previous, state) is { Count: > 0 } changes)
        {
            _replication.Encode(Class(device), changes).Write(writer);
        }

        foreach (StaticSubobjectContent signal in Signal(device, previous, state))
        {
            signal.Write(writer);
        }
    });

    /// <inheritdoc />
    public bool Destroyed(EmperorDevice state) => state.Destroyed;

    private ulong[] Named(int device) => device >= _field && device < _weakPoints ? [_signals[device - _field]] : [_actors[device]];

    private string Class(int device) => device < _field ? MovableLiftClasses.PlatformClass
        : device == _field ? EmperorInteriorMembers.FieldClass
        : device < _weakPoints ? _design.Relays[device - _field - 1].Blueprint
        : EmperorInteriorMembers.WeakPointClass;

    // The members of an actor that are not as a client has them; null for one that has nothing but its level yet.
    private Dictionary<string, object?> Changes(int device, EmperorDevice? shown, EmperorDevice state)
    {
        if (device < _field)
        {
            return shown?.Platform == state.Platform ? [] : state.Platform.Values();
        }

        EmperorDevice had = shown ?? EmperorDevice.Untouched;
        Dictionary<string, object?> values = [];
        if ((had.TurnsSince, had.RestsSince) != (state.TurnsSince, state.RestsSince))
        {
            values[$"{PropertyNames.SpinTiming}.{PropertyNames.SpinStart}"] = state.TurnsSince;
            values[$"{PropertyNames.SpinTiming}.{PropertyNames.WindDownStart}"] = state.RestsSince;
        }

        if (had.Exposed != state.Exposed)
        {
            values[PropertyNames.Exposed] = state.Exposed;
        }

        return values;
    }

    private IEnumerable<StaticSubobjectContent> Signal(int device, EmperorDevice? shown, EmperorDevice state)
    {
        if (device >= _field && device < _weakPoints && shown?.Signal != state.Signal)
        {
            yield return new StaticSubobjectContent(_signals[device - _field], SignalCircuitCatalog.Signal(_replication, state.Signal));
        }
    }
}
