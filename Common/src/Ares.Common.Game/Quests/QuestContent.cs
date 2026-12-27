using System.Globalization;
using Ares.Common.Game.Content;
using Ares.Structs.Backend.Progression;

namespace Ares.Common.Game.Quests;

/// <summary>Checks the quests of <c>content/quests.json</c> and builds their goal trees.</summary>
internal static class QuestContent
{
    private static readonly Dictionary<string, QuestGoalKind> s_kinds = new(StringComparer.Ordinal)
    {
        [QuestObjectiveNodeKinds.Atomic] = QuestGoalKind.Atomic,
        [QuestObjectiveNodeKinds.AllOf] = QuestGoalKind.AllOf,
        [QuestObjectiveNodeKinds.AnyOf] = QuestGoalKind.AnyOf,
        [QuestObjectiveNodeKinds.AnyOfExclusive] = QuestGoalKind.AnyOfExclusive,
        [QuestObjectiveNodeKinds.Sequence] = QuestGoalKind.Sequence,
        [QuestObjectiveNodeKinds.NOf] = QuestGoalKind.NOf,
    };

    private static readonly HashSet<string> s_actions = new(StringComparer.Ordinal)
    {
        QuestActionTypes.Damage,
        QuestActionTypes.Deliver,
        QuestActionTypes.DestroyConstructablePart,
        QuestActionTypes.HealInstance,
        QuestActionTypes.Interact,
        QuestActionTypes.KillEnemy,
        QuestActionTypes.Obtain,
        QuestActionTypes.Photo,
        QuestActionTypes.Ping,
        QuestActionTypes.VisitPoi,
    };

    /// <summary>The checked quests, in the order of the file.</summary>
    /// <exception cref="AresContentException">A quest contradicts itself or another one.</exception>
    internal static IReadOnlyList<QuestDefinition> Resolve(IReadOnlyList<QuestDescription> descriptions, Func<string, AresContentException> invalid)
    {
        if (descriptions.GroupBy(quest => quest.GameAssetId).FirstOrDefault(group => group.Key == 0 || group.Count() > 1) is { } repeated)
        {
            throw invalid($"defines quest {repeated.Key} twice, or it is 0");
        }

        if (descriptions.SelectMany(quest => quest.QuestObjectiveNodes).GroupBy(node => node.GameAssetId).FirstOrDefault(group => group.Key == 0 || group.Count() > 1) is { } shared)
        {
            throw invalid($"defines goal {shared.Key} twice, or it is 0");
        }

        QuestDefinition[] quests = [.. descriptions.Select(quest => Quest(quest, problem => invalid($"quest {quest.GameAssetId} {problem}")))];
        CheckOrder(descriptions, invalid);
        return Array.AsReadOnly(quests);
    }

