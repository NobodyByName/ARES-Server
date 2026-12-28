using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted muzzle or shotgun-muzzle weapon modification <c>ItemDataAsset</c>
/// and its paired Blueprint class default object (<c>Default__BP_Item_WeaponMod_*_C</c>). Fields absent from an asset
/// or referencing unresolved imports remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short mod key (e.g., <c>Muzzle_ExtendedBarrel_02</c>).</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_WeaponMod_*</c> asset.</param>
/// <param name="BlueprintPackage">Unreal package path of the <c>BP_Item_WeaponMod_*</c> asset.</param>
/// <param name="ItemClass">Soft object path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c> on the <c>ItemDataAsset</c>.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags.</param>
/// <param name="StaticLootAvoidGroups">Serialized <c>StaticLootAvoidGroups</c> gameplay tags.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="HasGeneratedBakedModifiers">Serialized <c>ModData.bHasGeneratedBakedModifiers</c>.</param>
/// <param name="VisualRangeAdd">Serialized <c>ModData.VisualStatModifiers.Range.Add</c>, or null when absent.</param>
/// <param name="VisualStabilityAdd">Serialized <c>ModData.VisualStatModifiers.Stability.Add</c>, or null when absent.</param>
/// <param name="VisualStealthAdd">Serialized <c>ModData.VisualStatModifiers.Stealth.Add</c>, or null when absent.</param>
/// <param name="LaunchSpeedAddMultiply">Serialized <c>ModData.BakedModifiersDelta.LaunchSpeed.AddMultiply</c>, or null when absent.</param>
/// <param name="FalloffDistanceAddMultiply">Serialized <c>ModData.BakedModifiersDelta.FalloffDistance.AddMultiply</c>, or null when absent.</param>
/// <param name="VerticalRecoilAddMultiply">Serialized <c>ModData.BakedModifiersDelta.VerticalRecoil.AddMultiply</c>, or null when absent.</param>
/// <param name="BurnRateAddMultiply">Serialized <c>ModData.BakedModifiersDelta.BurnRate.AddMultiply</c>, or null when absent.</param>
/// <param name="BaseDispersionAddMultiply">Serialized <c>ModData.BakedModifiersDelta.BaseDispersion.AddMultiply</c>, or null when absent.</param>
/// <param name="FiringNoiseAi">Serialized <c>ModData.BakedModifiersDelta.FiringNoiseAI</c>, or null when absent.</param>
/// <param name="BitMask">Serialized <c>ModData.BakedModifiersDelta.BitMask</c>, or null when absent.</param>
/// <param name="HasSlotAsset">Whether <c>SlotAsset.IsNull</c> is false on the Blueprint CDO.</param>
/// <param name="PickupEffectsPath">Resolved asset path of <c>PickupEffects</c>, or null when unresolved.</param>
/// <param name="DropEffectsPath">Resolved asset path of <c>DropEffects</c>, or null when unresolved.</param>
/// <param name="PersistenceDataAssetPath">Resolved asset path of <c>PersistenceDataAsset</c>, or null when unresolved.</param>
/// <param name="VisualizedAssetPath">Resolved asset path of <c>ModData.VisualizedAsset</c>, or null when unresolved.</param>
/// <param name="SlotAssetPath">Resolved asset path of <c>SlotAsset</c>, or null when null or unresolved.</param>
/// <param name="ModSlotAssetPath">Resolved asset path of <c>ModSlotAsset</c>, or null when unresolved.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded/unresolved fields; always null.</param>
public sealed record ExtractedMuzzleModDefinition(
    string Name,
    string DataAssetPackage,
    string BlueprintPackage,
    string ItemClass,
    string DefaultPickupMesh,
    double Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    string DialogueObjectTag,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> StaticLootAvoidGroups,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    bool HasGeneratedBakedModifiers,
    double? VisualRangeAdd,
    double? VisualStabilityAdd,
    double? VisualStealthAdd,
    double? LaunchSpeedAddMultiply,
    double? FalloffDistanceAddMultiply,
    double? VerticalRecoilAddMultiply,
    double? BurnRateAddMultiply,
    double? BaseDispersionAddMultiply,
    double? FiringNoiseAi,
    int? BitMask,
    bool HasSlotAsset,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath,
    string? VisualizedAssetPath,
    string? SlotAssetPath,
    string? ModSlotAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified Extended Barrel, Silencer, and Shotgun Choke weapon mod definitions extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedSilencersChokesCatalog
{
    private static readonly ImmutableArray<string> s_staticLootAvoidGroups =
    [
        "Item.Drop.Type.Equipment",
        "Item.Drop.Type.Consumable",
    ];

    private static readonly ImmutableArray<string> s_releaseBaseTags = ["Online.Release.Base"];
    private static readonly ImmutableArray<string> s_muzzleTypeTags = ["Inventory.ItemType.Modification.Firearm.Muzzle"];
    private static readonly ImmutableArray<string> s_shotgunMuzzleTypeTags = ["Inventory.ItemType.Modification.Firearm.ShotgunMuzzle"];

    /// <summary>Extended Barrel II — <c>DA_Item_WeaponMod_Muzzle_ExtendedBarrel_02</c>.</summary>
    public static ExtractedMuzzleModDefinition MuzzleExtendedBarrel02 { get; } = new(
        Name: "Muzzle_ExtendedBarrel_02",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_ExtendedBarrel_02/DA_Item_WeaponMod_Muzzle_ExtendedBarrel_02",
        BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_ExtendedBarrel_02/BP_Item_WeaponMod_Muzzle_ExtendedBarrel_02",
        ItemClass: "/Game/Pioneer/Items/WeaponMod/Muzzle_ExtendedBarrel_02/BP_Item_WeaponMod_Muzzle_ExtendedBarrel_02.BP_Item_WeaponMod_Muzzle_ExtendedBarrel_02_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Muzzle_ExtendedBarrel_02/SM_Muzzle_ExtendedBarrel_02_A.SM_Muzzle_ExtendedBarrel_02_A",
        Weight: 0.5,
        ItemCategory: 8,
        Purpose: 1,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ExtendedBarrelII",
        DropTags: ["Item.Drop.Type.Equipment.Modification.Weapon", "Item.Drop.Tier.Mid"],
        StaticLootAvoidGroups: s_staticLootAvoidGroups,
        Tags: ["Online.Release.1.29"],
        InventoryItemTypeTags: s_muzzleTypeTags,
        HasGeneratedBakedModifiers: true,
        VisualRangeAdd: 8.0,
        VisualStabilityAdd: null,
        VisualStealthAdd: null,
        LaunchSpeedAddMultiply: 1.2,
        FalloffDistanceAddMultiply: 0.9,
        VerticalRecoilAddMultiply: null,
        BurnRateAddMultiply: null,
        BaseDispersionAddMultiply: null,
        FiringNoiseAi: null,
        BitMask: 393216,
        HasSlotAsset: false,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        VisualizedAssetPath: null,
        SlotAssetPath: null,
        ModSlotAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Extended Barrel III — <c>DA_Item_WeaponMod_Muzzle_ExtendedBarrel_03</c>.</summary>
    public static ExtractedMuzzleModDefinition MuzzleExtendedBarrel03 { get; } = new(
        Name: "Muzzle_ExtendedBarrel_03",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_ExtendedBarrel_03/DA_Item_WeaponMod_Muzzle_ExtendedBarrel_03",
        BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_ExtendedBarrel_03/BP_Item_WeaponMod_Muzzle_ExtendedBarrel_03",
        ItemClass: "/Game/Pioneer/Items/WeaponMod/Muzzle_ExtendedBarrel_03/BP_Item_WeaponMod_Muzzle_ExtendedBarrel_03.BP_Item_WeaponMod_Muzzle_ExtendedBarrel_03_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Muzzle_ExtendedBarrel_03/SM_Muzzle_ExtendedBarrel_03_A.SM_Muzzle_ExtendedBarrel_03_A",
        Weight: 0.75,
        ItemCategory: 8,
        Purpose: 1,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ExtendedBarrelIII",
        DropTags: ["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"],
        StaticLootAvoidGroups: s_staticLootAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_muzzleTypeTags,
        HasGeneratedBakedModifiers: true,
        VisualRangeAdd: 12.0,
        VisualStabilityAdd: -4.0,
        VisualStealthAdd: null,
        LaunchSpeedAddMultiply: 1.3,
        FalloffDistanceAddMultiply: 0.85,
        VerticalRecoilAddMultiply: 1.15,
        BurnRateAddMultiply: null,
        BaseDispersionAddMultiply: null,
        FiringNoiseAi: null,
        BitMask: 393472,
        HasSlotAsset: false,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        VisualizedAssetPath: null,
        SlotAssetPath: null,
        ModSlotAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Silencer II — <c>DA_Item_WeaponMod_Muzzle_Silencer_02</c>.</summary>
    public static ExtractedMuzzleModDefinition MuzzleSilencer02 { get; } = new(
        Name: "Muzzle_Silencer_02",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_02/DA_Item_WeaponMod_Muzzle_Silencer_02",
        BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_02/BP_Item_WeaponMod_Muzzle_Silencer_02",
        ItemClass: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_02/BP_Item_WeaponMod_Muzzle_Silencer_02.BP_Item_WeaponMod_Muzzle_Silencer_02_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_02/SM_Muzzle_Silencer_02_A.SM_Muzzle_Silencer_02_A",
        Weight: 0.5,
        ItemCategory: 8,
        Purpose: 1,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Mod.SilencerII",
        DropTags: ["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"],
        StaticLootAvoidGroups: s_staticLootAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_muzzleTypeTags,
        HasGeneratedBakedModifiers: true,
        VisualRangeAdd: null,
        VisualStabilityAdd: null,
        VisualStealthAdd: 40.0,
        LaunchSpeedAddMultiply: null,
        FalloffDistanceAddMultiply: null,
        VerticalRecoilAddMultiply: null,
        BurnRateAddMultiply: null,
        BaseDispersionAddMultiply: null,
        FiringNoiseAi: -20.0,
        BitMask: null,
        HasSlotAsset: true,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        VisualizedAssetPath: null,
        SlotAssetPath: null,
        ModSlotAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Silencer III — <c>DA_Item_WeaponMod_Muzzle_Silencer_03</c>.</summary>
    public static ExtractedMuzzleModDefinition MuzzleSilencer03 { get; } = new(
        Name: "Muzzle_Silencer_03",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_03/DA_Item_WeaponMod_Muzzle_Silencer_03",
        BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_03/BP_Item_WeaponMod_Muzzle_Silencer_03",
        ItemClass: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_03/BP_Item_WeaponMod_Muzzle_Silencer_03.BP_Item_WeaponMod_Muzzle_Silencer_03_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_03/SM_Muzzle_Silencer_03_A.SM_Muzzle_Silencer_03_A",
        Weight: 0.75,
        ItemCategory: 8,
        Purpose: 1,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Mod.SilencerIII",
        DropTags: ["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"],
        StaticLootAvoidGroups: s_staticLootAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_muzzleTypeTags,
        HasGeneratedBakedModifiers: true,
        VisualRangeAdd: null,
        VisualStabilityAdd: null,
        VisualStealthAdd: 50.0,
        LaunchSpeedAddMultiply: null,
        FalloffDistanceAddMultiply: null,
        VerticalRecoilAddMultiply: null,
        BurnRateAddMultiply: 1.2,
        BaseDispersionAddMultiply: null,
        FiringNoiseAi: -25.0,
        BitMask: 64,
        HasSlotAsset: false,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        VisualizedAssetPath: null,
        SlotAssetPath: null,
        ModSlotAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Shotgun Choke I — <c>DA_Item_WeaponMod_ShotgunMuzzle_Choke_01</c>.</summary>
    public static ExtractedMuzzleModDefinition ShotgunMuzzleChoke01 { get; } = new(
        Name: "ShotgunMuzzle_Choke_01",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_01/DA_Item_WeaponMod_ShotgunMuzzle_Choke_01",
        BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_01/BP_Item_WeaponMod_ShotgunMuzzle_Choke_01",
        ItemClass: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_01/BP_Item_WeaponMod_ShotgunMuzzle_Choke_01.BP_Item_WeaponMod_ShotgunMuzzle_Choke_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_01/SM_ShotgunMuzzle_Choke_01_A.SM_ShotgunMuzzle_Choke_01_A",
        Weight: 0.25,
        ItemCategory: 8,
        Purpose: 1,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ShotgunChokeI",
        DropTags: ["Item.Drop.Tier.Low", "Item.Drop.Type.Equipment.Modification.Weapon"],
        StaticLootAvoidGroups: s_staticLootAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_shotgunMuzzleTypeTags,
        HasGeneratedBakedModifiers: true,
        VisualRangeAdd: 4.0,
        VisualStabilityAdd: null,
        VisualStealthAdd: null,
        LaunchSpeedAddMultiply: null,
        FalloffDistanceAddMultiply: null,
        VerticalRecoilAddMultiply: null,
        BurnRateAddMultiply: null,
        BaseDispersionAddMultiply: 0.9,
        FiringNoiseAi: null,
        BitMask: 16384,
        HasSlotAsset: false,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        VisualizedAssetPath: null,
        SlotAssetPath: null,
        ModSlotAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Shotgun Choke II — <c>DA_Item_WeaponMod_ShotgunMuzzle_Choke_02</c>.</summary>
    public static ExtractedMuzzleModDefinition ShotgunMuzzleChoke02 { get; } = new(
        Name: "ShotgunMuzzle_Choke_02",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_02/DA_Item_WeaponMod_ShotgunMuzzle_Choke_02",
        BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_02/BP_Item_WeaponMod_ShotgunMuzzle_Choke_02",
        ItemClass: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_02/BP_Item_WeaponMod_ShotgunMuzzle_Choke_02.BP_Item_WeaponMod_ShotgunMuzzle_Choke_02_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_02/SM_BarrelExt_Choke_Shotgun_01_A.SM_BarrelExt_Choke_Shotgun_01_A",
        Weight: 0.5,
        ItemCategory: 8,
        Purpose: 1,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ShotgunChokeII",
        DropTags: ["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Modification.Weapon"],
        StaticLootAvoidGroups: s_staticLootAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_shotgunMuzzleTypeTags,
        HasGeneratedBakedModifiers: true,
        VisualRangeAdd: 6.0,
        VisualStabilityAdd: null,
        VisualStealthAdd: null,
        LaunchSpeedAddMultiply: null,
        FalloffDistanceAddMultiply: null,
        VerticalRecoilAddMultiply: null,
        BurnRateAddMultiply: null,
        BaseDispersionAddMultiply: 0.8,
        FiringNoiseAi: null,
        BitMask: 16384,
        HasSlotAsset: false,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        VisualizedAssetPath: null,
        SlotAssetPath: null,
        ModSlotAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Shotgun Choke III — <c>DA_Item_WeaponMod_ShotgunMuzzle_Choke_03</c>.</summary>
    public static ExtractedMuzzleModDefinition ShotgunMuzzleChoke03 { get; } = new(
        Name: "ShotgunMuzzle_Choke_03",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_03/DA_Item_WeaponMod_ShotgunMuzzle_Choke_03",
        BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_03/BP_Item_WeaponMod_ShotgunMuzzle_Choke_03",
        ItemClass: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_03/BP_Item_WeaponMod_ShotgunMuzzle_Choke_03.BP_Item_WeaponMod_ShotgunMuzzle_Choke_03_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_03/SM_Muzzle_Choke_03_A.SM_Muzzle_Choke_03_A",
        Weight: 0.75,
        ItemCategory: 8,
        Purpose: 1,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ShotgunChokeIII",
        DropTags: ["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"],
        StaticLootAvoidGroups: s_staticLootAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_shotgunMuzzleTypeTags,
        HasGeneratedBakedModifiers: true,
        VisualRangeAdd: 8.0,
        VisualStabilityAdd: null,
        VisualStealthAdd: null,
        LaunchSpeedAddMultiply: null,
        FalloffDistanceAddMultiply: null,
        VerticalRecoilAddMultiply: null,
        BurnRateAddMultiply: 1.2,
        BaseDispersionAddMultiply: 0.7,
        FiringNoiseAi: null,
        BitMask: 16448,
        HasSlotAsset: false,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        VisualizedAssetPath: null,
        SlotAssetPath: null,
        ModSlotAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Shotgun Silencer — <c>DA_Item_WeaponMod_ShotgunMuzzle_Silencer_01</c>.</summary>
    public static ExtractedMuzzleModDefinition ShotgunMuzzleSilencer01 { get; } = new(
        Name: "ShotgunMuzzle_Silencer_01",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Silencer_01/DA_Item_WeaponMod_ShotgunMuzzle_Silencer_01",
        BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Silencer_01/BP_Item_WeaponMod_ShotgunMuzzle_Silencer_01",
        ItemClass: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Silencer_01/BP_Item_WeaponMod_ShotgunMuzzle_Silencer_01.BP_Item_WeaponMod_ShotgunMuzzle_Silencer_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Silencer_01/SM_ShotgunMuzzle_Silencer_01_A.SM_ShotgunMuzzle_Silencer_01_A",
        Weight: 0.5,
        ItemCategory: 8,
        Purpose: 1,
        DevelopmentAvailability: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ShotgunSilencer",
        DropTags: ["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"],
        StaticLootAvoidGroups: s_staticLootAvoidGroups,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_shotgunMuzzleTypeTags,
        HasGeneratedBakedModifiers: true,
        VisualRangeAdd: null,
        VisualStabilityAdd: null,
        VisualStealthAdd: 40.0,
        LaunchSpeedAddMultiply: null,
        FalloffDistanceAddMultiply: null,
        VerticalRecoilAddMultiply: null,
        BurnRateAddMultiply: null,
        BaseDispersionAddMultiply: null,
        FiringNoiseAi: -20.0,
        BitMask: null,
        HasSlotAsset: true,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        VisualizedAssetPath: null,
        SlotAssetPath: null,
        ModSlotAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All eight extracted muzzle and shotgun-muzzle weapon mod definitions.</summary>
    public static ImmutableArray<ExtractedMuzzleModDefinition> All { get; } =
    [
        MuzzleExtendedBarrel02,
        MuzzleExtendedBarrel03,
        MuzzleSilencer02,
        MuzzleSilencer03,
        ShotgunMuzzleChoke01,
        ShotgunMuzzleChoke02,
        ShotgunMuzzleChoke03,
        ShotgunMuzzleSilencer01,
    ];
}
