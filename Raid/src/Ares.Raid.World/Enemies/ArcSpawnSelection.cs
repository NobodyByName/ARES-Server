using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Raid.World.Enemies;

/// <summary>An ARC spawner a raid uses.</summary>
/// <param name="Spawner">The spawner's actor name.</param>
/// <param name="ActivationEvent">The raid event it waits for (see <see cref="ArcSpawnNode.ActivationEvent"/>), or null when it is open from the raid's start.</param>
public sealed record ArcSpawnPick(string Spawner, string? ActivationEvent);

/// <summary>
/// Picks the ARC spawners a raid uses from its map's activity tree (<see cref="ArcSpawnNode"/>). From each root down, a
/// node's subnodes that do not fit the round are dropped, then a random number of the others is activated, each as likely
/// or drawn by weight; every activated node picks a random number of spawners from each of its containers. The same
/// random numbers pick the same spawners.
/// </summary>
public static class ArcSpawnSelection
{
    /// <summary>Picks a raid's spawners.</summary>
    /// <param name="nodes">The map's activity tree.</param>
    /// <param name="round">The round's content query; an empty one, and a node without content tags, fit everything.</param>
    /// <param name="random">Where the picks are drawn from.</param>
    /// <param name="branches">By node name, the titles of the subnodes the raid has already decided on (<see cref="ChosenLevels.Branches"/>); null for none.</param>
    /// <returns>The spawners, each once, in the order they were picked.</returns>
    public static IReadOnlyList<ArcSpawnPick> Pick(IReadOnlyList<ArcSpawnNode> nodes, GameplayTagQuery round, Random random,
        IReadOnlyDictionary<string, IReadOnlySet<string>>? branches = null)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        ArgumentNullException.ThrowIfNull(round);
        ArgumentNullException.ThrowIfNull(random);
        GameplayTagQuery? filter = round.Parse() is null ? null : round;
        HashSet<int> listed = [.. nodes.SelectMany(node => node.Subnodes)];
        HashSet<int> visited = [];
        Dictionary<string, int> known = new(StringComparer.Ordinal);
        List<ArcSpawnPick> picks = [];
        for (int index = 0; index < nodes.Count; index++)
        {
            if (!listed.Contains(index))
            {
                Activate(index, null);
            }
        }

        return picks;

        void Activate(int index, string? inherited)
        {
            if (!visited.Add(index))
            {
                return;
            }

            ArcSpawnNode node = nodes[index];
            string? activation = node.ActiveAtOnce ? null : node.ActivationEvent ?? inherited;
            foreach (ArcSpawnContainer container in node.Containers)
            {
                string[] pool = [.. container.Spawners];
                random.Shuffle(pool);
                foreach (string spawner in pool.Take(Between(random, container.Min, container.Max)))
                {
                    Add(spawner, activation);
                }
            }

            List<int> fitting = [.. node.Subnodes.Where(child => Fits(nodes[child], filter))];
            int count = Between(random, node.SubnodesMin, node.SubnodesMax);
            IReadOnlySet<string>? decided = branches?.GetValueOrDefault(node.Name);
            IEnumerable<int> children = decided is not null ? fitting.Where(child => decided.Contains(nodes[child].Title))
                : node.Weighted ? ByWeight(nodes, fitting, count, random)
                : Shuffled(fitting, count, random);
            foreach (int child in children)
            {
                Activate(child, activation);
            }
        }

        // A spawner two containers picked is used once, from the start when one of them is.
        void Add(string spawner, string? activation)
        {
            if (known.TryAdd(spawner, picks.Count))
            {
                picks.Add(new ArcSpawnPick(spawner, activation));
            }
            else if (activation is null)
            {
                picks[known[spawner]] = new ArcSpawnPick(spawner, null);
            }
        }
    }

    /// <summary>A whole number between two bounds, both included; never below zero.</summary>
    /// <param name="random">Where it is drawn from.</param>
    /// <param name="min">The least.</param>
    /// <param name="max">The most; the least when it is smaller.</param>
    /// <returns>The number.</returns>
    internal static int Between(Random random, int min, int max)
    {
        int least = Math.Max(0, min);
        return random.Next(least, Math.Max(least, max) + 1);
    }

    /// <summary>Draws one of several weights, each as likely as its share of their sum.</summary>
    /// <param name="random">Where it is drawn from.</param>
    /// <param name="weights">The weights; one of zero or less is never drawn.</param>
    /// <returns>The index of the weight, or null when all are zero.</returns>
    internal static int? Draw(Random random, IReadOnlyList<double> weights)
    {
        double left = random.NextDouble() * weights.Sum(weight => Math.Max(0, weight));
        int? drawn = null;
        for (int index = 0; index < weights.Count && (drawn is null || left >= 0); index++)
        {
            if (weights[index] <= 0)
            {
                continue;
            }

            drawn = index;
            left -= weights[index];
        }

        return drawn;
    }

    private static bool Fits(ArcSpawnNode node, GameplayTagQuery? round) => round is null || node.ContentTags.Count == 0 || round.Matches(node.ContentTags);

    private static List<int> Shuffled(List<int> nodes, int count, Random random)
    {
        int[] shuffled = [.. nodes];
        random.Shuffle(shuffled);
        return [.. shuffled.Take(count)];
    }

    // Draws nodes by weight, each at most once, until there are enough or only nodes without weight are left.
    private static List<int> ByWeight(IReadOnlyList<ArcSpawnNode> nodes, List<int> pool, int count, Random random)
    {
        List<int> drawn = [];
        while (drawn.Count < count && Draw(random, [.. pool.Select(child => nodes[child].Weight)]) is { } index)
        {
            drawn.Add(pool[index]);
            pool.RemoveAt(index);
        }

        return drawn;
    }
}
