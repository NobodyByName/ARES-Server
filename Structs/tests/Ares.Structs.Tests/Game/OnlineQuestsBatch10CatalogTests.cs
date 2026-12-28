using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatch10CatalogTests
{
    [Fact]
    public void All_ContainsTwentyFiveDistinctInteractionQuests()
    {
        IReadOnlyList<OnlineQuestInteractionBatch10Entry> all = OnlineQuestsBatch10Catalog.All;

        Assert.Equal(25, all.Count);
        Assert.Equal(25, all.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(entry => entry.AssetId).Distinct().Count());
        foreach (OnlineQuestInteractionBatch10Entry entry in all)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Quests/", entry.AssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Quest.Interact.", entry.IdentifierTag, StringComparison.Ordinal);
            Assert.NotEmpty(entry.DisplayName);
        }
    }

    [Fact]
    public void LimitInteractionFlags_PreserveExplicitNulls()
    {
        IReadOnlyList<OnlineQuestInteractionBatch10Entry> all = OnlineQuestsBatch10Catalog.All;

        Assert.Equal(13, all.Count(entry => entry.LimitInteractionToQuestHavers == true));
        Assert.Equal(12, all.Count(entry => entry.LimitInteractionToQuestHavers is null));
        Assert.Null(OnlineQuestsBatch10Catalog.ProbeAndCargo.LimitInteractionToQuestHavers);
        Assert.Null(OnlineQuestsBatch10Catalog.LootHuskWasp.LimitInteractionToQuestHavers);
        Assert.Null(OnlineQuestsBatch10Catalog.LootSnowpile.LimitInteractionToQuestHavers);
        Assert.True(OnlineQuestsBatch10Catalog.HatchRepair.LimitInteractionToQuestHavers);
        Assert.True(OnlineQuestsBatch10Catalog.MovieNightFilm.LimitInteractionToQuestHavers);
    }

    [Fact]
    public void VerbatimDisplayNames_MatchCookedAssets()
    {
        Assert.Equal("LootProbeCrashed", OnlineQuestsBatch10Catalog.LootProbeAny.DisplayName);
        Assert.Equal("LootProbeCrashed", OnlineQuestsBatch10Catalog.LootProbeCrashed.DisplayName);
        Assert.Equal(1845378443, OnlineQuestsBatch10Catalog.LootProbeAny.AssetId);
        Assert.Equal(-1059371054, OnlineQuestsBatch10Catalog.LootProbeCrashed.AssetId);
        Assert.Equal("Film Tapes", OnlineQuestsBatch10Catalog.MovieNightFilm.DisplayName);
    }
}
