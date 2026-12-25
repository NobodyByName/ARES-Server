using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Ares.Common.CommandLine;
using Ares.Common.Logging;
using Ares.Common.Testing;
using Ares.Host.Services;
using Ares.Host.Services.Accounts;
using Ares.Host.Services.Content;
using Ares.Host.Services.Identity;
using Ares.Structs.Backend.Identity;
using Ares.Structs.Backend.Profiles;

namespace Ares.Host.Tests;

public sealed class XboxAuthVerifierTests : IDisposable
{
    private const string ProductId = "9NBLGGH4TEST";

    private static readonly XboxAuthOptions s_options = new(
        Enabled: true,
        RelyingParty: "http://auth.example.test",
        ProductId: ProductId,
        TenantId: "00000000-0000-0000-0000-000000000001",
        ClientId: "00000000-0000-0000-0000-000000000002",
        ClientSecret: "test-secret-value");

    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-host-xbox-" + Guid.NewGuid().ToString("N"));
    private readonly FixedClock _clock = new();

    public XboxAuthVerifierTests()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(Path.Combine(_directory, "archive-keys.txt"), ArchiveKeysTests.DummyFile);
        ShippedContent.CopyTo(Path.Combine(_directory, "content"));
    }

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    [Fact]
    public async Task Valid_b2b_token_and_active_entitlement_succeeds()
    {
        StubHttpMessageHandler handler = new(request =>
        {
            if (request.RequestUri!.Host == "login.microsoftonline.com")
            {
                return JsonResponse(HttpStatusCode.OK, """{"access_token":"b2b-access-token","expires_in":3600}""");
            }

            Assert.Equal("Bearer", request.Headers.Authorization?.Scheme);
            Assert.Equal("b2b-access-token", request.Headers.Authorization?.Parameter);
            return JsonResponse(HttpStatusCode.OK, $$"""
                {
                  "items": [
                    {
                      "productId": "{{ProductId}}",
                      "status": "Active",
                      "beneficiary": { "identityValue": "store-user-123" }
                    }
                  ]
                }
                """);
        });

        using XboxAuthVerifier verifier = new(s_options, handler, _clock);
        XboxVerificationResult result = await verifier.VerifyAsync("xsts-token-sample", "collections-id-sample", TestContext.Current.CancellationToken);

        Assert.True(result.Verified);
        Assert.Null(result.Error);
        Assert.Equal(ProductId, result.ProductId);
        Assert.Equal("store-user-123", result.ExternalUserId);
    }

    [Fact]
    public async Task Expired_or_rejected_token_is_rejected()
    {
        StubHttpMessageHandler rejectedHandler = new(_ => JsonResponse(HttpStatusCode.Unauthorized, """{"error":"invalid_client"}"""));
        using (XboxAuthVerifier verifier = new(s_options, rejectedHandler, _clock))
        {
            XboxVerificationResult rejected = await verifier.VerifyAsync("xsts", "cid", TestContext.Current.CancellationToken);
            Assert.False(rejected.Verified);
            Assert.Equal("xbox_token_rejected", rejected.Error);
        }

        StubHttpMessageHandler expiredHandler = new(_ => JsonResponse(HttpStatusCode.OK, """{"access_token":"b2b","expires_in":0}"""));
        using (XboxAuthVerifier verifier = new(s_options, expiredHandler, _clock))
        {
            XboxVerificationResult expired = await verifier.VerifyAsync("xsts", "cid", TestContext.Current.CancellationToken);
            Assert.False(expired.Verified);
            Assert.Equal("xbox_b2b_token_expired", expired.Error);
        }
    }

    [Fact]
    public async Task Missing_entitlement_for_configured_product_is_rejected()
    {
        StubHttpMessageHandler handler = new(request =>
            request.RequestUri!.Host == "login.microsoftonline.com"
                ? JsonResponse(HttpStatusCode.OK, """{"access_token":"b2b-access-token","expires_in":3600}""")
                : JsonResponse(HttpStatusCode.OK, """
                    {
                      "items": [
                        { "productId": "OTHERPRODUCT", "status": "Active" }
                      ]
                    }
                    """));

        using XboxAuthVerifier verifier = new(s_options, handler, _clock);
        XboxVerificationResult result = await verifier.VerifyAsync("xsts", "cid", TestContext.Current.CancellationToken);

        Assert.False(result.Verified);
        Assert.Equal("xbox_entitlement_missing", result.Error);
    }

    [Fact]
    public async Task Network_and_http_errors_fail_closed()
    {
        StubHttpMessageHandler networkHandler = new(_ => throw new HttpRequestException("connection refused"));
        using (XboxAuthVerifier verifier = new(s_options, networkHandler, _clock))
        {
            XboxVerificationResult result = await verifier.VerifyAsync("xsts", "cid", TestContext.Current.CancellationToken);
            Assert.False(result.Verified);
            Assert.Equal("xbox_b2b_token_failed", result.Error);
        }

        StubHttpMessageHandler storeErrorHandler = new(request =>
            request.RequestUri!.Host == "login.microsoftonline.com"
                ? JsonResponse(HttpStatusCode.OK, """{"access_token":"b2b","expires_in":3600}""")
                : new HttpResponseMessage(HttpStatusCode.InternalServerError));
        using (XboxAuthVerifier verifier = new(s_options, storeErrorHandler, _clock))
        {
            XboxVerificationResult result = await verifier.VerifyAsync("xsts", "cid", TestContext.Current.CancellationToken);
            Assert.False(result.Verified);
            Assert.Equal("xbox_store_error", result.Error);
        }
    }

    [Fact]
    public void Startup_validation_fails_closed_when_xbox_auth_enabled_with_incomplete_settings()
    {
        string configPath = Path.Combine(_directory, HostConfigurationFile.DefaultName);
        File.WriteAllText(configPath, """
            mongodb-uri = mongodb://127.0.0.1:27017/?directConnection=true
            xbox-auth-enabled = true
            xbox-relying-party = http://auth.example.test
            xbox-product-id = 9NBLGGH4TEST
            """);

        CommandLineException missing = Assert.Throws<CommandLineException>(() =>
            HostConfiguration.Parse([], ArchiveKeysTests.DummySha256, _directory));
        Assert.Contains("xbox-auth-enabled = true requires", missing.Message, StringComparison.Ordinal);

        File.WriteAllText(configPath, """
            mongodb-uri = mongodb://127.0.0.1:27017/?directConnection=true
            xbox-auth-enabled = true
            xbox-relying-party = http://auth.example.test
            xbox-product-id = 9NBLGGH4TEST
            xbox-tenant-id = tenant-1
            xbox-client-id = client-1
            xbox-client-secret-file = missing-secret.txt
            """);

        CommandLineException missingFile = Assert.Throws<CommandLineException>(() =>
            HostConfiguration.Parse([], ArchiveKeysTests.DummySha256, _directory));
        Assert.Contains("xbox-client-secret-file", missingFile.Message, StringComparison.Ordinal);

        File.WriteAllText(Path.Combine(_directory, "empty-secret.txt"), "   ");
        File.WriteAllText(configPath, """
            mongodb-uri = mongodb://127.0.0.1:27017/?directConnection=true
            xbox-auth-enabled = true
            xbox-relying-party = http://auth.example.test
            xbox-product-id = 9NBLGGH4TEST
            xbox-tenant-id = tenant-1
            xbox-client-id = client-1
            xbox-client-secret-file = empty-secret.txt
            """);

        CommandLineException emptySecret = Assert.Throws<CommandLineException>(() =>
            HostConfiguration.Parse([], ArchiveKeysTests.DummySha256, _directory));
        Assert.Contains("must not be empty", emptySecret.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Legacy_account_record_without_external_fields_deserializes_and_defaults_to_steam()
    {
        const string LegacyJson = """
            {
              "name": "Alice",
              "nameKey": "alice",
              "embarkUserId": 1000000000000000001,
              "createdAt": 1700000000,
              "banned": false,
              "srp": {
                "salt": "c2FsdA==",
                "verifier": "dmVyaWZpZXI=",
                "iterations": 10000
              }
            }
            """;

        AccountRecord? legacy = JsonSerializer.Deserialize<AccountRecord>(LegacyJson, AccountDirectory.SerializationOptions);
        Assert.NotNull(legacy);
        AccountRecord validated = AccountDirectory.Validate(legacy);
        Assert.Null(validated.ExternalProvider);
        Assert.Null(validated.ExternalUserId);

        Account legacyAccount = new(1000000000000000002, validated);
        EmbarkProfile legacyProfile = new ProfileFactory(() => legacyAccount, _clock).Create();
        Assert.Equal(PlayerDefaults.ThirdPartyUserId, legacyProfile.ThirdPartyUserId);

        Account xboxAccount = new(1000000000000000002, validated with
        {
            ExternalProvider = ExternalProviders.Xbox,
            ExternalUserId = "xuid-999",
        });
        EmbarkProfile xboxProfile = new ProfileFactory(() => xboxAccount, _clock).Create();
        Assert.Equal("xuid-999", xboxProfile.ThirdPartyUserId);
    }

    [Fact]
    public void Sign_in_gates_launch_key_on_xbox_verification_when_configured()
    {
        using TestDatabase database = new();
        AccountDirectory accounts = new(database.Store, _clock);
        Assert.Equal(AccountCreateResult.Created, accounts.Create("XboxPlayer", "correct horse"));
        LauncherTokens tokens = new(RandomNumberGenerator.GetBytes(32), "http://host.test/", accounts, _clock);
        SignInService rejectedSignIn = new(accounts, tokens, new JsonEventLog(TextWriter.Null), _clock,
            new StubXboxVerifier(XboxVerificationResult.Fail("xbox_entitlement_missing")));

        ServiceReply rejected = SrpClient.SignIn(rejectedSignIn, "XboxPlayer", "correct horse").Reply;
        Assert.Equal(403, rejected.StatusCode);

        SignInService verifiedSignIn = new(accounts, tokens, new JsonEventLog(TextWriter.Null), _clock,
            new StubXboxVerifier(XboxVerificationResult.Ok(ProductId, "store-user-42")));

        ServiceReply ok = SrpClient.SignIn(verifiedSignIn, "XboxPlayer", "correct horse").Reply;
        SignInFinishResponse finished = Assert.IsType<SignInFinishResponse>(ok.Body);
        Assert.Equal(200, ok.StatusCode);
        Assert.NotNull(finished.LaunchKey);

        Account updated = accounts.Find("XboxPlayer")!;
        Assert.Equal(ExternalProviders.Xbox, updated.Record.ExternalProvider);
        Assert.Equal("store-user-42", updated.Record.ExternalUserId);
    }

    private static HttpResponseMessage JsonResponse(HttpStatusCode statusCode, string json) =>
        new(statusCode)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }

    private sealed class StubXboxVerifier(XboxVerificationResult result) : IXboxAuthVerifier
    {
        public Task<XboxVerificationResult> VerifyAsync(string? xstsToken, string? collectionsId, CancellationToken cancellationToken = default) =>
            Task.FromResult(result);
    }

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 24, 12, 0, 0, TimeSpan.Zero);
    }
}
