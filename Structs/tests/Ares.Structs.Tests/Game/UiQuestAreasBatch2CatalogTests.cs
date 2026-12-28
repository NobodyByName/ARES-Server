using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="UiQuestAreasBatch2Catalog"/>.
/// </summary>
public sealed class UiQuestAreasBatch2CatalogTests
{
    [Fact]
    public void AllQuestAreas_ContainsTwentyFiveEntriesWithNullUndecodedFields()
    {
        ImmutableArray<UiQuestAreasBatch2Definition> entries = UiQuestAreasBatch2Catalog.AllQuestAreas;

        Assert.Equal(25, entries.Length);
        Assert.Equal(25, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (UiQuestAreasBatch2Definition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/UI/QuestAreas/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.OuterMetaDataAssetProperties);
            Assert.StartsWith("UIQuestAreaMetaDataItem_", entry.ItemExportName, StringComparison.Ordinal);
            Assert.Null(entry.WorldQuestDataAsset);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", entry.PoiName.Namespace);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", entry.PoiDescription.Namespace);
            Assert.Equal(entry.PoiName.Key, entry.PoiDescription.Key);
            Assert.Null(entry.PoiName.Source);
            Assert.Null(entry.PoiDescription.Source);
        }
    }

    [Fact]
    public void NotableBuriedCityQuestAreas_PreserveVerbatimKeys()
    {
        ImmutableArray<UiQuestAreasBatch2Definition> entries = UiQuestAreasBatch2Catalog.AllQuestAreas;

        Assert.Equal("ID_LOCATION_BURIEDCITY_BLOCK_SANTAMARIA", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_BuriedCity_DiggingUpDirt").PoiName.Key);
        Assert.Equal("ID_LOCATION_BURIEDCITY_BLOCK_REDTOWER", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_BuriedCity_EastMainTower").PoiName.Key);
        Assert.Equal("ID_LOCATION_FLOODED_SOLAR_PANELS", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_BuriedCity_FloodedSunCells").PoiName.Key);
        Assert.Equal("ID_LOCATION_ARBUSTO_FARMACIA", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_BuriedCity_PiazzaArbusto_Pharmacy").PoiName.Key);
        Assert.Equal("ID_LOCATION_SECLUDED_ROOF_TERRACE", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_BuriedCity_SoakingUpTheSun").PoiName.Key);
        Assert.Equal("ID_LOCATION_BURIED_CITY_SPACE_TRAVEL_LOCKED_ROOM", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_BuriedCity_SpaceTravel_LockedRoom").PoiName.Key);
    }
}
