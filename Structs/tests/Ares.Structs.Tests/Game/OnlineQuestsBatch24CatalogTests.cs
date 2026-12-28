using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatch24CatalogTests
{
    [Fact]
    public void InteractionQuests_ContainsSevenDistinctEntriesWithExplicitNull()
    {
        IReadOnlyList<OnlineQuestBatch24Entry> interactions = OnlineQuestsBatch24Catalog.InteractionQuests;

        Assert.Equal(7, interactions.Count);
        Assert.Equal(7, interactions.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(7, interactions.Select(entry => entry.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(7, interactions.Select(entry => entry.AssetId).Distinct().Count());
        Assert.Equal(6, interactions.Count(entry => entry.LimitInteractionToQuestHavers == true));
        Assert.Null(OnlineQuestsBatch24Catalog.HiddenBunkerDownloadInformation.LimitInteractionToQuestHavers);
        foreach (OnlineQuestBatch24Entry entry in interactions)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Quests/", entry.AssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Quest.Interact.", entry.IdentifierTag, StringComparison.Ordinal);
            Assert.NotNull(entry.DisplayName);
        }
    }

    [Fact]
    public void FrozenTrailSpelling_PreservesSingularOnInteractAndPluralOnAreas()
    {
        Assert.Equal("Online.Quest.Interact.FrozenTrail.BigFallenArc1_42", OnlineQuestsBatch24Catalog.BigFallenArc142.IdentifierTag);
        Assert.Equal("BigFallenARC_1_42", OnlineQuestsBatch24Catalog.BigFallenArc142.DisplayName);
        Assert.Equal("Online.Quest.Interact.FrozenTrail.BigFallenArc1_11", OnlineQuestsBatch24Catalog.BigFallenArc111.IdentifierTag);
        Assert.Equal("Online.Quest.Area.FrozenTrails.TrainTracks.South", OnlineQuestsBatch24Catalog.AreaFrozenTrailsTrainTracksSouth01.IdentifierTag);
        Assert.Equal("Online.Quest.Area.FrozenTrails.FallenCollector.Areas.Area01", OnlineQuestsBatch24Catalog.AreaFrozenTrailsCollectorArea01.IdentifierTag);
    }

    [Fact]
    public void QuestAreas_ContainsEighteenDistinctEntriesWithExplicitNulls()
    {
        IReadOnlyList<OnlineQuestBatch24Entry> areas = OnlineQuestsBatch24Catalog.QuestAreas;

        Assert.Equal(18, areas.Count);
        Assert.Equal(18, areas.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(18, areas.Select(entry => entry.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(18, areas.Select(entry => entry.AssetId).Distinct().Count());
        foreach (OnlineQuestBatch24Entry entry in areas)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Quests/", entry.AssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Quest.Area.", entry.IdentifierTag, StringComparison.Ordinal);
            Assert.Null(entry.DisplayName);
            Assert.Null(entry.LimitInteractionToQuestHavers);
        }
    }
}
