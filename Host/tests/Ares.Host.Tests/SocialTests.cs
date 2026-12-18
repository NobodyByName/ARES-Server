using System.Globalization;
using System.Net;
using System.Text.Json;
using Ares.Host.Services.Accounts;

namespace Ares.Host.Tests;

public sealed class SocialTests : IAsyncLifetime
{
    private const string FriendName = "friend";
    private const string Secret = "platform-secret-0123456789";

    private readonly HostHarness _host = HostHarness.Synthetic();

    public ValueTask InitializeAsync() => _host.InitializeAsync();

    public ValueTask DisposeAsync() => _host.DisposeAsync();

    private Account Tester => new AccountDirectory(_host.Database.Store, TimeProvider.System).Find(TestDatabase.UserId)!;

    [Fact]
    public async Task Added_friends_list_each_other_and_the_connected_one_is_notified()
    {
        (Account friend, string friendBearer) = await SecondAccount();
        Task<HttpResponseMessage> poll = await Connect(friendBearer, friend.UserId);

        Assert.True(_host.Social.AddFriends(Tester, friend));
        Assert.False(_host.Social.AddFriends(friend, Tester));
        Assert.False(_host.Social.AddFriends(friend, friend));
        JsonElement update = Assert.Single((await HostHarness.Json(await poll)).GetProperty("notifications").EnumerateArray());
        JsonElement mine = Assert.Single((await _host.GetJson("/v1/shared/social/friends/get-friends")).GetProperty("friends").EnumerateArray());
        JsonElement theirs = Assert.Single((await HostHarness.Json(await _host.Get("/v1/shared/social/friends/get-friends", friendBearer)))
            .GetProperty("friends").EnumerateArray());

        Assert.Equal("socialFriendListUpdateNotification", update.GetProperty("name").GetString());
        JsonElement added = update.GetProperty("payload");
        Assert.Equal("FriendListUpdate_ADDED", added.GetProperty("type").GetString());
        Assert.Equal("MUTUAL", added.GetProperty("info").GetProperty("type").GetString());
        Assert.Equal(friend.Record.EmbarkUserId, added.GetProperty("embarkId").GetInt64());
        Assert.Equal(Tester.Record.EmbarkUserId, added.GetProperty("friendId").GetInt64());
        Assert.Equal(Tester.Record.EmbarkUserId, added.GetProperty("friendProfile").GetProperty("embarkAccountId").GetInt64());
        Assert.Equal(TestDatabase.UserId, added.GetProperty("friendProfile").GetProperty("tenancyUserId").GetInt64());
        Assert.Equal("0", added.GetProperty("friendProfile").GetProperty("thirdPartyUserId").GetString());

        // The tester is not connected, so only the friend received a notification.
        Assert.Single(_host.Log.Split('\n'), line => line.Contains("\"local_notification_created\"", StringComparison.Ordinal)
            && line.Contains("socialFriendListUpdateNotification", StringComparison.Ordinal));
        Assert.Equal(friend.UserId, mine.GetProperty("profile").GetProperty("tenancyUserId").GetInt64());
        Assert.Equal(FriendName, mine.GetProperty("profile").GetProperty("displayName").GetProperty("name").GetString());
        Assert.Equal("MUTUAL", mine.GetProperty("friendship_type").GetString());
        Assert.Equal(TestDatabase.AccountName, theirs.GetProperty("profile").GetProperty("displayName").GetProperty("name").GetString());
        Assert.Equal("MUTUAL", theirs.GetProperty("friendship_type").GetString());

        Assert.True(_host.Social.RemoveFriends(friend, Tester));
        Assert.False(_host.Social.RemoveFriends(Tester, friend));
        Assert.Empty((await _host.GetJson("/v1/shared/social/friends/get-friends")).GetProperty("friends").EnumerateArray());
    }

    [Fact]
    public async Task A_friends_presence_is_visible_and_notified_without_platform_data()
    {
        (Account friend, string friendBearer) = await SecondAccount();
        Assert.True(_host.Social.AddFriends(Tester, friend));
        Task<HttpResponseMessage> testerPoll = await Connect(await _host.SignIn(), TestDatabase.UserId);
        Task<HttpResponseMessage> friendPoll = await Connect(friendBearer, friend.UserId);

        await _host.Post("/v1/shared/social/party/v2/create", new { platform_session_id = Secret });
        HttpResponseMessage set = await _host.Post("/v1/shared/social/presence/set-rich-presence", new
        {
            richPresence = "#Status_MainMenu",
            platform = "PC",
            hideEmbarkPresence = false,
            additionalRecipients = Array.Empty<long>(),
            attributes = new Dictionary<string, object> { ["PartyID"] = "party", ["PartyIsOpen"] = "true", ["PlatformSessionId"] = Secret },
            platform_session_id = Secret,
        });
        string notified = await (await friendPoll).Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        HttpResponseMessage asked = await _host.Post("/v1/shared/social/presence/get-rich-presence",
            new { tenancyUserIds = new object[] { TestDatabase.UserId.ToString(CultureInfo.InvariantCulture), 42 } }, friendBearer);
        string presences = await asked.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        await testerPoll;

        Assert.Equal(HttpStatusCode.OK, set.StatusCode);
        Assert.DoesNotContain(Secret, notified, StringComparison.Ordinal);
        Assert.DoesNotContain(Secret, presences, StringComparison.Ordinal);
        JsonElement update = Assert.Single(JsonDocument.Parse(notified).RootElement.GetProperty("notifications").EnumerateArray()).GetProperty("payload");
        Assert.Equal("socialUserPresenceUpdateNotification", update.GetProperty("discriminator").GetString());
        Assert.Equal(TestDatabase.UserId.ToString(CultureInfo.InvariantCulture), update.GetProperty("tenancyUserId").GetString());
        Assert.True(update.GetProperty("isOnline").GetBoolean());
        Assert.Equal("party", update.GetProperty("attributes").GetProperty("PartyID").GetString());

        JsonElement[] users = [.. JsonDocument.Parse(presences).RootElement.GetProperty("usersRichPresence").EnumerateArray()];
        Assert.Equal(2, users.Length);
        Assert.True(users[0].GetProperty("isOnline").GetBoolean());
        Assert.Equal("#Status_MainMenu", users[0].GetProperty("richPresence").GetString());
        Assert.Equal("true", users[0].GetProperty("attributes").GetProperty("PartyIsOpen").GetString());
        Assert.Equal("42", users[1].GetProperty("tenancyUserId").GetString());
        Assert.False(users[1].GetProperty("isOnline").GetBoolean());
        Assert.False(users[1].TryGetProperty("attributes", out _));
    }

