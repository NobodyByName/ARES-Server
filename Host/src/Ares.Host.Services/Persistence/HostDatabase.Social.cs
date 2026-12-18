using System.Globalization;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Ares.Host.Services.Persistence;

/// <summary>A friendship between two accounts, or a request from <see cref="Requester"/> to <see cref="Addressee"/>.</summary>
/// <param name="Requester">The account that asked.</param>
/// <param name="Addressee">The account asked.</param>
/// <param name="Accepted">False while the request is pending.</param>
/// <param name="Since">Unix seconds of the request, or of the acceptance once accepted.</param>
internal sealed record FriendshipRecord(long Requester, long Addressee, bool Accepted, long Since)
{
    /// <summary>The account on the other side from <paramref name="userId"/>.</summary>
    public long Other(long userId) => Requester == userId ? Addressee : Requester;
}

/// <summary>
/// Social collections: <c>friendships</c> (one document per pair: <c>_id</c> "low:high", <c>users</c>, <c>requester</c>,
/// <c>addressee</c>, <c>state</c>, <c>since</c>), <c>recentlyPlayed</c> (one document per player and other player:
/// <c>_id</c> "player:other", <c>player</c>, <c>other</c>, <c>matchId</c>, <c>playedAt</c>) and <c>blocks</c> (one
/// document per blocking player and blocked player: <c>_id</c> "blocker:blocked", <c>blocker</c>, <c>blocked</c>,
/// <c>since</c>).
/// </summary>
public sealed partial class HostDatabase
{
    private const string Accepted = "accepted";
    private const string Pending = "pending";

    private IMongoCollection<BsonDocument> Friendships => _accounts.Database.GetCollection<BsonDocument>("friendships");

    private IMongoCollection<BsonDocument> RecentlyPlayed => _accounts.Database.GetCollection<BsonDocument>("recentlyPlayed");

    private IMongoCollection<BsonDocument> Blocks => _accounts.Database.GetCollection<BsonDocument>("blocks");

    /// <summary>Every friendship and pending request of <paramref name="userId"/>.</summary>
    internal IReadOnlyList<FriendshipRecord> FriendshipsOf(long userId)
    {
        List<BsonDocument> records = Execute(() => Friendships.Find(new BsonDocument("users", PlayerId(userId))).Sort(new BsonDocument("_id", 1)).ToList());
        return [.. records.Select(DecodeFriendship)];
    }

    /// <summary>Makes the two accounts friends, accepting a pending request between them.</summary>
    /// <returns>The accepted friendship, or null when they already were friends.</returns>
    internal FriendshipRecord? AcceptFriendship(long requester, long addressee, long now)
    {
        string id = PairId(requester, addressee);
        return Execute<FriendshipRecord?>(() =>
        {
            BsonDocument? existing = Friendships.Find(new BsonDocument("_id", id)).FirstOrDefault();
            if (existing is not null && existing["state"] == Accepted)
            {
                return null;
            }

            BsonDocument document = FriendshipDocument(id, existing is null ? requester : ParseId(existing.GetValue("requester", BsonNull.Value)),
                existing is null ? addressee : ParseId(existing.GetValue("addressee", BsonNull.Value)), Accepted, now);
            Friendships.ReplaceOne(new BsonDocument("_id", id), document, new ReplaceOptions { IsUpsert = true });
            return DecodeFriendship(document);
        });
    }

    /// <summary>
    /// Asks <paramref name="addressee"/> to be friends: starts a pending request, or accepts the pending request
    /// <paramref name="addressee"/> sent.
    /// </summary>
    /// <returns>The friendship as it is now, and whether this call changed it.</returns>
    internal (FriendshipRecord Friendship, bool Changed) RequestFriendship(long requester, long addressee, long now)
    {
        string id = PairId(requester, addressee);
        return Execute(() =>
        {
            while (true)
            {
                BsonDocument? existing = Friendships.Find(new BsonDocument("_id", id)).FirstOrDefault();
                if (existing is not null)
                {
                    FriendshipRecord current = DecodeFriendship(existing);
                    if (current.Accepted || current.Requester == requester)
                    {
                        return (current, false);
                    }

                    BsonDocument accepted = FriendshipDocument(id, current.Requester, current.Addressee, Accepted, now);
                    Friendships.ReplaceOne(new BsonDocument("_id", id), accepted);
                    return (DecodeFriendship(accepted), true);
                }

                BsonDocument pending = FriendshipDocument(id, requester, addressee, Pending, now);
                try
                {
                    Friendships.InsertOne(pending);
                    return (DecodeFriendship(pending), true);
                }
                catch (MongoWriteException error) when (error.WriteError.Category == ServerErrorCategory.DuplicateKey)
                {
                    // The other player asked at the same moment: read their request and accept it.
                }
            }
        });
    }

    /// <summary>Ends the friendship or request between two accounts.</summary>
    /// <returns>The friendship as it was, or null when there was none.</returns>
    internal FriendshipRecord? DeleteFriendship(long first, long second)
    {
        BsonDocument? deleted = Execute(() => Friendships.FindOneAndDelete(new BsonDocument("_id", PairId(first, second))));
        return deleted is null ? null : DecodeFriendship(deleted);
    }

    /// <summary>Records that each player shared raid <paramref name="matchId"/> with each of their others.</summary>
    internal void RecordPlayedWith(IReadOnlyList<(long Player, long Other)> pairs, string matchId, long now)
    {
        if (pairs.Count == 0)
        {
            return;
        }

        WriteModel<BsonDocument>[] writes =
        [
            .. pairs.Select(pair => new UpdateOneModel<BsonDocument>(new BsonDocument("_id", PlayerId(pair.Player) + ":" + PlayerId(pair.Other)),
                Builders<BsonDocument>.Update.Set("player", PlayerId(pair.Player)).Set("other", PlayerId(pair.Other)).Set("matchId", matchId).Set("playedAt", now))
            {
                IsUpsert = true,
            }),
        ];
        Execute(() => RecentlyPlayed.BulkWrite(writes, new BulkWriteOptions { IsOrdered = false }));
    }

