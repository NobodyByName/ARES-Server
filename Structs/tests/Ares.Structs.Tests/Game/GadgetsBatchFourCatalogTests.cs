using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class GadgetsBatchFourCatalogTests
{
    [Fact]
    public void MetalDetector01_matches_extracted_data_asset_and_actor_flags()
    {
        Assert.Equal("/Game/Pioneer/Items/Gadgets/MetalDetector_01/DA_Item_MetalDetector_01", GadgetsBatchFourCatalog.MetalDetector01.DataAssetPath);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/MetalDetector_01/BP_Gadget_MetalDetector_01.BP_Gadget_MetalDetector_01_C", GadgetsBatchFourCatalog.MetalDetector01.ItemClass);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/MetalDetector_01/BP_Actor_MetalDetector_01.BP_Actor_MetalDetector_01_C", GadgetsBatchFourCatalog.MetalDetector01.ItemActorClass);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/MetalDetector_01/SM_MetalDetector_01_A.SM_MetalDetector_01_A", GadgetsBatchFourCatalog.MetalDetector01.DefaultPickupMesh);
        Assert.Equal("DialogueBucketParameter.Item.DockmastersDetector", GadgetsBatchFourCatalog.MetalDetector01.DialogueObjectTag);
        Assert.Equal(1.0, GadgetsBatchFourCatalog.MetalDetector01.Weight);
        Assert.Equal(9, GadgetsBatchFourCatalog.MetalDetector01.ItemCategory);
        Assert.Equal(1, GadgetsBatchFourCatalog.MetalDetector01.Purpose);
        Assert.Equal(0.35, GadgetsBatchFourCatalog.MetalDetector01.EquipTimeSeconds);
        Assert.Equal(0.2, GadgetsBatchFourCatalog.MetalDetector01.UnequipTimeSeconds);
        Assert.Equal(0.2, GadgetsBatchFourCatalog.MetalDetector01.UnequipTimeToItemsSeconds);
        Assert.Equal(0.005, GadgetsBatchFourCatalog.MetalDetector01.DurabilityConsumedOnUse);
        Assert.Equal(0.0025, GadgetsBatchFourCatalog.MetalDetector01.DurabilityConsumedPerSecondWhileUsed);
        Assert.Equal(5, GadgetsBatchFourCatalog.MetalDetector01.OnUsePositionSource);
        Assert.Equal("ID_INGAMEINTERACTIONS_USE", GadgetsBatchFourCatalog.MetalDetector01.ContextActionKey);
        Assert.Equal("Online.Release.1.26", GadgetsBatchFourCatalog.MetalDetector01.ReleaseTag);
        Assert.Equal(2, GadgetsBatchFourCatalog.MetalDetector01.DevelopmentAvailability);
        Assert.Equal(["Item.Drop.Type.Equipment.Gadget"], GadgetsBatchFourCatalog.MetalDetector01.DropTags);
        Assert.Equal(["Inventory.ItemType.Gadget"], GadgetsBatchFourCatalog.MetalDetector01.InventoryItemTypeTags);

        MetalDetectorActorDefinition primary = GadgetsBatchFourCatalog.MetalDetector01.PrimaryActor;
        Assert.Equal("/Game/Pioneer/Items/Gadgets/MetalDetector_01/BP_Actor_MetalDetector_01", primary.BlueprintPath);
        Assert.Null(primary.ReadDetectionAngle);
        Assert.True(primary.HasActiveEffect);
        Assert.True(primary.HasEquippedEffect);
        Assert.True(primary.HasPingEffect);
        Assert.True(primary.HasDetectedEffect);
        Assert.True(primary.HasOnBreakSound);
        Assert.True(primary.HasOnBreakEffect);

        MetalDetectorActorDefinition secondary = GadgetsBatchFourCatalog.MetalDetector01.SecondaryActor;
        Assert.Equal("/Game/Pioneer/Items/Gadgets/MetalDetector_02/BP_Actor_MetalDetector_02", secondary.BlueprintPath);
        Assert.True(secondary.ReadDetectionAngle);
        Assert.True(secondary.HasActiveEffect);
        Assert.True(secondary.HasEquippedEffect);
        Assert.True(secondary.HasPingEffect);
        Assert.True(secondary.HasDetectedEffect);
        Assert.True(secondary.HasOnBreakSound);
        Assert.True(secondary.HasOnBreakEffect);
    }

    [Fact]
    public void CameraBlueprints_match_extracted_zoom_aperture_presets_and_filter_counts()
    {
        CameraGadgetBlueprintDefinition camera = GadgetsBatchFourCatalog.CameraBlueprint;
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/Camera/BP_Item_Camera", camera.BlueprintPath);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/Camera/BP_ItemActor_CameraGadget", camera.ActorBlueprintPath);
        Assert.Equal(0.7, camera.BaseCameraZoomTimeSeconds);
        Assert.Null(camera.DefaultApertureFStop);
        Assert.Null(camera.AllowApertureControl);
        Assert.Null(camera.AllowManualFocus);
        Assert.False(camera.DestroyWhenConsumed);
        Assert.False(camera.BlockSprintDuringPrimaryUse);
        Assert.Equal(4, camera.CameraFilterCount);
        Assert.Equal(3, camera.SelfieAnglePresets.Count);
        Assert.Equal(new CameraSelfieAnglePreset(40.0, "UI.SelfieAngle.Right"), camera.SelfieAnglePresets[0]);
        Assert.Equal(new CameraSelfieAnglePreset(0.0, "UI.SelfieAngle.Center"), camera.SelfieAnglePresets[1]);
        Assert.Equal(new CameraSelfieAnglePreset(-30.0, "UI.SelfieAngle.Left"), camera.SelfieAnglePresets[2]);

        CameraGadgetBlueprintDefinition basic = GadgetsBatchFourCatalog.BasicCameraBlueprint;
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/BP_Item_BasicCamera", basic.BlueprintPath);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/BP_ItemActor_BasicCamera", basic.ActorBlueprintPath);
        Assert.Equal(0.7, basic.BaseCameraZoomTimeSeconds);
        Assert.Equal(8.0, basic.DefaultApertureFStop);
        Assert.False(basic.AllowApertureControl);
        Assert.False(basic.AllowManualFocus);
        Assert.False(basic.DestroyWhenConsumed);
        Assert.False(basic.BlockSprintDuringPrimaryUse);
        Assert.Equal(2, basic.CameraFilterCount);
        Assert.Equal(camera.SelfieAnglePresets, basic.SelfieAnglePresets);
    }

    [Fact]
    public void IntegratedDefibrillator_matches_extracted_data_asset_and_hold_duration()
    {
        IntegratedDefibrillatorDefinition item = GadgetsBatchFourCatalog.IntegratedDefibrillator;
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedDefibrilator/DA_Item_IntegratedDefibrillator", item.DataAssetPath);
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedDefibrilator/BP_Item_IntegratedDefibrillator.BP_Item_IntegratedDefibrillator_C", item.ItemClass);
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedDefibrilator/BP_ItemActor_IntegratedDefibrillator.BP_ItemActor_IntegratedDefibrillator_C", item.ItemActorClass);
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedDefibrilator/SM_IntegratedDefibrillator_01_A.SM_IntegratedDefibrillator_01_A", item.DefaultPickupMesh);
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedDefibrilator/MI_IntegratedDefibrillator_01_A.MI_IntegratedDefibrillator_01_A", item.MaterialOverride);
        Assert.Equal("DialogueBucketParameter.Item.IntegratedDefibrillator", item.DialogueObjectTag);
        Assert.Null(item.Weight);
        Assert.Equal(2, item.ItemCategory);
        Assert.Equal(3, item.Purpose);
        Assert.Equal(1, item.InputReleasedEndUseReason);
        Assert.False(item.CanDrop);
        Assert.True(item.ConsumedOnUse);
        Assert.True(item.ConsumedOnUseSecondary);
        Assert.True(item.NonTransferable);
        Assert.Equal(1.5, item.HoldDurationSeconds);
        Assert.Equal("ID_INTERACTION_REVIVE", item.ContextActionKey);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_Defibrillator_UseProgress.DA_Defibrillator_UseProgress", item.OnUseEffectDataAsset);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_Defibrillator_UseProgress.DA_Defibrillator_UseProgress", item.OnUseSecondaryEffectDataAsset);
        Assert.Equal("Online.Release.1.13", item.ReleaseTag);
        Assert.Equal(2, item.DevelopmentAvailability);
        Assert.Equal(["Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"], item.StaticLootAvoidGroups);
        Assert.Equal(["Inventory.ItemType.Consumable"], item.InventoryItemTypeTags);
    }

    [Fact]
    public void IntegratedBinocularsEffect_matches_extracted_spotting_distance_modifier()
    {
        GadgetCompanionEffectDefinition effect = GadgetsBatchFourCatalog.IntegratedBinocularsEffect;
        Assert.Equal("/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedBinoculars/GE_IntegratedBinoculars_UseBinocularEffect.GE_IntegratedBinoculars_UseBinocularEffect_C", effect.EffectClass);
        Assert.Equal("Infinite", effect.DurationPolicy);
        Assert.Null(effect.DurationSeconds);
        Assert.Equal(0.0, effect.PeriodSeconds);
        Assert.True(effect.ExecutePeriodicOnApplication);
        Assert.Equal("NeverReset", effect.PeriodInhibitionPolicy);
        Assert.False(effect.IsPeriodic);
        Assert.Empty(effect.AssetTags);
        Assert.Empty(effect.GrantedTags);

        GadgetEffectModifierDefinition modifier = Assert.Single(effect.Modifiers);
        Assert.Equal("SpottingDistance", modifier.Attribute);
        Assert.Equal("AddBase", modifier.Operation);
        Assert.Equal("ScalableFloat", modifier.MagnitudeKind);
        Assert.Equal(1000.0, modifier.Coefficient);
        Assert.Equal(0.0, modifier.PreMultiplyAdditive);
        Assert.Equal(0.0, modifier.PostMultiplyAdditive);
        Assert.Null(modifier.BackingAttribute);
        Assert.Equal("Source", modifier.BackingSource);
        Assert.False(modifier.Snapshot);
    }
}
