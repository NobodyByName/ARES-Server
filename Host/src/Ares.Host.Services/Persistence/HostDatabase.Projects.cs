using MongoDB.Bson;
using MongoDB.Driver;

namespace Ares.Host.Services.Persistence;

/// <summary>A player's progress in a project stored in MongoDB.</summary>
public sealed record ProjectRecord(
    string ProjectId,
    long UserId,
    int Stage,
    IReadOnlyDictionary<string, int> Goals,
    long StartedAt,
    long UpdatedAt,
    long? CompletedAt);

/// <summary>A player's expedition state (reward claim and stash item references) stored in MongoDB.</summary>
public sealed record ExpeditionRecord(
    string ExpeditionId,
    long UserId,
    long? RewardClaimedAt,
    IReadOnlyList<string> StashItemIds,
    long UpdatedAt);

/// <summary>
/// Project and expedition collections: <c>projects</c> (one document per player and project: <c>_id</c>
/// "player:projectId", <c>player</c>, <c>projectId</c>, <c>stage</c>, <c>goals</c>, <c>startedAt</c>,
/// <c>updatedAt</c>, <c>completedAt</c>) and <c>expeditions</c> (one document per player and expedition:
/// <c>_id</c> "player:expeditionId", <c>player</c>, <c>expeditionId</c>, <c>rewardClaimedAt</c>,
/// <c>stashItemIds</c>, <c>updatedAt</c>).
/// </summary>
public sealed partial class HostDatabase
{
    private IMongoCollection<BsonDocument> Projects => _accounts.Database.GetCollection<BsonDocument>("projects");

    private IMongoCollection<BsonDocument> Expeditions => _accounts.Database.GetCollection<BsonDocument>("expeditions");

    /// <summary>The projects of <paramref name="userId"/>, oldest start first.</summary>
    internal IReadOnlyList<ProjectRecord> ProjectsOf(long userId)
    {
        List<BsonDocument> records = Execute(() => Projects.Find(new BsonDocument("player", PlayerId(userId)))
            .Sort(new BsonDocument { ["startedAt"] = 1, ["_id"] = 1 }).ToList());
        return [.. records.Select(DecodeProject)];
    }

    /// <summary>Starts <paramref name="projectId"/> for <paramref name="userId"/> when it has not been started yet.</summary>
    /// <returns>True when the project was created; false when it already existed.</returns>
    internal bool StartProject(long userId, string projectId, long now)
    {
        string playerId = PlayerId(userId);
        string id = playerId + ":" + projectId;
        UpdateResult result = Execute(() => Projects.UpdateOne(
            new BsonDocument("_id", id),
            Builders<BsonDocument>.Update
                .SetOnInsert("player", playerId)
                .SetOnInsert("projectId", projectId)
                .SetOnInsert("stage", 0)
                .SetOnInsert("goals", new BsonDocument())
                .SetOnInsert("startedAt", now)
                .SetOnInsert("updatedAt", now)
                .SetOnInsert("completedAt", BsonNull.Value),
            new UpdateOptions { IsUpsert = true }));
        return result.UpsertedId is not null;
    }

    /// <summary>Sets the stage and a goal's progress for an active, non-completed project.</summary>
    /// <returns>True when the project was updated; false when missing or already completed.</returns>
    internal bool SetProjectGoal(long userId, string projectId, int stage, string goalId, int progress, long now)
    {
        BsonDocument filter = new()
        {
            ["_id"] = PlayerId(userId) + ":" + projectId,
            ["completedAt"] = BsonNull.Value,
        };
        UpdateDefinition<BsonDocument> update = Builders<BsonDocument>.Update
            .Set("stage", stage)
            .Set($"goals.{goalId}", progress)
            .Set("updatedAt", now);
        return Execute(() => Projects.UpdateOne(filter, update)).MatchedCount == 1;
    }

    /// <summary>Marks an active, non-completed project as completed.</summary>
    /// <returns>True when the project changed.</returns>
    internal bool CompleteProject(long userId, string projectId, long now)
    {
        BsonDocument filter = new()
        {
            ["_id"] = PlayerId(userId) + ":" + projectId,
            ["completedAt"] = BsonNull.Value,
        };
        UpdateDefinition<BsonDocument> update = Builders<BsonDocument>.Update
            .Set("completedAt", now)
            .Set("updatedAt", now);
        return Execute(() => Projects.UpdateOne(filter, update)).ModifiedCount == 1;
    }

    /// <summary>The expeditions of <paramref name="userId"/>, oldest update first.</summary>
    internal IReadOnlyList<ExpeditionRecord> ExpeditionsOf(long userId)
    {
        List<BsonDocument> records = Execute(() => Expeditions.Find(new BsonDocument("player", PlayerId(userId)))
            .Sort(new BsonDocument { ["updatedAt"] = 1, ["_id"] = 1 }).ToList());
        return [.. records.Select(DecodeExpedition)];
    }

