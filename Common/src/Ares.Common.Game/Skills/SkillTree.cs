using Ares.Structs.Backend.Progression;

namespace Ares.Common.Game.Skills;

/// <summary>Why a player cannot spend a point on a node of the skill tree.</summary>
public enum SkillPointRefusal
{
    /// <summary>The tree has no such node.</summary>
    UnknownNode,

    /// <summary>The skill has all the points it takes.</summary>
    HighestRank,

    /// <summary>The player has no point left.</summary>
    NoPoints,

    /// <summary>No skill that leads to the node is unlocked.</summary>
    NoPath,

    /// <summary>The player has already taken as many nodes of the node's group as it allows.</summary>
    GroupTaken,

    /// <summary>The player has not spent enough points in the branch.</summary>
    BranchPoints,
}

/// <summary>
/// The skill tree: how many points a player has earned, and which skills they can spend them on. A player's points are not
/// stored; they follow from the player's experience and the ranks taken.
/// </summary>
public sealed class SkillTree
{
    private readonly Dictionary<long, SkillTreeNode> _nodes;
    private readonly Dictionary<long, SkillTreeNode> _nodesBySkill;
    private readonly Dictionary<long, SkillTreeNodeGroup> _groupsByNode;

    /// <summary>
    /// Builds the rules of a consistent tree, as <c>skill-tree.json</c> is checked to be: parents and groups name nodes of the
    /// tree, and a group has the branch points of each node a player can take of it.
    /// </summary>
    /// <param name="table">The tree as the client reads it.</param>
    /// <param name="pointsPerLevel">Skill points each player level gives.</param>
    /// <param name="firstRoundPoints">Skill points a player's first round gives.</param>
    /// <exception cref="ArgumentException">Two nodes share an id or a skill, or a node is in two groups.</exception>
    public SkillTree(SkillTreeTable table, int pointsPerLevel, int firstRoundPoints)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentOutOfRangeException.ThrowIfNegative(pointsPerLevel);
        ArgumentOutOfRangeException.ThrowIfNegative(firstRoundPoints);
        Table = table;
        PointsPerLevel = pointsPerLevel;
        FirstRoundPoints = firstRoundPoints;
        _nodes = table.Nodes.ToDictionary(node => node.NodeId);
        _nodesBySkill = table.Nodes.ToDictionary(node => node.CharacterSkillId);
        _groupsByNode = table.Groups.SelectMany(group => group.NodeIds.Select(node => (Node: node, Group: group))).ToDictionary(pair => pair.Node, pair => pair.Group);
    }

    /// <summary>The tree as the client reads it.</summary>
    public SkillTreeTable Table { get; }

    /// <summary>Skill points each player level gives.</summary>
    public int PointsPerLevel { get; }

    /// <summary>
    /// Skill points a player's first round gives. In the game this is the first reward of the rounds played, which ARES does
    /// not count: a player with any experience has played one.
    /// </summary>
    public int FirstRoundPoints { get; }

    /// <summary>The points a player has earned in all.</summary>
    /// <param name="level">The player level.</param>
    /// <param name="experience">The player's total experience.</param>
    public int PointsEarned(int level, long experience) => checked((level * PointsPerLevel) + (experience > 0 ? FirstRoundPoints : 0));

    /// <summary>
    /// The points a player who earned <paramref name="earned"/> can still spend. Never negative: a player whose level was
    /// lowered keeps the skills and gets no point until they earned more than the skills took.
    /// </summary>
    public static int PointsLeft(int earned, IReadOnlyList<SkillRank> ranks) => Math.Max(0, earned - SkillRanks.Spent(ranks));

    /// <summary>
    /// Why a player who earned <paramref name="earned"/> points and has <paramref name="ranks"/> cannot spend a point on node
    /// <paramref name="nodeId"/>; null when they can.
    /// </summary>
    public SkillPointRefusal? Refusal(int earned, IReadOnlyList<SkillRank> ranks, long nodeId)
    {
        ArgumentNullException.ThrowIfNull(ranks);
        if (!_nodes.TryGetValue(nodeId, out SkillTreeNode? node))
        {
            return SkillPointRefusal.UnknownNode;
        }

        int rank = ranks.RankOf(node.CharacterSkillId);
        if (rank >= node.MaxLevel)
        {
            return SkillPointRefusal.HighestRank;
        }

        if (PointsLeft(earned, ranks) == 0)
        {
            return SkillPointRefusal.NoPoints;
        }

        // The way to a node, its group and its branch points matter for the first point only.
        return rank > 0 ? null : UnlockRefusal(ranks, node);
    }

    /// <summary><paramref name="ranks"/> with one more point on node <paramref name="nodeId"/>, which <see cref="Refusal"/> allows.</summary>
    public IReadOnlyList<SkillRank> Raise(IReadOnlyList<SkillRank> ranks, long nodeId)
    {
        ArgumentNullException.ThrowIfNull(ranks);
        long skill = _nodes[nodeId].CharacterSkillId;
        return ranks.RankOf(skill) == 0
            ? [.. ranks, new SkillRank(skill, 1)]
            : [.. ranks.Select(taken => taken.SkillAssetId == skill ? taken with { Rank = taken.Rank + 1 } : taken)];
    }

    /// <summary>
    /// <paramref name="ranks"/> as far as the tree still has them: without the skills it no longer has, and at most at each
    /// skill's highest rank. The points of what it drops are free again.
    /// </summary>
    public IReadOnlyList<SkillRank> Fit(IReadOnlyList<SkillRank> ranks)
    {
        ArgumentNullException.ThrowIfNull(ranks);
        return ranks.All(Fits) ? ranks
            : [.. ranks.Where(taken => _nodesBySkill.ContainsKey(taken.SkillAssetId)).Select(taken => Fits(taken) ? taken : taken with { Rank = _nodesBySkill[taken.SkillAssetId].MaxLevel })];

        bool Fits(SkillRank taken) => _nodesBySkill.TryGetValue(taken.SkillAssetId, out SkillTreeNode? node) && taken.Rank <= node.MaxLevel;
    }

    private SkillPointRefusal? UnlockRefusal(IReadOnlyList<SkillRank> ranks, SkillTreeNode node)
    {
        if (node.ParentNodeIds is [_, ..] parents && !(node.RequireAllParents ? parents.All(Taken) : parents.Any(Taken)))
        {
            return SkillPointRefusal.NoPath;
        }

        int needed = node.MinTotalInvestment;
        if (_groupsByNode.TryGetValue(node.NodeId, out SkillTreeNodeGroup? group))
        {
            int taken = group.NodeIds.Count(Taken);
            if (taken >= group.MaxSelectable)
            {
                return SkillPointRefusal.GroupTaken;
            }

            needed = group.MinTotalInvestmentOverridePerUnlock[taken];
        }

        int spent = ranks.Where(taken => _nodesBySkill.TryGetValue(taken.SkillAssetId, out SkillTreeNode? other) && other.Category == node.Category).Sum(taken => taken.Rank);
        return spent < needed ? SkillPointRefusal.BranchPoints : null;

        bool Taken(long nodeId) => ranks.RankOf(_nodes[nodeId].CharacterSkillId) > 0;
    }
}
