using Ares.Host.Services.Persistence;

namespace Ares.Host.Services.Progression;

/// <summary>
/// Persistent backend skeleton for player codex unlocks. The client entry shape of
/// <c>GET /v1/pioneer/codex/entries/list</c> is not decoded yet, so the route keeps returning an empty entry list.
/// </summary>
public sealed class CodexService(HostDatabase database, TimeProvider time)
{
    /// <summary>The codex entries unlocked by <paramref name="userId"/>, oldest unlock first.</summary>
    public IReadOnlyList<CodexEntryRecord> Entries(long userId) => database.CodexOf(userId);

    /// <summary>Unlocks <paramref name="entryId"/> for <paramref name="userId"/> when it is not yet unlocked.</summary>
    /// <returns>True when the entry was newly unlocked; false when it already was.</returns>
    public bool Unlock(long userId, string entryId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entryId);
        return database.UnlockCodexEntry(userId, entryId, time.GetUtcNow().ToUnixTimeSeconds());
    }
}
