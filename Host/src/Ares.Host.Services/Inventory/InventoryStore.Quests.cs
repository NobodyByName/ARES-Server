using Ares.Common.Game.Quests;
using Ares.Host.Services.Content;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Services.Inventory;

public sealed partial class InventoryStore
{
    /// <summary>Returns the player's deterministic quest states (<c>GET /v1/pioneer/quests</c>).</summary>
    public QuestsResponse QuestsResponse()
    {
        lock (_lock)
        {
            Refresh();
            return new QuestsResponse(ProjectQuests(_state.Quests));
        }
    }

    /// <summary>
    /// Ensures auto-accepted quests are active and returns the player's current quest states in a
    /// deterministic <see cref="ReconcileResponse"/> (<c>POST /v1/pioneer/quests/reconcile</c>).
    /// </summary>
    public ReconcileResponse ReconcileQuests(DateTimeOffset now)
    {
        lock (_lock)
        {
            Refresh();
            IReadOnlyList<PlayerQuestState> updated = WithAutoAcceptedQuests(_state.Quests, now.ToUnixTimeMilliseconds());
            if (!ReferenceEquals(updated, _state.Quests))
            {
                Save(_state with { Revision = checked(_state.Revision + 1), Quests = updated });
            }

            QuestState[] activeOrDone = [.. ProjectQuests(_state.Quests).Where(quest => quest.Status != QuestStatuses.Available)];
            QuestObjectiveState[] objectives = [.. activeOrDone.SelectMany(quest => quest.Objectives)];
            return new ReconcileResponse(Changeset.Empty with
            {
                Quests = new QuestChanges([], activeOrDone, [], objectives),
            });
        }
    }

    /// <summary>Accepts an available quest if all prerequisites are completed or claimed.</summary>
    public ServiceReply AcceptQuest(int questId, DateTimeOffset now)
    {
        if (Catalog.Quest(questId) is not { } definition)
        {
            return ServiceReply.Error(404, "unknown_quest");
        }

        lock (_lock)
        {
            Refresh();
            PlayerQuestState? existing = _state.Quests.FirstOrDefault(quest => quest.GameAssetId == questId);
            if (existing is { Status: QuestStatuses.Active or QuestStatuses.Completed or QuestStatuses.Claimed })
            {
                return ServiceReply.Error(409, "quest_already_accepted");
            }

            if (!PrerequisitesMet(definition, _state.Quests))
            {
                return ServiceReply.Error(400, "quest_prerequisites_not_met");
            }

            long timestamp = now.ToUnixTimeMilliseconds();
            PlayerQuestState accepted = new(
                questId,
                QuestStatuses.Active,
                [.. definition.Objectives.Select(objective => new PlayerQuestObjectiveState(objective.Id, 0))])
            {
                AcceptedAt = timestamp,
            };
            IReadOnlyList<PlayerQuestState> updated = UpsertQuest(_state.Quests, accepted);
            Save(_state with { Revision = checked(_state.Revision + 1), Quests = updated });

            QuestState dto = ToDto(definition, accepted);
            return ServiceReply.Ok(new QuestActionResponse(dto, Changeset.Empty with
            {
                Quests = new QuestChanges([dto], [], dto.Objectives, []),
            }));
        }
    }

    /// <summary>
    /// Advances matching active quest objectives for a gameplay event and saves atomically if anything changed.
    /// </summary>
    /// <returns>How many quests transitioned to <see cref="QuestStatuses.Completed"/>.</returns>
    public int RecordQuestEvent(QuestProgressEvent progress, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(progress);
        if (progress.Amount <= 0)
        {
            return 0;
        }

        lock (_lock)
        {
            Refresh();
            (IReadOnlyList<PlayerQuestState> updated, int completed) = ApplyQuestEvents(_state.Quests, [progress], now.ToUnixTimeMilliseconds());
            if (!ReferenceEquals(updated, _state.Quests))
            {
                Save(_state with { Revision = checked(_state.Revision + 1), Quests = updated });
            }

            return completed;
        }
    }

