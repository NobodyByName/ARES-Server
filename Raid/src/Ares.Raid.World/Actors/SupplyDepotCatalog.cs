using System.Collections.Immutable;
using Ares.Common.GameData;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>A supply depot as one player sees it.</summary>
/// <param name="Shared">The depot.</param>
/// <param name="ItemContainer">Its id among the player's containers while they have it open, else null.</param>
public readonly record struct SupplyDepotView(SupplyDepotState Shared, int? ItemContainer = null)
{
    /// <summary>What the player sees of the search.</summary>
    public LootView Search => Shared.Container.Search(Shared.Usable, ItemContainer);
}

/// <summary>What a player uses at a supply depot.</summary>
public enum SupplyDepotUse
{
    /// <summary>The hatch, which takes a crate.</summary>
    Deliver = 0,

    /// <summary>What is inside.</summary>
    Search = 1,
}

/// <summary>
/// The supply depots as clients get them. The map places them: a depot and its components are named by their map paths, and its
/// channel opens with its state. The hatch, the door, the lamps and their sounds follow it on the client.
/// </summary>
public sealed class SupplyDepotCatalog : IPlacedDevices<SupplyDepotView>
{
    // Static ids of the mesh of a crate and of the search's animations, between those of the wrecks and of the landed extractors.
    private const ulong FirstExportGuid = 0x3BD801;

    private readonly ReplicationContext _replication;
    private readonly SupplyDepots _depots;
    private readonly ObjectExports _placed;
    private readonly ObjectExports _assetExports;
    private readonly ImmutableArray<Ids> _ids;
    private readonly Dictionary<ulong, (int Depot, SupplyDepotUse Use)> _byInteraction = [];

    private SupplyDepotCatalog(ReplicationContext replication, MapPaths paths, SupplyDepots depots)
    {
        _replication = replication;
        _depots = depots;
        NamedExports assets = new(FirstExportGuid);
        _ids =
        [
            .. depots.Placed.Select(depot =>
            {
                ulong actor = paths.MapObject(paths.Level(depot.Cell), depot.Actor);
                return new Ids(actor, paths.MapObject(actor, SupplyDepotClasses.HatchComponent), paths.MapObject(actor, SupplyDepotClasses.DropInteraction),
                    paths.MapObject(actor, depots.Container.Interaction), paths.MapObject(actor, depots.Container.Container), assets.Add(depot.Hatch.Mesh));
            }),
        ];
        foreach ((int depot, Ids ids) in _ids.Index())
        {
            _byInteraction[ids.Deliver] = (depot, SupplyDepotUse.Deliver);
            _byInteraction[ids.Search] = (depot, SupplyDepotUse.Search);
        }

        Animation = depots.Container.AnimationContainer is { } animation ? assets.Add(animation) : 0;
        _placed = paths.Exports();
        _assetExports = assets.Build();
    }

    /// <summary>Id of the animation set of the search, or 0 for none.</summary>
    public ulong Animation { get; }

