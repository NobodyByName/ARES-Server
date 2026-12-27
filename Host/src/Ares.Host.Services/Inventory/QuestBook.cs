using System.Globalization;
using Ares.Common.Game.Quests;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Services.Inventory;

/// <summary>
/// Which quests a player has, and how far they are. A quest opens once every quest before it is completed; the client gets the
/// open ones, the accepted ones and the completed ones, and hears nothing of the others.
/// </summary>
internal sealed class QuestBook(IReadOnlyList<QuestDefinition> quests)
{
    private const string NoETag = "ares-host-quest";

    private readonly Dictionary<int, QuestDefinition> _byId = quests.ToDictionary(quest => quest.Id);

    /// <summary>The quest with <paramref name="questId"/>, or null.</summary>
    internal QuestDefinition? Quest(int questId) => _byId.GetValueOrDefault(questId);

    /// <summary>The state the player has a quest in, see <see cref="QuestStatuses"/>; null while it is not open.</summary>
    internal static string? State(IReadOnlyList<PlayerQuestState> saved, QuestDefinition quest) =>
        saved.FirstOrDefault(state => state.QuestId == quest.Id)?.State
        ?? (quest.Prerequisites.All(before => saved.Any(state => state.QuestId == before && state.State == QuestStatuses.Completed)) ? QuestStatuses.Awaiting : null);

    /// <summary>The player's quests as the client gets them, in the order of the definitions.</summary>
    internal IReadOnlyList<QuestState> Project(long userId, IReadOnlyList<PlayerQuestState> saved)
    {
        Dictionary<int, PlayerQuestState> byQuest = saved.ToDictionary(state => state.QuestId);
        return [.. quests.Where(quest => State(saved, quest) is not null).Select(Projected)];

        QuestState Projected(QuestDefinition quest)
        {
            PlayerQuestState? state = byQuest.GetValueOrDefault(quest.Id);
            // Only completed quests are named as the ones before it: an operator can hand out a quest whose turn has not come.
            return new QuestState(
                quest.Id,
                InstanceId(userId, quest.Id),
                state?.State ?? QuestStatuses.Awaiting,
                [.. Goals(quest, state).Select(goal => new QuestObjectiveState(goal.Amount, goal.GoalId))],
                [.. quest.Prerequisites.Where(before => byQuest.GetValueOrDefault(before)?.State == QuestStatuses.Completed)
                    .Select(before => new QuestInstanceEdge(InstanceId(userId, before), QuestStatuses.Completed))],
                state?.ETag ?? NoETag,
                0,
                state?.UpdatedAt ?? 0);
        }
    }

    /// <summary>The quest the player's instance id <paramref name="instanceId"/> stands for, or null.</summary>
    internal QuestDefinition? Find(long userId, string? instanceId) =>
        quests.FirstOrDefault(quest => string.Equals(InstanceId(userId, quest.Id), instanceId, StringComparison.OrdinalIgnoreCase));

    /// <summary>The accepted quests, as a player takes them into a raid.</summary>
    internal IReadOnlyList<AcceptedQuest> Accepted(IReadOnlyList<PlayerQuestState> saved) =>
        [.. saved.Where(state => state.State == QuestStatuses.Accepted && _byId.ContainsKey(state.QuestId))
            .Select(state => new AcceptedQuest(state.QuestId, Goals(_byId[state.QuestId], state)))];

    /// <summary>The items the player's accepted quests want them to own.</summary>
    internal IReadOnlySet<long> WantedItems(IReadOnlyList<PlayerQuestState> saved) =>
        Accepted(saved).SelectMany(quest => _byId[quest.QuestId].Goals.Values).Select(goal => goal.Action).OfType<QuestAction>()
            .Where(action => action.CountsOwnedItems).Select(action => action.Number(QuestParameters.Item)).ToHashSet();

    /// <summary>
    /// The player's quests after a raid. Only goals of accepted quests that raids count get further, never back and never beyond
    /// what the goal asks for; anything else in <paramref name="progress"/> is left out.
    /// </summary>
    internal IReadOnlyList<PlayerQuestState> WithProgress(IReadOnlyList<PlayerQuestState> saved, IReadOnlyList<QuestProgress> progress, string etag, long updatedAt)
    {
        ILookup<int, QuestProgress> byQuest = progress.ToLookup(goal => goal.QuestId);
        return byQuest.Count == 0 ? saved : [.. saved.Select(Advanced)];

        PlayerQuestState Advanced(PlayerQuestState state)
        {
            if (state.State != QuestStatuses.Accepted || Quest(state.QuestId) is not { } quest)
            {
                return state;
            }

            Dictionary<int, int> amounts = state.Goals.ToDictionary(goal => goal.GoalId, goal => goal.Amount);
            bool changed = false;
            foreach (QuestProgress reported in byQuest[state.QuestId])
            {
                if (quest.Goals.GetValueOrDefault(reported.GoalId)?.Action is not { CountsOwnedItems: false } action)
                {
                    continue;
                }

                int amount = Math.Min(reported.Amount, action.Amount);
                if (amount > amounts.GetValueOrDefault(reported.GoalId))
                {
                    amounts[reported.GoalId] = amount;
                    changed = true;
                }
            }

            return changed ? state with { Goals = [.. amounts.Select(pair => new QuestGoalAmount(pair.Key, pair.Value))], ETag = etag, UpdatedAt = updatedAt } : state;
        }
    }

    // An update of the definitions can take a goal away that the player had begun.
    private static IReadOnlyList<QuestGoalAmount> Goals(QuestDefinition quest, PlayerQuestState? state) =>
        [.. (state?.Goals ?? []).Where(goal => quest.Goals.ContainsKey(goal.GoalId))];

    private static string InstanceId(long userId, int questId) => InventoryProjection.StructuralId(userId, "quests/" + questId.ToString(CultureInfo.InvariantCulture));
}
