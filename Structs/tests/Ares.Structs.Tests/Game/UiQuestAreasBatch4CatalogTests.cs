using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="UiQuestAreasBatch4Catalog"/>.
/// </summary>
public sealed class UiQuestAreasBatch4CatalogTests
{
    [Fact]
    public void AllQuestAreas_ContainsTwentyFiveEntriesWithNullUndecodedFields()
    {
        ImmutableArray<UiQuestAreasBatch4Definition> entries = UiQuestAreasBatch4Catalog.AllQuestAreas;

        Assert.Equal(25, entries.Length);
        Assert.Equal(25, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (UiQuestAreasBatch4Definition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/UI/QuestAreas/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.OuterMetaDataAssetProperties);
            Assert.Equal("UIQuestAreaMetaDataItem_0", entry.ItemExportName);
            Assert.Null(entry.WorldQuestDataAsset);
            Assert.Equal(entry.PoiName.Namespace, entry.PoiDescription.Namespace);
            Assert.Null(entry.PoiName.Source);
            Assert.Null(entry.PoiDescription.Source);
        }
    }

    [Fact]
    public void AllQuestAreas_MatchesTwoStringTableNamespaces()
    {
        ImmutableArray<UiQuestAreasBatch4Definition> entries = UiQuestAreasBatch4Catalog.AllQuestAreas;

        Assert.Equal(24, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail"));
        Assert.Equal(1, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_MapSelection.ST_MapSelection"));
    }

    [Fact]
    public void VillageOldTownAndNotableEntries_PreserveVerbatimKeys()
    {
        ImmutableArray<UiQuestAreasBatch4Definition> entries = UiQuestAreasBatch4Catalog.AllQuestAreas;

        UiQuestAreasBatch4Definition oldTown = entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_FrozenTrails_Village_OldTown");
        Assert.Equal("ID_LOCATIONS_FROZENTRAIL_OLDTOWN", oldTown.PoiName.Key);
        Assert.Equal("ID_LOCATION_FROZENTRAIL_OLDTOWN", oldTown.PoiDescription.Key);
        Assert.Equal(1, entries.Count(e => e.PoiName.Key != e.PoiDescription.Key));

        Assert.Equal("ID_LOCATION_FROZENTRAIL_NORTHERNTRACKS", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_FrozenTrails_NorthenTracks").PoiName.Key);
        Assert.Equal("ID_LOCATIONS_FROZENTRAIL_OLDHAMLET_ALT1", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_FrozenTrails_NorthenTracks_ResearcherLodgings").PoiName.Key);
        Assert.Equal("ID_LOCATION_FROZENTRAIL_RADIOTELESCOPE", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_FrozenTrails_RadioTower").PoiName.Key);
        Assert.Equal("ID_LOCATION_FROZENTRAIL_SOUTHERNROAD", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_FrozenTrails_SouthernPass").PoiName.Key);
        Assert.Equal("ID_MAPSELECTION_FROZENTRAIL_TITLE_ALT1", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_FrozenTrails_TrainTracks_South01").PoiName.Key);
    }
}
