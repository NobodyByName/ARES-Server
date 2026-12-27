using MongoDB.Bson;
using MongoDB.Driver;

namespace Ares.Host.Services.Persistence;

/// <summary>A player's recorded visits to an unreferenced <c>DA_QuestArea_*</c> volume stored in MongoDB.</summary>
public sealed record QuestAreaVisitRecord(
    string AreaId,
    long UserId,
    string? MapId,
    int VisitCount,
    long FirstVisitedAt,
    long LastVisitedAt);

/// <summary>
/// Quest area visit collection: <c>questAreaVisits</c> (one document per player and area: <c>_id</c>
/// "player:areaId", <c>player</c>, <c>areaId</c>, <c>mapId</c>, <c>visitCount</c>, <c>firstVisitedAt</c>,
/// <c>lastVisitedAt</c>). Tracks visits to the 27 real <c>DA_QuestArea_*</c> areas that currently have no
/// trader quest referencing them in <c>content/quests.json</c>.
/// </summary>
public sealed partial class HostDatabase
{
    private IMongoCollection<BsonDocument> QuestAreaVisits => _accounts.Database.GetCollection<BsonDocument>("questAreaVisits");

    /// <summary>The quest area visits recorded for <paramref name="userId"/>, earliest first visit first.</summary>
    internal IReadOnlyList<QuestAreaVisitRecord> QuestAreaVisitsOf(long userId)
    {
        List<BsonDocument> records = Execute(() => QuestAreaVisits.Find(new BsonDocument("player", PlayerId(userId)))
            .Sort(new BsonDocument { ["firstVisitedAt"] = 1, ["_id"] = 1 }).ToList());
        return [.. records.Select(DecodeQuestAreaVisit)];
    }

    /// <summary>Records a visit to <paramref name="areaId"/> for <paramref name="userId"/>.</summary>
    /// <returns>True when this was the player's first visit to the area; false when an existing record was incremented.</returns>
    internal bool RecordQuestAreaVisit(long userId, string areaId, string? mapId, long now)
    {
        string playerId = PlayerId(userId);
        string id = playerId + ":" + areaId;
        UpdateDefinition<BsonDocument> update = Builders<BsonDocument>.Update
            .SetOnInsert("player", playerId)
            .SetOnInsert("areaId", areaId)
            .SetOnInsert("firstVisitedAt", now)
            .Set("mapId", mapId is null ? (BsonValue)BsonNull.Value : mapId)
            .Set("lastVisitedAt", now)
            .Inc("visitCount", 1);
        UpdateResult result = Execute(() => QuestAreaVisits.UpdateOne(
            new BsonDocument("_id", id),
            update,
            new UpdateOptions { IsUpsert = true }));
        return result.UpsertedId is not null;
    }

    /// <summary>Returns true when <paramref name="userId"/> has at least one recorded visit to <paramref name="areaId"/>.</summary>
    internal bool HasVisitedQuestArea(long userId, string areaId)
    {
        string id = PlayerId(userId) + ":" + areaId;
        return Execute(() => QuestAreaVisits.Find(new BsonDocument("_id", id)).Limit(1).Any());
    }

    private void InitializeQuests()
    {
        Execute(() => QuestAreaVisits.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys.Ascending("player").Ascending("firstVisitedAt"))));
    }

    private void DeleteQuests(IClientSessionHandle session, string playerId, CancellationToken cancellationToken)
    {
        QuestAreaVisits.DeleteMany(session, new BsonDocument("player", playerId), cancellationToken: cancellationToken);
    }

    private static QuestAreaVisitRecord DecodeQuestAreaVisit(BsonDocument record)
    {
        if (!record.TryGetValue("areaId", out BsonValue? areaId) || !areaId.IsString
            || !record.TryGetValue("visitCount", out BsonValue? visitCount) || !visitCount.IsInt32
            || !record.TryGetValue("firstVisitedAt", out BsonValue? firstVisitedAt) || !firstVisitedAt.IsInt64
            || !record.TryGetValue("lastVisitedAt", out BsonValue? lastVisitedAt) || !lastVisitedAt.IsInt64)
        {
            throw new InvalidDataException("Invalid quest area visit document");
        }

        string? mapId = null;
        if (record.TryGetValue("mapId", out BsonValue? mapIdValue) && !mapIdValue.IsBsonNull)
        {
            mapId = mapIdValue.IsString ? mapIdValue.AsString : throw new InvalidDataException("Invalid quest area mapId value");
        }

        return new QuestAreaVisitRecord(
            areaId.AsString,
            ParseId(record.GetValue("player", BsonNull.Value)),
            mapId,
            visitCount.AsInt32,
            firstVisitedAt.AsInt64,
            lastVisitedAt.AsInt64);
    }
}
