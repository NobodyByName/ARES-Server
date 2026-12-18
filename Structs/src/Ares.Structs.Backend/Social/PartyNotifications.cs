using System.Text.Json.Serialization;

namespace Ares.Structs.Backend.Social;

/// <summary>The receiving player was invited to a party.</summary>
/// <param name="PartyId">The party.</param>
/// <param name="InviterEmbarkId">The inviting player's account id.</param>
/// <param name="TenancyId">The inviting player's tenancy user id.</param>
/// <param name="InviterProvider">The inviting player's platform.</param>
/// <param name="InviterPlatformData">The inviting player's platform session data.</param>
/// <param name="InviterProfile">The inviting player's profile.</param>
public sealed record SocialPartyInvitationNotification(
    [property: JsonPropertyName("partyId")] string PartyId,
    [property: JsonPropertyName("inviterEmbarkId")] long InviterEmbarkId,
    [property: JsonPropertyName("tenancyId")] long TenancyId,
    [property: JsonPropertyName("inviterProvider")] string InviterProvider,
    [property: JsonPropertyName("inviterPlatformData")] string InviterPlatformData,
    [property: JsonPropertyName("inviterProfile")] ShortProfile InviterProfile) : NotificationPayload
{
    public const string Discriminator = "socialPartyInvitationNotification";

    /// <inheritdoc/>
    [JsonIgnore]
    public override string Name => Discriminator;
}

/// <summary>A member of the receiving player's party invited someone.</summary>
/// <param name="PartyId">The party.</param>
/// <param name="SenderTenancyUserId">The inviting member's tenancy user id.</param>
/// <param name="SenderProvider">The inviting member's platform.</param>
/// <param name="SenderPlatformData">The inviting member's platform session data.</param>
/// <param name="SenderProfile">The inviting member's profile.</param>
public sealed record PartyPlayerInviteNotification(
    [property: JsonPropertyName("partyId")] string PartyId,
    [property: JsonPropertyName("senderTenancyUserId")] long SenderTenancyUserId,
    [property: JsonPropertyName("senderProvider")] string SenderProvider,
    [property: JsonPropertyName("senderPlatformData")] string SenderPlatformData,
    [property: JsonPropertyName("senderProfile")] ShortProfile SenderProfile) : NotificationPayload
{
    public const string Discriminator = "partyPlayerInviteNotification";

    /// <inheritdoc/>
    [JsonIgnore]
    public override string Name => Discriminator;
}

/// <summary>A member of the receiving player's party changed their loadout.</summary>
/// <param name="TenancyUserId">The member whose inventory changed.</param>
public sealed record PartyInventoryChangedNotification([property: JsonPropertyName("tenancy_user_id")] long TenancyUserId) : NotificationPayload
{
    public const string Discriminator = "partyInventoryChangedNotification";

    /// <inheritdoc/>
    [JsonIgnore]
    public override string Name => Discriminator;
}

/// <summary>A player joined the receiving player's party.</summary>
public sealed record PartyPlayerJoinNotification(
    [property: JsonPropertyName("partyId")] string PartyId,
    [property: JsonPropertyName("joinedTenancyUserId")] long JoinedTenancyUserId,
    [property: JsonPropertyName("memberProfile")] ShortProfile MemberProfile) : NotificationPayload
{
    public const string Discriminator = "partyPlayerJoinNotification";

    /// <inheritdoc/>
    [JsonIgnore]
    public override string Name => Discriminator;
}

/// <summary>A member left the receiving player's party.</summary>
/// <param name="PartyId">The party.</param>
/// <param name="LeavingTenancyUserId">The member who left.</param>
/// <param name="PartyLeaderTenancyUserId">The party leader after the member left.</param>
public sealed record PartyPlayerLeaveNotification(
    [property: JsonPropertyName("partyId")] string PartyId,
    [property: JsonPropertyName("leavingTenancyUserId")] long LeavingTenancyUserId,
    [property: JsonPropertyName("partyLeaderTenancyUserId")] long PartyLeaderTenancyUserId) : NotificationPayload
{
    public const string Discriminator = "partyPlayerLeaveNotification";

    /// <inheritdoc/>
    [JsonIgnore]
    public override string Name => Discriminator;
}

/// <summary>The leader removed a member from the party; the removed member receives it too.</summary>
public sealed record PartyPlayerKickNotification(
    [property: JsonPropertyName("partyId")] string PartyId,
    [property: JsonPropertyName("kickedTenancyUserId")] long KickedTenancyUserId) : NotificationPayload
{
    public const string Discriminator = "partyPlayerKickNotification";

    /// <inheritdoc/>
    [JsonIgnore]
    public override string Name => Discriminator;
}

/// <summary>The party's privacy settings changed. Platform sessions are left out.</summary>
public sealed record SocialUpdatePartyDataNotification(
    [property: JsonPropertyName("partyId")] string PartyId,
    [property: JsonPropertyName("privacySettings")] PartyPrivacySettings PrivacySettings) : NotificationPayload
{
    public const string Discriminator = "socialUpdatePartyDataNotification";

    /// <inheritdoc/>
    [JsonIgnore]
    public override string Name => Discriminator;
}

/// <summary>Another member's party settings changed.</summary>
/// <param name="PartyId">The party.</param>
/// <param name="UpdatedMemberTenancyUserId">The member whose settings changed.</param>
/// <param name="PlatformData">The member's platform session data.</param>
/// <param name="PlatformProvider">The member's platform.</param>
/// <param name="PlatformSessionId">The member's platform session id.</param>
/// <param name="CrossplayEnabled">Whether the member plays with other platforms.</param>
/// <param name="Crossplay">The member's crossplay setting, as their client sent it.</param>
/// <param name="Language">The member's language.</param>
public sealed record SocialUpdatePartyMemberDataNotification(
    [property: JsonPropertyName("partyId")] string PartyId,
    [property: JsonPropertyName("updatedMemberTenancyUserId")] long UpdatedMemberTenancyUserId,
    [property: JsonPropertyName("platformData")] string PlatformData,
    [property: JsonPropertyName("platformProvider")] string PlatformProvider,
    [property: JsonPropertyName("platformSessionId")] string PlatformSessionId,
    [property: JsonPropertyName("crossplayEnabled")] bool CrossplayEnabled,
    [property: JsonPropertyName("crossplay"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Crossplay,
    [property: JsonPropertyName("language")] string Language) : NotificationPayload
{
    public const string Discriminator = "socialUpdatePartyMemberDataNotification";

    /// <inheritdoc/>
    [JsonIgnore]
    public override string Name => Discriminator;
}
