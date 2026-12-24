using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The devices of the map's power circuits as clients get them, by device index (<see cref="PowerCircuitDevices"/>). The map
/// places them: a switch, its interaction and a relay are named by their map paths, and their channels open with their state.
/// </summary>
public sealed class PowerCircuitCatalog : IPlacedDevices<PowerDevice>
{
    private readonly ReplicationContext _replication;
    private readonly PowerCircuitDevices _devices;
    private readonly ObjectExports _placed;
    private readonly ulong[] _actors;
    private readonly ulong[] _interactions;
    private readonly IReadOnlyList<DoorKey>[] _keys;
    private readonly Dictionary<ulong, int> _byInteraction;

    private PowerCircuitCatalog(ReplicationContext replication, MapPaths paths, PowerCircuitDevices devices, UnlockKeys keys)
    {
        _replication = replication;
        _devices = devices;
        _actors = [.. Enumerable.Range(0, devices.Count).Select(devices.Placed).Select(placed => paths.MapObject(paths.Level(placed.Cell), placed.Actor))];
        _interactions = [.. _actors.Take(devices.Switches).Select(actor => paths.MapObject(actor, PowerCircuitClasses.InteractionComponent))];
        _keys = [.. Enumerable.Range(0, devices.Switches).Select(devices.Switch).Select(placed => keys.Of(placed.RequiredItems, placed.Actor))];
        _byInteraction = _interactions.Select((interaction, device) => (interaction, device)).ToDictionary(entry => entry.interaction, entry => entry.device);
        _placed = paths.Exports();
    }

    /// <summary>The devices of a map.</summary>
    /// <param name="replication">Replication context (knows the interaction enums).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data.</param>
    /// <param name="keys">Resolves the items the switches ask for.</param>
    /// <returns>The devices, or null on a map without power circuits.</returns>
    public static PowerCircuitCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map, UnlockKeys keys)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(keys);
        return map.PowerCircuits.IsEmpty ? null : new PowerCircuitCatalog(replication, paths, new PowerCircuitDevices(map.PowerCircuits), keys);
    }

    /// <summary>Number of switches; they are the first devices.</summary>
    public int Switches => _devices.Switches;

    /// <summary>Level that places a device.</summary>
    /// <param name="device">Device index.</param>
    /// <returns>The level.</returns>
    public string Cell(int device) => _devices.Placed(device).Cell;

    /// <summary>The items a switch asks for.</summary>
    /// <param name="device">Device index of the switch.</param>
    /// <returns>The keys.</returns>
    public IReadOnlyList<DoorKey> Keys(int device) => _keys[device];

    /// <summary>Id of a switch's interaction.</summary>
    /// <param name="device">Device index of the switch.</param>
    /// <returns>The id.</returns>
    public ulong Interaction(int device) => _interactions[device];

    /// <summary>The switch an interaction id belongs to.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <returns>The switch's device index, or null when it is none of a switch.</returns>
    public int? Find(ulong interaction) => _byInteraction.TryGetValue(interaction, out int device) ? device : null;

    /// <summary>Exports a device with its level, and a switch's interaction.</summary>
    /// <param name="device">Device index.</param>
    /// <returns>The bunch.</returns>
    public IReadOnlyList<ChannelBunch> ExportBunches(int device) => [Bunches.Exports(_placed, [device < _devices.Switches ? _interactions[device] : _actors[device]])];

    /// <summary>Opens a device's channel with its state.</summary>
    /// <param name="device">Device index.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <param name="state">The state.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch OpenBunch(int device, int channel, int sequence, PowerDevice state)
    {
        Dictionary<string, object?> values = Values(device, state);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        return new StaticActorInitialization(new StaticActorReference(_actors[device]), [_replication.Encode(Class(device), values)])
        {
            Components = device < _devices.Switches ? [Content(device, state)] : [],
        }.ToBunch(channel, sequence);
    }

    /// <summary>Updates an open device channel with what changed.</summary>
    /// <param name="device">Device index.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="previous">The state the client has.</param>
    /// <param name="state">The state now, another one.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch UpdateBunch(int device, int channel, PowerDevice previous, PowerDevice state)
    {
        ActorContentBlock? actor = previous.Engaged == state.Engaged && previous.Activations == state.Activations ? null
            : _replication.Encode(Class(device), Values(device, state));
        StaticSubobjectContent? interaction = device < _devices.Switches ? Content(device, state) : null;
        return Bunches.Actor(channel, writer =>
        {
            actor?.Write(writer);
            interaction?.Write(writer);
        });
    }

    private string Class(int device) => device < _devices.Switches ? PowerCircuitClasses.SwitchClass : PowerCircuitClasses.RelayClass;

    private Dictionary<string, object?> Values(int device, PowerDevice state) => device < _devices.Switches
        ? new Dictionary<string, object?> { [PropertyNames.SwitchEngaged] = state.Engaged }
        : new Dictionary<string, object?> { [PropertyNames.Activations] = state.Activations };

    // The state of a switch's interaction, and the start of a hold while it runs.
    private StaticSubobjectContent Content(int device, PowerDevice state)
    {
        BunkerInteraction shared = _devices.Switch(device).Interaction;
        Dictionary<string, object?> values = new() { [PropertyNames.CurrentInteractionState] = (ulong)state.Interaction };
        if (state.Hold is { } hold && shared.HoldSeconds > 0)
        {
            values[PropertyNames.InteractionServerHoldStartedTime] = shared.HoldStartsAt(hold.PressedAt);
        }

        return new StaticSubobjectContent(_interactions[device], _replication.Encode(MultiProbeClasses.InteractionClass, values));
    }
}
