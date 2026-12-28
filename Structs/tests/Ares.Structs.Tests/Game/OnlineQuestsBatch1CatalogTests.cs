using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatch1CatalogTests
{
    [Fact]
    public void InteractionQuests_ContainsFifteenDistinctEntriesWithExplicitNulls()
    {
        IReadOnlyList<OnlineQuestInteractionBatch1Entry> interactions = OnlineQuestsBatch1Catalog.InteractionQuests;

        Assert.Equal(15, interactions.Count);
        Assert.Equal(15, interactions.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(15, interactions.Select(entry => entry.AssetId).Distinct().Count());
        Assert.Null(OnlineQuestsBatch1Catalog.InteractionBgIntro2Item1.DisplayName);
        Assert.Null(OnlineQuestsBatch1Catalog.InteractionAnyDownedArc.LimitInteractionToQuestHavers);
        Assert.Null(OnlineQuestsBatch1Catalog.InteractionBgArmoredTruck.LimitInteractionToQuestHavers);
        Assert.Equal(13, interactions.Count(entry => entry.LimitInteractionToQuestHavers == true));
    }

    [Fact]
    public void PhotoQuests_ContainsSevenDistinctEntries()
    {
        IReadOnlyList<OnlineQuestTargetBatch1Entry> photos = OnlineQuestsBatch1Catalog.PhotoQuests;

        Assert.Equal(7, photos.Count);
        Assert.Equal(7, photos.Select(entry => entry.AssetId).Distinct().Count());
        foreach (OnlineQuestTargetBatch1Entry entry in photos)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Quests/BulletinBoard/Photo/", entry.AssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Quest.TakePhoto.", entry.IdentifierTag, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void QuestAreas_ContainsThreeDistinctDamAreas()
    {
        IReadOnlyList<OnlineQuestTargetBatch1Entry> areas = OnlineQuestsBatch1Catalog.QuestAreas;

        Assert.Equal(3, areas.Count);
        Assert.Equal(3, areas.Select(entry => entry.AssetId).Distinct().Count());
        Assert.Equal(1851319228, OnlineQuestsBatch1Catalog.QuestAreaDamBenWelderGarage.AssetId);
        Assert.Equal(1315176629, OnlineQuestsBatch1Catalog.QuestAreaDamPaleApartments.AssetId);
        Assert.Equal(40273705, OnlineQuestsBatch1Catalog.QuestAreaDamRubyResidence.AssetId);
    }
}
