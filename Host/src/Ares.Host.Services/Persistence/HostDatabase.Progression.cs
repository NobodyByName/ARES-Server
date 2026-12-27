using MongoDB.Bson;
using MongoDB.Driver;

namespace Ares.Host.Services.Persistence;

/// <summary>A player feat progress entry stored in MongoDB.</summary>
public sealed record FeatProgressRecord(
    string FeatId,
    long UserId,
    int Progress,
    int Target,
    long? CompletedAt,
    long? ClaimedAt);

/// <summary>A player trial score entry stored in MongoDB.</summary>
public sealed record TrialEntryRecord(
    string SeasonId,
    string TrialId,
    long UserId,
    long BestScore,
    int Rank,
    long UpdatedAt,
    long? ClaimedAt);

/// <summary>A player expedition progress entry stored in MongoDB.</summary>
public sealed record ExpeditionProgressRecord(
    string ExpeditionId,
    long UserId,
    int Stage,
    long StartedAt,
    long? DepartedAt,
    long? CompletedAt,
    long? ClaimedAt);

/// <summary>
/// Progression skeleton collections: <c>featProgress</c> (<c>_id</c> "player:featId"),
/// <c>trialEntries</c> (<c>_id</c> "player:seasonId:trialId") and
/// <c>expeditionProgress</c> (<c>_id</c> "player:expeditionId").
/// </summary>
public sealed partial class HostDatabase
{
    private IMongoCollection<BsonDocument> FeatProgress => _accounts.Database.GetCollection<BsonDocument>("featProgress");

    private IMongoCollection<BsonDocument> TrialEntries => _accounts.Database.GetCollection<BsonDocument>("trialEntries");

    private IMongoCollection<BsonDocument> ExpeditionProgress => _accounts.Database.GetCollection<BsonDocument>("expeditionProgress");

    /// <summary>The feat progress entries of <paramref name="userId"/>, ordered by feat id.</summary>
    internal IReadOnlyList<FeatProgressRecord> FeatsOf(long userId)
    {
        List<BsonDocument> records = Execute(() => FeatProgress.Find(new BsonDocument("player", PlayerId(userId)))
            .Sort(new BsonDocument("featId", 1)).ToList());
        return [.. records.Select(DecodeFeatProgress)];
    }

    /// <summary>Advances progress on <paramref name="featId"/> for <paramref name="userId"/>, capping at <paramref name="target"/>.</summary>
    internal FeatProgressRecord AdvanceFeat(long userId, string featId, int delta, int target, long now)
    {
        string playerId = PlayerId(userId);
        string id = playerId + ":" + featId;
        BsonDocument filter = new("_id", id);

        return Execute(() =>
        {
            BsonDocument? existing = FeatProgress.Find(filter).FirstOrDefault();
            int current = existing is null ? 0 : DecodeFeatProgress(existing).Progress;
            int updated = Math.Min(target, current + delta);
            bool completed = updated >= target;
            long? existingCompletedAt = existing is null ? null : OptionalProgressionInt64(existing, "completedAt");
            long? completedAt = existingCompletedAt ?? (completed ? now : null);

            UpdateDefinition<BsonDocument> update = Builders<BsonDocument>.Update
                .SetOnInsert("player", playerId)
                .SetOnInsert("featId", featId)
                .SetOnInsert("claimedAt", BsonNull.Value)
                .Set("progress", updated)
                .Set("target", target)
                .Set("completedAt", completedAt is null ? BsonNull.Value : (BsonValue)new BsonInt64(completedAt.Value));

            BsonDocument doc = FeatProgress.FindOneAndUpdate(
                filter,
                update,
                new FindOneAndUpdateOptions<BsonDocument> { IsUpsert = true, ReturnDocument = ReturnDocument.After });
            return DecodeFeatProgress(doc);
        });
    }

    /// <summary>Marks a completed, unclaimed feat as claimed.</summary>
    /// <returns>True when the feat changed.</returns>
    internal bool MarkFeatClaimed(long userId, string featId, long now)
    {
        BsonDocument filter = new()
        {
            ["_id"] = PlayerId(userId) + ":" + featId,
            ["completedAt"] = new BsonDocument("$ne", BsonNull.Value),
            ["claimedAt"] = BsonNull.Value,
        };
        return Execute(() => FeatProgress.UpdateOne(filter, Builders<BsonDocument>.Update.Set("claimedAt", now))).ModifiedCount == 1;
    }

    /// <summary>The trial score entries of <paramref name="userId"/>, optionally filtered to <paramref name="seasonId"/>.</summary>
    internal IReadOnlyList<TrialEntryRecord> TrialsOf(long userId, string? seasonId = null)
    {
        BsonDocument filter = new("player", PlayerId(userId));
        if (seasonId is not null)
        {
            filter.Add("seasonId", seasonId);
        }

        List<BsonDocument> records = Execute(() => TrialEntries.Find(filter)
            .Sort(new BsonDocument { ["seasonId"] = 1, ["trialId"] = 1 }).ToList());
        return [.. records.Select(DecodeTrialEntry)];
    }

