using Ares.Host.Services.Persistence;
using Ares.Host.Services.Progression;

namespace Ares.Host.Tests;

public sealed class ProjectsTests
{
    [Fact]
    public void Known_identifiers_match_content_map_projects_and_expedition_assets()
    {
        Assert.Equal(
            [
                "Project_ShelteredRetreat",
                "Project_TrophyDisplay",
                "Project_SoulsOffering",
                "Project_Expedition",
            ],
            ProjectsService.KnownProjectIds);
        Assert.Equal("DA_Item_Currency_ExpeditionReward", ProjectsService.ExpeditionRewardCurrency);
        Assert.Equal("DA_Inventory_ExpeditionStashContainer", ProjectsService.ExpeditionStashContainer);
    }

    [Fact]
    public void Projects_support_idempotent_start_goal_progress_completion_isolation_and_account_deletion()
    {
        using TestDatabase database = new();
        ManualTime time = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));
        ProjectsService projects = new(database.Store, time);
        const long First = TestDatabase.UserId;
        const long Second = TestDatabase.UserId + 1;

        Assert.True(projects.Start(First, ProjectsService.ShelteredRetreat));
        Assert.False(projects.Start(First, ProjectsService.ShelteredRetreat));
        time.Advance(TimeSpan.FromMinutes(5));
        Assert.True(projects.Start(First, ProjectsService.TrophyDisplay));
        Assert.True(projects.Start(First, ProjectsService.SoulsOffering));
        Assert.True(projects.Start(Second, ProjectsService.ShelteredRetreat));

        Assert.False(projects.RecordGoalProgress(First, ProjectsService.Expedition, 1, "stage_1", 2));
        Assert.True(projects.RecordGoalProgress(First, ProjectsService.ShelteredRetreat, 1, "materials", 5));
        Assert.True(projects.Complete(First, ProjectsService.ShelteredRetreat));
        Assert.False(projects.Complete(First, ProjectsService.ShelteredRetreat));
        Assert.False(projects.RecordGoalProgress(First, ProjectsService.ShelteredRetreat, 2, "materials", 10));

        IReadOnlyList<ProjectRecord> firstProjects = projects.Projects(First);
        Assert.Equal(
            [ProjectsService.ShelteredRetreat, ProjectsService.TrophyDisplay, ProjectsService.SoulsOffering],
            firstProjects.Select(project => project.ProjectId));
        Assert.Equal(1, firstProjects[0].Stage);
        Assert.Equal(5, firstProjects[0].Goals["materials"]);
        Assert.NotNull(firstProjects[0].CompletedAt);
        Assert.Null(firstProjects[1].CompletedAt);
        Assert.Single(projects.Projects(Second));

        database.Store.DeleteAccount(First);
        Assert.Empty(projects.Projects(First));
        Assert.Single(projects.Projects(Second));
    }

    [Fact]
    public void Expeditions_support_idempotent_reward_claim_stash_updates_isolation_and_account_deletion()
    {
        using TestDatabase database = new();
        ManualTime time = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));
        ProjectsService projects = new(database.Store, time);
        const long First = TestDatabase.UserId;
        const long Second = TestDatabase.UserId + 1;

        projects.SetExpeditionStash(First, ProjectsService.Expedition, ["item-a", "item-b"]);
        Assert.True(projects.ClaimExpeditionReward(First, ProjectsService.Expedition));
        Assert.False(projects.ClaimExpeditionReward(First, ProjectsService.Expedition));
        Assert.True(projects.ClaimExpeditionReward(Second, ProjectsService.Expedition));

        IReadOnlyList<ExpeditionRecord> firstExpeditions = projects.Expeditions(First);
        Assert.Single(firstExpeditions);
        Assert.NotNull(firstExpeditions[0].RewardClaimedAt);
        Assert.Equal(["item-a", "item-b"], firstExpeditions[0].StashItemIds);

        database.Store.DeleteAccount(First);
        Assert.Empty(projects.Expeditions(First));
        Assert.Single(projects.Expeditions(Second));
    }

    private sealed class ManualTime(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;

        public void Advance(TimeSpan by) => now = now.Add(by);
    }
}
