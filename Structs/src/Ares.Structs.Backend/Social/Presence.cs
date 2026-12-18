using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ares.Structs.Backend.Social;

/// <summary>Request of <c>POST /v1/shared/social/presence/set-rich-presence</c>.</summary>
/// <param name="RichPresence">Presence text key.</param>
/// <param name="Attributes">Presence attributes (screen, party id and joinability, play start…).</param>
/// <param name="HideEmbarkPresence">Whether the player hides their presence.</param>
/// <param name="Platform">The player's platform name.</param>
/// <param name="AdditionalRecipients">Players besides friends who receive the update (ids as numbers or strings).</param>
public sealed record SetRichPresenceRequest(
    [property: JsonPropertyName("richPresence")] string? RichPresence,
    [property: JsonPropertyName("attributes")] IReadOnlyDictionary<string, JsonElement>? Attributes,
    [property: JsonPropertyName("hideEmbarkPresence")] bool? HideEmbarkPresence,
    [property: JsonPropertyName("platform")] string? Platform,
    [property: JsonPropertyName("additionalRecipients")] IReadOnlyList<JsonElement>? AdditionalRecipients);

/// <summary>Request of <c>POST /v1/shared/social/presence/get-rich-presence</c>.</summary>
/// <param name="TenancyUserIds">The players asked about (ids as numbers or strings).</param>
public sealed record GetRichPresenceRequest([property: JsonPropertyName("tenancyUserIds")] IReadOnlyList<JsonElement>? TenancyUserIds);

/// <summary>Response of <c>POST /v1/shared/social/presence/get-rich-presence</c>.</summary>
public sealed record GetRichPresenceResponse([property: JsonPropertyName("usersRichPresence")] IReadOnlyList<UserRichPresence> UsersRichPresence);

/// <summary>Request of <c>POST /v1/shared/social/presence/allowlist</c>.</summary>
/// <param name="AllowListPlayerIds">Players allowed to see the requesting player's presence (ids as numbers or strings).</param>
public sealed record PresenceAllowlistRequest([property: JsonPropertyName("allowListPlayerIds")] IReadOnlyList<JsonElement>? AllowListPlayerIds);

/// <summary>One player's presence. Members other than the ids and <see cref="IsOnline"/> are left out while offline.</summary>
/// <param name="TenancyUserId">The player's tenancy user id, as a decimal string.</param>
/// <param name="EmbarkUserId">The player's account id, as a decimal string.</param>
/// <param name="IsOnline">Whether the player is connected.</param>
/// <param name="RichPresence">Presence text key, as the player set it.</param>
/// <param name="Platform">Platform name, as the player set it.</param>
/// <param name="Attributes">Presence attributes, as the player set them.</param>
/// <param name="UpdatedAt">When the player last set their presence, as an ISO 8601 UTC time.</param>
public sealed record UserRichPresence(
    [property: JsonPropertyName("tenancyUserId")] string TenancyUserId,
    [property: JsonPropertyName("embarkUserId"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? EmbarkUserId,
    [property: JsonPropertyName("isOnline")] bool IsOnline,
    [property: JsonPropertyName("richPresence"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? RichPresence,
    [property: JsonPropertyName("platform"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Platform,
    [property: JsonPropertyName("attributes"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyDictionary<string, JsonElement>? Attributes,
    [property: JsonPropertyName("updatedAt"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? UpdatedAt);

/// <summary>A friend's presence changed, or they went offline.</summary>
/// <param name="EmbarkId">The player's account id, as a decimal string.</param>
/// <param name="TenancyUserId">The player's tenancy user id, as a decimal string.</param>
/// <param name="IsOnline">Whether the player is connected.</param>
/// <param name="RichPresence">Presence text key, as the player set it.</param>
/// <param name="Platform">Platform name, as the player set it.</param>
/// <param name="Attributes">Presence attributes, as the player set them.</param>
/// <param name="UpdatedAt">When the presence changed, as an ISO 8601 UTC time.</param>
public sealed record SocialUserPresenceUpdateNotification(
    [property: JsonPropertyName("embarkId")] string EmbarkId,
    [property: JsonPropertyName("tenancyUserId")] string TenancyUserId,
    [property: JsonPropertyName("isOnline")] bool IsOnline,
    [property: JsonPropertyName("richPresence")] string RichPresence,
    [property: JsonPropertyName("platform")] string Platform,
    [property: JsonPropertyName("attributes")] IReadOnlyDictionary<string, JsonElement> Attributes,
    [property: JsonPropertyName("updatedAt")] string UpdatedAt) : NotificationPayload
{
    public const string Discriminator = "socialUserPresenceUpdateNotification";

    /// <inheritdoc/>
    [JsonIgnore]
    public override string Name => Discriminator;
}
