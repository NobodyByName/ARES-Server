using System.Text.Json.Serialization;

namespace Ares.Structs.Backend.Voice;

/// <summary>
/// EOS RTC signalling: JSON text frames with a <c>type</c> member on the WebSocket named by
/// <see cref="VoiceChannel.ClientBaseUrl"/>, plus the keep-alive frame <see cref="KeepAlive"/>.
/// </summary>
public static class RtcSignalling
{
    /// <summary>Keep-alive text frame; the client sends it every few seconds and the server answers with the same frame.</summary>
    public const string KeepAlive = " ";

    /// <summary>WebSocket subprotocol the client asks for.</summary>
    public const string SubProtocol = "wss";

    /// <summary>The only stream id of a voice participant.</summary>
    public const string DefaultStreamId = "default";

    /// <summary>Close reason the server gives after a participant leaves.</summary>
    public const string CloseReason = "Bye";

    /// <summary>Number of reserved audio streams a server forwards to each participant.</summary>
    public const int ReservedAudioStreams = 5;

    /// <summary>Distance between consecutive reserved audio stream SSRCs.</summary>
    public const int ReservedAudioStreamStep = 10;

    /// <summary>SSRCs one participant occupies: audio, video, three simulcast, RTX and three simulcast RTX, plus reserved streams.</summary>
    public const int SsrcBlock = 60;

    /// <summary>Audio SSRC of the first participant in a room.</summary>
    public const int FirstAudioSsrc = 10;

    /// <summary>Options the server confirms in <see cref="RtcJoinResponse.Options"/>.</summary>
    public static IReadOnlyList<string> ServerOptions { get; } = ["speaking", "dtx", "echo", "reserved_audio_streams", "unified_plan", "ras_csrc"];
}

/// <summary>Message <c>type</c> values.</summary>
public static class RtcMessageTypes
{
    /// <summary>Client asks to join the room of its ticket.</summary>
    public const string Join = "join";

    /// <summary>Server's answer to <see cref="Join"/>: media address, ICE and DTLS parameters, SSRCs and the room's users.</summary>
    public const string JoinResponse = "join_res";

    /// <summary>Client sends its DTLS certificate fingerprint.</summary>
    public const string JoinUpdate = "join_update";

    /// <summary>A participant is in the room (also sent to the participant itself).</summary>
    public const string UserJoined = "user_joined";

    /// <summary>A participant leaves (client) or left (server).</summary>
    public const string UserLeft = "user_left";

    /// <summary>Client position; carries zeros.</summary>
    public const string Position = "position";

    /// <summary>Client wants another participant's audio.</summary>
    public const string Subscribe = "subscribe";

    /// <summary>Client blocks or unblocks another participant's audio (proximity range).</summary>
    public const string Block = "block";

    /// <summary>A participant's microphone mute state.</summary>
    public const string MuteAudio = "mute_audio";

    /// <summary>Whether the receiving participant itself is speaking.</summary>
    public const string Speaking = "speaking";

    /// <summary>A participant sends audio only.</summary>
    public const string AudioOnly = "audio_only";

    /// <summary>The loudest participant changed.</summary>
    public const string DominantSpeaker = "dominant_speaker";

    /// <summary>Link quality of the receiving participant.</summary>
    public const string NetworkStatus = "network_status";
}

