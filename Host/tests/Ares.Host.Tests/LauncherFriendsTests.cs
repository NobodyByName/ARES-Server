using System.Globalization;
using System.Net;
using System.Text.Json;
using Ares.Host.Services.Accounts;
using Ares.Host.Services.Social;
using Ares.Host.Services.Status;

namespace Ares.Host.Tests;

public sealed class LauncherFriendsTests : IAsyncLifetime
{
    private readonly HostHarness _host = HostHarness.Synthetic();

    public ValueTask InitializeAsync() => _host.InitializeAsync();

    public ValueTask DisposeAsync() => _host.DisposeAsync();

    [Fact]
    public async Task The_status_document_lists_the_friends_feature()
    {
        using HttpClient client = _host.Anonymous();
        JsonElement status = await HostHarness.Json(await client.GetAsync(PublicStatus.Path, TestContext.Current.CancellationToken));

        Assert.Contains(PublicStatus.FriendsFeature, status.GetProperty("features").EnumerateArray().Select(feature => feature.GetString()));
    }

    [Fact]
    public async Task Launcher_tokens_and_game_tokens_only_open_their_own_routes()
    {
        (_, string gameBearer) = await _host.CreateAccount("alice");
        string launcherBearer = await _host.LauncherBearer("alice", "alice-password");

        Assert.Equal(HttpStatusCode.OK, (await _host.Get(SocialService.LauncherFriendsPath, launcherBearer)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _host.Get(SocialService.LauncherFriendsPath, gameBearer)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _host.Get("/v1/shared/social/friends/get-friends", launcherBearer)).StatusCode);
        using HttpClient anonymous = _host.Anonymous();
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await anonymous.GetAsync(SocialService.LauncherFriendsPath, TestContext.Current.CancellationToken)).StatusCode);
    }

    [Fact]
    public async Task Requests_accepts_and_removals_from_the_launcher_reach_the_game()
    {
        (Account alice, _) = await _host.CreateAccount("alice");
        (Account bob, string bobGame) = await _host.CreateAccount("bob");
        string aliceLauncher = await _host.LauncherBearer("alice", "alice-password");
        string bobLauncher = await _host.LauncherBearer("bob", "bob-password");
        Task<HttpResponseMessage> bobPoll = await _host.Connect(bobGame, bob.UserId);

        Assert.Equal("requested", await Act(SocialService.LauncherRequestPath, "Bob", aliceLauncher));
        Assert.Single(SocialHarness.Named(await (await bobPoll).Content.ReadAsStringAsync(TestContext.Current.CancellationToken),
            "socialFriendListUpdateNotification"));
        Assert.Equal("already_requested", await Act(SocialService.LauncherRequestPath, "bob", aliceLauncher));
        JsonElement aliceList = await Friends(aliceLauncher);
        Assert.Equal(["bob"], Names(aliceList, "outgoing"));
        Assert.Empty(Names(aliceList, "incoming"));
        Assert.Equal(["alice"], Names(await Friends(bobLauncher), "incoming"));

        Assert.Equal("accepted", await Act(SocialService.LauncherRequestPath, "alice", bobLauncher));
        aliceList = await Friends(aliceLauncher);
        JsonElement friend = Assert.Single(aliceList.GetProperty("friends").EnumerateArray());
        Assert.Equal("bob", friend.GetProperty("name").GetString());
        Assert.True(friend.GetProperty("online").GetBoolean());
        Assert.False(Assert.Single((await Friends(bobLauncher)).GetProperty("friends").EnumerateArray()).GetProperty("online").GetBoolean());
        // Launcher calls never make a player count as connected.
        Assert.Null(_host.Players.Online(alice.UserId));
        string raw = aliceList.GetRawText();
        Assert.DoesNotContain(bob.UserId.ToString(CultureInfo.InvariantCulture), raw, StringComparison.Ordinal);
        Assert.DoesNotContain(bob.Record.EmbarkUserId.ToString(CultureInfo.InvariantCulture), raw, StringComparison.Ordinal);
        Assert.Equal("already_friends", await Act(SocialService.LauncherRequestPath, "bob", aliceLauncher));

        Assert.Equal("removed", await Act(SocialService.LauncherRemovePath, "bob", aliceLauncher));
        Assert.Empty(Names(await Friends(aliceLauncher), "friends"));
        Assert.Empty(Names(await Friends(bobLauncher), "friends"));
        Assert.Equal("not_friends", await Act(SocialService.LauncherRemovePath, "bob", aliceLauncher));
    }

    [Fact]
    public async Task Declining_and_cancelling_requests_remove_them_for_both_players()
    {
        _ = await _host.CreateAccount("alice");
        _ = await _host.CreateAccount("bob");
        string aliceLauncher = await _host.LauncherBearer("alice", "alice-password");
        string bobLauncher = await _host.LauncherBearer("bob", "bob-password");

        Assert.Equal("requested", await Act(SocialService.LauncherRequestPath, "bob", aliceLauncher));
        Assert.Equal("removed", await Act(SocialService.LauncherRemovePath, "alice", bobLauncher));
        Assert.Empty(Names(await Friends(aliceLauncher), "outgoing"));

        Assert.Equal("requested", await Act(SocialService.LauncherRequestPath, "bob", aliceLauncher));
        Assert.Equal("removed", await Act(SocialService.LauncherRemovePath, "bob", aliceLauncher));
        Assert.Empty(Names(await Friends(bobLauncher), "incoming"));
    }

    [Fact]
    public async Task Unknown_names_self_requests_and_blocks_are_refused()
    {
        (Account alice, _) = await _host.CreateAccount("alice");
        (_, string bobGame) = await _host.CreateAccount("bob");
        string aliceLauncher = await _host.LauncherBearer("alice", "alice-password");
        Assert.Equal(HttpStatusCode.OK,
            (await _host.Post("/v1/shared/social/block-players/block-player", new { embarkUserId = alice.Record.EmbarkUserId }, bobGame)).StatusCode);

        Assert.Equal(HttpStatusCode.NotFound, (await Post(SocialService.LauncherRequestPath, "nobody", aliceLauncher)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Post(SocialService.LauncherRemovePath, "nobody", aliceLauncher)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await Post(SocialService.LauncherRequestPath, "alice", aliceLauncher)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await Post(SocialService.LauncherRequestPath, "bob", aliceLauncher)).StatusCode);
    }

    private async Task<JsonElement> Friends(string bearer)
    {
        HttpResponseMessage response = await _host.Get(SocialService.LauncherFriendsPath, bearer);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await HostHarness.Json(response);
    }

    private Task<HttpResponseMessage> Post(string path, string name, string bearer) => _host.Post(path, new LauncherFriendRequest(name), bearer);

    private async Task<string?> Act(string path, string name, string bearer)
    {
        HttpResponseMessage response = await Post(path, name, bearer);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await HostHarness.Json(response)).GetProperty("result").GetString();
    }

    private static string?[] Names(JsonElement list, string property) =>
        [.. list.GetProperty(property).EnumerateArray().Select(player => player.GetProperty("name").GetString())];
}
