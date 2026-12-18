using System.Text.Json;
using Ares.Structs.Backend;
using Ares.Structs.Backend.Voice;

namespace Ares.Structs.Tests.Backend;

public sealed class VoiceJsonTests
{
    [Fact]
    public void Credentials_carry_each_requested_room_under_its_channel_name_in_snake_case()
    {
        VoiceChatCredentials credentials = new(null, null, new VoiceChannel("proximity-vc-server", "ws://voice.example:18090/", "ticket"));
        using JsonDocument document = JsonDocument.Parse(JsonSerializer.Serialize(credentials, BackendJson.Options));

        Assert.Equal(["proximity"], document.RootElement.EnumerateObject().Select(property => property.Name));
        JsonElement room = document.RootElement.GetProperty("proximity");
        Assert.Equal(["room_id", "client_base_url", "access_token"], room.EnumerateObject().Select(property => property.Name));
        Assert.Equal("proximity-vc-server", room.GetProperty("room_id").GetString());
    }

    [Fact]
    public void The_request_reads_the_wanted_channels()
    {
        VoiceChatCredentialsRequest request = JsonSerializer.Deserialize<VoiceChatCredentialsRequest>(
            """{"gameServerName":"server","party":false,"proximity":true,"squad":false}""", BackendJson.Options)!;

        Assert.Equal(new VoiceChatCredentialsRequest("server", Party: false, Proximity: true, Squad: false), request);
    }

    [Fact]
    public void Join_reads_the_ticket_and_user_and_ignores_members_ARES_does_not_use()
    {
        RtcClientMessage join = JsonSerializer.Deserialize<RtcClientMessage>(
            """
            {"type":"join","ticket":"t","user_token":"123","options":["subscribe"],"version":"1.19.2.1-58105819",
             "device":{"os":"Windows"},"status":{"is_muted":1},"connection_id":"AB","video":{"width":0}}
            """)!;

        Assert.Equal(RtcMessageTypes.Join, join.Type);
        Assert.Equal("t", join.Ticket);
        Assert.Equal("123", join.UserToken);
        Assert.Equal("1.19.2.1-58105819", join.Version);
    }

    [Fact]
    public void Server_messages_carry_their_type_and_snake_case_members()
    {
        RtcStreamVideo video = new(6, 0, 1, 0, 15, [16, 17, 18], [12, 13, 14], 11, 0);
        RtcUserJoined user = new(new RtcUserMetadata("0", "windows"), new RtcUserSsrcs(10, 15, 11), new RtcUserStatus(0, 1, 0, 0, "unsupported"),
            [new RtcStream(new RtcStreamAudio(0, false, 10), null, RtcSignalling.DefaultStreamId, video)], "123");
        using JsonDocument joined = JsonDocument.Parse(JsonSerializer.Serialize(user));

        Assert.Equal(["metadata", "ssrc", "status", "streams", "user_token", "type"], joined.RootElement.EnumerateObject().Select(property => property.Name));
        Assert.Equal("user_joined", joined.RootElement.GetProperty("type").GetString());
        Assert.False(joined.RootElement.GetProperty("streams")[0].TryGetProperty("status", out _));
        Assert.Equal(16u, joined.RootElement.GetProperty("streams")[0].GetProperty("video").GetProperty("sim_rtx_ssrc")[0].GetUInt32());

        using JsonDocument mute = JsonDocument.Parse(JsonSerializer.Serialize(new RtcMuteAudio(true, 2, RtcSignalling.DefaultStreamId, "123")));
        Assert.Equal("""{"is_muted":true,"reason_enum":2,"stream_id":"default","user_token":"123","type":"mute_audio"}""", mute.RootElement.GetRawText());
    }
}
