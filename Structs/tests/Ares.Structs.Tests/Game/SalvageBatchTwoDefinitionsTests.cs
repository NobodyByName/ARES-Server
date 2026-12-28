using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchTwoDefinitionsTests
{
    [Fact]
    public void Catalog_contains_the_ten_extracted_salvage_items()
    {
        Assert.Equal(10, SalvageBatchTwoDefinitions.Items.Count);
        Assert.Equal(
            [
                "ArchiveDeskLamp",
                "AscensionFragments",
                "AscensionMaterial1",
                "AscensionMaterial2",
                "AscensionMaterial3",
                "AscensionMaterial4",
                "Baton_01",
                "Battery",
                "BicyclePump_01",
                "BlizzardKeyItem",
            ],
            SalvageBatchTwoDefinitions.Items.Select(i => i.TechnicalName));

        foreach (SalvageItemDataDefinition item in SalvageBatchTwoDefinitions.Items)
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.EndsWith($"BP_Item_Salvage_{item.TechnicalName}.BP_Item_Salvage_{item.TechnicalName}_C", item.ItemClass);
        }
    }

    [Fact]
    public void Absent_fields_remain_null_and_populated_fields_match_extraction()
    {
        SalvageItemDataDefinition lamp = SalvageBatchTwoDefinitions.Items.Single(i => i.TechnicalName == "ArchiveDeskLamp");
        Assert.Equal(0.5, lamp.Weight);
        Assert.Null(lamp.MaxStackCount);
        Assert.Null(lamp.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.ArchiveDeskLamp", lamp.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], lamp.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.2.0", "FE.Actors.RaiderDen.Item.Shelf"], lamp.Tags);
        Assert.Equal(
            [
                "Item.Drop.Category.Area.Commercial",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Tier.High",
            ],
            lamp.DropTags);

        SalvageItemDataDefinition fragments = SalvageBatchTwoDefinitions.Items.Single(i => i.TechnicalName == "AscensionFragments");
        Assert.Equal(0.5, fragments.Weight);
        Assert.Equal(50, fragments.MaxStackCount);
        Assert.False(fragments.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.AmplifiedFragments", fragments.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc"], fragments.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.2.0"], fragments.Tags);
        Assert.Null(fragments.DropTags);

        SalvageItemDataDefinition blizzard = SalvageBatchTwoDefinitions.Items.Single(i => i.TechnicalName == "BlizzardKeyItem");
        Assert.Equal(0.5, blizzard.Weight);
        Assert.Null(blizzard.MaxStackCount);
        Assert.Null(blizzard.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.SnowHutOverrideCode", blizzard.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc.BlizzardKey"], blizzard.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.2.9"], blizzard.Tags);
        Assert.Null(blizzard.DropTags);
    }

    [Fact]
    public void Ascension_materials_and_standard_salvage_match_extraction()
    {
        (string Name, string DialogueTag)[] ascension =
        [
            ("AscensionMaterial1", "DialogueBucketParameter.Item.PropellantValveAssembly"),
            ("AscensionMaterial2", "DialogueBucketParameter.Item.PressureRegulator"),
            ("AscensionMaterial3", "DialogueBucketParameter.Item.FlutedRotorCore"),
            ("AscensionMaterial4", "DialogueBucketParameter.Item.PneumaticActuator"),
        ];

        foreach ((string name, string dialogueTag) in ascension)
        {
            SalvageItemDataDefinition mat = SalvageBatchTwoDefinitions.Items.Single(i => i.TechnicalName == name);
            Assert.Equal(0.5, mat.Weight);
            Assert.Equal(3, mat.MaxStackCount);
            Assert.Null(mat.CanDrop);
            Assert.Equal(dialogueTag, mat.DialogueObjectTag);
            Assert.Equal(["Inventory.ItemType.Misc"], mat.InventoryItemTypeTags);
            Assert.Equal(["Online.Release.2.0"], mat.Tags);
            Assert.Equal(
                [
                    "Item.Drop.Category.Area.Frigate",
                    "Item.Drop.Category.Area.Collector",
                    "Item.Drop.Tier.Low",
                    "Item.Drop.Type.Salvage.Ascension.Upgrade",
                ],
                mat.DropTags);
        }

        SalvageItemDataDefinition baton = SalvageBatchTwoDefinitions.Items.Single(i => i.TechnicalName == "Baton_01");
        Assert.Equal(0.8, baton.Weight);
        Assert.Equal(3, baton.MaxStackCount);
        Assert.Null(baton.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.BrokenBaton", baton.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc"], baton.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.Base"], baton.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Security", "Item.Drop.Tier.Low"], baton.DropTags);

        SalvageItemDataDefinition battery = SalvageBatchTwoDefinitions.Items.Single(i => i.TechnicalName == "Battery");
        Assert.Equal(0.25, battery.Weight);
        Assert.Equal(15, battery.MaxStackCount);
        Assert.Null(battery.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.Battery", battery.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc"], battery.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.Base"], battery.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Electrical", "Item.Drop.Category.Area.Technological", "Item.Drop.Type.Salvage.Material.Uncommon"], battery.DropTags);

        SalvageItemDataDefinition pump = SalvageBatchTwoDefinitions.Items.Single(i => i.TechnicalName == "BicyclePump_01");
        Assert.Equal(3, pump.Weight);
        Assert.Equal(3, pump.MaxStackCount);
        Assert.Null(pump.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.BicyclePump", pump.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Misc"], pump.InventoryItemTypeTags);
        Assert.Equal(["FE.Actors.RaiderDen.Item.Floor", "Online.Release.Base"], pump.Tags);
        Assert.Equal(["Item.Drop.Type.QuestItem", "Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Residential", "Item.Drop.Tier.Mid"], pump.DropTags);
    }
}