/// <summary>Any client message; members a message type does not carry are null.</summary>
/// <param name="Type">Message type (<see cref="RtcMessageTypes"/>).</param>
/// <param name="Ticket"><see cref="RtcMessageTypes.Join"/>: the access token of the voice credentials.</param>
/// <param name="UserToken">Participant id: the player's user id as a decimal string.</param>
/// <param name="ConnectionId"><see cref="RtcMessageTypes.Join"/>: 32 uppercase hex digits per connection attempt.</param>
/// <param name="Version"><see cref="RtcMessageTypes.Join"/>: RTC library version.</param>
/// <param name="Fingerprint"><see cref="RtcMessageTypes.JoinUpdate"/>: the client's DTLS certificate fingerprint.</param>
/// <param name="SenderToken"><see cref="RtcMessageTypes.Subscribe"/> and <see cref="RtcMessageTypes.Block"/>: the other participant.</param>
/// <param name="Audio"><see cref="RtcMessageTypes.Subscribe"/>: whether audio is wanted.</param>
/// <param name="Block"><see cref="RtcMessageTypes.Block"/>: true to block, false to unblock.</param>
/// <param name="IsMuted"><see cref="RtcMessageTypes.MuteAudio"/>: 1 when muted.</param>
/// <param name="ReasonEnum"><see cref="RtcMessageTypes.MuteAudio"/>: why.</param>
public sealed record RtcClientMessage(
    [property: JsonPropertyName("type")] string? Type,
    [property: JsonPropertyName("ticket")] string? Ticket = null,
    [property: JsonPropertyName("user_token")] string? UserToken = null,
    [property: JsonPropertyName("connection_id")] string? ConnectionId = null,
    [property: JsonPropertyName("version")] string? Version = null,
    [property: JsonPropertyName("fingerprint")] RtcFingerprint? Fingerprint = null,
    [property: JsonPropertyName("sender_token")] string? SenderToken = null,
    [property: JsonPropertyName("audio")] bool? Audio = null,
    [property: JsonPropertyName("block")] bool? Block = null,
    [property: JsonPropertyName("is_muted")] int? IsMuted = null,
    [property: JsonPropertyName("reason_enum")] int? ReasonEnum = null);

/// <summary>A DTLS certificate fingerprint: <c>sha-256 AB:CD:…</c> (32 bytes in uppercase hex).</summary>
/// <param name="Fingerprint">Hash name, a space and the colon-separated digest.</param>
public sealed record RtcFingerprint([property: JsonPropertyName("fingerprint")] string Fingerprint);

/// <summary>ICE parameters of the media server. With no servers the media server is ICE-lite and answers the client's checks.</summary>
/// <param name="Password">ICE password; the key of the STUN message integrity.</param>
/// <param name="Servers">STUN/TURN servers; empty.</param>
/// <param name="UsernameFragment">ICE username fragment; the client's STUN USERNAME is <c>&lt;this&gt;:&lt;client ufrag&gt;</c>.</param>
public sealed record RtcIce(
    [property: JsonPropertyName("pwd")] string Password,
    [property: JsonPropertyName("servers")] IReadOnlyList<string> Servers,
    [property: JsonPropertyName("ufrag")] string UsernameFragment);

/// <summary>SDES crypto parameters; empty with DTLS-SRTP.</summary>
/// <param name="KeyParams">Always empty.</param>
public sealed record RtcCrypto([property: JsonPropertyName("key_params")] string KeyParams);

/// <summary>Video settings; voice rooms carry no codecs.</summary>
/// <param name="Codecs">Always empty.</param>
public sealed record RtcVideo([property: JsonPropertyName("codecs")] IReadOnlyList<string> Codecs);

/// <summary>One reserved audio stream on which the server forwards another participant's audio.</summary>
/// <param name="Ssrc">RTP SSRC of the stream.</param>
public sealed record RtcReservedAudioStream([property: JsonPropertyName("ssrc")] uint Ssrc);

/// <summary>The SSRCs a participant sends on (<see cref="RtcJoinResponse.Ssrc"/>).</summary>
/// <param name="Audio">Audio SSRC.</param>
/// <param name="Video">Video SSRC.</param>
/// <param name="VideoRtx">Video retransmission SSRC.</param>
/// <param name="VideoSimulcast">Simulcast video SSRCs.</param>
/// <param name="VideoSimulcastRtx">Simulcast retransmission SSRCs.</param>
public sealed record RtcOwnSsrcs(
    [property: JsonPropertyName("audio")] uint Audio,
    [property: JsonPropertyName("video")] uint Video,
    [property: JsonPropertyName("video_rtx")] uint VideoRtx,
    [property: JsonPropertyName("video_sim")] IReadOnlyList<uint> VideoSimulcast,
    [property: JsonPropertyName("video_sim_rtx")] IReadOnlyList<uint> VideoSimulcastRtx);

/// <summary>The SSRCs of another participant (<see cref="RtcUserJoined.Ssrc"/>).</summary>
/// <param name="Audio">Audio SSRC.</param>
/// <param name="Rtx">Video retransmission SSRC.</param>
/// <param name="Video">Video SSRC.</param>
public sealed record RtcUserSsrcs(
    [property: JsonPropertyName("audio")] uint Audio,
    [property: JsonPropertyName("rtx")] uint Rtx,
    [property: JsonPropertyName("video")] uint Video);