    private static QuestDefinition Quest(QuestDescription quest, Func<string, AresContentException> invalid)
    {
        if (string.IsNullOrWhiteSpace(quest.Title))
        {
            throw invalid("must have a title");
        }

        if (new[] { quest.AcceptRewardPackage, quest.CompleteRewardPackage, quest.OptionalsCompleteRewardPackage }
            .Any(package => package?.RewardedItems?.Any(item => item.GameAssetId == 0 || item.Amount <= 0) == true))
        {
            throw invalid("must give positive amounts of items");
        }

        if (quest.AutoAccept || quest.AutoComplete)
        {
            throw invalid("sets autoAccept or autoComplete, which is not supported yet: players accept and complete every quest themselves");
        }

        Dictionary<int, QuestObjectiveNode> nodes = quest.QuestObjectiveNodes.ToDictionary(node => node.GameAssetId);
        Dictionary<int, QuestGoal> goals = [];
        HashSet<int> seen = [];
        QuestGoal root = Goal(quest.RootObjectiveGameAssetId);
        return goals.Count == nodes.Count ? new QuestDefinition(quest, root, goals.AsReadOnly())
            : throw invalid($"has goal {nodes.Keys.First(id => !goals.ContainsKey(id))}, which no group holds");

        QuestGoal Goal(int id)
        {
            // A goal that comes up twice is in two groups, or in itself.
            if (!seen.Add(id) || !nodes.TryGetValue(id, out QuestObjectiveNode? node))
            {
                throw invalid($"names goal {id}, which it does not have or which another group holds too");
            }

            if (!s_kinds.TryGetValue(node.Kind, out QuestGoalKind kind))
            {
                throw invalid($"goal {id} has the unknown kind {node.Kind} (known: {string.Join(", ", s_kinds.Keys)})");
            }

            if (node.RoundConstraint is not (QuestRoundConstraints.Unspecified or QuestRoundConstraints.InOneRound))
            {
                throw invalid($"goal {id} has the unknown roundConstraint {node.RoundConstraint}");
            }

            if (kind == QuestGoalKind.Atomic ? node.Action is null || node.ChildGameAssetIds.Count > 0 : node.Action is not null || node.ChildGameAssetIds.Count == 0)
            {
                throw invalid($"goal {id} must have an action and no children, or children and no action as a group");
            }

            if (kind == QuestGoalKind.NOf ? node.RequiredCount < 1 || node.RequiredCount > node.ChildGameAssetIds.Count : node.RequiredCount != 0)
            {
                throw invalid($"goal {id} must have a requiredCount from 1 to its number of children as {QuestObjectiveNodeKinds.NOf}, and 0 as anything else");
            }

            QuestAction? action = node.Action is { } described ? Action(id, described, invalid) : null;
            QuestGoal goal = new(id, kind, action, [.. node.ChildGameAssetIds.Select(Goal)], node.RequiredCount,
                node.RoundConstraint == QuestRoundConstraints.InOneRound, node.Hidden, node.Optional);
            goals.Add(id, goal);
            return goal;
        }
    }

    private static QuestAction Action(int goal, QuestObjectiveAction action, Func<string, AresContentException> invalid)
    {
        if (!s_actions.Contains(action.Type))
        {
            throw invalid($"goal {goal} has the unknown action {action.Type} (known: {string.Join(", ", s_actions)})");
        }

        if (action.Amount <= 0)
        {
            throw invalid($"goal {goal} must have a positive amount");
        }

        Dictionary<string, string> parameters = new(StringComparer.Ordinal);
        foreach ((string name, string value) in action.Parameters)
        {
            if (value is not ("" or QuestParameters.True or QuestParameters.False) && !long.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _))
            {
                throw invalid($"goal {goal} has the parameter {name} with the value {value}, which is no whole number, true or false");
            }

            if (!parameters.TryAdd(name, value))
            {
                throw invalid($"goal {goal} has the parameter {name} twice");
            }
        }

        QuestAction result = new(action.Type, action.Amount, action.MapIds, parameters.AsReadOnly());
        return result.CountsOwnedItems && result.Number(QuestParameters.Item) == 0 ? throw invalid($"goal {goal} must name an item in the parameter {QuestParameters.Item}") : result;
    }

    // Every quest must open at some point: its prerequisites exist, and none waits for itself.
    private static void CheckOrder(IReadOnlyList<QuestDescription> quests, Func<string, AresContentException> invalid)
    {
        HashSet<int> known = [.. quests.Select(quest => quest.GameAssetId)];
        foreach (QuestDescription quest in quests)
        {
            if (quest.QuestEdges.FirstOrDefault(edge => !known.Contains(edge.QuestGameAssetId) || edge.RequiredState != QuestStatuses.Completed) is { } edge)
            {
                throw invalid($"quest {quest.GameAssetId} waits for quest {edge.QuestGameAssetId} in state {edge.RequiredState}: it must be a quest of this file, in state {QuestStatuses.Completed}");
            }
        }

        List<QuestDescription> waiting = [.. quests];
        HashSet<int> opened = [];
        while (waiting.Count > 0)
        {
            QuestDescription[] next = [.. waiting.Where(quest => quest.QuestEdges.All(edge => opened.Contains(edge.QuestGameAssetId)))];
            if (next.Length == 0)
            {
                throw invalid($"quest {waiting[0].GameAssetId} never opens: the quests before it wait for each other");
            }

            opened.UnionWith(next.Select(quest => quest.GameAssetId));
            _ = waiting.RemoveAll(quest => opened.Contains(quest.GameAssetId));
        }
    }
}
