using System.Text.Json;
using System.Text.Json.Serialization;
using Ares.Structs.Backend.Profiles;

namespace Ares.Structs.Backend.Social;

/// <summary>Response of <c>GET /v1/shared/social/friends/get-friends</c>.</summary>
public sealed record GetFriendsResponse([property: JsonPropertyName("friends")] IReadOnlyList<FriendshipInfo> Friends);

/// <summary>One friend, or a pending friend request, of the requesting player.</summary>
/// <param name="Profile">The other player's profile.</param>
/// <param name="FriendshipType">One of <see cref="FriendshipTypes"/>.</param>
/// <param name="CreatedAt">When the friendship or request started, as an ISO 8601 UTC time.</param>
public sealed record FriendshipInfo(
    [property: JsonPropertyName("profile")] EmbarkProfile Profile,
    [property: JsonPropertyName("friendship_type")] string FriendshipType,
    [property: JsonPropertyName("createdAt")] string CreatedAt);

/// <summary>Values of <see cref="FriendshipInfo.FriendshipType"/>.</summary>
public static class FriendshipTypes
{
    /// <summary>Both players are friends.</summary>
    public const string Mutual = "MUTUAL";

    /// <summary>A request the requesting player sent.</summary>
    public const string NonMutualOutgoing = "NON_MUTUAL_OUTGOING";

    /// <summary>A request the other player sent.</summary>
    public const string NonMutualIncoming = "NON_MUTUAL_INCOMING";
}

/// <summary>Response of <c>GET /v1/shared/social/recently-played-with</c>.</summary>
public sealed record GetRecentlyPlayedWithResponse(
    [property: JsonPropertyName("recentlyPlayedWith")] IReadOnlyList<RecentlyPlayedWith> RecentlyPlayedWith);

/// <summary>A player who shared a raid with the requesting player.</summary>
/// <param name="TenancyUserId">Tenancy user id of the other player, as a decimal string.</param>
/// <param name="PlayedAt">When the latest shared raid started, as an ISO 8601 UTC time.</param>
/// <param name="Profile">The other player's profile.</param>
public sealed record RecentlyPlayedWith(
    [property: JsonPropertyName("tenancyUserId")] string TenancyUserId,
    [property: JsonPropertyName("playedAt")] string PlayedAt,
    [property: JsonPropertyName("profile")] ShortProfile Profile);

/// <summary>The short profile, in <see cref="RecentlyPlayedWith"/> and in party notifications.</summary>
public sealed record ShortProfile(
    [property: JsonPropertyName("embarkAccountId")] long EmbarkAccountId,
    [property: JsonPropertyName("tenancyUserId")] long TenancyUserId,
    [property: JsonPropertyName("displayName")] DisplayName DisplayName,
    [property: JsonPropertyName("thirdPartyUserId")] string ThirdPartyUserId,
    [property: JsonPropertyName("thirdPartyLastSeenAccountName")] string ThirdPartyLastSeenAccountName);

/// <summary>
/// Response of <c>POST /v1/shared/social/friends/request-friendship</c> and
/// <c>POST /v1/shared/social/friends/request-friendship-by-display-name</c>.
/// </summary>
/// <param name="IsMutual">True when the two players are friends now; false while the request waits for the other player.</param>
/// <param name="Profile">The other player's profile.</param>
public sealed record RequestFriendshipResponse(
    [property: JsonPropertyName("is_mutual")] bool IsMutual,
    [property: JsonPropertyName("profile")] EmbarkProfile Profile);

/// <summary>A friendship or friend request of the receiving player was added or ended.</summary>
/// <param name="Type">One of <see cref="FriendListUpdates"/>.</param>
/// <param name="EmbarkId">The receiving player's own Embark account id.</param>
/// <param name="FriendId">
/// The other player's Embark account id (<see cref="ShortProfile.EmbarkAccountId"/>); the client finds the friendship
/// to update or end by this id.
/// </param>
/// <param name="Info">The friendship as the receiving player sees it (as it was, when it ended).</param>
/// <param name="FriendProfile">The other player's profile.</param>
public sealed record SocialFriendListUpdateNotification(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("embarkId")] long EmbarkId,
    [property: JsonPropertyName("friendId")] long FriendId,
    [property: JsonPropertyName("info")] FriendListUpdateInfo Info,
    [property: JsonPropertyName("friendProfile")] ShortProfile FriendProfile) : NotificationPayload
{
    public const string Discriminator = "socialFriendListUpdateNotification";

    /// <inheritdoc/>
    [JsonIgnore]
    public override string Name => Discriminator;
}

/// <summary>The friendship inside <see cref="SocialFriendListUpdateNotification"/>.</summary>
/// <param name="Type">One of <see cref="FriendshipTypes"/>.</param>
public sealed record FriendListUpdateInfo([property: JsonPropertyName("type")] string Type);

/// <summary>Values of <see cref="SocialFriendListUpdateNotification.Type"/>.</summary>
public static class FriendListUpdates
{
    /// <summary>A friendship or request was added.</summary>
    public const string Added = "FriendListUpdate_ADDED";

    /// <summary>A friendship or request ended.</summary>
    public const string Removed = "FriendListUpdate_REMOVED";
}

/// <summary>
/// Request of <c>POST /v1/shared/social/friends/request-friendship</c>: asks another player to be friends, or accepts
/// their request.
/// </summary>
/// <param name="TargetTenancyUserId">Tenancy user id of the other player, as sent when accepting a request.</param>
/// <param name="ToTenancyUserExternalId">Tenancy user id of the other player, as a number or a decimal string.</param>
public sealed record RequestFriendshipRequest(
    [property: JsonPropertyName("target_tenancy_user_id")] JsonElement? TargetTenancyUserId,
    [property: JsonPropertyName("toTenancyUserExternalId")] JsonElement? ToTenancyUserExternalId);

/// <summary>
/// Request of <c>POST /v1/shared/social/friends/request-friendship-by-display-name</c>: asks the player shown as
/// <c>name#discriminator</c> to be friends, or accepts their request.
/// </summary>
/// <param name="Name">Display name without the discriminator.</param>
/// <param name="Discriminator">The digits after <c>#</c>.</param>
public sealed record RequestFriendshipByDisplayNameRequest(
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("discriminator")] string? Discriminator);

/// <summary>
/// Request of <c>POST /v1/shared/social/friends/delete-friendship</c>: ends a friendship, or declines or cancels a request.
/// </summary>
/// <param name="OtherTenancyUserId">Tenancy user id of the other player, as a number or a decimal string.</param>
public sealed record DeleteFriendshipRequest([property: JsonPropertyName("otherTenancyUserId")] JsonElement? OtherTenancyUserId)
{
    /// <summary>Other members of the body, in order.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Other { get; init; }
}
