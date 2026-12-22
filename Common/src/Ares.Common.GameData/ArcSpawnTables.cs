using System.Collections.Immutable;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Common.GameData;

/// <summary>Checks and indexes the tables that fill a raid with ARCs.</summary>
internal static class ArcSpawnTables
{
    /// <summary>The enemy tables by name.</summary>
    /// <exception cref="GameDataException">A table is listed twice, or holds a weight or a count that cannot be drawn.</exception>
    public static IReadOnlyDictionary<string, EnemyTable> EnemyTables(GameDataContent content)
    {
        if (content.EnemyTables.FirstOrDefault(table => !table.Groups.All(group => IsWeight(group.Weight) && group.Kinds.All(kind => IsRange(kind.Min, kind.Max)))) is { } invalid)
        {
            throw Invalid($"The enemy table {invalid.Name} needs finite weights of zero or more, and counts of zero or more with the fewest first");
        }

        return GameDataIndex.Unique(content.EnemyTables.Select(table => (table.Name, table)), "enemy table", StringComparer.Ordinal);
    }

    /// <summary>The spawn budget costs by ARC class path.</summary>
    /// <exception cref="GameDataException">A class is listed twice, or has a negative cost.</exception>
    public static IReadOnlyDictionary<string, int> Costs(GameDataContent content)
    {
        return content.ArcSpawnCosts.FirstOrDefault(cost => cost.Cost < 0) is { } invalid
            ? throw Invalid($"The spawn budget cost of {invalid.ArcClass} is negative")
            : GameDataIndex.Unique(content.ArcSpawnCosts.Select(cost => (cost.ArcClass, cost.Cost)), "spawn budget cost of ARC class", StringComparer.Ordinal);
    }

    /// <summary>
    /// What is wrong with a map's ARC spawn nodes, or null: they must have unique names and ranges and weights that can be
    /// drawn, and form trees, every node but the roots being the subnode of one other.
    /// </summary>
    public static string? Problem(ImmutableArray<ArcSpawnNode> nodes)
    {
        HashSet<string> names = new(StringComparer.Ordinal);
        bool[] listed = new bool[nodes.Length];
        foreach (ArcSpawnNode node in nodes)
        {
            if (!names.Add(node.Name))
            {
                return $"two ARC spawn nodes are named {node.Name}";
            }

            if (!IsRange(node.SubnodesMin, node.SubnodesMax) || !IsWeight(node.Weight) || !node.Containers.All(container => IsRange(container.Min, container.Max)))
            {
                return $"ARC spawn node {node.Name} needs a finite weight of zero or more, and ranges of zero or more with the fewest first";
            }

            foreach (int subnode in node.Subnodes)
            {
                if ((uint)subnode >= (uint)nodes.Length)
                {
                    return $"ARC spawn node {node.Name} names subnode {subnode} of {nodes.Length} nodes";
                }

                if (listed[subnode])
                {
                    return $"ARC spawn node {nodes[subnode].Name} is listed as a subnode twice";
                }

                listed[subnode] = true;
            }
        }

        // With at most one parent each, only nodes of a cycle are out of the roots' reach.
        Stack<int> next = new(Enumerable.Range(0, nodes.Length).Where(index => !listed[index]));
        int reached = 0;
        while (next.TryPop(out int index))
        {
            reached++;
            foreach (int subnode in nodes[index].Subnodes)
            {
                next.Push(subnode);
            }
        }

        return reached == nodes.Length ? null : "some of its ARC spawn nodes are their own subnodes";
    }

    private static bool IsRange(int min, int max) => min >= 0 && min <= max;

    private static bool IsWeight(double weight) => double.IsFinite(weight) && weight >= 0;

    private static GameDataException Invalid(string problem) => new($"{problem}. Run the ARES-GameDataExtract of this ARES version again.");
}
