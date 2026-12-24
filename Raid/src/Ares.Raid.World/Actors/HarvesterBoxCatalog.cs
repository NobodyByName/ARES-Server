using System.Collections.Immutable;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The boxes for power cells in the map's Harvester as clients get them. The map places them: a box, the place for its cell and
/// both interactions are named by their map paths, and its channel opens with its state. The cell in a loaded box is a mesh,
/// named by its asset path.
/// </summary>
public sealed class HarvesterBoxCatalog : IPlacedDevices<HarvesterBoxView>
{
    // Static ids of the meshes, after that of the fire a dead ARC leaves and before the carried objects'.
    private const ulong FirstExportGuid = 0x3DD001;

    private readonly ReplicationContext _replication;
    private readonly ImmutableArray<HarvesterBox> _boxes;
    private readonly ObjectExports _placed;
    private readonly ObjectExports _meshExports;
    private readonly (ulong Actor, ulong Drop, ulong Mesh, ulong[] Interactions)[] _ids;
    private readonly Dictionary<ulong, (int Box, HarvesterBoxUse Use)> _byInteraction = [];

    /// <summary>The boxes of a Harvester.</summary>
    /// <param name="replication">Replication context (knows the interaction and box enums, and the class of meshes).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="harvester">The Harvester.</param>
    public HarvesterBoxCatalog(ReplicationContext replication, MapPaths paths, Harvester harvester)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(harvester);
        _replication = replication;
        Cell = harvester.Cell;
        _boxes = [.. harvester.Core.Sectors.Select(sector => sector.Box)];
        NamedExports meshes = new(FirstExportGuid);
        _ids =
        [
            .. _boxes.Select(box =>
            {
                ulong actor = paths.MapObject(paths.Level(harvester.Cell), box.Actor);
                return (actor, paths.MapObject(actor, HarvesterCoreClasses.DropComponent), meshes.Add(box.Drop.Mesh),
                    (ulong[])[paths.MapObject(actor, HarvesterCoreClasses.ButtonInteraction), paths.MapObject(actor, HarvesterCoreClasses.DropInteraction)]);
            }),
        ];
        foreach ((int box, (_, _, _, ulong[] interactions)) in _ids.Index())
        {
            _byInteraction[interactions[(int)HarvesterBoxUse.Hatch]] = (box, HarvesterBoxUse.Hatch);
            _byInteraction[interactions[(int)HarvesterBoxUse.Drop]] = (box, HarvesterBoxUse.Drop);
        }

        _placed = paths.Exports();
        _meshExports = meshes.Build();
    }

    /// <summary>Package of the level the boxes are in.</summary>
    public string Cell { get; }

    /// <summary>Id of an interaction of a box.</summary>
    /// <param name="box">Box index.</param>
    /// <param name="use">The hatch or the place for the cell.</param>
    /// <returns>The id.</returns>
    public ulong Interaction(int box, HarvesterBoxUse use) => _ids[box].Interactions[(int)use];

    /// <summary>What an interaction id belongs to.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <returns>The box and what a player uses there, or null when it is none of a box.</returns>
    public (int Box, HarvesterBoxUse Use)? Find(ulong interaction) => _byInteraction.TryGetValue(interaction, out (int, HarvesterBoxUse) found) ? found : null;

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches(int device) =>
        [Bunches.Exports(_placed, [_ids[device].Drop, .. _ids[device].Interactions]), Bunches.Exports(_meshExports, [_ids[device].Mesh])];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, HarvesterBoxView state)
    {
        Dictionary<string, object?> values = Values(state);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        return new StaticActorInitialization(new StaticActorReference(_ids[device].Actor), [_replication.Encode(HarvesterCoreClasses.BoxClass, values)])
        {
            Components = [.. Components(device, null, state)],
        }.ToBunch(channel, sequence);
    }

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int device, int channel, HarvesterBoxView previous, HarvesterBoxView state)
    {
        ActorContentBlock? actor = (previous.Hatch, previous.Loaded) == (state.Hatch, state.Loaded) ? null : _replication.Encode(HarvesterCoreClasses.BoxClass, Values(state));
        StaticSubobjectContent[] components = [.. Components(device, previous, state)];
        return Bunches.Actor(channel, writer =>
        {
            actor?.Write(writer);
            Array.ForEach(components, component => component.Write(writer));
        });
    }

    // Nothing locks a box in this raid.
    private static Dictionary<string, object?> Values(HarvesterBoxView state) => new()
    {
        [PropertyNames.State] = (ulong)state.Hatch,
        [PropertyNames.Locked] = false,
        [PropertyNames.Loaded] = state.Loaded,
    };

    // Both interactions, and the cell once the box has it; an empty box sends nothing of it.
    private IEnumerable<StaticSubobjectContent> Components(int device, HarvesterBoxView? previous, HarvesterBoxView state)
    {
        if (state.Loaded && previous is not { Loaded: true })
        {
            ulong mesh = _ids[device].Mesh;
            yield return new StaticSubobjectContent(_ids[device].Drop, _replication.Encode(DropBoxClasses.ComponentClass, new Dictionary<string, object?> { [PropertyNames.DroppedMesh] = mesh },
                new Dictionary<ulong, string> { [mesh] = CollisionObjectClasses.StaticMesh }));
        }

        yield return Interaction(device, HarvesterBoxUse.Hatch, state);
        yield return Interaction(device, HarvesterBoxUse.Drop, state);
    }

    // The state of an interaction, and the start of a hold while it runs.
    private StaticSubobjectContent Interaction(int device, HarvesterBoxUse use, HarvesterBoxView state)
    {
        BunkerInteraction shared = _boxes[device].Interaction(use);
        Dictionary<string, object?> values = new() { [PropertyNames.CurrentInteractionState] = (ulong)state.Interaction(use) };
        if (state.Hold is { } hold && hold.Use == use && shared.HoldSeconds > 0)
        {
            values[PropertyNames.InteractionServerHoldStartedTime] = shared.HoldStartsAt(hold.PressedAt);
        }

        return new StaticSubobjectContent(Interaction(device, use), _replication.Encode(MultiProbeClasses.InteractionClass, values));
    }
}
