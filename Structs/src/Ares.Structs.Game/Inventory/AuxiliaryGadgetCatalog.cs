using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted <c>ItemDataAsset</c> metadata for a camera, metal detector, or augment-integrated gadget item.
/// Fields omitted from the serialized game asset remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="TechnicalName">Asset name of the <c>DA_Item_*</c> data asset.</param>
/// <param name="AssetPath">Full package path of the <c>DA_Item_*</c> data asset.</param>
/// <param name="ItemClass">Blueprint class path from <c>ItemClass</c>.</param>
/// <param name="ItemActorClass">Actor Blueprint class path from <c>ItemActorClass</c>.</param>
/// <param name="DefaultPickupMesh">Static mesh path from <c>DefaultPickupMesh</c>.</param>
/// <param name="DialogueObjectTag">Gameplay tag from <c>DialogueObjectTag</c>.</param>
/// <param name="Weight">Item weight from <c>Weight</c>, or <see langword="null"/> when omitted.</param>
/// <param name="ItemCategory">Numeric <c>ItemCategory</c> value.</param>
/// <param name="Purpose">Numeric <c>Purpose</c> value.</param>
/// <param name="DevelopmentAvailability">Numeric <c>DevelopmentAvailability</c> value.</param>
/// <param name="EquipTime">Equip time in seconds from <c>EquipTime</c>.</param>
/// <param name="UnequipTime">Unequip time in seconds from <c>UnequipTime</c>.</param>
/// <param name="UnequipTimeToItems">Unequip-to-items time in seconds from <c>UnequipTimeToItems</c>.</param>
/// <param name="EnablesZoom">Value of <c>bEnablesZoom</c>, or <see langword="null"/> when omitted.</param>
/// <param name="CanDrop">Value of <c>CanDrop</c>, or <see langword="null"/> when omitted.</param>
/// <param name="ConsumedOnUse">Value of <c>bConsumedOnUse</c>, or <see langword="null"/> when omitted.</param>
/// <param name="ConsumedOnUseSecondary">Value of <c>bConsumedOnUseSecondary</c>, or <see langword="null"/> when omitted.</param>
/// <param name="NonTransferable">Value of <c>bNonTransferable</c>, or <see langword="null"/> when omitted.</param>
/// <param name="InputReleasedEndUseReason">Value of <c>InputReleasedEndUseReason</c>, or <see langword="null"/> when omitted.</param>
/// <param name="DurabilityConsumedOnUse">Value of <c>DurabilityConsumedOnUse</c>, or <see langword="null"/> when omitted.</param>
/// <param name="DurabilityConsumedPerSecondWhileUsed">Value of <c>DurabilityConsumedPerSecondWhileUsed</c>, or <see langword="null"/> when omitted.</param>
/// <param name="Tags">Gameplay tags from <c>Tags</c>.</param>
/// <param name="InventoryItemTypeTags">Gameplay tags from <c>InventoryItemTypeTags</c>.</param>
/// <param name="DropTags">Gameplay tags from <c>DropTags</c>.</param>
/// <param name="DisplayTags">Gameplay tags from <c>DisplayTags</c>.</param>
/// <param name="StaticLootAvoidGroups">Gameplay tags from <c>StaticLootAvoidGroups</c>.</param>
/// <param name="OnUseEffectAsset">Effect data asset path from <c>OnUseEffect.EffectDataAsset</c>, or <see langword="null"/>.</param>
/// <param name="OnUseSecondaryEffectAsset">Effect data asset path from <c>OnUseSecondaryEffect.EffectDataAsset</c>, or <see langword="null"/>.</param>
/// <param name="OnUseSecondaryEndedEffectAsset">Effect data asset path from <c>OnUseSecondaryEffect.UseEndedEffectDataAsset</c>, or <see langword="null"/>.</param>
/// <param name="OnTriggerEffectAsset">Effect data asset path from <c>OnTriggerEffect.EffectDataAsset</c>, or <see langword="null"/>.</param>
/// <param name="OnTriggerLocalOverrideEffectAsset">Effect data asset path from <c>OnTriggerEffect.LocalPlayerEffectDataAssetOverride</c>, or <see langword="null"/>.</param>
/// <param name="OnTriggerEffectSocketName">Socket name from <c>OnTriggerEffect.ItemEffectSocketName</c>, or <see langword="null"/>.</param>
public sealed record AuxiliaryGadgetEntry(
    string TechnicalName,
    string AssetPath,
    string ItemClass,
    string ItemActorClass,
    string DefaultPickupMesh,
    string DialogueObjectTag,
    double? Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    double EquipTime,
    double UnequipTime,
    double UnequipTimeToItems,
    bool? EnablesZoom,
    bool? CanDrop,
    bool? ConsumedOnUse,
    bool? ConsumedOnUseSecondary,
    bool? NonTransferable,
    int? InputReleasedEndUseReason,
    double? DurabilityConsumedOnUse,
    double? DurabilityConsumedPerSecondWhileUsed,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> DisplayTags,
    ImmutableArray<string> StaticLootAvoidGroups,
    string? OnUseEffectAsset,
    string? OnUseSecondaryEffectAsset,
    string? OnUseSecondaryEndedEffectAsset,
    string? OnTriggerEffectAsset,
    string? OnTriggerLocalOverrideEffectAsset,
    string? OnTriggerEffectSocketName);

