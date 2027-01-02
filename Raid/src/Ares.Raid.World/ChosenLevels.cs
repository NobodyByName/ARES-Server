using System.Collections.Immutable;
using Ares.Raid.World.Loot;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Raid.World;

/// <summary>A level a raid picked, with the name every client is told to load it under.</summary>
/// <param name="Level">The level.</param>
/// <param name="InstanceName">The name, which stands for the last segment of the level's package on a client.</param>
public sealed record PickedLevel(ChosenLevel Level, string InstanceName);

/// <summary>
/// The levels one raid picked from the map's choices (<see cref="LevelChoice"/>), such as the way through the fallen Emperor. The same
/// seed picks the same. Each counts as a data layer of the raid that has the level's package as its name.
/// </summary>
public sealed class ChosenLevels
{
    private const int PickSalt = 0x4C564C43;

    private ChosenLevels(ImmutableArray<PickedLevel> levels, IReadOnlyDictionary<string, IReadOnlySet<string>> branches)
    {
        Levels = levels;
        Branches = branches;
    }

    /// <summary>The levels, in the order clients load them.</summary>
    public ImmutableArray<PickedLevel> Levels { get; }

    /// <summary>
    /// By the name of an activity node that activates only some of its subnodes: the titles of the nodes on the ways down to what was
    /// picked. Everything else below that node has to follow, such as the ARCs that wait in the level.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlySet<string>> Branches { get; }

    /// <summary>Picks a raid's levels.</summary>
    /// <param name="choices">The map's choices.</param>
    /// <param name="round">The content query of the raid's round.</param>
    /// <param name="seed">The raid's seed.</param>
    /// <returns>What it picked.</returns>
    public static ChosenLevels Of(ImmutableArray<LevelChoice> choices, GameplayTagQuery round, int seed)
    {
        Random random = new(seed ^ PickSalt);
        List<ChosenLevel> levels = [];
        Dictionary<string, HashSet<string>> branches = new(StringComparer.Ordinal);
        foreach (LevelChoice choice in DynamicLootRuns.ActiveGroups(choices, round, random))
        {
            ChosenLevel[] pool = [.. choice.Levels];
            random.Shuffle(pool);
            levels.AddRange(pool.Take(random.Next(choice.Min, choice.Max + 1)));
            foreach (DynamicLootSelection selection in choice.ParentSelections)
            {
                if (!branches.TryGetValue(selection.Node, out HashSet<string>? titles))
                {
                    branches[selection.Node] = titles = new HashSet<string>(StringComparer.Ordinal);
                }

                titles.UnionWith(choice.Path);
            }
        }

        return new ChosenLevels(
            [.. levels.Distinct().Select((level, index) => new PickedLevel(level, FormattableString.Invariant($"{LevelChoiceNodes.InstancePrefix}{index}")))],
            branches.ToDictionary(branch => branch.Key, IReadOnlySet<string> (branch) => branch.Value, StringComparer.Ordinal));
    }
}
