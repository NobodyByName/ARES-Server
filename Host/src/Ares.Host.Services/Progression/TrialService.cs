using Ares.Host.Services.Persistence;

namespace Ares.Host.Services.Progression;

/// <summary>
/// Persistent backend skeleton for player trials. The client reply format for trial standings and rewards is not
/// decoded yet, so no backend route serves these records yet.
/// </summary>
public sealed class TrialService(HostDatabase database, TimeProvider time)
{
    /// <summary>The trial score entries of <paramref name="userId"/>, optionally filtered to <paramref name="seasonId"/>.</summary>
    public IReadOnlyList<TrialEntryRecord> Entries(long userId, string? seasonId = null) => database.TrialsOf(userId, seasonId);

    /// <summary>Records a trial score for <paramref name="userId"/> when it beats the existing best score.</summary>
    /// <returns>True when the entry was inserted or improved.</returns>
    public bool RecordScore(long userId, string seasonId, string trialId, long score, int rank)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(seasonId);
        ArgumentException.ThrowIfNullOrWhiteSpace(trialId);
        ArgumentOutOfRangeException.ThrowIfNegative(score);
        ArgumentOutOfRangeException.ThrowIfNegative(rank);
        return database.RecordTrialScore(userId, seasonId, trialId, score, rank, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Marks an unclaimed trial entry as claimed.</summary>
    /// <returns>True when the entry changed.</returns>
    public bool Claim(long userId, string seasonId, string trialId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(seasonId);
        ArgumentException.ThrowIfNullOrWhiteSpace(trialId);
        return database.MarkTrialClaimed(userId, seasonId, trialId, time.GetUtcNow().ToUnixTimeSeconds());
    }
}
