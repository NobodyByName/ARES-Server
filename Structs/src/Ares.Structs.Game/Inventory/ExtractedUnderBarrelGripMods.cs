using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted underbarrel grip weapon modification Blueprint CDO and its paired
/// <c>ItemDataAsset</c>. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical mod name (for example <c>UnderBarrel_AngledGrip_03</c>).</param>
/// <param name="BlueprintPackage">Unreal package path of the <c>BP_Item_WeaponMod_*</c> asset.</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_WeaponMod_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c> on the <c>ItemDataAsset</c>.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags.</param>
/// <param name="StaticLootAvoidGroups">Serialized <c>StaticLootAvoidGroups</c> gameplay tags.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="HasGeneratedBakedModifiers">Serialized <c>ModData.bHasGeneratedBakedModifiers</c>.</param>
/// <param name="VisualizedAssetImport">Raw import index of <c>ModData.VisualizedAsset</c>.</param>
/// <param name="VisualStatStabilityAdd">Serialized <c>ModData.VisualStatModifiers.Stability.Add</c>, or <c>null</c> when absent.</param>
/// <param name="VisualStatAgilityAdd">Serialized <c>ModData.VisualStatModifiers.Agility.Add</c>, or <c>null</c> when absent.</param>
/// <param name="HorizontalRecoilAddMultiply">Serialized <c>ModData.BakedModifiersDelta.HorizontalRecoil.AddMultiply</c>, or <c>null</c> when absent.</param>
/// <param name="VerticalRecoilAddMultiply">Serialized <c>ModData.BakedModifiersDelta.VerticalRecoil.AddMultiply</c>, or <c>null</c> when absent.</param>
/// <param name="ZoomSpeedAddMultiply">Serialized <c>ModData.BakedModifiersDelta.ZoomSpeed.AddMultiply</c>, or <c>null</c> when absent.</param>
/// <param name="BakedModifiersBitMask">Serialized <c>ModData.BakedModifiersDelta.BitMask</c>, or <c>null</c> when absent.</param>
/// <param name="ItemDataAssetPath">Resolved asset path of <c>ItemDataAsset</c>, or <c>null</c> when serialized as null.</param>
/// <param name="PersistenceDataAssetPath">Resolved asset path of <c>PersistenceDataAsset</c>, or <c>null</c> when unresolved.</param>
/// <param name="PickupEffectsPath">Resolved asset path of <c>PickupEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DropEffectsPath">Resolved asset path of <c>DropEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="BlueprintCdoReadComplete">Whether the Blueprint CDO export decoded completely.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded or unresolved fields; always <c>null</c>.</param>
public sealed record ExtractedUnderBarrelGripModDefinition(
    string Name,
    string BlueprintPackage,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    double Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    string DialogueObjectTag,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> StaticLootAvoidGroups,
    ImmutableArray<string> Tags,
    bool HasGeneratedBakedModifiers,
    int VisualizedAssetImport,
    double? VisualStatStabilityAdd,
    double? VisualStatAgilityAdd,
    double? HorizontalRecoilAddMultiply,
    double? VerticalRecoilAddMultiply,
    double? ZoomSpeedAddMultiply,
    int? BakedModifiersBitMask,
    string? ItemDataAssetPath,
    string? PersistenceDataAssetPath,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    bool BlueprintCdoReadComplete,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Final five extracted underbarrel grip weapon mod definitions from cooked <c>next-batch-weapon-mods-6.json</c>.
/// Absent, null, and unresolved asset reference paths remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedUnderBarrelGripMods
{
    private const string WeaponModDropTag = "Item.Drop.Type.Equipment.Modification.Weapon";
    private const string UnderBarrelItemTypeTag = "Inventory.ItemType.Modification.Firearm.UnderBarrel";

    private static readonly ImmutableArray<string> s_sharedAvoidGroups =
        ["Item.Drop.Type.Equipment", "Item.Drop.Type.Consumable"];

    private static readonly ImmutableArray<string> s_sharedReleaseTags = ["Online.Release.Base"];
    private static readonly ImmutableArray<string> s_underBarrelTypeTags = [UnderBarrelItemTypeTag];

    /// <summary>Angled Grip III — <c>UnderBarrel_AngledGrip_03</c>.</summary>
    public static ExtractedUnderBarrelGripModDefinition UnderBarrelAngledGrip03 { get; } =
        new ExtractedUnderBarrelGripModDefinition(
            Name: "UnderBarrel_AngledGrip_03",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_03/BP_Item_WeaponMod_UnderBarrel_AngledGrip_03",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_03/DA_Item_WeaponMod_UnderBarrel_AngledGrip_03",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_03/BP_Item_WeaponMod_UnderBarrel_AngledGrip_03.BP_Item_WeaponMod_UnderBarrel_AngledGrip_03_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_03/SM_UnderBarrel_AngledGrip_03.SM_UnderBarrel_AngledGrip_03",
            Weight: 0.75,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.AngledGripIII",
            InventoryItemTypeTags: s_underBarrelTypeTags,
            DropTags: ["Item.Drop.Tier.High", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_sharedReleaseTags,
            HasGeneratedBakedModifiers: true,
            VisualizedAssetImport: -26,
            VisualStatStabilityAdd: 8,
            VisualStatAgilityAdd: -4,
            HorizontalRecoilAddMultiply: 0.6,
            VerticalRecoilAddMultiply: null,
            ZoomSpeedAddMultiply: 0.7,
            BakedModifiersBitMask: 65664,
            ItemDataAssetPath: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Horizontal Grip — <c>UnderBarrel_HorizontalGrip_01</c> (under <c>UnderBarrel_FoldableGrip_01</c>).</summary>
    public static ExtractedUnderBarrelGripModDefinition UnderBarrelHorizontalGrip01 { get; } =
        new ExtractedUnderBarrelGripModDefinition(
            Name: "UnderBarrel_HorizontalGrip_01",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_FoldableGrip_01/BP_Item_WeaponMod_UnderBarrel_HorizontalGrip_01",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_FoldableGrip_01/DA_Item_WeaponMod_UnderBarrel_HorizontalGrip_01",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_FoldableGrip_01/BP_Item_WeaponMod_UnderBarrel_HorizontalGrip_01.BP_Item_WeaponMod_UnderBarrel_HorizontalGrip_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_FoldableGrip_01/SM_UnderBarrel_HorizontalGrip_01_A.SM_UnderBarrel_HorizontalGrip_01_A",
            Weight: 0.5,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.HorizontalGrip",
            InventoryItemTypeTags: s_underBarrelTypeTags,
            DropTags: ["Item.Drop.Tier.High", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_sharedReleaseTags,
            HasGeneratedBakedModifiers: true,
            VisualizedAssetImport: -26,
            VisualStatStabilityAdd: 10,
            VisualStatAgilityAdd: -4,
            HorizontalRecoilAddMultiply: 0.7,
            VerticalRecoilAddMultiply: 0.7,
            ZoomSpeedAddMultiply: 0.7,
            BakedModifiersBitMask: 65920,
            ItemDataAssetPath: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Vertical Grip I — <c>UnderBarrel_VerticalGrip_01</c>.</summary>
    public static ExtractedUnderBarrelGripModDefinition UnderBarrelVerticalGrip01 { get; } =
        new ExtractedUnderBarrelGripModDefinition(
            Name: "UnderBarrel_VerticalGrip_01",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_01/BP_Item_WeaponMod_UnderBarrel_VerticalGrip_01",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_01/DA_Item_WeaponMod_UnderBarrel_VerticalGrip_01",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_01/BP_Item_WeaponMod_UnderBarrel_VerticalGrip_01.BP_Item_WeaponMod_UnderBarrel_VerticalGrip_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_01/SM_UnderBarrel_VerticalGrip_01_A.SM_UnderBarrel_VerticalGrip_01_A",
            Weight: 0.25,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.VerticalGripI",
            InventoryItemTypeTags: s_underBarrelTypeTags,
            DropTags: ["Item.Drop.Tier.Low", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_sharedReleaseTags,
            HasGeneratedBakedModifiers: true,
            VisualizedAssetImport: -26,
            VisualStatStabilityAdd: 4,
            VisualStatAgilityAdd: null,
            HorizontalRecoilAddMultiply: null,
            VerticalRecoilAddMultiply: 0.8,
            ZoomSpeedAddMultiply: null,
            BakedModifiersBitMask: 256,
            ItemDataAssetPath: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Vertical Grip II — <c>UnderBarrel_VerticalGrip_02</c>.</summary>
    public static ExtractedUnderBarrelGripModDefinition UnderBarrelVerticalGrip02 { get; } =
        new ExtractedUnderBarrelGripModDefinition(
            Name: "UnderBarrel_VerticalGrip_02",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_02/BP_Item_WeaponMod_UnderBarrel_VerticalGrip_02",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_02/DA_Item_WeaponMod_UnderBarrel_VerticalGrip_02",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_02/BP_Item_WeaponMod_UnderBarrel_VerticalGrip_02.BP_Item_WeaponMod_UnderBarrel_VerticalGrip_02_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_02/SM_UnderBarrel_VerticalGrip_02_A.SM_UnderBarrel_VerticalGrip_02_A",
            Weight: 0.5,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.VerticalGripII",
            InventoryItemTypeTags: s_underBarrelTypeTags,
            DropTags: ["Item.Drop.Tier.Mid", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_sharedReleaseTags,
            HasGeneratedBakedModifiers: true,
            VisualizedAssetImport: -26,
            VisualStatStabilityAdd: 6,
            VisualStatAgilityAdd: null,
            HorizontalRecoilAddMultiply: null,
            VerticalRecoilAddMultiply: 0.7,
            ZoomSpeedAddMultiply: null,
            BakedModifiersBitMask: 256,
            ItemDataAssetPath: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Vertical Grip III — <c>UnderBarrel_VerticalGrip_03</c>.</summary>
    public static ExtractedUnderBarrelGripModDefinition UnderBarrelVerticalGrip03 { get; } =
        new ExtractedUnderBarrelGripModDefinition(
            Name: "UnderBarrel_VerticalGrip_03",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_03/BP_Item_WeaponMod_UnderBarrel_VerticalGrip_03",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_03/DA_Item_WeaponMod_UnderBarrel_VerticalGrip_03",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_03/BP_Item_WeaponMod_UnderBarrel_VerticalGrip_03.BP_Item_WeaponMod_UnderBarrel_VerticalGrip_03_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_03/SM_UnderBarrel_VerticalGrip_03_A.SM_UnderBarrel_VerticalGrip_03_A",
            Weight: 0.75,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.VerticalGripIII",
            InventoryItemTypeTags: s_underBarrelTypeTags,
            DropTags: ["Item.Drop.Tier.High", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_sharedReleaseTags,
            HasGeneratedBakedModifiers: true,
            VisualizedAssetImport: -26,
            VisualStatStabilityAdd: 8,
            VisualStatAgilityAdd: -4,
            HorizontalRecoilAddMultiply: null,
            VerticalRecoilAddMultiply: 0.6,
            ZoomSpeedAddMultiply: 0.7,
            BakedModifiersBitMask: 65792,
            ItemDataAssetPath: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All five extracted underbarrel grip weapon mod definitions.</summary>
    public static ImmutableArray<ExtractedUnderBarrelGripModDefinition> All { get; } =
    [
        UnderBarrelAngledGrip03,
        UnderBarrelHorizontalGrip01,
        UnderBarrelVerticalGrip01,
        UnderBarrelVerticalGrip02,
        UnderBarrelVerticalGrip03,
    ];
}
