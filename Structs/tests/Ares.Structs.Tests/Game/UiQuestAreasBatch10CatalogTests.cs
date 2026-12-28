using Ares.Structs.Game.UI;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (50 exports) from <c>next-batch-ui-questareas-10.json</c> and explicit nulls.</summary>
public sealed class UiQuestAreasBatch10CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_entries_and_explicit_nulls()
    {
        Assert.Equal(25, UiQuestAreasBatch10Catalog.Entries.Length);
        Assert.Equal(15, UiQuestAreasBatch10Catalog.Entries.Count(static e => e.PoiNameNamespace == "/Game/Pioneer/UI/Localization/ST_Location.ST_Location"));
        Assert.Equal(10, UiQuestAreasBatch10Catalog.Entries.Count(static e => e.PoiNameNamespace == "/Game/Pioneer/UI/Localization/ST_Location_RivenTides.ST_Location_RivenTides"));
        foreach (UiQuestAreasBatch10Entry e in UiQuestAreasBatch10Catalog.Entries)
        {
            Assert.Null(e.UndecodedPrimaryMetaData);
            Assert.Null(e.WorldQuestDataAssetPath);
            Assert.Null(e.PoiNameSource);
            Assert.Null(e.PoiDescriptionSource);
        }
    }

    [Fact]
    public void Outliers_and_sub_export_names_match_extracted_json()
    {
        UiQuestAreasBatch10Entry hotel = UiQuestAreasBatch10Catalog.Entries
            .Single(static e => e.Name == "DA_UIMetaData_QuestArea_RivenTides_Hotel");
        Assert.Equal(-13, hotel.WorldQuestDataAssetImport);
        Assert.Equal("ID_LOCATION_RIVENTIDES_HOTEL", hotel.PoiNameKey);
        Assert.Equal("ID_TOOLTIP_RIVENTIDES_HOTEL", hotel.PoiDescriptionKey);
        Assert.Equal(24, UiQuestAreasBatch10Catalog.Entries.Count(static e => e.WorldQuestDataAssetImport == -11));

        UiQuestAreasBatch10Entry waterControl = UiQuestAreasBatch10Catalog.Entries
            .Single(static e => e.Name == "DA_UIMetaData_QuestArea_POI_TheDam_WaterControlBuilding_Control");
        Assert.Equal("UIQuestAreaMetaDataItem_6", waterControl.SubExportName);
        Assert.Equal("ID_LOCATION_DAM_WATERTREATMENT_MAIN", waterControl.PoiNameKey);
    }
}
