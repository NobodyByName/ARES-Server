using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>A raider hatch the server spawns.</summary>
/// <param name="Index">Index in the map's hatches (<see cref="MapData.Hatches"/>).</param>
/// <param name="Guid">The hatch actor (dynamic id); its components take the ids after it.</param>
/// <param name="DataAsset">Static id of its extraction data asset.</param>
/// <param name="Placement">Where it stands.</param>
public sealed record Hatch(int Index, ulong Guid, ulong DataAsset, HatchPlacement Placement)
{
    /// <summary>The interaction that unlocks it.</summary>
    public ulong Unlock => Guid + 2;

    /// <summary>The mesh its interactions are attached to.</summary>
    public ulong Mesh => Guid + 4;

    /// <summary>The interaction that leaves the raid through it.</summary>
    public ulong Extraction => Guid + 6;
}

/// <summary>
/// The map's raider hatches. No level places them: the server spawns one at each hatch marker. A connection gets them
/// in four steps: the class default, the data asset and the exit animation set are exported by path; the actor is
/// spawned with its state; its components are named; and its two interactions get theirs.
/// </summary>
public sealed class HatchCatalog
{
    // Static ids of the exports and dynamic ids of the hatches: clear of the other static ranges, and between the
    // ladders and the loot containers.
    private const ulong FirstExportGuid = 0x3B0001;
    private const ulong FirstGuid = 0x370000;
    private const ulong GuidStride = 8;

    private readonly ReplicationContext _replication;
    private readonly ExtractionHatch _hatch;
    private readonly ObjectExports _exports;
    private readonly ulong _archetype;

    /// <summary>Names the hatches.</summary>
    /// <param name="replication">Replication context (knows the extraction, interaction-state and interaction-type enums).</param>
    /// <param name="map">The map's data: its hatches.</param>
    /// <param name="keys">Resolves the items that unlock a hatch.</param>
    /// <exception cref="WorldPreparationException">The map has hatches and an unlock item's class is not in the catalogue.</exception>
    public HatchCatalog(ReplicationContext replication, MapData map, UnlockKeys keys)
    {
        _replication = replication ?? throw new ArgumentNullException(nameof(replication));
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(keys);
        _hatch = map.ExtractionHatch;
        Keys = map.Hatches.IsEmpty ? [] : keys.Of(_hatch.UnlockItems, "A raider hatch");
        List<StaticObjectExport> records = [];
        _archetype = Export(HatchClasses.Blueprint.Archetype);
        ExitAnimation = _hatch.Extract.AnimationContainer is { } container ? Export($"{container}.{container[(container.LastIndexOf('/') + 1)..]}") : 0;
        Hatches = [.. map.Hatches.Select((placement, index) => new Hatch(index, FirstGuid + (GuidStride * (ulong)index), Export(placement.DataAsset), placement))];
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

    /// <summary>Exports the class default, the hatch's data asset and the exit animation set.</summary>
    /// <param name="hatch">The hatch.</param>
    /// <returns>The bunches.</returns>
    public IReadOnlyList<ChannelBunch> ExportBunches(Hatch hatch)
    {
        ArgumentNullException.ThrowIfNull(hatch);
        return [.. ((ulong[])[_archetype, hatch.DataAsset, ExitAnimation]).Where(guid => guid != 0).Select(guid => Bunches.Exports(_exports, [guid]))];
    }

    /// <summary>Opens the hatch's channel: spawns the actor at its marker with its state.</summary>
    /// <param name="hatch">The hatch.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <param name="state">Its state.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch OpenBunch(Hatch hatch, int channel, int sequence, HatchState state)
    {
        ArgumentNullException.ThrowIfNull(hatch);
        ActorContentBlock actor = _replication.Encode(HatchClasses.ActorClass, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [PropertyNames.ReplicatedMovement] = new RepMovement(hatch.Placement.Location, hatch.Placement.Rotation),
            [PropertyNames.MyRepCollisionEnabled] = HatchClasses.CollisionEnabled,
            [PropertyNames.CanExtract] = true,
            [PropertyNames.ExtractionDataAsset] = hatch.DataAsset,
            [PropertyNames.IsEnabled] = true,
            [PropertyNames.State] = (ulong)state.State,
            [PropertyNames.StateChangeTimestamp] = state.ChangedAt,
        }, new Dictionary<ulong, string> { [hatch.DataAsset] = HatchClasses.DataAssetClass });
        ActorSpawn spawn = new(hatch.Guid, _archetype, 0, hatch.Placement.Location, hatch.Placement.Rotation);
        return new ActorInitialization(spawn, null, [actor]).ToBunch(channel, sequence, [hatch.DataAsset]);
    }

    /// <summary>Names the hatch's interactions and the mesh they are attached to.</summary>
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

    /// <summary>Sends both interactions: attached to the mesh, with their state, type and hold time.</summary>
    /// <param name="hatch">The hatch.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="state">Its state.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch InteractionBunch(Hatch hatch, int channel, HatchState state)
    {
        ArgumentNullException.ThrowIfNull(hatch);
        StableSubobjectContent unlock = new(hatch.Unlock, Interaction(state.Unlock, _hatch.Unlock));
        StableSubobjectContent extract = new(hatch.Extraction, Interaction(state.Extract, _hatch.Extract));
        return Bunches.Actor(channel, writer =>
        {
            unlock.Write(writer);
            extract.Write(writer);
        });

        ActorContentBlock Interaction(CurrentInteractionState current, HatchInteraction interaction) => _replication.Encode(HatchClasses.InteractionClass, new Dictionary<string, object?>
        {
            [PropertyNames.AttachParent] = hatch.Mesh,
            [PropertyNames.CurrentInteractionState] = (ulong)current,
            [PropertyNames.InteractionType] = (ulong)(interaction.HoldSeconds > 0 ? StandardInteractionType.Hold : StandardInteractionType.Press),
            [PropertyNames.HoldDuration] = (float)interaction.HoldSeconds,
        }, new Dictionary<ulong, string> { [hatch.Mesh] = HatchClasses.MeshClass });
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
        List<StableSubobjectContent> components = [];
        Add(hatch.Unlock, previous.Unlock, state.Unlock);
        Add(hatch.Extraction, previous.Extract, state.Extract);
        if (actor is null && components.Count == 0)
        {
            return null;
        }

        return Bunches.Actor(channel, writer =>
        {
            actor?.Write(writer);
            foreach (StableSubobjectContent component in components)
            {
                component.Write(writer);
            }
        });

        void Add(ulong interaction, CurrentInteractionState was, CurrentInteractionState current)
        {
            if (was != current)
            {
                components.Add(new StableSubobjectContent(interaction, _replication.Encode(HatchClasses.InteractionClass,
                    new Dictionary<string, object?> { [PropertyNames.CurrentInteractionState] = (ulong)current })));
            }
        }
    }
}
