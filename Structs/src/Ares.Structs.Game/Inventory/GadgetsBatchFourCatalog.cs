namespace Ares.Structs.Game.Inventory;

/// <summary>
/// A selfie camera angle preset decoded from <c>BP_Item_Camera</c> or <c>BP_Item_BasicCamera</c>.
/// </summary>
/// <param name="AngleDegrees">Camera angle offset in degrees (<c>AngleDegrees</c>).</param>
/// <param name="MetaDataTag">Associated UI metadata gameplay tag (<c>MetaDataTag.TagName</c>).</param>
public sealed record CameraSelfieAnglePreset(double AngleDegrees, string MetaDataTag);

/// <summary>
/// A decoded gameplay-effect modifier entry from a <c>GE_*</c> asset.
/// </summary>
/// <param name="Attribute">Target attribute name.</param>
/// <param name="Operation">Modifier operation (for example, <c>AddBase</c>).</param>
/// <param name="MagnitudeKind">Magnitude encoding kind (for example, <c>ScalableFloat</c>).</param>
/// <param name="Coefficient">Scalable float coefficient.</param>
/// <param name="PreMultiplyAdditive">Pre-multiply additive bias.</param>
/// <param name="PostMultiplyAdditive">Post-multiply additive bias.</param>
/// <param name="BackingAttribute">Optional backing attribute name, or <see langword="null"/> when absent.</param>
/// <param name="BackingSource">Backing attribute source (for example, <c>Source</c>).</param>
/// <param name="Snapshot">Whether the attribute value is snapshotted at application time.</param>
public sealed record GadgetEffectModifierDefinition(
    string Attribute,
    string Operation,
    string MagnitudeKind,
    double Coefficient,
    double PreMultiplyAdditive,
    double PostMultiplyAdditive,
    string? BackingAttribute,
    string BackingSource,
    bool Snapshot);

/// <summary>
/// A decoded gameplay effect (<c>GE_*</c>) companion definition for a gadget or integrated item.
/// </summary>
/// <param name="EffectClass">Full class path of the gameplay effect blueprint.</param>
/// <param name="DurationPolicy">Duration policy (for example, <c>Infinite</c>).</param>
/// <param name="DurationSeconds">Duration in seconds, or <see langword="null"/> when infinite or absent.</param>
/// <param name="PeriodSeconds">Period interval in seconds.</param>
/// <param name="ExecutePeriodicOnApplication">Whether periodic execution fires immediately on application.</param>
/// <param name="PeriodInhibitionPolicy">Period inhibition policy (for example, <c>NeverReset</c>).</param>
/// <param name="IsPeriodic">Whether the effect executes periodically.</param>
/// <param name="Modifiers">Decoded attribute modifiers applied by this effect.</param>
/// <param name="AssetTags">Asset gameplay tags.</param>
/// <param name="GrantedTags">Gameplay tags granted while active.</param>
public sealed record GadgetCompanionEffectDefinition(
    string EffectClass,
    string DurationPolicy,
    double? DurationSeconds,
    double PeriodSeconds,
    bool ExecutePeriodicOnApplication,
    string PeriodInhibitionPolicy,
    bool IsPeriodic,
    IReadOnlyList<GadgetEffectModifierDefinition> Modifiers,
    IReadOnlyList<string> AssetTags,
    IReadOnlyList<string> GrantedTags);

/// <summary>
/// Extracted companion actor properties for a metal detector blueprint (<c>BP_Actor_MetalDetector_*</c>).
/// </summary>
/// <param name="BlueprintPath">Package path of the actor blueprint.</param>
/// <param name="ReadDetectionAngle">Whether <c>bReadDetectionAngle</c> is enabled, or <see langword="null"/> when absent from the CDO.</param>
/// <param name="HasActiveEffect">Whether <c>ActiveEffect</c> references a non-null asset.</param>
/// <param name="HasEquippedEffect">Whether <c>EquippedEffect</c> references a non-null asset.</param>
/// <param name="HasPingEffect">Whether <c>PingEffect</c> references a non-null asset.</param>
/// <param name="HasDetectedEffect">Whether <c>DetectedEffect</c> references a non-null asset.</param>
/// <param name="HasOnBreakSound">Whether <c>OnBreakSound</c> references a non-null asset.</param>
/// <param name="HasOnBreakEffect">Whether <c>OnBreakEffect</c> references a non-null asset.</param>
public sealed record MetalDetectorActorDefinition(
    string BlueprintPath,
    bool? ReadDetectionAngle,
    bool HasActiveEffect,
    bool HasEquippedEffect,
    bool HasPingEffect,
    bool HasDetectedEffect,
    bool HasOnBreakSound,
    bool HasOnBreakEffect);

