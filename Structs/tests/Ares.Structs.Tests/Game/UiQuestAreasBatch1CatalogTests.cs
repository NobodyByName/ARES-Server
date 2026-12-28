using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="UiQuestAreasBatch1Catalog"/>.
/// </summary>
public sealed class UiQuestAreasBatch1CatalogTests
{
    [Fact]
    public void AllQuestAreas_ContainsTwentyFiveEntriesWithNullUndecodedFields()
    {
        ImmutableArray<UiQuestAreasBatch1Definition> entries = UiQuestAreasBatch1Catalog.AllQuestAreas;

        Assert.Equal(25, entries.Length);
        Assert.Equal(25, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (UiQuestAreasBatch1Definition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/UI/QuestAreas/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.OuterMetaDataAssetProperties);
            Assert.Equal("UIQuestAreaMetaDataItem_0", entry.ItemExportName);
            Assert.Null(entry.WorldQuestDataAsset);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", entry.PoiName.Namespace);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", entry.PoiDescription.Namespace);
            Assert.Null(entry.PoiName.Source);
            Assert.Null(entry.PoiDescription.Source);
        }
    }

    [Fact]
    public void AnyMap_PreservesDistinctPoiNameAndDescriptionKeys()
    {
        UiQuestAreasBatch1Definition anyMap = UiQuestAreasBatch1Catalog.AllQuestAreas.Single(e => e.Name == "DA_UIMetaData_QuestArea_AnyMap");

        Assert.Equal("ID_MAP_ANY_MAP", anyMap.PoiName.Key);
        Assert.Equal("ID_LOCATION_ANY_MAP", anyMap.PoiDescription.Key);
        Assert.Equal(1, UiQuestAreasBatch1Catalog.AllQuestAreas.Count(e => e.PoiName.Key != e.PoiDescription.Key));
    }

    [Fact]
    public void NotableQuestAreas_PreserveVerbatimKeys()
    {
        ImmutableArray<UiQuestAreasBatch1Definition> entries = UiQuestAreasBatch1Catalog.AllQuestAreas;

        Assert.Equal("ID_LOCATION_SPACEPORT_BILGUUNS_HIDEOUT", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_Bilguns_RaiderCamp").PoiName.Key);
        Assert.Equal("ID_LOCATION_BLUEGATE_DECIMARE", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_BlueGate").PoiName.Key);
        Assert.Equal("ID_LOCATION_BLUEGATE_BUNKER_MAINTENANCE", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_BlueGate_TheCleanDream").PoiName.Key);
        Assert.Equal("ID_LOCATION_BURIEDCITY_APARTMENTBUILDINGA2", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_BuriedCity_BarricadedRoom").PoiName.Key);
        Assert.Equal("ID_LOCATION_BURIEDCITY_PARKING", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_BuriedCity_BreachableParkingGarage").PoiName.Key);
    }
}
