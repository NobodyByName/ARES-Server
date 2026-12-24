using Ares.Common.GameData;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>A Harvester's core as one player sees it.</summary>
/// <param name="Core">The core.</param>
/// <param name="First">Its first container.</param>
/// <param name="Second">Its second container.</param>
/// <param name="Third">Its third container.</param>
/// <param name="Open">The container this player has open and its id among their containers, or null.</param>
public readonly record struct HarvesterCoreShown(
    HarvesterCoreView Core,
    HarvesterCoreLootState First,
    HarvesterCoreLootState Second,
    HarvesterCoreLootState Third,
    (int Container, int ItemContainer)? Open = null)
{
    /// <summary>What the player sees of the search of a container.</summary>
    /// <param name="container">Container index.</param>
    /// <returns>The view.</returns>
    public LootView Search(int container) => (container switch
    {
        0 => First,
        1 => Second,
        _ => Third,
    }).Search(Core.State == HarvesterCoreState.Open, Open is { } open && open.Container == container ? open.ItemContainer : null);
}

/// <summary>
/// The core of the map's Harvester as clients get it. The map places it: the core and its components are named by their map
/// paths, and its channel opens with its state.
/// </summary>
public sealed class HarvesterCoreCatalog : IPlacedDevices<HarvesterCoreShown>
{
    private readonly ReplicationContext _replication;
    private readonly ulong _actor;
    private readonly ObjectExports _exports;
    private readonly (ulong Search, ulong Items)[] _containers;

    /// <summary>The core of a Harvester.</summary>
    /// <param name="replication">Replication context (knows the interaction and core enums).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="harvester">The Harvester.</param>
    public HarvesterCoreCatalog(ReplicationContext replication, MapPaths paths, Harvester harvester)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(harvester);
        _replication = replication;
        Cell = harvester.Cell;
        _actor = paths.MapObject(paths.Level(harvester.Cell), harvester.Core.Actor);
        _containers = [.. harvester.Core.Containers.Select(container => (paths.MapObject(_actor, container.Interaction), paths.MapObject(_actor, container.Container)))];
        _exports = paths.Exports();
    }

    /// <summary>Package of the level the core is in.</summary>
    public string Cell { get; }

    /// <summary>Id of the search interaction of a container.</summary>
    /// <param name="container">Container index.</param>
    /// <returns>The id.</returns>
    public ulong Interaction(int container) => _containers[container].Search;

    /// <summary>The container an interaction id belongs to.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <returns>Its index, or null when it is none of the core's.</returns>
    public int? Find(ulong interaction) => Array.FindIndex(_containers, container => container.Search == interaction) is >= 0 and var container ? container : null;

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches(int device) => [Bunches.Exports(_exports, [_actor, .. _containers.SelectMany(container => (ulong[])[container.Search, container.Items])])];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, HarvesterCoreShown state)
    {
        Dictionary<string, object?> values = Values(state.Core);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        return new StaticActorInitialization(new StaticActorReference(_actor), [_replication.Encode(HarvesterCoreClasses.CoreClass, values)])
        {
            Components = [.. Components(null, state)],
        }.ToBunch(channel, sequence);
    }

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int device, int channel, HarvesterCoreShown previous, HarvesterCoreShown state)
    {
        ActorContentBlock? actor = previous.Core == state.Core ? null : _replication.Encode(HarvesterCoreClasses.CoreClass, Values(state.Core));
        StaticSubobjectContent[] components = [.. Components(previous, state)];
        return Bunches.Actor(channel, writer =>
        {
            actor?.Write(writer);
            Array.ForEach(components, component => component.Write(writer));
        });
    }

    private static Dictionary<string, object?> Values(HarvesterCoreView core) => new()
    {
        [PropertyNames.CoreState] = (ulong)core.State,
        [PropertyNames.VentingHeatAmount] = core.Heat,
        [PropertyNames.HeatBaseline] = core.Baseline,
    };

    // The searches that differ from what a client shows, or all of them for a client that has none yet.
    private IEnumerable<StaticSubobjectContent> Components(HarvesterCoreShown? shown, HarvesterCoreShown state)
    {
        for (int container = 0; container < _containers.Length; container++)
        {
            LootView now = state.Search(container);
            LootView? last = shown?.Search(container);
            if (now == last)
            {
                continue;
            }

            yield return new StaticSubobjectContent(_containers[container].Search,
                _replication.Encode(HarvesterClasses.SearchClass, LootSearchValues.Interaction(now, last, holdsEverySearch: false)));
            if (LootSearchValues.ItemContainer(now, last) is { Count: > 0 } items)
            {
                yield return new StaticSubobjectContent(_containers[container].Items, _replication.Encode(HarvesterClasses.ContainerClass, items));
            }
        }
    }
}

/// <summary>How clients get the core of the map's Harvester, its boxes and its weak points.</summary>
/// <param name="Core">The core.</param>
/// <param name="Boxes">Its boxes for power cells.</param>
/// <param name="WeakPoints">Its weak points.</param>
public sealed record HarvesterCoreCatalogs(HarvesterCoreCatalog Core, HarvesterBoxCatalog Boxes, HarvesterWeakPointCatalog WeakPoints)
{
    /// <summary>The core of a map.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>The core, or null on a map without a Harvester.</returns>
    /// <exception cref="InvalidDataException">The map has more than one Harvester.</exception>
    public static HarvesterCoreCatalogs? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(map);
        return map.Harvesters switch
        {
            [] => null,
            [Harvester harvester] => new HarvesterCoreCatalogs(new HarvesterCoreCatalog(replication, paths, harvester), new HarvesterBoxCatalog(replication, paths, harvester),
                new HarvesterWeakPointCatalog(replication, paths, harvester)),
            _ => throw new InvalidDataException($"{map.MapPackage} has more than one Harvester"),
        };
    }
}
