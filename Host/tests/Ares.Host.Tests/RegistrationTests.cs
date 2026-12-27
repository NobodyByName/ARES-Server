using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using Ares.Common.Logging;
using Ares.Host.Services;
using Ares.Host.Services.Accounts;
using Ares.Host.Services.Identity;
using Ares.Host.Services.Matchmaking;
using Ares.Host.Services.Players;
using Ares.Host.Services.Status;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Ares.Host.Tests;

public sealed class RegistrationTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private readonly ManualClock _clock = new();
    private readonly AccountDirectory _accounts;
    private readonly InviteDirectory _invites;

    public RegistrationTests()
    {
        _database.Store.Initialize();
        _accounts = new AccountDirectory(_database.Store, _clock);
        _invites = new InviteDirectory(_database.Store, _clock);
    }

    public void Dispose() => _database.Dispose();

    private static RegisterRequest ValidRequest(string name, string password = "correct horse", string? invite = null, int iterations = Srp.DefaultIterations)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(Srp.SaltBytes);
        byte[] verifier = Srp.Verifier(password, salt, iterations);
        return new RegisterRequest(name, Convert.ToBase64String(salt), Convert.ToBase64String(verifier), iterations, invite);
    }

    private RegistrationService NewService(RegistrationMode mode, RegistrationRateLimiter? limiter = null) =>
        new(mode, _accounts, _invites, limiter ?? new RegistrationRateLimiter(_clock), new JsonEventLog(TextWriter.Null));

    [Fact]
    public void Off_mode_rejects_registration()
    {
        RegistrationService service = NewService(RegistrationMode.Off);

        ServiceReply reply = service.Register(ValidRequest("Alice"), "198.51.100.1");

        Assert.Equal(403, reply.StatusCode);
        Assert.Null(_accounts.Find("Alice"));
    }

    [Fact]
    public void Open_mode_creates_an_account_from_srp_verifier_and_allows_sign_in()
    {
        RegistrationService service = NewService(RegistrationMode.Open);
        SignInService signIn = new(_accounts, new LauncherTokens(RandomNumberGenerator.GetBytes(32), "http://host.test/", _accounts, _clock),
            new JsonEventLog(TextWriter.Null), _clock);

        ServiceReply reply = service.Register(ValidRequest("Alice", "correct horse"), "198.51.100.2");

        Assert.Equal(200, reply.StatusCode);
        Assert.Equal("Alice", Assert.IsType<RegisterResponse>(reply.Body).Name);
        Assert.Equal(200, SrpClient.SignIn(signIn, "alice", "correct horse").Reply.StatusCode);
        Assert.Equal(401, SrpClient.SignIn(signIn, "alice", "wrong horse").Reply.StatusCode);
    }

    [Fact]
    public void Open_mode_validates_fields_and_rejects_duplicate_names()
    {
        RegistrationService service = NewService(RegistrationMode.Open);
        byte[] validSalt = RandomNumberGenerator.GetBytes(Srp.SaltBytes);
        byte[] validVerifier = Srp.Verifier("correct horse", validSalt, Srp.DefaultIterations);

        Assert.Equal(400, service.Register(new RegisterRequest("ab", Convert.ToBase64String(validSalt), Convert.ToBase64String(validVerifier), Srp.DefaultIterations), "198.51.100.3").StatusCode);
        Assert.Equal(400, service.Register(new RegisterRequest("Alice", "AA==", Convert.ToBase64String(validVerifier), Srp.DefaultIterations), "198.51.100.3").StatusCode);
        Assert.Equal(400, service.Register(new RegisterRequest("Alice", Convert.ToBase64String(validSalt), Convert.ToBase64String(new byte[Srp.ModulusBytes]), Srp.DefaultIterations), "198.51.100.3").StatusCode);
        Assert.Equal(400, service.Register(new RegisterRequest("Alice", Convert.ToBase64String(validSalt), Convert.ToBase64String(validVerifier), 1000), "198.51.100.3").StatusCode);
        Assert.Equal(400, service.Register(new RegisterRequest("Alice", Convert.ToBase64String(validSalt), Convert.ToBase64String(validVerifier), RegistrationService.MaximumIterations + 1), "198.51.100.3").StatusCode);
        Assert.Equal(409, service.Register(ValidRequest(TestDatabase.AccountName.ToUpperInvariant()), "198.51.100.3").StatusCode);
    }

    [Fact]
    public void Invite_mode_does_not_reveal_existing_names_without_a_valid_invite()
    {
        RegistrationService service = NewService(RegistrationMode.Invite);

        ServiceReply missing = service.Register(ValidRequest(TestDatabase.AccountName), "198.51.100.4");
        ServiceReply bogus = service.Register(ValidRequest(TestDatabase.AccountName, invite: "0000-0000-0000-0000"), "198.51.100.4");

        Assert.Equal(403, missing.StatusCode);
        Assert.Equal("invalid_invite", ErrorCode(missing));
        Assert.Equal(403, bogus.StatusCode);
        Assert.Equal("invalid_invite", ErrorCode(bogus));
    }

    [Fact]
    public void Invite_mode_checks_name_after_invite_without_consuming_it_and_consumes_once_on_success()
    {
        RegistrationService service = NewService(RegistrationMode.Invite);
        (_, string code) = _invites.Create();

        // Valid invite + taken name -> 409 name_taken, invite stays usable.
        ServiceReply taken = service.Register(ValidRequest(TestDatabase.AccountName, invite: code), "198.51.100.5");
        Assert.Equal(409, taken.StatusCode);
        Assert.Equal("name_taken", ErrorCode(taken));
        Assert.Single(_invites.List());

        // Same invite + free name -> 200, invite consumed.
        ServiceReply created = service.Register(ValidRequest("Alice", invite: code.ToLowerInvariant()), "198.51.100.5");
        Assert.Equal(200, created.StatusCode);
        Assert.Empty(_invites.List());

        // Reusing the same invite -> 403 invalid_invite (even for an existing name).
        ServiceReply reused = service.Register(ValidRequest("Alice", invite: code), "198.51.100.6");
        Assert.Equal(403, reused.StatusCode);
        Assert.Equal("invalid_invite", ErrorCode(reused));
    }

    [Fact]
    public async Task Invite_consumption_is_atomic_under_concurrency()
    {
        RegistrationService service = NewService(RegistrationMode.Invite, new RegistrationRateLimiter(_clock, maxRegistrations: 100));
        (_, string code) = _invites.Create();
        RegisterRequest first = ValidRequest("PlayerOne", invite: code);
        RegisterRequest second = ValidRequest("PlayerTwo", invite: code);

        ServiceReply[] replies = await Task.WhenAll(
            Task.Run(() => service.Register(first, "198.51.100.10"), TestContext.Current.CancellationToken),
            Task.Run(() => service.Register(second, "198.51.100.11"), TestContext.Current.CancellationToken));

        Assert.Single(replies, reply => reply.StatusCode == 200);
        Assert.Single(replies, reply => reply.StatusCode == 403 && ErrorCode(reply) == "invalid_invite");
        Assert.Empty(_invites.List());
    }

    [Fact]
    public void Invites_are_hashed_in_storage_and_can_be_revoked_by_id_or_code()
    {
        (string id, string code) = _invites.Create();
        string stored = _database.Native.GetCollection<BsonDocument>("invites").Find(FilterDefinition<BsonDocument>.Empty).ToList(TestContext.Current.CancellationToken).ToJson();
        Assert.DoesNotContain(code, stored, StringComparison.OrdinalIgnoreCase);

        Assert.True(_invites.Revoke(id));
        Assert.False(_invites.Revoke(id));
        Assert.Empty(_invites.List());

        (_, string other) = _invites.Create();
        Assert.True(_invites.Revoke(other));
        Assert.Empty(_invites.List());
    }

    [Fact]
    public void Rate_limiter_throttles_registrations_and_failed_invites_per_ip()
    {
        RegistrationRateLimiter limiter = new(_clock, maxRegistrations: 2, registrationWindow: TimeSpan.FromMinutes(10),
            maxInviteFailures: 2, inviteFailureWindow: TimeSpan.FromMinutes(5));
        RegistrationService open = NewService(RegistrationMode.Open, limiter);

        Assert.Equal(200, open.Register(ValidRequest("UserOne"), "203.0.113.1").StatusCode);
        Assert.Equal(200, open.Register(ValidRequest("UserTwo"), "203.0.113.1").StatusCode);
        Assert.Equal(429, open.Register(ValidRequest("UserThree"), "203.0.113.1").StatusCode);
        // Different IP is unaffected.
        Assert.Equal(200, open.Register(ValidRequest("UserThree"), "203.0.113.2").StatusCode);
        _clock.Advance(TimeSpan.FromMinutes(10));
        Assert.Equal(200, open.Register(ValidRequest("UserFour"), "203.0.113.1").StatusCode);

        RegistrationService invite = NewService(RegistrationMode.Invite, limiter);
        (_, string validCode) = _invites.Create();
        Assert.Equal(403, invite.Register(ValidRequest("UserFive", invite: "BAD-1"), "203.0.113.9").StatusCode);
        Assert.Equal(403, invite.Register(ValidRequest("UserFive", invite: "BAD-2"), "203.0.113.9").StatusCode);
        // Even a valid code is throttled once the IP hit the failed-invite limit.
        Assert.Equal(429, invite.Register(ValidRequest("UserFive", invite: validCode), "203.0.113.9").StatusCode);
        _clock.Advance(TimeSpan.FromMinutes(5));
        Assert.Equal(200, invite.Register(ValidRequest("UserFive", invite: validCode), "203.0.113.9").StatusCode);
    }

    [Fact]
    public void Console_invite_commands_create_list_and_revoke_codes()
    {
        using StringWriter output = new();
        using HostConsole console = new("plain", output);
        using PlayerRegistry players = new(_database.Store, _accounts, SyntheticHost.Catalog(Path.Combine(_database.Directory, "content")),
            new RaidScenarios([]), null, new JsonEventLog(TextWriter.Null), _clock);
        console.Attach(new HostServices(_accounts, players, null, Invites: _invites));

        console.ExecuteCommand("invite create", () => { });
        InviteSummary created = Assert.Single(_invites.List());
        console.ExecuteCommand("invite list", () => { });
        console.ExecuteCommand($"invite revoke {created.Id}", () => { });
        console.ExecuteCommand("invite revoke missing", () => { });

        string text = output.ToString();
        Assert.Contains($"Invite {created.Id} created:", text, StringComparison.Ordinal);
        Assert.Contains("(one-time use)", text, StringComparison.Ordinal);
        Assert.Contains("1 unused invite(s).", text, StringComparison.Ordinal);
        Assert.Contains($"Invite {created.Id} revoked.", text, StringComparison.Ordinal);
        Assert.Contains("No unused invite missing.", text, StringComparison.Ordinal);
        Assert.Empty(_invites.List());
    }

    private static string ErrorCode(ServiceReply reply) =>
        JsonSerializer.SerializeToElement(reply.Body).GetProperty("error").GetString()!;

    private sealed class ManualClock : TimeProvider
    {
        private DateTimeOffset _now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => _now;

        public void Advance(TimeSpan delta) => _now += delta;
    }
}

