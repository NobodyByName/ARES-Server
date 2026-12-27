using Ares.Host.Services.Persistence;

namespace Ares.Host.Services.Progression;

/// <summary>
/// Persistent backend skeleton for store entitlements and reward pass progression. The client wire
/// formats of <c>POST /v1/pioneer/store/reconcile</c>, <c>GET /v1/pioneer/battlepass/list-battlepasses</c>,
/// <c>POST /v1/pioneer/battlepass/reconcile</c> and <c>POST /v1/pioneer/battlepass/autoclaim</c> are not
/// decoded yet, so those routes keep returning their existing empty replies.
/// </summary>
public sealed class StorePassService(HostDatabase database, TimeProvider time)
{
    public const string RaiderTokensCurrency = "DA_Item_Currency_Hard";
    public const string BattlePassPointsCurrency = "DA_Item_Currency_BattlePassPoints";
    public const string BaseRewardPassPointsCurrency = "DA_Item_Currency_BaseRewardPassPoints";
    public const string LegacyRewardPassPointsCurrency = "DA_Item_Currency_LegacyRewardPassPoints";
    public const string FrozenTrailRewardPassPointsCurrency = "DA_Item_Currency_FrozenTrailRewardPassPoints";
    public const string MilestonePointsCurrency = "DA_Item_Currency_MilestonePoints";

    /// <summary>Reward pass currency asset IDs tracked in the content map.</summary>
    public static IReadOnlyList<string> RewardPassCurrencyIds { get; } =
    [
        BattlePassPointsCurrency,
        BaseRewardPassPointsCurrency,
        LegacyRewardPassPointsCurrency,
        FrozenTrailRewardPassPointsCurrency,
        MilestonePointsCurrency,
    ];

    /// <summary>All store and reward pass currency asset IDs tracked in the content map.</summary>
    public static IReadOnlyList<string> KnownCurrencyIds { get; } =
    [
        RaiderTokensCurrency,
        BattlePassPointsCurrency,
        BaseRewardPassPointsCurrency,
        LegacyRewardPassPointsCurrency,
        FrozenTrailRewardPassPointsCurrency,
        MilestonePointsCurrency,
    ];

    /// <summary>The store entitlements granted to <paramref name="userId"/>, oldest grant first.</summary>
    public IReadOnlyList<StoreEntitlementRecord> Entitlements(long userId) => database.StoreEntitlementsOf(userId);

    /// <summary>Grants <paramref name="productId"/> to <paramref name="userId"/> when not yet owned.</summary>
    /// <returns>True when newly granted; false when already owned.</returns>
    public bool GrantProduct(long userId, string productId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productId);
        return database.GrantStoreProduct(userId, productId, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>The reward passes of <paramref name="userId"/>, oldest update first.</summary>
    public IReadOnlyList<RewardPassRecord> Passes(long userId) => database.RewardPassesOf(userId);

    /// <summary>Adds <paramref name="amount"/> points to <paramref name="currencyId"/> on <paramref name="passId"/>.</summary>
    /// <returns>The updated balance for <paramref name="currencyId"/>.</returns>
    public long AwardPoints(long userId, string passId, string currencyId, long amount)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passId);
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        return database.AddRewardPassPoints(userId, passId, currencyId, amount, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Marks <paramref name="rewardId"/> as claimed on <paramref name="passId"/> once.</summary>
    /// <returns>True when newly claimed; false when already claimed.</returns>
    public bool ClaimReward(long userId, string passId, string rewardId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passId);
        ArgumentException.ThrowIfNullOrWhiteSpace(rewardId);
        return database.ClaimRewardPassReward(userId, passId, rewardId, time.GetUtcNow().ToUnixTimeSeconds());
    }
}
