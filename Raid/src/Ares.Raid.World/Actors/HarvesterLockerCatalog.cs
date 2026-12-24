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

/// <summary>A locker as one player sees it.</summary>
/// <param name="Shared">The locker.</param>
/// <param name="ItemContainer">Its id among the player's containers while they have it open, else null.</param>
public readonly record struct HarvesterLockerView(HarvesterLockerState Shared, int? ItemContainer = null);

/// <summary>What a player uses at a locker.</summary>
public enum LockerUse
{
    /// <summary>Its hatch, which they breach.</summary>
    Breach = 0,

    /// <summary>What is inside.</summary>
    Search = 1,
}

/// <summary>
/// The lockers in the map's Harvesters as clients get them. The map places them: a locker and its components are named by their
/// map paths, and its channel opens with its state.
/// </summary>
public sealed class HarvesterLockerCatalog : IPlacedDevices<HarvesterLockerView>
{
    private readonly ReplicationContext _replication;
    private readonly ObjectExports _exports;
    private readonly (string Cell, ulong Actor, ulong Breach, ulong Search, ulong Container, ulong LootState)[] _lockers;
    private readonly Dictionary<ulong, (int Locker, LockerUse Use)> _byInteraction = [];

    private HarvesterLockerCatalog(ReplicationContext replication, MapPaths paths, ImmutableArray<Harvester> harvesters)
    {
        _replication = replication;
        _lockers =
        [
            .. harvesters.SelectMany(harvester => harvester.Lockers.Select(locker =>
            {
                ulong actor = paths.MapObject(paths.Level(harvester.Cell), locker.Actor);
                return (harvester.Cell, actor, paths.MapObject(actor, HarvesterClasses.BreachInteraction), paths.MapObject(actor, HarvesterClasses.SearchInteraction),
                    paths.MapObject(actor, HarvesterClasses.Container), paths.MapObject(actor, HarvesterClasses.LootState));
            })),
        ];
        foreach ((int locker, (_, _, ulong breach, ulong search, _, _)) in _lockers.Index())
        {
            _byInteraction[breach] = (locker, LockerUse.Breach);
            _byInteraction[search] = (locker, LockerUse.Search);
        }

        _exports = paths.Exports();
    }

    /// <summary>The lockers of a map.</summary>
    /// <param name="replication">Replication context (knows the interaction and loot-state enums).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>The lockers, or null on a map without a Harvester.</returns>
    public static HarvesterLockerCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        return map.Harvesters.IsEmpty ? null : new HarvesterLockerCatalog(replication, paths, map.Harvesters);
    }

    /// <summary>Package of the level a locker is in.</summary>
    /// <param name="locker">Locker index.</param>
    /// <returns>The package.</returns>
    public string Cell(int locker) => _lockers[locker].Cell;

    /// <summary>Id of an interaction of a locker.</summary>
    /// <param name="locker">Locker index.</param>
    /// <param name="use">Its hatch or what is inside.</param>
    /// <returns>The id.</returns>
    public ulong Interaction(int locker, LockerUse use) => use == LockerUse.Breach ? _lockers[locker].Breach : _lockers[locker].Search;

    /// <summary>What an interaction id belongs to.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <returns>The locker and what a player uses there, or null when it is none of a locker.</returns>
    public (int Locker, LockerUse Use)? Find(ulong interaction) => _byInteraction.TryGetValue(interaction, out (int, LockerUse) found) ? found : null;

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches(int device)
    {
        (_, _, ulong breach, ulong search, ulong container, ulong lootState) = _lockers[device];
        return [Bunches.Exports(_exports, [breach, search, container, lootState])];
    }

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, HarvesterLockerView state) =>
        new StaticActorInitialization(new StaticActorReference(_lockers[device].Actor),
            [_replication.Encode(HarvesterClasses.LockerClass, new Dictionary<string, object?> { [PropertyNames.Role] = (ulong)NetRole.Authority, [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy })])
        {
            Components = [.. Components(device, null, state)],
        }.ToBunch(channel, sequence);

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int device, int channel, HarvesterLockerView previous, HarvesterLockerView state)
    {
        StaticSubobjectContent[] components = [.. Components(device, previous, state)];
        return Bunches.Actor(channel, writer => Array.ForEach(components, component => component.Write(writer)));
    }

    // The components of a locker that differ from what a client shows, or all of them for a client that has none yet.
    private IEnumerable<StaticSubobjectContent> Components(int device, HarvesterLockerView? shown, HarvesterLockerView view)
    {
        HarvesterLockerState state = view.Shared;
        if (shown is not { Shared: var before } || (before.Loot, before.ChangedAt) != (state.Loot, state.ChangedAt))
        {
            yield return new StaticSubobjectContent(_lockers[device].LootState, _replication.Encode(HarvesterClasses.LootStateClass, new Dictionary<string, object?>
            {
                [PropertyNames.LootState] = (ulong)state.Loot,
                [PropertyNames.StateChangeTimestamp] = state.ChangedAt,
            }));
        }

        yield return new StaticSubobjectContent(_lockers[device].Breach, _replication.Encode(MultiProbeClasses.InteractionClass, new Dictionary<string, object?>
        {
            [PropertyNames.CurrentInteractionState] = (ulong)state.Breach,
            [PropertyNames.InteractionServerHoldStartedTime] = state.Hold is { EndsAt: not null } hold ? hold.StartsAt : LootInteractions.NoHoldStartedTime,
            [PropertyNames.PersistedTime] = state.KeptSeconds,
        }));

        LootView now = state.Search(view.ItemContainer);
        LootView? last = shown?.Shared.Search(shown.Value.ItemContainer);
        yield return new StaticSubobjectContent(_lockers[device].Search, _replication.Encode(HarvesterClasses.SearchClass, LootSearchValues.Interaction(now, last, holdsEverySearch: false)));
        if (LootSearchValues.ItemContainer(now, last) is { Count: > 0 } items)
        {
            yield return new StaticSubobjectContent(_lockers[device].Container, _replication.Encode(HarvesterClasses.ContainerClass, items));
        }
    }
}
