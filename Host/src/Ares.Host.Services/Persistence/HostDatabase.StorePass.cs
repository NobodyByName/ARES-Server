using MongoDB.Bson;
using MongoDB.Driver;

namespace Ares.Host.Services.Persistence;

/// <summary>A store product entitlement granted to a player, stored in MongoDB.</summary>
public sealed record StoreEntitlementRecord(string ProductId, long UserId, long GrantedAt);

/// <summary>A player's reward pass currency balances and claimed rewards, stored in MongoDB.</summary>
public sealed record RewardPassRecord(
    string PassId,
    long UserId,
    IReadOnlyDictionary<string, long> Balances,
    IReadOnlyList<string> ClaimedRewardIds,
    long UpdatedAt);

/// <summary>
/// Store and reward pass collections: <c>storeEntitlements</c> (one document per player and product:
/// <c>_id</c> "player:productId", <c>player</c>, <c>productId</c>, <c>grantedAt</c>) and
/// <c>rewardPasses</c> (one document per player and pass: <c>_id</c> "player:passId", <c>player</c>,
/// <c>passId</c>, <c>balances</c>, <c>claimedRewardIds</c>, <c>updatedAt</c>).
/// </summary>
public sealed partial class HostDatabase
{
    private IMongoCollection<BsonDocument> StoreEntitlements => _accounts.Database.GetCollection<BsonDocument>("storeEntitlements");

    private IMongoCollection<BsonDocument> RewardPasses => _accounts.Database.GetCollection<BsonDocument>("rewardPasses");

    /// <summary>The store entitlements granted to <paramref name="userId"/>, oldest grant first.</summary>
    internal IReadOnlyList<StoreEntitlementRecord> StoreEntitlementsOf(long userId)
    {
        List<BsonDocument> records = Execute(() => StoreEntitlements.Find(new BsonDocument("player", PlayerId(userId)))
            .Sort(new BsonDocument { ["grantedAt"] = 1, ["_id"] = 1 }).ToList());
        return [.. records.Select(DecodeStoreEntitlement)];
    }

    /// <summary>Grants <paramref name="productId"/> to <paramref name="userId"/> when not yet granted.</summary>
    /// <returns>True when newly granted; false when already owned.</returns>
    internal bool GrantStoreProduct(long userId, string productId, long now)
    {
        string playerId = PlayerId(userId);
        string id = playerId + ":" + productId;
        UpdateResult result = Execute(() => StoreEntitlements.UpdateOne(
            new BsonDocument("_id", id),
            Builders<BsonDocument>.Update
                .SetOnInsert("player", playerId)
                .SetOnInsert("productId", productId)
                .SetOnInsert("grantedAt", now),
            new UpdateOptions { IsUpsert = true }));
        return result.UpsertedId is not null;
    }

    /// <summary>The reward passes of <paramref name="userId"/>, oldest update first.</summary>
    internal IReadOnlyList<RewardPassRecord> RewardPassesOf(long userId)
    {
        List<BsonDocument> records = Execute(() => RewardPasses.Find(new BsonDocument("player", PlayerId(userId)))
            .Sort(new BsonDocument { ["updatedAt"] = 1, ["_id"] = 1 }).ToList());
        return [.. records.Select(DecodeRewardPass)];
    }

    /// <summary>Adds <paramref name="amount"/> to <paramref name="currencyId"/> on a player's reward pass.</summary>
    /// <returns>The updated balance for <paramref name="currencyId"/>.</returns>
    internal long AddRewardPassPoints(long userId, string passId, string currencyId, long amount, long now)
    {
        string playerId = PlayerId(userId);
        string id = playerId + ":" + passId;
        BsonDocument updated = Execute(() => RewardPasses.FindOneAndUpdate(
            new BsonDocument("_id", id),
            Builders<BsonDocument>.Update
                .SetOnInsert("player", playerId)
                .SetOnInsert("passId", passId)
                .SetOnInsert("claimedRewardIds", new BsonArray())
                .Inc($"balances.{currencyId}", amount)
                .Set("updatedAt", now),
            new FindOneAndUpdateOptions<BsonDocument>
            {
                IsUpsert = true,
                ReturnDocument = ReturnDocument.After,
            }));
        return updated["balances"][currencyId].AsInt64;
    }

    /// <summary>Marks <paramref name="rewardId"/> as claimed on a player's reward pass once.</summary>
    /// <returns>True when newly claimed; false when already claimed.</returns>
    internal bool ClaimRewardPassReward(long userId, string passId, string rewardId, long now)
    {
        string playerId = PlayerId(userId);
        string id = playerId + ":" + passId;
        UpdateResult result = Execute(() => RewardPasses.UpdateOne(
            new BsonDocument("_id", id),
            Builders<BsonDocument>.Update
                .SetOnInsert("player", playerId)
                .SetOnInsert("passId", passId)
                .SetOnInsert("balances", new BsonDocument())
                .AddToSet("claimedRewardIds", rewardId)
                .Set("updatedAt", now),
            new UpdateOptions { IsUpsert = true }));
        return result.UpsertedId is not null || result.ModifiedCount == 1;
    }

    private void InitializeStorePass()
    {
        Execute(() => StoreEntitlements.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys.Ascending("player").Ascending("grantedAt"))));
        Execute(() => RewardPasses.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys.Ascending("player").Ascending("updatedAt"))));
    }

    private void DeleteStorePass(IClientSessionHandle session, string playerId, CancellationToken cancellationToken)
    {
        StoreEntitlements.DeleteMany(session, new BsonDocument("player", playerId), cancellationToken: cancellationToken);
        RewardPasses.DeleteMany(session, new BsonDocument("player", playerId), cancellationToken: cancellationToken);
    }

    private static StoreEntitlementRecord DecodeStoreEntitlement(BsonDocument record)
    {
        if (!record.TryGetValue("productId", out BsonValue? productId) || !productId.IsString
            || !record.TryGetValue("grantedAt", out BsonValue? grantedAt) || !grantedAt.IsInt64)
        {
            throw new InvalidDataException("Invalid store entitlement document");
        }

        return new StoreEntitlementRecord(productId.AsString, ParseId(record.GetValue("player", BsonNull.Value)), grantedAt.AsInt64);
    }

    private static RewardPassRecord DecodeRewardPass(BsonDocument record)
    {
        if (!record.TryGetValue("passId", out BsonValue? passId) || !passId.IsString
            || !record.TryGetValue("balances", out BsonValue? balancesValue) || !balancesValue.IsBsonDocument
            || !record.TryGetValue("claimedRewardIds", out BsonValue? claimedValue) || !claimedValue.IsBsonArray
            || !record.TryGetValue("updatedAt", out BsonValue? updatedAt) || !updatedAt.IsInt64)
        {
            throw new InvalidDataException("Invalid reward pass document");
        }

        Dictionary<string, long> balances = [];
        foreach (BsonElement element in balancesValue.AsBsonDocument)
        {
            if (!element.Value.IsInt64)
            {
                throw new InvalidDataException($"Invalid reward pass balance for {element.Name}");
            }

            balances[element.Name] = element.Value.AsInt64;
        }

        List<string> claimed = [];
        foreach (BsonValue item in claimedValue.AsBsonArray)
        {
            if (!item.IsString)
            {
                throw new InvalidDataException("Invalid reward pass claimed reward id");
            }

            claimed.Add(item.AsString);
        }

        return new RewardPassRecord(passId.AsString, ParseId(record.GetValue("player", BsonNull.Value)), balances, claimed, updatedAt.AsInt64);
    }
}