/// <summary>
/// Extracted definition for the Metal Detector 01 gadget (<c>DA_Item_MetalDetector_01</c>).
/// Absent fields remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="DataAssetPath">Package path of the item data asset.</param>
/// <param name="ItemClass">Full class path of the item blueprint.</param>
/// <param name="ItemActorClass">Full class path of the item actor blueprint.</param>
/// <param name="DefaultPickupMesh">Object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="DialogueObjectTag">Dialogue object tag.</param>
/// <param name="Weight">Item weight from <c>DA_Item_MetalDetector_01</c>.</param>
/// <param name="ItemCategory">Raw <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Raw <c>Purpose</c> enum value.</param>
/// <param name="EquipTimeSeconds">Equip time in seconds.</param>
/// <param name="UnequipTimeSeconds">Unequip time in seconds.</param>
/// <param name="UnequipTimeToItemsSeconds">Unequip-to-items time in seconds.</param>
/// <param name="DurabilityConsumedOnUse">Durability consumed per single use.</param>
/// <param name="DurabilityConsumedPerSecondWhileUsed">Durability consumed per second while active.</param>
/// <param name="OnUsePositionSource">Raw <c>OnUseEffect.PositionSource</c> value.</param>
/// <param name="ContextActionKey">String-table key for the primary interaction prompt.</param>
/// <param name="ReleaseTag">Release tag from <c>Tags</c>.</param>
/// <param name="DevelopmentAvailability">Raw <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="DropTags">Drop tags from <c>DropTags</c>.</param>
/// <param name="InventoryItemTypeTags">Inventory item type tags.</param>
/// <param name="PrimaryActor">Companion actor blueprint properties for <c>BP_Actor_MetalDetector_01</c>.</param>
/// <param name="SecondaryActor">Companion actor blueprint properties for <c>BP_Actor_MetalDetector_02</c>.</param>
public sealed record MetalDetectorGadgetDefinition(
    string DataAssetPath,
    string ItemClass,
    string ItemActorClass,
    string DefaultPickupMesh,
    string DialogueObjectTag,
    double? Weight,
    int ItemCategory,
    int? Purpose,
    double? EquipTimeSeconds,
    double? UnequipTimeSeconds,
    double? UnequipTimeToItemsSeconds,
    double? DurabilityConsumedOnUse,
    double? DurabilityConsumedPerSecondWhileUsed,
    int? OnUsePositionSource,
    string? ContextActionKey,
    string? ReleaseTag,
    int? DevelopmentAvailability,
    IReadOnlyList<string> DropTags,
    IReadOnlyList<string> InventoryItemTypeTags,
    MetalDetectorActorDefinition PrimaryActor,
    MetalDetectorActorDefinition SecondaryActor);

