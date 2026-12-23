using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The devices of the map's Hidden Bunker as clients get them. The map places the relay, which is named by its map path. An
/// antenna is spawned: its direction's class default and the animation sets of its interactions are exported by path, the
/// actor is spawned with its state, its two interactions are named, and they get their state.
/// </summary>
public sealed class HiddenBunkerCatalog
{
    // Static ids of the exports, after the MultiProbe points', and dynamic ids of the antennas, after the hatches'. An
    // antenna's interactions take the ids after its own.
    private const ulong FirstExportGuid = 0x3BC001;
    private const ulong FirstGuid = 0x377000;
    private const ulong GuidStride = 8;

    private static readonly BunkerAntennaRole[] s_roles = Enum.GetValues<BunkerAntennaRole>();

    private readonly ReplicationContext _replication;
    private readonly HiddenBunker _bunker;
    private readonly ObjectExports _placed;
    private readonly ObjectExports _exports;
    private readonly Dictionary<BunkerDirection, ulong> _archetypes;
    private readonly ulong[] _animations;

    private HiddenBunkerCatalog(ReplicationContext replication, MapPaths paths, HiddenBunker bunker)
    {
        _replication = replication;
        _bunker = bunker;
        Relay = paths.MapObject(paths.Level(bunker.Relay.Cell), bunker.Relay.Actor);
        _placed = paths.Exports();
        List<StaticObjectExport> records = [];
        _archetypes = Enum.GetValues<BunkerDirection>().ToDictionary(direction => direction, direction => Export(HiddenBunkerClasses.Antenna(direction).Archetype));
        _animations =
        [
            .. new[] { bunker.Request.AnimationContainer, bunker.Activation.AnimationContainer }.OfType<string>().Distinct(StringComparer.Ordinal)
                .Select(container => Export($"{container}.{container[(container.LastIndexOf('/') + 1)..]}")),
        ];
        _exports = new ObjectExports(records);
        return;

        // An object path exported by name: its package, then the object in it. The client loads it.
        ulong Export(string path)
        {
            int dot = path.LastIndexOf('.');
            ulong package = FirstExportGuid + (2 * (ulong)records.Count);
            records.Add(new StaticObjectExport(package, 0, path[..dot], 0, false));
            ulong exported = FirstExportGuid + (2 * (ulong)records.Count);
            records.Add(new StaticObjectExport(exported, package, path[(dot + 1)..], 0, false));
            return exported;
        }
    }

    /// <summary>Id of the relay.</summary>
    private ulong Relay { get; }

    /// <summary>Level that places the relay.</summary>
    public string RelayCell => _bunker.Relay.Cell;

