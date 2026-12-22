using Ares.Common.Game.Skills;
using Ares.Common.Testing;
using Ares.Structs.Backend.Progression;

namespace Ares.Common.Tests;

/// <summary>What a player can spend skill points on, on the made-up tree of <see cref="SyntheticSkills.Tree"/>.</summary>
public sealed class SkillTreeTests
{
    // Earned points no test runs out of.
    private const int Plenty = 75;

    private static readonly SkillTree s_tree = new(SyntheticSkills.Tree, 1, 0);

    // Spends the points in order, each of which must be allowed.
    private static IReadOnlyList<SkillRank> Spend(SkillTree tree, int earned, params long[] nodes) => nodes.Aggregate((IReadOnlyList<SkillRank>)[], (ranks, node) =>
    {
        Assert.Null(tree.Refusal(earned, ranks, node));
        return tree.Raise(ranks, node);
    });

    [Fact]
    public void The_points_left_are_the_earned_ones_without_those_the_ranks_took()
    {
        IReadOnlyList<SkillRank> ranks = Spend(s_tree, 5, SyntheticSkills.StrengthNode, SyntheticSkills.StrengthNode, SyntheticSkills.LandingNode);

        Assert.Equal([new SkillRank(SyntheticSkills.Strength.AssetId, 2), new SkillRank(SyntheticSkills.Landing.AssetId, 1)], ranks);
        Assert.Equal((5, 2), (SkillTree.PointsLeft(5, []), SkillTree.PointsLeft(5, ranks)));
    }

    // A player earns the points of their levels, and those of the first round once they have any experience.
    [Theory]
    [InlineData(1, 0, 0, 0, 0)]
    [InlineData(1, 1, 0, 0, 0)]
    [InlineData(1, 1, 0, 1, 1)]
    [InlineData(1, 1, 75, 1_000_000, 76)]
    [InlineData(2, 3, 5, 1_000, 13)]
    [InlineData(1, 0, 5, 1_000, 5)]
    public void Points_are_earned_by_levels_and_the_first_round(int pointsPerLevel, int firstRoundPoints, int level, long experience, int earned) =>
        Assert.Equal(earned, new SkillTree(SyntheticSkills.Tree, pointsPerLevel, firstRoundPoints).PointsEarned(level, experience));

    [Fact]
    public void A_lowered_level_keeps_the_skills_and_never_gives_negative_points()
    {
        IReadOnlyList<SkillRank> ranks = Spend(s_tree, 3, SyntheticSkills.StrengthNode, SyntheticSkills.StrengthNode, SyntheticSkills.StrengthNode);

        Assert.Equal(0, SkillTree.PointsLeft(1, ranks));
        Assert.Equal(SkillPointRefusal.NoPoints, s_tree.Refusal(1, ranks, SyntheticSkills.LandingNode));
        Assert.Equal(1, SkillTree.PointsLeft(4, ranks));
    }

    [Fact]
    public void A_point_needs_a_known_node_a_point_left_and_a_rank_left()
    {
        Assert.Equal(SkillPointRefusal.UnknownNode, s_tree.Refusal(Plenty, [], 1));
        Assert.Equal(SkillPointRefusal.NoPoints, s_tree.Refusal(0, [], SyntheticSkills.StrengthNode));
        IReadOnlyList<SkillRank> full = Spend(s_tree, Plenty, SyntheticSkills.StrengthNode, SyntheticSkills.StrengthNode, SyntheticSkills.StrengthNode);
        Assert.Equal(SkillPointRefusal.HighestRank, s_tree.Refusal(Plenty, full, SyntheticSkills.StrengthNode));
    }

    [Fact]
    public void A_node_needs_a_point_on_a_node_that_leads_to_it()
    {
        Assert.Equal(SkillPointRefusal.NoPath, s_tree.Refusal(Plenty, [], SyntheticSkills.LandingNode));
        Assert.Null(s_tree.Refusal(Plenty, Spend(s_tree, Plenty, SyntheticSkills.StrengthNode), SyntheticSkills.LandingNode));
    }

    [Fact]
    public void One_unlocked_parent_is_enough_unless_the_node_requires_all()
    {
        SkillTreeTable twoParents = SyntheticSkills.Tree with
        {
            Groups = [],
            Nodes = [.. SyntheticSkills.Tree.Nodes.Select(node => node.NodeId == SyntheticSkills.RetiredNode
                ? node with { ParentNodeIds = [SyntheticSkills.LandingNode, SyntheticSkills.WhistleNode] } : node)],
        };
        SkillTree any = new(twoParents, 1, 0);
        IReadOnlyList<SkillRank> ranks = Spend(any, Plenty, SyntheticSkills.StrengthNode, SyntheticSkills.LandingNode);
        Assert.Null(any.Refusal(Plenty, ranks, SyntheticSkills.RetiredNode));

        SkillTree all = new(twoParents with { Nodes = [.. twoParents.Nodes.Select(node => node with { RequireAllParents = true })] }, 1, 0);
        Assert.Equal(SkillPointRefusal.NoPath, all.Refusal(Plenty, ranks, SyntheticSkills.RetiredNode));
        Assert.Null(all.Refusal(Plenty, Spend(all, Plenty, SyntheticSkills.StrengthNode, SyntheticSkills.LandingNode, SyntheticSkills.WhistleNode), SyntheticSkills.RetiredNode));
    }

