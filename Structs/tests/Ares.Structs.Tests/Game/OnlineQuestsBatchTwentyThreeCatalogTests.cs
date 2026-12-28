using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="OnlineQuestsBatchTwentyThreeCatalog"/>.
/// </summary>
public sealed class OnlineQuestsBatchTwentyThreeCatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFiveUniqueQuestAreasWithNullAbsentFields()
    {
        ImmutableArray<OnlineQuestBatchTwentyThreeDefinition> all = OnlineQuestsBatchTwentyThreeCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(q => q.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.AssetId).Distinct().Count());
        Assert.Equal(25, all.Count(q => q.Name is null));
        Assert.Equal(25, all.Count(q => q.LimitInteractionToQuestHavers is null));
    }

    [Fact]
    public void RepresentativeQuestAreas_PreserveExactTagsAndAssetIds()
    {
        Assert.Equal("Location.POI.Spaceport", OnlineQuestsBatchTwentyThreeCatalog.AreaSpaceport.IdentifierTag);
        Assert.Equal(-77040171, OnlineQuestsBatchTwentyThreeCatalog.AreaSpaceport.AssetId);
        Assert.Equal(
            "Online.Quest.Area.Spaceport.FacilitySupport.ContainerStorage.LockedRoom",
            OnlineQuestsBatchTwentyThreeCatalog.AreaSpaceportContainerStorageLockedRoom.IdentifierTag);
        Assert.Equal(-1120699699, OnlineQuestsBatchTwentyThreeCatalog.AreaSpaceportContainerStorageLockedRoom.AssetId);
        Assert.Equal(358693580, OnlineQuestsBatchTwentyThreeCatalog.AreaBgResearchCenter.AssetId);
        Assert.Equal(-905244423, OnlineQuestsBatchTwentyThreeCatalog.AreaSpaceportControlTower.AssetId);
    }
}
