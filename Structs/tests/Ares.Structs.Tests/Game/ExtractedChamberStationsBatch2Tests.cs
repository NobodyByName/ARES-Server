using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted ChamberStation definitions from <c>next-batch-chamber-stations-2.json</c> and explicit nulls.</summary>
public sealed class ExtractedChamberStationsBatch2Tests
{
    [Fact]
    public void All_contains_ten_distinct_stations_with_absent_fields_explicitly_null()
    {
        Assert.Equal(10, ExtractedChamberStationsBatch2.All.Length);
        Assert.Equal(10, ExtractedChamberStationsBatch2.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedChamberStationsBatch2.All.Select(item => item.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedChamberStationsBatch2.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedChamberStationsBatch2.All, item =>
        {
            Assert.Equal(16, item.ItemCategory);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.False(item.CanDrop);
            Assert.Equal(-7, item.PersistenceDataAssetImport);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.Weight);
            Assert.Null(item.Purpose);
            Assert.Null(item.DialogueObjectTag);
            Assert.Null(item.InventoryItemTypeTags);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Base_release_station_families_match_extracted_tags_and_quest_tags()
    {
        ExtractedChamberStationBatch2Definition[] utilityBenches =
        [
            ExtractedChamberStationsBatch2.ItemBench02,
            ExtractedChamberStationsBatch2.ItemBench03,
        ];
        Assert.All(utilityBenches, item =>
        {
            Assert.Equal(["Online.Item.ChamberStation", "Online.Release.Base", "Outpost.ItemType.Workbench"], item.Tags);
            Assert.NotNull(item.QuestTags);
            Assert.Equal(["Quest.Groups.ChamberStations.UtilityBench"], item.QuestTags.Value);
        });

        ExtractedChamberStationBatch2Definition[] medStations =
        [
            ExtractedChamberStationsBatch2.PotionStation01,
            ExtractedChamberStationsBatch2.PotionStation02,
            ExtractedChamberStationsBatch2.PotionStation03,
        ];
        Assert.All(medStations, item =>
        {
            Assert.Equal(["Online.Item.ChamberStation", "Online.Release.Base", "Outpost.ItemType.Workbench"], item.Tags);
            Assert.NotNull(item.QuestTags);
            Assert.Equal(["Quest.Groups.ChamberStations.MedStation"], item.QuestTags.Value);
        });

        ExtractedChamberStationBatch2Definition[] recycleStations =
        [
            ExtractedChamberStationsBatch2.RecycleStation01,
            ExtractedChamberStationsBatch2.RecycleStation02,
            ExtractedChamberStationsBatch2.RecycleStation03,
        ];
        Assert.All(recycleStations, item =>
        {
            Assert.Equal(["Online.Item.ChamberStation", "Online.Release.Base", "Outpost.ItemType.Workbench"], item.Tags);
            Assert.NotNull(item.QuestTags);
            Assert.Equal(["Quest.Groups.ChamberStations.RecycleStation"], item.QuestTags.Value);
        });
    }

    [Fact]
    public void Research_stations_match_release_20_tags_and_leave_quest_tags_null()
    {
        ExtractedChamberStationBatch2Definition[] researchStations =
        [
            ExtractedChamberStationsBatch2.ResearchStation01,
            ExtractedChamberStationsBatch2.ResearchStation02,
        ];

        Assert.All(researchStations, item =>
        {
            Assert.Equal(["Online.Item.ChamberStation", "Outpost.ItemType.Workbench", "Online.Release.2.0"], item.Tags);
            Assert.Null(item.QuestTags);
        });
    }
}
