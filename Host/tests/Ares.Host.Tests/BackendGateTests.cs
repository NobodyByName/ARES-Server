using Ares.Host.Services;
using Ares.Structs.Backend;

namespace Ares.Host.Tests;

/// <summary>Focused unit tests for <see cref="BackendGate"/>, <see cref="ServiceReply"/>, and <see cref="RawReply"/>.</summary>
public sealed class BackendGateTests
{
    [Fact]
    public async Task EnterAsync_serializes_concurrent_callers()
    {
        CancellationToken ct = TestContext.Current.CancellationToken;
        using BackendGate gate = new();
        int inside = 0;
        int maxInside = 0;
        TaskCompletionSource firstEntered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource releaseFirst = new(TaskCreationOptions.RunContinuationsAsynchronously);

        Task first = Task.Run(async () =>
        {
            using BackendGate.Releaser releaser = await gate.EnterAsync(ct);
            int current = Interlocked.Increment(ref inside);
            maxInside = Math.Max(maxInside, current);
            firstEntered.SetResult();
            await releaseFirst.Task;
            Interlocked.Decrement(ref inside);
        }, ct);

        await firstEntered.Task;

        Task second = Task.Run(async () =>
        {
            using BackendGate.Releaser releaser = await gate.EnterAsync(ct);
            int current = Interlocked.Increment(ref inside);
            maxInside = Math.Max(maxInside, current);
            Interlocked.Decrement(ref inside);
        }, ct);

        await Task.Delay(50, ct);
        Assert.False(second.IsCompleted);

        releaseFirst.SetResult();
        await Task.WhenAll(first, second);

        Assert.Equal(1, maxInside);
        Assert.Equal(0, inside);
    }

    [Fact]
    public async Task EnterAsync_can_be_canceled_without_corrupting_gate()
    {
        CancellationToken ct = TestContext.Current.CancellationToken;
        using BackendGate gate = new();
        using (BackendGate.Releaser held = await gate.EnterAsync(ct))
        {
            using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromMilliseconds(30));
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => gate.EnterAsync(cts.Token));
        }

        // Gate must still be acquirable after a canceled waiter.
        using BackendGate.Releaser next = await gate.EnterAsync(ct);
    }

    [Fact]
    public void ServiceReply_and_RawReply_construct_expected_values()
    {
        object payload = new { ok = true };
        ServiceReply ok = ServiceReply.Ok(payload);
        Assert.Equal(200, ok.StatusCode);
        Assert.Same(payload, ok.Body);

        ServiceReply error = ServiceReply.Error(409, "conflict");
        Assert.Equal(409, error.StatusCode);
        ErrorResponse body = Assert.IsType<ErrorResponse>(error.Body);
        Assert.Equal("conflict", body.Error);

        byte[] bytes = [1, 2, 3];
        RawReply raw = new("application/octet-stream", bytes);
        Assert.Equal("application/octet-stream", raw.ContentType);
        Assert.Same(bytes, raw.Payload);
    }
}
