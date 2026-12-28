using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted extended magazine weapon mod Blueprint CDO and its paired
/// <c>ItemDataAsset</c>. Fields that are null or unresolved in the extraction remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical mod name (for example <c>MagazineLight_Extended_01</c>).</param>
/// <param name="BlueprintPackage">Unreal package path of the <c>BP_Item_WeaponMod_*</c> asset.</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_WeaponMod_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="ClipSizeAdd">Serialized <c>ModData.BakedModifiersDelta.ClipSize.Add</c>.</param>
/// <param name="BakedModifiersBitMask">Serialized <c>ModData.BakedModifiersDelta.BitMask</c>.</param>
/// <param name="HasGeneratedBakedModifiers">Serialized <c>ModData.bHasGeneratedBakedModifiers</c>.</param>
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
public sealed record ExtractedExtendedMagazineDefinition(
    string Name,
    string BlueprintPackage,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    double Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int ClipSizeAdd,
    int BakedModifiersBitMask,
    bool HasGeneratedBakedModifiers,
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
/// Verified extended magazine weapon mod definitions extracted from cooked <c>next-batch-weapon-mods-2.json</c>.
/// Absent, null, and unresolved asset reference paths remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedExtendedMagazines
{
    private const string WeaponModDropTag = "Item.Drop.Type.Equipment.Modification.Weapon";
    private const string LightMagItemTypeTag = "Inventory.ItemType.Modification.Firearm.MagazineLight";
    private const string MediumMagItemTypeTag = "Inventory.ItemType.Modification.Firearm.MagazineMedium";
    private const string ShotgunMagItemTypeTag = "Inventory.ItemType.Modification.Firearm.MagazineShotgun";

    private static readonly ImmutableArray<string> s_sharedAvoidGroups =
        ["Item.Drop.Type.Equipment", "Item.Drop.Type.Consumable"];

    private static readonly ImmutableArray<string> s_sharedReleaseTags = ["Online.Release.Base"];

    private static readonly ImmutableArray<string> s_lightVisualOverrideTags =
        ["Mod.Visual.Mag.Pistol.Light", "Mod.Visual.Mag.SMG.Light"];

    private static readonly ImmutableArray<string> s_mediumVisualOverrideTags =
    [
        "Mod.Visual.Mag.AR.Medium.Bullpup",
        "mod.visual.mag.ar.medium.burst",
        "Mod.Visual.Mag.Pistol.Medium",
        "Mod.Visual.Mag.SMG.Medium",
    ];

    private static readonly ImmutableArray<string> s_shotgunVisualOverrideTags = ["Mod.Visual.Mag.Shotgun.Auto"];

    /// <summary>Extended Light Mag I (+5 ClipSize) — <c>MagazineLight_Extended_01</c>.</summary>
    public static ExtractedExtendedMagazineDefinition MagazineLightExtended01 { get; } =
        new ExtractedExtendedMagazineDefinition(
            Name: "MagazineLight_Extended_01",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/MagazineLight_Extended_01/BP_Item_WeaponMod_MagazineLight_Extended_01",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/MagazineLight_Extended_01/DA_Item_WeaponMod_MagazineLight_Extended_01",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/MagazineLight_Extended_01/BP_Item_WeaponMod_MagazineLight_Extended_01.BP_Item_WeaponMod_MagazineLight_Extended_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Mag_Light_SMG_Extended_01_B/SM_Mag_Light_SMG_Extended_01_B_A.SM_Mag_Light_SMG_Extended_01_B_A",
            Weight: 0.25,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: 5,
            BakedModifiersBitMask: 16,
            HasGeneratedBakedModifiers: true,
            ModSlotAssetImport: -32,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ExtendedLightMagI",
            InventoryItemTypeTags: [LightMagItemTypeTag],
            DropTags: ["Item.Drop.Tier.Low", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_sharedReleaseTags,
            VisualOverrideTags: s_lightVisualOverrideTags,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Extended Light Mag II (+10 ClipSize) — <c>MagazineLight_Extended_02</c>.</summary>
    public static ExtractedExtendedMagazineDefinition MagazineLightExtended02 { get; } =
        new ExtractedExtendedMagazineDefinition(
            Name: "MagazineLight_Extended_02",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/MagazineLight_Extended_02/BP_Item_WeaponMod_MagazineLight_Extended_02",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/MagazineLight_Extended_02/DA_Item_WeaponMod_MagazineLight_Extended_02",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/MagazineLight_Extended_02/BP_Item_WeaponMod_MagazineLight_Extended_02.BP_Item_WeaponMod_MagazineLight_Extended_02_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Mag_Light_SMG_Extended_01/SM_Mag_Light_SMG_Extended_01_A.SM_Mag_Light_SMG_Extended_01_A",
            Weight: 0.5,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: 10,
            BakedModifiersBitMask: 16,
            HasGeneratedBakedModifiers: true,
            ModSlotAssetImport: -32,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ExtendedLightMagII",
            InventoryItemTypeTags: [LightMagItemTypeTag],
            DropTags: ["Item.Drop.Tier.Mid", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_sharedReleaseTags,
            VisualOverrideTags: s_lightVisualOverrideTags,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Extended Light Mag III (+15 ClipSize) — <c>MagazineLight_Extended_03</c>.</summary>
    public static ExtractedExtendedMagazineDefinition MagazineLightExtended03 { get; } =
        new ExtractedExtendedMagazineDefinition(
            Name: "MagazineLight_Extended_03",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/MagazineLight_Extended_03/BP_Item_WeaponMod_MagazineLight_Extended_03",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/MagazineLight_Extended_03/DA_Item_WeaponMod_MagazineLight_Extended_03",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/MagazineLight_Extended_03/BP_Item_WeaponMod_MagazineLight_Extended_03.BP_Item_WeaponMod_MagazineLight_Extended_03_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Mag_Light_SMG_Extended_02/SM_Mag_Light_SMG_Ext_02_A.SM_Mag_Light_SMG_Ext_02_A",
            Weight: 0.75,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: 15,
            BakedModifiersBitMask: 16,
            HasGeneratedBakedModifiers: true,
            ModSlotAssetImport: -32,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ExtendedLightMagIII",
            InventoryItemTypeTags: [LightMagItemTypeTag],
            DropTags: ["Item.Drop.Tier.High", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_sharedReleaseTags,
            VisualOverrideTags: s_lightVisualOverrideTags,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Extended Medium Mag I (+4 ClipSize) — <c>MagazineMedium_Extended_01</c>.</summary>
    public static ExtractedExtendedMagazineDefinition MagazineMediumExtended01 { get; } =
        new ExtractedExtendedMagazineDefinition(
            Name: "MagazineMedium_Extended_01",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/MagazineMedium_Extended_01/BP_Item_WeaponMod_MagazineMedium_Extended_01",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/MagazineMedium_Extended_01/DA_Item_WeaponMod_MagazineMedium_Extended_01",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/MagazineMedium_Extended_01/BP_Item_WeaponMod_MagazineMedium_Extended_01.BP_Item_WeaponMod_MagazineMedium_Extended_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Mag_Medium_AR_Extended_01/SM_Mag_Medium_AR_Extended_01_B.SM_Mag_Medium_AR_Extended_01_B",
            Weight: 0.25,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: 4,
            BakedModifiersBitMask: 16,
            HasGeneratedBakedModifiers: true,
            ModSlotAssetImport: -34,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ExtendedMediumMagI",
            InventoryItemTypeTags: [MediumMagItemTypeTag],
            DropTags: ["Item.Drop.Tier.Low", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_sharedReleaseTags,
            VisualOverrideTags: s_mediumVisualOverrideTags,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Extended Medium Mag II (+8 ClipSize) — <c>MagazineMedium_Extended_02</c>.</summary>
    public static ExtractedExtendedMagazineDefinition MagazineMediumExtended02 { get; } =
        new ExtractedExtendedMagazineDefinition(
            Name: "MagazineMedium_Extended_02",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/MagazineMedium_Extended_02/BP_Item_WeaponMod_MagazineMedium_Extended_02",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/MagazineMedium_Extended_02/DA_Item_WeaponMod_MagazineMedium_Extended_02",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/MagazineMedium_Extended_02/BP_Item_WeaponMod_MagazineMedium_Extended_02.BP_Item_WeaponMod_MagazineMedium_Extended_02_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Mag_Medium_AR_Extended_02/SM_Mag_Medium_AR_Extended_02_A.SM_Mag_Medium_AR_Extended_02_A",
            Weight: 0.5,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: 8,
            BakedModifiersBitMask: 16,
            HasGeneratedBakedModifiers: true,
            ModSlotAssetImport: -34,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ExtendedMediumMagII",
            InventoryItemTypeTags: [MediumMagItemTypeTag],
            DropTags: ["Item.Drop.Tier.Mid", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_sharedReleaseTags,
            VisualOverrideTags: s_mediumVisualOverrideTags,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Extended Medium Mag III (+12 ClipSize) — <c>MagazineMedium_Extended_03</c>.</summary>
    public static ExtractedExtendedMagazineDefinition MagazineMediumExtended03 { get; } =
        new ExtractedExtendedMagazineDefinition(
            Name: "MagazineMedium_Extended_03",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/MagazineMedium_Extended_03/BP_Item_WeaponMod_MagazineMedium_Extended_03",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/MagazineMedium_Extended_03/DA_Item_WeaponMod_MagazineMedium_Extended_03",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/MagazineMedium_Extended_03/BP_Item_WeaponMod_MagazineMedium_Extended_03.BP_Item_WeaponMod_MagazineMedium_Extended_03_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Mag_Medium_AR_Extended_03/SM_Mag_Medium_AR_Extended_03_A.SM_Mag_Medium_AR_Extended_03_A",
            Weight: 0.75,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: 12,
            BakedModifiersBitMask: 16,
            HasGeneratedBakedModifiers: true,
            ModSlotAssetImport: -34,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ExtendedMediumMagIII",
            InventoryItemTypeTags: [MediumMagItemTypeTag],
            DropTags: ["Item.Drop.Tier.High", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_sharedReleaseTags,
            VisualOverrideTags: s_mediumVisualOverrideTags,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Extended Shotgun Mag I (+2 ClipSize) — <c>MagazineShotgun_Extended_01</c>.</summary>
    public static ExtractedExtendedMagazineDefinition MagazineShotgunExtended01 { get; } =
        new ExtractedExtendedMagazineDefinition(
            Name: "MagazineShotgun_Extended_01",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/MagazineShotgun_Extended_01/BP_Item_WeaponMod_MagazineShotgun_Extended_01",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/MagazineShotgun_Extended_01/DA_Item_WeaponMod_MagazineShotgun_Extended_01",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/MagazineShotgun_Extended_01/BP_Item_WeaponMod_MagazineShotgun_Extended_01.BP_Item_WeaponMod_MagazineShotgun_Extended_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Mag_Shotgun_Extended_01/SM_Mag_Shotgun_Extended_01_A.SM_Mag_Shotgun_Extended_01_A",
            Weight: 0.25,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: 2,
            BakedModifiersBitMask: 16,
            HasGeneratedBakedModifiers: true,
            ModSlotAssetImport: -31,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ExtendedShotgunMagI",
            InventoryItemTypeTags: [ShotgunMagItemTypeTag],
            DropTags: ["Item.Drop.Tier.Low", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_sharedReleaseTags,
            VisualOverrideTags: s_shotgunVisualOverrideTags,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Extended Shotgun Mag II (+4 ClipSize) — <c>MagazineShotgun_Extended_02</c>.</summary>
    public static ExtractedExtendedMagazineDefinition MagazineShotgunExtended02 { get; } =
        new ExtractedExtendedMagazineDefinition(
            Name: "MagazineShotgun_Extended_02",
            BlueprintPackage: "/Game/Pioneer/Items/WeaponMod/MagazineShotgun_Extended_02/BP_Item_WeaponMod_MagazineShotgun_Extended_02",
            DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/MagazineShotgun_Extended_02/DA_Item_WeaponMod_MagazineShotgun_Extended_02",
            ItemClass: "/Game/Pioneer/Items/WeaponMod/MagazineShotgun_Extended_02/BP_Item_WeaponMod_MagazineShotgun_Extended_02.BP_Item_WeaponMod_MagazineShotgun_Extended_02_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Mag_Shotgun_Extended_02/SM_Mag_Shotgun_Extended_02_A.SM_Mag_Shotgun_Extended_02_A",
            Weight: 0.5,
            ItemCategory: 8,
            Purpose: 1,
            DevelopmentAvailability: 2,
            ClipSizeAdd: 4,
            BakedModifiersBitMask: 16,
            HasGeneratedBakedModifiers: true,
            ModSlotAssetImport: -31,
            SlotAssetImport: null,
            ItemDataAssetImport: -19,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mod.ExtendedShotgunMagII",
            InventoryItemTypeTags: [ShotgunMagItemTypeTag],
            DropTags: ["Item.Drop.Tier.Mid", WeaponModDropTag],
            StaticLootAvoidGroups: s_sharedAvoidGroups,
            Tags: s_sharedReleaseTags,
            VisualOverrideTags: s_shotgunVisualOverrideTags,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All eight extracted extended magazine weapon mod definitions.</summary>
    public static ImmutableArray<ExtractedExtendedMagazineDefinition> All { get; } =
    [
        MagazineLightExtended01,
        MagazineLightExtended02,
        MagazineLightExtended03,
        MagazineMediumExtended01,
        MagazineMediumExtended02,
        MagazineMediumExtended03,
        MagazineShotgunExtended01,
        MagazineShotgunExtended02,
    ];
}
