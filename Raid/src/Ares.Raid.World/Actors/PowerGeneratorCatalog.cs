using System.Collections.Immutable;
using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The map's generators as clients get them. The map places them: a generator, its drop box and both interactions are named
/// by their map paths, and its channel opens with its state. The object in a full box is a mesh, named by its asset path.
/// </summary>
public sealed class PowerGeneratorCatalog : IPlacedDevices<PowerGeneratorState>
{
    // Static ids of the meshes, after the carried objects' and before the ARCs'.
    private const ulong FirstExportGuid = 0x3DF001;

    private readonly ReplicationContext _replication;
    private readonly ImmutableArray<PowerGenerator> _generators;
    private readonly ObjectExports _placed;
    private readonly ObjectExports _meshExports;
    private readonly ulong[] _actors;
    private readonly ulong[] _boxes;
    private readonly ulong[] _meshes;
    private readonly ulong[][] _interactions;
    private readonly Dictionary<ulong, (int Generator, GeneratorUse Use)> _byInteraction = [];

    private PowerGeneratorCatalog(ReplicationContext replication, MapPaths paths, ImmutableArray<PowerGenerator> generators)
    {
        _replication = replication;
        _generators = generators;
        _actors = [.. generators.Select(generator => paths.MapObject(paths.Level(generator.Cell), generator.Actor))];
        _boxes = [.. _actors.Select(actor => paths.MapObject(actor, PowerGeneratorClasses.BoxComponent))];
        _interactions =
        [
            .. _actors.Select(actor => (ulong[])[paths.MapObject(actor, PowerGeneratorClasses.BoxInteraction), paths.MapObject(actor, PowerGeneratorClasses.SwitchInteraction)]),
        ];
        foreach ((int generator, ulong[] interactions) in _interactions.Index())
        {
            _byInteraction[interactions[(int)GeneratorUse.Box]] = (generator, GeneratorUse.Box);
            _byInteraction[interactions[(int)GeneratorUse.Switch]] = (generator, GeneratorUse.Switch);
        }

        _placed = paths.Exports();
        List<StaticObjectExport> records = [];
        Dictionary<string, ulong> meshes = generators.Select(generator => generator.Box.Mesh).Distinct(StringComparer.Ordinal).ToDictionary(path => path, Export, StringComparer.Ordinal);
        _meshes = [.. generators.Select(generator => meshes[generator.Box.Mesh])];
        _meshExports = new ObjectExports(records);
        return;

        // An asset exported by name: its package, then the object in it. The client loads it.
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

    /// <summary>The generators of a map.</summary>
    /// <param name="replication">Replication context (knows the interaction and generator enums, and the class of meshes).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>The generators, or null on a map without any.</returns>
    public static PowerGeneratorCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        return map.PowerGenerators.IsEmpty ? null : new PowerGeneratorCatalog(replication, paths, map.PowerGenerators);
    }

    /// <summary>Level that places a generator.</summary>
    /// <param name="generator">Generator index.</param>
    /// <returns>The level.</returns>
    public string Cell(int generator) => _generators[generator].Cell;

    /// <summary>Id of an interaction of a generator.</summary>
    /// <param name="generator">Generator index.</param>
    /// <param name="use">The box or the switch.</param>
    /// <returns>The id.</returns>
    public ulong Interaction(int generator, GeneratorUse use) => _interactions[generator][(int)use];

    /// <summary>What an interaction id belongs to.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <returns>The generator and what a player uses there, or null when it is none of a generator.</returns>
    public (int Generator, GeneratorUse Use)? Find(ulong interaction) => _byInteraction.TryGetValue(interaction, out (int, GeneratorUse) found) ? found : null;

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches(int device) =>
        [Bunches.Exports(_placed, [_boxes[device], .. _interactions[device]]), Bunches.Exports(_meshExports, [_meshes[device]])];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, PowerGeneratorState state)
    {
        Dictionary<string, object?> values = Values(state);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        return new StaticActorInitialization(new StaticActorReference(_actors[device]), [_replication.Encode(PowerGeneratorClasses.ActorClass, values)])
        {
            Components = [.. Components(device, null, state)],
        }.ToBunch(channel, sequence);
    }

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int device, int channel, PowerGeneratorState previous, PowerGeneratorState state)
    {
        ActorContentBlock? actor = previous.Full == state.Full && previous.Switch == state.Switch ? null : _replication.Encode(PowerGeneratorClasses.ActorClass, Values(state));
        StaticSubobjectContent[] components = [.. Components(device, previous, state)];
        return Bunches.Actor(channel, writer =>
        {
            actor?.Write(writer);
            Array.ForEach(components, component => component.Write(writer));
        });
    }

    // Filling the box is what enables the switch.
    private static Dictionary<string, object?> Values(PowerGeneratorState state) => new()
    {
        [PropertyNames.SwitchState] = (ulong)state.Switch,
        [PropertyNames.SwitchStateChangedTimestamp] = state.SwitchedAt,
        [PropertyNames.EnabledState] = (ulong)(state.Full ? GeneratorEnabledState.Enabled : GeneratorEnabledState.Disabled),
        [PropertyNames.EnabledStateChangedTimestamp] = state.FilledAt,
    };

    // Both interactions, and the box once it is full; an empty one sends nothing.
    private IEnumerable<StaticSubobjectContent> Components(int device, PowerGeneratorState? previous, PowerGeneratorState state)
    {
        if (state.Full && previous is not { Full: true })
        {
            ulong mesh = _meshes[device];
            yield return new StaticSubobjectContent(_boxes[device], _replication.Encode(DropBoxClasses.ComponentClass, new Dictionary<string, object?> { [PropertyNames.DroppedMesh] = mesh },
                new Dictionary<ulong, string> { [mesh] = CollisionObjectClasses.StaticMesh }));
        }

        yield return Interaction(device, GeneratorUse.Box, state);
        yield return Interaction(device, GeneratorUse.Switch, state);
    }

    // The state of an interaction, and the start of a hold while it runs.
    private StaticSubobjectContent Interaction(int device, GeneratorUse use, PowerGeneratorState state)
    {
        BunkerInteraction shared = _generators[device].Interaction(use);
        Dictionary<string, object?> values = new() { [PropertyNames.CurrentInteractionState] = (ulong)state.Interaction(use) };
        if (state.Hold is { } hold && hold.Use == use && shared.HoldSeconds > 0)
        {
            values[PropertyNames.InteractionServerHoldStartedTime] = shared.HoldStartsAt(hold.PressedAt);
        }

        return new StaticSubobjectContent(Interaction(device, use), _replication.Encode(MultiProbeClasses.InteractionClass, values));
    }
}
