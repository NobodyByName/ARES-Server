using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchTenDefinitionsTests
{
    [Fact]
    public void Catalog_contains_the_ten_extracted_salvage_items()
    {
        Assert.Equal(10, SalvageBatchTenDefinitions.Items.Count);
        Assert.Equal(10, SalvageBatchTenDefinitions.ByTechnicalName.Count);

        string[] expectedNames =
        [
            "FrozenTrailMat1",
            "FrozenTrailMat2",
            "FrozenTrailMat3",
            "FrozenTrailMechanical1",
            "FrozenTrailMechanical2",
            "FrozenTrailMechanical3",
            "FrozenTrailMechanical4",
            "FrozenTrailObservatoryKey_01",
            "FrozenTrailRailYardKey_01",
            "FrozenTrailTech1",
        ];

        foreach (string name in expectedNames)
        {
            SalvageBatchTenItemDefinition item = Assert.Contains(name, SalvageBatchTenDefinitions.ByTechnicalName);
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.CanDrop);
            Assert.Equal(["Inventory.ItemType.Misc"], item.InventoryItemTypeTags);
            Assert.Equal(["Online.Release.2.0"], item.Tags);
            Assert.False(string.IsNullOrWhiteSpace(item.ItemClass));
            Assert.False(string.IsNullOrWhiteSpace(item.DialogueObjectTag));
            Assert.NotEmpty(item.DropTags);
        }
    }

    [Fact]
    public void Key_items_keep_absent_weight_and_stack_count_null()
    {
        SalvageBatchTenItemDefinition observatoryKey = SalvageBatchTenDefinitions.ByTechnicalName["FrozenTrailObservatoryKey_01"];
        Assert.Null(observatoryKey.Weight);
        Assert.Null(observatoryKey.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item.PendolaPassObservatoryKey", observatoryKey.DialogueObjectTag);
        Assert.Contains("Item.Drop.Rarity.04Epic", observatoryKey.DropTags);

        SalvageBatchTenItemDefinition railYardKey = SalvageBatchTenDefinitions.ByTechnicalName["FrozenTrailRailYardKey_01"];
        Assert.Null(railYardKey.Weight);
        Assert.Null(railYardKey.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item.PendolaPassRailyardKey", railYardKey.DialogueObjectTag);
        Assert.Contains("Item.Drop.Rarity.03Rare", railYardKey.DropTags);
    }

    [Fact]
    public void Material_mechanical_and_tech_items_match_extraction()
    {
        Assert.Equal(0.5, SalvageBatchTenDefinitions.ByTechnicalName["FrozenTrailMat1"].Weight);
        Assert.Equal(5, SalvageBatchTenDefinitions.ByTechnicalName["FrozenTrailMat1"].MaxStackCount);
        Assert.Equal(5, SalvageBatchTenDefinitions.ByTechnicalName["FrozenTrailMat2"].MaxStackCount);
        Assert.Equal(3, SalvageBatchTenDefinitions.ByTechnicalName["FrozenTrailMat3"].MaxStackCount);

        Assert.Equal(15, SalvageBatchTenDefinitions.ByTechnicalName["FrozenTrailMechanical1"].MaxStackCount);
        Assert.Equal(3, SalvageBatchTenDefinitions.ByTechnicalName["FrozenTrailMechanical2"].MaxStackCount);
        Assert.Equal(3, SalvageBatchTenDefinitions.ByTechnicalName["FrozenTrailMechanical3"].MaxStackCount);
        Assert.Equal(3, SalvageBatchTenDefinitions.ByTechnicalName["FrozenTrailMechanical4"].MaxStackCount);

        SalvageBatchTenItemDefinition tech1 = SalvageBatchTenDefinitions.ByTechnicalName["FrozenTrailTech1"];
        Assert.Equal(0.5, tech1.Weight);
        Assert.Equal(5, tech1.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item.MiniPump", tech1.DialogueObjectTag);
    }
}
