using System.Globalization;
using Ares.Raid.World.Enemies;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;
using static Ares.Raid.Tests.World.ArcPopulationRaid;

namespace Ares.Raid.Tests.World;

public sealed class ArcSpawnSelectionTests
{
    private const string Night = "RoundConfiguration.NightRaid";

    [Fact]
    public void The_same_seed_picks_the_same_spawners_and_other_seeds_others()
    {
        ArcSpawnNode[] nodes = [Node("Root", [1, 2, 3], min: 2), Node("A", spawners: Names("a", 20), pick: 5), Node("B", spawners: Names("b", 20), pick: 5), Node("C", spawners: Names("c", 20), pick: 5)];
        string[] first = Pick(nodes, 7);
        Assert.Equal(10, first.Length);
        Assert.Equal(first, Pick(nodes, 7));
        Assert.True(Enumerable.Range(0, 20).Select(seed => string.Join(',', Pick(nodes, seed))).Distinct().Count() > 15);
    }

    [Fact]
    public void Subnodes_that_do_not_fit_the_round_are_dropped_before_the_others_are_picked()
    {
        ArcSpawnNode[] nodes = [Node("Root", [1, 2, 3], min: 2), Node("Night", tags: [Night], spawners: ["night"]), Node("Standard", spawners: ["standard"]), Node("Any", tags: [], spawners: ["any"])];
        for (int seed = 0; seed < 20; seed++)
        {
            Assert.Equal(["any", "standard"], Pick(nodes, seed).Order());
        }

        // An empty query takes every node.
        Assert.Contains("night", Enumerable.Range(0, 20).SelectMany(seed => ArcSpawnSelection.Pick(nodes, new GameplayTagQuery([], []), new Random(seed))).Select(pick => pick.Spawner));
    }

    [Fact]
    public void Nodes_and_containers_pick_between_their_least_and_most_but_no_more_than_there_are()
    {
        ArcSpawnNode[] nodes =
        [
            Node("Root", [1, 2, 3, 4], min: 1, max: 3), .. Enumerable.Range(1, 4).Select(index => Node(Text(index), spawners: [Text(index)])),
            Node("Other root", spawners: ["x", "y"], pick: 9),
        ];
        int[] counts = [.. Enumerable.Range(0, 200).Select(seed => Pick(nodes, seed).Length - 2)];
        Assert.Equal([1, 2, 3], counts.Distinct().Order());
    }

    [Fact]
    public void A_weighted_node_draws_its_subnodes_by_their_weights_each_at_most_once()
    {
        ArcSpawnNode[] nodes = [Node("Root", [1, 2, 3], min: 1, weighted: true), Node("Often", weight: 3, spawners: ["often"]), Node("Rarely", weight: 1, spawners: ["rarely"]),
            Node("Never", weight: 0, spawners: ["never"])];
        string[] drawn = [.. Enumerable.Range(0, 2000).SelectMany(seed => Pick(nodes, seed))];
        Assert.Equal(2000, drawn.Length);
        Assert.DoesNotContain("never", drawn);
        Assert.InRange(drawn.Count(name => name == "often"), 1400, 1600);

        nodes[0] = Node("Root", [1, 2, 3], min: 3, weighted: true);
        Assert.Equal(["often", "rarely"], Pick(nodes, 1).Order());
    }

    [Fact]
    public void A_node_the_raid_has_already_decided_on_follows_that()
    {
        ArcSpawnNode[] nodes = [Node("Root", [1, 2, 3], min: 1), Node("A", spawners: ["a"]), Node("B", spawners: ["b"]), Node("C", spawners: ["c"])];
        Dictionary<string, IReadOnlySet<string>> branches = new() { ["Root"] = new HashSet<string> { nodes[2].Title } };
        Assert.All(Enumerable.Range(0, 20), seed => Assert.Equal("b", Assert.Single(ArcSpawnSelection.Pick(nodes, Standard, new Random(seed), branches)).Spawner));
    }

    [Fact]
    public void Spawners_wait_for_the_event_of_the_nearest_node_that_names_one_unless_active_at_once()
    {
        ArcSpawnNode[] nodes =
        [
            Node("Root", [1, 2], spawners: ["root"]),
            Node("Delayed", [3, 4, 5], activation: "BackfillDisabledWithDelay", spawners: ["delayed"]),
            Node("Start", spawners: ["start"]),
            Node("Inherits", spawners: ["inherits"]),
            Node("Own", activation: "SessionClimax", spawners: ["own"]),
            Node("At once", [6], atOnce: true, activation: "SessionClimax", spawners: ["at once"]),
            Node("Under at once", spawners: ["under at once"]),
        ];
        Dictionary<string, string?> events = ArcSpawnSelection.Pick(nodes, Standard, new Random(1)).ToDictionary(pick => pick.Spawner, pick => pick.ActivationEvent);
        Assert.Equal(new Dictionary<string, string?>
        {
            ["root"] = null,
            ["start"] = null,
            ["delayed"] = "BackfillDisabledWithDelay",
            ["inherits"] = "BackfillDisabledWithDelay",
            ["own"] = "SessionClimax",
            ["at once"] = null,
            ["under at once"] = null,
        }, events);
    }

    [Fact]
    public void A_spawner_picked_twice_is_used_once_from_the_earlier_time()
    {
        ArcSpawnNode[] nodes = [Node("Late", activation: "SessionClimax", spawners: ["both"]), Node("Start", spawners: ["both"])];
        Assert.Equal([new ArcSpawnPick("both", null)], ArcSpawnSelection.Pick(nodes, Standard, new Random(1)));
    }

    private static string[] Pick(ArcSpawnNode[] nodes, int seed) => [.. ArcSpawnSelection.Pick(nodes, Standard, new Random(seed)).Select(pick => pick.Spawner)];

    private static string[] Names(string prefix, int count) => [.. Enumerable.Range(0, count).Select(index => prefix + Text(index))];

    private static string Text(int number) => number.ToString(CultureInfo.InvariantCulture);
}
