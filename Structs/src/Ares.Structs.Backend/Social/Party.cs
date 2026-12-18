using System.Text.Json;
using System.Text.Json.Serialization;
using Ares.Structs.Backend.Profiles;

namespace Ares.Structs.Backend.Social;

/// <summary>A party as returned by party routes and embedded in notifications.</summary>
public sealed record Party(
    [property: JsonPropertyName("party_id")] string PartyId,
    [property: JsonPropertyName("leader_tenancy_user_id")] long LeaderTenancyUserId,
    [property: JsonPropertyName("party_members")] IReadOnlyList<PartyMember> PartyMembers,
    [property: JsonPropertyName("party_member_matchmaking_readiness")] IReadOnlyList<PartyMemberReadiness> PartyMemberMatchmakingReadiness,
    [property: JsonPropertyName("members_data")] IReadOnlyList<PartyMemberData> MembersData,
    [property: JsonPropertyName("attributes")] IReadOnlyDictionary<string, JsonElement> Attributes,
    [property: JsonPropertyName("join_secret")] string JoinSecret,
    [property: JsonPropertyName("party_privacy")] string PartyPrivacy,
    [property: JsonPropertyName("invite_permission")] string InvitePermission);

/// <summary>A party member's profile.</summary>
public sealed record PartyMember([property: JsonPropertyName("profile")] EmbarkProfile Profile);

/// <summary>A party member's matchmaking readiness.</summary>
public sealed record PartyMemberReadiness(
    [property: JsonPropertyName("tenancy_user_id")] long TenancyUserId,
    [property: JsonPropertyName("is_ready_for_matchmaking")] bool IsReadyForMatchmaking);

/// <summary>Per-member settings of a party.</summary>
public sealed record PartyMemberData(
    [property: JsonPropertyName("tenancy_user_id")] long TenancyUserId,
    [property: JsonPropertyName("ready_for_matchmaking")] bool ReadyForMatchmaking,
    [property: JsonPropertyName("crossplay_enabled")] bool CrossplayEnabled,
    [property: JsonPropertyName("platform_provider")] string PlatformProvider,
    [property: JsonPropertyName("platform_session_id")] string PlatformSessionId,
    [property: JsonPropertyName("language")] string Language);

/// <summary>Values of <see cref="Party.PartyPrivacy"/>.</summary>
public static class PartyPrivacies
{
    /// <summary>Only invited players can join.</summary>
    public const string InviteOnly = "INVITE_ONLY";

    /// <summary>Anyone can join, without an invite.</summary>
    public const string Open = "OPEN";
}

/// <summary>Values of <see cref="Party.InvitePermission"/>.</summary>
public static class InvitePermissions
{
    /// <summary>Any member may invite.</summary>
    public const string AnyMember = "ANY_MEMBER";
}

/// <summary>Request of <c>POST /v1/shared/social/party/v2/create</c>.</summary>
public sealed record CreatePartyRequest(
    [property: JsonPropertyName("crossplay_enabled")] bool? CrossplayEnabled,
    [property: JsonPropertyName("crossplay")] string? UnknownCrossplay,
    [property: JsonPropertyName("invite_permission")] string? InvitePermission,
    [property: JsonPropertyName("language")] string? Language,
    [property: JsonPropertyName("platform_session_id")] string? PlatformSessionId);

/// <summary>Response of <c>POST /v1/shared/social/party/v2/create</c>.</summary>
public sealed record CreatePartyResponse(
    [property: JsonPropertyName("party")] Party Party,
    [property: JsonPropertyName("max_party_size")] int MaxPartySize);

/// <summary>Request of <c>PATCH /v1/shared/social/party/v2/update-party-attributes</c>.</summary>
public sealed record UpdatePartyAttributesRequest(
    [property: JsonPropertyName("party_id")] string? PartyId,
    [property: JsonPropertyName("tenancy_user_id")] long? TenancyUserId,
    [property: JsonPropertyName("attributes")] IReadOnlyDictionary<string, JsonElement>? Attributes);

