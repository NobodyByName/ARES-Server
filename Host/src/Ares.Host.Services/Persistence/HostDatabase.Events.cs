using MongoDB.Bson;
using MongoDB.Driver;

namespace Ares.Host.Services.Persistence;

/// <summary>A live event state document stored in MongoDB.</summary>
public sealed record LiveEventStateRecord(
    string EventId,
    bool Active,
    long? StartsAt,
    long? EndsAt,
    int Phase,
    long UpdatedAt);

/// <summary>A player's balance for an event or promotion currency stored in MongoDB.</summary>
public sealed record EventCurrencyBalanceRecord(
    long UserId,
    string CurrencyId,
    long Balance,
    long UpdatedAt);

/// <summary>
/// Event collections: <c>liveEvents</c> (one document per global event: <c>_id</c> "eventId", <c>eventId</c>,
/// <c>active</c>, <c>startsAt</c>, <c>endsAt</c>, <c>phase</c>, <c>updatedAt</c>) and <c>eventCurrencies</c>
/// (one document per player and currency: <c>_id</c> "player:currencyId", <c>player</c>, <c>currencyId</c>,
/// <c>balance</c>, <c>updatedAt</c>).
/// </summary>
public sealed partial class HostDatabase
{
    private IMongoCollection<BsonDocument> LiveEvents => _accounts.Database.GetCollection<BsonDocument>("liveEvents");

    private IMongoCollection<BsonDocument> EventCurrencies => _accounts.Database.GetCollection<BsonDocument>("eventCurrencies");

    /// <summary>All configured live events, ordered by event id.</summary>
    internal IReadOnlyList<LiveEventStateRecord> ListLiveEvents()
    {
        List<BsonDocument> records = Execute(() => LiveEvents.Find(FilterDefinition<BsonDocument>.Empty)
            .Sort(new BsonDocument("_id", 1)).ToList());
        return [.. records.Select(DecodeLiveEvent)];
    }

    /// <summary>The state of <paramref name="eventId"/>, or null when not configured.</summary>
    internal LiveEventStateRecord? FindLiveEvent(string eventId)
    {
        BsonDocument? record = Execute(() => LiveEvents.Find(new BsonDocument("_id", eventId)).FirstOrDefault());
        return record is null ? null : DecodeLiveEvent(record);
    }

    /// <summary>Creates or updates the state of <paramref name="eventId"/>.</summary>
    internal void UpsertLiveEvent(string eventId, bool active, long? startsAt, long? endsAt, int phase, long now)
    {
        BsonDocument document = new()
        {
            ["_id"] = eventId,
            ["eventId"] = eventId,
            ["active"] = active,
            ["startsAt"] = startsAt is { } start ? start : BsonNull.Value,
            ["endsAt"] = endsAt is { } end ? end : BsonNull.Value,
            ["phase"] = phase,
            ["updatedAt"] = now,
        };
        Execute(() => LiveEvents.ReplaceOne(new BsonDocument("_id", eventId), document, new ReplaceOptions { IsUpsert = true }));
    }

    /// <summary>Removes <paramref name="eventId"/> from the live event collection.</summary>
    /// <returns>True when the event existed and was deleted.</returns>
    internal bool DeleteLiveEvent(string eventId) =>
        Execute(() => LiveEvents.DeleteOne(new BsonDocument("_id", eventId))).DeletedCount == 1;

    /// <summary>All event and promotion currency balances of <paramref name="userId"/>, ordered by currency id.</summary>
    internal IReadOnlyList<EventCurrencyBalanceRecord> EventCurrenciesOf(long userId)
    {
        List<BsonDocument> records = Execute(() => EventCurrencies.Find(new BsonDocument("player", PlayerId(userId)))
            .Sort(new BsonDocument("currencyId", 1)).ToList());
        return [.. records.Select(DecodeEventCurrency)];
    }

    /// <summary>The balance of <paramref name="currencyId"/> for <paramref name="userId"/>, or zero when unset.</summary>
    internal long EventCurrencyBalanceOf(long userId, string currencyId)
    {
        BsonDocument? record = Execute(() => EventCurrencies.Find(new BsonDocument("_id", PlayerId(userId) + ":" + currencyId)).FirstOrDefault());
        return record is null ? 0 : DecodeEventCurrency(record).Balance;
    }