/// <summary>
/// Verified catalog of camera, metal detector, and augment-integrated item data assets extracted from
/// Arc Raiders client data.
/// </summary>
public static class AuxiliaryGadgetCatalog
{
    /// <summary>Extracted definition for <c>DA_Item_Camera</c>.</summary>
    public static readonly AuxiliaryGadgetEntry Camera = new(
        TechnicalName: "DA_Item_Camera",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Camera/DA_Item_Camera",
        ItemClass: "/Game/Pioneer/Items/Gadgets/Camera/Camera/BP_Item_Camera.BP_Item_Camera_C",
        ItemActorClass: "/Game/Pioneer/Items/Gadgets/Camera/Camera/BP_ItemActor_CameraGadget.BP_ItemActor_CameraGadget_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Gadgets/Camera/Camera/SM_AdvancedCamera_01_A_DropItem.SM_AdvancedCamera_01_A_DropItem",
        DialogueObjectTag: "DialogueBucketParameter.Item.AdvancedCamera",
        Weight: 0.5,
        ItemCategory: 9,
        Purpose: 12,
        DevelopmentAvailability: 2,
        EquipTime: 0.35,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        EnablesZoom: true,
        CanDrop: null,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        NonTransferable: null,
        InputReleasedEndUseReason: null,
        DurabilityConsumedOnUse: null,
        DurabilityConsumedPerSecondWhileUsed: null,
        Tags: ["Online.Release.2.0"],
        InventoryItemTypeTags: ["Inventory.ItemType.Gadget"],
        DropTags: [],
        DisplayTags: ["UI.Crosshair.Scope.Camera"],
        StaticLootAvoidGroups: [],
        OnUseEffectAsset: null,
        OnUseSecondaryEffectAsset: null,
        OnUseSecondaryEndedEffectAsset: null,
        OnTriggerEffectAsset: "/Game/Pioneer/Items/Gadgets/Camera/Shared/DA_CameraFlash.DA_CameraFlash",
        OnTriggerLocalOverrideEffectAsset: "/Game/Pioneer/Items/Gadgets/Camera/Shared/DA_CameraFlash_Local.DA_CameraFlash_Local",
        OnTriggerEffectSocketName: "Flash");