    [Fact]
    public async Task Players_placed_in_the_same_raid_have_played_with_each_other()
    {
        (Account friend, string friendBearer) = await SecondAccount();
        foreach (string bearer in new[] { await _host.SignIn(), friendBearer })
        {
            await _host.Post("/v1/shared/social/party/v2/create", new { }, bearer);
            string ticket = await _host.StartMatch(bearer);
            Assert.Equal(HttpStatusCode.OK, (await _host.Post("/v1/shared/match/status", new { ticketId = ticket }, bearer)).StatusCode);
        }

        JsonElement mine = Assert.Single((await _host.GetJson("/v1/shared/social/recently-played-with")).GetProperty("recentlyPlayedWith").EnumerateArray());
        JsonElement theirs = Assert.Single((await HostHarness.Json(await _host.Get("/v1/shared/social/recently-played-with", friendBearer)))
            .GetProperty("recentlyPlayedWith").EnumerateArray());

        Assert.Equal(friend.UserId.ToString(CultureInfo.InvariantCulture), mine.GetProperty("tenancyUserId").GetString());
        Assert.Equal(FriendName, mine.GetProperty("profile").GetProperty("displayName").GetProperty("name").GetString());
        Assert.Equal("0", mine.GetProperty("profile").GetProperty("thirdPartyUserId").GetString());
        Assert.Equal(TestDatabase.UserId.ToString(CultureInfo.InvariantCulture), theirs.GetProperty("tenancyUserId").GetString());
    }

    [Fact]
    public async Task A_friend_request_by_display_name_reaches_the_named_player()
    {
        (Account _, string friendBearer) = await SecondAccount();
        const string Path = "/v1/shared/social/friends/request-friendship-by-display-name";

        HttpResponseMessage sent = await _host.Post(Path, new { name = FriendName, discriminator = "0001" });
        HttpResponseMessage unknown = await _host.Post(Path, new { name = "nobody", discriminator = "0001" });
        HttpResponseMessage otherDiscriminator = await _host.Post(Path, new { name = FriendName, discriminator = "0002" });

        Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherDiscriminator.StatusCode);
        JsonElement theirs = Assert.Single((await HostHarness.Json(await _host.Get("/v1/shared/social/friends/get-friends", friendBearer)))
            .GetProperty("friends").EnumerateArray());
        Assert.Equal(TestDatabase.AccountName, theirs.GetProperty("profile").GetProperty("displayName").GetProperty("name").GetString());
    }

    [Fact]
    public async Task Unknown_routes_log_method_path_and_nested_body_keys_without_values()
    {
        HttpResponseMessage response = await _host.Post("/v1/shared/social/unknown-operation",
            new { invitee = new { tenancy_user_id = 5, names = new object[] { new { first = Secret }, new { second = 1 } } }, note = Secret });

        Assert.Equal(HttpStatusCode.NotImplemented, response.StatusCode);
        Assert.DoesNotContain(Secret, _host.Log, StringComparison.Ordinal);
        string line = Assert.Single(_host.Log.Split('\n'), item => item.Contains("\"unimplemented_local_route\":\"POST", StringComparison.Ordinal));
        JsonElement entry = JsonDocument.Parse(line).RootElement;
        Assert.Equal("/v1/shared/social/unknown-operation", entry.GetProperty("path").GetString());
        JsonElement invitee = entry.GetProperty("body_keys").GetProperty("invitee");
        Assert.Equal("number", invitee.GetProperty("tenancy_user_id").GetString());
        JsonElement names = Assert.Single(invitee.GetProperty("names").EnumerateArray());
        Assert.Equal("string", names.GetProperty("first").GetString());
        Assert.Equal("number", names.GetProperty("second").GetString());
        Assert.Equal("string", entry.GetProperty("body_keys").GetProperty("note").GetString());
    }

    private Task<(Account Account, string Bearer)> SecondAccount() => _host.CreateAccount(FriendName);

    private Task<Task<HttpResponseMessage>> Connect(string bearer, long userId) => _host.Connect(bearer, userId);
}
