using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets from <c>next-batch-online-quests-14.json</c> and explicit nulls.</summary>
public sealed class OnlineQuestsBatch14CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_across_two_groups()
    {
        int total =
            OnlineQuestsBatch14Catalog.InteractionQuests.Length +
            OnlineQuestsBatch14Catalog.QuestAreas.Length;

        Assert.Equal(25, total);
        Assert.Equal(18, OnlineQuestsBatch14Catalog.InteractionQuests.Length);
        Assert.Equal(7, OnlineQuestsBatch14Catalog.QuestAreas.Length);
    }

    [Fact]
    public void Interaction_quests_preserve_exact_values_and_frigate_nulls()
    {
        Assert.Equal(18, OnlineQuestsBatch14Catalog.InteractionQuests.Select(q => q.AssetId).Distinct().Count());
        Assert.Equal(1741645970, OnlineQuestsBatch14Catalog.InteractionQuests[0].AssetId);
        Assert.Equal(131200869, OnlineQuestsBatch14Catalog.InteractionQuests[^1].AssetId);

        Assert.All(OnlineQuestsBatch14Catalog.InteractionQuests.Where(q => q.Name.StartsWith("DA_InteractionQuest_Frigate_", StringComparison.Ordinal)), q =>
        {
            Assert.NotNull(q.DisplayName);
            Assert.Null(q.LimitInteractionToQuestHavers);
        });

        foreach (OnlineQuestBatch14Definition q in OnlineQuestsBatch14Catalog.InteractionQuests.Where(q => !q.Name.StartsWith("DA_InteractionQuest_Frigate_", StringComparison.Ordinal)))
        {
            Assert.NotNull(q.DisplayName);
            Assert.True(q.LimitInteractionToQuestHavers);
        }
    }

    [Fact]
    public void Quest_areas_leave_absent_fields_null()
    {
        Assert.Equal(7, OnlineQuestsBatch14Catalog.QuestAreas.Select(a => a.AssetId).Distinct().Count());
        Assert.Equal(135905756, OnlineQuestsBatch14Catalog.QuestAreas[0].AssetId);
        Assert.Equal(2071132591, OnlineQuestsBatch14Catalog.QuestAreas[^1].AssetId);

        Assert.All(OnlineQuestsBatch14Catalog.QuestAreas, area =>
        {
            Assert.Null(area.DisplayName);
            Assert.Null(area.LimitInteractionToQuestHavers);
        });
    }
}