/// <summary>
/// Extracted companion blueprint properties for a camera gadget (<c>BP_Item_Camera</c> / <c>BP_Item_BasicCamera</c>).
/// Absent fields remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="BlueprintPath">Package path of the camera item blueprint.</param>
/// <param name="ActorBlueprintPath">Package path of the companion camera item actor blueprint.</param>
/// <param name="BaseCameraZoomTimeSeconds">Base zoom time in seconds (<c>BaseCameraZoomTime</c>).</param>
/// <param name="DefaultApertureFStop">Default aperture f-stop (<c>DefaultApertureFStop</c>), or <see langword="null"/> when absent.</param>
/// <param name="AllowApertureControl">Whether aperture adjustment is allowed (<c>bAllowApertureControl</c>), or <see langword="null"/> when absent.</param>
/// <param name="AllowManualFocus">Whether manual focus is allowed (<c>bAllowManualFocus</c>), or <see langword="null"/> when absent.</param>
/// <param name="DestroyWhenConsumed">Whether the item is destroyed when consumed (<c>bDestroyWhenConsumed</c>).</param>
/// <param name="BlockSprintDuringPrimaryUse">Whether sprinting is blocked during primary use (<c>bBlockSprintDuringPrimaryUse</c>).</param>
/// <param name="SelfieAnglePresets">Decoded selfie angle presets.</param>
/// <param name="CameraFilterCount">Count of non-null <c>CameraFilters</c> entries.</param>
public sealed record CameraGadgetBlueprintDefinition(
    string BlueprintPath,
    string ActorBlueprintPath,
    double? BaseCameraZoomTimeSeconds,
    double? DefaultApertureFStop,
    bool? AllowApertureControl,
    bool? AllowManualFocus,
    bool? DestroyWhenConsumed,
    bool? BlockSprintDuringPrimaryUse,
    IReadOnlyList<CameraSelfieAnglePreset> SelfieAnglePresets,
    int CameraFilterCount);

/// <summary>
/// Extracted definition for the integrated defibrillator (<c>DA_Item_IntegratedDefibrillator</c> and <c>BP_Item_IntegratedDefibrillator</c>).
/// Absent fields remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="DataAssetPath">Package path of the item data asset.</param>
/// <param name="ItemClass">Full class path of the item blueprint.</param>
/// <param name="ItemActorClass">Full class path of the item actor blueprint.</param>
/// <param name="DefaultPickupMesh">Object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="MaterialOverride">Object path of the first entry in <c>MaterialOverrides</c>.</param>
/// <param name="DialogueObjectTag">Dialogue object tag.</param>
/// <param name="Weight">Item weight, or <see langword="null"/> when absent.</param>
/// <param name="ItemCategory">Raw <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Raw <c>Purpose</c> enum value.</param>
/// <param name="InputReleasedEndUseReason">Raw <c>InputReleasedEndUseReason</c> enum value.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>).</param>
/// <param name="ConsumedOnUse">Whether the item is consumed on primary use (<c>bConsumedOnUse</c>).</param>
/// <param name="ConsumedOnUseSecondary">Whether the item is consumed on secondary use (<c>bConsumedOnUseSecondary</c>).</param>
/// <param name="NonTransferable">Whether the item is non-transferable (<c>bNonTransferable</c>).</param>
/// <param name="HoldDurationSeconds">Hold duration in seconds from <c>BP_Item_IntegratedDefibrillator</c>.</param>
/// <param name="ContextActionKey">String-table key for the primary interaction prompt.</param>
/// <param name="OnUseEffectDataAsset">Object path of <c>OnUseEffect.EffectDataAsset</c>.</param>
/// <param name="OnUseSecondaryEffectDataAsset">Object path of <c>OnUseSecondaryEffect.EffectDataAsset</c>.</param>
/// <param name="ReleaseTag">Release tag from <c>Tags</c>.</param>
/// <param name="DevelopmentAvailability">Raw <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="StaticLootAvoidGroups">Static loot avoid group tags.</param>
/// <param name="InventoryItemTypeTags">Inventory item type tags.</param>
public sealed record IntegratedDefibrillatorDefinition(
    string DataAssetPath,
    string ItemClass,
    string ItemActorClass,
    string DefaultPickupMesh,
    string? MaterialOverride,
    string DialogueObjectTag,
    double? Weight,
    int ItemCategory,
    int? Purpose,
    int? InputReleasedEndUseReason,
    bool? CanDrop,
    bool? ConsumedOnUse,
    bool? ConsumedOnUseSecondary,
    bool? NonTransferable,
    double? HoldDurationSeconds,
    string? ContextActionKey,
    string? OnUseEffectDataAsset,
    string? OnUseSecondaryEffectDataAsset,
    string? ReleaseTag,
    int? DevelopmentAvailability,
    IReadOnlyList<string> StaticLootAvoidGroups,
    IReadOnlyList<string> InventoryItemTypeTags);

