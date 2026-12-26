using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Ares.Host.Services.Status;
using Ares.Structs.Backend.Accounts;
using Ares.Structs.Backend.Identity;
using Ares.Structs.Backend.Platform;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Backend.Social;
using Ares.Structs.Core;

namespace Ares.Host.Tests;

public sealed class HostRouteTests : IAsyncLifetime
{
    private readonly HostHarness _host = HostHarness.Synthetic();

    public ValueTask InitializeAsync() => _host.InitializeAsync();

    public ValueTask DisposeAsync() => _host.DisposeAsync();

    [Fact]
    public async Task Archive_keys_are_served_without_sign_in()
    {
        JsonElement keys = await _host.GetJson(ArchiveKeysEndpoint.Path);

        Assert.Equal(GameBuild.SteamBuildId.ToString(CultureInfo.InvariantCulture), keys.GetProperty("game_build").GetString());
        Assert.Equal("000102030405060708090A0B0C0D0E0F101112131415161718191A1B1C1D1E1F", keys.GetProperty("pak_key").GetString());
        Assert.Equal(8, keys.GetProperty("container_key").GetArrayLength());
    }

    [Fact]
    public async Task Status_health_and_unknown_routes()
    {
        JsonElement status = await _host.GetJson("/ares/v1/status");
        HttpResponseMessage unknown = await _host.Client.GetAsync("/nope", TestContext.Current.CancellationToken);

        Assert.Equal(1, status.GetProperty("protocol").GetInt32());
        Assert.True(status.GetProperty("matchmaking").GetBoolean());
        Assert.Equal(0, status.GetProperty("raids").GetProperty("active").GetInt32());
        Assert.Equal("ARES-Host", (await _host.GetJson("/health")).GetProperty("service").GetString());
        Assert.Equal(HttpStatusCode.NotImplemented, unknown.StatusCode);
        Assert.Equal("ARES-Host", unknown.Headers.Server.ToString());
    }

