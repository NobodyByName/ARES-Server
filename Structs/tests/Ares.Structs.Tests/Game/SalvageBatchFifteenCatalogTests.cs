using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchFifteenCatalogTests
{
    [Fact]
    public void Catalog_contains_the_ten_extracted_salvage_items()
    {
        Assert.Equal(10, SalvageBatchFifteenCatalog.Items.Count);
        Assert.Equal(10, SalvageBatchFifteenCatalog.ByTechnicalName.Count);

        string[] expectedNames =
        [
            "Mat_HeavyDronePart",
            "Mat_HeavyGunParts",
            "Mat_Hornet_Part",
            "Mat_Intact_Baron_Cloth",
            "Mat_Intact_Baron_Ingot",
            "Mat_Intact_Baron_Oil",
            "Mat_Intact_Baron_Rubber",
            "Mat_Junk_2",
            "Mat_Junk_3",
            "Mat_RollBot_Damaged_Part",
        ];

        foreach (string name in expectedNames)
        {
            SalvageBatchFifteenItemDefinition item = Assert.Contains(name, SalvageBatchFifteenCatalog.ByTechnicalName);
            Assert.Equal(12, item.Purpose);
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
    public void Non_default_categories_and_tags_match_extraction()
    {
        SalvageBatchFifteenItemDefinition hornet = SalvageBatchFifteenCatalog.ByTechnicalName["Mat_Hornet_Part"];
        Assert.Equal(6, hornet.ItemCategory);
        Assert.Equal(0.75, hornet.Weight);
        Assert.Equal(3, hornet.MaxStackCount);
        Assert.Equal(["Inventory.ItemType.Throwable", "Inventory.ItemType.Improvised"], hornet.InventoryItemTypeTags);
        Assert.Equal("DialogueBucketParameter.Item.HornetDriver", hornet.DialogueObjectTag);

        SalvageBatchFifteenItemDefinition junk2 = SalvageBatchFifteenCatalog.ByTechnicalName["Mat_Junk_2"];
        Assert.Equal(2, junk2.ItemCategory);
        Assert.Equal(0.1, junk2.Weight);
        Assert.Equal(15, junk2.MaxStackCount);
        Assert.Equal(["Inventory.ItemType.Consumable", "Inventory.ItemType.Improvised", "Inventory.ItemType.Misc.Trinket"], junk2.InventoryItemTypeTags);

        SalvageBatchFifteenItemDefinition junk3 = SalvageBatchFifteenCatalog.ByTechnicalName["Mat_Junk_3"];
        Assert.Equal(2, junk3.ItemCategory);
        Assert.Equal(0.2, junk3.Weight);
        Assert.Equal(15, junk3.MaxStackCount);
        Assert.Equal(["FE.Actors.RaiderDen.Item.Shelf", "ItemSize.Small", "Online.Release.Base"], junk3.Tags);
    }

    [Fact]
    public void Standard_salvage_items_match_extraction()
    {
        Assert.Equal(14, SalvageBatchFifteenCatalog.ByTechnicalName["Mat_HeavyDronePart"].ItemCategory);
        Assert.Equal(1, SalvageBatchFifteenCatalog.ByTechnicalName["Mat_HeavyDronePart"].Weight);
        Assert.Equal(3, SalvageBatchFifteenCatalog.ByTechnicalName["Mat_HeavyDronePart"].MaxStackCount);

        Assert.Equal(0.5, SalvageBatchFifteenCatalog.ByTechnicalName["Mat_HeavyGunParts"].Weight);
        Assert.Equal(5, SalvageBatchFifteenCatalog.ByTechnicalName["Mat_HeavyGunParts"].MaxStackCount);

        foreach (string baronName in new[] { "Mat_Intact_Baron_Cloth", "Mat_Intact_Baron_Ingot", "Mat_Intact_Baron_Oil", "Mat_Intact_Baron_Rubber" })
        {
            SalvageBatchFifteenItemDefinition baron = SalvageBatchFifteenCatalog.ByTechnicalName[baronName];
            Assert.Equal(14, baron.ItemCategory);
            Assert.Equal(1, baron.Weight);
            Assert.Equal(3, baron.MaxStackCount);
            Assert.Contains("Item.Drop.Category.Activity.Husk", baron.DropTags);
        }

        SalvageBatchFifteenItemDefinition rollBot = SalvageBatchFifteenCatalog.ByTechnicalName["Mat_RollBot_Damaged_Part"];
        Assert.Equal(14, rollBot.ItemCategory);
        Assert.Equal(1, rollBot.Weight);
        Assert.Equal(3, rollBot.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item.DamagedFireballBurner", rollBot.DialogueObjectTag);
    }
}