/// <summary>
/// Companion catalog of extracted gadget, camera, detector, and integrated-item BP/GE details from
/// <c>next-batch-gadgets-4.json</c>. Distinct from <c>AuxiliaryGadgetCatalog</c> so there is no overlap with PR #178.
/// </summary>
public static class GadgetsBatchFourCatalog
{
    /// <summary>
    /// Metal Detector 01 item definition with companion <c>BP_Actor_MetalDetector_01</c> and <c>BP_Actor_MetalDetector_02</c> actor flags.
    /// </summary>
    public static MetalDetectorGadgetDefinition MetalDetector01 { get; } = new MetalDetectorGadgetDefinition(
        DataAssetPath: "/Game/Pioneer/Items/Gadgets/MetalDetector_01/DA_Item_MetalDetector_01",
        ItemClass: "/Game/Pioneer/Items/Gadgets/MetalDetector_01/BP_Gadget_MetalDetector_01.BP_Gadget_MetalDetector_01_C",
        ItemActorClass: "/Game/Pioneer/Items/Gadgets/MetalDetector_01/BP_Actor_MetalDetector_01.BP_Actor_MetalDetector_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Gadgets/MetalDetector_01/SM_MetalDetector_01_A.SM_MetalDetector_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.DockmastersDetector",
        Weight: 1.0,
        ItemCategory: 9,
        Purpose: 1,
        EquipTimeSeconds: 0.35,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        DurabilityConsumedOnUse: 0.005,
        DurabilityConsumedPerSecondWhileUsed: 0.0025,
        OnUsePositionSource: 5,
        ContextActionKey: "ID_INGAMEINTERACTIONS_USE",
        ReleaseTag: "Online.Release.1.26",
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Type.Equipment.Gadget"],
        InventoryItemTypeTags: ["Inventory.ItemType.Gadget"],
        PrimaryActor: new MetalDetectorActorDefinition(
            BlueprintPath: "/Game/Pioneer/Items/Gadgets/MetalDetector_01/BP_Actor_MetalDetector_01",
            ReadDetectionAngle: null,
            HasActiveEffect: true,
            HasEquippedEffect: true,
            HasPingEffect: true,
            HasDetectedEffect: true,
            HasOnBreakSound: true,
            HasOnBreakEffect: true),
        SecondaryActor: new MetalDetectorActorDefinition(
            BlueprintPath: "/Game/Pioneer/Items/Gadgets/MetalDetector_02/BP_Actor_MetalDetector_02",
            ReadDetectionAngle: true,
            HasActiveEffect: true,
            HasEquippedEffect: true,
            HasPingEffect: true,
            HasDetectedEffect: true,
            HasOnBreakSound: true,
            HasOnBreakEffect: true));

    /// <summary>
    /// Companion blueprint details for <c>BP_Item_Camera</c> and <c>BP_ItemActor_CameraGadget</c>.
    /// </summary>
    public static CameraGadgetBlueprintDefinition CameraBlueprint { get; } = new CameraGadgetBlueprintDefinition(
        BlueprintPath: "/Game/Pioneer/Items/Gadgets/Camera/Camera/BP_Item_Camera",
        ActorBlueprintPath: "/Game/Pioneer/Items/Gadgets/Camera/Camera/BP_ItemActor_CameraGadget",
        BaseCameraZoomTimeSeconds: 0.7,
        DefaultApertureFStop: null,
        AllowApertureControl: null,
        AllowManualFocus: null,
        DestroyWhenConsumed: false,
        BlockSprintDuringPrimaryUse: false,
        SelfieAnglePresets:
        [
            new CameraSelfieAnglePreset(40.0, "UI.SelfieAngle.Right"),
            new CameraSelfieAnglePreset(0.0, "UI.SelfieAngle.Center"),
            new CameraSelfieAnglePreset(-30.0, "UI.SelfieAngle.Left")
        ],
        CameraFilterCount: 4);

