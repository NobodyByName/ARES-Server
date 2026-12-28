using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="UiQuestAreasBatch6Catalog"/>.
/// </summary>
public sealed class UiQuestAreasBatch6CatalogTests
{
    [Fact]
    public void AllQuestAreas_ContainsTwentyFiveEntriesWithNullUndecodedFields()
    {
        ImmutableArray<UiQuestAreasBatch6Definition> entries = UiQuestAreasBatch6Catalog.AllQuestAreas;

        Assert.Equal(25, entries.Length);
        Assert.Equal(25, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (UiQuestAreasBatch6Definition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/UI/QuestAreas/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.OuterMetaDataAssetProperties);
            Assert.Equal("UIQuestAreaMetaDataItem_0", entry.ItemExportName);
            Assert.Null(entry.WorldQuestDataAsset);
            Assert.Null(entry.PoiName.Source);
            Assert.NotNull(entry.PoiDescription);
            Assert.Null(entry.PoiDescription.Source);
            Assert.Equal(entry.PoiName.Namespace, entry.PoiDescription.Namespace);
            Assert.Equal(entry.PoiName.Key, entry.PoiDescription.Key);
        }
    }

    [Fact]
    public void AllQuestAreas_MatchesTwoStringTableNamespaces()
    {
        ImmutableArray<UiQuestAreasBatch6Definition> entries = UiQuestAreasBatch6Catalog.AllQuestAreas;

        Assert.Equal(24, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_Location.ST_Location"));
        Assert.Equal(1, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_Map.ST_Map"));
    }

    [Fact]
    public void NotableEntries_PreserveVerbatimValues()
    {
        ImmutableArray<UiQuestAreasBatch6Definition> entries = UiQuestAreasBatch6Catalog.AllQuestAreas;

        Assert.Equal("ID_LOCATION_DAM_RESEARCHLAB", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_BuriedCity_ResearchLab").PoiName.Key);
        Assert.Equal("ID_MARKER_FIELD_STATION", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_FieldDepot_DustOnTheWire").PoiName.Key);
        Assert.Equal("ID_LOCATION_SPACEPORT_CONTROLTOWER_B6", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_Spaceport_ControlTower").PoiName.Key);
        Assert.Equal("ID_LOCATION_SPACEPORT_CONTROLTOWER", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_Spaceport_ControlTowerTop").PoiName.Key);
        Assert.Equal("ID_LOCATION_SPACEPORT_TOWERTOP", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_Spaceport_ControlTower_Top").PoiName.Key);
    }
}
