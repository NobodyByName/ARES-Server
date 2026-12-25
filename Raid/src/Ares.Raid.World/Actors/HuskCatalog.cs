using System.Collections.Immutable;
using Ares.Common.GameData;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>A wreck as one player sees it.</summary>
/// <param name="Shared">The wreck.</param>
/// <param name="Container">Index of the container they have open, or null.</param>
/// <param name="ItemContainer">Its id among the player's containers while they have it open, else null.</param>
public readonly record struct HuskView(HuskState Shared, int? Container = null, int? ItemContainer = null);

/// <summary>What a player uses at a wreck.</summary>
/// <param name="Husk">Wreck index.</param>
/// <param name="Container">Index of the container they search, or null for the hatch they breach.</param>
public readonly record struct HuskTarget(int Husk, int? Container);

/// <summary>
/// The wrecks of ARCs as clients get them. The map places them: a wreck and its components are named by their map paths, and its
/// channel opens with its state. Until then a client offers both of its interactions, and neither does anything.
/// </summary>
public sealed class HuskCatalog : IPlacedDevices<HuskView>
{
    private const ulong FirstExportGuid = 0x3BD001;

    private readonly ReplicationContext _replication;
    private readonly ObjectExports _exports;
    private readonly ObjectExports _animationExports;
    private readonly Dictionary<string, ulong> _animations = new(StringComparer.Ordinal);
    private readonly Placed[] _husks;
    private readonly Dictionary<ulong, HuskTarget> _byInteraction = [];

    private HuskCatalog(ReplicationContext replication, MapPaths paths, Husks husks)
    {
        _replication = replication;
        _husks =
        [
            .. husks.Placed.Select(husk =>
            {
                HuskModel model = husks.Models[husk.Model];
                ulong actor = paths.MapObject(paths.Level(husk.Cell), husk.Actor);
                return new Placed(model, husk.Cell, actor, paths.MapObject(actor, HuskClasses.BreachInteraction), paths.MapObject(actor, HarvesterClasses.LootState),
                    [.. model.Containers.Select(entry => (paths.MapObject(actor, entry.Container.Interaction), paths.MapObject(actor, entry.Container.Container)))]);
            }),
        ];
        foreach ((int index, Placed husk) in _husks.Index())
        {
            _byInteraction[husk.Breach] = new HuskTarget(index, null);
            foreach ((int container, (ulong search, _)) in husk.Containers.Index())
            {
                _byInteraction[search] = new HuskTarget(index, container);
            }
        }

        NamedExports exports = new(FirstExportGuid);
        foreach (string animation in husks.Models.SelectMany(Animations))
        {
            // The map's data names the animations of a breach by their package, those of a search by their object path.
            _animations.TryAdd(animation, animation.Contains('.', StringComparison.Ordinal) ? exports.Add(animation) : exports.AddAsset(animation));
        }

        _exports = paths.Exports();
        _animationExports = exports.Build();
    }

