using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The actor that brings the map's flash freezes, as clients get it. It names the area there is one over; from that the client
/// shows the sky, the fog, the snow and the wind there itself, and takes them away again after the end. The map places the
/// actor and the areas, so all of them are named by their map paths.
/// </summary>
public sealed class FlashFreezeCatalog : IPlacedDevices<FlashFreezeView>
{
    private readonly ReplicationContext _replication;
    private readonly ObjectExports _placed;
    private readonly ulong _actor;
    private readonly ulong[] _areas;
    private readonly Dictionary<ulong, string> _areaClasses;

    private FlashFreezeCatalog(ReplicationContext replication, MapPaths paths, FlashFreezes freezes)
    {
        _replication = replication;
        Cell = freezes.Cell;
        _actor = paths.MapObject(paths.Level(freezes.Cell), freezes.Actor);
        _areas = [.. freezes.Areas.Select(area => paths.MapObject(paths.Level(area.Cell), area.Actor))];
        _areaClasses = _areas.ToDictionary(area => area, _ => FlashFreezeClasses.AreaClass);
        _placed = paths.Exports();
        Lamps = new FlashFreezeLampCatalog(replication, paths, freezes);
    }

    /// <summary>Level that places the actor.</summary>
    public string Cell { get; }

    /// <summary>How clients get the lamps on the shelters.</summary>
    public FlashFreezeLampCatalog Lamps { get; }

    /// <summary>The flash freezes of a map.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>How clients get them, or null on a map without any.</returns>
    public static FlashFreezeCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        return map.FlashFreezes is { } freezes ? new FlashFreezeCatalog(replication, paths, freezes) : null;
    }

    /// <inheritdoc />
    /// <remarks>Every area is named before the first flash freeze, so that a change only has to refer to one.</remarks>
    public IReadOnlyList<ChannelBunch> ExportBunches(int device) => [Bunches.Exports(_placed, [_actor, .. _areas])];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, FlashFreezeView state)
    {
        Dictionary<string, object?> values = Values(state);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        return new StaticActorInitialization(new StaticActorReference(_actor), [_replication.Encode(FlashFreezeClasses.FreezeClass, values, _areaClasses)]).ToBunch(channel, sequence);
    }

    /// <inheritdoc />
    /// <remarks>All of it goes together: the client fades the storm out from the time it is told with the end.</remarks>
    public ChannelBunch UpdateBunch(int device, int channel, FlashFreezeView previous, FlashFreezeView state) =>
        Bunches.Actor(channel, _replication.Encode(FlashFreezeClasses.FreezeClass, Values(state), _areaClasses));

    private Dictionary<string, object?> Values(FlashFreezeView state) => new()
    {
        [PropertyNames.ActiveArea] = state.Area is { } area ? _areas[area] : 0UL,
        [PropertyNames.ShouldBeActive] = state.Area is not null,
        [PropertyNames.StormStartServerTime] = state.StartedAt,
        [PropertyNames.StormEndServerTime] = state.EndedAt,
    };
}

/// <summary>The lamps on the shelters, by their index in <see cref="FlashFreezeStates"/>, as clients get them: on or off.</summary>
public sealed class FlashFreezeLampCatalog : IPlacedDevices<bool>
{
    private readonly ReplicationContext _replication;
    private readonly ObjectExports _placed;
    private readonly FlashFreezeLamp[] _lamps;
    private readonly ulong[] _actors;

    internal FlashFreezeLampCatalog(ReplicationContext replication, MapPaths paths, FlashFreezes freezes)
    {
        _replication = replication;
        _lamps = [.. freezes.Areas.SelectMany(area => area.Lamps)];
        _actors = [.. _lamps.Select(lamp => paths.MapObject(paths.Level(lamp.Cell), lamp.Actor))];
        _placed = paths.Exports();
    }

    /// <summary>Level that places a lamp.</summary>
    /// <param name="lamp">Lamp index.</param>
    /// <returns>The level.</returns>
    public string Cell(int lamp) => _lamps[lamp].Cell;

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches(int device) => [Bunches.Exports(_placed, [_actors[device]])];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, bool state) =>
        new StaticActorInitialization(new StaticActorReference(_actors[device]),
        [
            _replication.Encode(FlashFreezeClasses.LampClass, new Dictionary<string, object?>
            {
                [PropertyNames.Role] = (ulong)NetRole.Authority,
                [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
                [PropertyNames.IsOpen] = state,
            }),
        ]).ToBunch(channel, sequence);

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int device, int channel, bool previous, bool state) =>
        Bunches.Actor(channel, _replication.Encode(FlashFreezeClasses.LampClass, new Dictionary<string, object?> { [PropertyNames.IsOpen] = state }));
}
