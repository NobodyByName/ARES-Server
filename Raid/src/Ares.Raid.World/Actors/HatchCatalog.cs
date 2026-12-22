using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>A raider hatch.</summary>
/// <param name="Index">Index in the map's hatches (<see cref="MapData.Hatches"/>).</param>
/// <param name="Guid">The hatch actor.</param>
/// <param name="Unlock">The interaction that unlocks it.</param>
/// <param name="Mesh">The mesh its interactions are attached to.</param>
/// <param name="Extraction">The interaction that leaves the raid through it.</param>
/// <param name="Placement">Where it stands.</param>
public sealed record Hatch(int Index, ulong Guid, ulong Unlock, ulong Mesh, ulong Extraction, HatchPlacement Placement)
{
    /// <summary>Package of the level that places it, or null when the server spawns it at a marker.</summary>
    public string? Cell => Placement.Cell;
}

/// <summary>
/// The map's raider hatches. Most maps only mark where they go and the server spawns them, which a connection gets in four
/// steps: the class default, the data asset and the exit animation set are exported by path; the actor is spawned with its
/// state; its components are named; and its two interactions get theirs. A map whose levels place the hatches themselves
/// needs two: the interactions, named by their map path, and the exit animation set are exported; then the actor's channel
/// opens with its state and theirs.
/// </summary>
public sealed class HatchCatalog
{
    // Static ids of the exports and dynamic ids of the spawned hatches, whose components take the ids after theirs: clear
    // of the other static ranges, and between the ladders and the loot containers.
    private const ulong FirstExportGuid = 0x3B0001;
    private const ulong FirstGuid = 0x370000;
    private const ulong GuidStride = 8;

    private readonly ReplicationContext _replication;
    private readonly ExtractionHatch _hatch;
    private readonly ObjectExports _exports;
    private readonly ObjectExports _placed;
    private readonly ulong _archetype;
    private readonly Dictionary<string, ulong> _dataAssets;

