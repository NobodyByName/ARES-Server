using Ares.Host.Services.Persistence;
using Ares.Host.Services.Progression;

namespace Ares.Host.Tests;

public sealed class StorePassTests
{
    [Fact]
    public void Known_identifiers_match_content_map_store_and_reward_pass_currencies()
    {
        Assert.Equal("DA_Item_Currency_Hard", StorePassService.RaiderTokensCurrency);
        Assert.Equal(
            [
                "DA_Item_Currency_BattlePassPoints",
                "DA_Item_Currency_BaseRewardPassPoints",
                "DA_Item_Currency_LegacyRewardPassPoints",
                "DA_Item_Currency_FrozenTrailRewardPassPoints",
                "DA_Item_Currency_MilestonePoints",
            ],
            StorePassService.RewardPassCurrencyIds);
        Assert.Equal(6, StorePassService.KnownCurrencyIds.Count);
        Assert.Contains(StorePassService.RaiderTokensCurrency, StorePassService.KnownCurrencyIds);
    }

    [Fact]
    public void Store_entitlements_support_idempotent_grant_ordering_isolation_and_account_deletion()
    {
        using TestDatabase database = new();
        ManualTime time = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));
        StorePassService store = new(database.Store, time);
        const long First = TestDatabase.UserId;
        const long Second = TestDatabase.UserId + 1;

        Assert.True(store.GrantProduct(First, "bundle-starter"));
        Assert.False(store.GrantProduct(First, "bundle-starter"));
        time.Advance(TimeSpan.FromMinutes(5));
        Assert.True(store.GrantProduct(First, "bundle-frozen-trail"));
        Assert.True(store.GrantProduct(Second, "bundle-starter"));

        IReadOnlyList<StoreEntitlementRecord> firstEntitlements = store.Entitlements(First);
        Assert.Equal(["bundle-starter", "bundle-frozen-trail"], firstEntitlements.Select(e => e.ProductId));
        Assert.True(firstEntitlements[0].GrantedAt < firstEntitlements[1].GrantedAt);
        Assert.Single(store.Entitlements(Second));

        database.Store.DeleteAccount(First);
        Assert.Empty(store.Entitlements(First));
        Assert.Single(store.Entitlements(Second));
    }

    [Fact]
    public void Reward_passes_support_point_accumulation_idempotent_reward_claim_isolation_and_account_deletion()
    {
        using TestDatabase database = new();
        ManualTime time = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));
        StorePassService store = new(database.Store, time);
        const long First = TestDatabase.UserId;
        const long Second = TestDatabase.UserId + 1;

        Assert.Equal(100, store.AwardPoints(First, "season-1", StorePassService.BattlePassPointsCurrency, 100));
        Assert.Equal(150, store.AwardPoints(First, "season-1", StorePassService.BattlePassPointsCurrency, 50));
        Assert.Equal(25, store.AwardPoints(First, "season-1", StorePassService.MilestonePointsCurrency, 25));
        Assert.True(store.ClaimReward(First, "season-1", "tier-1"));
        Assert.False(store.ClaimReward(First, "season-1", "tier-1"));
        Assert.True(store.ClaimReward(Second, "season-1", "tier-1"));

        IReadOnlyList<RewardPassRecord> firstPasses = store.Passes(First);
        Assert.Single(firstPasses);
        Assert.Equal(150, firstPasses[0].Balances[StorePassService.BattlePassPointsCurrency]);
        Assert.Equal(25, firstPasses[0].Balances[StorePassService.MilestonePointsCurrency]);
        Assert.Equal(["tier-1"], firstPasses[0].ClaimedRewardIds);

        database.Store.DeleteAccount(First);
        Assert.Empty(store.Passes(First));
        Assert.Single(store.Passes(Second));
    }

    private sealed class ManualTime(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;

        public void Advance(TimeSpan by) => now = now.Add(by);
    }
}