/// <summary>Audio state of a stream.</summary>
/// <param name="AudioMutedReason">Why it is muted (0 when not).</param>
/// <param name="IsMuted">Whether it is muted.</param>
/// <param name="Ssrc">Audio SSRC.</param>
public sealed record RtcStreamAudio(
    [property: JsonPropertyName("audio_muted_reason")] int AudioMutedReason,
    [property: JsonPropertyName("is_muted")] bool IsMuted,
    [property: JsonPropertyName("ssrc")] uint Ssrc);

/// <summary>Video state of a stream; voice participants are audio only.</summary>
/// <param name="AudioOnlyReason">Why the stream is audio only.</param>
/// <param name="Height">Video height.</param>
/// <param name="IsAudioOnly">1.</param>
/// <param name="IsScreencast">0.</param>
/// <param name="RtxSsrc">Retransmission SSRC.</param>
/// <param name="SimulcastRtxSsrcs">Simulcast retransmission SSRCs.</param>
/// <param name="SimulcastSsrcs">Simulcast SSRCs.</param>
/// <param name="Ssrc">Video SSRC.</param>
/// <param name="Width">Video width.</param>
public sealed record RtcStreamVideo(
    [property: JsonPropertyName("audio_only_reason")] int AudioOnlyReason,
    [property: JsonPropertyName("height")] int Height,
    [property: JsonPropertyName("is_audio_only")] int IsAudioOnly,
    [property: JsonPropertyName("is_screencast")] int IsScreencast,
    [property: JsonPropertyName("rtx_ssrc")] uint RtxSsrc,
    [property: JsonPropertyName("sim_rtx_ssrc")] IReadOnlyList<uint> SimulcastRtxSsrcs,
    [property: JsonPropertyName("sim_ssrc")] IReadOnlyList<uint> SimulcastSsrcs,
    [property: JsonPropertyName("ssrc")] uint Ssrc,
    [property: JsonPropertyName("width")] int Width);