    /// <summary>
    /// Claims a completed quest's rewards (XP, currency, and items) atomically so rewards cannot be double-claimed.
    /// </summary>
    public ServiceReply ClaimQuest(int questId, DateTimeOffset now)
    {
        if (Catalog.Quest(questId) is not { } definition)
        {
            return ServiceReply.Error(404, "unknown_quest");
        }

        lock (_lock)
        {
            Refresh();
            if (_state.RaidTicketId is not null)
            {
                return ServiceReply.Error(409, "inventory_reserved_for_raid");
            }

            PlayerQuestState? existing = _state.Quests.FirstOrDefault(quest => quest.GameAssetId == questId);
            if (existing is null || existing.Status == QuestStatuses.Available)
            {
                return ServiceReply.Error(400, "quest_not_accepted");
            }

            if (existing.Status == QuestStatuses.Claimed)
            {
                return ServiceReply.Error(409, "quest_already_claimed");
            }

            if (existing.Status != QuestStatuses.Completed)
            {
                return ServiceReply.Error(400, "quest_not_completed");
            }

            long revision = checked(_state.Revision + 1);
            string etag = ItemETag(revision);
            long timestamp = now.ToUnixTimeMilliseconds();
            PlayerInventory candidate = _state with
            {
                Revision = revision,
                Experience = _state.Experience + Math.Min(definition.Reward.Experience, LevelTracks.MaximumAmount - _state.Experience),
            };

            foreach (QuestRewardItem reward in definition.Reward.Items)
            {
                candidate = GrantQuestRewardItem(candidate, reward.Item, reward.Amount, etag, timestamp);
            }

            PlayerQuestState claimed = existing with
            {
                Status = QuestStatuses.Claimed,
                ClaimedAt = timestamp,
            };
            IReadOnlyList<PlayerQuestState> quests = WithAutoAcceptedQuests(UpsertQuest(_state.Quests, claimed), timestamp);
            candidate = candidate with { Quests = quests };

            Dictionary<string, InventoryItem> before = _projection.Snapshot.Items.ToDictionary(item => item.InstanceId, StringComparer.Ordinal);
            Save(candidate);
            IReadOnlyList<InventoryItem> after = _projection.Snapshot.Items;

            QuestState dto = ToDto(definition, claimed);
            return ServiceReply.Ok(new QuestActionResponse(dto, Changeset.Empty with
            {
                Items = new ItemChanges(
                    [.. after.Where(item => !before.ContainsKey(item.InstanceId))],
                    [.. after.Where(item => before.TryGetValue(item.InstanceId, out InventoryItem? previous) && previous.ETag != item.ETag)],
                    []),
                Quests = new QuestChanges([], [dto], [], dto.Objectives),
            }));
        }
    }

    private PlayerInventory GrantQuestRewardItem(PlayerInventory state, string technicalName, long amount, string etag, long updatedAt)
    {
        ItemDescription definition = Catalog.ByAsset[Catalog.AssetId(technicalName)];
        if (Catalog.IsCurrency(technicalName))
        {
            OwnedItem? owned = state.Wallet.SingleOrDefault(stack => stack.Type == technicalName);
            long nextAmount = owned is null
                ? Math.Min(amount, definition.MaxAmount)
                : Math.Min(owned.Quantity + Math.Min(amount, definition.MaxAmount - owned.Quantity), definition.MaxAmount);
            OwnedItem stack = owned is null
                ? new OwnedItem(Guid.NewGuid().ToString("D"), technicalName, nextAmount, OwnedItem.FullDurability, OwnedItem.FullDurability, etag, updatedAt)
                : owned with { Quantity = nextAmount, ETag = etag, UpdatedAt = updatedAt };
            return state with { Wallet = [.. state.Wallet.Where(other => other.Type != technicalName), stack] };
        }

        OwnedItem item = new(Guid.NewGuid().ToString("D"), technicalName, amount, OwnedItem.FullDurability, OwnedItem.FullDurability, etag, updatedAt);
        return state with { Stash = state.Stash with { Items = [.. state.Stash.Items, item] } };
    }

    private IReadOnlyList<PlayerQuestState> WithAutoAcceptedQuests(IReadOnlyList<PlayerQuestState> current, long timestamp)
    {
        IReadOnlyList<PlayerQuestState> result = current;
        foreach (QuestDefinition definition in Catalog.Quests.Where(quest => quest.AutoAccept))
        {
            if (result.Any(quest => quest.GameAssetId == definition.GameAssetId) || !PrerequisitesMet(definition, result))
            {
                continue;
            }

            PlayerQuestState accepted = new(
                definition.GameAssetId,
                QuestStatuses.Active,
                [.. definition.Objectives.Select(objective => new PlayerQuestObjectiveState(objective.Id, 0))])
            {
                AcceptedAt = timestamp,
            };
            result = UpsertQuest(result, accepted);
        }

        return result;
    }

