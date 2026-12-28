using Ares.Structs.Game.UI;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (50 exports) from <c>next-batch-ui-questareas-8.json</c> and explicit nulls.</summary>
public sealed class UiQuestAreasBatch8CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_and_explicit_nulls()
    {
        Assert.Equal(25, UiQuestAreasBatch8Catalog.Entries.Length);
        Assert.Equal(7, UiQuestAreasBatch8Catalog.Entries.Count(static e => e.Name.Contains("_Spaceport_", StringComparison.Ordinal)));
        Assert.Equal(18, UiQuestAreasBatch8Catalog.Entries.Count(static e => e.Name.Contains("_TheDam", StringComparison.Ordinal)));
        Assert.All(UiQuestAreasBatch8Catalog.Entries, static e =>
        {
            Assert.Null(e.UndecodedPrimaryMetaData);
            Assert.Equal(-11, e.WorldQuestDataAssetImport);
            Assert.Null(e.WorldQuestDataAssetPath);
            Assert.Null(e.PoiNameSource);
            Assert.Null(e.PoiDescriptionSource);
        });
    }

    [Fact]
    public void Verbatim_sub_export_names_and_localization_keys_match_extracted_json()
    {
        UiQuestAreasBatch8Entry controlTower = UiQuestAreasBatch8Catalog.Entries
            .Single(static e => e.Name == "DA_UIMetaData_QuestArea_POI_TheDam_ControlTowerTop");
        Assert.Equal("UIQuestAreaMetaDataItem_13", controlTower.SubExportName);
        Assert.Equal("ID_LOCATION_DAM_CONTROLTOWERTOP", controlTower.PoiNameKey);

        UiQuestAreasBatch8Entry theDam = UiQuestAreasBatch8Catalog.Entries
            .Single(static e => e.Name == "DA_UIMetaData_QuestArea_POI_TheDam");
        Assert.Equal("UIQuestAreaMetaDataItem_3", theDam.SubExportName);
        Assert.Equal("ID_LOCATION_ALCANTARA", theDam.PoiNameKey);
        Assert.Equal("ID_LOCATION_ALCANTARA", theDam.PoiDescriptionKey);
    }
}
