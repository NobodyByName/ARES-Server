using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>The loot values a raid gives the areas of its map, as the players' maps show them.</summary>
public sealed class AreaLootValueTests
{
    private static readonly Lazy<RaidGameData?> s_raid = new(() =>
        RealGameData.Data.Maps.FirstOrDefault(candidate => candidate.PointsOfInterest.Any(area => area.DynamicLootValue)) is { } map
            ? new RaidGameData(RealGameData.Data, map, ShippedContent.Value)
            : null, LazyThreadSafetyMode.ExecutionAndPublication);

    [Fact]
    public void A_client_that_has_the_areas_gets_the_values_the_raids_loot_is_drawn_with()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        raid.Run(1);
        Assert.Empty(Sent(player));

        IReadOnlyList<PointOfInterest> areas = player.Raid.AreaLootValues.Areas;
        MapData map = player.Raid.GameData.Map;
        Assert.Equal(Drawn(map, player.Raid.Seed), Values(areas));
        Assert.Equal(map.PointsOfInterest.Count(area => area.DynamicLootValue), areas.Count);
        Show(player, visible: true);
        raid.Run(1);
        ChannelBunch open = Assert.Single(Sent(player));
        Assert.True(open.Opened);
        Assert.Equal(Values(areas), Decoded(player, open));
    }

    [Fact]
    public void Whoever_joins_later_gets_the_same_values()
    {
        ScriptedRaiders raid = new(Player());
        Show(raid.First, visible: true);
        raid.Run(1);
        ScriptedPlayer late = raid.Join(43);
        Show(late, visible: true);
        raid.Run(1);
        ChannelBunch first = Assert.Single(Sent(raid.First));
        ChannelBunch second = Assert.Single(Sent(late));
        Assert.Equal((first.PayloadBits, Convert.ToHexString(first.Payload)), (second.PayloadBits, Convert.ToHexString(second.Payload)));
    }

    [Fact]
    public void A_client_that_loads_the_areas_again_gets_the_values_again()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        Show(player, visible: true);
        raid.Run(1);
        Show(player, visible: false);
        raid.Run(1);
        Assert.Equal([true, false], Sent(player).Select(bunch => bunch.Opened));
        Assert.NotNull(Sent(player)[^1].CloseReason);

        Show(player, visible: true);
        raid.Run(1);
        Assert.Equal([true, false, true], Sent(player).Select(bunch => bunch.Opened));
    }

    [Fact]
    public void Raids_differ_in_the_areas_they_make_better()
    {
        MapData map = Player().Raid.GameData.Map;
        Assert.True(Enumerable.Range(1, 50).Select(seed => string.Join(' ', Drawn(map, seed))).Distinct(StringComparer.Ordinal).Count() > 1);
    }

    [Fact]
    public void A_map_whose_loot_values_never_change_has_nothing_to_tell()
    {
        ScriptedPlayer player = new();
        player.Possess();
        Assert.Null(player.Raid.AreaLootValueCatalog);
        Assert.Empty(player.Raid.AreaLootValues.Areas);
    }

    private static ScriptedPlayer Player()
    {
        RealGameData.Require();
        Assert.SkipWhen(s_raid.Value is null, "the game data has no map whose loot values change");
        return new ScriptedPlayer(lootRules: RulesOf(s_raid.Value.Map), gameData: s_raid.Value) { Member = { Vanished = true } };
    }

    private static LootSpawnRules RulesOf(MapData map) => LootSpawnRules.Of(map, s_raid.Value!.LootSpawn);

    // The values the loot of a raid with a seed is drawn with, in the areas that have others in every raid.
    private static string[] Drawn(MapData map, int seed) =>
        Values(RulesOf(map).ForRaid(map.Rounds[seed % map.Rounds.Length].ContentQuery, seed).Areas.Where(area => area.DynamicLootValue));

    private static void Show(ScriptedPlayer player, bool visible) =>
        player.ReportVisible([.. player.Raid.AreaLootValueCatalog!.Cells.Select(cell => (cell, visible, false))]);

    private static List<ChannelBunch> Sent(ScriptedPlayer player) => [.. player.Sent.Where(bunch => bunch.Channel == ChannelLayout.AreaLootValues)];

    private static string[] Values(IEnumerable<PointOfInterest> areas) =>
        [.. areas.Select(area => $"{area.Cell}.{s_raid.Value!.Map.WorldName}.PersistentLevel.{area.Actor}.{PointOfInterestClasses.Marker}={area.LootValue}")];

    // What a client reads when the actor opens: the marker each value is for, by its path in the map, as named to it before.
    private static string[] Decoded(ScriptedPlayer player, ChannelBunch open)
    {
        Dictionary<ulong, StaticObjectExport> named = [];
        foreach (ChannelBunch exports in player.Sent[..player.Sent.IndexOf(open)].Where(bunch => bunch.PackageExports))
        {
            foreach (StaticObjectExport record in ObjectExports.Read(new BitReader(exports.Payload, exports.PayloadBits)).Exports.Records.Values.OfType<StaticObjectExport>())
            {
                named[record.Guid] = record;
            }
        }

        ValueCodec values = new(GameReplication.Catalog, [KnownEnums.NetRole, PointOfInterestClasses.LootValueEnum],
            named.Values.Where(record => record.Path == PointOfInterestClasses.Marker).ToDictionary(marker => marker.Guid, _ => PointOfInterestClasses.MarkerClass));
        Dictionary<string, object?> actor = new PropertyCodec(values).Decode(new PropertyLayout(GameReplication.Catalog, PointOfInterestClasses.LootValues),
            ActorContentBlock.Read(AfterSpawn(open)), swapActorRoles: false);
        Assert.Equal(((ulong)NetRole.Authority, (ulong)NetRole.SimulatedProxy), (actor[PropertyNames.Role], actor[PropertyNames.RemoteRole]));
        return
        [
            .. Assert.IsType<IReadOnlyList<object?>>(actor[PropertyNames.DynamicThreat], exactMatch: false).Select(entry => (Dictionary<string, object?>)entry!)
                .Select(entry => $"{Path((ulong)entry[PropertyNames.Component]!)}={(PointOfInterestLootValue)(ulong)entry[PropertyNames.ThreatLevel]!}"),
        ];

        string Path(ulong guid)
        {
            StaticObjectExport record = named[guid];
            return record.OuterGuid == 0 ? record.Path : $"{Path(record.OuterGuid)}.{record.Path}";
        }
    }

    // The content of an opening bunch, behind the ids the client needs first and the spawn itself.
    private static BitReader AfterSpawn(ChannelBunch open)
    {
        BitReader ids = new(open.Payload, open.PayloadBits);
        MustMapGuids.Read(ids);
        BitWriter spawn = new();
        new ActorSpawn(NetGuid.Read(ids), NetGuid.Read(ids), NetGuid.Read(ids), default).Write(spawn);
        BitReader content = new(open.Payload, open.PayloadBits);
        MustMapGuids.Read(content);
        content.ReadBitArray(spawn.Length);
        return content;
    }
}
