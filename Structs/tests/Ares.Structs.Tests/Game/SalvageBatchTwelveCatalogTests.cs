using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchTwelveCatalogTests
{
    [Fact]
    public void Catalog_contains_the_ten_extracted_salvage_items()
    {
        Assert.Equal(10, SalvageBatchTwelveCatalog.Items.Count);
        Assert.Equal(
            [
                "Headphones",
                "HouseholdCleaner",
                "Humidifier_01",
                "IndustrialBattery",
                "IndustrialCharger",
                "IndustrialMagnet",
                "IonSputter",
                "LaboratoryReagents",
                "LegendaryAscensionModule",
                "LightGunParts",
            ],
            SalvageBatchTwelveCatalog.Items.Select(i => i.TechnicalName));

        foreach (SalvageBatchTwelveItemDefinition item in SalvageBatchTwelveCatalog.Items)
        {
            Assert.Equal($"/Game/Pioneer/Items/Salvage/{item.TechnicalName}/DA_Item_Salvage_{item.TechnicalName}", item.DataAssetPath);
            Assert.Equal($"/Game/Pioneer/Items/Salvage/{item.TechnicalName}/BP_Item_Salvage_{item.TechnicalName}.BP_Item_Salvage_{item.TechnicalName}_C", item.ItemClass);
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.CanDrop);
            Assert.Equal(["Inventory.ItemType.Misc"], item.InventoryItemTypeTags);
        }
    }

    [Fact]
    public void Residential_and_industrial_items_match_extraction()
    {
        Assert.Equal("/Game/Pioneer/Items/Salvage/Headphones/SM_Headphones_01_A.SM_Headphones_01_A", SalvageBatchTwelveCatalog.Headphones.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.Headphones", SalvageBatchTwelveCatalog.Headphones.DialogueObjectTag);
        Assert.Equal(2, SalvageBatchTwelveCatalog.Headphones.Weight);
        Assert.Equal(3, SalvageBatchTwelveCatalog.Headphones.MaxStackCount);
        Assert.Equal(["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"], SalvageBatchTwelveCatalog.Headphones.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Residential", "Item.Drop.Category.Area.Commercial", "Item.Drop.Tier.Mid"], SalvageBatchTwelveCatalog.Headphones.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], SalvageBatchTwelveCatalog.Headphones.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwelveCatalog.Headphones.QuestTags);

        Assert.Equal("/Game/Pioneer/Items/Salvage/HouseholdCleaner/SM_Chemical_04_A.SM_Chemical_04_A", SalvageBatchTwelveCatalog.HouseholdCleaner.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.HouseholdCleaner", SalvageBatchTwelveCatalog.HouseholdCleaner.DialogueObjectTag);
        Assert.Equal(0.8, SalvageBatchTwelveCatalog.HouseholdCleaner.Weight);
        Assert.Equal(3, SalvageBatchTwelveCatalog.HouseholdCleaner.MaxStackCount);
        Assert.Equal(["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"], SalvageBatchTwelveCatalog.HouseholdCleaner.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Residential", "Item.Drop.Tier.Low"], SalvageBatchTwelveCatalog.HouseholdCleaner.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], SalvageBatchTwelveCatalog.HouseholdCleaner.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwelveCatalog.HouseholdCleaner.QuestTags);

        Assert.Equal("/Game/Pioneer/Items/Salvage/Humidifier_01/SM_Humidifier_01_A.SM_Humidifier_01_A", SalvageBatchTwelveCatalog.Humidifier01.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.Humidifier", SalvageBatchTwelveCatalog.Humidifier01.DialogueObjectTag);
        Assert.Equal(2, SalvageBatchTwelveCatalog.Humidifier01.Weight);
        Assert.Equal(3, SalvageBatchTwelveCatalog.Humidifier01.MaxStackCount);
        Assert.Equal(["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"], SalvageBatchTwelveCatalog.Humidifier01.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Residential", "Item.Drop.Type.QuestItem", "Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Tier.Mid"], SalvageBatchTwelveCatalog.Humidifier01.DropTags);
        Assert.Null(SalvageBatchTwelveCatalog.Humidifier01.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwelveCatalog.Humidifier01.QuestTags);

        Assert.Equal("/Game/Pioneer/Items/Salvage/Mat_IndustrialBattery/SM_Battey_01_A.SM_Battey_01_A", SalvageBatchTwelveCatalog.IndustrialBattery.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.IndustrialBattery", SalvageBatchTwelveCatalog.IndustrialBattery.DialogueObjectTag);
        Assert.Equal(2, SalvageBatchTwelveCatalog.IndustrialBattery.Weight);
        Assert.Equal(3, SalvageBatchTwelveCatalog.IndustrialBattery.MaxStackCount);
        Assert.Equal(["Online.Release.Base"], SalvageBatchTwelveCatalog.IndustrialBattery.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Industrial", "Item.Drop.Tier.Mid"], SalvageBatchTwelveCatalog.IndustrialBattery.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], SalvageBatchTwelveCatalog.IndustrialBattery.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwelveCatalog.IndustrialBattery.QuestTags);

        Assert.Equal("/Game/Pioneer/Items/Salvage/IndustrialCharger/SM_IndustrialCharger_01_A.SM_IndustrialCharger_01_A", SalvageBatchTwelveCatalog.IndustrialCharger.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.IndustrialCharger", SalvageBatchTwelveCatalog.IndustrialCharger.DialogueObjectTag);
        Assert.Equal(2, SalvageBatchTwelveCatalog.IndustrialCharger.Weight);
        Assert.Equal(3, SalvageBatchTwelveCatalog.IndustrialCharger.MaxStackCount);
        Assert.Equal(["Online.Release.Base"], SalvageBatchTwelveCatalog.IndustrialCharger.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Industrial", "Item.Drop.Category.Area.Mechanical", "Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Tier.Mid", "Item.Drop.Type.Salvage.UpgradeItems"], SalvageBatchTwelveCatalog.IndustrialCharger.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], SalvageBatchTwelveCatalog.IndustrialCharger.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwelveCatalog.IndustrialCharger.QuestTags);

        Assert.Equal("/Game/Pioneer/Items/Salvage/Magnet_01/SM_Magnet_01_A.SM_Magnet_01_A", SalvageBatchTwelveCatalog.IndustrialMagnet.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.IndustrialMagnet", SalvageBatchTwelveCatalog.IndustrialMagnet.DialogueObjectTag);
        Assert.Equal(2, SalvageBatchTwelveCatalog.IndustrialMagnet.Weight);
        Assert.Equal(3, SalvageBatchTwelveCatalog.IndustrialMagnet.MaxStackCount);
        Assert.Equal(["Online.Release.Base"], SalvageBatchTwelveCatalog.IndustrialMagnet.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Industrial", "Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Tier.Mid"], SalvageBatchTwelveCatalog.IndustrialMagnet.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], SalvageBatchTwelveCatalog.IndustrialMagnet.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwelveCatalog.IndustrialMagnet.QuestTags);
    }

    [Fact]
    public void Exodus_medical_ascension_and_gun_parts_items_match_extraction()
    {
        Assert.Equal("/Game/Pioneer/Items/Salvage/IonSputter/SM_IonSputter_01_A.SM_IonSputter_01_A", SalvageBatchTwelveCatalog.IonSputter.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.IonSputter", SalvageBatchTwelveCatalog.IonSputter.DialogueObjectTag);
        Assert.Equal(1.5, SalvageBatchTwelveCatalog.IonSputter.Weight);
        Assert.Equal(3, SalvageBatchTwelveCatalog.IonSputter.MaxStackCount);
        Assert.Equal(["Online.Release.1.2"], SalvageBatchTwelveCatalog.IonSputter.Tags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Exodus", "Item.Drop.Tier.High"], SalvageBatchTwelveCatalog.IonSputter.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Exodus"], SalvageBatchTwelveCatalog.IonSputter.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwelveCatalog.IonSputter.QuestTags);

        Assert.Equal("/Game/Pioneer/Items/Salvage/LaboratoryReagents/SM_Chemical_03_A.SM_Chemical_03_A", SalvageBatchTwelveCatalog.LaboratoryReagents.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.LaboratoryReagents", SalvageBatchTwelveCatalog.LaboratoryReagents.DialogueObjectTag);
        Assert.Equal(3, SalvageBatchTwelveCatalog.LaboratoryReagents.Weight);
        Assert.Equal(3, SalvageBatchTwelveCatalog.LaboratoryReagents.MaxStackCount);
        Assert.Equal(["Online.Release.Base"], SalvageBatchTwelveCatalog.LaboratoryReagents.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Medical", "Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Tier.High", "Item.Drop.Type.Salvage.UpgradeItems"], SalvageBatchTwelveCatalog.LaboratoryReagents.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], SalvageBatchTwelveCatalog.LaboratoryReagents.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwelveCatalog.LaboratoryReagents.QuestTags);

        Assert.Equal("/Game/Pioneer/Items/Shared/AscensionModule_01/SM_AscensionModule_05.SM_AscensionModule_05", SalvageBatchTwelveCatalog.LegendaryAscensionModule.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.AmplificationModuleMKV", SalvageBatchTwelveCatalog.LegendaryAscensionModule.DialogueObjectTag);
        Assert.Equal(0.5, SalvageBatchTwelveCatalog.LegendaryAscensionModule.Weight);
        Assert.Null(SalvageBatchTwelveCatalog.LegendaryAscensionModule.MaxStackCount);
        Assert.Equal(["Online.Release.2.0"], SalvageBatchTwelveCatalog.LegendaryAscensionModule.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Frigate", "Item.Drop.Category.Area.Collector", "Item.Drop.Type.Salvage.Ascension.Module", "Item.Drop.Rarity.05Legendary"], SalvageBatchTwelveCatalog.LegendaryAscensionModule.DropTags);
        Assert.Null(SalvageBatchTwelveCatalog.LegendaryAscensionModule.StaticLootAvoidGroups);
        Assert.Equal(["Quest.Groups.Items.AscensionModules"], SalvageBatchTwelveCatalog.LegendaryAscensionModule.QuestTags);

        Assert.Equal("/Game/Pioneer/Items/Salvage/LightGunParts_01/SM_LightGunParts_01_A.SM_LightGunParts_01_A", SalvageBatchTwelveCatalog.LightGunParts.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.LightGunParts", SalvageBatchTwelveCatalog.LightGunParts.DialogueObjectTag);
        Assert.Equal(0.3, SalvageBatchTwelveCatalog.LightGunParts.Weight);
        Assert.Equal(5, SalvageBatchTwelveCatalog.LightGunParts.MaxStackCount);
        Assert.Equal(["Online.Release.Base"], SalvageBatchTwelveCatalog.LightGunParts.Tags);
        Assert.Equal(["Item.Drop.Category.Area.Security", "Item.Drop.Type.Salvage.GunParts", "Item.Drop.Type.Salvage.Material.Rare"], SalvageBatchTwelveCatalog.LightGunParts.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.GunParts"], SalvageBatchTwelveCatalog.LightGunParts.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwelveCatalog.LightGunParts.QuestTags);
    }
}