    /// <summary>Stores a trial score for <paramref name="userId"/> when it beats the existing best score.</summary>
    /// <returns>True when the entry was inserted or improved.</returns>
    internal bool RecordTrialScore(long userId, string seasonId, string trialId, long score, int rank, long now)
    {
        string playerId = PlayerId(userId);
        string id = playerId + ":" + seasonId + ":" + trialId;
        BsonDocument filter = new("_id", id);

        return Execute(() =>
        {
            BsonDocument? existing = TrialEntries.Find(filter).FirstOrDefault();
            if (existing is not null && DecodeTrialEntry(existing).BestScore >= score)
            {
                return false;
            }

            UpdateDefinition<BsonDocument> update = Builders<BsonDocument>.Update
                .SetOnInsert("player", playerId)
                .SetOnInsert("seasonId", seasonId)
                .SetOnInsert("trialId", trialId)
                .SetOnInsert("claimedAt", BsonNull.Value)
                .Set("bestScore", score)
                .Set("rank", rank)
                .Set("updatedAt", now);

            TrialEntries.UpdateOne(filter, update, new UpdateOptions { IsUpsert = true });
            return true;
        });
    }

    /// <summary>Marks an unclaimed trial entry as claimed.</summary>
    /// <returns>True when the entry changed.</returns>
    internal bool MarkTrialClaimed(long userId, string seasonId, string trialId, long now)
    {
        BsonDocument filter = new()
        {
            ["_id"] = PlayerId(userId) + ":" + seasonId + ":" + trialId,
            ["claimedAt"] = BsonNull.Value,
        };
        return Execute(() => TrialEntries.UpdateOne(filter, Builders<BsonDocument>.Update.Set("claimedAt", now))).ModifiedCount == 1;
    }

    /// <summary>The expedition entries of <paramref name="userId"/>, oldest start first.</summary>
    internal IReadOnlyList<ExpeditionProgressRecord> ExpeditionsOf(long userId)
    {
        List<BsonDocument> records = Execute(() => ExpeditionProgress.Find(new BsonDocument("player", PlayerId(userId)))
            .Sort(new BsonDocument { ["startedAt"] = 1, ["_id"] = 1 }).ToList());
        return [.. records.Select(DecodeExpeditionProgress)];
    }

    /// <summary>Starts an expedition for <paramref name="userId"/> when it has not been started yet.</summary>
    /// <returns>True when the expedition was newly started; false when it already existed.</returns>
    internal bool StartExpedition(long userId, string expeditionId, long now)
    {
        string playerId = PlayerId(userId);
        string id = playerId + ":" + expeditionId;
        UpdateResult result = Execute(() => ExpeditionProgress.UpdateOne(
            new BsonDocument("_id", id),
            Builders<BsonDocument>.Update
                .SetOnInsert("player", playerId)
                .SetOnInsert("expeditionId", expeditionId)
                .SetOnInsert("stage", 0)
                .SetOnInsert("startedAt", now)
                .SetOnInsert("departedAt", BsonNull.Value)
                .SetOnInsert("completedAt", BsonNull.Value)
                .SetOnInsert("claimedAt", BsonNull.Value),
            new UpdateOptions { IsUpsert = true }));
        return result.UpsertedId is not null;
    }

    /// <summary>Moves an active expedition forward to <paramref name="stage"/>.</summary>
    /// <returns>True when the stage increased.</returns>
    internal bool SetExpeditionStage(long userId, string expeditionId, int stage)
    {
        BsonDocument filter = new()
        {
            ["_id"] = PlayerId(userId) + ":" + expeditionId,
            ["completedAt"] = BsonNull.Value,
            ["stage"] = new BsonDocument("$lt", stage),
        };
        return Execute(() => ExpeditionProgress.UpdateOne(filter, Builders<BsonDocument>.Update.Set("stage", stage))).ModifiedCount == 1;
    }

    /// <summary>Marks an active expedition as departed.</summary>
    /// <returns>True when the expedition changed.</returns>
    internal bool DepartExpedition(long userId, string expeditionId, long now)
    {
        BsonDocument filter = new()
        {
            ["_id"] = PlayerId(userId) + ":" + expeditionId,
            ["departedAt"] = BsonNull.Value,
            ["completedAt"] = BsonNull.Value,
        };
        return Execute(() => ExpeditionProgress.UpdateOne(filter, Builders<BsonDocument>.Update.Set("departedAt", now))).ModifiedCount == 1;
    }