    /// <summary>The players <paramref name="userId"/> shared raids with, newest first, at most <paramref name="limit"/>.</summary>
    internal IReadOnlyList<(long Other, long PlayedAt)> PlayedWith(long userId, int limit)
    {
        List<BsonDocument> records = Execute(() => RecentlyPlayed.Find(new BsonDocument("player", PlayerId(userId)))
            .Sort(new BsonDocument { ["playedAt"] = -1, ["_id"] = 1 }).Limit(limit).ToList());
        return [.. records.Select(record => (ParseId(record.GetValue("other", BsonNull.Value)),
            record.GetValue("playedAt", BsonNull.Value) is { IsInt64: true } playedAt ? playedAt.AsInt64 : throw new InvalidDataException("Invalid recently played document")))];
    }

    /// <summary>Records that <paramref name="blocker"/> blocks <paramref name="blocked"/>.</summary>
    /// <returns>False when it already did.</returns>
    internal bool Block(long blocker, long blocked, long now)
    {
        string id = PlayerId(blocker) + ":" + PlayerId(blocked);
        UpdateResult result = Execute(() => Blocks.UpdateOne(new BsonDocument("_id", id),
            Builders<BsonDocument>.Update.SetOnInsert("blocker", PlayerId(blocker)).SetOnInsert("blocked", PlayerId(blocked)).SetOnInsert("since", now),
            new UpdateOptions { IsUpsert = true }));
        return result.UpsertedId is not null;
    }

    /// <summary>Removes the block of <paramref name="blocked"/> by <paramref name="blocker"/>.</summary>
    /// <returns>False when there was none.</returns>
    internal bool Unblock(long blocker, long blocked)
    {
        return Execute(() => Blocks.DeleteOne(new BsonDocument("_id", PlayerId(blocker) + ":" + PlayerId(blocked)))).DeletedCount == 1;
    }

    /// <summary>The players <paramref name="blocker"/> blocks, oldest block first.</summary>
    internal IReadOnlyList<long> BlockedBy(long blocker)
    {
        List<BsonDocument> records = Execute(() => Blocks.Find(new BsonDocument("blocker", PlayerId(blocker))).Sort(new BsonDocument { ["since"] = 1, ["_id"] = 1 }).ToList());
        return [.. records.Select(record => ParseId(record.GetValue("blocked", BsonNull.Value)))];
    }

    /// <summary>True when either player blocks the other.</summary>
    internal bool AreBlocked(long first, long second)
    {
        BsonArray ids = [PlayerId(first) + ":" + PlayerId(second), PlayerId(second) + ":" + PlayerId(first)];
        return Execute(() => Blocks.CountDocuments(new BsonDocument("_id", new BsonDocument("$in", ids)))) > 0;
    }

    private void InitializeSocial()
    {
        Execute(() => Friendships.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(Builders<BsonDocument>.IndexKeys.Ascending("users"))));
        Execute(() => RecentlyPlayed.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys.Ascending("player").Descending("playedAt"))));
        Execute(() => Blocks.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(Builders<BsonDocument>.IndexKeys.Ascending("blocker").Ascending("since"))));
        Execute(() => Blocks.Indexes.CreateOne(new CreateIndexModel<BsonDocument>(Builders<BsonDocument>.IndexKeys.Ascending("blocked"))));
    }

    private void DeleteSocial(IClientSessionHandle session, string playerId, CancellationToken cancellationToken)
    {
        Friendships.DeleteMany(session, new BsonDocument("users", playerId), cancellationToken: cancellationToken);
        RecentlyPlayed.DeleteMany(session, new BsonDocument("$or", new BsonArray { new BsonDocument("player", playerId), new BsonDocument("other", playerId) }),
            cancellationToken: cancellationToken);
        Blocks.DeleteMany(session, new BsonDocument("$or", new BsonArray { new BsonDocument("blocker", playerId), new BsonDocument("blocked", playerId) }),
            cancellationToken: cancellationToken);
    }

    private static BsonDocument FriendshipDocument(string id, long requester, long addressee, string state, long since)
    {
        return new BsonDocument
        {
            ["_id"] = id,
            ["users"] = new BsonArray { PlayerId(Math.Min(requester, addressee)), PlayerId(Math.Max(requester, addressee)) },
            ["requester"] = PlayerId(requester),
            ["addressee"] = PlayerId(addressee),
            ["state"] = state,
            ["since"] = since,
        };
    }

    private static FriendshipRecord DecodeFriendship(BsonDocument record)
    {
        if (!record.TryGetValue("state", out BsonValue? state) || !state.IsString || state.AsString is not (Accepted or Pending)
            || !record.TryGetValue("since", out BsonValue? since) || !since.IsInt64)
        {
            throw new InvalidDataException("Invalid friendship document");
        }

        return new FriendshipRecord(ParseId(record.GetValue("requester", BsonNull.Value)), ParseId(record.GetValue("addressee", BsonNull.Value)), state.AsString == Accepted, since.AsInt64);
    }

    private static string PairId(long first, long second) => PlayerId(Math.Min(first, second)) + ":" + PlayerId(Math.Max(first, second));

    private static long ParseId(BsonValue value)
    {
        return value.IsString && long.TryParse(value.AsString, NumberStyles.None, CultureInfo.InvariantCulture, out long id)
            ? id
            : throw new InvalidDataException("Invalid player id");
    }
}
