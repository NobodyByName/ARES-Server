using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Ares.Host.Services.Accounts;
using Ares.Host.Services.Persistence;

namespace Ares.Host.Services.Social;

/// <summary>One player in a launcher friends reply: the account name, and since when (Unix seconds).</summary>
public sealed record LauncherFriend(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("online")] bool Online,
    [property: JsonPropertyName("since")] long Since);

/// <summary>
/// Reply of <c>GET /ares/v1/friends</c>: accepted friends (online first, then by name), and pending requests sent to
/// the account and by it (by name). Players are named by account name only. Protocol 1; ARES-Launcher keeps its own
/// copy of this contract.
/// </summary>
public sealed record LauncherFriendsResponse(
    [property: JsonPropertyName("friends")] IReadOnlyList<LauncherFriend> Friends,
    [property: JsonPropertyName("incoming")] IReadOnlyList<LauncherFriend> Incoming,
    [property: JsonPropertyName("outgoing")] IReadOnlyList<LauncherFriend> Outgoing);

/// <summary>Body of <c>POST /ares/v1/friends/request</c> and <c>POST /ares/v1/friends/remove</c>: the other account's name.</summary>
public sealed record LauncherFriendRequest(
    [property: JsonPropertyName("name")] string? Name);

/// <summary>
/// Reply of the launcher friend actions: <c>requested</c>, <c>accepted</c>, <c>already_requested</c>,
/// <c>already_friends</c>, <c>removed</c> or <c>not_friends</c>.
/// </summary>
public sealed record LauncherFriendResult(
    [property: JsonPropertyName("result")] string Result);

/// <summary>ARES-Launcher's friends endpoints, over the same friendships and notifications the game uses.</summary>
public sealed partial class SocialService
{
    /// <summary>Path of the friends list.</summary>
    public const string LauncherFriendsPath = "/ares/v1/friends";

    /// <summary>Path that sends a friend request, or accepts the one the other player sent.</summary>
    public const string LauncherRequestPath = "/ares/v1/friends/request";

    /// <summary>Path that ends a friendship, declines an incoming request or cancels an outgoing one.</summary>
    public const string LauncherRemovePath = "/ares/v1/friends/remove";

    /// <summary><c>GET /ares/v1/friends</c>: the friends and pending requests of <paramref name="account"/>.</summary>
    public LauncherFriendsResponse LauncherFriends(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);
        List<LauncherFriend> friends = [];
        List<LauncherFriend> incoming = [];
        List<LauncherFriend> outgoing = [];
        foreach (FriendshipRecord friendship in database.FriendshipsOf(account.UserId))
        {
            long otherId = friendship.Other(account.UserId);
            if (accounts.Find(otherId) is not { } other)
            {
                continue;
            }

            List<LauncherFriend> list = friendship.Accepted ? friends : friendship.Requester == account.UserId ? outgoing : incoming;
            list.Add(new LauncherFriend(other.Name, friendship.Accepted && players.Online(otherId) is not null, friendship.Since));
        }

        return new LauncherFriendsResponse(
            [.. friends.OrderByDescending(friend => friend.Online).ThenBy(friend => friend.Name, StringComparer.OrdinalIgnoreCase)],
            [.. incoming.OrderBy(friend => friend.Name, StringComparer.OrdinalIgnoreCase)],
            [.. outgoing.OrderBy(friend => friend.Name, StringComparer.OrdinalIgnoreCase)]);
    }

    /// <summary><c>POST /ares/v1/friends/request</c>: asks the named player to be friends, or accepts their request.</summary>
    public ServiceReply LauncherRequest(Account account, LauncherFriendRequest request)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(request);
        if (accounts.Find(request.Name ?? "") is not { } other)
        {
            return LauncherReply(account, "request", request.Name, ServiceReply.Error(404, "unknown_player"));
        }

        ServiceReply reply = RequestFriends(account, other) switch
        {
            FriendRequestResult.Requested => ServiceReply.Ok(new LauncherFriendResult("requested")),
            FriendRequestResult.Accepted => ServiceReply.Ok(new LauncherFriendResult("accepted")),
            FriendRequestResult.AlreadyRequested => ServiceReply.Ok(new LauncherFriendResult("already_requested")),
            FriendRequestResult.AlreadyFriends => ServiceReply.Ok(new LauncherFriendResult("already_friends")),
            FriendRequestResult.Blocked => ServiceReply.Error(403, "player_blocked"),
            _ => ServiceReply.Error(400, "self"),
        };
        return LauncherReply(account, "request", other.Name, reply);
    }

    /// <summary>
    /// <c>POST /ares/v1/friends/remove</c>: ends the friendship with the named player, or the pending request between
    /// them in either direction.
    /// </summary>
    public ServiceReply LauncherRemove(Account account, LauncherFriendRequest request)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(request);
        if (accounts.Find(request.Name ?? "") is not { } other)
        {
            return LauncherReply(account, "remove", request.Name, ServiceReply.Error(404, "unknown_player"));
        }

        return LauncherReply(account, "remove", other.Name,
            ServiceReply.Ok(new LauncherFriendResult(RemoveFriends(account, other) ? "removed" : "not_friends")));
    }

    private ServiceReply LauncherReply(Account account, string action, string? other, ServiceReply reply)
    {
        log.Write("launcher_friends", new JsonObject
        {
            ["name"] = account.Name,
            ["action"] = action,
            ["other"] = other,
            ["status"] = reply.StatusCode,
        });
        return reply;
    }
}
