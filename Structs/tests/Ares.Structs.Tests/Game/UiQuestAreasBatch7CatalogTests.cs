using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="UiQuestAreasBatch7Catalog"/>.
/// </summary>
public sealed class UiQuestAreasBatch7CatalogTests
{
    [Fact]
    public void AllQuestAreas_ContainsTwentyFiveEntriesWithNullUndecodedFields()
    {
        ImmutableArray<UiQuestAreasBatch7Definition> entries = UiQuestAreasBatch7Catalog.AllQuestAreas;

        Assert.Equal(25, entries.Length);
        Assert.Equal(25, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (UiQuestAreasBatch7Definition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/UI/QuestAreas/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.OuterMetaDataAssetProperties);
            Assert.Equal("UIQuestAreaMetaDataItem_0", entry.ItemExportName);
            Assert.Null(entry.WorldQuestDataAsset);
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
    public void AllQuestAreas_MatchesTwoStringTableNamespaces()
    {
        ImmutableArray<UiQuestAreasBatch7Definition> entries = UiQuestAreasBatch7Catalog.AllQuestAreas;

        Assert.Equal(20, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_Location.ST_Location"));
        Assert.Equal(5, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints"));
    }

    [Fact]
    public void OutsideWallsAndNotableEntries_PreserveVerbatimValues()
    {
        ImmutableArray<UiQuestAreasBatch7Definition> entries = UiQuestAreasBatch7Catalog.AllQuestAreas;

        UiQuestAreasBatch7Definition outsideWalls = entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_Spaceport_OutsideWalls");
        Assert.Equal("ID_LOCATION_ACERRA_SPACEPORT", outsideWalls.PoiName.Key);
        Assert.Null(outsideWalls.PoiDescription);

        Assert.Equal("ID_LOCATION_DAM_ELECTRICALSUBSTATION", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_Spaceport_ElectricalSubstation").PoiName.Key);
        Assert.Equal("ID_LOCATION_DAM_BARONHUSK", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_Spaceport_EncampmentWasabi_BaronHusk").PoiName.Key);
        Assert.Equal("ID_LOCATION_DAM_BARONHUSK", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_Spaceport_FuelPipeline_Baron").PoiName.Key);
        Assert.Equal("SPACEPORT_DEPARTURE_TITLE", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_Spaceport_Hatch").PoiName.Key);
        Assert.Equal("SPACEPORT_DEPARTURE_TITLE", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_Spaceport_HatchTunnels").PoiName.Key);
    }
}
