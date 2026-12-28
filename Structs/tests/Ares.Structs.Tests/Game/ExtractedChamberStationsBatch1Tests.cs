using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted ChamberStation definitions from <c>next-batch-chamber-stations-1.json</c> and explicit nulls.</summary>
public sealed class ExtractedChamberStationsBatch1Tests
{
    [Fact]
    public void All_contains_ten_distinct_stations_with_absent_fields_explicitly_null()
    {
        Assert.Equal(10, ExtractedChamberStationsBatch1.All.Length);
        Assert.Equal(10, ExtractedChamberStationsBatch1.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedChamberStationsBatch1.All.Select(item => item.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedChamberStationsBatch1.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedChamberStationsBatch1.All, item =>
        {
            Assert.Equal(16, item.ItemCategory);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.False(item.CanDrop);
            Assert.Equal(-7, item.PersistenceDataAssetImport);
            Assert.Equal(["Online.Item.ChamberStation", "Online.Release.Base", "Outpost.ItemType.Workbench"], item.Tags);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.Weight);
            Assert.Null(item.Purpose);
            Assert.Null(item.DialogueObjectTag);
            Assert.Null(item.InventoryItemTypeTags);
            Assert.Null(item.TrailingUnverifiedPayload);
            Assert.NotEmpty(item.QuestTags);
        });
    }

    [Fact]
    public void Station_families_match_extracted_quest_tags()
    {
        Assert.All(
            [
                ExtractedChamberStationsBatch1.ArmorBench01,
                ExtractedChamberStationsBatch1.ArmorBench02,
                ExtractedChamberStationsBatch1.ArmorBench03,
            ],
            item => Assert.Equal(["Quest.Groups.ChamberStations.ArmorBench"], item.QuestTags));

        Assert.All(
            [
                ExtractedChamberStationsBatch1.AssemblyStation01,
                ExtractedChamberStationsBatch1.AssemblyStation02,
                ExtractedChamberStationsBatch1.AssemblyStation03,
            ],
            item => Assert.Equal(["Quest.Groups.ChamberStations.AssemblyStation"], item.QuestTags));

        Assert.All(
            [
                ExtractedChamberStationsBatch1.ExplosiveBench01,
                ExtractedChamberStationsBatch1.ExplosiveBench02,
                ExtractedChamberStationsBatch1.ExplosiveBench03,
            ],
            item => Assert.Equal(["Quest.Groups.ChamberStations.ExplosiveBench"], item.QuestTags));

        Assert.Equal(["Quest.Groups.ChamberStations.UtilityBench"], ExtractedChamberStationsBatch1.ItemBench01.QuestTags);
    }
}
