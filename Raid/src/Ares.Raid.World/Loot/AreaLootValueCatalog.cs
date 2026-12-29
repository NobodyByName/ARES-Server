using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Loot;

/// <summary>The loot values of a raid that clients can't know from the map.</summary>
/// <param name="Areas">The areas whose loot value a raid sets, each with the value it has in this one.</param>
public readonly record struct AreaLootValues(IReadOnlyList<PointOfInterest> Areas);

/// <summary>
/// How clients get the loot values a raid gave the areas of its map. The markers of the areas come with the map and show the map's
/// own values, so the server spawns one actor that names each marker with its value in this raid.
/// </summary>
public sealed class AreaLootValueCatalog : ISpawnedActors<AreaLootValues>
{
    // Static id of the class default, after the Hidden Bunker's, and dynamic id of the actor, after the hatches'.
    private const ulong FirstExportGuid = 0x3BC801;
    private const ulong Guid = 0x373000;

    private readonly ReplicationContext _replication;
    private readonly ObjectExports _classExports;
    private readonly ObjectExports _markerExports;
    private readonly ulong _archetype;
    private readonly Dictionary<string, ulong> _markers;
    private readonly Dictionary<ulong, string> _markerClasses;

    private AreaLootValueCatalog(ReplicationContext replication, MapPaths paths, IReadOnlyList<PointOfInterest> areas)
    {
        _replication = replication;
        NamedExports exports = new(FirstExportGuid);
        _archetype = exports.AddClassDefault(PointOfInterestClasses.LootValues);
        _classExports = exports.Build();
        _markers = areas.ToDictionary(area => area.Actor, area => paths.MapObject(paths.MapObject(paths.Level(area.Cell), area.Actor), PointOfInterestClasses.Marker),
            StringComparer.Ordinal);
        _markerExports = paths.Exports();
        _markerClasses = _markers.Values.ToDictionary(marker => marker, _ => PointOfInterestClasses.MarkerClass);
        Cells = [.. areas.Select(area => area.Cell).Distinct(StringComparer.Ordinal)];
    }

    /// <summary>
    /// The cells that place the areas: a client finds their markers only once it has loaded these. It is safe to wait for all of
    /// them. Pendola Pass, the only map with such areas, places all its areas in one cell, which reaches 491 km from the middle of
    /// the map to each side. The map's cells load within 1280 metres, so a client has this one wherever its raider is.
    /// </summary>
    public IReadOnlyList<string> Cells { get; }

    /// <summary>The catalog of a map.</summary>
    /// <param name="replication">Replication context (knows the loot value enum).</param>
    /// <param name="paths">The map objects' ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>How clients get the values, or null on a map whose loot values are the same in every raid.</returns>
    public static AreaLootValueCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        PointOfInterest[] areas = [.. map.PointsOfInterest.Where(area => area.DynamicLootValue)];
        return areas.Length == 0 ? null : new AreaLootValueCatalog(replication, paths, areas);
    }

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches() => [Bunches.Exports(_classExports, [_archetype]), Bunches.Exports(_markerExports, [.. _markers.Values])];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int actor, int channel, int sequence, AreaLootValues state)
    {
        Dictionary<string, object?> values = Values(state);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        return new SpawnedWorldActor(channel, Guid, _archetype, [], [Encode(values)]).Open(sequence);
    }

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int actor, int channel, AreaLootValues shown, AreaLootValues state) => Bunches.Actor(channel, Encode(Values(state)));

    private ActorContentBlock Encode(Dictionary<string, object?> values) => _replication.Encode(PointOfInterestClasses.LootValues, values, _markerClasses);

    private Dictionary<string, object?> Values(AreaLootValues state) => new()
    {
        [PropertyNames.DynamicThreat] = state.Areas.Select(object? (area) => new Dictionary<string, object?>
        {
            [PropertyNames.Component] = _markers[area.Actor],
            [PropertyNames.ThreatLevel] = (ulong)area.LootValue,
        }).ToArray(),
    };
}
