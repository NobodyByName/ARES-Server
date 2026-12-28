using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineQuestsBatchTwentySixCatalog"/>.
/// </summary>
public sealed class OnlineQuestsBatchTwentySixCatalogTests
{
    [Fact]
    public void Areas_ContainAllTwentyFiveUniqueEntriesWithNullAbsentFields()
    {
        ImmutableArray<OnlineQuestBatchTwentySixDefinition> areas = OnlineQuestsBatchTwentySixCatalog.Areas;

        Assert.Equal(25, areas.Length);
        Assert.Equal(25, areas.Select(a => a.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, areas.Select(a => a.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, areas.Select(a => a.AssetId).Distinct().Count());
        Assert.All(areas, a =>
        {
            Assert.Null(a.Name);
            Assert.Null(a.LimitInteractionToQuestHavers);
        });
    }

    [Fact]
    public void Areas_PreserveVerbatimTagAndNameDifferences()
    {
        Assert.Equal("Location.POI.TheDam.WasabiWreckage", OnlineQuestsBatchTwentySixCatalog.AreaTheDamWasabiWreckage.IdentifierTag);
        Assert.Equal(-1929207142, OnlineQuestsBatchTwentySixCatalog.AreaTheDamWasabiWreckage.AssetId);
        Assert.Equal("Location.POI.TheDam.Building.RaiderOutpostEast", OnlineQuestsBatchTwentySixCatalog.AreaTheDamRaiderOutpostEast.IdentifierTag);
        Assert.Equal(-860490854, OnlineQuestsBatchTwentySixCatalog.AreaTheDamRaiderOutpostEast.AssetId);
        Assert.Equal("Online.Quest.Area.Dam.CollapsedSpillway", OnlineQuestsBatchTwentySixCatalog.AreaTheDamTheBreach.IdentifierTag);
        Assert.Equal(1348038343, OnlineQuestsBatchTwentySixCatalog.AreaTheDamTheBreach.AssetId);
        Assert.Equal("Online.Quest.Area.Dam.ResearchCenter", OnlineQuestsBatchTwentySixCatalog.AreaTheDamTestingAnnex.IdentifierTag);
        Assert.Equal("Online.Quest.Area.Dam.ResearchCenter.LockedRoomA", OnlineQuestsBatchTwentySixCatalog.AreaTheDamTestingAnnexLockedRoomA.IdentifierTag);
        Assert.Equal("Online.Quest.Area.Dam.ResearchCenter.LockedRoomB", OnlineQuestsBatchTwentySixCatalog.AreaTheDamTestingAnnexLockedRoomB.IdentifierTag);
        Assert.Equal("Online.Quest.Area.Dam.SpilwayGates", OnlineQuestsBatchTwentySixCatalog.AreaTheDamSpilwayGates.IdentifierTag);
        Assert.Equal("Online.Quest.Area.Dam.SpillwayGates", OnlineQuestsBatchTwentySixCatalog.AreaTheDamSpillwayGates.IdentifierTag);
        Assert.Equal("Online.Quest.Area.Dam.FloodspillIntake", OnlineQuestsBatchTwentySixCatalog.AreaTheDamSwampFloodSpillIntake.IdentifierTag);
    }

    [Fact]
    public void Areas_KeepFirstAndLastCookedAssetIds()
    {
        Assert.Equal(-338254251, OnlineQuestsBatchTwentySixCatalog.AreaTheDamWaterControlBuildingLockedRoom.AssetId);
        Assert.Equal(772457118, OnlineQuestsBatchTwentySixCatalog.AreaTheDamMaintenance.AssetId);
    }
}
