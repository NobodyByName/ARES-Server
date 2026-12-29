using Ares.Common.GameData;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>A panel with an Emperor Beacon as one player sees it.</summary>
/// <param name="Panel">The panel.</param>
/// <param name="ItemContainer">Id of what is inside among the player's containers while they have it open, else null.</param>
public readonly record struct BeaconPanelShown(BeaconPanelView Panel, int? ItemContainer = null)
{
    /// <summary>What the player sees of the search.</summary>
    public LootView Search => Panel.Container.Search(Panel.State == BeaconPanelState.Open, ItemContainer);
}

/// <summary>
/// The panels with an Emperor Beacon as clients get them. The map only says where they stand, so each is spawned from its class
/// default with its state. Then its search, its item container and its markers on the map and the compass are named and get
/// their state.
/// </summary>
public sealed class BeaconPanelCatalog : ISpawnedActors<BeaconPanelShown>
{
    // Static ids of the exports, after the landed extractors', and dynamic ids of the panels, before the extractors'. A panel's
    // components take the ids after its own.
    private const ulong FirstExportGuid = 0x3BF001;
    private const ulong FirstGuid = 0x374000;
    private const ulong GuidStride = 16;
    private const ulong SearchOffset = 2;
    private const ulong ContainerOffset = 4;
    private const ulong MapMarkerOffset = 6;
    private const ulong CompassMarkerOffset = 8;

    private readonly ReplicationContext _replication;
    private readonly BeaconPanels _panels;
    private readonly ObjectExports _exports;
    private readonly ulong _archetype;

    private BeaconPanelCatalog(ReplicationContext replication, BeaconPanels panels)
    {
        _replication = replication;
        _panels = panels;
        NamedExports exports = new(FirstExportGuid);
        _archetype = exports.Add(BeaconPanelClasses.Panel.Archetype);
        _exports = exports.Build();
    }

    /// <summary>The panels of a map.</summary>
    /// <param name="replication">Replication context (knows the interaction and panel-state enums).</param>
    /// <param name="map">The map's data.</param>
    /// <returns>How clients get them, or null on a map without any.</returns>
    public static BeaconPanelCatalog? Of(ReplicationContext replication, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(map);
        return map.BeaconPanels is { } panels ? new BeaconPanelCatalog(replication, panels) : null;
    }

    /// <summary>Id of the search interaction of a panel.</summary>
    /// <param name="panel">Panel index.</param>
    /// <returns>The id.</returns>
    public static ulong Interaction(int panel) => Guid(panel) + SearchOffset;

    /// <summary>The panel an interaction id belongs to.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <returns>Its index, or null when it is none of a panel.</returns>
    public int? Find(ulong interaction) =>
        interaction > FirstGuid && (interaction - FirstGuid) % GuidStride == SearchOffset && (interaction - FirstGuid) / GuidStride is var panel && panel < (ulong)_panels.Panels.Length
            ? (int)panel
            : null;

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches() => [Bunches.Exports(_exports, [_archetype])];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int actor, int channel, int sequence, BeaconPanelShown state)
    {
        BeaconPanel panel = _panels.Panels[actor];
        Dictionary<string, object?> values = Values(state.Panel);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        values[PropertyNames.OpenDuration] = _panels.OpenSeconds;
        if (state.Panel.Opens)
        {
            // Clients have it false until told otherwise.
            values[PropertyNames.CanBeOpenedInRound] = true;
        }

        return new SpawnedWorldActor(channel, Guid(actor), _archetype, [], [_replication.Encode(BeaconPanelClasses.PanelClass, values)])
        {
            Location = panel.Location,
            Rotation = panel.Rotation,
            Scale = new Vector3D(panel.Scale, panel.Scale, panel.Scale),
        }.Open(sequence);
    }

    /// <inheritdoc />
    public ChannelBunch ComponentExportBunch(int actor)
    {
        StableSubobjectExport[] components =
        [
            new(Interaction(actor), Guid(actor), _panels.Container.Interaction, 0),
            new(Container(actor), Guid(actor), _panels.Container.Container, 0),
            new(MapMarker(actor), Guid(actor), BeaconPanelClasses.MapMarker, 0),
            new(CompassMarker(actor), Guid(actor), BeaconPanelClasses.CompassMarker, 0),
        ];
        return Bunches.Exports(new ObjectExports([new DynamicActorExport(Guid(actor)), .. components]), [.. components.Select(component => component.Guid)]);
    }

    /// <inheritdoc />
    public ChannelBunch ComponentBunch(int actor, int channel, BeaconPanelShown state)
    {
        List<StableSubobjectContent> components = Components(actor, null, state);
        return Bunches.Actor(channel, writer => components.ForEach(component => component.Write(writer)));
    }

    /// <inheritdoc />
    public ChannelBunch? UpdateBunch(int actor, int channel, BeaconPanelShown shown, BeaconPanelShown state)
    {
        ActorContentBlock? panel = (shown.Panel.State, shown.Panel.OpenedAt) == (state.Panel.State, state.Panel.OpenedAt)
            ? null
            : _replication.Encode(BeaconPanelClasses.PanelClass, Values(state.Panel));
        List<StableSubobjectContent> components = Components(actor, shown, state);
        return panel is null && components.Count == 0 ? null : Bunches.Actor(channel, writer =>
        {
            panel?.Write(writer);
            components.ForEach(component => component.Write(writer));
        });
    }

    private static ulong Guid(int panel) => FirstGuid + (GuidStride * (ulong)panel);

    private static ulong Container(int panel) => Guid(panel) + ContainerOffset;

    private static ulong MapMarker(int panel) => Guid(panel) + MapMarkerOffset;

    private static ulong CompassMarker(int panel) => Guid(panel) + CompassMarkerOffset;

    private static Dictionary<string, object?> Values(BeaconPanelView panel) => new()
    {
        [PropertyNames.State] = (ulong)panel.State,
        [PropertyNames.OpenedTimestamp] = panel.OpenedAt ?? BeaconPanelClasses.NotOpenedTimestamp,
    };

    // The search, the item container and the markers of a panel, as far as they differ from what a client shows.
    private List<StableSubobjectContent> Components(int panel, BeaconPanelShown? shown, BeaconPanelShown state) =>
    [
        .. Search(panel, shown?.Search, state.Search),
        .. Marker(MapMarker(panel), shown?.Panel.OnMap ?? false, state.Panel.OnMap),
        .. Marker(CompassMarker(panel), shown?.Panel.OnCompass ?? false, state.Panel.OnCompass),
    ];

    private IEnumerable<StableSubobjectContent> Search(int panel, LootView? shown, LootView now)
    {
        if (now == shown)
        {
            yield break;
        }

        yield return new StableSubobjectContent(Interaction(panel),
            _replication.Encode(LootContainerBlueprintMembers.InteractionClassPath, LootSearchValues.Interaction(now, shown, holdsEverySearch: false)));
        if (LootSearchValues.ItemContainer(now, shown) is { Count: > 0 } items)
        {
            yield return new StableSubobjectContent(Container(panel), _replication.Encode(LootContainerBlueprintMembers.ItemContainerClassPath, items));
        }
    }

    private IEnumerable<StableSubobjectContent> Marker(ulong marker, bool shown, bool visible)
    {
        if (visible != shown)
        {
            yield return new StableSubobjectContent(marker,
                _replication.Encode(BeaconPanelClasses.MarkerClass, new Dictionary<string, object?> { [PropertyNames.IsVisible] = visible }));
        }
    }
}