    /// <summary>
    /// Companion blueprint details for <c>BP_Item_BasicCamera</c> and <c>BP_ItemActor_BasicCamera</c>.
    /// </summary>
    public static CameraGadgetBlueprintDefinition BasicCameraBlueprint { get; } = new CameraGadgetBlueprintDefinition(
        BlueprintPath: "/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/BP_Item_BasicCamera",
        ActorBlueprintPath: "/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/BP_ItemActor_BasicCamera",
        BaseCameraZoomTimeSeconds: 0.7,
        DefaultApertureFStop: 8.0,
        AllowApertureControl: false,
        AllowManualFocus: false,
        DestroyWhenConsumed: false,
        BlockSprintDuringPrimaryUse: false,
        SelfieAnglePresets:
        [
            new CameraSelfieAnglePreset(40.0, "UI.SelfieAngle.Right"),
            new CameraSelfieAnglePreset(0.0, "UI.SelfieAngle.Center"),
            new CameraSelfieAnglePreset(-30.0, "UI.SelfieAngle.Left")
        ],
        CameraFilterCount: 2);

    /// <summary>
    /// Integrated Defibrillator definition decoded from <c>DA_Item_IntegratedDefibrillator</c> and <c>BP_Item_IntegratedDefibrillator</c>.
    /// </summary>
    public static IntegratedDefibrillatorDefinition IntegratedDefibrillator { get; } = new IntegratedDefibrillatorDefinition(
        DataAssetPath: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedDefibrilator/DA_Item_IntegratedDefibrillator",
        ItemClass: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedDefibrilator/BP_Item_IntegratedDefibrillator.BP_Item_IntegratedDefibrillator_C",
        ItemActorClass: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedDefibrilator/BP_ItemActor_IntegratedDefibrillator.BP_ItemActor_IntegratedDefibrillator_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedDefibrilator/SM_IntegratedDefibrillator_01_A.SM_IntegratedDefibrillator_01_A",
        MaterialOverride: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedDefibrilator/MI_IntegratedDefibrillator_01_A.MI_IntegratedDefibrillator_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.IntegratedDefibrillator",
        Weight: null,
        ItemCategory: 2,
        Purpose: 3,
        InputReleasedEndUseReason: 1,
        CanDrop: false,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        NonTransferable: true,
        HoldDurationSeconds: 1.5,
        ContextActionKey: "ID_INTERACTION_REVIVE",
        OnUseEffectDataAsset: "/Game/Pioneer/Effects/DataAssets/Items/DA_Defibrillator_UseProgress.DA_Defibrillator_UseProgress",
        OnUseSecondaryEffectDataAsset: "/Game/Pioneer/Effects/DataAssets/Items/DA_Defibrillator_UseProgress.DA_Defibrillator_UseProgress",
        ReleaseTag: "Online.Release.1.13",
        DevelopmentAvailability: 2,
        StaticLootAvoidGroups: ["Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"],
        InventoryItemTypeTags: ["Inventory.ItemType.Consumable"]);

    /// <summary>
    /// Decoded gameplay effect for integrated binoculars (<c>GE_IntegratedBinoculars_UseBinocularEffect</c>).
    /// </summary>
    public static GadgetCompanionEffectDefinition IntegratedBinocularsEffect { get; } = new GadgetCompanionEffectDefinition(
        EffectClass: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedBinoculars/GE_IntegratedBinoculars_UseBinocularEffect.GE_IntegratedBinoculars_UseBinocularEffect_C",
        DurationPolicy: "Infinite",
        DurationSeconds: null,
        PeriodSeconds: 0.0,
        ExecutePeriodicOnApplication: true,
        PeriodInhibitionPolicy: "NeverReset",
        IsPeriodic: false,
        Modifiers:
        [
            new GadgetEffectModifierDefinition(
                Attribute: "SpottingDistance",
                Operation: "AddBase",
                MagnitudeKind: "ScalableFloat",
                Coefficient: 1000.0,
                PreMultiplyAdditive: 0.0,
                PostMultiplyAdditive: 0.0,
                BackingAttribute: null,
                BackingSource: "Source",
                Snapshot: false)
        ],
        AssetTags: [],
        GrantedTags: []);
}
