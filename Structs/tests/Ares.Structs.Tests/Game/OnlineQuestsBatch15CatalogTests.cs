using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatch15CatalogTests
{
    [Fact]
    public void InteractionQuests_ContainsSixteenDistinctEntriesWithExplicitNulls()
    {
        IReadOnlyList<OnlineQuestBatch15Entry> interactions = OnlineQuestsBatch15Catalog.InteractionQuests;

        Assert.Equal(16, interactions.Count);
        Assert.Equal(16, interactions.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(16, interactions.Select(entry => entry.AssetId).Distinct().Count());
        Assert.Equal(15, interactions.Count(entry => entry.LimitInteractionToQuestHavers == true));
        Assert.Null(OnlineQuestsBatch15Catalog.WaProbeSensor.LimitInteractionToQuestHavers);
        foreach (OnlineQuestBatch15Entry entry in interactions)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Quests/", entry.AssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Quest.Interact.", entry.IdentifierTag, StringComparison.Ordinal);
            Assert.NotNull(entry.DisplayName);
        }
    }

    [Fact]
    public void SharedDisplayNames_MatchCookedAssetsVerbatim()
    {
        Assert.Equal("Tian Wen's Arms Deal 1", OnlineQuestsBatch15Catalog.TianWensArmsDeal.DisplayName);
        Assert.Equal("Tian Wen's Arms Deal 1", OnlineQuestsBatch15Catalog.TianWensArmsDealBugging.DisplayName);
        Assert.Equal("Online.Quest.Interact.TianWensArmsDeal", OnlineQuestsBatch15Catalog.TianWensArmsDeal.IdentifierTag);
        Assert.Equal("Online.Quest.Interact.TianWensArmsDeal.PlantBug", OnlineQuestsBatch15Catalog.TianWensArmsDealBugging.IdentifierTag);
    }

    [Fact]
    public void QuestAreas_ContainsNineDistinctEntriesWithExplicitNulls()
    {
        IReadOnlyList<OnlineQuestBatch15Entry> areas = OnlineQuestsBatch15Catalog.QuestAreas;

        Assert.Equal(9, areas.Count);
        Assert.Equal(9, areas.Select(entry => entry.AssetId).Distinct().Count());
        foreach (OnlineQuestBatch15Entry entry in areas)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Quests/", entry.AssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Quest.Area.", entry.IdentifierTag, StringComparison.Ordinal);
            Assert.Null(entry.DisplayName);
            Assert.Null(entry.LimitInteractionToQuestHavers);
        }

        Assert.Equal("Online.Quest.Area.BuriedCity.WestVillage.GrandiosoApartments.B2", OnlineQuestsBatch15Catalog.AreaBuriedCityApartmentBuildingB2.IdentifierTag);
    }
}
