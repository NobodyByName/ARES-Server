using Ares.Host.Services.Persistence;

namespace Ares.Host.Services.Progression;

/// <summary>
/// Persistent backend skeleton for player projects and expeditions. The client wire formats of
/// <c>POST /v1/pioneer/projects/list</c>, <c>GET /v1/pioneer/expeditions</c> and
/// <c>GET /v1/pioneer/expeditions/catch-up</c> are not decoded yet, so those routes keep returning
/// their existing empty replies.
/// </summary>
public sealed class ProjectsService(HostDatabase database, TimeProvider time)
{
    public const string ShelteredRetreat = "Project_ShelteredRetreat";
    public const string TrophyDisplay = "Project_TrophyDisplay";
    public const string SoulsOffering = "Project_SoulsOffering";
    public const string Expedition = "Project_Expedition";
    public const string ExpeditionRewardCurrency = "DA_Item_Currency_ExpeditionReward";
    public const string ExpeditionStashContainer = "DA_Inventory_ExpeditionStashContainer";

    /// <summary>Project IDs tracked in the content map.</summary>
    public static IReadOnlyList<string> KnownProjectIds { get; } =
    [
        ShelteredRetreat,
        TrophyDisplay,
        SoulsOffering,
        Expedition,
    ];

    /// <summary>The projects of <paramref name="userId"/>, oldest start first.</summary>
    public IReadOnlyList<ProjectRecord> Projects(long userId) => database.ProjectsOf(userId);

    /// <summary>Starts <paramref name="projectId"/> for <paramref name="userId"/> when not already started.</summary>
    /// <returns>True when the project was created; false when it already existed.</returns>
    public bool Start(long userId, string projectId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(projectId);
        return database.StartProject(userId, projectId, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Sets the current stage and goal progress for an active project.</summary>
    /// <returns>True when the project was updated; false when missing or already completed.</returns>
    public bool RecordGoalProgress(long userId, string projectId, int stage, string goalId, int progress)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(projectId);
        ArgumentException.ThrowIfNullOrWhiteSpace(goalId);
        ArgumentOutOfRangeException.ThrowIfNegative(stage);
        ArgumentOutOfRangeException.ThrowIfNegative(progress);
        return database.SetProjectGoal(userId, projectId, stage, goalId, progress, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Marks an active project as completed.</summary>
    /// <returns>True when the project changed.</returns>
    public bool Complete(long userId, string projectId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(projectId);
        return database.CompleteProject(userId, projectId, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>The expeditions of <paramref name="userId"/>, oldest update first.</summary>
    public IReadOnlyList<ExpeditionRecord> Expeditions(long userId) => database.ExpeditionsOf(userId);

    /// <summary>Marks the reward for <paramref name="expeditionId"/> as claimed once.</summary>
    /// <returns>True when the reward was newly claimed; false when already claimed.</returns>
    public bool ClaimExpeditionReward(long userId, string expeditionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expeditionId);
        return database.ClaimExpeditionReward(userId, expeditionId, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Replaces the stash item IDs associated with <paramref name="expeditionId"/>.</summary>
    public void SetExpeditionStash(long userId, string expeditionId, IReadOnlyList<string> itemIds)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expeditionId);
        ArgumentNullException.ThrowIfNull(itemIds);
        database.SetExpeditionStash(userId, expeditionId, itemIds, time.GetUtcNow().ToUnixTimeSeconds());
    }
}
