using Ares.Host.Services.Persistence;

namespace Ares.Host.Services.Progression;

/// <summary>
/// Persistent backend skeleton for player expeditions. The client reply formats of
/// <c>GET /v1/pioneer/expeditions</c> and <c>GET /v1/pioneer/expeditions/catch-up</c> are not decoded yet,
/// so those routes keep returning empty objects.
/// </summary>
public sealed class ExpeditionService(HostDatabase database, TimeProvider time)
{
    /// <summary>The expedition entries of <paramref name="userId"/>, oldest start first.</summary>
    public IReadOnlyList<ExpeditionProgressRecord> Expeditions(long userId) => database.ExpeditionsOf(userId);

    /// <summary>Starts an expedition for <paramref name="userId"/> when it has not been started yet.</summary>
    /// <returns>True when the expedition was newly started; false when it already existed.</returns>
    public bool Start(long userId, string expeditionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expeditionId);
        return database.StartExpedition(userId, expeditionId, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Moves an active expedition forward to <paramref name="stage"/>.</summary>
    /// <returns>True when the stage increased.</returns>
    public bool AdvanceStage(long userId, string expeditionId, int stage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expeditionId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stage);
        return database.SetExpeditionStage(userId, expeditionId, stage);
    }

    /// <summary>Marks an active expedition as departed.</summary>
    /// <returns>True when the expedition changed.</returns>
    public bool Depart(long userId, string expeditionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expeditionId);
        return database.DepartExpedition(userId, expeditionId, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Marks an incomplete expedition as completed.</summary>
    /// <returns>True when the expedition changed.</returns>
    public bool Complete(long userId, string expeditionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expeditionId);
        return database.CompleteExpedition(userId, expeditionId, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Marks a completed, unclaimed expedition as claimed.</summary>
    /// <returns>True when the expedition changed.</returns>
    public bool Claim(long userId, string expeditionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expeditionId);
        return database.MarkExpeditionClaimed(userId, expeditionId, time.GetUtcNow().ToUnixTimeSeconds());
    }
}
