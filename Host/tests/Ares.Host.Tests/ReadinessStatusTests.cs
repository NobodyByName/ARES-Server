using System.Text.Json;
using Ares.Host.Services.Accounts;
using Ares.Host.Services.Status;

namespace Ares.Host.Tests;

public sealed class ReadinessStatusTests
{
    [Fact]
    public void Evaluate_reports_ready_when_mongo_is_available()
    {
        ReadinessStatus status = ReadinessStatus.Evaluate(
            mongoPing: () => true,
            matchmakingEnabled: true,
            registration: RegistrationMode.Invite);

        string json = JsonSerializer.Serialize(status);

        Assert.Equal("/ares/v1/ready", ReadinessStatus.Path);
        Assert.Equal("ready", status.Status);
        Assert.True(status.Ready);
        Assert.True(status.MongoReachable);
        Assert.True(status.Config.MatchmakingEnabled);
        Assert.Equal("invite", status.Config.Registration);
        Assert.DoesNotContain("game_data_loaded", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Evaluate_reports_not_ready_when_mongo_ping_fails()
    {
        ReadinessStatus mongoDown = ReadinessStatus.Evaluate(
            mongoPing: () => false,
            matchmakingEnabled: false,
            registration: RegistrationMode.Off);

        Assert.Equal("not_ready", mongoDown.Status);
        Assert.False(mongoDown.Ready);
        Assert.False(mongoDown.MongoReachable);
    }

    [Fact]
    public void Evaluate_swallows_ping_exceptions_and_serializes_without_sensitive_fields()
    {
        ReadinessStatus status = ReadinessStatus.Evaluate(
            mongoPing: () => throw new InvalidOperationException("mongodb://admin:super-secret-token@host"),
            matchmakingEnabled: false,
            registration: RegistrationMode.Off);

        string json = JsonSerializer.Serialize(status);

        Assert.Equal("not_ready", status.Status);
        Assert.False(status.Ready);
        Assert.False(status.MongoReachable);
        Assert.DoesNotContain("super-secret-token", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("mongodb://", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("token", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("game_data_loaded", json, StringComparison.Ordinal);
        Assert.Contains("\"mongo_reachable\":false", json, StringComparison.Ordinal);
    }

    [Fact]
    public async Task EvaluateAsync_reports_ready_when_mongo_ping_succeeds()
    {
        ReadinessStatus status = await ReadinessStatus.EvaluateAsync(
            mongoPing: _ => Task.FromResult(true),
            matchmakingEnabled: true,
            registration: RegistrationMode.Open,
            cancellationToken: TestContext.Current.CancellationToken,
            timeout: TimeSpan.FromSeconds(1));

        Assert.Equal("ready", status.Status);
        Assert.True(status.Ready);
        Assert.True(status.MongoReachable);
        Assert.True(status.Config.MatchmakingEnabled);
        Assert.Equal("open", status.Config.Registration);
    }

    [Fact]
    public async Task EvaluateAsync_times_out_and_reports_not_ready_when_mongo_ping_hangs()
    {
        ReadinessStatus status = await ReadinessStatus.EvaluateAsync(
            mongoPing: async ct =>
            {
                await Task.Delay(TimeSpan.FromSeconds(5), ct).ConfigureAwait(false);
                return true;
            },
            matchmakingEnabled: false,
            registration: RegistrationMode.Off,
            cancellationToken: TestContext.Current.CancellationToken,
            timeout: TimeSpan.FromMilliseconds(50));

        Assert.Equal("not_ready", status.Status);
        Assert.False(status.Ready);
        Assert.False(status.MongoReachable);
    }

    [Fact]
    public async Task EvaluateAsync_swallows_ping_exceptions_and_omits_sensitive_fields()
    {
        ReadinessStatus status = await ReadinessStatus.EvaluateAsync(
            mongoPing: _ => Task.FromException<bool>(new InvalidOperationException("mongodb://admin:super-secret-token@host")),
            matchmakingEnabled: false,
            registration: RegistrationMode.Off,
            cancellationToken: TestContext.Current.CancellationToken,
            timeout: TimeSpan.FromSeconds(1));

        string json = JsonSerializer.Serialize(status);

        Assert.Equal("not_ready", status.Status);
        Assert.False(status.Ready);
        Assert.False(status.MongoReachable);
        Assert.DoesNotContain("super-secret-token", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("mongodb://", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("token", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("game_data_loaded", json, StringComparison.Ordinal);
        Assert.Contains("\"mongo_reachable\":false", json, StringComparison.Ordinal);
    }
}
