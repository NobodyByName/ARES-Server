using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchThirtyOneCatalogTests
{
    [Fact]
    public void Catalog_contains_the_ten_extracted_trinket_salvage_items()
    {
        Assert.Equal(10, SalvageBatchThirtyOneCatalog.Items.Count);
        Assert.Equal(10, SalvageBatchThirtyOneCatalog.ByTechnicalName.Count);

        string[] expectedNames =
        [
            "Trinket_AirFreshener",
            "Trinket_BentClothesHanger",
            "Trinket_BlownFuses",
            "Trinket_BoatModel_A",
            "Trinket_BoatModel_A_02",
            "Trinket_BoatModel_B",
            "Trinket_BoatModel_B_02",
            "Trinket_BoatModel_C",
            "Trinket_BoatModel_C_02",
            "Trinket_BoatModel_D",
        ];

        foreach (string name in expectedNames)
        {
            SalvageBatchThirtyOneItemDefinition item = Assert.Contains(name, SalvageBatchThirtyOneCatalog.ByTechnicalName);
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(["Inventory.ItemType.Misc.Trinket"], item.InventoryItemTypeTags);
            Assert.False(string.IsNullOrWhiteSpace(item.ItemClass));
            Assert.False(string.IsNullOrWhiteSpace(item.DialogueObjectTag));
            Assert.NotEmpty(item.Tags);
        }
    }

    [Fact]
    public void Can_drop_and_max_stack_count_match_extraction()
    {
        string[] nonDroppable =
        [
            "Trinket_BentClothesHanger",
            "Trinket_BlownFuses",
            "Trinket_BoatModel_A",
            "Trinket_BoatModel_B",
            "Trinket_BoatModel_C",
            "Trinket_BoatModel_D",
        ];

        foreach (string name in nonDroppable)
        {
            Assert.False(SalvageBatchThirtyOneCatalog.ByTechnicalName[name].CanDrop);
        }

        string[] nullCanDrop =
        [
            "Trinket_AirFreshener",
            "Trinket_BoatModel_A_02",
            "Trinket_BoatModel_B_02",
            "Trinket_BoatModel_C_02",
        ];

        foreach (string name in nullCanDrop)
        {
            Assert.Null(SalvageBatchThirtyOneCatalog.ByTechnicalName[name].CanDrop);
        }

        Assert.Equal(5, SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_AirFreshener"].MaxStackCount);
        Assert.Equal(15, SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BentClothesHanger"].MaxStackCount);
        Assert.Equal(10, SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BlownFuses"].MaxStackCount);
        Assert.Equal(10, SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BoatModel_A_02"].MaxStackCount);
        Assert.Equal(5, SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BoatModel_B_02"].MaxStackCount);

        string[] nullStack =
        [
            "Trinket_BoatModel_A",
            "Trinket_BoatModel_B",
            "Trinket_BoatModel_C",
            "Trinket_BoatModel_C_02",
            "Trinket_BoatModel_D",
        ];

        foreach (string name in nullStack)
        {
            Assert.Null(SalvageBatchThirtyOneCatalog.ByTechnicalName[name].MaxStackCount);
        }
    }

    [Fact]
    public void Weights_and_drop_tags_match_extraction()
    {
        Assert.Equal(0.3, SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_AirFreshener"].Weight);
        Assert.Equal(0.3, SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BentClothesHanger"].Weight);
        Assert.Equal(0.25, SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BlownFuses"].Weight);

        string[] halfWeight =
        [
            "Trinket_BoatModel_A",
            "Trinket_BoatModel_A_02",
            "Trinket_BoatModel_B",
            "Trinket_BoatModel_B_02",
            "Trinket_BoatModel_C",
            "Trinket_BoatModel_C_02",
            "Trinket_BoatModel_D",
        ];

        foreach (string name in halfWeight)
        {
            Assert.Equal(0.5, SalvageBatchThirtyOneCatalog.ByTechnicalName[name].Weight);
        }

        Assert.Null(SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BentClothesHanger"].DropTags);
        Assert.Null(SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BlownFuses"].DropTags);
        Assert.Equal(
            ["Item.Drop.Category.Area.Mechanical", "Item.Drop.Type.Salvage.Trinket", "Item.Drop.Tier.Mid"],
            SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_AirFreshener"].DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Trinket"], SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BoatModel_A"].DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Trinket", "Item.Drop.Tier.Low"], SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BoatModel_A_02"].DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Trinket"], SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BoatModel_B"].DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Trinket", "Item.Drop.Tier.Low"], SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BoatModel_B_02"].DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Trinket"], SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BoatModel_C"].DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Trinket", "Item.Drop.Tier.High"], SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BoatModel_C_02"].DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Trinket"], SalvageBatchThirtyOneCatalog.ByTechnicalName["Trinket_BoatModel_D"].DropTags);
    }
}
