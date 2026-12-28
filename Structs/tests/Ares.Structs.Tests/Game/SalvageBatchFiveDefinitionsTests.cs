using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchFiveDefinitionsTests
{
    [Fact]
    public void Catalog_contains_the_ten_extracted_salvage_items()
    {
        Assert.Equal(10, SalvageBatchFiveDefinitions.Items.Count);
        Assert.Equal(
            [
                "Collector1",
                "CollectorKeyComponent_01",
                "CollectorKeyComponent_02",
                "CollectorKeyComponent_03",
                "CollectorKey_01",
                "ComfortablePillow_01",
                "CommonAscensionModule",
                "Community_Event_TT1_Bunker_Key",
                "ComplexGunParts",
                "Coolant",
            ],
            SalvageBatchFiveDefinitions.Items.Select(i => i.TechnicalName));

        foreach (SalvageBatchFiveItemDefinition item in SalvageBatchFiveDefinitions.Items)
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.EndsWith($"BP_Item_Salvage_{item.TechnicalName}.BP_Item_Salvage_{item.TechnicalName}_C", item.ItemClass);
        }
    }

    [Fact]
    public void Collector_and_key_items_match_extraction_and_keep_absent_fields_null()
    {
        SalvageBatchFiveItemDefinition collector1 = SalvageBatchFiveDefinitions.Items.Single(i => i.TechnicalName == "Collector1");
        Assert.Equal(0.5, collector1.Weight);
        Assert.Null(collector1.MaxStackCount);
        Assert.Null(collector1.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.EmperorModulator", collector1.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc"], collector1.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.2.0"], collector1.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Collector", "Item.Drop.Type.Salvage.Material.Legendary"], collector1.DropTags);

        SalvageBatchFiveItemDefinition keyPart1 = SalvageBatchFiveDefinitions.Items.Single(i => i.TechnicalName == "CollectorKeyComponent_01");
        Assert.Null(keyPart1.Weight);
        Assert.Null(keyPart1.MaxStackCount);
        Assert.Null(keyPart1.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.ARCPlatedCoupler", keyPart1.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc"], keyPart1.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.2.0"], keyPart1.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.CollectorKeyPart"], keyPart1.DropTags);

        SalvageBatchFiveItemDefinition keyPart2 = SalvageBatchFiveDefinitions.Items.Single(i => i.TechnicalName == "CollectorKeyComponent_02");
        Assert.Null(keyPart2.Weight);
        Assert.Null(keyPart2.MaxStackCount);
        Assert.Null(keyPart2.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.ARCInsulatedCoupler", keyPart2.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc"], keyPart2.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.2.0"], keyPart2.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.CollectorKeyPart"], keyPart2.DropTags);

        SalvageBatchFiveItemDefinition keyPart3 = SalvageBatchFiveDefinitions.Items.Single(i => i.TechnicalName == "CollectorKeyComponent_03");
        Assert.Equal(0.5, keyPart3.Weight);
        Assert.Null(keyPart3.MaxStackCount);
        Assert.Null(keyPart3.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.ARCConductiveCoupler", keyPart3.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc"], keyPart3.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.2.0"], keyPart3.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.CollectorKeyPart"], keyPart3.DropTags);

        SalvageBatchFiveItemDefinition collectorKey = SalvageBatchFiveDefinitions.Items.Single(i => i.TechnicalName == "CollectorKey_01");
        Assert.Equal(0.5, collectorKey.Weight);
        Assert.Null(collectorKey.MaxStackCount);
        Assert.False(collectorKey.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.EmperorGatewayConduit", collectorKey.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc"], collectorKey.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.2.0"], collectorKey.Tags);
        Assert.Null(collectorKey.DropTags);

        SalvageBatchFiveItemDefinition bunkerKey = SalvageBatchFiveDefinitions.Items.Single(i => i.TechnicalName == "Community_Event_TT1_Bunker_Key");
        Assert.Equal(0.01, bunkerKey.Weight);
        Assert.Null(bunkerKey.MaxStackCount);
        Assert.False(bunkerKey.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.BunkerKey", bunkerKey.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc"], bunkerKey.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.Base"], bunkerKey.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.Material.UtilityKey", "Item.Drop.Type.Salvage.Key.Spaceport", "Item.Drop.Rarity.04Epic"], bunkerKey.DropTags);
    }

    [Fact]
    public void Remaining_salvage_items_match_extraction()
    {
        SalvageBatchFiveItemDefinition pillow = SalvageBatchFiveDefinitions.Items.Single(i => i.TechnicalName == "ComfortablePillow_01");
        Assert.Equal(0.3, pillow.Weight);
        Assert.Equal(3, pillow.MaxStackCount);
        Assert.Null(pillow.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.VeryComfortablePillow", pillow.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], pillow.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.Base", "FE.Actors.RaiderDen.Item.Bed.Pillow"], pillow.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.Trinket", "Item.Drop.Category.Area.Residential", "Item.Drop.Tier.High", "Item.Drop.Type.Salvage.UpgradeItems"], pillow.DropTags);

        SalvageBatchFiveItemDefinition module = SalvageBatchFiveDefinitions.Items.Single(i => i.TechnicalName == "CommonAscensionModule");
        Assert.Equal(0.5, module.Weight);
        Assert.Null(module.MaxStackCount);
        Assert.Null(module.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.AmplificationModuleMKI", module.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc"], module.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.2.0"], module.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Frigate", "Item.Drop.Category.Area.Collector", "Item.Drop.Type.Salvage.Ascension.Module", "Item.Drop.Rarity.01Common"], module.DropTags);

        SalvageBatchFiveItemDefinition gunParts = SalvageBatchFiveDefinitions.Items.Single(i => i.TechnicalName == "ComplexGunParts");
        Assert.Equal(1, gunParts.Weight);
        Assert.Equal(3, gunParts.MaxStackCount);
        Assert.Null(gunParts.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.ComplexGunParts", gunParts.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc"], gunParts.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.Base"], gunParts.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Security", "Item.Drop.Type.Salvage.Material.Epic", "Item.Drop.Type.Salvage.GunParts"], gunParts.DropTags);

        SalvageBatchFiveItemDefinition coolant = SalvageBatchFiveDefinitions.Items.Single(i => i.TechnicalName == "Coolant");
        Assert.Equal(2, coolant.Weight);
        Assert.Equal(3, coolant.MaxStackCount);
        Assert.Null(coolant.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.Coolant", coolant.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc"], coolant.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.Base"], coolant.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Mechanical", "Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Tier.Mid"], coolant.DropTags);
    }
}
