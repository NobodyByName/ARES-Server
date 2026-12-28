using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class AuxiliaryGadgetCatalogTests
{
    [Fact]
    public void AllContainsFiveUniqueEntriesAndLookupIsCaseInsensitive()
    {
        Assert.Equal(5, AuxiliaryGadgetCatalog.All.Length);
        Assert.Equal(5, AuxiliaryGadgetCatalog.All.Select(entry => entry.TechnicalName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, AuxiliaryGadgetCatalog.All.Select(entry => entry.AssetPath).Distinct(StringComparer.Ordinal).Count());

        Assert.Same(AuxiliaryGadgetCatalog.Camera, AuxiliaryGadgetCatalog.FindByTechnicalName("da_item_camera"));
        Assert.Same(AuxiliaryGadgetCatalog.BasicCamera, AuxiliaryGadgetCatalog.FindByTechnicalName("DA_Item_BasicCamera"));
        Assert.Same(AuxiliaryGadgetCatalog.MetalDetector02, AuxiliaryGadgetCatalog.FindByTechnicalName("DA_Item_MetalDetector_02"));
        Assert.Same(AuxiliaryGadgetCatalog.IntegratedShieldRepair, AuxiliaryGadgetCatalog.FindByTechnicalName("DA_Item_IntegratedShieldRepair"));
        Assert.Same(AuxiliaryGadgetCatalog.IntegratedBinoculars, AuxiliaryGadgetCatalog.FindByTechnicalName("DA_Item_IntegratedBinoculars"));
        Assert.Null(AuxiliaryGadgetCatalog.FindByTechnicalName("DA_Item_DoesNotExist"));
    }

    [Fact]
    public void CameraMatchesExtractedDataAndKeepsOmittedFieldsNull()
    {
        AuxiliaryGadgetEntry entry = AuxiliaryGadgetCatalog.Camera;
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/Camera/DA_Item_Camera", entry.AssetPath);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/Camera/BP_Item_Camera.BP_Item_Camera_C", entry.ItemClass);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/Camera/BP_ItemActor_CameraGadget.BP_ItemActor_CameraGadget_C", entry.ItemActorClass);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/Camera/SM_AdvancedCamera_01_A_DropItem.SM_AdvancedCamera_01_A_DropItem", entry.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.AdvancedCamera", entry.DialogueObjectTag);
        Assert.Equal(0.5, entry.Weight);
        Assert.Equal(9, entry.ItemCategory);
        Assert.Equal(12, entry.Purpose);
        Assert.Equal(2, entry.DevelopmentAvailability);
        Assert.Equal(0.35, entry.EquipTime);
        Assert.Equal(0.2, entry.UnequipTime);
        Assert.Equal(0.2, entry.UnequipTimeToItems);
        Assert.True(entry.EnablesZoom);
        Assert.Null(entry.CanDrop);
        Assert.Null(entry.ConsumedOnUse);
        Assert.Null(entry.ConsumedOnUseSecondary);
        Assert.Null(entry.NonTransferable);
        Assert.Null(entry.InputReleasedEndUseReason);
        Assert.Null(entry.DurabilityConsumedOnUse);
        Assert.Null(entry.DurabilityConsumedPerSecondWhileUsed);
        Assert.Equal(["Online.Release.2.0"], entry.Tags);
        Assert.Equal(["Inventory.ItemType.Gadget"], entry.InventoryItemTypeTags);
        Assert.Empty(entry.DropTags);
        Assert.Equal(["UI.Crosshair.Scope.Camera"], entry.DisplayTags);
        Assert.Empty(entry.StaticLootAvoidGroups);
        Assert.Null(entry.OnUseEffectAsset);
        Assert.Null(entry.OnUseSecondaryEffectAsset);
        Assert.Null(entry.OnUseSecondaryEndedEffectAsset);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/Shared/DA_CameraFlash.DA_CameraFlash", entry.OnTriggerEffectAsset);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/Shared/DA_CameraFlash_Local.DA_CameraFlash_Local", entry.OnTriggerLocalOverrideEffectAsset);
        Assert.Equal("Flash", entry.OnTriggerEffectSocketName);
    }

    [Fact]
    public void BasicCameraMatchesExtractedDataAndSharesFlashEffects()
    {
        AuxiliaryGadgetEntry entry = AuxiliaryGadgetCatalog.BasicCamera;
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/DA_Item_BasicCamera", entry.AssetPath);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/BP_Item_BasicCamera.BP_Item_BasicCamera_C", entry.ItemClass);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/BP_ItemActor_BasicCamera.BP_ItemActor_BasicCamera_C", entry.ItemActorClass);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/SM_BasicCamera_01_A.SM_BasicCamera_01_A", entry.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.BasicCamera", entry.DialogueObjectTag);
        Assert.Equal(0.5, entry.Weight);
        Assert.True(entry.EnablesZoom);
        Assert.Null(entry.CanDrop);
        Assert.Equal(AuxiliaryGadgetCatalog.Camera.OnTriggerEffectAsset, entry.OnTriggerEffectAsset);
        Assert.Equal(AuxiliaryGadgetCatalog.Camera.OnTriggerLocalOverrideEffectAsset, entry.OnTriggerLocalOverrideEffectAsset);
        Assert.Equal("Flash", entry.OnTriggerEffectSocketName);
    }

    [Fact]
    public void MetalDetectorMatchesExtractedDurabilityAndFlags()
    {
        AuxiliaryGadgetEntry entry = AuxiliaryGadgetCatalog.MetalDetector02;
        Assert.Equal("/Game/Pioneer/Items/Gadgets/MetalDetector_02/DA_Item_MetalDetector_02", entry.AssetPath);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/MetalDetector_02/BP_Gadget_MetalDetector_02.BP_Gadget_MetalDetector_02_C", entry.ItemClass);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/MetalDetector_02/BP_Actor_MetalDetector_02.BP_Actor_MetalDetector_02_C", entry.ItemActorClass);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/MetalDetector_02/SM_MetalDetector_02_A.SM_MetalDetector_02_A", entry.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.MountaineersDetector", entry.DialogueObjectTag);
        Assert.Equal(1.0, entry.Weight);
        Assert.Equal(9, entry.ItemCategory);
        Assert.Equal(1, entry.Purpose);
        Assert.Null(entry.EnablesZoom);
        Assert.False(entry.CanDrop);
        Assert.Null(entry.NonTransferable);
        Assert.Equal(0.005, entry.DurabilityConsumedOnUse);
        Assert.Equal(0.0025, entry.DurabilityConsumedPerSecondWhileUsed);
        Assert.Equal(["Item.Drop.Type.Equipment.Gadget"], entry.DropTags);
        Assert.Empty(entry.DisplayTags);
    }

    [Fact]
    public void IntegratedShieldRepairMatchesExtractedData()
    {
        AuxiliaryGadgetEntry entry = AuxiliaryGadgetCatalog.IntegratedShieldRepair;
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedShieldRepair/DA_Item_IntegratedShieldRepair", entry.AssetPath);
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedShieldRepair/BP_Item_IntegratedShieldRepair.BP_Item_IntegratedShieldRepair_C", entry.ItemClass);
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedShieldRepair/BP_ItemActor_IntegratedShieldRepair_Temp.BP_ItemActor_IntegratedShieldRepair_Temp_C", entry.ItemActorClass);
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedShieldRepair/SM_ArmorPatcher_02_KineticAddon_A.SM_ArmorPatcher_02_KineticAddon_A", entry.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.IntegratedShieldRecharger", entry.DialogueObjectTag);
        Assert.Null(entry.Weight);
        Assert.Equal(2, entry.ItemCategory);
        Assert.Equal(3, entry.Purpose);
        Assert.Equal(0.2, entry.EquipTime);
        Assert.Null(entry.EnablesZoom);
        Assert.False(entry.CanDrop);
        Assert.True(entry.ConsumedOnUse);
        Assert.True(entry.ConsumedOnUseSecondary);
        Assert.True(entry.NonTransferable);
        Assert.Equal(1, entry.InputReleasedEndUseReason);
        Assert.Equal(["Online.Release.Base"], entry.Tags);
        Assert.Equal(["Inventory.ItemType.Consumable"], entry.InventoryItemTypeTags);
        Assert.Equal(["Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"], entry.StaticLootAvoidGroups);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_ArmourPatcher_Use.DA_ArmourPatcher_Use", entry.OnUseEffectAsset);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_ArmourPatcher_Use.DA_ArmourPatcher_Use", entry.OnUseSecondaryEffectAsset);
        Assert.Null(entry.OnUseSecondaryEndedEffectAsset);
    }

    [Fact]
    public void IntegratedBinocularsMatchesExtractedData()
    {
        AuxiliaryGadgetEntry entry = AuxiliaryGadgetCatalog.IntegratedBinoculars;
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedBinoculars/DA_Item_IntegratedBinoculars", entry.AssetPath);
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedBinoculars/BP_Item_IntegratedBinoculars.BP_Item_IntegratedBinoculars_C", entry.ItemClass);
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedBinoculars/BP_ItemActor_IntegratedBinoculars.BP_ItemActor_IntegratedBinoculars_C", entry.ItemActorClass);
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedBinoculars/SM_IntegratedBinoculars_01_A.SM_IntegratedBinoculars_01_A", entry.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.IntegratedBinoculars", entry.DialogueObjectTag);
        Assert.Null(entry.Weight);
        Assert.Equal(9, entry.ItemCategory);
        Assert.Equal(1, entry.Purpose);
        Assert.True(entry.EnablesZoom);
        Assert.False(entry.CanDrop);
        Assert.Null(entry.ConsumedOnUse);
        Assert.Null(entry.ConsumedOnUseSecondary);
        Assert.True(entry.NonTransferable);
        Assert.Equal(["Online.Release.Base"], entry.Tags);
        Assert.Equal(["Inventory.ItemType.Gadget"], entry.InventoryItemTypeTags);
        Assert.Equal(["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Gadget"], entry.DropTags);
        Assert.Equal(["UI.Crosshair.Scope.Binoculars", "UI.HUD.SimpleItemWithContextAndCount"], entry.DisplayTags);
        Assert.Equal("/Game/Pioneer/Items/Shared/Effects/DA_BinocularsMagSwitch.DA_BinocularsMagSwitch", entry.OnUseEffectAsset);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_UseBinoculars.DA_UseBinoculars", entry.OnUseSecondaryEffectAsset);
        Assert.Equal("/Game/Pioneer/Items/Shared/Effects/DA_BinocularsEnd.DA_BinocularsEnd", entry.OnUseSecondaryEndedEffectAsset);
    }
}
