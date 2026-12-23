using Ares.Common.Game.Loot;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Raid.Tests.World;

/// <summary>The loot of a raid on every extracted map with the shipped content.</summary>
public sealed class MapLootTests
{
    private const int Seeds = 5;

    private static readonly Lazy<ReplicationContext> s_replication = new(() => new ScriptedPlayer().Worlds.Current!.State.Replication);

    /// <summary>The extracted maps; one empty name, which every test skips, without real game data.</summary>
    public static TheoryData<string> Maps => RealGameData.IsConfigured ? [.. RealGameData.Data.Maps.Select(map => map.WorldName)] : [""];

    [Theory]
    [MemberData(nameof(Maps))]
    public void A_raid_fills_the_containers_of_the_map(string name)
    {
        RaidGameData data = Load(name);
        GameplayTagQuery round = data.Map.Rounds[0].ContentQuery;

        IReadOnlyList<string> layers = new ScriptedPlayer(gameData: data).Raid.ActiveDataLayers;
        for (int seed = 1; seed <= Seeds; seed++)
        {
            LootCatalog loot = new(data, s_replication.Value, round, layers, seed, LootSpawnRules.Of(data.Map, data.LootSpawn).ForRaid(round, seed));

            Assert.True(loot.Counts.Spawned > 100, $"{loot.Counts.Spawned} containers on sockets");
            Assert.True(loot.Counts.Spawners.Run > 0, "no spawner ran");
            Assert.True(loot.Counts.Spawners.Spawned > 0, $"no spawner placed a container: {loot.Counts.Spawners}");
            Assert.All(loot.Containers, container => Assert.True(LootContainerSupport.IsSupported(container.Class.Container.Class)));
            Assert.All(loot.Containers, container => Assert.True(container.Contents.Pool is not null, $"no contents for {container.Class.Container.Class}"));

            // Few containers have no item that may lie in them.
            int empty = loot.Containers.Count(container => container.Contents.Stacks.Count == 0);
            Assert.True(empty * 25 <= loot.Containers.Count, $"{empty} of {loot.Containers.Count} containers are empty");
        }
    }

    [Theory]
    [MemberData(nameof(Maps))]
    public void A_raid_lays_out_loose_items_on_the_map(string name)
    {
        RaidGameData data = Load(name);
        LooseLoot loose = LooseLoot.Roll(data.LooseRolls, data.Map.LooseItemSockets, LootSpawnRules.Of(data.Map, data.LootSpawn), data.LootRules, [], 1, null);

        Assert.NotEmpty(loose.Placements);
        Assert.True(loose.Counts.NothingToHold * 10 <= loose.Counts.Sockets, $"no item fits {loose.Counts.NothingToHold} of {loose.Counts.Sockets} sockets");
    }

    [Theory]
    [MemberData(nameof(Maps))]
    public void Every_container_a_spawner_can_place_is_a_class_of_the_game_data(string name)
    {
        RaidGameData data = Load(name);

        Assert.All(data.Map.DynamicLootSpawners.SelectMany(spawner => spawner.Classes.Concat((spawner.RoundOptions ?? []).SelectMany(option => option.Classes))),
            type => Assert.NotNull(data.Data.Loot.FindContainerClass(type.Class)));
        Assert.All(data.Map.PlacedLoot, placed => Assert.NotNull(data.Data.Loot.FindContainerClass(placed.Class)));
    }

    [Theory]
    [MemberData(nameof(Maps))]
    public void Spawners_find_places_in_their_volumes(string name)
    {
        RaidGameData data = Load(name);
        DynamicLootSpawner[] spawners = [.. data.Map.DynamicLootSpawners.Where(spawner => spawner.VolumePlacement is not null)];
        if (spawners.Length == 0)
        {
            return;
        }

        MapCollision map = MapCollisionLoader.Load(RealGameData.Directory, name, out string? problem) ?? throw new InvalidOperationException(problem);
        LootVolumePlacer placer = new(new CollisionWorld(map), data.GroundMeshes.GetValueOrDefault(GroundAgents.ExtraSmall));
        foreach (DynamicLootSpawner spawner in spawners)
        {
            DynamicLootPlacement placement = Assert.Single(DynamicLootRuns.Run(spawner, data.Map.Rounds[0].ContentQuery, 1, placer, new Random(1), out _));
            Assert.Contains(spawner.VolumePlacement!.Volumes, volume => Math.Abs(placement.Location.Z - volume.Location.Z) <= volume.HalfSize.Z + 10);
        }
    }

    private static RaidGameData Load(string name)
    {
        GameDataSet data = RealGameData.Require();
        return new RaidGameData(data, data.Map(name), ShippedContent.Value);
    }
}