    [Fact]
    public async Task Prelude_and_device_lookup_answer_without_sign_in()
    {
        using HttpClient client = _host.Anonymous();
        foreach (string path in new[] { IdentityPaths.Prelude, PlatformPaths.AnticheatLookupDeviceId })
        {
            using HttpResponseMessage response = await client.PostAsJsonAsync(path, new { }, TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(JsonValueKind.Object, (await HostHarness.Json(response)).ValueKind);
        }
    }

    [Theory]
    [InlineData("localhost", true)]
    [InlineData("127.0.0.1:18081", true)]
    [InlineData("127.0.0.1:18080", false)]
    public async Task Sign_in_on_another_address_than_public_origin_warns(string address, bool warns)
    {
        using HttpClient client = _host.Anonymous();
        using HttpRequestMessage request = new(HttpMethod.Post, IdentityPaths.Token);
        request.Headers.Host = address;
        request.Content = new FormUrlEncodedContent([new KeyValuePair<string, string>("grant_type", "external")]);
        using HttpResponseMessage response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(warns, _host.Log.Contains("\"sign_in_address\":\"" + address + "\"", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Menu_sync_reads_the_players_tutorial_state_and_an_empty_cafe_event()
    {
        using HttpClient anonymous = _host.Anonymous();
        foreach (string path in new[] { ProgressionPaths.Ftue, ProgressionPaths.PcCafeList })
        {
            using HttpResponseMessage response = await anonymous.GetAsync(path, TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        Assert.True((await _host.GetJson(ProgressionPaths.Ftue)).GetProperty("extracted").GetBoolean());
        using HttpResponseMessage updated = await _host.Post(AccountPaths.SetPersistentPlayerKeys, new
        {
            persistentPlayerKeys = new[] { new { key = PersistentPlayerKeyNames.FirstStartupExtracted, value = "false" } },
        });
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.False((await _host.GetJson(ProgressionPaths.Ftue)).GetProperty("extracted").GetBoolean());

        JsonElement cafe = await _host.GetJson(ProgressionPaths.PcCafeList);
        Assert.Equal(0, cafe.GetProperty("endAt").GetInt64());
        Assert.Empty(cafe.GetProperty("attendanceReward").EnumerateArray());
        Assert.Empty(cafe.GetProperty("missionReward").EnumerateArray());
        Assert.Empty(cafe.GetProperty("attendance").GetProperty("claimedDays").EnumerateArray());
        Assert.Empty(cafe.GetProperty("mission").GetProperty("claimedTimes").EnumerateArray());
    }

    [Fact]
    public async Task Routes_match_method_and_path_exactly()
    {
        using HttpClient client = _host.Anonymous();
        HttpResponseMessage statusByPost = await client.PostAsJsonAsync(PublicStatus.Path, new { }, TestContext.Current.CancellationToken);
        HttpResponseMessage scenariosByGet = await client.GetAsync("/v1/shared/scenarios", TestContext.Current.CancellationToken);
        HttpResponseMessage trailingSlash = await client.PostAsJsonAsync("/v1/shared/heartbeat/", new { }, TestContext.Current.CancellationToken);
        HttpResponseMessage healthByPost = await client.PostAsJsonAsync("/health", new { }, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotImplemented, statusByPost.StatusCode);
        Assert.Equal(HttpStatusCode.NotImplemented, scenariosByGet.StatusCode);
        Assert.Equal(HttpStatusCode.NotImplemented, trailingSlash.StatusCode);
        Assert.Equal(HttpStatusCode.OK, healthByPost.StatusCode);
    }

    [Fact]
    public async Task Every_backend_route_except_sign_in_needs_a_signed_in_player()
    {
        using HttpClient client = _host.Anonymous();
        foreach (string path in new[] { "/v1/shared/player/activity", "/v1/shared/manifest", "/v1/shared/scenarios", "/v1/shared/heartbeat",
                     "/v1/shared/get-persistent-player-keys", "/auth/v1/oauth/token" })
        {
            HttpResponseMessage anonymous = await client.PostAsJsonAsync(path, new { }, TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        }

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/v1/shared/game-settings", TestContext.Current.CancellationToken)).StatusCode);
        HttpResponseMessage forged = await _host.Post("/v1/shared/player/activity", new { }, "Bearer a.b.c");
        Assert.Equal(HttpStatusCode.Unauthorized, forged.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _host.Post("/v1/shared/player/activity", new { }, await _host.SignIn())).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _host.Post("/v1/shared/scenarios", new { })).StatusCode);
    }

    [Fact]
    public async Task Wingdk_stub_routes_require_sign_in_and_answer_empty_objects()
    {
        using HttpClient anonymous = _host.Anonymous();
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await anonymous.GetAsync(ProgressionPaths.MicrosoftStoreAccessToken, TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await anonymous.PostAsJsonAsync(PlatformPaths.DistributionPlatformAchievements, new { }, TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await anonymous.PostAsJsonAsync(PlatformPaths.Tweakables, new { }, TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await anonymous.PostAsJsonAsync(SocialPaths.LeaveParty, new { }, TestContext.Current.CancellationToken)).StatusCode);

        JsonElement storeToken = await _host.GetJson(ProgressionPaths.MicrosoftStoreAccessToken);
        JsonElement achievements = await HostHarness.Json(await _host.Post(PlatformPaths.DistributionPlatformAchievements, new { }));
        JsonElement tweakables = await HostHarness.Json(await _host.Post(PlatformPaths.Tweakables, new { }));

        Assert.Equal(JsonValueKind.Object, storeToken.ValueKind);
        Assert.Empty(storeToken.EnumerateObject());
        Assert.Equal(JsonValueKind.Object, achievements.ValueKind);
        Assert.Empty(achievements.EnumerateObject());
        Assert.Equal(JsonValueKind.Object, tweakables.ValueKind);
        Assert.Empty(tweakables.EnumerateObject());
    }
}