    /// <summary>The wrecks of a map.</summary>
    /// <param name="replication">Replication context (knows the interaction and loot-state enums).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>The wrecks, or null on a map without any.</returns>
    public static HuskCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        return map.Husks is { } husks ? new HuskCatalog(replication, paths, husks) : null;
    }

    /// <summary>Package of the level a wreck is in.</summary>
    /// <param name="husk">Wreck index.</param>
    /// <returns>The package.</returns>
    public string Cell(int husk) => _husks[husk].Cell;

    /// <summary>Id of an interaction of a wreck.</summary>
    /// <param name="target">The wreck, and its container or its hatch.</param>
    /// <returns>The id.</returns>
    public ulong Interaction(HuskTarget target) => target.Container is { } container ? _husks[target.Husk].Containers[container].Search : _husks[target.Husk].Breach;

    /// <summary>What an interaction id belongs to.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <returns>The wreck and what a player uses there, or null when it is none of a wreck.</returns>
    public HuskTarget? Find(ulong interaction) => _byInteraction.TryGetValue(interaction, out HuskTarget found) ? found : null;

    /// <summary>Id of an animation set of the wrecks' interactions.</summary>
    /// <param name="container">The set as the map's data names it, or null for none.</param>
    /// <returns>The id, or 0 for none.</returns>
    public ulong Animation(string? container) => container is null ? 0 : _animations.GetValueOrDefault(container);

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches(int device)
    {
        Placed husk = _husks[device];
        return
        [
            .. Animations(husk.Model).Distinct().Select(animation => Bunches.Exports(_animationExports, [_animations[animation]])),

            // One each, as for doors: every name repeats the whole path, and all of them do not fit in one packet.
            .. ((ulong[])[husk.Breach, husk.LootState, .. husk.Containers.SelectMany(container => (ulong[])[container.Search, container.Items])])
                .Select(component => Bunches.Exports(_exports, [component])),
        ];
    }

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, HuskView state) =>
        new StaticActorInitialization(new StaticActorReference(_husks[device].Actor),
            [_replication.Encode(HuskClasses.HuskClass, new Dictionary<string, object?> { [PropertyNames.Role] = (ulong)NetRole.Authority, [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy })])
        {
            Components = [.. Components(_husks[device], null, state)],
        }.ToBunch(channel, sequence);

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int device, int channel, HuskView previous, HuskView state)
    {
        StaticSubobjectContent[] components = [.. Components(_husks[device], previous, state)];
        return Bunches.Actor(channel, writer => Array.ForEach(components, component => component.Write(writer)));
    }

    private static IEnumerable<string> Animations(HuskModel model) =>
        model.Containers.Select(container => container.Container.AnimationContainer).Prepend(model.Breach?.Interaction.AnimationContainer).OfType<string>();

    // The components of a wreck that differ from what a client shows, or all of them for a client that has none yet.
    private IEnumerable<StaticSubobjectContent> Components(Placed husk, HuskView? shown, HuskView view)
    {
        HuskState state = view.Shared;
        HuskState? before = shown?.Shared;
        if (before is null || (before.Loot, before.ChangedAt) != (state.Loot, state.ChangedAt))
        {
            yield return new StaticSubobjectContent(husk.LootState, _replication.Encode(HarvesterClasses.LootStateClass, new Dictionary<string, object?>
            {
                [PropertyNames.LootState] = (ulong)state.Loot,
                [PropertyNames.StateChangeTimestamp] = state.ChangedAt,
            }));
        }

        if (before is null || (before.Breach, before.Hold, before.KeptSeconds) != (state.Breach, state.Hold, state.KeptSeconds))
        {
            yield return new StaticSubobjectContent(husk.Breach, _replication.Encode(MultiProbeClasses.InteractionClass, new Dictionary<string, object?>
            {
                [PropertyNames.CurrentInteractionState] = (ulong)state.Breach,
                [PropertyNames.InteractionServerHoldStartedTime] = state.Hold?.StartsAt ?? LootInteractions.NoHoldStartedTime,
                [PropertyNames.PersistedTime] = state.KeptSeconds,
            }));
        }

        for (int container = 0; container < husk.Containers.Length; container++)
        {
            LootView now = Search(view, container);
            LootView? last = shown is { } old ? Search(old, container) : null;
            double kept = state.Containers[container].KeptSeconds;
            double keptBefore = before?.Containers[container].KeptSeconds ?? 0;
            if (now == last && kept.Equals(keptBefore))
            {
                continue;
            }

            Dictionary<string, object?> search = LootSearchValues.Interaction(now, last, husk.Model.Containers[container].HoldsEverySearch);
            if (!kept.Equals(keptBefore))
            {
                search[PropertyNames.PersistedTime] = kept;
            }

            yield return new StaticSubobjectContent(husk.Containers[container].Search, _replication.Encode(HarvesterClasses.SearchClass, search));
            if (LootSearchValues.ItemContainer(now, last) is { Count: > 0 } items)
            {
                yield return new StaticSubobjectContent(husk.Containers[container].Items, _replication.Encode(HarvesterClasses.ContainerClass, items));
            }
        }
    }

    private static LootView Search(HuskView view, int container) =>
        view.Shared.Containers[container].Shared.Search(view.Shared.Searchable, view.Container == container ? view.ItemContainer : null);

    private sealed record Placed(HuskModel Model, string Cell, ulong Actor, ulong Breach, ulong LootState, ImmutableArray<(ulong Search, ulong Items)> Containers);
}
