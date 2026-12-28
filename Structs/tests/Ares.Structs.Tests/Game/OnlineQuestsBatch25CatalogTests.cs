using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked <c>DA_QuestArea_POI_*</c> assets from <c>next-batch-online-quests-25.json</c> and explicit nulls.</summary>
public sealed class OnlineQuestsBatch25CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_unique_quest_areas()
    {
        Assert.Equal(25, OnlineQuestsBatch25Catalog.QuestAreas.Length);
        Assert.Equal(25, OnlineQuestsBatch25Catalog.QuestAreas.Select(a => a.AssetId).Distinct().Count());
        Assert.Equal(564523224, OnlineQuestsBatch25Catalog.QuestAreas[0].AssetId);
        Assert.Equal(350647560, OnlineQuestsBatch25Catalog.QuestAreas[^1].AssetId);
    }

    [Fact]
    public void Tags_preserve_exact_online_quest_area_and_location_poi_split()
    {
        Assert.Equal(21, OnlineQuestsBatch25Catalog.QuestAreas.Count(a => a.IdentifierTag.StartsWith("Online.Quest.Area.", StringComparison.Ordinal)));
        Assert.Equal(4, OnlineQuestsBatch25Catalog.QuestAreas.Count(a => a.IdentifierTag.StartsWith("Location.POI.", StringComparison.Ordinal)));

        Assert.Contains(OnlineQuestsBatch25Catalog.QuestAreas, a => a.IdentifierTag == "Location.POI.Spaceport.Trenches");
        Assert.Contains(OnlineQuestsBatch25Catalog.QuestAreas, a => a.IdentifierTag == "Location.POI.Spaceport.WasabiWreckage");
        Assert.Contains(OnlineQuestsBatch25Catalog.QuestAreas, a => a.IdentifierTag == "Location.POI.TheDam.Building.ControlTowerTop");
        Assert.Contains(OnlineQuestsBatch25Catalog.QuestAreas, a => a.IdentifierTag == "Location.POI.TheDam.DrainageTunnels");
    }

    [Fact]
    public void Absent_fields_remain_explicitly_null()
    {
        Assert.All(OnlineQuestsBatch25Catalog.QuestAreas, area =>
        {
            Assert.Null(area.DisplayName);
            Assert.Null(area.LimitInteractionToQuestHavers);
        });
    }
}
