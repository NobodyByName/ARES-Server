using System.Text.Json.Serialization;

namespace Ares.Structs.Backend.Social;

/// <summary>
/// The party leader started matchmaking: the receiving member confirms the party ticket
/// (<c>POST /v1/shared/match/confirmPartyMatch</c> with <see cref="MatchId"/> as its ticket id).
/// </summary>
/// <param name="Region">The matchmaking region.</param>
/// <param name="MatchId">The party ticket.</param>
/// <param name="PartyId">The party.</param>
public sealed record SocialMatchmakingStartNotification(
    [property: JsonPropertyName("region")] string Region,
    [property: JsonPropertyName("matchId")] string MatchId,
    [property: JsonPropertyName("partyId")] string PartyId) : NotificationPayload
{
    public const string Discriminator = "socialMatchmakingStartNotification";

    /// <inheritdoc/>
    [JsonIgnore]
    public override string Name => Discriminator;
}

/// <summary>The party ticket was assigned a match; members then ask for its game server.</summary>
/// <param name="MatchId">The assigned match, as <c>POST /v1/shared/gameserver/status</c> takes it.</param>
public sealed record SocialMatchmakingCompleteNotification([property: JsonPropertyName("matchId")] string MatchId) : NotificationPayload
{
    public const string Discriminator = "socialMatchmakingCompleteNotification";

    /// <inheritdoc/>
    [JsonIgnore]
    public override string Name => Discriminator;
}

/// <summary>
/// A member cancelled the party ticket, left the party or did not confirm in time; the ticket's status names who and
/// why.
/// </summary>
/// <param name="MatchId">The party ticket, as in <see cref="SocialMatchmakingStartNotification.MatchId"/>.</param>
public sealed record SocialMatchmakingCancelNotification([property: JsonPropertyName("matchId")] string MatchId) : NotificationPayload
{
    public const string Discriminator = "socialMatchmakingCancelNotification";

    /// <inheritdoc/>
    [JsonIgnore]
    public override string Name => Discriminator;
}