    /// <summary>Extracted definition for <c>DA_Item_BasicCamera</c>.</summary>
    public static readonly AuxiliaryGadgetEntry BasicCamera = new(
        TechnicalName: "DA_Item_BasicCamera",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/DA_Item_BasicCamera",
        ItemClass: "/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/BP_Item_BasicCamera.BP_Item_BasicCamera_C",
        ItemActorClass: "/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/BP_ItemActor_BasicCamera.BP_ItemActor_BasicCamera_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/SM_BasicCamera_01_A.SM_BasicCamera_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.BasicCamera",
        Weight: 0.5,
        ItemCategory: 9,
        Purpose: 12,
        DevelopmentAvailability: 2,
        EquipTime: 0.35,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        EnablesZoom: true,
        CanDrop: null,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        NonTransferable: null,
        InputReleasedEndUseReason: null,
        DurabilityConsumedOnUse: null,
        DurabilityConsumedPerSecondWhileUsed: null,
        Tags: ["Online.Release.2.0"],
        InventoryItemTypeTags: ["Inventory.ItemType.Gadget"],
        DropTags: [],
        DisplayTags: ["UI.Crosshair.Scope.Camera"],
        StaticLootAvoidGroups: [],
        OnUseEffectAsset: null,
        OnUseSecondaryEffectAsset: null,
        OnUseSecondaryEndedEffectAsset: null,
        OnTriggerEffectAsset: "/Game/Pioneer/Items/Gadgets/Camera/Shared/DA_CameraFlash.DA_CameraFlash",
        OnTriggerLocalOverrideEffectAsset: "/Game/Pioneer/Items/Gadgets/Camera/Shared/DA_CameraFlash_Local.DA_CameraFlash_Local",
        OnTriggerEffectSocketName: "Flash");

    /// <summary>Extracted definition for <c>DA_Item_MetalDetector_02</c>.</summary>
    public static readonly AuxiliaryGadgetEntry MetalDetector02 = new(
        TechnicalName: "DA_Item_MetalDetector_02",
        AssetPath: "/Game/Pioneer/Items/Gadgets/MetalDetector_02/DA_Item_MetalDetector_02",
        ItemClass: "/Game/Pioneer/Items/Gadgets/MetalDetector_02/BP_Gadget_MetalDetector_02.BP_Gadget_MetalDetector_02_C",
        ItemActorClass: "/Game/Pioneer/Items/Gadgets/MetalDetector_02/BP_Actor_MetalDetector_02.BP_Actor_MetalDetector_02_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Gadgets/MetalDetector_02/SM_MetalDetector_02_A.SM_MetalDetector_02_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.MountaineersDetector",
        Weight: 1,
        ItemCategory: 9,
        Purpose: 1,
        DevelopmentAvailability: 2,
        EquipTime: 0.35,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        EnablesZoom: null,
        CanDrop: false,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        NonTransferable: null,
        InputReleasedEndUseReason: null,
        DurabilityConsumedOnUse: 0.005,
        DurabilityConsumedPerSecondWhileUsed: 0.0025,
        Tags: ["Online.Release.2.0"],
        InventoryItemTypeTags: ["Inventory.ItemType.Gadget"],
        DropTags: ["Item.Drop.Type.Equipment.Gadget"],
        DisplayTags: [],
        StaticLootAvoidGroups: [],
        OnUseEffectAsset: null,
        OnUseSecondaryEffectAsset: null,
        OnUseSecondaryEndedEffectAsset: null,
        OnTriggerEffectAsset: null,
        OnTriggerLocalOverrideEffectAsset: null,
        OnTriggerEffectSocketName: null);