    /// <summary>The supply depots of a map.</summary>
    /// <param name="replication">Replication context (knows the interaction and hatch enums, and the class of meshes).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>The depots, or null on a map without any.</returns>
    public static SupplyDepotCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        return map.SupplyDepots is { } depots ? new SupplyDepotCatalog(replication, paths, depots) : null;
    }

    /// <summary>Level that places a depot.</summary>
    /// <param name="depot">Depot index.</param>
    /// <returns>The level.</returns>
    public string Cell(int depot) => _depots.Placed[depot].Cell;

    /// <summary>Id of an interaction of a depot.</summary>
    /// <param name="depot">Depot index.</param>
    /// <param name="use">What the player uses.</param>
    /// <returns>The id.</returns>
    public ulong Interaction(int depot, SupplyDepotUse use) => use == SupplyDepotUse.Deliver ? _ids[depot].Deliver : _ids[depot].Search;

    /// <summary>What an interaction id belongs to.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <returns>The depot and what a player uses there, or null when it is none of a depot.</returns>
    public (int Depot, SupplyDepotUse Use)? Find(ulong interaction) => _byInteraction.TryGetValue(interaction, out (int, SupplyDepotUse) found) ? found : null;

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches(int device)
    {
        Ids ids = _ids[device];
        ulong[] assets = Animation == 0 ? [ids.Mesh] : [ids.Mesh, Animation];
        return
        [
            // One each, as for doors: every name repeats the whole path, and all of them do not fit in one packet.
            .. assets.Select(asset => Bunches.Exports(_assetExports, [asset])),
            .. ((ulong[])[ids.Hatch, ids.Deliver, ids.Search, ids.Items]).Select(component => Bunches.Exports(_placed, [component])),
        ];
    }

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, SupplyDepotView state)
    {
        Dictionary<string, object?> values = Values(state.Shared);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        return new StaticActorInitialization(new StaticActorReference(_ids[device].Actor), [_replication.Encode(SupplyDepotClasses.DepotClass, values)])
        {
            Components = [.. Components(device, null, state)],
        }.ToBunch(channel, sequence);
    }

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int device, int channel, SupplyDepotView previous, SupplyDepotView state)
    {
        ActorContentBlock? actor = Shown(previous.Shared) == Shown(state.Shared) ? null : _replication.Encode(SupplyDepotClasses.DepotClass, Values(state.Shared));
        StaticSubobjectContent[] components = [.. Components(device, previous, state)];
        return Bunches.Actor(channel, writer =>
        {
            actor?.Write(writer);
            Array.ForEach(components, component => component.Write(writer));
        });
    }

    private static (SupplyHatchState, double, bool, bool) Shown(SupplyDepotState state) => (state.Hatch, state.ChangedAt, state.Stocked, state.DoorOpen);

    private static Dictionary<string, object?> Values(SupplyDepotState state) => new()
    {
        [PropertyNames.HatchState] = (ulong)state.Hatch,
        [PropertyNames.StateChangeTimestamp] = state.ChangedAt,
        [PropertyNames.ActivationLightsActive] = state.Stocked,
        [PropertyNames.IsLootDoorOpen] = state.DoorOpen,
    };

    // The components of a depot that differ from what a client shows, or all of them for a client that has none yet. An empty
    // hatch sends nothing at first.
    private IEnumerable<StaticSubobjectContent> Components(int device, SupplyDepotView? shown, SupplyDepotView view)
    {
        Ids ids = _ids[device];
        SupplyDepotState state = view.Shared;
        if (state.Crate != (shown?.Shared.Crate ?? false))
        {
            yield return new StaticSubobjectContent(ids.Hatch, _replication.Encode(DropBoxClasses.ComponentClass,
                new Dictionary<string, object?> { [PropertyNames.DroppedMesh] = state.Crate ? ids.Mesh : 0UL }, new Dictionary<ulong, string> { [ids.Mesh] = CollisionObjectClasses.StaticMesh }));
        }

        if (shown is not { Shared: var before } || (before.Delivery, before.Hold) != (state.Delivery, state.Hold))
        {
            yield return new StaticSubobjectContent(ids.Deliver, _replication.Encode(MultiProbeClasses.InteractionClass, new Dictionary<string, object?>
            {
                [PropertyNames.CurrentInteractionState] = (ulong)state.Delivery,
                [PropertyNames.InteractionServerHoldStartedTime] = state.Hold is { } hold && _depots.Placed[device].Hatch.Interaction.HoldSeconds > 0
                    ? hold.StartsAt
                    : LootInteractions.NoHoldStartedTime,
            }));
        }

        LootView now = view.Search;
        LootView? last = shown?.Search;
        if (now == last)
        {
            yield break;
        }

        yield return new StaticSubobjectContent(ids.Search,
            _replication.Encode(LootContainerBlueprintMembers.InteractionClassPath, LootSearchValues.Interaction(now, last, holdsEverySearch: false)));
        if (LootSearchValues.ItemContainer(now, last) is { Count: > 0 } items)
        {
            yield return new StaticSubobjectContent(ids.Items, _replication.Encode(LootContainerBlueprintMembers.ItemContainerClassPath, items));
        }
    }

    private readonly record struct Ids(ulong Actor, ulong Hatch, ulong Deliver, ulong Search, ulong Items, ulong Mesh);
}