    [Fact]
    public void A_group_needs_its_branch_points_and_allows_only_some_of_its_nodes()
    {
        IReadOnlyList<SkillRank> two = Spend(s_tree, Plenty, SyntheticSkills.StrengthNode, SyntheticSkills.LandingNode);
        Assert.Equal(SkillPointRefusal.BranchPoints, s_tree.Refusal(Plenty, two, SyntheticSkills.WhistleNode));

        IReadOnlyList<SkillRank> three = s_tree.Raise(two, SyntheticSkills.StrengthNode);
        Assert.Null(s_tree.Refusal(Plenty, three, SyntheticSkills.RetiredNode));
        IReadOnlyList<SkillRank> whistle = s_tree.Raise(three, SyntheticSkills.WhistleNode);
        Assert.Equal(SkillPointRefusal.GroupTaken, s_tree.Refusal(Plenty, whistle, SyntheticSkills.RetiredNode));
    }

    [Fact]
    public void Each_node_taken_of_a_group_raises_the_branch_points_of_the_next()
    {
        SkillTree tree = new(SyntheticSkills.Tree with
        {
            Groups = [SyntheticSkills.Tree.Groups[0] with { MaxSelectable = 2, MinTotalInvestmentOverridePerUnlock = [2, 5] }],
        }, 1, 0);
        IReadOnlyList<SkillRank> first = Spend(tree, Plenty, SyntheticSkills.StrengthNode, SyntheticSkills.LandingNode, SyntheticSkills.WhistleNode);

        Assert.Equal(SkillPointRefusal.BranchPoints, tree.Refusal(Plenty, first, SyntheticSkills.RetiredNode));
        IReadOnlyList<SkillRank> five = tree.Raise(tree.Raise(first, SyntheticSkills.StrengthNode), SyntheticSkills.StrengthNode);
        Assert.Null(tree.Refusal(Plenty, five, SyntheticSkills.RetiredNode));
    }

    [Fact]
    public void Points_of_another_branch_do_not_count_for_a_node()
    {
        SkillTree tree = new(new SkillTreeTable([],
        [
            new SkillTreeNode("Conditioning", SyntheticSkills.Strength.AssetId, null, 3, 0, 1, null, false),
            new SkillTreeNode("Mobility", SyntheticSkills.Landing.AssetId, [3], 2, 0, 2, null, false),
            new SkillTreeNode("Mobility", SyntheticSkills.Whistle.AssetId, null, 1, 2, 3, [2], false),
        ], [1, 2]), 1, 0);
        IReadOnlyList<SkillRank> ranks = Spend(tree, Plenty, 1, 1, 1, 2);

        Assert.Equal(SkillPointRefusal.BranchPoints, tree.Refusal(Plenty, ranks, 3));
        Assert.Null(tree.Refusal(Plenty, tree.Raise(ranks, 2), 3));
    }

    [Fact]
    public void Skills_and_ranks_the_tree_no_longer_has_are_dropped_and_their_points_are_free()
    {
        IReadOnlyList<SkillRank> ranks = Spend(s_tree, Plenty, SyntheticSkills.StrengthNode, SyntheticSkills.StrengthNode, SyntheticSkills.StrengthNode, SyntheticSkills.LandingNode);
        Assert.Same(ranks, s_tree.Fit(ranks));

        SkillTree smaller = new(new SkillTreeTable([], [SyntheticSkills.Tree.Nodes[0] with { ChildNodeIds = null, MaxLevel = 2 }], SyntheticSkills.Tree.RootNodeIds), 1, 0);
        IReadOnlyList<SkillRank> fit = smaller.Fit(ranks);
        Assert.Equal([new SkillRank(SyntheticSkills.Strength.AssetId, 2)], fit);
        Assert.Equal((0, 2), (SkillTree.PointsLeft(4, ranks), SkillTree.PointsLeft(4, fit)));
    }

    [Fact]
    public void Broken_ranks_are_refused()
    {
        SkillRank[][] broken = [[new SkillRank(1, 0)], [new SkillRank(1, -1)], [new SkillRank(0, 1)], [new SkillRank(1, 1), new SkillRank(1, 2)], [null!],
            [.. Enumerable.Range(1, SkillRanks.Maximum + 1).Select(id => new SkillRank(id, 1))]];

        Assert.All(broken, ranks => Assert.Throws<InvalidDataException>(() => SkillRanks.Copy(ranks)));
        Assert.Equal(SkillRanks.Maximum, SkillRanks.Copy([.. Enumerable.Range(1, SkillRanks.Maximum).Select(id => new SkillRank(id, 1))]).Count);
    }
}
