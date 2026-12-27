using MongoDB.Bson;
using MongoDB.Driver;

namespace Ares.Host.Services.Persistence;

/// <summary>A player mail message stored in MongoDB.</summary>
public sealed record MailMessageRecord(
    string MessageId,
    long UserId,
    string Sender,
    string Subject,
    string Body,
    long CreatedAt,
    long? ReadAt,
    long? ClaimedAt,
    long? DeletedAt);

/// <summary>A player codex unlock stored in MongoDB.</summary>
public sealed record CodexEntryRecord(string EntryId, long UserId, long UnlockedAt);

/// <summary>
/// Mail and codex collections: <c>mailMessages</c> (one document per player and message: <c>_id</c> "player:messageId",
/// <c>player</c>, <c>messageId</c>, <c>sender</c>, <c>subject</c>, <c>body</c>, <c>createdAt</c>, <c>readAt</c>,
/// <c>claimedAt</c>, <c>deletedAt</c>) and <c>codexEntries</c> (one document per player and unlocked entry:
/// <c>_id</c> "player:entryId", <c>player</c>, <c>entryId</c>, <c>unlockedAt</c>).
/// </summary>
public sealed partial class HostDatabase
{
    private IMongoCollection<BsonDocument> MailMessages => _accounts.Database.GetCollection<BsonDocument>("mailMessages");

    private IMongoCollection<BsonDocument> CodexEntries => _accounts.Database.GetCollection<BsonDocument>("codexEntries");

    /// <summary>The mail messages of <paramref name="userId"/>, newest first.</summary>
    internal IReadOnlyList<MailMessageRecord> MailOf(long userId, bool includeDeleted = false)
    {
        BsonDocument filter = new("player", PlayerId(userId));
        if (!includeDeleted)
        {
            filter.Add("deletedAt", BsonNull.Value);
        }

        List<BsonDocument> records = Execute(() => MailMessages.Find(filter)
            .Sort(new BsonDocument { ["createdAt"] = -1, ["_id"] = 1 }).ToList());
        return [.. records.Select(DecodeMailMessage)];
    }

    /// <summary>Stores a mail message for <paramref name="userId"/> when <paramref name="messageId"/> is not yet present.</summary>
    /// <returns>True when the message was inserted; false when it already existed.</returns>
    internal bool SendMail(long userId, string messageId, string sender, string subject, string body, long now)
    {
        string playerId = PlayerId(userId);
        string id = playerId + ":" + messageId;
        UpdateResult result = Execute(() => MailMessages.UpdateOne(
            new BsonDocument("_id", id),
            Builders<BsonDocument>.Update
                .SetOnInsert("player", playerId)
                .SetOnInsert("messageId", messageId)
                .SetOnInsert("sender", sender)
                .SetOnInsert("subject", subject)
                .SetOnInsert("body", body)
                .SetOnInsert("createdAt", now)
                .SetOnInsert("readAt", BsonNull.Value)
                .SetOnInsert("claimedAt", BsonNull.Value)
                .SetOnInsert("deletedAt", BsonNull.Value),
            new UpdateOptions { IsUpsert = true }));
        return result.UpsertedId is not null;
    }

    /// <summary>Marks an unread, non-deleted mail message as read.</summary>
    /// <returns>True when the message changed.</returns>
    internal bool MarkMailRead(long userId, string messageId, long now)
    {
        BsonDocument filter = new()
        {
            ["_id"] = PlayerId(userId) + ":" + messageId,
            ["readAt"] = BsonNull.Value,
            ["deletedAt"] = BsonNull.Value,
        };
        return Execute(() => MailMessages.UpdateOne(filter, Builders<BsonDocument>.Update.Set("readAt", now))).ModifiedCount == 1;
    }

    /// <summary>Marks an unclaimed, non-deleted mail message as claimed.</summary>
    /// <returns>True when the message changed.</returns>
    internal bool MarkMailClaimed(long userId, string messageId, long now)
    {
        BsonDocument filter = new()
        {
            ["_id"] = PlayerId(userId) + ":" + messageId,
            ["claimedAt"] = BsonNull.Value,
            ["deletedAt"] = BsonNull.Value,
        };
        return Execute(() => MailMessages.UpdateOne(filter, Builders<BsonDocument>.Update.Set("claimedAt", now))).ModifiedCount == 1;
    }