    /// <summary>Marks an expedition's reward as claimed once, creating the expedition record if absent.</summary>
    /// <returns>True when the reward was newly claimed; false when it had already been claimed.</returns>
    internal bool ClaimExpeditionReward(long userId, string expeditionId, long now)
    {
        string playerId = PlayerId(userId);
        string id = playerId + ":" + expeditionId;
        UpdateResult insert = Execute(() => Expeditions.UpdateOne(
            new BsonDocument("_id", id),
            Builders<BsonDocument>.Update
                .SetOnInsert("player", playerId)
                .SetOnInsert("expeditionId", expeditionId)
                .SetOnInsert("rewardClaimedAt", now)
                .SetOnInsert("stashItemIds", new BsonArray())
                .SetOnInsert("updatedAt", now),
            new UpdateOptions { IsUpsert = true }));
        if (insert.UpsertedId is not null)
        {
            return true;
        }

        BsonDocument unclaimedFilter = new()
        {
            ["_id"] = id,
            ["rewardClaimedAt"] = BsonNull.Value,
        };
        return Execute(() => Expeditions.UpdateOne(
            unclaimedFilter,
            Builders<BsonDocument>.Update.Set("rewardClaimedAt", now).Set("updatedAt", now))).ModifiedCount == 1;
    }

    /// <summary>Replaces the stash item IDs stored for an expedition, creating the record if absent.</summary>
    internal void SetExpeditionStash(long userId, string expeditionId, IReadOnlyList<string> itemIds, long now)
    {
        string playerId = PlayerId(userId);
        string id = playerId + ":" + expeditionId;
        BsonArray stash = new(itemIds);
        Execute(() => Expeditions.UpdateOne(
            new BsonDocument("_id", id),
            Builders<BsonDocument>.Update
                .SetOnInsert("player", playerId)
                .SetOnInsert("expeditionId", expeditionId)
                .SetOnInsert("rewardClaimedAt", BsonNull.Value)
                .Set("stashItemIds", stash)
                .Set("updatedAt", now),
            new UpdateOptions { IsUpsert = true }));
    }

    private void InitializeProjects()
    {
        Execute(() => Projects.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys.Ascending("player").Ascending("startedAt"))));
        Execute(() => Expeditions.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys.Ascending("player").Ascending("updatedAt"))));
    }

    private void DeleteProjects(IClientSessionHandle session, string playerId, CancellationToken cancellationToken)
    {
        Projects.DeleteMany(session, new BsonDocument("player", playerId), cancellationToken: cancellationToken);
        Expeditions.DeleteMany(session, new BsonDocument("player", playerId), cancellationToken: cancellationToken);
    }

    private static ProjectRecord DecodeProject(BsonDocument record)
    {
        if (!record.TryGetValue("projectId", out BsonValue? projectId) || !projectId.IsString
            || !record.TryGetValue("stage", out BsonValue? stage) || !stage.IsInt32
            || !record.TryGetValue("goals", out BsonValue? goalsValue) || !goalsValue.IsBsonDocument
            || !record.TryGetValue("startedAt", out BsonValue? startedAt) || !startedAt.IsInt64
            || !record.TryGetValue("updatedAt", out BsonValue? updatedAt) || !updatedAt.IsInt64)
        {
            throw new InvalidDataException("Invalid project document");
        }

        Dictionary<string, int> goals = [];
        foreach (BsonElement element in goalsValue.AsBsonDocument)
        {
            if (!element.Value.IsInt32)
            {
                throw new InvalidDataException($"Invalid project goal value for {element.Name}");
            }

            goals[element.Name] = element.Value.AsInt32;
        }

        return new ProjectRecord(
            projectId.AsString,
            ParseId(record.GetValue("player", BsonNull.Value)),
            stage.AsInt32,
            goals,
            startedAt.AsInt64,
            updatedAt.AsInt64,
            OptionalProjectInt64(record, "completedAt"));
    }

    private static ExpeditionRecord DecodeExpedition(BsonDocument record)
    {
        if (!record.TryGetValue("expeditionId", out BsonValue? expeditionId) || !expeditionId.IsString
            || !record.TryGetValue("stashItemIds", out BsonValue? stashValue) || !stashValue.IsBsonArray
            || !record.TryGetValue("updatedAt", out BsonValue? updatedAt) || !updatedAt.IsInt64)
        {
            throw new InvalidDataException("Invalid expedition document");
        }

        List<string> stash = [];
        foreach (BsonValue item in stashValue.AsBsonArray)
        {
            if (!item.IsString)
            {
                throw new InvalidDataException("Invalid expedition stash item id");
            }

            stash.Add(item.AsString);
        }

        return new ExpeditionRecord(
            expeditionId.AsString,
            ParseId(record.GetValue("player", BsonNull.Value)),
            OptionalProjectInt64(record, "rewardClaimedAt"),
            stash,
            updatedAt.AsInt64);
    }

    private static long? OptionalProjectInt64(BsonDocument record, string field)
    {
        if (!record.TryGetValue(field, out BsonValue? value) || value.IsBsonNull)
        {
            return null;
        }

        return value.IsInt64 ? value.AsInt64 : throw new InvalidDataException($"Invalid {field} value");
    }
}
