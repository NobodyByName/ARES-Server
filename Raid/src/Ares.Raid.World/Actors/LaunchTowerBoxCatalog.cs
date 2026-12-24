using Ares.Common.GameData;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>The box of a launch tower as one player sees it.</summary>
/// <param name="Box">The box.</param>
/// <param name="ItemContainer">Its id among the player's containers while they have it open, else null.</param>
public readonly record struct TowerBoxShown(TowerBoxView Box, int? ItemContainer = null)
{
    /// <summary>What the player sees of the search.</summary>
    public LootView Search => Box.Container.Search(Box.Open, ItemContainer);
}

/// <summary>What a player uses at the box of a launch tower.</summary>
public enum TowerBoxUse
{
    /// <summary>The interaction that turns it on.</summary>
    Unlock = 0,

    /// <summary>What is inside.</summary>
    Search = 1,
}

/// <summary>
/// The boxes on the launch towers as clients get them. Each is spawned from its class default, then its components are named and
/// get their state: the lid, the light and the alarm follow it on the client.
/// </summary>
public sealed class LaunchTowerBoxCatalog : ISpawnedActors<TowerBoxShown>
{
    // Static ids of the exports, between those of the Harvester's boxes and of the carried objects, and dynamic ids of the boxes,
    // between those of the panels with an Emperor Beacon and of the landed extractors. A box's components take the ids after its own.
    private const ulong FirstExportGuid = 0x3DD801;
    private const ulong FirstGuid = 0x375000;
    private const ulong GuidStride = 16;
    private const ulong UnlockOffset = 2;
    private const ulong SearchOffset = 4;
    private const ulong ContainerOffset = 6;
    private const ulong LootStateOffset = 8;

    private readonly ReplicationContext _replication;
    private readonly LaunchTowerBoxes _boxes;
    private readonly ObjectExports _exports;
    private readonly ulong _archetype;

    private LaunchTowerBoxCatalog(ReplicationContext replication, LaunchTowerBoxes boxes)
    {
        _replication = replication;
        _boxes = boxes;
        NamedExports exports = new(FirstExportGuid);
        _archetype = exports.Add(LaunchTowerBoxClasses.Box.Archetype);
        _exports = exports.Build();
    }

    /// <summary>The boxes of a map.</summary>
    /// <param name="replication">Replication context (knows the interaction and loot-state enums).</param>
    /// <param name="map">The map's data.</param>
    /// <returns>How clients get them, or null on a map without any.</returns>
    public static LaunchTowerBoxCatalog? Of(ReplicationContext replication, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(map);
        return map.LaunchTowerBoxes is { } boxes ? new LaunchTowerBoxCatalog(replication, boxes) : null;
    }

    /// <summary>Id of an interaction of a box.</summary>
    /// <param name="box">Box index.</param>
    /// <param name="use">What the player uses.</param>
    /// <returns>The id.</returns>
    public static ulong Interaction(int box, TowerBoxUse use) => Guid(box) + (use == TowerBoxUse.Unlock ? UnlockOffset : SearchOffset);

    /// <summary>What an interaction id belongs to.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <returns>The box and what a player uses there, or null when it is none of a box.</returns>
    public (int Box, TowerBoxUse Use)? Find(ulong interaction)
    {
        if (interaction <= FirstGuid || (interaction - FirstGuid) / GuidStride >= (ulong)_boxes.Spots.Length)
        {
            return null;
        }

        int box = (int)((interaction - FirstGuid) / GuidStride);
        return ((interaction - FirstGuid) % GuidStride) switch
        {
            UnlockOffset => (box, TowerBoxUse.Unlock),
            SearchOffset => (box, TowerBoxUse.Search),
            _ => null,
        };
    }

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches() => [Bunches.Exports(_exports, [_archetype])];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int actor, int channel, int sequence, TowerBoxShown state)
    {
        LaunchTowerBoxSpot spot = _boxes.Spots[actor];
        ActorContentBlock content = _replication.Encode(LaunchTowerBoxClasses.BoxClass, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
        });
        return new SpawnedWorldActor(channel, Guid(actor), _archetype, [], [content]) { Location = spot.Location, Rotation = spot.Rotation }.Open(sequence);
    }

    /// <inheritdoc />
    public ChannelBunch ComponentExportBunch(int actor)
    {
        ulong guid = Guid(actor);
        StableSubobjectExport[] components =
        [
            new(guid + LootStateOffset, guid, LaunchTowerBoxClasses.LootState, 0),
            new(guid + UnlockOffset, guid, LaunchTowerBoxClasses.UnlockInteraction, 0),
            new(guid + SearchOffset, guid, _boxes.Container.Interaction, 0),
            new(guid + ContainerOffset, guid, _boxes.Container.Container, 0),
        ];
        return Bunches.Exports(new ObjectExports([new DynamicActorExport(guid), .. components]), [.. components.Select(component => component.Guid)]);
    }

    /// <inheritdoc />
    public ChannelBunch ComponentBunch(int actor, int channel, TowerBoxShown state)
    {
        List<StableSubobjectContent> components = Components(actor, null, state);
        return Bunches.Actor(channel, writer => components.ForEach(component => component.Write(writer)));
    }

    /// <inheritdoc />
    public ChannelBunch? UpdateBunch(int actor, int channel, TowerBoxShown shown, TowerBoxShown state)
    {
        List<StableSubobjectContent> components = Components(actor, shown, state);
        return components.Count == 0 ? null : Bunches.Actor(channel, writer => components.ForEach(component => component.Write(writer)));
    }

    private static ulong Guid(int box) => FirstGuid + (GuidStride * (ulong)box);

    // The components of a box that differ from what a client shows, or all of them for a client that has none yet.
    private List<StableSubobjectContent> Components(int box, TowerBoxShown? shown, TowerBoxShown state)
    {
        ulong guid = Guid(box);
        List<StableSubobjectContent> contents = [];
        TowerBoxView view = state.Box;
        if (shown is not { Box: var before } || (before.Loot, before.ChangedAt) != (view.Loot, view.ChangedAt))
        {
            contents.Add(new StableSubobjectContent(guid + LootStateOffset, _replication.Encode(HarvesterClasses.LootStateClass, new Dictionary<string, object?>
            {
                [PropertyNames.LootState] = (ulong)view.Loot,
                [PropertyNames.StateChangeTimestamp] = view.ChangedAt,
            })));
        }

        if (shown is not { Box: var held } || (held.Unlock, held.Hold) != (view.Unlock, view.Hold))
        {
            contents.Add(new StableSubobjectContent(guid + UnlockOffset, _replication.Encode(MultiProbeClasses.InteractionClass, new Dictionary<string, object?>
            {
                [PropertyNames.CurrentInteractionState] = (ulong)view.Unlock,
                [PropertyNames.InteractionServerHoldStartedTime] = view.Hold?.StartsAt ?? LootInteractions.NoHoldStartedTime,
            })));
        }

        LootView now = state.Search;
        LootView? last = shown?.Search;
        if (now == last)
        {
            return contents;
        }

        contents.Add(new StableSubobjectContent(guid + SearchOffset,
            _replication.Encode(LootContainerBlueprintMembers.InteractionClassPath, LootSearchValues.Interaction(now, last, holdsEverySearch: false))));
        if (LootSearchValues.ItemContainer(now, last) is { Count: > 0 } items)
        {
            contents.Add(new StableSubobjectContent(guid + ContainerOffset, _replication.Encode(LootContainerBlueprintMembers.ItemContainerClassPath, items)));
        }

        return contents;
    }
}