/// <summary>Request of <c>POST /v1/shared/social/party/v2/update-party-member-data</c>. Absent members are left unchanged.</summary>
public sealed record UpdatePartyMemberDataRequest(
    [property: JsonPropertyName("party_id")] string? PartyId,
    [property: JsonPropertyName("updated_member_tenancy_user_id")] long? UpdatedMemberTenancyUserId,
    [property: JsonPropertyName("crossplay_enabled")] bool? CrossplayEnabled,
    [property: JsonPropertyName("crossplay")] string? UnknownCrossplay,
    [property: JsonPropertyName("platform_session_id")] string? PlatformSessionId,
    [property: JsonPropertyName("language")] string? Language,
    [property: JsonPropertyName("ready_for_matchmaking")] bool? ReadyForMatchmaking);

/// <summary>Request of <c>POST /v1/shared/social/party/set-ready-for-matchmaking</c>.</summary>
public sealed record SetReadyForMatchmakingRequest([property: JsonPropertyName("is_ready")] bool? IsReady);

/// <summary>
/// A party with its readiness and member data, as <c>GET /v1/shared/social/party/get</c>, <c>POST .../v2/join</c> and
/// <c>POST .../leave</c> reply.
/// </summary>
public sealed record PartyStateResponse(
    [property: JsonPropertyName("party")] Party Party,
    [property: JsonPropertyName("matchmaking_readiness")] IReadOnlyList<PartyMemberReadiness> MatchmakingReadiness,
    [property: JsonPropertyName("members_data")] IReadOnlyList<PartyMemberData> MembersData,
    [property: JsonPropertyName("max_party_size")] int MaxPartySize);

/// <summary>Request of <c>POST /v1/shared/social/party/invite</c>.</summary>
/// <param name="TargetTenancyUserId">The invited player's tenancy user id, as a number or a decimal string.</param>
/// <param name="Provider">The inviting player's platform.</param>
/// <param name="PlatformData">The inviting player's platform session data.</param>
public sealed record InviteToPartyRequest(
    [property: JsonPropertyName("target_tenancy_user_id")] JsonElement? TargetTenancyUserId,
    [property: JsonPropertyName("provider")] JsonElement? Provider,
    [property: JsonPropertyName("platformData")] JsonElement? PlatformData);

/// <summary>Request of <c>POST /v1/shared/social/party/v2/join</c>: joins a party by invite, or an open party.</summary>
public sealed record JoinPartyRequest(
    [property: JsonPropertyName("party_id")] string? PartyId,
    [property: JsonPropertyName("can_user_cross_play")] JsonElement? CanUserCrossPlay,
    [property: JsonPropertyName("crossplay")] JsonElement? UnknownCrossplay,
    [property: JsonPropertyName("cross_play_platform")] JsonElement? CrossPlayPlatform,
    [property: JsonPropertyName("platform_session_id")] JsonElement? PlatformSessionId,
    [property: JsonPropertyName("join_secret")] JsonElement? JoinSecret,
    [property: JsonPropertyName("language")] JsonElement? Language);

/// <summary>Request of <c>POST /v1/shared/social/party/kick</c> (leader only).</summary>
/// <param name="TargetTenancyUserId">The member's tenancy user id, as a number or a decimal string.</param>
public sealed record KickFromPartyRequest(
    [property: JsonPropertyName("target_tenancy_user_id")] JsonElement? TargetTenancyUserId);

/// <summary>Request of <c>POST /v1/shared/social/party/update-party-data</c>.</summary>
public sealed record UpdatePartyDataRequest(
    [property: JsonPropertyName("partyId")] string? PartyId,
    [property: JsonPropertyName("platformSessions")] JsonElement? PlatformSessions,
    [property: JsonPropertyName("privacySettings")] PartyPrivacySettings? PrivacySettings);

/// <summary>Who may join a party and who may invite.</summary>
/// <param name="PartyPrivacy">One of <see cref="PartyPrivacies"/>.</param>
/// <param name="InvitePermission">One of <see cref="InvitePermissions"/>.</param>
public sealed record PartyPrivacySettings(
    [property: JsonPropertyName("partyPrivacy")] string? PartyPrivacy,
    [property: JsonPropertyName("invitePermission")] string? InvitePermission);
