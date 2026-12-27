using Ares.Common.Game.Inventory;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Services.Inventory;

public sealed partial class InventoryStore
{
    /// <summary>The player's quests (<c>GET /v1/pioneer/quests</c>).</summary>
    public QuestsResponse QuestsResponse() => new(QuestStates());

    /// <summary>
    /// The player's quests as a change (<c>POST /v1/pioneer/quests/reconcile</c>). The client asks for it whenever it comes to the
    /// menu, so it hears there what a raid or the operator changed; the call itself changes nothing.
    /// </summary>
    public ReconcileResponse ReconcileQuests() => new(Changeset.Empty with { Quests = new QuestChanges([], QuestStates(), [], []) });

    private IReadOnlyList<QuestState> QuestStates()
    {
        lock (_lock)
        {
            Refresh();
            return Catalog.QuestBook.Project(_userId, _state.Quests);
        }
    }

    // What the player takes into a raid of their quests, and how many of the items those want lie in the stash.
    private PlayerLoadout WithQuests(PlayerLoadout loadout)
    {
        IReadOnlySet<long> wanted = Catalog.QuestBook.WantedItems(_state.Quests);
        return loadout with
        {
            Quests = Catalog.QuestBook.Accepted(_state.Quests),
            QuestItemsInStash = [.. _state.Stash.Items.GroupBy(item => Catalog.AssetId(item.Type)).Where(group => wanted.Contains(group.Key))
                .Select(group => new ItemAssetAmount(group.Key, group.Sum(item => item.Quantity)))],
        };
    }
}
