using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchTwentyTwoCatalogTests
{
    [Fact]
    public void Catalog_contains_the_ten_extracted_quest_salvage_items()
    {
        Assert.Equal(10, SalvageBatchTwentyTwoCatalog.Items.Count);
        Assert.Equal(10, SalvageBatchTwentyTwoCatalog.ByTechnicalName.Count);

        string[] expectedNames =
        [
            "Quest_Official_Shutdown_Documentation",
            "Quest_OldMarket_Card",
            "Quest_OldReport",
            "Quest_Plant",
            "Quest_PreciousCargo",
            "Quest_PrecisionGimbal",
            "Quest_RaiderFlag",
            "Quest_RareBooks",
            "Quest_RecordingTape",
            "Quest_ScoutPatrol_Note",
        ];

        foreach (string name in expectedNames)
        {
            SalvageBatchTwentyTwoItemDefinition item = Assert.Contains(name, SalvageBatchTwentyTwoCatalog.ByTechnicalName);
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.MaxStackCount);
            Assert.Null(item.DropTags);
            Assert.Equal(["Inventory.ItemType.Misc.Trinket"], item.InventoryItemTypeTags);
            Assert.False(string.IsNullOrWhiteSpace(item.ItemClass));
            Assert.False(string.IsNullOrWhiteSpace(item.DialogueObjectTag));
            Assert.NotEmpty(item.Tags);
        }
    }

    [Fact]
    public void Non_droppable_items_and_absent_weights_match_extraction()
    {
        string[] nonDroppable =
        [
            "Quest_Official_Shutdown_Documentation",
            "Quest_PreciousCargo",
            "Quest_RareBooks",
            "Quest_ScoutPatrol_Note",
        ];

        foreach (string name in nonDroppable)
        {
            Assert.False(SalvageBatchTwentyTwoCatalog.ByTechnicalName[name].CanDrop);
        }

        string[] nullCanDrop =
        [
            "Quest_OldMarket_Card",
            "Quest_OldReport",
            "Quest_Plant",
            "Quest_PrecisionGimbal",
            "Quest_RaiderFlag",
            "Quest_RecordingTape",
        ];

        foreach (string name in nullCanDrop)
        {
            Assert.Null(SalvageBatchTwentyTwoCatalog.ByTechnicalName[name].CanDrop);
        }

        Assert.Null(SalvageBatchTwentyTwoCatalog.ByTechnicalName["Quest_Plant"].Weight);
        Assert.Null(SalvageBatchTwentyTwoCatalog.ByTechnicalName["Quest_RaiderFlag"].Weight);
        Assert.Null(SalvageBatchTwentyTwoCatalog.ByTechnicalName["Quest_RareBooks"].Weight);
    }

    [Fact]
    public void Present_weights_and_tags_match_extraction()
    {
        string[] halfWeight =
        [
            "Quest_Official_Shutdown_Documentation",
            "Quest_OldMarket_Card",
            "Quest_OldReport",
            "Quest_PreciousCargo",
            "Quest_PrecisionGimbal",
            "Quest_RecordingTape",
            "Quest_ScoutPatrol_Note",
        ];

        foreach (string name in halfWeight)
        {
            Assert.Equal(0.5, SalvageBatchTwentyTwoCatalog.ByTechnicalName[name].Weight);
        }

        Assert.Equal(["Online.Release.2.0"], SalvageBatchTwentyTwoCatalog.ByTechnicalName["Quest_PreciousCargo"].Tags);
        Assert.Equal("DialogueBucketParameter.Item.ProjectPathosEmpathyCore", SalvageBatchTwentyTwoCatalog.ByTechnicalName["Quest_PreciousCargo"].DialogueObjectTag);
        Assert.Equal(["Online.Release.1.1", "Item.Flag.QuestSpecific"], SalvageBatchTwentyTwoCatalog.ByTechnicalName["Quest_RareBooks"].Tags);
    }
}
