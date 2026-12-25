using System.Text.Json.Serialization;
using Ares.Common.Game.Content;
using Ares.Structs.Backend.Progression;

namespace Ares.Common.Game.Quests;

/// <summary>Supported quest objective kinds in the ARES quests skeleton.</summary>
public static class QuestObjectiveKinds
{
    public const string ExtractRaid = "extract_raid";
    public const string CompleteRaid = "complete_raid";
    public const string CollectItem = "collect_item";
    public const string DealDamage = "deal_damage";
    public const string KillEnemy = "kill_enemy";

    public static IReadOnlySet<string> All { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        ExtractRaid,
        CompleteRaid,
        CollectItem,
        DealDamage,
        KillEnemy,
    };
}

/// <summary>An item reward granted when a quest is claimed.</summary>
public sealed record QuestRewardItem(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("amount")] long Amount);

/// <summary>Rewards granted when a quest is claimed.</summary>
public sealed record QuestRewardDefinition(
    [property: JsonPropertyName("experience")] long Experience,
    [property: JsonPropertyName("items")] IReadOnlyList<QuestRewardItem> Items);

/// <summary>One objective inside a quest definition.</summary>
public sealed record QuestObjectiveDefinition(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("target")] long Target,
    [property: JsonPropertyName("targetItem")] string? TargetItem = null,
    [property: JsonPropertyName("targetTag")] string? TargetTag = null,
    [property: JsonPropertyName("description")] string? Description = null);

/// <summary>A configured quest loaded from <c>content/quests.json</c>.</summary>
public sealed record QuestDefinition(
    [property: JsonPropertyName("gameAssetId")] int GameAssetId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("trader")] string Trader,
    [property: JsonPropertyName("tags")] IReadOnlyList<string> Tags,
    [property: JsonPropertyName("prerequisiteQuestIds")] IReadOnlyList<int> PrerequisiteQuestIds,
    [property: JsonPropertyName("objectives")] IReadOnlyList<QuestObjectiveDefinition> Objectives,
    [property: JsonPropertyName("reward")] QuestRewardDefinition Reward,
    [property: JsonPropertyName("autoAccept")] bool AutoAccept = false)
{
    /// <summary>Projects this definition to the game-data wire description.</summary>
    public QuestDescription ToDescription() => new(GameAssetId, Title, Description, [], [], [], Tags);
}

/// <summary>Root JSON document for <c>content/quests.json</c>.</summary>
internal sealed record QuestsDocument(
    [property: JsonPropertyName("quests")] IReadOnlyList<QuestDefinition> Quests);

/// <summary>Validates configured quest definitions.</summary>
internal static class QuestContent
{
    internal static IReadOnlyList<QuestDefinition> Resolve(QuestsDocument document, Func<string, AresContentException> invalid)
    {
        if (document.Quests.Count == 0)
        {
            throw invalid("must define at least one quest (game startup needs at least one quest definition)");
        }

        Dictionary<int, QuestDefinition> byId = [];
        foreach (QuestDefinition quest in document.Quests)
        {
            if (quest.GameAssetId <= 0)
            {
                throw invalid($"quest id {quest.GameAssetId} must be positive");
            }

            if (!byId.TryAdd(quest.GameAssetId, quest))
            {
                throw invalid($"defines quest {quest.GameAssetId} twice");
            }

            if (string.IsNullOrWhiteSpace(quest.Title) || string.IsNullOrWhiteSpace(quest.Description) || string.IsNullOrWhiteSpace(quest.Trader))
            {
                throw invalid($"quest {quest.GameAssetId} must have a non-empty title, description, and trader");
            }

            if (quest.Objectives.Count == 0)
            {
                throw invalid($"quest {quest.GameAssetId} must have at least one objective");
            }

            HashSet<string> objectiveIds = new(StringComparer.Ordinal);
            foreach (QuestObjectiveDefinition objective in quest.Objectives)
            {
                if (string.IsNullOrWhiteSpace(objective.Id) || !objectiveIds.Add(objective.Id))
                {
                    throw invalid($"quest {quest.GameAssetId} has a missing or duplicate objective id '{objective.Id}'");
                }

                if (!QuestObjectiveKinds.All.Contains(objective.Kind))
                {
                    throw invalid($"quest {quest.GameAssetId} objective '{objective.Id}' has unknown kind '{objective.Kind}'");
                }

                if (objective.Target <= 0)
                {
                    throw invalid($"quest {quest.GameAssetId} objective '{objective.Id}' must have a positive target");
                }

                if (objective.Kind == QuestObjectiveKinds.CollectItem && string.IsNullOrWhiteSpace(objective.TargetItem))
                {
                    throw invalid($"quest {quest.GameAssetId} objective '{objective.Id}' of kind '{QuestObjectiveKinds.CollectItem}' must name targetItem");
                }
            }

            if (quest.Reward.Experience < 0 || quest.Reward.Items.Any(item => string.IsNullOrWhiteSpace(item.Item) || item.Amount <= 0))
            {
                throw invalid($"quest {quest.GameAssetId} must have non-negative experience and positive reward item amounts");
            }
        }

        foreach (QuestDefinition quest in document.Quests)
        {
            foreach (int prerequisite in quest.PrerequisiteQuestIds)
            {
                if (prerequisite == quest.GameAssetId)
                {
                    throw invalid($"quest {quest.GameAssetId} cannot depend on itself");
                }

                if (!byId.ContainsKey(prerequisite))
                {
                    throw invalid($"quest {quest.GameAssetId} depends on unknown prerequisite quest {prerequisite}");
                }
            }
        }

        return document.Quests;
    }
}
