using Ares.Common.Game.Content;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Loot;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.World;
using Quaternion = System.Numerics.Quaternion;

namespace Ares.Raid.Tests.World;

/// <summary>What there is to search inside the fallen Emperor.</summary>
public sealed class EmperorLootTests
{
    private const string Folder = "/Walker_01/";
    private const int AlwaysThere = 44;

    /// <summary>Every hatch and payload of the way a raid picks is there and can be searched, and holds something.</summary>
    [RealDataFact]
    public void Every_container_of_a_raid_can_be_searched_and_holds_something()
    {
        RaidGameData game = RealMaps.Game(GameNames.Maps.PendolaPass);
        Assert.SkipUnless(game.Map.PlacedLoot.Any(IsInside), "the game data is older than the containers inside the Emperor");
        ScriptedRaiders raid = new(new ScriptedPlayer(gameData: game, lootRules: LootSpawnRules.Of(game.Map, game.LootSpawn)));
        // No ARC sees them, and behind the locked gate everybody burns.
        raid.First.Member.Vanished = true;
        Assert.True(raid.First.Raid.DoorStates.Unlock(game.Map.Doors.Index().First(door => door.Item.Actor == raid.First.Raid.Emperor!.Design.Gate).Index));
        IReadOnlyCollection<string> layers = raid.First.Raid.ActiveDataLayers;
        PlacedLootContainer[] placed = [.. game.Map.PlacedLoot.Where(container => IsInside(container) && (container.DataLayer is null || layers.Contains(container.DataLayer)))];
        LootContainer[] containers = [.. raid.First.Raid.Loot.Containers.Where(container => EmperorInteriorMembers.LootTypes.Contains(container.Tag))];
        Assert.Equal(placed.Length, containers.Count(container => container.Source == LootContainerSource.Placed));
        Assert.InRange(placed.Length, AlwaysThere + 3, AlwaysThere + 9);
        Assert.InRange(containers.Count(container => container.Source == LootContainerSource.Spawner), 5, 50);
        Assert.Equal(EmperorInteriorMembers.LootTypes, containers.Select(container => container.Tag!).Distinct().Order(StringComparer.Ordinal));
        foreach (LootContainer container in containers)
        {
            raid.StandAt(raid.First, container.Prompt);
            for (int step = 0; step < 100 && (!raid.First.Channels.HasLoot(container.Index) || raid.First.Channels.LootChannelsInUse > 0); step++)
            {
                raid.Run(0.5);
            }

            raid.Press(raid.First, container.Interaction);
            for (int step = 0; step < 80 && raid.First.Member.Inventory.OpenLoot is null; step++)
            {
                raid.Run(0.1);
            }

            Assert.True(raid.First.Member.Inventory.OpenLoot is not null, $"{container.ClassName} {container.Location} did not open: {string.Join(" ", raid.First.Channels.RefusedInteractionRequests)}");
            Assert.NotEmpty(container.Contents.Stacks);
            raid.CloseMenu(raid.First);
            raid.Run(0.5);
        }
    }

    /// <summary>A rule for the payloads also holds for those a spawner draws.</summary>
    [RealDataFact]
    public void A_rule_by_loot_type_keeps_every_payload_away()
    {
        RaidGameData game = RealMaps.Game(GameNames.Maps.PendolaPass);
        Assert.SkipUnless(game.Map.PlacedLoot.Any(IsInside), "the game data is older than the containers inside the Emperor");
        string directory = Path.Combine(Path.GetTempPath(), "ares-emperor-loot-" + Guid.NewGuid().ToString("N"));
        try
        {
            ShippedContent.CopyTo(directory);
            File.WriteAllText(Path.Combine(directory, AresContent.LootRulesFile), """{ "rules": [{ "name": "none", "tags": ["Loot.Activity.Collector.Payload"], "spawnChance": 0 }] }""");
            RaidGameData without = new(game.Data, game.Map, AresContent.Load(directory));
            LootContainer[] containers = [.. new ScriptedPlayer(gameData: without, lootRules: LootSpawnRules.Of(without.Map, without.LootSpawn)).Raid.Loot.Containers];
            Assert.DoesNotContain(containers, container => container.ClassName.Contains("WalkerPayload", StringComparison.Ordinal));
            Assert.Contains(containers, container => container.Tag == EmperorInteriorMembers.LootTypes[0]);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    /// <summary>On each way through, each place for a container has somewhere near it where a raider can stand.</summary>
    [RealDataFact]
    public void Every_container_has_a_place_to_search_it_from()
    {
        RaidGameData game = RealMaps.Game(GameNames.Maps.PendolaPass);
        PlacedLootContainer[] placed = [.. game.Map.PlacedLoot.Where(IsInside)];
        Assert.SkipWhen(placed.Length == 0, "the game data is older than the containers inside the Emperor");
        DynamicLootSpawner[] spawners = [.. game.Map.DynamicLootSpawners.Where(spawner => spawner.Cell.Contains(Folder, StringComparison.Ordinal))];
        string[] ways = [.. spawners.Select(spawner => spawner.DataLayer).OfType<string>().Distinct()];
        Assert.Equal(6, ways.Length);
        HashSet<Vector3D> unreachable = [];
        foreach (string way in ways)
        {
            CollisionWorld world = new(RealMaps.Trees(GameNames.Maps.PendolaPass), [way]);
            IEnumerable<(string Class, Vector3D Location, Rotator Rotation)> places = placed.Where(container => container.DataLayer is null || container.DataLayer == way)
                .Select(container => (container.Class, container.Location, container.Rotation))
                .Concat(spawners.Where(spawner => spawner.DataLayer is null || spawner.DataLayer == way)
                    .SelectMany(spawner => spawner.Points.Select(point => (spawner.Classes[0].Class, point.Location, point.Rotation))));
            unreachable.UnionWith(places.Where(place => !CanSearch(world, LootSocketClasses.Served(game.Data.Loot, place.Class)!, place.Location, place.Rotation)).Select(place => place.Location));
        }

        // Three lie on a heap of payloads among the lasers, which raiders climb and the map's collision does not have.
        Assert.Equal([new Vector3D(-37114.93, -5829.25, -744.37), new Vector3D(-36671.41, -5466.04, -672.79), new Vector3D(-36627.77, -5761.08, -697.08)], unreachable.OrderBy(place => place.X));
    }

    private static bool IsInside(PlacedLootContainer container) => container.Cell.Contains(Folder, StringComparison.Ordinal);

    // Whether a raider can stand, or crouch, within the reach of the prompt.
    private static bool CanSearch(CollisionWorld world, LootContainerClass type, Vector3D location, Rotator rotation)
    {
        Double3 prompt = Double3.From(location) + Double3.From(rotation.Rotate(type.PromptLocation));
        for (int distance = 40; distance <= 160; distance += 20)
        {
            for (int angle = 0; angle < 360; angle += 15)
            {
                (double sin, double cos) = Math.SinCos(angle * Math.PI / 180);
                Double3 beside = prompt + new Double3(cos * distance, sin * distance, 20);
                if (world.SweepSphere(beside.ToVector3D(), (beside - new Double3(0, 0, 250)).ToVector3D(), 30, PlacementFlags.BlocksPawn) is { } ground
                    && !world.OverlapCapsule((beside - new Double3(0, 0, ground.Distance - 35)).ToVector3D(), Quaternion.Identity, 30, 60, PlacementFlags.BlocksPawn))
                {
                    return true;
                }
            }
        }

        return false;
    }
}
