using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchSevenDefinitionsTests
{
    [Fact]
    public void Catalog_contains_the_ten_extracted_salvage_items()
    {
        Assert.Equal(10, SalvageBatchSevenDefinitions.Items.Count);
        Assert.Equal(10, SalvageBatchSevenDefinitions.ByTechnicalName.Count);

        string[] expectedNames =
        [
            "DartBoard_01",
            "DeadFlowerBouquet_01",
            "DeskLamp",
            "DivingGoggles_01",
            "DuctTape",
            "ElectricalComponents",
            "ElephantObelisk",
            "EpicAscensionModule",
            "EquatorialSundial",
            "Event_Item_Candleberries",
        ];

        foreach (string name in expectedNames)
        {
            SalvageBatchSevenItemDefinition item = Assert.Contains(name, SalvageBatchSevenDefinitions.ByTechnicalName);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.CanDrop);
            Assert.False(string.IsNullOrWhiteSpace(item.ItemClass));
            Assert.False(string.IsNullOrWhiteSpace(item.DialogueObjectTag));
            Assert.NotEmpty(item.InventoryItemTypeTags);
            Assert.NotEmpty(item.Tags);
            Assert.NotEmpty(item.DropTags);
        }
    }

    [Fact]
    public void Absent_fields_and_event_item_category_match_extraction()
    {
        SalvageBatchSevenItemDefinition deskLamp = SalvageBatchSevenDefinitions.ByTechnicalName["DeskLamp"];
        Assert.Null(deskLamp.Weight);
        Assert.Null(deskLamp.MaxStackCount);
        Assert.Equal(14, deskLamp.ItemCategory);
        Assert.Equal(12, deskLamp.Purpose);
        Assert.Equal("DialogueBucketParameter.Item.DeskLamp", deskLamp.DialogueObjectTag);

        SalvageBatchSevenItemDefinition elephantObelisk = SalvageBatchSevenDefinitions.ByTechnicalName["ElephantObelisk"];
        Assert.Equal(0.5, elephantObelisk.Weight);
        Assert.Null(elephantObelisk.MaxStackCount);
        Assert.Equal(["Online.Release.1.33", "FE.Actors.RaiderDen.Item.Shelf.Overflow", "ItemSize.Medium"], elephantObelisk.Tags);

        SalvageBatchSevenItemDefinition epicModule = SalvageBatchSevenDefinitions.ByTechnicalName["EpicAscensionModule"];
        Assert.Equal(0.5, epicModule.Weight);
        Assert.Null(epicModule.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item.AmplificationModuleMKIV", epicModule.DialogueObjectTag);

        SalvageBatchSevenItemDefinition candleberries = SalvageBatchSevenDefinitions.ByTechnicalName["Event_Item_Candleberries"];
        Assert.Equal(0.5, candleberries.Weight);
        Assert.Equal(10, candleberries.MaxStackCount);
        Assert.Equal(2, candleberries.ItemCategory);
        Assert.Null(candleberries.Purpose);
        Assert.Equal(["Inventory.ItemType.Consumable", "Inventory.ItemType.Improvised"], candleberries.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.1.7"], candleberries.Tags);
    }

    [Fact]
    public void Remaining_salvage_items_match_extraction()
    {
        SalvageBatchSevenItemDefinition dartBoard = SalvageBatchSevenDefinitions.ByTechnicalName["DartBoard_01"];
        Assert.Equal(1, dartBoard.Weight);
        Assert.Equal(3, dartBoard.MaxStackCount);
        Assert.Equal(14, dartBoard.ItemCategory);
        Assert.Equal(12, dartBoard.Purpose);

        SalvageBatchSevenItemDefinition deadFlowers = SalvageBatchSevenDefinitions.ByTechnicalName["DeadFlowerBouquet_01"];
        Assert.Equal(0.5, deadFlowers.Weight);
        Assert.Equal(5, deadFlowers.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item.DeadFlowers", deadFlowers.DialogueObjectTag);

        SalvageBatchSevenItemDefinition divingGoggles = SalvageBatchSevenDefinitions.ByTechnicalName["DivingGoggles_01"];
        Assert.Equal(2, divingGoggles.Weight);
        Assert.Equal(3, divingGoggles.MaxStackCount);
        Assert.Equal(["Inventory.ItemType.Misc"], divingGoggles.InventoryItemTypeTags);

        SalvageBatchSevenItemDefinition ductTape = SalvageBatchSevenDefinitions.ByTechnicalName["DuctTape"];
        Assert.Equal(0.25, ductTape.Weight);
        Assert.Equal(15, ductTape.MaxStackCount);

        SalvageBatchSevenItemDefinition electrical = SalvageBatchSevenDefinitions.ByTechnicalName["ElectricalComponents"];
        Assert.Equal(0.5, electrical.Weight);
        Assert.Equal(10, electrical.MaxStackCount);

        SalvageBatchSevenItemDefinition sundial = SalvageBatchSevenDefinitions.ByTechnicalName["EquatorialSundial"];
        Assert.Equal(0.5, sundial.Weight);
        Assert.Equal(3, sundial.MaxStackCount);
        Assert.Equal(["Online.Release.1.33", "FE.Actors.RaiderDen.Item.Shelf", "ItemSize.Large"], sundial.Tags);
    }
}
