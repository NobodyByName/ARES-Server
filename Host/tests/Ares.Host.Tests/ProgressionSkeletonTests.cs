using Ares.Host.Services.Persistence;
using Ares.Host.Services.Progression;

namespace Ares.Host.Tests;

public sealed class ProgressionSkeletonTests
{
    [Fact]
    public void Feats_support_progress_capping_completion_claim_ordering_isolation_and_account_deletion()
    {
        using TestDatabase database = new();
        ManualTime time = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));
        FeatService feats = new(database.Store, time);
        const long First = TestDatabase.UserId;
        const long Second = TestDatabase.UserId + 1;

        FeatProgressRecord partial = feats.Advance(First, "feat_b", delta: 2, target: 5);
        Assert.Equal(2, partial.Progress);
        Assert.Equal(5, partial.Target);
        Assert.Null(partial.CompletedAt);
        Assert.Null(partial.ClaimedAt);
        Assert.False(feats.Claim(First, "feat_b"));

        time.Advance(TimeSpan.FromMinutes(3));
        FeatProgressRecord completed = feats.Advance(First, "feat_b", delta: 10, target: 5);
        Assert.Equal(5, completed.Progress);
        Assert.NotNull(completed.CompletedAt);
        Assert.Null(completed.ClaimedAt);

        time.Advance(TimeSpan.FromMinutes(2));
        FeatProgressRecord repeated = feats.Advance(First, "feat_b", delta: 1, target: 5);
        Assert.Equal(completed.CompletedAt, repeated.CompletedAt);

        Assert.True(feats.Claim(First, "feat_b"));
        Assert.False(feats.Claim(First, "feat_b"));

        _ = feats.Advance(First, "feat_a", delta: 1, target: 1);
        _ = feats.Advance(Second, "feat_b", delta: 1, target: 3);

        Assert.Equal(["feat_a", "feat_b"], feats.Feats(First).Select(entry => entry.FeatId));
        Assert.Equal(["feat_b"], feats.Feats(Second).Select(entry => entry.FeatId));

        database.Store.DeleteAccount(First);
        Assert.Empty(feats.Feats(First));
        Assert.Equal(["feat_b"], feats.Feats(Second).Select(entry => entry.FeatId));
    }

    [Fact]
    public void Trials_support_best_score_updates_season_filtering_claim_isolation_and_account_deletion()
    {
        using TestDatabase database = new();
        ManualTime time = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));
        TrialService trials = new(database.Store, time);
        const long First = TestDatabase.UserId;
        const long Second = TestDatabase.UserId + 1;

        Assert.True(trials.RecordScore(First, "s1", "trial_b", score: 100, rank: 10));
        Assert.False(trials.RecordScore(First, "s1", "trial_b", score: 90, rank: 12));
        Assert.False(trials.RecordScore(First, "s1", "trial_b", score: 100, rank: 8));
        time.Advance(TimeSpan.FromMinutes(5));
        Assert.True(trials.RecordScore(First, "s1", "trial_b", score: 150, rank: 3));
        Assert.True(trials.RecordScore(First, "s2", "trial_a", score: 50, rank: 20));
        Assert.True(trials.RecordScore(Second, "s1", "trial_b", score: 200, rank: 1));

        IReadOnlyList<TrialEntryRecord> seasonOne = trials.Entries(First, "s1");
        Assert.Single(seasonOne);
        Assert.Equal(150, seasonOne[0].BestScore);
        Assert.Equal(3, seasonOne[0].Rank);

        Assert.Equal(["s1:trial_b", "s2:trial_a"], trials.Entries(First).Select(entry => entry.SeasonId + ":" + entry.TrialId));

        Assert.True(trials.Claim(First, "s1", "trial_b"));
        Assert.False(trials.Claim(First, "s1", "trial_b"));

        database.Store.DeleteAccount(First);
        Assert.Empty(trials.Entries(First));
        Assert.Single(trials.Entries(Second));
    }

    [Fact]
    public void Expeditions_support_idempotent_start_stage_progression_depart_complete_claim_and_account_deletion()
    {
        using TestDatabase database = new();
        ManualTime time = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));
        ExpeditionService expeditions = new(database.Store, time);
        const long First = TestDatabase.UserId;
        const long Second = TestDatabase.UserId + 1;

        Assert.True(expeditions.Start(First, "exp_1"));
        Assert.False(expeditions.Start(First, "exp_1"));
        Assert.True(expeditions.AdvanceStage(First, "exp_1", stage: 2));
        Assert.False(expeditions.AdvanceStage(First, "exp_1", stage: 1));
        Assert.False(expeditions.AdvanceStage(First, "exp_1", stage: 2));
        Assert.False(expeditions.Claim(First, "exp_1"));

        time.Advance(TimeSpan.FromMinutes(4));
        Assert.True(expeditions.Depart(First, "exp_1"));
        Assert.False(expeditions.Depart(First, "exp_1"));

        time.Advance(TimeSpan.FromMinutes(4));
        Assert.True(expeditions.Complete(First, "exp_1"));
        Assert.False(expeditions.Complete(First, "exp_1"));
        Assert.False(expeditions.AdvanceStage(First, "exp_1", stage: 3));
        Assert.True(expeditions.Claim(First, "exp_1"));
        Assert.False(expeditions.Claim(First, "exp_1"));

        Assert.True(expeditions.Start(First, "exp_2"));
        Assert.True(expeditions.Start(Second, "exp_1"));

        Assert.Equal(["exp_1", "exp_2"], expeditions.Expeditions(First).Select(entry => entry.ExpeditionId));
        Assert.Equal(["exp_1"], expeditions.Expeditions(Second).Select(entry => entry.ExpeditionId));

        database.Store.DeleteAccount(First);
        Assert.Empty(expeditions.Expeditions(First));
        Assert.Equal(["exp_1"], expeditions.Expeditions(Second).Select(entry => entry.ExpeditionId));
    }

    private sealed class ManualTime(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;

        public void Advance(TimeSpan by) => now = now.Add(by);
    }
}
