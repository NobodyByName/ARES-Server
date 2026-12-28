using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="UiQuestAreasBatch3Catalog"/>.
/// </summary>
public sealed class UiQuestAreasBatch3CatalogTests
{
    [Fact]
    public void AllQuestAreas_ContainsTwentyFiveEntriesWithNullUndecodedFields()
    {
        ImmutableArray<UiQuestAreasBatch3Definition> entries = UiQuestAreasBatch3Catalog.AllQuestAreas;

        Assert.Equal(25, entries.Length);
        Assert.Equal(25, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (UiQuestAreasBatch3Definition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/UI/QuestAreas/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.OuterMetaDataAssetProperties);
            Assert.Equal("UIQuestAreaMetaDataItem_0", entry.ItemExportName);
            Assert.Null(entry.WorldQuestDataAsset);
            Assert.Equal(entry.PoiName.Namespace, entry.PoiDescription.Namespace);
            Assert.Equal(entry.PoiName.Key, entry.PoiDescription.Key);
            Assert.Null(entry.PoiName.Source);
            Assert.Null(entry.PoiDescription.Source);
        }
    }

    [Fact]
    public void AllQuestAreas_MatchesThreeStringTableNamespaces()
    {
        ImmutableArray<UiQuestAreasBatch3Definition> entries = UiQuestAreasBatch3Catalog.AllQuestAreas;

        Assert.Equal(11, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_Location.ST_Location"));
        Assert.Equal(8, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail"));
        Assert.Equal(6, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_Quests.ST_Quests"));
    }

    [Fact]
    public void NotableQuestAreas_PreserveVerbatimKeys()
    {
        ImmutableArray<UiQuestAreasBatch3Definition> entries = UiQuestAreasBatch3Catalog.AllQuestAreas;

        Assert.Equal("ID_LOCATION_ENELICABULDING", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_EnelicaBuildings").PoiName.Key);
        Assert.Equal("ID_LOCATION_DAM_FORMICAIOUTPOST", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_FormiciaOutpost").PoiName.Key);
        Assert.Equal("ID_LOCATION_DAM_CONTROLLEDACCESSZONE", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_Dam_PowerControl").PoiName.Key);
        UiQuestAreasBatch3Definition buriedFrigate = entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_FrigateVolume_BuriedCity");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", buriedFrigate.PoiName.Namespace);
        Assert.Equal("ID_LOCATION_BURIEDCITY", buriedFrigate.PoiName.Key);
        Assert.Equal("ID_LOCATIONS_FROZENTRAIL_FLASHFREEZE_ROOM", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_FrozenTrails_EmergencyShelter").PoiName.Key);
    }
}