    /// <summary>The devices of a map.</summary>
    /// <param name="replication">Replication context (knows the interaction and antenna-state enums).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>The devices, or null on a map without a Hidden Bunker.</returns>
    public static HiddenBunkerCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        return map.HiddenBunker is { } bunker ? new HiddenBunkerCatalog(replication, paths, bunker) : null;
    }

    /// <summary>Id of an interaction of an antenna.</summary>
    /// <param name="antenna">Index of the antenna.</param>
    /// <param name="role">What the interaction does.</param>
    /// <returns>The id.</returns>
    public static ulong Interaction(int antenna, BunkerAntennaRole role) => Guid(antenna) + 2 + (2 * (ulong)role);

    /// <summary>What an interaction id names.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <param name="states">The raid's bunker, or null when it has none.</param>
    /// <returns>The antenna's index and what the interaction does, or null when it is none of an antenna.</returns>
    public static (int Antenna, BunkerAntennaRole Role)? Find(ulong interaction, HiddenBunkerStates? states)
    {
        for (int antenna = 0; antenna < (states?.Antennas.Count ?? 0); antenna++)
        {
            foreach (BunkerAntennaRole role in s_roles)
            {
                if (Interaction(antenna, role) == interaction)
                {
                    return (antenna, role);
                }
            }
        }

        return null;
    }

    /// <summary>Exports the class default an antenna is spawned from and the animation sets of its interactions.</summary>
    /// <param name="direction">The antenna's direction.</param>
    /// <returns>The bunches.</returns>
    public IReadOnlyList<ChannelBunch> ExportBunches(BunkerDirection direction) =>
        [.. _animations.Prepend(_archetypes[direction]).Select(guid => Bunches.Exports(_exports, [guid]))];

    /// <summary>Spawns an antenna with its state.</summary>
    /// <param name="index">Its index.</param>
    /// <param name="antenna">The antenna.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch OpenBunch(int index, BunkerAntenna antenna, int channel, int sequence)
    {
        ArgumentNullException.ThrowIfNull(antenna);
        BunkerAntennaSpot spot = antenna.Spot;
        Dictionary<string, object?> values = Values(antenna);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        ActorSpawn spawn = new(Guid(index), _archetypes[spot.Direction], 0, spot.Location, spot.Rotation);
        return new ActorInitialization(spawn, null, [_replication.Encode(HiddenBunkerClasses.AntennaClass, values)]).ToBunch(channel, sequence, []);
    }

    /// <summary>Names the interactions of a spawned antenna.</summary>
    /// <param name="index">Its index.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch ComponentExportBunch(int index)
    {
        StableSubobjectExport[] components = [.. s_roles.Select(role => new StableSubobjectExport(Interaction(index, role), Guid(index), Component(role), 0))];
        return Bunches.Exports(new ObjectExports([new DynamicActorExport(Guid(index)), .. components]), [.. components.Select(component => component.Guid)]);
    }

    /// <summary>Sends both interactions of a spawned antenna: their state, type and hold time.</summary>
    /// <param name="index">Its index.</param>
    /// <param name="antenna">The antenna.</param>
    /// <param name="channel">Channel index.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch InteractionBunch(int index, BunkerAntenna antenna, int channel)
    {
        ArgumentNullException.ThrowIfNull(antenna);
        StableSubobjectContent[] components = [.. s_roles.Select(Content)];
        return Bunches.Actor(channel, writer => Array.ForEach(components, component => component.Write(writer)));

        StableSubobjectContent Content(BunkerAntennaRole role)
        {
            BunkerInteraction shared = Shared(role);
            Dictionary<string, object?> values = InteractionValues(antenna, role);
            values[PropertyNames.InteractionType] = (ulong)shared.Type;
            values[PropertyNames.HoldDuration] = (float)shared.HoldSeconds;
            return new StableSubobjectContent(Interaction(index, role), _replication.Encode(MultiProbeClasses.InteractionClass, values));
        }
    }

    /// <summary>Updates an open antenna channel with what changed.</summary>
    /// <param name="index">The antenna's index.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="previous">The antenna as the client has it.</param>
    /// <param name="antenna">The same antenna now.</param>
    /// <returns>The bunch, or null when nothing the client sees changed.</returns>
    public ChannelBunch? UpdateBunch(int index, int channel, BunkerAntenna previous, BunkerAntenna antenna)
    {
        ArgumentNullException.ThrowIfNull(previous);
        ArgumentNullException.ThrowIfNull(antenna);
        Dictionary<string, object?> changes = Changes(Values(previous), Values(antenna));
        ActorContentBlock? actor = changes.Count == 0 ? null : _replication.Encode(HiddenBunkerClasses.AntennaClass, changes);
        StableSubobjectContent[] components =
        [
            .. from role in s_roles
               let values = Changes(InteractionValues(previous, role), InteractionValues(antenna, role))
               where values.Count != 0
               select new StableSubobjectContent(Interaction(index, role), _replication.Encode(MultiProbeClasses.InteractionClass, values)),
        ];

        return actor is null && components.Length == 0 ? null : Bunches.Actor(channel, writer =>
        {
            actor?.Write(writer);
            foreach (StableSubobjectContent component in components)
            {
                component.Write(writer);
            }
        });
    }

    /// <summary>Exports the relay (with its level).</summary>
    /// <returns>The bunch.</returns>
    public ChannelBunch RelayExportBunch() => Bunches.Exports(_placed, [Relay]);

    /// <summary>Opens the relay's channel: a lamp of it is lit for each antenna activated.</summary>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <param name="activations">Number of antennas activated.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch RelayOpenBunch(int channel, int sequence, int activations) => new StaticActorInitialization(new StaticActorReference(Relay),
    [
        _replication.Encode(HiddenBunkerClasses.RelayClass, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [PropertyNames.Activations] = activations,
        }),
    ]).ToBunch(channel, sequence);

    /// <summary>Updates the relay.</summary>
    /// <param name="channel">Channel index.</param>
    /// <param name="activations">Number of antennas activated.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch RelayUpdateBunch(int channel, int activations) =>
        Bunches.Actor(channel, _replication.Encode(HiddenBunkerClasses.RelayClass, new Dictionary<string, object?> { [PropertyNames.Activations] = activations }).Write);

    private static ulong Guid(int antenna) => FirstGuid + (GuidStride * (ulong)antenna);

    private static string Component(BunkerAntennaRole role) =>
        role == BunkerAntennaRole.Request ? HiddenBunkerClasses.RequestComponent : HiddenBunkerClasses.ActivationComponent;

    private static Dictionary<string, object?> Changes(Dictionary<string, object?> before, Dictionary<string, object?> now) =>
        now.Where(entry => !before.TryGetValue(entry.Key, out object? value) || !Equals(value, entry.Value)).ToDictionary();

    private static Dictionary<string, object?> Values(BunkerAntenna antenna) => new()
    {
        [PropertyNames.BunkerActivationState] = (ulong)antenna.State,
        [PropertyNames.StateChangeTimestamp] = antenna.ChangedAt,
    };

    // The replicated members of an interaction that change; the start of a hold while it runs.
    private Dictionary<string, object?> InteractionValues(BunkerAntenna antenna, BunkerAntennaRole role)
    {
        CurrentInteractionState state = antenna.Interaction(role);
        Dictionary<string, object?> values = new() { [PropertyNames.CurrentInteractionState] = (ulong)state };
        if (state == CurrentInteractionState.Ongoing && antenna.Hold is { } hold && Shared(role).Type == StandardInteractionType.Hold)
        {
            values[PropertyNames.InteractionServerHoldStartedTime] = Shared(role).HoldStartsAt(hold.PressedAt);
        }

        return values;
    }

    private BunkerInteraction Shared(BunkerAntennaRole role) => role == BunkerAntennaRole.Request ? _bunker.Request : _bunker.Activation;
}
