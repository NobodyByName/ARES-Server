using System.Collections.Immutable;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Onboarding;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

/// <summary>The levels a raid picks by itself, and what its players are told of them.</summary>
public sealed class ChosenLevelsTests
{
    private const string Folder = "/Game/Test/Emperor";
    private const string Parent = "Routes";
    private const string Standard = "Standard";
    private const string Frigate = "Frigate";

    private static readonly GameplayTagQuery s_standard = DynamicLootTests.RoundOf(Standard);

    private static readonly ImmutableArray<LevelChoice> s_choices =
    [
        Choice("A/0", "A", [Level("Route_A")]),
        Choice("B/0", "B", [Level("Route_B")]),
        Choice("B/1", "B", [Level("Maze_1"), Level("Maze_2"), Level("Maze_3")]),
    ];

    [Fact]
    public void One_way_is_picked_with_a_maze_of_its_own_and_the_same_seed_picks_the_same()
    {
        HashSet<string> seen = [];
        foreach (int seed in Enumerable.Range(0, 200))
        {
            ChosenLevels picked = ChosenLevels.Of(s_choices, s_standard, seed);
            string[] worlds = [.. picked.Levels.Select(level => level.Level.WorldName)];
            Assert.Equal(worlds, ChosenLevels.Of(s_choices, s_standard, seed).Levels.Select(level => level.Level.WorldName));
            Assert.Equal([worlds is ["Route_A"] ? "A" : "B", "Routes root"], picked.Branches[Parent].Order(StringComparer.Ordinal));
            Assert.Equal(Enumerable.Range(0, worlds.Length).Select(index => $"PDI_{index}"), picked.Levels.Select(level => level.InstanceName));
            _ = seen.Add(string.Join('+', worlds));
        }

        Assert.Equal(["Route_A", "Route_B+Maze_1", "Route_B+Maze_2", "Route_B+Maze_3"], seen.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void A_round_of_another_kind_picks_none()
    {
        ChosenLevels picked = ChosenLevels.Of(s_choices, DynamicLootTests.RoundOf(Frigate), 1);

        Assert.Empty(picked.Levels);
        Assert.Empty(picked.Branches);
    }

    [RealDataFact]
    public void Every_client_loads_the_way_through_the_Emperor_and_reports_it_under_the_raids_name()
    {
        ScriptedPlayer session = new(gameData: RealMaps.Game(GameNames.Maps.PendolaPass));
        ImmutableArray<PickedLevel> picked = session.Raid.Levels.Levels;
        Assert.InRange(picked.Length, 1, 2);
        Assert.StartsWith("LI_Walker_Route_", picked[0].Level.WorldName, StringComparison.Ordinal);
        Assert.All(picked, level => Assert.Contains(level.Level.Package, session.Raid.ActiveDataLayers));

        session.Flush("start");
        session.Service(100.1);
        session.Service(100.2);
        AssertLoads(picked, session);

        // The client has the level under the name it was told.
        IPlayerChannelsContext context = session.Channels;
        session.ReportOwnCopy(picked[0].Level.Package, LevelCopyNames.Package(picked[0]));
        Assert.True(context.LevelVisible(picked[0].Level.Package));
        Assert.Empty(session.Channels.TakeUnknownLevels());

        // Who comes later loads the same.
        ScriptedPlayer late = new(session, 43);
        late.Flush("start");
        late.Service(160);
        AssertLoads(picked, late);
    }

    [RealDataFact]
    public void The_ARCs_that_wait_inside_the_Emperor_are_those_of_its_way()
    {
        RaidGameData game = RealMaps.Game(GameNames.Maps.PendolaPass);
        Assert.SkipWhen(game.Map.LevelChoices.IsDefaultOrEmpty, "the game data is older than the ways through the Emperor");
        IReadOnlyList<ArcSpawnNode> nodes = game.Map.ArcSpawnNodes;
        Dictionary<string, HashSet<string>> waiting = nodes.Single(node => node.Title == "CollectorRoutes").Subnodes.ToDictionary(way => nodes[way].Title, way => Below(way).ToHashSet(StringComparer.Ordinal));
        HashSet<string> inside = [.. waiting.Values.SelectMany(spawners => spawners)];
        foreach (int seed in Enumerable.Range(0, 12))
        {
            ChosenLevels picked = ChosenLevels.Of(game.Map.LevelChoices, s_standard, seed);
            string way = picked.Levels[0].Level.WorldName["LI_Walker_Route_".Length..];
            string[] chosen = [.. ArcSpawnSelection.Pick(nodes, s_standard, new Random(seed), picked.Branches).Select(pick => pick.Spawner).Where(inside.Contains)];
            Assert.NotEmpty(chosen);
            Assert.Subset(waiting[way], chosen.ToHashSet(StringComparer.Ordinal));
        }

        return;

        IEnumerable<string> Below(int node) => nodes[node].Containers.SelectMany(container => container.Spawners).Concat(nodes[node].Subnodes.SelectMany(Below));
    }

    private static void AssertLoads(ImmutableArray<PickedLevel> picked, ScriptedPlayer session) => Assert.Equal(
        picked.Select(level => ($"{level.Level.Package}.{level.Level.WorldName}", level.Level.Location, Math.Round(level.Level.Rotation.Yaw), level.InstanceName)),
        LoadCalls(session));

    // The levels the client was told to load, in order.
    private static List<(string Level, Vector3D Location, double Yaw, string Name)> LoadCalls(ScriptedPlayer session)
    {
        RpcCodec calls = session.Raid.State.Replication.Calls(session.Raid.State.Objects([session.Player.Controller, session.Player.Pawn, session.Player.PlayerState]));
        List<(string, Vector3D, double, string)> found = [];
        foreach (ActorContentBlock block in session.Sent.Where(bunch => bunch is { Channel: ChannelLayout.Controller, Opened: false, PackageExports: false })
            .Select(bunch => ActorContentBlock.Read(new BitReader(bunch.Payload, bunch.PayloadBits))).Where(block => block is { HasRepLayout: false, PayloadBits: > 0 }))
        {
            if (calls.ReadFields(PlayerClasses.PlayerController.Class, block, RpcDirection.Client)[0].Field.Name != FunctionNames.LoadLevelInstanceBySoftObjectPtr)
            {
                continue;
            }

            Dictionary<string, object?> parameters = calls.ReadCall(PlayerClasses.PlayerController.Class, block, RpcDirection.Client).Parameters;
            found.Add(((string)parameters[PropertyNames.InLevel]!, (Vector3D)parameters[PropertyNames.InLocation]!,
                Math.Round(((Rotator)parameters[PropertyNames.Rotation]!).Yaw), (string)parameters[PropertyNames.InName]!));
        }

        return found;
    }

    private static ChosenLevel Level(string world) => new($"{Folder}/{world}", world, default, default);

    private static LevelChoice Choice(string id, string title, IReadOnlyList<ChosenLevel> levels) =>
        new(id, ["Routes root", title], ["Standard"], 1, 1, levels, [new DynamicLootSelection(Parent, 1, 1, 2, false)]);
}