    /// <summary>Marks an incomplete expedition as completed.</summary>
    /// <returns>True when the expedition changed.</returns>
    internal bool CompleteExpedition(long userId, string expeditionId, long now)
    {
        BsonDocument filter = new()
        {
            ["_id"] = PlayerId(userId) + ":" + expeditionId,
            ["completedAt"] = BsonNull.Value,
        };
        return Execute(() => ExpeditionProgress.UpdateOne(filter, Builders<BsonDocument>.Update.Set("completedAt", now))).ModifiedCount == 1;
    }

    /// <summary>Marks a completed, unclaimed expedition as claimed.</summary>
    /// <returns>True when the expedition changed.</returns>
    internal bool MarkExpeditionClaimed(long userId, string expeditionId, long now)
    {
        BsonDocument filter = new()
        {
            ["_id"] = PlayerId(userId) + ":" + expeditionId,
            ["completedAt"] = new BsonDocument("$ne", BsonNull.Value),
            ["claimedAt"] = BsonNull.Value,
        };
        return Execute(() => ExpeditionProgress.UpdateOne(filter, Builders<BsonDocument>.Update.Set("claimedAt", now))).ModifiedCount == 1;
    }

    private void InitializeProgression()
    {
        Execute(() => FeatProgress.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys.Ascending("player").Ascending("featId"))));
        Execute(() => TrialEntries.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys.Ascending("player").Ascending("seasonId").Ascending("trialId"))));
        Execute(() => ExpeditionProgress.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys.Ascending("player").Ascending("startedAt"))));
    }

    private void DeleteProgression(IClientSessionHandle session, string playerId, CancellationToken cancellationToken)
    {
        FeatProgress.DeleteMany(session, new BsonDocument("player", playerId), cancellationToken: cancellationToken);
        TrialEntries.DeleteMany(session, new BsonDocument("player", playerId), cancellationToken: cancellationToken);
        ExpeditionProgress.DeleteMany(session, new BsonDocument("player", playerId), cancellationToken: cancellationToken);
    }

    private static FeatProgressRecord DecodeFeatProgress(BsonDocument record)
    {
        if (!record.TryGetValue("featId", out BsonValue? featId) || !featId.IsString
            || !record.TryGetValue("progress", out BsonValue? progress) || !progress.IsInt32
            || !record.TryGetValue("target", out BsonValue? target) || !target.IsInt32)
        {
            throw new InvalidDataException("Invalid feat progress document");
        }

        return new FeatProgressRecord(
            featId.AsString,
            ParseId(record.GetValue("player", BsonNull.Value)),
            progress.AsInt32,
            target.AsInt32,
            OptionalProgressionInt64(record, "completedAt"),
            OptionalProgressionInt64(record, "claimedAt"));
    }

    private static TrialEntryRecord DecodeTrialEntry(BsonDocument record)
    {
        if (!record.TryGetValue("seasonId", out BsonValue? seasonId) || !seasonId.IsString
            || !record.TryGetValue("trialId", out BsonValue? trialId) || !trialId.IsString
            || !record.TryGetValue("bestScore", out BsonValue? bestScore) || !bestScore.IsInt64
            || !record.TryGetValue("rank", out BsonValue? rank) || !rank.IsInt32
            || !record.TryGetValue("updatedAt", out BsonValue? updatedAt) || !updatedAt.IsInt64)
        {
            throw new InvalidDataException("Invalid trial entry document");
        }

        return new TrialEntryRecord(
            seasonId.AsString,
            trialId.AsString,
            ParseId(record.GetValue("player", BsonNull.Value)),
            bestScore.AsInt64,
            rank.AsInt32,
            updatedAt.AsInt64,
            OptionalProgressionInt64(record, "claimedAt"));
    }

    private static ExpeditionProgressRecord DecodeExpeditionProgress(BsonDocument record)
    {
        if (!record.TryGetValue("expeditionId", out BsonValue? expeditionId) || !expeditionId.IsString
            || !record.TryGetValue("stage", out BsonValue? stage) || !stage.IsInt32
            || !record.TryGetValue("startedAt", out BsonValue? startedAt) || !startedAt.IsInt64)
        {
            throw new InvalidDataException("Invalid expedition progress document");
        }

        return new ExpeditionProgressRecord(
            expeditionId.AsString,
            ParseId(record.GetValue("player", BsonNull.Value)),
            stage.AsInt32,
            startedAt.AsInt64,
            OptionalProgressionInt64(record, "departedAt"),
            OptionalProgressionInt64(record, "completedAt"),
            OptionalProgressionInt64(record, "claimedAt"));
    }

    private static long? OptionalProgressionInt64(BsonDocument record, string field)
    {
        if (!record.TryGetValue(field, out BsonValue? value) || value.IsBsonNull)
        {
            return null;
        }

        return value.IsInt64 ? value.AsInt64 : throw new InvalidDataException($"Invalid {field} value");
    }
}
