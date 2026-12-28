using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatch7CatalogTests
{
    [Fact]
    public void FrozenTrailsAreas_ContainsSixteenDistinctEntriesWithVerbatimSpellings()
    {
        IReadOnlyList<OnlineQuestAreaBatch7Entry> areas = OnlineQuestsBatch7Catalog.FrozenTrailsAreas;

        Assert.Equal(16, areas.Count);
        Assert.Equal(16, areas.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(16, areas.Select(entry => entry.AssetId).Distinct().Count());
        foreach (OnlineQuestAreaBatch7Entry entry in areas)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Quests/Release2_0/", entry.AssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Quest.Area.FrozenTrails.", entry.IdentifierTag, StringComparison.Ordinal);
        }

        Assert.Equal("Online.Quest.Area.FrozenTrails.NorthenTracks", OnlineQuestsBatch7Catalog.FrozenTrailsNorthenTracks.IdentifierTag);
        Assert.Equal("Online.Quest.Area.FrozenTrails.NorthenTracks.ResearcherLodgings", OnlineQuestsBatch7Catalog.FrozenTrailsNorthenTracksResearcherLodgings.IdentifierTag);
    }

    [Fact]
    public void FrigateVolumeAreas_ContainsSevenDistinctEntriesWithVerbatimTags()
    {
        IReadOnlyList<OnlineQuestAreaBatch7Entry> areas = OnlineQuestsBatch7Catalog.FrigateVolumeAreas;

        Assert.Equal(7, areas.Count);
        Assert.Equal(7, areas.Select(entry => entry.AssetId).Distinct().Count());
        foreach (OnlineQuestAreaBatch7Entry entry in areas)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Quests/Release2_0/", entry.AssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Quest.Area.Frigate.", entry.IdentifierTag, StringComparison.Ordinal);
        }

        Assert.Equal("Online.Quest.Area.Frigate.FrozenTrails", OnlineQuestsBatch7Catalog.FrigateVolumeFrozenTrail.IdentifierTag);
        Assert.Equal(230872510, OnlineQuestsBatch7Catalog.FrigateVolumeFrozenTrail.AssetId);
    }

    [Fact]
    public void BlueGateAreas_ContainsTwoDistinctEntries()
    {
        IReadOnlyList<OnlineQuestAreaBatch7Entry> areas = OnlineQuestsBatch7Catalog.BlueGateAreas;

        Assert.Equal(2, areas.Count);
        Assert.Equal(987187967, OnlineQuestsBatch7Catalog.BlueGateSecurityWingControlRoom.AssetId);
        Assert.Equal("Online.Quest.Area.BlueGate.CommunicationTower.Antenna", OnlineQuestsBatch7Catalog.BlueGatePilgrimsPeakAntenna.IdentifierTag);
        Assert.Equal(2079402780, OnlineQuestsBatch7Catalog.BlueGatePilgrimsPeakAntenna.AssetId);
    }
}
