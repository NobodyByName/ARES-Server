using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted Ascended/upgraded variation <c>DA_Item_*</c> firearm asset from
/// <c>next-batch-ascended-2.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record AscendedFirearmBatch2Definition(
    string Name,
    string PackagePath,
    string ItemClass,
    string ItemActorClass,
    string DefaultPickupMesh,
    string WeaponVisualsOverride,
    string WeaponQualityVisual,
    bool IsUpgradedVariation,
    int? BaseQualityLevel,
    bool EnablesZoom,
    bool EnablesPrediction,
    double Weight,
    int ItemCategory,
    int Purpose,
    double UnequipTime,
    double UnequipTimeToItems,
    double EquipTime,
    int DevelopmentAvailability,
    bool? CanDrop,
    string DialogueObjectTag,
    ImmutableArray<string> Classifications,
    ImmutableArray<string> DisplayTags,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> QuestTags,
    int PickupEffectsImport,
    int DropEffectsImport,
    int ItemAnimationContainerImport,
    int SkinSlotImport,
    int PersistenceDataAssetImport,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified batch 2 Ascended firearm definitions extracted from cooked <c>next-batch-ascended-2.json</c>.
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class AscendedFirearmsBatch2Catalog
{
    private const string PneumaticActorClass =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/BP_WeaponActor_AssaultRifle_Pneumatic_01.BP_WeaponActor_AssaultRifle_Pneumatic_01_C";

    private const string PneumaticPickupMesh =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/SM_AssaultRifle_Pneumatic_01.SM_AssaultRifle_Pneumatic_01";

    private const string PneumaticDefaultVisuals =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Default/DA_WeaponVisuals_AssaultRifle_Pneumatic_01_Ascended_Default_A.DA_WeaponVisuals_AssaultRifle_Pneumatic_01_Ascended_Default_A";

    private const string PneumaticQualityVisual =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_QualityVisual_AssaultRifle_Pneumatic_01.DA_QualityVisual_AssaultRifle_Pneumatic_01";

    private const string AphelionBaseActorClass =
        "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/BP_WeaponActor_BattleRifle_EnergyBurst_01.BP_WeaponActor_BattleRifle_EnergyBurst_01_C";

    private const string AphelionChargedBurstActorClass =
        "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/UniqueWeapons/BP_WeaponActor_BattleRifle_EnergyBurst_01_ChargedBurst.BP_WeaponActor_BattleRifle_EnergyBurst_01_ChargedBurst_C";

    private const string AphelionPickupMesh =
        "/Game/Pioneer/Items/Firearms/Shared/DefaultWhiteboxes/SM_WhiteBox_BattleRifle.SM_WhiteBox_BattleRifle";

    private const string AphelionDefaultVisuals =
        "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Default/DA_WeaponVisuals_BattleRifle_EnergyBurst_01_Ascended_Default_A.DA_WeaponVisuals_BattleRifle_EnergyBurst_01_Ascended_Default_A";

    private const string AphelionQualityVisual =
        "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_QualityVisual_BattleRifle_EnergyBurst_01.DA_QualityVisual_BattleRifle_EnergyBurst_01";

    private static readonly ImmutableArray<string> s_rifleClassifications =
        ["Item.Classification.Rifle"];

    private static readonly ImmutableArray<string> s_firearmInventoryTags =
        ["Inventory.ItemType.Weapon.Firearm"];

    private static readonly ImmutableArray<string> s_pneumaticDisplayTags =
        ["UI.Crosshair.Firearm.AssaultRifle"];

    private static readonly ImmutableArray<string> s_pneumaticTags =
        ["Mod.Visual.Mag.SMG.Light", "Item.Flag.Upgraded", "Online.Release.2.0", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.AssaultRiflePneumatic01"];

    private static readonly ImmutableArray<string> s_pneumaticQuestTags =
        ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LightAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Kettle"];

    private static readonly ImmutableArray<string> s_aphelionDisplayTags =
        ["UI.Crosshair.Firearm.RifleAndHandCannon"];

    private static readonly ImmutableArray<string> s_aphelionTags =
        ["Item.Flag.Upgraded", "Online.Release.2.0", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.BattleRifleEnergyBurst01"];

    private static readonly ImmutableArray<string> s_aphelionBaseQuestTags =
        ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Aphelion"];

    private static readonly ImmutableArray<string> s_aphelionBurstResearchQuestTags =
        ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Aphelion", "Quest.Groups.Items.WeaponBurstResearch"];

    /// <summary>Kettle (FullAuto) — <c>DA_Item_AssaultRifle_Pneumatic_01_FullAuto</c>.</summary>
    public static AscendedFirearmBatch2Definition AssaultRiflePneumatic01FullAuto { get; } =
        new(
            Name: "AssaultRifle_Pneumatic_01_FullAuto",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Item_AssaultRifle_Pneumatic_01_FullAuto",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/BP_Item_AssaultRifle_Pneumatic_01_FullAuto.BP_Item_AssaultRifle_Pneumatic_01_FullAuto_C",
            ItemActorClass: PneumaticActorClass,
            DefaultPickupMesh: PneumaticPickupMesh,
            WeaponVisualsOverride: PneumaticDefaultVisuals,
            WeaponQualityVisual: PneumaticQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 7,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.4,
            UnequipTimeToItems: 0.25,
            EquipTime: 1,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Kettle",
            Classifications: s_rifleClassifications,
            DisplayTags: s_pneumaticDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_pneumaticTags,
            QuestTags: s_pneumaticQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Kettle (XRounds) — <c>DA_Item_AssaultRifle_Pneumatic_01_XRounds</c>.</summary>
    public static AscendedFirearmBatch2Definition AssaultRiflePneumatic01XRounds { get; } =
        new(
            Name: "AssaultRifle_Pneumatic_01_XRounds",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Item_AssaultRifle_Pneumatic_01_XRounds",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/BP_Item_AssaultRifle_Pneumatic_01_XRounds.BP_Item_AssaultRifle_Pneumatic_01_XRounds_C",
            ItemActorClass: PneumaticActorClass,
            DefaultPickupMesh: PneumaticPickupMesh,
            WeaponVisualsOverride: PneumaticDefaultVisuals,
            WeaponQualityVisual: PneumaticQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 7,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.4,
            UnequipTimeToItems: 0.25,
            EquipTime: 1,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Kettle",
            Classifications: s_rifleClassifications,
            DisplayTags: s_pneumaticDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_pneumaticTags,
            QuestTags: s_pneumaticQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Aphelion (Ascended) — <c>DA_Item_BattleRifle_EnergyBurst_01_Ascended</c>.</summary>
    public static AscendedFirearmBatch2Definition BattleRifleEnergyBurst01Ascended { get; } =
        new(
            Name: "BattleRifle_EnergyBurst_01_Ascended",
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/DA_Item_BattleRifle_EnergyBurst_01_Ascended",
            ItemClass: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/BP_Item_BattleRifle_EnergyBurst_01_Ascended.BP_Item_BattleRifle_EnergyBurst_01_Ascended_C",
            ItemActorClass: AphelionBaseActorClass,
            DefaultPickupMesh: AphelionPickupMesh,
            WeaponVisualsOverride: AphelionDefaultVisuals,
            WeaponQualityVisual: AphelionQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: null,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 10,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.6,
            UnequipTimeToItems: 0.25,
            EquipTime: 1.1,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Aphelion",
            Classifications: s_rifleClassifications,
            DisplayTags: s_aphelionDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_aphelionTags,
            QuestTags: s_aphelionBaseQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Aphelion (BiggerMag) — <c>DA_Item_BattleRifle_EnergyBurst_01_BiggerMag</c>.</summary>
    public static AscendedFirearmBatch2Definition BattleRifleEnergyBurst01BiggerMag { get; } =
        new(
            Name: "BattleRifle_EnergyBurst_01_BiggerMag",
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Item_BattleRifle_EnergyBurst_01_BiggerMag",
            ItemClass: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/BP_Item_BattleRifle_EnergyBurst_01_BiggerMag.BP_Item_BattleRifle_EnergyBurst_01_BiggerMag_C",
            ItemActorClass: AphelionBaseActorClass,
            DefaultPickupMesh: AphelionPickupMesh,
            WeaponVisualsOverride: AphelionDefaultVisuals,
            WeaponQualityVisual: AphelionQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: null,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 10,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.6,
            UnequipTimeToItems: 0.25,
            EquipTime: 1.1,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Aphelion",
            Classifications: s_rifleClassifications,
            DisplayTags: s_aphelionDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_aphelionTags,
            QuestTags: s_aphelionBaseQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Aphelion (BiggerMag, ChargedBurst) — <c>DA_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst</c>.</summary>
    public static AscendedFirearmBatch2Definition BattleRifleEnergyBurst01BiggerMagChargedBurst { get; } =
        new(
            Name: "BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst",
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst",
            ItemClass: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/BP_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst.BP_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_C",
            ItemActorClass: AphelionChargedBurstActorClass,
            DefaultPickupMesh: AphelionPickupMesh,
            WeaponVisualsOverride: AphelionDefaultVisuals,
            WeaponQualityVisual: AphelionQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: null,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 10,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.6,
            UnequipTimeToItems: 0.25,
            EquipTime: 1.1,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Aphelion",
            Classifications: s_rifleClassifications,
            DisplayTags: s_aphelionDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_aphelionTags,
            QuestTags: s_aphelionBurstResearchQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Aphelion (BiggerMag, ChargedBurst, IncendiaryRounds) — <c>DA_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncendiaryRounds</c>.</summary>
    public static AscendedFirearmBatch2Definition BattleRifleEnergyBurst01BiggerMagChargedBurstIncendiaryRounds { get; } =
        new(
            Name: "BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncendiaryRounds",
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncendiaryRounds",
            ItemClass: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/BP_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncendiaryRounds.BP_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncendiaryRounds_C",
            ItemActorClass: AphelionChargedBurstActorClass,
            DefaultPickupMesh: AphelionPickupMesh,
            WeaponVisualsOverride: AphelionDefaultVisuals,
            WeaponQualityVisual: AphelionQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: null,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 10,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.6,
            UnequipTimeToItems: 0.25,
            EquipTime: 1.1,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Aphelion",
            Classifications: s_rifleClassifications,
            DisplayTags: s_aphelionDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_aphelionTags,
            QuestTags: s_aphelionBurstResearchQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Aphelion (BiggerMag, ChargedBurst, IncreasedBurst) — <c>DA_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst</c>.</summary>
    public static AscendedFirearmBatch2Definition BattleRifleEnergyBurst01BiggerMagChargedBurstIncreasedBurst { get; } =
        new(
            Name: "BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst",
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst",
            ItemClass: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/BP_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst.BP_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst_C",
            ItemActorClass: AphelionChargedBurstActorClass,
            DefaultPickupMesh: AphelionPickupMesh,
            WeaponVisualsOverride: AphelionDefaultVisuals,
            WeaponQualityVisual: AphelionQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: null,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 10,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.6,
            UnequipTimeToItems: 0.25,
            EquipTime: 1.1,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Aphelion",
            Classifications: s_rifleClassifications,
            DisplayTags: s_aphelionDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_aphelionTags,
            QuestTags: s_aphelionBurstResearchQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Aphelion (BiggerMag, ChargedBurst, IncreasedBurst, IncendiaryRounds) — <c>DA_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst_IncendiaryRounds</c>.</summary>
    public static AscendedFirearmBatch2Definition BattleRifleEnergyBurst01BiggerMagChargedBurstIncreasedBurstIncendiaryRounds { get; } =
        new(
            Name: "BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst_IncendiaryRounds",
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst_IncendiaryRounds",
            ItemClass: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/BP_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst_IncendiaryRounds.BP_Item_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst_IncendiaryRounds_C",
            ItemActorClass: AphelionChargedBurstActorClass,
            DefaultPickupMesh: AphelionPickupMesh,
            WeaponVisualsOverride: AphelionDefaultVisuals,
            WeaponQualityVisual: AphelionQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: null,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 10,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.6,
            UnequipTimeToItems: 0.25,
            EquipTime: 1.1,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Aphelion",
            Classifications: s_rifleClassifications,
            DisplayTags: s_aphelionDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_aphelionTags,
            QuestTags: s_aphelionBurstResearchQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Aphelion (BiggerMag, IncendiaryRounds) — <c>DA_Item_BattleRifle_EnergyBurst_01_BiggerMag_IncendiaryRounds</c>.</summary>
    public static AscendedFirearmBatch2Definition BattleRifleEnergyBurst01BiggerMagIncendiaryRounds { get; } =
        new(
            Name: "BattleRifle_EnergyBurst_01_BiggerMag_IncendiaryRounds",
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Item_BattleRifle_EnergyBurst_01_BiggerMag_IncendiaryRounds",
            ItemClass: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/BP_Item_BattleRifle_EnergyBurst_01_BiggerMag_IncendiaryRounds.BP_Item_BattleRifle_EnergyBurst_01_BiggerMag_IncendiaryRounds_C",
            ItemActorClass: AphelionBaseActorClass,
            DefaultPickupMesh: AphelionPickupMesh,
            WeaponVisualsOverride: AphelionDefaultVisuals,
            WeaponQualityVisual: AphelionQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: null,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 10,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.6,
            UnequipTimeToItems: 0.25,
            EquipTime: 1.1,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Aphelion",
            Classifications: s_rifleClassifications,
            DisplayTags: s_aphelionDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_aphelionTags,
            QuestTags: s_aphelionBaseQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Aphelion (ChargedBurst) — <c>DA_Item_BattleRifle_EnergyBurst_01_ChargedBurst</c>.</summary>
    public static AscendedFirearmBatch2Definition BattleRifleEnergyBurst01ChargedBurst { get; } =
        new(
            Name: "BattleRifle_EnergyBurst_01_ChargedBurst",
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Item_BattleRifle_EnergyBurst_01_ChargedBurst",
            ItemClass: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/BP_Item_BattleRifle_EnergyBurst_01_ChargedBurst.BP_Item_BattleRifle_EnergyBurst_01_ChargedBurst_C",
            ItemActorClass: AphelionChargedBurstActorClass,
            DefaultPickupMesh: AphelionPickupMesh,
            WeaponVisualsOverride: AphelionDefaultVisuals,
            WeaponQualityVisual: AphelionQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: null,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 10,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.6,
            UnequipTimeToItems: 0.25,
            EquipTime: 1.1,
            DevelopmentAvailability: 2,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Aphelion",
            Classifications: s_rifleClassifications,
            DisplayTags: s_aphelionDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_aphelionTags,
            QuestTags: s_aphelionBurstResearchQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted Ascended firearm definitions from <c>next-batch-ascended-2.json</c>.</summary>
    public static ImmutableArray<AscendedFirearmBatch2Definition> All { get; } =
    [
        AssaultRiflePneumatic01FullAuto,
        AssaultRiflePneumatic01XRounds,
        BattleRifleEnergyBurst01Ascended,
        BattleRifleEnergyBurst01BiggerMag,
        BattleRifleEnergyBurst01BiggerMagChargedBurst,
        BattleRifleEnergyBurst01BiggerMagChargedBurstIncendiaryRounds,
        BattleRifleEnergyBurst01BiggerMagChargedBurstIncreasedBurst,
        BattleRifleEnergyBurst01BiggerMagChargedBurstIncreasedBurstIncendiaryRounds,
        BattleRifleEnergyBurst01BiggerMagIncendiaryRounds,
        BattleRifleEnergyBurst01ChargedBurst,
    ];
}
