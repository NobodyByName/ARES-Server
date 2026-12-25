using System.Text.Json.Serialization;

namespace Ares.Structs.Backend.Progression;

/// <summary>Lifecycle states of a player's quest.</summary>
public static class QuestStatuses
{
    public const string Available = "available";
    public const string Active = "active";
    public const string Completed = "completed";
    public const string Claimed = "claimed";
}

/// <summary>Wire state of one objective inside a player's quest.</summary>
public sealed record QuestObjectiveState(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("progress")] long Progress,
    [property: JsonPropertyName("target")] long Target,
    [property: JsonPropertyName("completed")] bool Completed);

/// <summary>Wire state of one quest for a player.</summary>
public sealed record QuestState(
    [property: JsonPropertyName("gameAssetId")] int GameAssetId,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("objectives")] IReadOnlyList<QuestObjectiveState> Objectives,
    [property: JsonPropertyName("acceptedAt"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] long? AcceptedAt = null,
    [property: JsonPropertyName("completedAt"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] long? CompletedAt = null,
    [property: JsonPropertyName("claimedAt"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] long? ClaimedAt = null);

/// <summary>Request of <c>POST /v1/pioneer/quests/accept</c> and <c>POST /v1/pioneer/quests/claim</c>.</summary>
public sealed record QuestActionRequest(
    [property: JsonPropertyName("gameAssetId")] int GameAssetId);

/// <summary>Response of <c>POST /v1/pioneer/quests/accept</c> and <c>POST /v1/pioneer/quests/claim</c>.</summary>
public sealed record QuestActionResponse(
    [property: JsonPropertyName("quest")] QuestState Quest,
    [property: JsonPropertyName("changeset")] Changeset Changeset);
