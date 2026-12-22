using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Ares.Common.Control;
using Ares.Common.Logging;
using Ares.Host.Services.Accounts;
using Ares.Host.Services.Matchmaking;
using Ares.Host.Services.Players;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;

namespace Ares.Host.Tests;

public sealed class HostAdminApiTests : IAsyncLifetime
{
    private const string Token = "host-admin-token-host-admin-token-0123";
    private const string Ticket = "0b7f6c3e-9d0a-4c1b-8e2f-3a4b5c6d7e8f";
    private const string Password = "secret-password-1";

    private readonly TestDatabase _database = new();
    private readonly StringWriter _output = new();
    private readonly FakeRaidStarter _starter = new(new FakeRaidServer());
    private readonly HostConsole _console;
    private readonly AccountDirectory _accounts;
    private readonly PlayerRegistry _players;
    private readonly RaidFleet _raids;
    private readonly WebApplication _app;
    private bool _stopped;

    public HostAdminApiTests()
    {
        // JSON console output: the events the Host log file receives.
        _console = new HostConsole("json", _output);
        _accounts = new AccountDirectory(_database.Store, TimeProvider.System);
        _players = new PlayerRegistry(_database.Store, _accounts, SyntheticHost.Catalog(Path.Combine(_database.Directory, "content")), new RaidScenarios([]), null,
            new JsonEventLog(TextWriter.Null), TimeProvider.System);
        _raids = new RaidFleet(_starter, 1, 1, TimeProvider.System);
        _console.Attach(new HostServices(_accounts, _players, _raids));
        _app = HostAdminApi.Build(new HostAdminApi(_console, () => _stopped = true, _console.Log), Token, 1, builder => builder.WebHost.UseTestServer());
    }

    public async ValueTask InitializeAsync()
    {
        await _starter.StartAsync(TestContext.Current.CancellationToken);
        await _app.StartAsync(TestContext.Current.CancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await _app.DisposeAsync();
        _raids.Dispose();
        _players.Dispose();
        _console.Dispose();
        await _starter.DisposeAsync();
        await _output.DisposeAsync();
        _database.Dispose();
    }

    [Fact]
    public async Task Calls_without_the_operator_token_are_refused_and_run_nothing()
    {
        using HttpClient client = _app.GetTestClient();
        AdminCommand create = new("account", ["create", "intruder", Password]);
        using StringContent first = Body(create);
        using HttpResponseMessage anonymous = await client.PostAsync(AdminApi.CommandPath, first, TestContext.Current.CancellationToken);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token + "x");
        using StringContent second = Body(create);
        using HttpResponseMessage wrong = await client.PostAsync(AdminApi.CommandPath, second, TestContext.Current.CancellationToken);

        Assert.Equal((HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized), (anonymous.StatusCode, wrong.StatusCode));
        Assert.Equal(AdminApi.AuthenticationRequired, (await ReadAsync(wrong)).Error);
        Assert.DoesNotContain(_accounts.List(), account => account.Name == "intruder");
    }

    [Fact]
    public async Task Account_create_runs_the_console_command_and_the_log_masks_the_password()
    {
        (HttpStatusCode created, AdminReply createdReply) = await SendAsync(new AdminCommand("account", ["create", "bot01", Password]));
        (HttpStatusCode listed, AdminReply listedReply) = await SendAsync(new AdminCommand("account list", []));

        Assert.Equal((HttpStatusCode.OK, null), (created, createdReply.Error));
        Assert.Equal(["Account bot01 created."], createdReply.Lines);
        Assert.Contains(_accounts.List(), account => account.Name == "bot01");
        Assert.Equal(HttpStatusCode.OK, listed);
        Assert.Contains(listedReply.Lines, line => line.StartsWith("bot01  id ", StringComparison.Ordinal));
        string log = _output.ToString();
        Assert.Contains("\"host_admin\":\"account create bot01 ********\"", log, StringComparison.Ordinal);
        Assert.Contains("\"result\":\"Account bot01 created.\"", log, StringComparison.Ordinal);
        Assert.DoesNotContain(Password, log, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Raid_commands_are_forwarded_and_answer_with_the_raid_reply()
    {
        Assert.NotNull(await _raids.ReserveAsync(new AllocationRequest(Ticket, "TheDam", [42]), TestContext.Current.CancellationToken));
        string matchId = Assert.Single(_raids.Running()).MatchId!;

        (HttpStatusCode listed, AdminReply list) = await SendAsync(new AdminCommand("raid", ["list"]));
        (HttpStatusCode forwarded, AdminReply teleport) = await SendAsync(new AdminCommand("raid", [matchId[..8], "teleport", "42", "1", "2", "3"]));
        (HttpStatusCode missing, AdminReply notFound) = await SendAsync(new AdminCommand("raid", [matchId.StartsWith('f') ? "0" : "f", "players"]));

        Assert.Equal(HttpStatusCode.OK, listed);
        Assert.StartsWith(matchId, Assert.Single(list.Lines), StringComparison.Ordinal);
        Assert.Equal((HttpStatusCode.OK, null), (forwarded, teleport.Error));
        Assert.Equal(["teleport 42 1 2 3"], teleport.Lines);
        Assert.Equal((HttpStatusCode.NotFound, AdminApi.RaidNotFound), (missing, notFound.Error));
        Assert.Contains($"\"admin_command\":\"{matchId[..8]} teleport 42 1 2 3\"", _output.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Unknown_and_malformed_commands_are_refused_and_built_in_commands_reply()
    {
        (HttpStatusCode unknown, AdminReply unknownReply) = await SendAsync(new AdminCommand("frobnicate", []));
        (HttpStatusCode control, AdminReply _) = await SendAsync(new AdminCommand("account\nlist", []));
        (HttpStatusCode help, AdminReply helpReply) = await SendAsync(new AdminCommand("help", []));
        (HttpStatusCode stop, AdminReply stopReply) = await SendAsync(new AdminCommand("stop", []));

        Assert.Equal((HttpStatusCode.BadRequest, AdminApi.InvalidCommand), (unknown, unknownReply.Error));
        Assert.Equal(["Unknown command. Type help for commands."], unknownReply.Lines);
        Assert.Equal(HttpStatusCode.BadRequest, control);
        Assert.Equal(HttpStatusCode.OK, help);
        Assert.Contains(helpReply.Lines, line => line.StartsWith("account create <name> <password>", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.OK, stop);
        Assert.Equal(["Stopping ARES-Host..."], stopReply.Lines);
        Assert.True(_stopped);
    }

    private async Task<(HttpStatusCode Status, AdminReply Reply)> SendAsync(AdminCommand command)
    {
        using HttpClient client = _app.GetTestClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);
        using StringContent body = Body(command);
        using HttpResponseMessage response = await client.PostAsync(AdminApi.CommandPath, body, TestContext.Current.CancellationToken);
        return (response.StatusCode, await ReadAsync(response));
    }

    // A JSON body with its length, which the API requires.
    private static StringContent Body(AdminCommand command) =>
        new(JsonSerializer.Serialize(command, AllocationApi.JsonOptions), Encoding.UTF8, "application/json");

    private static async Task<AdminReply> ReadAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<AdminReply>(AllocationApi.JsonOptions, TestContext.Current.CancellationToken))!;
}