    /// <summary>Names the hatches.</summary>
    /// <param name="replication">Replication context (knows the extraction, interaction-state and interaction-type enums).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data: its hatches.</param>
    /// <param name="keys">Resolves the items that unlock a hatch.</param>
    /// <exception cref="WorldPreparationException">The map has hatches and an unlock item's class is not in the catalogue.</exception>
    public HatchCatalog(ReplicationContext replication, MapPaths paths, MapData map, UnlockKeys keys)
    {
        _replication = replication ?? throw new ArgumentNullException(nameof(replication));
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(keys);
        _hatch = map.ExtractionHatch;
        Keys = map.Hatches.IsEmpty ? [] : keys.Of(_hatch.UnlockItems, "A raider hatch");
        List<StaticObjectExport> records = [];
        _archetype = Export(HatchClasses.Blueprint.Archetype);
        ExitAnimation = _hatch.Extract.AnimationContainer is { } container ? Export($"{container}.{container[(container.LastIndexOf('/') + 1)..]}") : 0;
        _dataAssets = map.Hatches.Where(placement => placement.Cell is null).Select(placement => placement.DataAsset).Distinct().ToDictionary(asset => asset, Export);
        Hatches = [.. map.Hatches.Select((placement, index) => placement.Cell is { } cell ? Placed(index, placement, paths.Level(cell)) : Spawned(index, placement))];
        _exports = new ObjectExports(records);
        _placed = paths.Exports();
        return;

        static Hatch Spawned(int index, HatchPlacement placement)
        {
            ulong actor = FirstGuid + (GuidStride * (ulong)index);
            return new Hatch(index, actor, actor + 2, actor + 4, actor + 6, placement);
        }

        Hatch Placed(int index, HatchPlacement placement, ulong level)
        {
            ulong actor = paths.MapObject(level, placement.Actor);
            return new Hatch(index, actor, paths.MapObject(actor, HatchClasses.UnlockComponent), paths.MapObject(actor, HatchClasses.MeshComponent),
                paths.MapObject(actor, HatchClasses.ExtractionComponent), placement);
        }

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

    /// <summary>All hatches.</summary>
    public IReadOnlyList<Hatch> Hatches { get; }

    /// <summary>The items that unlock a hatch.</summary>
    public IReadOnlyList<DoorKey> Keys { get; }

    /// <summary>Id of the animation set the extraction interaction plays, or 0 when it has none.</summary>
    public ulong ExitAnimation { get; }

    /// <summary>The hatch an interaction belongs to.</summary>
    /// <param name="interaction">Id of its unlock or extraction interaction.</param>
    /// <returns>The hatch, or null.</returns>
    public Hatch? ByInteraction(ulong interaction) => Hatches.FirstOrDefault(hatch => hatch.Unlock == interaction || hatch.Extraction == interaction);

    /// <summary>
    /// Exports what the hatch's channel names: the class default and data asset of a spawned one, the interactions of a
    /// placed one, and the exit animation set.
    /// </summary>
    /// <param name="hatch">The hatch.</param>
    /// <returns>The bunches.</returns>
    public IReadOnlyList<ChannelBunch> ExportBunches(Hatch hatch)
    {
        ArgumentNullException.ThrowIfNull(hatch);
        IEnumerable<ChannelBunch> named = hatch.Cell is null
            ? ((ulong[])[_archetype, _dataAssets[hatch.Placement.DataAsset]]).Select(guid => Bunches.Exports(_exports, [guid]))
            : ((ulong[])[hatch.Unlock, hatch.Extraction]).Select(guid => Bunches.Exports(_placed, [guid]));
        return ExitAnimation == 0 ? [.. named] : [.. named, Bunches.Exports(_exports, [ExitAnimation])];
    }

    /// <summary>
    /// Opens the hatch's channel with its state: spawns the actor at its marker, or finds the one its level placed, with the
    /// state of its interactions too.
    /// </summary>
    /// <param name="hatch">The hatch.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <param name="state">Its state.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch OpenBunch(Hatch hatch, int channel, int sequence, HatchState state)
    {
        ArgumentNullException.ThrowIfNull(hatch);
        Dictionary<string, object?> values = new()
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [PropertyNames.CanExtract] = true,
            [PropertyNames.IsEnabled] = true,
            [PropertyNames.State] = (ulong)state.State,
            [PropertyNames.StateChangeTimestamp] = state.ChangedAt,
        };
        if (hatch.Cell is not null)
        {
            return new StaticActorInitialization(new StaticActorReference(hatch.Guid), [_replication.Encode(HatchClasses.ActorClass, values)])
            {
                Components =
                [
                    new StaticSubobjectContent(hatch.Unlock, Interaction(state.Unlock, _hatch.Unlock)),
                    new StaticSubobjectContent(hatch.Extraction, Interaction(state.Extract, _hatch.Extract)),
                ],
            }.ToBunch(channel, sequence);
        }

        // The level says where a placed hatch is and which data asset it has; a spawned one is told.
        ulong dataAsset = _dataAssets[hatch.Placement.DataAsset];
        values[PropertyNames.ReplicatedMovement] = new RepMovement(hatch.Placement.Location, hatch.Placement.Rotation);
        values[PropertyNames.MyRepCollisionEnabled] = HatchClasses.CollisionEnabled;
        values[PropertyNames.ExtractionDataAsset] = dataAsset;
        ActorContentBlock actor = _replication.Encode(HatchClasses.ActorClass, values, new Dictionary<ulong, string> { [dataAsset] = HatchClasses.DataAssetClass });
        ActorSpawn spawn = new(hatch.Guid, _archetype, 0, hatch.Placement.Location, hatch.Placement.Rotation);
        return new ActorInitialization(spawn, null, [actor]).ToBunch(channel, sequence, [dataAsset]);
    }

