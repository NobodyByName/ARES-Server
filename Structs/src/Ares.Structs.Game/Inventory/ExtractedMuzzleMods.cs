using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted weapon mod Blueprint CDO and its paired <c>ItemDataAsset</c> from
/// <c>next-batch-weapon-mods-3.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical mod name (for example <c>Muzzle_Brake_01</c>).</param>
/// <param name="BlueprintPackage">Unreal package path of the <c>BP_Item_WeaponMod_*</c> asset.</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_WeaponMod_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="ClipSizeAdd">Serialized <c>ModData.BakedModifiersDelta.ClipSize.Add</c>, or <c>null</c> when absent.</param>
/// <param name="BurnRateAddMultiply">Serialized <c>ModData.BakedModifiersDelta.BurnRate.AddMultiply</c>, or <c>null</c> when absent.</param>
/// <param name="HorizontalRecoilAddMultiply">Serialized <c>ModData.BakedModifiersDelta.HorizontalRecoil.AddMultiply</c>, or <c>null</c> when absent.</param>
/// <param name="VerticalRecoilAddMultiply">Serialized <c>ModData.BakedModifiersDelta.VerticalRecoil.AddMultiply</c>, or <c>null</c> when absent.</param>
/// <param name="FireDispersionMaxAddMultiply">Serialized <c>ModData.BakedModifiersDelta.FireDispersionMax.AddMultiply</c>, or <c>null</c> when absent.</param>
/// <param name="FireDispersionGainAddMultiply">Serialized <c>ModData.BakedModifiersDelta.FireDispersionGain.AddMultiply</c>, or <c>null</c> when absent.</param>
/// <param name="LaunchSpeedAddMultiply">Serialized <c>ModData.BakedModifiersDelta.LaunchSpeed.AddMultiply</c>, or <c>null</c> when absent.</param>
/// <param name="FalloffDistanceAddMultiply">Serialized <c>ModData.BakedModifiersDelta.FalloffDistance.AddMultiply</c>, or <c>null</c> when absent.</param>
/// <param name="BakedModifiersBitMask">Serialized <c>ModData.BakedModifiersDelta.BitMask</c>.</param>
/// <param name="HasGeneratedBakedModifiers">Serialized <c>ModData.bHasGeneratedBakedModifiers</c>.</param>
/// <param name="VisualizedAssetImport">Raw import index of <c>ModData.VisualizedAsset</c>, or <c>null</c> when absent.</param>
/// <param name="VisualStatStabilityAdd">Serialized <c>ModData.VisualStatModifiers.Stability.Add</c>, or <c>null</c> when absent.</param>
/// <param name="VisualStatRangeAdd">Serialized <c>ModData.VisualStatModifiers.Range.Add</c>, or <c>null</c> when absent.</param>
/// <param name="ModSlotAssetImport">Raw import index of <c>ModSlotAsset</c>.</param>
/// <param name="SlotAssetImport">Raw import index of <c>SlotAsset</c>, or <c>null</c> when serialized as null.</param>
/// <param name="ItemDataAssetImport">Raw import index of <c>ItemDataAsset</c>.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags.</param>
/// <param name="StaticLootAvoidGroups">Serialized <c>StaticLootAvoidGroups</c> gameplay tags.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="VisualOverrideTags">Tag names from <c>ModData.VisualAssetOverrides</c> tag dictionaries.</param>
/// <param name="PersistenceDataAssetPath">Asset path of <c>PersistenceDataAsset</c>, or <c>null</c> when unresolved.</param>
/// <param name="PickupEffectsPath">Asset path of <c>PickupEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DropEffectsPath">Asset path of <c>DropEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="BlueprintCdoReadComplete">Whether the Blueprint CDO export decoded completely.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record ExtractedMuzzleModDefinition(
    string Name,
    string BlueprintPackage,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    double Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int? ClipSizeAdd,
    double? BurnRateAddMultiply,
    double? HorizontalRecoilAddMultiply,
    double? VerticalRecoilAddMultiply,
    double? FireDispersionMaxAddMultiply,
    double? FireDispersionGainAddMultiply,
    double? LaunchSpeedAddMultiply,
    double? FalloffDistanceAddMultiply,
    int BakedModifiersBitMask,
    bool HasGeneratedBakedModifiers,
    int? VisualizedAssetImport,
    int? VisualStatStabilityAdd,
    int? VisualStatRangeAdd,
    int ModSlotAssetImport,
    int? SlotAssetImport,
    int ItemDataAssetImport,
    string DialogueObjectTag,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> StaticLootAvoidGroups,
    ImmutableArray<string> Tags,
    ImmutableArray<string> VisualOverrideTags,
    string? PersistenceDataAssetPath,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    bool BlueprintCdoReadComplete,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified extended shotgun magazine III, muzzle brake, compensator, and extended barrel weapon mod definitions
