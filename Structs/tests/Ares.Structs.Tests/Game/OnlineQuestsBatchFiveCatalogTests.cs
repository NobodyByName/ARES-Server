using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="OnlineQuestsBatchFiveCatalog"/>.
/// </summary>
public sealed class OnlineQuestsBatchFiveCatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFiveUniqueQuestAreas()
    {
        ImmutableArray<OnlineQuestBatchFiveDefinition> all = OnlineQuestsBatchFiveCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(q => q.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(q => q.AssetId).Distinct().Count());
        Assert.Equal(25, all.Select(q => q.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.All(all, q => Assert.StartsWith("/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_", q.DataAssetPackage, StringComparison.Ordinal));
    }

    [Fact]
    public void RepresentativeQuestAreas_PreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.Equal("Online.Quest.Area.Spaceport.Bunker.PowerRoom", OnlineQuestsBatchFiveCatalog.AreaSpaceport_HiddenBunker_PowerRoom.IdentifierTag);
        Assert.Equal(1356014067, OnlineQuestsBatchFiveCatalog.AreaSpaceport_HiddenBunker_PowerRoom.AssetId);
        Assert.Equal("Online.Quest.Area.RivenTides.Hotel.YoungCelestesRoom", OnlineQuestsBatchFiveCatalog.AreaRivenTides_YoungCelestes_Room.IdentifierTag);
        Assert.Equal("Online.Quest.Area.RivenTides.YoungCeleste.AntennaCouch", OnlineQuestsBatchFiveCatalog.AreaRivenTides_YoungCelestes_Antenna.IdentifierTag);
        Assert.Equal("Online.Quest.Area.Skybucket.FindPrototype.Spaceport", OnlineQuestsBatchFiveCatalog.AreaGondolaPrototype_Spaceport.IdentifierTag);
        Assert.Equal(174972867, OnlineQuestsBatchFiveCatalog.AreaFrozenTrails_Village_CentralStation.AssetId);
    }
}
