using System.Text.Json.Serialization;

namespace Ares.Structs.Backend.Progression;

/// <summary>
/// The skill tree of <see cref="GameDataResponse"/>. The client draws one branch per category from its root node down, reads
/// the player's level of each skill as the owned amount of the item <see cref="SkillTreeNode.CharacterSkillId"/>, and the
/// points left to spend as the owned amount of the skill points item.
/// </summary>
/// <param name="Groups">The nodes of which a player can take only some.</param>
/// <param name="Nodes">Every node of every branch.</param>
/// <param name="RootNodeIds">The first node of each branch.</param>
public sealed record SkillTreeTable(
    [property: JsonPropertyName("groups")] IReadOnlyList<SkillTreeNodeGroup> Groups,
    [property: JsonPropertyName("nodes")] IReadOnlyList<SkillTreeNode> Nodes,
    [property: JsonPropertyName("rootNodeIds")] IReadOnlyList<long> RootNodeIds);

/// <summary>One skill of the tree.</summary>
/// <param name="Category">The branch: <c>Conditioning</c>, <c>Mobility</c> or <c>Survival</c>.</param>
/// <param name="CharacterSkillId">Asset id of the skill, also the id of the item its level is read from.</param>
/// <param name="ChildNodeIds">The nodes this one leads to; null for none.</param>
/// <param name="MaxLevel">The most points a player can spend on the skill.</param>
/// <param name="MinTotalInvestment">Points the player must have spent in the branch first.</param>
/// <param name="NodeId">Id the other nodes, the groups and <see cref="UpgradeSkillRequest"/> name the node by.</param>
/// <param name="ParentNodeIds">The nodes that lead to this one; null for the first node of a branch.</param>
/// <param name="RequireAllParents">Whether every parent needs a point, instead of any one of them. The client does not read it.</param>
public sealed record SkillTreeNode(
    [property: JsonPropertyName("category")] string Category,
    [property: JsonPropertyName("characterSkillId")] long CharacterSkillId,
    [property: JsonPropertyName("childNodeIds")] IReadOnlyList<long>? ChildNodeIds,
    [property: JsonPropertyName("maxLevel")] int MaxLevel,
    [property: JsonPropertyName("minTotalInvestment")] int MinTotalInvestment,
    [property: JsonPropertyName("nodeId")] long NodeId,
    [property: JsonPropertyName("parentNodeIds")] IReadOnlyList<long>? ParentNodeIds,
    [property: JsonPropertyName("requireAllParents")] bool RequireAllParents);

/// <summary>Nodes of one branch of which a player can take only some.</summary>
/// <param name="GroupId">The group's id.</param>
/// <param name="MaxSelectable">How many of the nodes a player can take.</param>
/// <param name="MinTotalInvestmentOverridePerUnlock">
/// Points the player must have spent in the branch to take the first node, the second and so on, instead of the node's own
/// <see cref="SkillTreeNode.MinTotalInvestment"/>.
/// </param>
/// <param name="NodeIds">The nodes.</param>
public sealed record SkillTreeNodeGroup(
    [property: JsonPropertyName("groupId")] long GroupId,
    [property: JsonPropertyName("maxSelectable")] int MaxSelectable,
    [property: JsonPropertyName("minTotalInvestmentOverridePerUnlock")] IReadOnlyList<int> MinTotalInvestmentOverridePerUnlock,
    [property: JsonPropertyName("nodeIds")] IReadOnlyList<long> NodeIds);

/// <summary>The inventory item an unlocked skill is: its asset id is the skill's, its amount the rank.</summary>
public static class CharacterSkillItem
{
    /// <summary><c>itemType</c> of every skill's item description.</summary>
    public const string ItemType = "CharacterSkill";
}

/// <summary>Request of <c>POST /v1/pioneer/skill-tree/upgrade-skill</c>: spends one point on a node.</summary>
/// <param name="NodeId">The node (<see cref="SkillTreeNode.NodeId"/>).</param>
public sealed record UpgradeSkillRequest([property: JsonPropertyName("nodeId")] long NodeId);
