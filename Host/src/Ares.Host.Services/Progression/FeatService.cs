using Ares.Host.Services.Persistence;

namespace Ares.Host.Services.Progression;

/// <summary>
/// Persistent backend skeleton for player feats. The client reply format for feat definitions and progress is not
/// decoded yet, so no backend route serves these records yet.
/// </summary>
public sealed class FeatService(HostDatabase database, TimeProvider time)
{
    /// <summary>The feat progress entries of <paramref name="userId"/>, ordered by feat id.</summary>
    public IReadOnlyList<FeatProgressRecord> Feats(long userId) => database.FeatsOf(userId);

    /// <summary>Advances progress on <paramref name="featId"/> for <paramref name="userId"/>, capping at <paramref name="target"/>.</summary>
    public FeatProgressRecord Advance(long userId, string featId, int delta, int target)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(featId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(delta);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(target);
        return database.AdvanceFeat(userId, featId, delta, target, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Marks a completed, unclaimed feat as claimed.</summary>
    /// <returns>True when the feat changed.</returns>
    public bool Claim(long userId, string featId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(featId);
        return database.MarkFeatClaimed(userId, featId, time.GetUtcNow().ToUnixTimeSeconds());
    }
}