    /// <summary>Adds <paramref name="amount"/> to <paramref name="currencyId"/> for <paramref name="userId"/>.</summary>
    /// <returns>The updated balance.</returns>
    internal long GrantEventCurrency(long userId, string currencyId, long amount, long now)
    {
        string playerId = PlayerId(userId);
        string id = playerId + ":" + currencyId;
        BsonDocument updated = Execute(() => EventCurrencies.FindOneAndUpdate(
            new BsonDocument("_id", id),
            Builders<BsonDocument>.Update
                .SetOnInsert("player", playerId)
                .SetOnInsert("currencyId", currencyId)
                .Inc("balance", amount)
                .Set("updatedAt", now),
            new FindOneAndUpdateOptions<BsonDocument> { IsUpsert = true, ReturnDocument = ReturnDocument.After }));
        return DecodeEventCurrency(updated).Balance;
    }

    /// <summary>Subtracts <paramref name="amount"/> from <paramref name="currencyId"/> when the balance is sufficient.</summary>
    /// <returns>True when the spend succeeded, with the updated balance; false when insufficient funds.</returns>
    internal bool TrySpendEventCurrency(long userId, string currencyId, long amount, long now, out long balance)
    {
        string id = PlayerId(userId) + ":" + currencyId;
        FilterDefinition<BsonDocument> filter = Builders<BsonDocument>.Filter.Eq("_id", id)
            & Builders<BsonDocument>.Filter.Gte("balance", amount);
        BsonDocument? updated = Execute(() => EventCurrencies.FindOneAndUpdate(
            filter,
            Builders<BsonDocument>.Update
                .Inc("balance", -amount)
                .Set("updatedAt", now),
            new FindOneAndUpdateOptions<BsonDocument> { ReturnDocument = ReturnDocument.After }));
        if (updated is null)
        {
            balance = EventCurrencyBalanceOf(userId, currencyId);
            return false;
        }

        balance = DecodeEventCurrency(updated).Balance;
        return true;
    }

    private void InitializeEvents()
    {
        Execute(() => EventCurrencies.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys.Ascending("player").Ascending("currencyId"))));
    }

    private void DeleteEvents(IClientSessionHandle session, string playerId, CancellationToken cancellationToken)
    {
        EventCurrencies.DeleteMany(session, new BsonDocument("player", playerId), cancellationToken: cancellationToken);
    }

    private static LiveEventStateRecord DecodeLiveEvent(BsonDocument record)
    {
        if (!record.TryGetValue("eventId", out BsonValue? eventId) || !eventId.IsString
            || !record.TryGetValue("active", out BsonValue? active) || !active.IsBoolean
            || !record.TryGetValue("phase", out BsonValue? phase) || !phase.IsInt32
            || !record.TryGetValue("updatedAt", out BsonValue? updatedAt) || !updatedAt.IsInt64)
        {
            throw new InvalidDataException("Invalid live event document");
        }

        return new LiveEventStateRecord(
            eventId.AsString,
            active.AsBoolean,
            OptionalEventInt64(record, "startsAt"),
            OptionalEventInt64(record, "endsAt"),
            phase.AsInt32,
            updatedAt.AsInt64);
    }

    private static EventCurrencyBalanceRecord DecodeEventCurrency(BsonDocument record)
    {
        if (!record.TryGetValue("currencyId", out BsonValue? currencyId) || !currencyId.IsString
            || !record.TryGetValue("balance", out BsonValue? balance) || !balance.IsInt64
            || !record.TryGetValue("updatedAt", out BsonValue? updatedAt) || !updatedAt.IsInt64)
        {
            throw new InvalidDataException("Invalid event currency document");
        }

        return new EventCurrencyBalanceRecord(
            ParseId(record.GetValue("player", BsonNull.Value)),
            currencyId.AsString,
            balance.AsInt64,
            updatedAt.AsInt64);
    }

    private static long? OptionalEventInt64(BsonDocument record, string field)
    {
        if (!record.TryGetValue(field, out BsonValue? value) || value.IsBsonNull)
        {
            return null;
        }

        return value.IsInt64 ? value.AsInt64 : throw new InvalidDataException($"Invalid {field} value");
    }
}
