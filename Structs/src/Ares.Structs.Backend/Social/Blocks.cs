using System.Text.Json;
using System.Text.Json.Serialization;
using Ares.Structs.Backend.Profiles;

namespace Ares.Structs.Backend.Social;

/// <summary>
/// Request of <c>POST /v1/shared/social/block-players/block-player</c> and <c>.../unblock-player</c>. Both members name
/// the other player, as numbers or decimal strings.
/// </summary>
/// <param name="EmbarkUserId">The other player's account id.</param>
/// <param name="PlayerId">The other player's tenancy user id.</param>
public sealed record BlockPlayerRequest(
    [property: JsonPropertyName("embarkUserId")] JsonElement? EmbarkUserId,
    [property: JsonPropertyName("playerId")] JsonElement? PlayerId);

/// <summary>Response of <c>GET /v1/shared/social/block-players/blocked-players</c>.</summary>
/// <param name="MaxNumBlockedUsers">Most players one player can block.</param>
/// <param name="PlayerIds">Tenancy user ids of the blocked players.</param>
/// <param name="Profiles">Profiles of the blocked players, in the same order.</param>
public sealed record BlockedPlayersResponse(
    [property: JsonPropertyName("maxNumBlockedUsers")] int MaxNumBlockedUsers,
    [property: JsonPropertyName("playerIds")] IReadOnlyList<long> PlayerIds,
    [property: JsonPropertyName("profiles")] IReadOnlyList<EmbarkProfile> Profiles);