/// extracted from cooked <c>next-batch-weapon-mods-3.json</c>. Absent, null, and unresolved fields remain explicitly
/// <c>null</c>.
/// </summary>
public static class ExtractedMuzzleMods
{
    private const string WeaponModDropTag = "Item.Drop.Type.Equipment.Modification.Weapon";
    private const string ShotgunMagItemTypeTag = "Inventory.ItemType.Modification.Firearm.MagazineShotgun";
    private const string MuzzleItemTypeTag = "Inventory.ItemType.Modification.Firearm.Muzzle";

    private static readonly ImmutableArray<string> s_sharedAvoidGroups =
        ["Item.Drop.Type.Equipment", "Item.Drop.Type.Consumable"];

    private static readonly ImmutableArray<string> s_baseReleaseTags = ["Online.Release.Base"];

    private static readonly ImmutableArray<string> s_shotgunVisualOverrideTags = ["Mod.Visual.Mag.Shotgun.Auto"];

    /// <summary>Extended Shotgun Mag III (+6 ClipSize) — <c>MagazineShotgun_Extended_03</c>.</summary>
    public static ExtractedMuzzleModDefinition MagazineShotgunExtended03 { get; } =
        new ExtractedMuzzleModDefinition(
            Name: "MagazineShotgun_Extended_03",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/MagazineShotgun_Extended_03/BP_Item_WeaponMod_MagazineShotgun_Extended_03",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/MagazineShotgun_Extended_03/DA_Item_WeaponMod_MagazineShotgun_Extended_03",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/MagazineShotgun_Extended_03/BP_Item_WeaponMod_MagazineShotgun_Extended_03.BP_Item_WeaponMod_MagazineShotgun_Extended_03_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Mag_Shotgun_Extended_03/SM_Mag_Shotgun_Extended_03_A.SM_Mag_Shotgun_Extended_03_A",
            Weight: 0.75,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: 6,
            BurnRateAddMultiply: null,
            HorizontalRecoilAddMultiply: null,
            VerticalRecoilAddMultiply: null,
            FireDispersionMaxAddMultiply: null,
            FireDispersionGainAddMultiply: null,
            LaunchSpeedAddMultiply: null,
            FalloffDistanceAddMultiply: null,
            BakedModifiersBitMask: 16,
            HasGeneratedBakedModifiers: true,
            VisualizedAssetImport: null,
            VisualStatStabilityAdd: null,
            VisualStatRangeAdd: null,
            ModSlotAssetImport: -31,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ExtendedShotgunMagIII",
            InventoryItemTypeTags: [ShotgunMagItemTypeTag],
            DropTags: ["Item.Drop.Tier.High", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_baseReleaseTags,
            VisualOverrideTags: s_shotgunVisualOverrideTags,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Muzzle Brake I (0.85x Horizontal/Vertical recoil) — <c>Muzzle_Brake_01</c>.</summary>
    public static ExtractedMuzzleModDefinition MuzzleBrake01 { get; } =
        new ExtractedMuzzleModDefinition(
            Name: "Muzzle_Brake_01",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Brake_01/BP_Item_WeaponMod_Muzzle_Brake_01",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Brake_01/DA_Item_WeaponMod_Muzzle_Brake_01",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/Muzzle_Brake_01/BP_Item_WeaponMod_Muzzle_Brake_01.BP_Item_WeaponMod_Muzzle_Brake_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Muzzle_Brake_01/SM_Muzzle_Brake_01_A.SM_Muzzle_Brake_01_A",
            Weight: 0.25,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: null,
            BurnRateAddMultiply: null,
            HorizontalRecoilAddMultiply: 0.85,
            VerticalRecoilAddMultiply: 0.85,
            FireDispersionMaxAddMultiply: null,
            FireDispersionGainAddMultiply: null,
            LaunchSpeedAddMultiply: null,
            FalloffDistanceAddMultiply: null,
            BakedModifiersBitMask: 384,
            HasGeneratedBakedModifiers: true,
            VisualizedAssetImport: -34,
            VisualStatStabilityAdd: 4,
            VisualStatRangeAdd: null,
            ModSlotAssetImport: -30,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.MuzzleBrakeI",
            InventoryItemTypeTags: [MuzzleItemTypeTag],
            DropTags: ["Item.Drop.Tier.Low", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_baseReleaseTags,
            VisualOverrideTags: [],
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Muzzle Brake II (0.8x Horizontal/Vertical recoil) — <c>Muzzle_Brake_02</c>.</summary>
    public static ExtractedMuzzleModDefinition MuzzleBrake02 { get; } =
        new ExtractedMuzzleModDefinition(
            Name: "Muzzle_Brake_02",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Brake_02/BP_Item_WeaponMod_Muzzle_Brake_02",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Brake_02/DA_Item_WeaponMod_Muzzle_Brake_02",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/Muzzle_Brake_02/BP_Item_WeaponMod_Muzzle_Brake_02.BP_Item_WeaponMod_Muzzle_Brake_02_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Muzzle_Brake_02/SM_Muzzle_Brake_02_A.SM_Muzzle_Brake_02_A",
            Weight: 0.5,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: null,
            BurnRateAddMultiply: null,
            HorizontalRecoilAddMultiply: 0.8,
            VerticalRecoilAddMultiply: 0.8,
            FireDispersionMaxAddMultiply: null,
            FireDispersionGainAddMultiply: null,
            LaunchSpeedAddMultiply: null,
            FalloffDistanceAddMultiply: null,
            BakedModifiersBitMask: 384,
            HasGeneratedBakedModifiers: true,
            VisualizedAssetImport: -34,
            VisualStatStabilityAdd: 6,
            VisualStatRangeAdd: null,
            ModSlotAssetImport: -30,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.MuzzleBrakeII",
            InventoryItemTypeTags: [MuzzleItemTypeTag],
            DropTags: ["Item.Drop.Tier.Mid", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_baseReleaseTags,
            VisualOverrideTags: [],
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Muzzle Brake III (0.75x Horizontal/Vertical recoil, 1.2x BurnRate) — <c>Muzzle_Brake_03</c>.</summary>
    public static ExtractedMuzzleModDefinition MuzzleBrake03 { get; } =
        new ExtractedMuzzleModDefinition(
            Name: "Muzzle_Brake_03",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Brake_03/BP_Item_WeaponMod_Muzzle_Brake_03",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Brake_03/DA_Item_WeaponMod_Muzzle_Brake_03",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/Muzzle_Brake_03/BP_Item_WeaponMod_Muzzle_Brake_03.BP_Item_WeaponMod_Muzzle_Brake_03_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Muzzle_Brake_03/SM_Muzzle_Brake_03_A.SM_Muzzle_Brake_03_A",
            Weight: 0.75,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: null,
            BurnRateAddMultiply: 1.2,
            HorizontalRecoilAddMultiply: 0.75,
            VerticalRecoilAddMultiply: 0.75,
            FireDispersionMaxAddMultiply: null,
            FireDispersionGainAddMultiply: null,
            LaunchSpeedAddMultiply: null,
            FalloffDistanceAddMultiply: null,
            BakedModifiersBitMask: 448,
            HasGeneratedBakedModifiers: true,
            VisualizedAssetImport: -34,
            VisualStatStabilityAdd: 8,
            VisualStatRangeAdd: null,
            ModSlotAssetImport: -30,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.MuzzleBrakeIII",
            InventoryItemTypeTags: [MuzzleItemTypeTag],
            DropTags: ["Item.Drop.Tier.High", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_baseReleaseTags,
            VisualOverrideTags: [],
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Compensator I (0.9x FireDispersionMax, 0.8x FireDispersionGain) — <c>Muzzle_Compensator_01</c>.</summary>
    public static ExtractedMuzzleModDefinition MuzzleCompensator01 { get; } =
        new ExtractedMuzzleModDefinition(
            Name: "Muzzle_Compensator_01",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Compensator_01/BP_Item_WeaponMod_Muzzle_Compensator_01",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Compensator_01/DA_Item_WeaponMod_Muzzle_Compensator_01",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/Muzzle_Compensator_01/BP_Item_WeaponMod_Muzzle_Compensator_01.BP_Item_WeaponMod_Muzzle_Compensator_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Muzzle_Compensator_01/SM_Muzzle_Compensator_01_A.SM_Muzzle_Compensator_01_A",
            Weight: 0.25,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: null,
            BurnRateAddMultiply: null,
            HorizontalRecoilAddMultiply: null,
            VerticalRecoilAddMultiply: null,
            FireDispersionMaxAddMultiply: 0.9,
            FireDispersionGainAddMultiply: 0.8,
            LaunchSpeedAddMultiply: null,
            FalloffDistanceAddMultiply: null,
            BakedModifiersBitMask: 12288,
            HasGeneratedBakedModifiers: true,
            VisualizedAssetImport: -34,
            VisualStatStabilityAdd: 4,
            VisualStatRangeAdd: null,
            ModSlotAssetImport: -30,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.CompensatorI",
            InventoryItemTypeTags: [MuzzleItemTypeTag],
            DropTags: ["Item.Drop.Tier.Low", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_baseReleaseTags,
            VisualOverrideTags: [],
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Compensator II (0.8x FireDispersionMax, 0.6x FireDispersionGain) — <c>Muzzle_Compensator_02</c>.</summary>
    public static ExtractedMuzzleModDefinition MuzzleCompensator02 { get; } =
        new ExtractedMuzzleModDefinition(
            Name: "Muzzle_Compensator_02",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Compensator_02/BP_Item_WeaponMod_Muzzle_Compensator_02",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Compensator_02/DA_Item_WeaponMod_Muzzle_Compensator_02",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/Muzzle_Compensator_02/BP_Item_WeaponMod_Muzzle_Compensator_02.BP_Item_WeaponMod_Muzzle_Compensator_02_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Muzzle_Compensator_02/SM_Muzzle_Compensator_02.SM_Muzzle_Compensator_02",
            Weight: 0.5,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: null,
            BurnRateAddMultiply: null,
            HorizontalRecoilAddMultiply: null,
            VerticalRecoilAddMultiply: null,
            FireDispersionMaxAddMultiply: 0.8,
            FireDispersionGainAddMultiply: 0.6,
            LaunchSpeedAddMultiply: null,
            FalloffDistanceAddMultiply: null,
            BakedModifiersBitMask: 12288,
            HasGeneratedBakedModifiers: true,
            VisualizedAssetImport: -34,
            VisualStatStabilityAdd: 6,
            VisualStatRangeAdd: null,
            ModSlotAssetImport: -30,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.CompensatorII",
            InventoryItemTypeTags: [MuzzleItemTypeTag],
            DropTags: ["Item.Drop.Tier.Mid", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_baseReleaseTags,
            VisualOverrideTags: [],
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Compensator III (0.7x FireDispersionMax, 0.39999998x FireDispersionGain, 1.2x BurnRate) — <c>Muzzle_Compensator_03</c>.</summary>
    public static ExtractedMuzzleModDefinition MuzzleCompensator03 { get; } =
        new ExtractedMuzzleModDefinition(
            Name: "Muzzle_Compensator_03",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Compensator_03/BP_Item_WeaponMod_Muzzle_Compensator_03",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Compensator_03/DA_Item_WeaponMod_Muzzle_Compensator_03",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/Muzzle_Compensator_03/BP_Item_WeaponMod_Muzzle_Compensator_03.BP_Item_WeaponMod_Muzzle_Compensator_03_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Muzzle_Compensator_03/SM_Muzzle_Compensator_03_A.SM_Muzzle_Compensator_03_A",
            Weight: 0.75,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: null,
            BurnRateAddMultiply: 1.2,
            HorizontalRecoilAddMultiply: null,
            VerticalRecoilAddMultiply: null,
            FireDispersionMaxAddMultiply: 0.7,
            FireDispersionGainAddMultiply: 0.39999998,
            LaunchSpeedAddMultiply: null,
            FalloffDistanceAddMultiply: null,
            BakedModifiersBitMask: 12352,
            HasGeneratedBakedModifiers: true,
            VisualizedAssetImport: -34,
            VisualStatStabilityAdd: 8,
            VisualStatRangeAdd: null,
            ModSlotAssetImport: -30,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.CompensatorIII",
            InventoryItemTypeTags: [MuzzleItemTypeTag],
            DropTags: ["Item.Drop.Tier.High", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_baseReleaseTags,
            VisualOverrideTags: [],
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Extended Barrel I (1.1x LaunchSpeed, 0.95x FalloffDistance) — <c>Muzzle_ExtendedBarrel_01</c>.</summary>
    public static ExtractedMuzzleModDefinition MuzzleExtendedBarrel01 { get; } =
        new ExtractedMuzzleModDefinition(
            Name: "Muzzle_ExtendedBarrel_01",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_ExtendedBarrel_01/BP_Item_WeaponMod_Muzzle_ExtendedBarrel_01",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_ExtendedBarrel_01/DA_Item_WeaponMod_Muzzle_ExtendedBarrel_01",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/Muzzle_ExtendedBarrel_01/BP_Item_WeaponMod_Muzzle_ExtendedBarrel_01.BP_Item_WeaponMod_Muzzle_ExtendedBarrel_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Muzzle_ExtendedBarrel_01/SM_Muzzle_ExtendedBarrel_01_A.SM_Muzzle_ExtendedBarrel_01_A",
            Weight: 0.25,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: null,
            BurnRateAddMultiply: null,
            HorizontalRecoilAddMultiply: null,
            VerticalRecoilAddMultiply: null,
            FireDispersionMaxAddMultiply: null,
            FireDispersionGainAddMultiply: null,
            LaunchSpeedAddMultiply: 1.1,
            FalloffDistanceAddMultiply: 0.95,
            BakedModifiersBitMask: 393216,
            HasGeneratedBakedModifiers: true,
            VisualizedAssetImport: -34,
            VisualStatStabilityAdd: null,
            VisualStatRangeAdd: 4,
            ModSlotAssetImport: -30,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ExtendedBarrelI",
            InventoryItemTypeTags: [MuzzleItemTypeTag],
            DropTags: [WeaponModDropTag, "Item.Drop.Tier.Low"],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: ["Online.Release.1.29"],
            VisualOverrideTags: [],
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All eight extracted weapon mod definitions from <c>next-batch-weapon-mods-3.json</c>.</summary>
    public static ImmutableArray<ExtractedMuzzleModDefinition> All { get; } =
    [
        MagazineShotgunExtended03,
        MuzzleBrake01,
        MuzzleBrake02,
        MuzzleBrake03,
        MuzzleCompensator01,
        MuzzleCompensator02,
        MuzzleCompensator03,
        MuzzleExtendedBarrel01,
    ];
}
