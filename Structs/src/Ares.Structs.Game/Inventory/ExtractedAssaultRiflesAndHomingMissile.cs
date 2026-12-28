using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_*</c> or <c>BP_Item_*</c> package from
/// <c>next-batch-weapons-or-ai.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical asset name (for example <c>AssaultRifle_Bullpup_01</c>).</param>
/// <param name="PackagePath">Unreal package path of the extracted asset.</param>
/// <param name="PrimaryExportName">Name of the primary decoded export (<c>DA_Item_*</c> or <c>Default__BP_Item_*</c>).</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>, or <c>null</c> when absent.</param>
/// <param name="ItemActorClass">Soft class path of <c>ItemActorClass</c>, or <c>null</c> when absent.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>, or <c>null</c> when absent.</param>
/// <param name="Weight">Serialized <c>Weight</c>, or <c>null</c> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value, or <c>null</c> when absent.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value, or <c>null</c> when absent.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value, or <c>null</c> when absent.</param>
/// <param name="CanDrop">Serialized <c>CanDrop</c>, or <c>null</c> when absent.</param>
/// <param name="MaxStackCount">Serialized <c>MaxStackCount</c>, or <c>null</c> when absent.</param>
/// <param name="IsUpgradedVariation">Serialized <c>bIsUpgradedVariation</c>, or <c>null</c> when absent.</param>
/// <param name="BaseQualityLevel">Serialized <c>BaseQualityLevel</c>, or <c>null</c> when absent.</param>
/// <param name="EnablesZoom">Serialized <c>bEnablesZoom</c>, or <c>null</c> when absent.</param>
/// <param name="EnablesPrediction">Serialized <c>bEnablesPrediction</c>, or <c>null</c> when absent.</param>
/// <param name="EquipTimeSeconds">Serialized <c>EquipTime</c> in seconds, or <c>null</c> when absent.</param>
/// <param name="UnequipTimeSeconds">Serialized <c>UnequipTime</c> in seconds, or <c>null</c> when absent.</param>
/// <param name="UnequipTimeToItemsSeconds">Serialized <c>UnequipTimeToItems</c> in seconds, or <c>null</c> when absent.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>, or <c>null</c> when absent.</param>
/// <param name="Classifications">Serialized <c>Classifications</c> gameplay tags.</param>
/// <param name="DisplayTags">Serialized <c>DisplayTags</c> gameplay tags.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags.</param>
/// <param name="StaticLootAvoidGroups">Serialized <c>StaticLootAvoidGroups</c> gameplay tags.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="QuestTags">Serialized <c>QuestTags</c> gameplay tags.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="ItemDataAssetImport">Raw import index of <c>ItemDataAsset</c>, or <c>null</c> when absent.</param>
/// <param name="PersistenceDataAssetImport">Raw import index of <c>PersistenceDataAsset</c>, or <c>null</c> when absent.</param>
/// <param name="PickupEffectsImport">Raw import index of <c>PickupEffects</c>, or <c>null</c> when absent.</param>
/// <param name="DropEffectsImport">Raw import index of <c>DropEffects</c>, or <c>null</c> when absent.</param>
/// <param name="ItemAnimationContainerImport">Raw import index of <c>ItemAnimationContainer</c>, or <c>null</c> when absent.</param>
/// <param name="SkinSlotImport">Raw import index of <c>SkinSlot</c>, or <c>null</c> when absent.</param>
/// <param name="WeaponVisualsOverridePath">Soft object path of <c>WeaponVisualsOverride</c>, or <c>null</c> when absent.</param>
/// <param name="WeaponQualityVisualPath">Soft object path of <c>WeaponQualityVisual</c>, or <c>null</c> when absent.</param>
/// <param name="PrimaryExportReadComplete">Whether the primary export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record ExtractedWeaponOrAiItemDefinition(
    string Name,
    string PackagePath,
    string PrimaryExportName,
    string? ItemClass,
    string? ItemActorClass,
    string? DefaultPickupMesh,
    double? Weight,
    int? ItemCategory,
    int? Purpose,
    int? DevelopmentAvailability,
    bool? CanDrop,
    int? MaxStackCount,
    bool? IsUpgradedVariation,
    int? BaseQualityLevel,
    bool? EnablesZoom,
    bool? EnablesPrediction,
    double? EquipTimeSeconds,
    double? UnequipTimeSeconds,
    double? UnequipTimeToItemsSeconds,
    string? DialogueObjectTag,
    ImmutableArray<string> Classifications,
    ImmutableArray<string> DisplayTags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> StaticLootAvoidGroups,
    ImmutableArray<string> Tags,
    ImmutableArray<string> QuestTags,
    ImmutableArray<string> InventoryItemTypeTags,
    int? ItemDataAssetImport,
    int? PersistenceDataAssetImport,
    int? PickupEffectsImport,
    int? DropEffectsImport,
    int? ItemAnimationContainerImport,
    int? SkinSlotImport,
    string? WeaponVisualsOverridePath,
    string? WeaponQualityVisualPath,
    bool PrimaryExportReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified assault rifle (<c>Tempest</c>, <c>Arpeggio</c>, <c>Bettina</c> + three <c>Ascended</c> permutations) and