    private (IReadOnlyList<PlayerQuestState> Updated, int Completed) ApplyQuestEvents(
        IReadOnlyList<PlayerQuestState> current,
        IReadOnlyList<QuestProgressEvent> events,
        long timestamp)
    {
        if (events.Count == 0 || current.Count == 0)
        {
            return (current, 0);
        }

        bool changed = false;
        int completedCount = 0;
        List<PlayerQuestState> next = new(current.Count);

        foreach (PlayerQuestState state in current)
        {
            if (state.Status != QuestStatuses.Active || Catalog.Quest(state.GameAssetId) is not { } definition)
            {
                next.Add(state);
                continue;
            }

            bool questChanged = false;
            Dictionary<string, long> progressById = state.Objectives.ToDictionary(objective => objective.Id, objective => objective.Progress, StringComparer.Ordinal);
            List<PlayerQuestObjectiveState> nextObjectives = new(definition.Objectives.Count);
            bool allComplete = true;

            foreach (QuestObjectiveDefinition objective in definition.Objectives)
            {
                long value = progressById.GetValueOrDefault(objective.Id, 0);
                foreach (QuestProgressEvent progress in events)
                {
                    if (progress.Amount <= 0 || !Matches(objective, progress))
                    {
                        continue;
                    }

                    long clamped = value >= objective.Target ? objective.Target : Math.Min(objective.Target, value + Math.Min(progress.Amount, objective.Target - value));
                    if (clamped != value)
                    {
                        value = clamped;
                        questChanged = true;
                    }
                }

                if (value < objective.Target)
                {
                    allComplete = false;
                }

                nextObjectives.Add(new PlayerQuestObjectiveState(objective.Id, value));
            }

            if (!questChanged)
            {
                next.Add(state);
                continue;
            }

            changed = true;
            if (allComplete)
            {
                completedCount++;
                next.Add(state with
                {
                    Status = QuestStatuses.Completed,
                    Objectives = nextObjectives,
                    CompletedAt = timestamp,
                });
            }
            else
            {
                next.Add(state with { Objectives = nextObjectives });
            }
        }

        return changed ? (next, completedCount) : (current, 0);
    }

    private static bool Matches(QuestObjectiveDefinition objective, QuestProgressEvent progress)
    {
        if (!string.Equals(objective.Kind, progress.Kind, StringComparison.Ordinal))
        {
            return false;
        }

        if (objective.TargetItem is not null && !string.Equals(objective.TargetItem, progress.TargetItem, StringComparison.Ordinal))
        {
            return false;
        }

        if (objective.TargetTag is not null && !string.Equals(objective.TargetTag, progress.TargetTag, StringComparison.Ordinal))
        {
            return false;
        }

        return true;
    }

    private static bool PrerequisitesMet(QuestDefinition definition, IReadOnlyList<PlayerQuestState> quests)
    {
        if (definition.PrerequisiteQuestIds.Count == 0)
        {
            return true;
        }

        HashSet<int> done = [.. quests.Where(quest => quest.Status is QuestStatuses.Completed or QuestStatuses.Claimed).Select(quest => quest.GameAssetId)];
        return definition.PrerequisiteQuestIds.All(done.Contains);
    }

    private IReadOnlyList<QuestState> ProjectQuests(IReadOnlyList<PlayerQuestState> saved)
    {
        Dictionary<int, PlayerQuestState> byId = saved.ToDictionary(quest => quest.GameAssetId);
        return [.. Catalog.Quests.OrderBy(quest => quest.GameAssetId).Select(definition =>
            ToDto(definition, byId.GetValueOrDefault(definition.GameAssetId)))];
    }

    private static QuestState ToDto(QuestDefinition definition, PlayerQuestState? state)
    {
        Dictionary<string, long> progress = state?.Objectives.ToDictionary(objective => objective.Id, objective => objective.Progress, StringComparer.Ordinal) ?? [];
        QuestObjectiveState[] objectives =
        [
            .. definition.Objectives.Select(objective =>
            {
                long value = Math.Clamp(progress.GetValueOrDefault(objective.Id, 0), 0, objective.Target);
                return new QuestObjectiveState(objective.Id, objective.Kind, value, objective.Target, value >= objective.Target);
            }),
        ];
        return new QuestState(
            definition.GameAssetId,
            state?.Status ?? QuestStatuses.Available,
            objectives,
            state?.AcceptedAt,
            state?.CompletedAt,
            state?.ClaimedAt);
    }

    private static IReadOnlyList<PlayerQuestState> UpsertQuest(IReadOnlyList<PlayerQuestState> quests, PlayerQuestState updated) =>
        [.. quests.Where(quest => quest.GameAssetId != updated.GameAssetId), updated];
}