    /// <summary>Names the interactions of a spawned hatch and the mesh they are attached to.</summary>
    /// <param name="hatch">The hatch.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch ComponentExportBunch(Hatch hatch)
    {
        ArgumentNullException.ThrowIfNull(hatch);
        ObjectExports exports = new([
            new DynamicActorExport(hatch.Guid),
            new StableSubobjectExport(hatch.Unlock, hatch.Guid, HatchClasses.UnlockComponent, 0),
            new StableSubobjectExport(hatch.Mesh, hatch.Guid, HatchClasses.MeshComponent, 0),
            new StableSubobjectExport(hatch.Extraction, hatch.Guid, HatchClasses.ExtractionComponent, 0),
        ]);
        return Bunches.Exports(exports, [hatch.Unlock, hatch.Mesh, hatch.Extraction]);
    }

    /// <summary>Sends both interactions of a spawned hatch: attached to the mesh, with their state, type and hold time.</summary>
    /// <param name="hatch">The hatch.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="state">Its state.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch InteractionBunch(Hatch hatch, int channel, HatchState state)
    {
        ArgumentNullException.ThrowIfNull(hatch);
        StableSubobjectContent unlock = new(hatch.Unlock, Interaction(state.Unlock, _hatch.Unlock, hatch.Mesh));
        StableSubobjectContent extract = new(hatch.Extraction, Interaction(state.Extract, _hatch.Extract, hatch.Mesh));
        return Bunches.Actor(channel, writer =>
        {
            unlock.Write(writer);
            extract.Write(writer);
        });
    }

    /// <summary>Updates an open hatch channel with what changed between two states.</summary>
    /// <param name="hatch">The hatch.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="previous">The state the client has.</param>
    /// <param name="state">The new state.</param>
    /// <returns>The bunch, or null when nothing the client sees changed.</returns>
    public ChannelBunch? UpdateBunch(Hatch hatch, int channel, HatchState previous, HatchState state)
    {
        ArgumentNullException.ThrowIfNull(hatch);
        ActorContentBlock? actor = (previous.State, previous.ChangedAt).Equals((state.State, state.ChangedAt)) ? null
            : _replication.Encode(HatchClasses.ActorClass, new Dictionary<string, object?>
            {
                [PropertyNames.State] = (ulong)state.State,
                [PropertyNames.StateChangeTimestamp] = state.ChangedAt,
            });
        List<Action<BitWriter>> components = [];
        Add(hatch.Unlock, previous.Unlock, state.Unlock);
        Add(hatch.Extraction, previous.Extract, state.Extract);
        if (actor is null && components.Count == 0)
        {
            return null;
        }

        return Bunches.Actor(channel, writer =>
        {
            actor?.Write(writer);
            components.ForEach(write => write(writer));
        });

        void Add(ulong interaction, CurrentInteractionState was, CurrentInteractionState current)
        {
            if (was == current)
            {
                return;
            }

            ActorContentBlock content = _replication.Encode(HatchClasses.InteractionClass,
                new Dictionary<string, object?> { [PropertyNames.CurrentInteractionState] = (ulong)current });
            components.Add(hatch.Cell is null ? new StableSubobjectContent(interaction, content).Write : new StaticSubobjectContent(interaction, content).Write);
        }
    }

    // An interaction as the server sets it up: its state, type and hold time, and for a spawned hatch the mesh it is attached to.
    private ActorContentBlock Interaction(CurrentInteractionState state, HatchInteraction interaction, ulong? mesh = null)
    {
        Dictionary<string, object?> values = new()
        {
            [PropertyNames.CurrentInteractionState] = (ulong)state,
            [PropertyNames.InteractionType] = (ulong)(interaction.HoldSeconds > 0 ? StandardInteractionType.Hold : StandardInteractionType.Press),
            [PropertyNames.HoldDuration] = (float)interaction.HoldSeconds,
        };
        if (mesh is not { } parent)
        {
            return _replication.Encode(HatchClasses.InteractionClass, values);
        }

        values[PropertyNames.AttachParent] = parent;
        return _replication.Encode(HatchClasses.InteractionClass, values, new Dictionary<ulong, string> { [parent] = HatchClasses.MeshClass });
    }
}
