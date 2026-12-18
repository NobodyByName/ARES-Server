using System.Text.Json.Serialization;

namespace Ares.Structs.Backend.Voice;

/// <summary>Request paths and names of the voice chat API. The client joins EOS RTC rooms with the credentials it returns.</summary>
public static class VoicePaths
{
    /// <summary><c>POST</c> <see cref="VoiceChatCredentialsRequest"/>; reply <see cref="VoiceChatCredentials"/>.</summary>
    public const string Credentials = "/v1/shared/voice/credentials";

    /// <summary>Room name prefix the client uses for proximity voice rooms.</summary>
    public const string ProximityRoomPrefix = "proximity-vc-";
}

/// <summary>Request of <c>POST /v1/shared/voice/credentials</c>: which voice channels the player wants.</summary>
/// <param name="GameServerName">Name of the game server the player is assigned to.</param>
/// <param name="Party">Whether the party channel is wanted.</param>
/// <param name="Proximity">Whether the proximity channel is wanted.</param>
/// <param name="Squad">Whether the squad channel is wanted.</param>
public sealed record VoiceChatCredentialsRequest(
    [property: JsonPropertyName("gameServerName")] string? GameServerName,
    [property: JsonPropertyName("party")] bool Party,
    [property: JsonPropertyName("proximity")] bool Proximity,
    [property: JsonPropertyName("squad")] bool Squad);

/// <summary>Response of <c>POST /v1/shared/voice/credentials</c>: one room per requested channel.</summary>
/// <param name="Party">Party room, when requested.</param>
/// <param name="Squad">Squad room, when requested.</param>
/// <param name="Proximity">Proximity room, when requested.</param>
public sealed record VoiceChatCredentials(
    [property: JsonPropertyName("party"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] VoiceChannel? Party,
    [property: JsonPropertyName("squad"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] VoiceChannel? Squad,
    [property: JsonPropertyName("proximity"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] VoiceChannel? Proximity);

/// <summary>One EOS RTC voice room.</summary>
/// <param name="RoomId">Room name.</param>
/// <param name="ClientBaseUrl">Signalling WebSocket the client's EOS SDK connects to (<c>ws://</c> or <c>wss://</c>).</param>
/// <param name="AccessToken">Participant token; the client presents it as the join ticket.</param>
public sealed record VoiceChannel(
    [property: JsonPropertyName("room_id")] string RoomId,
    [property: JsonPropertyName("client_base_url")] string ClientBaseUrl,
    [property: JsonPropertyName("access_token")] string AccessToken);
