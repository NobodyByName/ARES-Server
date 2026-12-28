using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="OnlineQuestsBatch27Catalog"/>.
/// </summary>
public sealed class OnlineQuestsBatch27CatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFiveUniqueQuestAreas()
    {
        ImmutableArray<OnlineQuestBatch27Definition> all = OnlineQuestsBatch27Catalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(q => q.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.AssetId).Distinct().Count());
        Assert.Equal(25, all.Select(q => q.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.All(all, q => Assert.StartsWith("/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_", q.DataAssetPackage, StringComparison.Ordinal));
    }

    [Fact]
    public void RepresentativeQuestAreas_PreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.Equal("Location.POI.Spaceport.Building.ControlTower", OnlineQuestsBatch27Catalog.SpaceportControlTowerTopLocation.IdentifierTag);
        Assert.Equal(582605404, OnlineQuestsBatch27Catalog.SpaceportControlTowerTopLocation.AssetId);
        Assert.Equal("Online.Quest.Area.Spaceport.ControlTower.Top", OnlineQuestsBatch27Catalog.SpaceportControlTowerTopArea.IdentifierTag);
        Assert.Equal(-1409140787, OnlineQuestsBatch27Catalog.SpaceportControlTowerTopArea.AssetId);
        Assert.Equal("Location.POI.Building.Tower.LaunchTowers", OnlineQuestsBatch27Catalog.SpaceportLaunchTowers.IdentifierTag);
        Assert.Equal(1633835086, OnlineQuestsBatch27Catalog.SpaceportLaunchTowers.AssetId);
        Assert.Equal("Online.Quest.Area.Spaceport.ArrivalBuilding.MedicalBay", OnlineQuestsBatch27Catalog.SpaceportMedicalBay.IdentifierTag);
        Assert.Equal(-612039539, OnlineQuestsBatch27Catalog.SpaceportMedicalBay.AssetId);
    }
}