/// <c>HomingMissile</c> definitions extracted from cooked <c>next-batch-weapons-or-ai.json</c>. Absent, null, and
/// unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedAssaultRiflesAndHomingMissile
{
    private const string FirearmItemTypeTag = "Inventory.ItemType.Weapon.Firearm";
    private const string RifleClassificationTag = "Item.Classification.Rifle";
    private const string FirearmAvoidGroupTag = "Item.Drop.Type.Equipment.Weapon.Firearm";
    private const string AssaultRifleCrosshairTag = "UI.Crosshair.Firearm.AssaultRifle";
    private const string RifleAndHandCannonCrosshairTag = "UI.Crosshair.Firearm.RifleAndHandCannon";

    private const string HeavyActorClass =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/BP_WeaponActor_AssaultRifle_Heavy_01.BP_WeaponActor_AssaultRifle_Heavy_01_C";

    private const string HeavyPickupMesh =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/SM_AssaultRifle_Heavy_01_A.SM_AssaultRifle_Heavy_01_A";

    private const string HeavyQualityVisual =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_QualityVisual_AssaultRifle_Heavy_01.DA_QualityVisual_AssaultRifle_Heavy_01";

    private const string HeavyAscendedVisualsOverride =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Default/DA_WeaponVisuals_AssaultRifle_Heavy_01_Ascended_Default_A.DA_WeaponVisuals_AssaultRifle_Heavy_01_Ascended_Default_A";

    private static readonly ImmutableArray<string> s_heavyQuestTags =
    [
        "Quest.Groups.Items.AllWeapons",
        "Quest.Groups.Items.HeavyAmmoWeapon",
        "Quest.Groups.Items.SpecificWeapon.Bettina",
    ];

    private static readonly ImmutableArray<string> s_heavyAscendedTags =
    [
        "Item.Flag.Upgraded",
        "Online.Release.2.0",
        "ItemSkin.ItemType.SkinnableItem",
        "ItemSkin.SkinnableItem.AssaultRifleHeavy01",
    ];

    /// <summary>Enemy homing missile Blueprint CDO — <c>BP_Item_HomingMissile</c>.</summary>
    public static ExtractedWeaponOrAiItemDefinition HomingMissileBlueprint { get; } =
        new ExtractedWeaponOrAiItemDefinition(
            Name: "BP_Item_HomingMissile",
            PackagePath: "/Game/Pioneer/Enemies/Shared/Projectiles/HomingMissile/BP_Item_HomingMissile",
            PrimaryExportName: "Default__BP_Item_HomingMissile_C",
            ItemClass: null,
            ItemActorClass: null,
            DefaultPickupMesh: null,
            Weight: null,
            ItemCategory: null,
            Purpose: null,
            DevelopmentAvailability: null,
            CanDrop: null,
            MaxStackCount: null,
            IsUpgradedVariation: null,
            BaseQualityLevel: null,
            EnablesZoom: null,
            EnablesPrediction: null,
            EquipTimeSeconds: null,
            UnequipTimeSeconds: null,
            UnequipTimeToItemsSeconds: null,
            DialogueObjectTag: null,
            Classifications: [],
            DisplayTags: [],
            DropTags: [],
            StaticLootAvoidGroups: [],
            Tags: [],
            QuestTags: [],
            InventoryItemTypeTags: [],
            ItemDataAssetImport: -7,
            PersistenceDataAssetImport: null,
            PickupEffectsImport: null,
            DropEffectsImport: null,
            ItemAnimationContainerImport: null,
            SkinSlotImport: null,
            WeaponVisualsOverridePath: null,
            WeaponQualityVisualPath: null,
            PrimaryExportReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Enemy homing missile data asset — <c>DA_Item_HomingMissile</c>.</summary>
    public static ExtractedWeaponOrAiItemDefinition HomingMissileDataAsset { get; } =
        new ExtractedWeaponOrAiItemDefinition(
            Name: "DA_Item_HomingMissile",
            PackagePath: "/Game/Pioneer/Enemies/Shared/Projectiles/HomingMissile/DA_Item_HomingMissile",
            PrimaryExportName: "DA_Item_HomingMissile",
            ItemClass: "/Game/Pioneer/Enemies/Shared/Projectiles/HomingMissile/BP_Item_HomingMissile.BP_Item_HomingMissile_C",
            ItemActorClass: null,
            DefaultPickupMesh: null,
            Weight: null,
            ItemCategory: 6,
            Purpose: null,
            DevelopmentAvailability: 2,
            CanDrop: false,
            MaxStackCount: 10,
            IsUpgradedVariation: null,
            BaseQualityLevel: null,
            EnablesZoom: null,
            EnablesPrediction: null,
            EquipTimeSeconds: null,
            UnequipTimeSeconds: null,
            UnequipTimeToItemsSeconds: null,
            DialogueObjectTag: null,
            Classifications: ["Item.Classification.Heavy"],
            DisplayTags: [],
            DropTags: [],
            StaticLootAvoidGroups: [],
            Tags: ["Online.Release.Base"],
            QuestTags: [],
            InventoryItemTypeTags: ["Inventory.ItemType.Throwable"],
            ItemDataAssetImport: null,
            PersistenceDataAssetImport: -7,
            PickupEffectsImport: null,
            DropEffectsImport: null,
            ItemAnimationContainerImport: null,
            SkinSlotImport: null,
            WeaponVisualsOverridePath: null,
            WeaponQualityVisualPath: null,
            PrimaryExportReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Tempest bullpup assault rifle — <c>DA_Item_AssaultRifle_Bullpup_01</c>.</summary>
    public static ExtractedWeaponOrAiItemDefinition AssaultRifleBullpup01 { get; } =
        new ExtractedWeaponOrAiItemDefinition(
            Name: "AssaultRifle_Bullpup_01",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_Item_AssaultRifle_Bullpup_01",
            PrimaryExportName: "DA_Item_AssaultRifle_Bullpup_01",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/BP_Item_AssaultRifle_Bullpup_01.BP_Item_AssaultRifle_Bullpup_01_C",
            ItemActorClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/BP_WeaponActor_AssaultRifle_Bullpup_01.BP_WeaponActor_AssaultRifle_Bullpup_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/SM_AssaultRifle_Bullpup_01_A.SM_AssaultRifle_Bullpup_01_A",
            Weight: 11,
            ItemCategory: 1,
            Purpose: 8,
            DevelopmentAvailability: 2,
            CanDrop: null,
            MaxStackCount: null,
            IsUpgradedVariation: null,
            BaseQualityLevel: null,
            EnablesZoom: true,
            EnablesPrediction: true,
            EquipTimeSeconds: 1.2,
            UnequipTimeSeconds: 0.52,
            UnequipTimeToItemsSeconds: 0.25,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Tempest",
            Classifications: [RifleClassificationTag],
            DisplayTags: [AssaultRifleCrosshairTag],
            DropTags: ["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Weapon.Firearm.MediumAmmo", "Item.Drop.Rarity.04Epic"],
            StaticLootAvoidGroups: [FirearmAvoidGroupTag],
            Tags:
            [
                "Online.Release.Base",
                "Mod.Visual.Mag.AR.Medium.Bullpup",
                "ItemSkin.ItemType.SkinnableItem",
                "ItemSkin.SkinnableItem.AssaultRifleBullpup01",
            ],
            QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.MediumAmmoWeapon"],
            InventoryItemTypeTags: [FirearmItemTypeTag],
            ItemDataAssetImport: null,
            PersistenceDataAssetImport: -19,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            WeaponVisualsOverridePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_WeaponVisuals_AssaultRifle_Bullpup_01.DA_WeaponVisuals_AssaultRifle_Bullpup_01",
            WeaponQualityVisualPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_QualityVisual_AssaultRifle_Bullpup_01.DA_QualityVisual_AssaultRifle_Bullpup_01",
            PrimaryExportReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Arpeggio burst assault rifle — <c>DA_Item_AssaultRifle_Burst_01</c>.</summary>
    public static ExtractedWeaponOrAiItemDefinition AssaultRifleBurst01 { get; } =
        new ExtractedWeaponOrAiItemDefinition(
            Name: "AssaultRifle_Burst_01",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_Item_AssaultRifle_Burst_01",
            PrimaryExportName: "DA_Item_AssaultRifle_Burst_01",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/BP_Item_AssaultRifle_Burst_01.BP_Item_AssaultRifle_Burst_01_C",
            ItemActorClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/BP_WeaponActor_AssaultRifle_Burst_01.BP_WeaponActor_AssaultRifle_Burst_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/SM_AssaultRifle_Burst_01_A.SM_AssaultRifle_Burst_01_A",
            Weight: 6,
            ItemCategory: 1,
            Purpose: 8,
            DevelopmentAvailability: 2,
            CanDrop: null,
            MaxStackCount: null,
            IsUpgradedVariation: null,
            BaseQualityLevel: null,
            EnablesZoom: true,
            EnablesPrediction: true,
            EquipTimeSeconds: 1,
            UnequipTimeSeconds: 0.48,
            UnequipTimeToItemsSeconds: 0.25,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Arpeggio",
            Classifications: [RifleClassificationTag],
            DisplayTags: [AssaultRifleCrosshairTag],
            DropTags: ["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Weapon.Firearm.MediumAmmo", "Item.Drop.Rarity.02Uncommon"],
            StaticLootAvoidGroups: [FirearmAvoidGroupTag],
            Tags:
            [
                "Online.Release.Base",
                "mod.visual.mag.ar.medium.burst",
                "ItemSkin.ItemType.SkinnableItem",
                "ItemSkin.SkinnableItem.AssaultRifleBurst01",
            ],
            QuestTags: ["Quest.Groups.Items.MediumAmmoWeapon", "Quest.Groups.Items.AllWeapons"],
            InventoryItemTypeTags: [FirearmItemTypeTag],
            ItemDataAssetImport: null,
            PersistenceDataAssetImport: -19,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            WeaponVisualsOverridePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_WeaponVisuals_AssaultRifle_Burst_01.DA_WeaponVisuals_AssaultRifle_Burst_01",
            WeaponQualityVisualPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_QualityVisual_AssaultRifle_Burst_01.DA_QualityVisual_AssaultRifle_Burst_01",
            PrimaryExportReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Bettina heavy assault rifle (Ascended BiggerMag) — <c>DA_Item_AssaultRifle_Heavy_01_BiggerMag</c>.</summary>
    public static ExtractedWeaponOrAiItemDefinition AssaultRifleHeavy01BiggerMag { get; } =
        new ExtractedWeaponOrAiItemDefinition(
            Name: "AssaultRifle_Heavy_01_BiggerMag",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_Item_AssaultRifle_Heavy_01_BiggerMag",
            PrimaryExportName: "DA_Item_AssaultRifle_Heavy_01_BiggerMag",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/BP_Item_AssaultRifle_Heavy_01_BiggerMag.BP_Item_AssaultRifle_Heavy_01_BiggerMag_C",
            ItemActorClass: HeavyActorClass,
            DefaultPickupMesh: HeavyPickupMesh,
            Weight: 11,
            ItemCategory: 1,
            Purpose: 8,
            DevelopmentAvailability: 2,
            CanDrop: null,
            MaxStackCount: null,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            EquipTimeSeconds: 1.2,
            UnequipTimeSeconds: 0.52,
            UnequipTimeToItemsSeconds: 0.25,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Bettina",
            Classifications: [RifleClassificationTag],
            DisplayTags: [AssaultRifleCrosshairTag],
            DropTags: [],
            StaticLootAvoidGroups: [],
            Tags: s_heavyAscendedTags,
            QuestTags: s_heavyQuestTags,
            InventoryItemTypeTags: [FirearmItemTypeTag],
            ItemDataAssetImport: null,
            PersistenceDataAssetImport: -19,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            WeaponVisualsOverridePath: HeavyAscendedVisualsOverride,
            WeaponQualityVisualPath: HeavyQualityVisual,
            PrimaryExportReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Bettina heavy assault rifle (Ascended SemiAuto) — <c>DA_Item_AssaultRifle_Heavy_01_SemiAuto</c>.</summary>
    public static ExtractedWeaponOrAiItemDefinition AssaultRifleHeavy01SemiAuto { get; } =
        new ExtractedWeaponOrAiItemDefinition(
            Name: "AssaultRifle_Heavy_01_SemiAuto",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_Item_AssaultRifle_Heavy_01_SemiAuto",
            PrimaryExportName: "DA_Item_AssaultRifle_Heavy_01_SemiAuto",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/BP_Item_AssaultRifle_Heavy_01_SemiAuto.BP_Item_AssaultRifle_Heavy_01_SemiAuto_C",
            ItemActorClass: HeavyActorClass,
            DefaultPickupMesh: HeavyPickupMesh,
            Weight: 11,
            ItemCategory: 1,
            Purpose: 8,
            DevelopmentAvailability: 2,
            CanDrop: null,
            MaxStackCount: null,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            EquipTimeSeconds: 1.2,
            UnequipTimeSeconds: 0.52,
            UnequipTimeToItemsSeconds: 0.25,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Bettina",
            Classifications: [RifleClassificationTag],
            DisplayTags: [RifleAndHandCannonCrosshairTag],
            DropTags: [],
            StaticLootAvoidGroups: [],
            Tags: s_heavyAscendedTags,
            QuestTags: s_heavyQuestTags,
            InventoryItemTypeTags: [FirearmItemTypeTag],
            ItemDataAssetImport: null,
            PersistenceDataAssetImport: -19,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            WeaponVisualsOverridePath: HeavyAscendedVisualsOverride,
            WeaponQualityVisualPath: HeavyQualityVisual,
            PrimaryExportReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Bettina heavy assault rifle (Ascended SemiAuto_XRounds) — <c>DA_Item_AssaultRifle_Heavy_01_SemiAuto_XRounds</c>.</summary>
    public static ExtractedWeaponOrAiItemDefinition AssaultRifleHeavy01SemiAutoXRounds { get; } =
        new ExtractedWeaponOrAiItemDefinition(
            Name: "AssaultRifle_Heavy_01_SemiAuto_XRounds",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_Item_AssaultRifle_Heavy_01_SemiAuto_XRounds",
            PrimaryExportName: "DA_Item_AssaultRifle_Heavy_01_SemiAuto_XRounds",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/BP_Item_AssaultRifle_Heavy_01_SemiAuto_XRounds.BP_Item_AssaultRifle_Heavy_01_SemiAuto_XRounds_C",
            ItemActorClass: HeavyActorClass,
            DefaultPickupMesh: HeavyPickupMesh,
            Weight: 11,
            ItemCategory: 1,
            Purpose: 8,
            DevelopmentAvailability: 2,
            CanDrop: null,
            MaxStackCount: null,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            EquipTimeSeconds: 1.2,
            UnequipTimeSeconds: 0.52,
            UnequipTimeToItemsSeconds: 0.25,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Bettina",
            Classifications: [RifleClassificationTag],
            DisplayTags: [RifleAndHandCannonCrosshairTag],
            DropTags: [],
            StaticLootAvoidGroups: [],
            Tags: s_heavyAscendedTags,
            QuestTags: s_heavyQuestTags,
            InventoryItemTypeTags: [FirearmItemTypeTag],
            ItemDataAssetImport: null,
            PersistenceDataAssetImport: -19,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            WeaponVisualsOverridePath: HeavyAscendedVisualsOverride,
            WeaponQualityVisualPath: HeavyQualityVisual,
            PrimaryExportReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Bettina heavy assault rifle — <c>DA_Item_AssaultRifle_Heavy_01</c>.</summary>
    public static ExtractedWeaponOrAiItemDefinition AssaultRifleHeavy01 { get; } =
        new ExtractedWeaponOrAiItemDefinition(
            Name: "AssaultRifle_Heavy_01",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_Item_AssaultRifle_Heavy_01",
            PrimaryExportName: "DA_Item_AssaultRifle_Heavy_01",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/BP_Item_AssaultRifle_Heavy_01.BP_Item_AssaultRifle_Heavy_01_C",
            ItemActorClass: HeavyActorClass,
            DefaultPickupMesh: HeavyPickupMesh,
            Weight: 11,
            ItemCategory: 1,
            Purpose: 8,
            DevelopmentAvailability: 2,
            CanDrop: null,
            MaxStackCount: null,
            IsUpgradedVariation: null,
            BaseQualityLevel: null,
            EnablesZoom: true,
            EnablesPrediction: true,
            EquipTimeSeconds: 1.2,
            UnequipTimeSeconds: 0.52,
            UnequipTimeToItemsSeconds: 0.25,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Bettina",
            Classifications: [RifleClassificationTag],
            DisplayTags: [AssaultRifleCrosshairTag],
            DropTags: ["Item.Drop.Tier.High", "Item.Drop.Rarity.04Epic", "Item.Drop.Type.Equipment.Weapon.Firearm.HeavyAmmo"],
            StaticLootAvoidGroups: [FirearmAvoidGroupTag],
            Tags:
            [
                "Online.Release.Base",
                "ItemSkin.ItemType.SkinnableItem",
                "ItemSkin.SkinnableItem.AssaultRifleHeavy01",
            ],
            QuestTags: s_heavyQuestTags,
            InventoryItemTypeTags: [FirearmItemTypeTag],
            ItemDataAssetImport: null,
            PersistenceDataAssetImport: -19,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            WeaponVisualsOverridePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_WeaponVisuals_AssaultRifle_Heavy_01.DA_WeaponVisuals_AssaultRifle_Heavy_01",
            WeaponQualityVisualPath: HeavyQualityVisual,
            PrimaryExportReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All eight extracted packages from <c>next-batch-weapons-or-ai.json</c>.</summary>
    public static ImmutableArray<ExtractedWeaponOrAiItemDefinition> All { get; } =
    [
        HomingMissileBlueprint,
        HomingMissileDataAsset,
        AssaultRifleBullpup01,
        AssaultRifleBurst01,
        AssaultRifleHeavy01BiggerMag,
        AssaultRifleHeavy01SemiAuto,
        AssaultRifleHeavy01SemiAutoXRounds,
        AssaultRifleHeavy01,
    ];
}
