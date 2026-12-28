using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatch19CatalogTests
{
    [Fact]
    public void QuestAreas_ContainsTwentyFiveDistinctEntriesWithExplicitNulls()
    {
        IReadOnlyList<OnlineQuestAreaBatch19Entry> areas = OnlineQuestsBatch19Catalog.QuestAreas;

        Assert.Equal(25, areas.Count);
        Assert.Equal(25, areas.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, areas.Select(entry => entry.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, areas.Select(entry => entry.AssetId).Distinct().Count());
        foreach (OnlineQuestAreaBatch19Entry entry in areas)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Quests/DA_QuestArea_BuriedCity_", entry.AssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Quest.Area.BuriedCity.", entry.IdentifierTag, StringComparison.Ordinal);
            Assert.Null(entry.DisplayName);
            Assert.Null(entry.LimitInteractionToQuestHavers);
        }
    }

    [Fact]
    public void VerbatimTags_PreserveCookedSpellingsAndAliases()
    {
        Assert.Equal("Online.Quest.Area.BuriedCity.PlazaRosa", OnlineQuestsBatch19Catalog.PlazaRosa.IdentifierTag);
        Assert.Equal("Online.Quest.Area.BuriedCity.PlazaRosa.Farmacia", OnlineQuestsBatch19Catalog.PlazaRosaFarmacia.IdentifierTag);
        Assert.Equal("Online.Quest.Area.BuriedCity.WestVillage.PiazzaRoma", OnlineQuestsBatch19Catalog.PiazzaRoma.IdentifierTag);
        Assert.Equal("Online.Quest.Area.BuriedCity.PiazzaArbusto.Farmacia", OnlineQuestsBatch19Catalog.PiazzaArbustoPharmacy.IdentifierTag);
        Assert.Equal("Online.Quest.Area.BuriedCity.SolarPanelTampering", OnlineQuestsBatch19Catalog.SolarTampering.IdentifierTag);
        Assert.Equal("Online.Quest.Area.BuriedCity.EastMainTower", OnlineQuestsBatch19Catalog.RedTower.IdentifierTag);
        Assert.Equal("Online.Quest.Area.BuriedCity.SantaMariaHouses", OnlineQuestsBatch19Catalog.DiggingUpDirt.IdentifierTag);
    }

    [Fact]
    public void AssetIds_MatchExtractedBoundaries()
    {
        Assert.Equal(433771462, OnlineQuestsBatch19Catalog.BreachableParkingGarage.AssetId);
        Assert.Equal(43285301, OnlineQuestsBatch19Catalog.BreachableSpaceTravel.AssetId);
        Assert.Equal(-85419493, OnlineQuestsBatch19Catalog.TownHall.AssetId);
    }
}