public sealed class RegistrationEndpointTests
{
    [Theory]
    [InlineData(RegistrationMode.Off, "off")]
    [InlineData(RegistrationMode.Invite, "invite")]
    [InlineData(RegistrationMode.Open, "open")]
    public async Task Status_endpoint_reports_registration_mode(RegistrationMode mode, string expected)
    {
        await using HostHarness host = HostHarness.SyntheticWith(mode);
        await host.InitializeAsync();
        using HttpClient client = host.Anonymous();

        JsonElement status = await HostHarness.Json(await client.GetAsync(PublicStatus.Path, TestContext.Current.CancellationToken));

        Assert.Equal(expected, status.GetProperty("registration").GetString());
    }

    [Fact]
    public async Task Http_register_endpoint_works_end_to_end_in_invite_mode()
    {
        await using HostHarness host = HostHarness.SyntheticWith(RegistrationMode.Invite);
        await host.InitializeAsync();
        using HttpClient client = host.Anonymous();
        (_, string code) = host.Invites.Create();

        byte[] salt = RandomNumberGenerator.GetBytes(Srp.SaltBytes);
        byte[] verifier = Srp.Verifier("correct horse", salt, Srp.DefaultIterations);
        HttpResponseMessage response = await client.PostAsJsonAsync(RegistrationService.Path,
            new { name = "NewRaider", salt = Convert.ToBase64String(salt), verifier = Convert.ToBase64String(verifier), iterations = Srp.DefaultIterations, invite = code },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        (string bearer, _) = await host.LauncherSignIn("NewRaider", "correct horse");
        Assert.NotEmpty(bearer);
    }
}
