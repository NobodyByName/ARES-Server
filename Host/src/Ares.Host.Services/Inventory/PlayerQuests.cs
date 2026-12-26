using System.Text.Json.Serialization;

namespace Ares.Host.Services.Inventory;

/// <summary>Persisted progress for one objective inside a player's quest.</summary>
/// <param name="Id">The objective id from the quest definition.</param>
/// <param name="Progress">Current progress, clamped to the objective target.</param>
public sealed record PlayerQuestObjectiveState(string Id, long Progress);

/// <summary>Persisted state of one quest for a player.</summary>
/// <param name="GameAssetId">Quest definition id.</param>
/// <param name="Status">Current lifecycle status (<c>available</c>, <c>active</c>, <c>completed</c>, or <c>claimed</c>).</param>
/// <param name="Objectives">Progress entries for each objective in the quest.</param>
public sealed record PlayerQuestState(
    int GameAssetId,
    string Status,
    IReadOnlyList<PlayerQuestObjectiveState> Objectives)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? AcceptedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? CompletedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? ClaimedAt { get; init; }
}

/// <summary>A gameplay event that can advance matching active quest objectives.</summary>
/// <param name="Kind">Objective kind to advance (see <see cref="Ares.Common.Game.Quests.QuestObjectiveKinds"/>).</param>
/// <param name="Amount">Positive increment to apply.</param>
/// <param name="TargetItem">Item technical name for <c>collect_item</c> objectives.</param>
/// <param name="TargetTag">Optional target tag for <c>deal_damage</c> / <c>kill_enemy</c> objectives.</param>
public sealed record QuestProgressEvent(
    string Kind,
    long Amount = 1,
    string? TargetItem = null,
    string? TargetTag = null);