    /// <summary>Soft-deletes a non-deleted mail message.</summary>
    /// <returns>True when the message changed.</returns>
    internal bool DeleteMail(long userId, string messageId, long now)
    {
        BsonDocument filter = new()
        {
            ["_id"] = PlayerId(userId) + ":" + messageId,
            ["deletedAt"] = BsonNull.Value,
        };
        return Execute(() => MailMessages.UpdateOne(filter, Builders<BsonDocument>.Update.Set("deletedAt", now))).ModifiedCount == 1;
    }

    /// <summary>The codex entries unlocked by <paramref name="userId"/>, oldest unlock first.</summary>
    internal IReadOnlyList<CodexEntryRecord> CodexOf(long userId)
    {
        List<BsonDocument> records = Execute(() => CodexEntries.Find(new BsonDocument("player", PlayerId(userId)))
            .Sort(new BsonDocument { ["unlockedAt"] = 1, ["_id"] = 1 }).ToList());
        return [.. records.Select(DecodeCodexEntry)];
    }

    /// <summary>Unlocks a codex entry for <paramref name="userId"/> when it is not yet unlocked.</summary>
    /// <returns>True when the entry was newly unlocked; false when it already was.</returns>
    internal bool UnlockCodexEntry(long userId, string entryId, long now)
    {
        string playerId = PlayerId(userId);
        string id = playerId + ":" + entryId;
        UpdateResult result = Execute(() => CodexEntries.UpdateOne(
            new BsonDocument("_id", id),
            Builders<BsonDocument>.Update
                .SetOnInsert("player", playerId)
                .SetOnInsert("entryId", entryId)
                .SetOnInsert("unlockedAt", now),
            new UpdateOptions { IsUpsert = true }));
        return result.UpsertedId is not null;
    }

    private void InitializeMailCodex()
    {
        Execute(() => MailMessages.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys.Ascending("player").Descending("createdAt"))));
        Execute(() => CodexEntries.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys.Ascending("player").Ascending("unlockedAt"))));
    }

    private void DeleteMailCodex(IClientSessionHandle session, string playerId, CancellationToken cancellationToken)
    {
        MailMessages.DeleteMany(session, new BsonDocument("player", playerId), cancellationToken: cancellationToken);
        CodexEntries.DeleteMany(session, new BsonDocument("player", playerId), cancellationToken: cancellationToken);
    }

    private static MailMessageRecord DecodeMailMessage(BsonDocument record)
    {
        if (!record.TryGetValue("messageId", out BsonValue? messageId) || !messageId.IsString
            || !record.TryGetValue("sender", out BsonValue? sender) || !sender.IsString
            || !record.TryGetValue("subject", out BsonValue? subject) || !subject.IsString
            || !record.TryGetValue("body", out BsonValue? body) || !body.IsString
            || !record.TryGetValue("createdAt", out BsonValue? createdAt) || !createdAt.IsInt64)
        {
            throw new InvalidDataException("Invalid mail message document");
        }

        return new MailMessageRecord(
            messageId.AsString,
            ParseId(record.GetValue("player", BsonNull.Value)),
            sender.AsString,
            subject.AsString,
            body.AsString,
            createdAt.AsInt64,
            OptionalInt64(record, "readAt"),
            OptionalInt64(record, "claimedAt"),
            OptionalInt64(record, "deletedAt"));
    }

    private static CodexEntryRecord DecodeCodexEntry(BsonDocument record)
    {
        if (!record.TryGetValue("entryId", out BsonValue? entryId) || !entryId.IsString
            || !record.TryGetValue("unlockedAt", out BsonValue? unlockedAt) || !unlockedAt.IsInt64)
        {
            throw new InvalidDataException("Invalid codex entry document");
        }

        return new CodexEntryRecord(entryId.AsString, ParseId(record.GetValue("player", BsonNull.Value)), unlockedAt.AsInt64);
    }

    private static long? OptionalInt64(BsonDocument record, string field)
    {
        if (!record.TryGetValue(field, out BsonValue? value) || value.IsBsonNull)
        {
            return null;
        }

        return value.IsInt64 ? value.AsInt64 : throw new InvalidDataException($"Invalid {field} value");
    }
}