/// <summary>One stream of a participant.</summary>
/// <param name="Audio">Audio state.</param>
/// <param name="Status">0 in <see cref="RtcJoinResponse.Stream"/>; absent in <see cref="RtcUserJoined.Streams"/>.</param>
/// <param name="StreamId"><see cref="RtcSignalling.DefaultStreamId"/>.</param>
/// <param name="Video">Video state.</param>
public sealed record RtcStream(
    [property: JsonPropertyName("audio")] RtcStreamAudio Audio,
    [property: JsonPropertyName("status"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? Status,
    [property: JsonPropertyName("stream_id")] string StreamId,
    [property: JsonPropertyName("video")] RtcStreamVideo Video);

/// <summary>Participant state in <see cref="RtcUserJoined"/>.</summary>
/// <param name="AudioMutedReason">Why the microphone is muted (0 when not).</param>
/// <param name="IsAudioOnly">1.</param>
/// <param name="IsMuted">1 when muted.</param>
/// <param name="IsScreencast">0.</param>
/// <param name="Reason">Why video is off: <c>unsupported</c>.</param>
public sealed record RtcUserStatus(
    [property: JsonPropertyName("audio_muted_reason")] int AudioMutedReason,
    [property: JsonPropertyName("is_audio_only")] int IsAudioOnly,
    [property: JsonPropertyName("is_muted")] int IsMuted,
    [property: JsonPropertyName("is_screencast")] int IsScreencast,
    [property: JsonPropertyName("reason")] string Reason);

/// <summary>Participant platform in <see cref="RtcUserJoined"/>.</summary>
/// <param name="OnlinePlatformType">From the client's join <c>device</c>: <c>"0"</c>.</param>
/// <param name="Platform">Lowercase platform, e.g. <c>windows</c>.</param>
public sealed record RtcUserMetadata(
    [property: JsonPropertyName("online_platform_type")] string OnlinePlatformType,
    [property: JsonPropertyName("platform")] string Platform);

/// <summary>A server signalling message: a JSON object whose <c>type</c> member names it.</summary>
public interface IRtcServerMessage
{
    /// <summary>The message type (<see cref="RtcMessageTypes"/>).</summary>
    [JsonPropertyName("type")]
    string Type { get; }
}

/// <summary>Server message: a participant is in the room. <see cref="RtcJoinResponse.Users"/> holds these as JSON strings.</summary>
/// <param name="Metadata">Platform.</param>
/// <param name="Ssrc">The participant's SSRCs.</param>
/// <param name="Status">Mute and video state.</param>
/// <param name="Streams">The participant's single stream.</param>
/// <param name="UserToken">Participant id.</param>
public sealed record RtcUserJoined(
    [property: JsonPropertyName("metadata")] RtcUserMetadata Metadata,
    [property: JsonPropertyName("ssrc")] RtcUserSsrcs Ssrc,
    [property: JsonPropertyName("status")] RtcUserStatus Status,
    [property: JsonPropertyName("streams")] IReadOnlyList<RtcStream> Streams,
    [property: JsonPropertyName("user_token")] string UserToken) : IRtcServerMessage
{
    /// <summary><see cref="RtcMessageTypes.UserJoined"/>.</summary>
    [JsonPropertyName("type")]
    public string Type => RtcMessageTypes.UserJoined;
}

/// <summary>Server answer to <see cref="RtcMessageTypes.Join"/>.</summary>
/// <param name="AbortOnInactivity">True.</param>
/// <param name="Crypto">Empty SDES parameters.</param>
/// <param name="Fingerprint">The media server's DTLS certificate fingerprint.</param>
/// <param name="Ice">The media server's ICE parameters.</param>
/// <param name="Ipv4">Media server IPv4 address.</param>
/// <param name="Ipv6">Media server IPv6 address; empty when there is none.</param>
/// <param name="MaxAverageBitrate">0.</param>
/// <param name="Options"><see cref="RtcSignalling.ServerOptions"/>.</param>
/// <param name="PacketTime">Audio packet duration in milliseconds: 60.</param>
/// <param name="ReservedAudioStreams">The SSRCs on which this participant receives other participants' audio.</param>
/// <param name="SslTcpPort">TCP media fallback port; 0 for none.</param>
/// <param name="Ssrc">The SSRCs this participant sends on.</param>
/// <param name="Status">0.</param>
/// <param name="Stream">This participant's stream.</param>
/// <param name="TcpPort">0.</param>
/// <param name="UdpPort">Media server UDP port.</param>
/// <param name="UserToken">This participant's id.</param>
/// <param name="Users">Every other participant already in the room, as <see cref="RtcUserJoined"/> JSON strings.</param>
/// <param name="Video">No video codecs.</param>
/// <param name="VideoMaxBitrateP2P">800000.</param>
/// <param name="VideoMaxSize">0.</param>
public sealed record RtcJoinResponse(
    [property: JsonPropertyName("abort_on_inactivity")] bool AbortOnInactivity,
    [property: JsonPropertyName("crypto")] RtcCrypto Crypto,
    [property: JsonPropertyName("fingerprint")] RtcFingerprint Fingerprint,
    [property: JsonPropertyName("ice")] RtcIce Ice,
    [property: JsonPropertyName("ipv4")] string Ipv4,
    [property: JsonPropertyName("ipv6")] string Ipv6,
    [property: JsonPropertyName("maxaveragebitrate")] int MaxAverageBitrate,
    [property: JsonPropertyName("options")] IReadOnlyList<string> Options,
    [property: JsonPropertyName("ptime")] int PacketTime,
    [property: JsonPropertyName("reserved_audio_streams")] IReadOnlyList<RtcReservedAudioStream> ReservedAudioStreams,
    [property: JsonPropertyName("ssltcp_port")] int SslTcpPort,
    [property: JsonPropertyName("ssrc")] RtcOwnSsrcs Ssrc,
    [property: JsonPropertyName("status")] int Status,
    [property: JsonPropertyName("stream")] RtcStream Stream,
    [property: JsonPropertyName("tcp_port")] int TcpPort,
    [property: JsonPropertyName("udp_port")] int UdpPort,
    [property: JsonPropertyName("user_token")] string UserToken,
    [property: JsonPropertyName("users")] IReadOnlyList<string> Users,
    [property: JsonPropertyName("video")] RtcVideo Video,
    [property: JsonPropertyName("video_max_bitrate_p2p")] int VideoMaxBitrateP2P,
    [property: JsonPropertyName("video_max_size")] int VideoMaxSize) : IRtcServerMessage
{
    /// <summary><see cref="RtcMessageTypes.JoinResponse"/>.</summary>
    [JsonPropertyName("type")]
    public string Type => RtcMessageTypes.JoinResponse;
}

/// <summary>Server message: a participant's microphone mute state.</summary>
/// <param name="IsMuted">Whether muted.</param>
/// <param name="ReasonEnum">The reason the client gave.</param>
/// <param name="StreamId"><see cref="RtcSignalling.DefaultStreamId"/>.</param>
/// <param name="UserToken">Participant id.</param>
public sealed record RtcMuteAudio(
    [property: JsonPropertyName("is_muted")] bool IsMuted,
    [property: JsonPropertyName("reason_enum")] int ReasonEnum,
    [property: JsonPropertyName("stream_id")] string StreamId,
    [property: JsonPropertyName("user_token")] string UserToken) : IRtcServerMessage
{
    /// <summary><see cref="RtcMessageTypes.MuteAudio"/>.</summary>
    [JsonPropertyName("type")]
    public string Type => RtcMessageTypes.MuteAudio;
}

/// <summary>Server message: whether the receiving participant is speaking.</summary>
/// <param name="IsSpeaking">1 while speaking.</param>
/// <param name="StreamId"><see cref="RtcSignalling.DefaultStreamId"/>.</param>
/// <param name="UserToken">The receiving participant's id.</param>
public sealed record RtcSpeaking(
    [property: JsonPropertyName("is_speaking")] int IsSpeaking,
    [property: JsonPropertyName("stream_id")] string StreamId,
    [property: JsonPropertyName("user_token")] string UserToken) : IRtcServerMessage
{
    /// <summary><see cref="RtcMessageTypes.Speaking"/>.</summary>
    [JsonPropertyName("type")]
    public string Type => RtcMessageTypes.Speaking;
}

/// <summary>Server message: a participant sends audio only (sent after the receiver subscribes to it).</summary>
/// <param name="IsAudioOnly">1.</param>
/// <param name="Reason"><c>unsupported</c>.</param>
/// <param name="ReasonEnum">6.</param>
/// <param name="StreamId"><see cref="RtcSignalling.DefaultStreamId"/>.</param>
/// <param name="UserToken">The participant.</param>
public sealed record RtcAudioOnly(
    [property: JsonPropertyName("is_audio_only")] int IsAudioOnly,
    [property: JsonPropertyName("reason")] string Reason,
    [property: JsonPropertyName("reason_enum")] int ReasonEnum,
    [property: JsonPropertyName("stream_id")] string StreamId,
    [property: JsonPropertyName("user_token")] string UserToken) : IRtcServerMessage
{
    /// <summary><see cref="RtcMessageTypes.AudioOnly"/>.</summary>
    [JsonPropertyName("type")]
    public string Type => RtcMessageTypes.AudioOnly;
}

/// <summary>Server message: the loudest participant.</summary>
/// <param name="UserToken">The participant.</param>
public sealed record RtcDominantSpeaker([property: JsonPropertyName("user_token")] string UserToken) : IRtcServerMessage
{
    /// <summary><see cref="RtcMessageTypes.DominantSpeaker"/>.</summary>
    [JsonPropertyName("type")]
    public string Type => RtcMessageTypes.DominantSpeaker;
}

/// <summary>Server message: link quality of the receiving participant.</summary>
/// <param name="Downlink">0.</param>
/// <param name="Uplink">0.</param>
/// <param name="UserToken">The receiving participant's id.</param>
public sealed record RtcNetworkStatus(
    [property: JsonPropertyName("downlink")] int Downlink,
    [property: JsonPropertyName("uplink")] int Uplink,
    [property: JsonPropertyName("user_token")] string UserToken) : IRtcServerMessage
{
    /// <summary><see cref="RtcMessageTypes.NetworkStatus"/>.</summary>
    [JsonPropertyName("type")]
    public string Type => RtcMessageTypes.NetworkStatus;
}

/// <summary>Server message: a participant left the room.</summary>
/// <param name="UserToken">The participant.</param>
public sealed record RtcUserLeft([property: JsonPropertyName("user_token")] string UserToken) : IRtcServerMessage
{
    /// <summary><see cref="RtcMessageTypes.UserLeft"/>.</summary>
    [JsonPropertyName("type")]
    public string Type => RtcMessageTypes.UserLeft;
}
