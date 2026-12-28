using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchSixCatalogTests
{
    [Fact]
    public void Catalog_contains_the_ten_extracted_salvage_items()
    {
        Assert.Equal(10, SalvageBatchSixCatalog.Items.Count);
        Assert.Equal(
            [
                "CoolingCoil",
                "CoolingFan",
                "Corrupted_ARC_Part_01",
                "Corrupted_ARC_Part_02",
                "Corrupted_ARC_Part_03",
                "Corrupted_ARC_Part_04",
                "Corrupted_ARC_Part_05",
                "CrumpledPlasticBottle",
                "DamControlledAccessZoneKey",
                "DamagedHeatSink",
            ],
            SalvageBatchSixCatalog.Items.Select(i => i.TechnicalName));

        foreach (SalvageBatchSixItemDefinition item in SalvageBatchSixCatalog.Items)
        {
            Assert.Equal($"/Game/Pioneer/Items/Salvage/{item.TechnicalName}/DA_Item_Salvage_{item.TechnicalName}", item.DataAssetPath);
            Assert.Equal($"/Game/Pioneer/Items/Salvage/{item.TechnicalName}/BP_Item_Salvage_{item.TechnicalName}.BP_Item_Salvage_{item.TechnicalName}_C", item.ItemClass);
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.CanDrop);
        }
    }

    [Fact]
    public void Corrupted_arc_parts_match_extraction_and_keep_absent_fields_null()
    {
        (string Key, string Mesh, string Dialogue)[] expected =
        [
            ("Corrupted_ARC_Part_01", "/Game/Pioneer/Items/Shared/Corrupted_ARC_Part_01/SM_Corrupted_PowerConverter_A.SM_Corrupted_PowerConverter_A", "DialogueBucketParameter.Item.GlitchedWaspPowerConverter"),
            ("Corrupted_ARC_Part_02", "/Game/Pioneer/Items/Shared/Corrupted_ARC_Part_01/SM_Corrupted_InfraredTransmitter_A.SM_Corrupted_InfraredTransmitter_A", "DialogueBucketParameter.Item.GlitchedWaspTransmitter"),
            ("Corrupted_ARC_Part_03", "/Game/Pioneer/Items/Shared/Corrupted_ARC_Part_01/SM_Corrupted_PhasedArray_A.SM_Corrupted_PhasedArray_A", "DialogueBucketParameter.Item.GlitchedWaspPhasedArray"),
            ("Corrupted_ARC_Part_04", "/Game/Pioneer/Items/Shared/Corrupted_ARC_Part_01/SM_Corrupted_LightPad_A.SM_Corrupted_LightPad_A", "DialogueBucketParameter.Item.GlitchedWaspLightRing"),
            ("Corrupted_ARC_Part_05", "/Game/Pioneer/Items/Shared/Corrupted_ARC_Part_01/SM_Corrupted_ARC_CircuitBoard_A.SM_Corrupted_ARC_CircuitBoard_A", "DialogueBucketParameter.Item.GlitchedWaspCircuits"),
        ];

        foreach ((string key, string mesh, string dialogue) in expected)
        {
            SalvageBatchSixItemDefinition item = SalvageBatchSixCatalog.Items.Single(i => i.TechnicalName == key);
            Assert.Equal(mesh, item.DefaultPickupMesh);
            Assert.Null(item.MaterialOverrides);
            Assert.Equal(dialogue, item.DialogueObjectTag);
            Assert.Equal(0.5, item.Weight);
            Assert.Null(item.MaxStackCount);
            Assert.Null(item.CanDrop);
            Assert.Null(item.StaticLootAvoidGroups);
            Assert.Equal(["Inventory.ItemType.Misc.Trinket"], item.InventoryItemTypeTags);
            Assert.Equal(["Online.Release.1.42"], item.Tags);
            Assert.Equal(["Item.Drop.Type.Project.CorruptedARC"], item.DropTags);
        }
    }

    [Fact]
    public void Recyclables_and_key_items_match_extraction()
    {
        SalvageBatchSixItemDefinition coil = SalvageBatchSixCatalog.Items.Single(i => i.TechnicalName == "CoolingCoil");
        Assert.Equal("/Game/Pioneer/Items/Salvage/CoolingCoil/SM_CoolingCoil_01_A.SM_CoolingCoil_01_A", coil.DefaultPickupMesh);
        Assert.Null(coil.MaterialOverrides);
        Assert.Equal("DialogueBucketParameter.Item.CoolingCoil", coil.DialogueObjectTag);
        Assert.Equal(2, coil.Weight);
        Assert.Equal(3, coil.MaxStackCount);
        Assert.Equal(["Inventory.ItemType.Misc"], coil.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.Base"], coil.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Industrial", "Item.Drop.Tier.Mid"], coil.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], coil.StaticLootAvoidGroups);

        SalvageBatchSixItemDefinition fan = SalvageBatchSixCatalog.Items.Single(i => i.TechnicalName == "CoolingFan");
        Assert.Equal("/Game/Pioneer/Items/Salvage/CoolingFan/SM_CoolingFan_01_A.SM_CoolingFan_01_A", fan.DefaultPickupMesh);
        Assert.Null(fan.MaterialOverrides);
        Assert.Equal("DialogueBucketParameter.Item.CoolingFan", fan.DialogueObjectTag);
        Assert.Equal(3, fan.Weight);
        Assert.Equal(3, fan.MaxStackCount);
        Assert.Equal(["Inventory.ItemType.Misc"], fan.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.Base"], fan.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Technological", "Item.Drop.Tier.High"], fan.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], fan.StaticLootAvoidGroups);

        SalvageBatchSixItemDefinition bottle = SalvageBatchSixCatalog.Items.Single(i => i.TechnicalName == "CrumpledPlasticBottle");
        Assert.Equal("/Game/Pioneer/Items/Salvage/CrumpledPlasticBottle/SM_CrumpledPlasticBottle_01_A.SM_CrumpledPlasticBottle_01_A", bottle.DefaultPickupMesh);
        Assert.Null(bottle.MaterialOverrides);
        Assert.Equal("DialogueBucketParameter.Item.CrumpledPlasticBottle", bottle.DialogueObjectTag);
        Assert.Equal(0.8, bottle.Weight);
        Assert.Equal(3, bottle.MaxStackCount);
        Assert.Equal(["Inventory.ItemType.Misc"], bottle.InventoryItemTypeTags);
        Assert.Equal(["FE.Actors.RaiderDen.Item.Floor", "Online.Release.Base"], bottle.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Residential", "Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Low"], bottle.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], bottle.StaticLootAvoidGroups);

        SalvageBatchSixItemDefinition key = SalvageBatchSixCatalog.Items.Single(i => i.TechnicalName == "DamControlledAccessZoneKey");
        Assert.Equal("/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A", key.DefaultPickupMesh);
        Assert.Equal(["/Game/Pioneer/Items/Shared/RaiderKey_01/MI_RaiderKey_01_D.MI_RaiderKey_01_D"], key.MaterialOverrides);
        Assert.Equal("DialogueBucketParameter.Item.DamControlledAccessZoneKey", key.DialogueObjectTag);
        Assert.Null(key.Weight);
        Assert.Null(key.MaxStackCount);
        Assert.Null(key.CanDrop);
        Assert.Equal(["Inventory.ItemType.Misc"], key.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.1.17"], key.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.Material.UtilityKey", "Item.Drop.Type.Salvage.Key.TheDam", "Item.Drop.Rarity.03Rare"], key.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Key", "Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"], key.StaticLootAvoidGroups);

        SalvageBatchSixItemDefinition heatSink = SalvageBatchSixCatalog.Items.Single(i => i.TechnicalName == "DamagedHeatSink");
        Assert.Equal("/Game/Pioneer/Items/Salvage/DamagedHeatSink/SM_HeatSink_01_A.SM_HeatSink_01_A", heatSink.DefaultPickupMesh);
        Assert.Null(heatSink.MaterialOverrides);
        Assert.Equal("DialogueBucketParameter.Item.DamagedHeatSink", heatSink.DialogueObjectTag);
        Assert.Equal(2, heatSink.Weight);
        Assert.Equal(3, heatSink.MaxStackCount);
        Assert.Equal(["Inventory.ItemType.Misc"], heatSink.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.Base"], heatSink.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Technological", "Item.Drop.Tier.Mid"], heatSink.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], heatSink.StaticLootAvoidGroups);
    }
}
