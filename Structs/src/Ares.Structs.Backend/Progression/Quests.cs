using System.Text.Json.Serialization;

namespace Ares.Structs.Backend.Progression;

/// <summary>States of a player's quest.</summary>
public static class QuestStatuses
{
    /// <summary>Open, but not accepted yet.</summary>
    public const string Awaiting = "AWAITING";

    /// <summary>The player works on it, or can hand it in.</summary>
    public const string Accepted = "ACCEPTED";

    /// <summary>Handed in, with its reward.</summary>
    public const string Completed = "COMPLETED";
}

/// <summary>How far a player is with one goal of a quest.</summary>
/// <param name="Amount">How much of the goal is done.</param>
/// <param name="GameAssetId">The goal's node in the quest's definition.</param>
public sealed record QuestObjectiveState(
    [property: JsonPropertyName("amount")] int Amount,
    [property: JsonPropertyName("gameAssetId")] int GameAssetId);

/// <summary>A quest of the player that must be in a state before another one opens.</summary>
/// <param name="QuestInstanceId">The player's own id of the quest that comes first.</param>
/// <param name="RequiredState">The state it must be in, see <see cref="QuestStatuses"/>.</param>
public sealed record QuestInstanceEdge(
    [property: JsonPropertyName("questInstanceId")] string QuestInstanceId,
    [property: JsonPropertyName("requiredState")] string RequiredState);

/// <summary>A player's quest.</summary>
/// <param name="GameAssetId">The quest's definition.</param>
/// <param name="InstanceId">The player's own id of the quest, a UUID: requests name it by this.</param>
/// <param name="State">See <see cref="QuestStatuses"/>.</param>
/// <param name="Objectives">The goals with progress.</param>
/// <param name="Edges">The quests before it.</param>
/// <param name="ETag">Version of the quest.</param>
/// <param name="ExpiresAt">When the quest goes away; zero for never.</param>
/// <param name="UpdatedAt">When it last changed.</param>
public sealed record QuestState(
    [property: JsonPropertyName("gameAssetId")] int GameAssetId,
    [property: JsonPropertyName("instanceId")] string InstanceId,
    [property: JsonPropertyName("state")] string State,
    [property: JsonPropertyName("objectives")] IReadOnlyList<QuestObjectiveState> Objectives,
    [property: JsonPropertyName("edges")] IReadOnlyList<QuestInstanceEdge> Edges,
    [property: JsonPropertyName("etag")] string ETag,
    [property: JsonPropertyName("expiresAt")] long ExpiresAt,
    [property: JsonPropertyName("updatedAt")] long UpdatedAt);
