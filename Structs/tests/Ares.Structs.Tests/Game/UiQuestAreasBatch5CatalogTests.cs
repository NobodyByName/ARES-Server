using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="UiQuestAreasBatch5Catalog"/>.
/// </summary>
public sealed class UiQuestAreasBatch5CatalogTests
{
    [Fact]
    public void AllQuestAreas_ContainsTwentyFiveEntriesWithNullUndecodedFields()
    {
        ImmutableArray<UiQuestAreasBatch5Definition> entries = UiQuestAreasBatch5Catalog.AllQuestAreas;

        Assert.Equal(25, entries.Length);
        Assert.Equal(25, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (UiQuestAreasBatch5Definition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/UI/QuestAreas/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.OuterMetaDataAssetProperties);
            Assert.Equal("UIQuestAreaMetaDataItem_0", entry.ItemExportName);
            Assert.Null(entry.WorldQuestDataAsset);
            Assert.Null(entry.PoiName.Source);
            if (entry.PoiDescription is not null)
            {
                Assert.Null(entry.PoiDescription.Source);
            }
        }
    }

    [Fact]
    public void AllQuestAreas_MatchesFiveStringTableNamespaces()
    {
        ImmutableArray<UiQuestAreasBatch5Definition> entries = UiQuestAreasBatch5Catalog.AllQuestAreas;

        Assert.Equal(21, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_Location.ST_Location"));
        Assert.Equal(1, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail"));
        Assert.Equal(1, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_Location_RivenTides.ST_Location_RivenTides"));
        Assert.Equal(1, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_QuestInteractions.ST_QuestInteractions"));
        Assert.Equal(1, entries.Count(e => e.PoiName.Namespace == "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects"));
    }

    [Fact]
    public void HarvesterAndNotableEntries_PreserveVerbatimValues()
    {
        ImmutableArray<UiQuestAreasBatch5Definition> entries = UiQuestAreasBatch5Catalog.AllQuestAreas;

        UiQuestAreasBatch5Definition harvester = entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_Harvester");
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects", harvester.PoiName.Namespace);
        Assert.Equal("ID_WORLDOBJECT_HARVESTER", harvester.PoiName.Key);
        Assert.Null(harvester.PoiDescription);

        Assert.Equal("ID_LOCATION_ALCANTARA_REDLAKE", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_GondolaPrototype_Dam").PoiName.Key);
        Assert.Equal("ID_LOCATION_ACERRA_PLAINS", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_GondolaPrototype_Spaceport").PoiName.Key);
        Assert.Equal("ID_LOCATION_BLUEGATE_MODDED_WRECK", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_BG_ModifiedWreck").PoiName.Key);
        Assert.Equal("ID_LOCATION_HOUSING_PROJECT_RESEARCH_CENTER", entries.Single(e => e.Name == "DA_UIMetaData_QuestArea_POI_BG_ResearchCenter").PoiName.Key);
    }
}
