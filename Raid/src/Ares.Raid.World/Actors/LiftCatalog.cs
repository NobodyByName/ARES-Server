using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The map's lifts and moving platforms as clients get them, by lift index (<see cref="LiftDevices.Lifts"/>).
/// Each platform replicates via <see cref="MovableLiftClasses.PlatformClass"/> (<c>AMovablePlatform</c>), and its
/// switches are <see cref="Switches"/>.
/// </summary>
public sealed class LiftCatalog : IPlacedDevices<LiftState>
{
    private readonly ReplicationContext _replication;
    private readonly LiftDevices _devices;
    private readonly ObjectExports _exports;
    private readonly ulong[] _actors;

    private LiftCatalog(ReplicationContext replication, MapPaths paths, LiftDevices devices)
    {
        _replication = replication;
        _devices = devices;
        _actors = [.. devices.Lifts.Select(entry => paths.MapObject(paths.Level(entry.Lift.Cell), entry.Lift.Actor))];
        Switches = new LiftSwitchCatalog(replication, paths, devices);
        _exports = paths.Exports();
    }

    /// <summary>The lifts of a map.</summary>
    /// <param name="replication">Replication context (knows <see cref="MovableLiftClasses.StateEnum"/>).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>The lifts, or null on a map without any.</returns>
    public static LiftCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        return map.Lifts.IsEmpty ? null : new LiftCatalog(replication, paths, new LiftDevices(map.Lifts));
    }

    /// <summary>The switches that operate them.</summary>
    public LiftSwitchCatalog Switches { get; }

    /// <summary>Level that places a lift.</summary>
    public string Cell(int lift) => _devices.Lifts[lift].Lift.Cell;

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches(int device) => [Bunches.Exports(_exports, [_actors[device]])];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, LiftState state)
    {
        Dictionary<string, object?> values = Values(state);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        return new StaticActorInitialization(new StaticActorReference(_actors[device]), [_replication.Encode(MovableLiftClasses.PlatformClass, values)]).ToBunch(channel, sequence);
    }

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int device, int channel, LiftState previous, LiftState state) =>
        Bunches.Actor(channel, _replication.Encode(MovableLiftClasses.PlatformClass, Values(state)).Write);

    private static Dictionary<string, object?> Values(LiftState state) => new()
    {
        [$"{PropertyNames.PlatformStateSnapshot}.{PropertyNames.State}"] = (ulong)state.State,
        [$"{PropertyNames.PlatformStateSnapshot}.{PropertyNames.ServerStateChangeTime}"] = state.ChangedAt,
        [$"{PropertyNames.PlatformStateSnapshot}.{PropertyNames.ServerPlatformProgressOnChange}"] = state.Progress,
    };
}

/// <summary>
/// The switches of the map's lifts as clients get them, by switch index (<see cref="LiftDevices.Switches"/>).
/// </summary>
public sealed class LiftSwitchCatalog : IPlacedDevices<LiftSwitchState>
{
    private readonly ReplicationContext _replication;
    private readonly LiftDevices _devices;
    private readonly ObjectExports _exports;
    private readonly ulong[] _actors;
    private readonly ulong[] _interactions;
    private readonly Dictionary<ulong, int> _byInteraction;

    internal LiftSwitchCatalog(ReplicationContext replication, MapPaths paths, LiftDevices devices)
    {
        _replication = replication;
        _devices = devices;
        _actors = [.. devices.Switches.Select(entry => paths.MapObject(paths.Level(entry.Switch.Cell), entry.Switch.Actor))];
        _interactions = [.. _actors.Select(actor => paths.MapObject(actor, PowerCircuitClasses.InteractionComponent))];
        _byInteraction = _interactions.Index().ToDictionary(entry => entry.Item, entry => entry.Index);
        _exports = paths.Exports();
    }

    /// <summary>Level that places a switch.</summary>
    public string Cell(int switchIndex) => _devices.Switches[switchIndex].Switch.Cell;

    /// <summary>Id of a switch's interaction.</summary>
    public ulong Interaction(int switchIndex) => _interactions[switchIndex];

    /// <summary>The switch an interaction id belongs to.</summary>
    public int? Find(ulong interaction) => _byInteraction.TryGetValue(interaction, out int switchIndex) ? switchIndex : null;

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches(int device) => [Bunches.Exports(_exports, [_interactions[device]])];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, LiftSwitchState state)
    {
        Dictionary<string, object?> values = Values(state);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        return new StaticActorInitialization(new StaticActorReference(_actors[device]), [_replication.Encode(MovableLiftClasses.SwitchClass, values)])
        {
            Components = [InteractionContent(device, state)],
        }.ToBunch(channel, sequence);
    }

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int device, int channel, LiftSwitchState previous, LiftSwitchState state) => Bunches.Actor(channel, writer =>
    {
        if (previous.Engaged != state.Engaged)
        {
            _replication.Encode(MovableLiftClasses.SwitchClass, Values(state)).Write(writer);
        }

        InteractionContent(device, state).Write(writer);
    });

    private static Dictionary<string, object?> Values(LiftSwitchState state) => new() { [PropertyNames.SwitchEngaged] = state.Engaged };

    private StaticSubobjectContent InteractionContent(int device, LiftSwitchState state)
    {
        BunkerInteraction shared = _devices.Switches[device].Switch.Interaction;
        Dictionary<string, object?> values = new() { [PropertyNames.CurrentInteractionState] = (ulong)state.Interaction };
        if (state.Hold is { } hold && shared.HoldSeconds > 0)
        {
            values[PropertyNames.InteractionServerHoldStartedTime] = shared.HoldStartsAt(hold.PressedAt);
        }

        return new StaticSubobjectContent(_interactions[device], _replication.Encode(ClassPaths.StandardInteractionComponent, values));
    }
}
