using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="UiQuestAreasBatch9Catalog"/>.
/// </summary>
public sealed class UiQuestAreasBatch9CatalogTests
{
    [Fact]
    public void AllQuestAreas_ContainsTwentyFiveEntriesUnderLocationNamespaceWithNullUndecodedFields()
    {
        ImmutableArray<UiQuestAreasBatch9Definition> entries = UiQuestAreasBatch9Catalog.AllQuestAreas;

        Assert.Equal(25, entries.Length);
        Assert.Equal(25, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (UiQuestAreasBatch9Definition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/UI/QuestAreas/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.OuterMetaDataAssetProperties);
            Assert.Equal("UIQuestAreaMetaDataItem_0", entry.ItemExportName);
            Assert.Null(entry.WorldQuestDataAsset);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", entry.PoiName.Namespace);
            Assert.Null(entry.PoiName.Source);
            if (entry.PoiDescription is not null)
            {
                Assert.Null(entry.PoiDescription.Source);
                Assert.Equal(entry.PoiName.Namespace, entry.PoiDescription.Namespace);
                Assert.Equal(entry.PoiName.Key, entry.PoiDescription.Key);
            }
        }
    }

    [Fact]
    public void ResearchStationAndNotableEntries_PreserveVerbatimValues()
    {
        ImmutableArray<UiQuestAreasBatch9Definition> entries = UiQuestAreasBatch9Catalog.AllQuestAreas;

        UiQuestAreasBatch9Definition researchStation = entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_TheDam_ResearchStation");
        Assert.Equal("ID_LOCATION_DAM_THEDAMRESEARCHSTATION", researchStation.PoiName.Key);
        Assert.Null(researchStation.PoiDescription);

        Assert.Equal("ID_LOCATION_DAM_SPILLWAYGATES", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_TheDam_SpillwayGates").PoiName.Key);
        Assert.Equal("ID_LOCATION_DAM_SPILLWAYGATES", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_TheDam_SpilwayGates").PoiName.Key);
        Assert.Equal("ID_LOCATION_DAM_TESTINGANNEX", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_TheDam_ResearchCenter").PoiName.Key);
        Assert.Equal("ID_LOCATION_DAM_TESTINGANNEXMONITORROOM1", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_TheDam_TestingAnnex_Monitoringroom1").PoiName.Key);
        Assert.Equal("ID_LOCATION_DAM_BARONHUSK", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_TheDam_WasabiWreckage").PoiName.Key);
    }
}