    /// <summary>Extracted definition for <c>DA_Item_IntegratedShieldRepair</c>.</summary>
    public static readonly AuxiliaryGadgetEntry IntegratedShieldRepair = new(
        TechnicalName: "DA_Item_IntegratedShieldRepair",
        AssetPath: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedShieldRepair/DA_Item_IntegratedShieldRepair",
        ItemClass: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedShieldRepair/BP_Item_IntegratedShieldRepair.BP_Item_IntegratedShieldRepair_C",
        ItemActorClass: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedShieldRepair/BP_ItemActor_IntegratedShieldRepair_Temp.BP_ItemActor_IntegratedShieldRepair_Temp_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedShieldRepair/SM_ArmorPatcher_02_KineticAddon_A.SM_ArmorPatcher_02_KineticAddon_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.IntegratedShieldRecharger",
        Weight: null,
        ItemCategory: 2,
        Purpose: 3,
        DevelopmentAvailability: 2,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        EnablesZoom: null,
        CanDrop: false,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        NonTransferable: true,
        InputReleasedEndUseReason: 1,
        DurabilityConsumedOnUse: null,
        DurabilityConsumedPerSecondWhileUsed: null,
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Consumable"],
        DropTags: [],
        DisplayTags: [],
        StaticLootAvoidGroups: ["Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"],
        OnUseEffectAsset: "/Game/Pioneer/Effects/DataAssets/Items/DA_ArmourPatcher_Use.DA_ArmourPatcher_Use",
        OnUseSecondaryEffectAsset: "/Game/Pioneer/Effects/DataAssets/Items/DA_ArmourPatcher_Use.DA_ArmourPatcher_Use",
        OnUseSecondaryEndedEffectAsset: null,
        OnTriggerEffectAsset: null,
        OnTriggerLocalOverrideEffectAsset: null,
        OnTriggerEffectSocketName: null);

    /// <summary>Extracted definition for <c>DA_Item_IntegratedBinoculars</c>.</summary>
    public static readonly AuxiliaryGadgetEntry IntegratedBinoculars = new(
        TechnicalName: "DA_Item_IntegratedBinoculars",
        AssetPath: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedBinoculars/DA_Item_IntegratedBinoculars",
        ItemClass: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedBinoculars/BP_Item_IntegratedBinoculars.BP_Item_IntegratedBinoculars_C",
        ItemActorClass: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedBinoculars/BP_ItemActor_IntegratedBinoculars.BP_ItemActor_IntegratedBinoculars_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedBinoculars/SM_IntegratedBinoculars_01_A.SM_IntegratedBinoculars_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.IntegratedBinoculars",
        Weight: null,
        ItemCategory: 9,
        Purpose: 1,
        DevelopmentAvailability: 2,
        EquipTime: 0.35,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        EnablesZoom: true,
        CanDrop: false,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        NonTransferable: true,
        InputReleasedEndUseReason: null,
        DurabilityConsumedOnUse: null,
        DurabilityConsumedPerSecondWhileUsed: null,
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Gadget"],
        DropTags: ["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Gadget"],
        DisplayTags: ["UI.Crosshair.Scope.Binoculars", "UI.HUD.SimpleItemWithContextAndCount"],
        StaticLootAvoidGroups: [],
        OnUseEffectAsset: "/Game/Pioneer/Items/Shared/Effects/DA_BinocularsMagSwitch.DA_BinocularsMagSwitch",
        OnUseSecondaryEffectAsset: "/Game/Pioneer/Effects/DataAssets/Items/DA_UseBinoculars.DA_UseBinoculars",
        OnUseSecondaryEndedEffectAsset: "/Game/Pioneer/Items/Shared/Effects/DA_BinocularsEnd.DA_BinocularsEnd",
        OnTriggerEffectAsset: null,
        OnTriggerLocalOverrideEffectAsset: null,
        OnTriggerEffectSocketName: null);

    /// <summary>All verified definitions in this batch.</summary>
    public static readonly ImmutableArray<AuxiliaryGadgetEntry> All =
    [
        Camera,
        BasicCamera,
        MetalDetector02,
        IntegratedShieldRepair,
        IntegratedBinoculars,
    ];

    /// <summary>Finds a catalog entry by <see cref="AuxiliaryGadgetEntry.TechnicalName"/> (case-insensitive).</summary>
    /// <param name="technicalName">The <c>DA_Item_*</c> technical name to look up.</param>
    /// <returns>The matching entry, or <see langword="null"/> when absent.</returns>
    public static AuxiliaryGadgetEntry? FindByTechnicalName(string technicalName)
    {
        foreach (AuxiliaryGadgetEntry entry in All)
        {
            if (string.Equals(entry.TechnicalName, technicalName, StringComparison.OrdinalIgnoreCase))
            {
                return entry;
            }
        }

        return null;
    }
}
