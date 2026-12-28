using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatch29CatalogTests
{
    [Fact]
    public void QuestAreas_ContainsFourDistinctEntriesWithExplicitNulls()
    {
        IReadOnlyList<OnlineQuestAreaBatch29Entry> areas = OnlineQuestsBatch29Catalog.QuestAreas;

        Assert.Equal(4, areas.Count);
        Assert.Equal(4, areas.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(4, areas.Select(entry => entry.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(4, areas.Select(entry => entry.AssetId).Distinct().Count());
        foreach (OnlineQuestAreaBatch29Entry entry in areas)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_", entry.AssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Quest.Area.Dam.", entry.IdentifierTag, StringComparison.Ordinal);
            Assert.Null(entry.DisplayName);
            Assert.Null(entry.LimitInteractionToQuestHavers);
        }
    }

    [Fact]
    public void AssetIds_MatchExtractedFinalBatch()
    {
        Assert.Equal(1988919606, OnlineQuestsBatch29Catalog.HatchSpillway.AssetId);
        Assert.Equal(256074077, OnlineQuestsBatch29Catalog.HydroponicDome.AssetId);
        Assert.Equal(-527895382, OnlineQuestsBatch29Catalog.HydroponicDomeComplex.AssetId);
        Assert.Equal(-805911420, OnlineQuestsBatch29Catalog.LoadingBay.AssetId);
    }
}
