using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted Ascended/upgraded variation <c>DA_Item_AssaultRifle_*</c> asset from
/// <c>next-batch-ascended-1.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record AscendedFirearmBatch1Definition(
    string Name,
    string PackagePath,
    string ItemClass,
    string ItemActorClass,
    string DefaultPickupMesh,
    string WeaponVisualsOverride,
    string WeaponQualityVisual,
    bool IsUpgradedVariation,
    int BaseQualityLevel,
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
    int? SkinSlotImport,
    int PersistenceDataAssetImport,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified batch 1 Ascended assault rifle definitions extracted from cooked <c>next-batch-ascended-1.json</c>.
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class AscendedFirearmsBatch1Catalog
{
    private const string LowTierActorClass =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/BP_WeaponActor_AssaultRifle_LowTier_01.BP_WeaponActor_AssaultRifle_LowTier_01_C";

    private const string LowTierPickupMesh =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/SM_AssaultRifle_LowTier_01_A.SM_AssaultRifle_LowTier_01_A";

    private const string LowTierDefaultVisuals =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Default/DA_WeaponVisuals_AssaultRifle_LowTier_01_Ascended_Default_A.DA_WeaponVisuals_AssaultRifle_LowTier_01_Ascended_Default_A";

    private const string LowTierDrumMagVisuals =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/DrumMag/DA_WeaponVisuals_AssaultRifle_LowTier_01_Ascended_DrumMag_A.DA_WeaponVisuals_AssaultRifle_LowTier_01_Ascended_DrumMag_A";

    private const string LowTierQualityVisual =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_QualityVisual_AssaultRifle_LowTier_01.DA_QualityVisual_AssaultRifle_LowTier_01";

    private const string PneumaticActorClass =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/BP_WeaponActor_AssaultRifle_Pneumatic_01.BP_WeaponActor_AssaultRifle_Pneumatic_01_C";

    private const string PneumaticPickupMesh =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/SM_AssaultRifle_Pneumatic_01.SM_AssaultRifle_Pneumatic_01";

    private const string PneumaticDefaultVisuals =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Default/DA_WeaponVisuals_AssaultRifle_Pneumatic_01_Ascended_Default_A.DA_WeaponVisuals_AssaultRifle_Pneumatic_01_Ascended_Default_A";

    private const string PneumaticQualityVisual =
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_QualityVisual_AssaultRifle_Pneumatic_01.DA_QualityVisual_AssaultRifle_Pneumatic_01";

    private static readonly ImmutableArray<string> s_rifleClassifications =
        ["Item.Classification.Rifle"];

    private static readonly ImmutableArray<string> s_assaultRifleDisplayTags =
        ["UI.Crosshair.Firearm.AssaultRifle"];

    private static readonly ImmutableArray<string> s_firearmInventoryTags =
        ["Inventory.ItemType.Weapon.Firearm"];

    private static readonly ImmutableArray<string> s_lowTierSkinnableTags =
        ["ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.AssaultRifleLowTier01", "Item.Flag.Upgraded", "Online.Release.2.0"];

    private static readonly ImmutableArray<string> s_lowTierDrumMagTags =
        ["Item.Flag.Upgraded", "Online.Release.2.0"];

    private static readonly ImmutableArray<string> s_lowTierQuestTags =
        ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.MediumAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Rattler"];

    private static readonly ImmutableArray<string> s_pneumaticTags =
        ["Mod.Visual.Mag.SMG.Light", "Item.Flag.Upgraded", "Online.Release.2.0", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.AssaultRiflePneumatic01"];

    private static readonly ImmutableArray<string> s_pneumaticQuestTags =
        ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LightAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Kettle"];

    /// <summary>Bettina (Ascended) — <c>DA_Item_AssaultRifle_Heavy_01_Ascended</c>.</summary>
    public static AscendedFirearmBatch1Definition AssaultRifleHeavy01Ascended { get; } =
        new(
            Name: "AssaultRifle_Heavy_01_Ascended",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/DA_Item_AssaultRifle_Heavy_01_Ascended",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/BP_Item_AssaultRifle_Heavy_01_Ascended.BP_Item_AssaultRifle_Heavy_01_Ascended_C",
            ItemActorClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/BP_WeaponActor_AssaultRifle_Heavy_01.BP_WeaponActor_AssaultRifle_Heavy_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/SM_AssaultRifle_Heavy_01_A.SM_AssaultRifle_Heavy_01_A",
            WeaponVisualsOverride: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Default/DA_WeaponVisuals_AssaultRifle_Heavy_01_Ascended_Default_A.DA_WeaponVisuals_AssaultRifle_Heavy_01_Ascended_Default_A",
            WeaponQualityVisual: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_QualityVisual_AssaultRifle_Heavy_01.DA_QualityVisual_AssaultRifle_Heavy_01",
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 11,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.52,
            UnequipTimeToItems: 0.25,
            EquipTime: 1.2,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Bettina",
            Classifications: s_rifleClassifications,
            DisplayTags: s_assaultRifleDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: ["Item.Flag.Upgraded", "Online.Release.2.0", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.AssaultRifleHeavy01"],
            QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.HeavyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Bettina"],
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Rattler (Ascended) — <c>DA_Item_AssaultRifle_LowTier_01_Ascended</c>.</summary>
    public static AscendedFirearmBatch1Definition AssaultRifleLowTier01Ascended { get; } =
        new(
            Name: "AssaultRifle_LowTier_01_Ascended",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/DA_Item_AssaultRifle_LowTier_01_Ascended",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/BP_Item_AssaultRifle_LowTier_01_Ascended.BP_Item_AssaultRifle_LowTier_01_Ascended_C",
            ItemActorClass: LowTierActorClass,
            DefaultPickupMesh: LowTierPickupMesh,
            WeaponVisualsOverride: LowTierDefaultVisuals,
            WeaponQualityVisual: LowTierQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 6,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.44,
            UnequipTimeToItems: 0.25,
            EquipTime: 1,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rattler",
            Classifications: s_rifleClassifications,
            DisplayTags: s_assaultRifleDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_lowTierSkinnableTags,
            QuestTags: s_lowTierQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Rattler (IncendiaryRounds) — <c>DA_Item_AssaultRifle_LowTier_01_IncendiaryRounds</c>.</summary>
    public static AscendedFirearmBatch1Definition AssaultRifleLowTier01IncendiaryRounds { get; } =
        new(
            Name: "AssaultRifle_LowTier_01_IncendiaryRounds",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_Item_AssaultRifle_LowTier_01_IncendiaryRounds",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/BP_Item_AssaultRifle_LowTier_01_IncendiaryRounds.BP_Item_AssaultRifle_LowTier_01_IncendiaryRounds_C",
            ItemActorClass: LowTierActorClass,
            DefaultPickupMesh: LowTierPickupMesh,
            WeaponVisualsOverride: LowTierDefaultVisuals,
            WeaponQualityVisual: LowTierQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 6,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.44,
            UnequipTimeToItems: 0.25,
            EquipTime: 1,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rattler",
            Classifications: s_rifleClassifications,
            DisplayTags: s_assaultRifleDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_lowTierSkinnableTags,
            QuestTags: s_lowTierQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Rattler (MoreReload) — <c>DA_Item_AssaultRifle_LowTier_01_MoreReload</c>.</summary>
    public static AscendedFirearmBatch1Definition AssaultRifleLowTier01MoreReload { get; } =
        new(
            Name: "AssaultRifle_LowTier_01_MoreReload",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_Item_AssaultRifle_LowTier_01_MoreReload",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/BP_Item_AssaultRifle_LowTier_01_MoreReload.BP_Item_AssaultRifle_LowTier_01_MoreReload_C",
            ItemActorClass: LowTierActorClass,
            DefaultPickupMesh: LowTierPickupMesh,
            WeaponVisualsOverride: LowTierDefaultVisuals,
            WeaponQualityVisual: LowTierQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 6,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.44,
            UnequipTimeToItems: 0.25,
            EquipTime: 1,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rattler",
            Classifications: s_rifleClassifications,
            DisplayTags: s_assaultRifleDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_lowTierSkinnableTags,
            QuestTags: s_lowTierQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Rattler (MoreReload, DrumMag) — <c>DA_Item_AssaultRifle_LowTier_01_MoreReload_DrumMag</c>.</summary>
    public static AscendedFirearmBatch1Definition AssaultRifleLowTier01MoreReloadDrumMag { get; } =
        new(
            Name: "AssaultRifle_LowTier_01_MoreReload_DrumMag",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_Item_AssaultRifle_LowTier_01_MoreReload_DrumMag",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/BP_Item_AssaultRifle_LowTier_01_MoreReload_DrumMag.BP_Item_AssaultRifle_LowTier_01_MoreReload_DrumMag_C",
            ItemActorClass: LowTierActorClass,
            DefaultPickupMesh: LowTierPickupMesh,
            WeaponVisualsOverride: LowTierDrumMagVisuals,
            WeaponQualityVisual: LowTierQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 6,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.44,
            UnequipTimeToItems: 0.25,
            EquipTime: 1,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rattler",
            Classifications: s_rifleClassifications,
            DisplayTags: s_assaultRifleDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_lowTierDrumMagTags,
            QuestTags: s_lowTierQuestTags,
            PickupEffectsImport: -6,
            DropEffectsImport: -5,
            ItemAnimationContainerImport: -18,
            SkinSlotImport: null,
            PersistenceDataAssetImport: -15,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Rattler (MoreReload, DrumMag, IncendiaryRounds) — <c>DA_Item_AssaultRifle_LowTier_01_MoreReload_DrumMag_IncendiaryRounds</c>.</summary>
    public static AscendedFirearmBatch1Definition AssaultRifleLowTier01MoreReloadDrumMagIncendiaryRounds { get; } =
        new(
            Name: "AssaultRifle_LowTier_01_MoreReload_DrumMag_IncendiaryRounds",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_Item_AssaultRifle_LowTier_01_MoreReload_DrumMag_IncendiaryRounds",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/BP_Item_AssaultRifle_LowTier_01_MoreReload_DrumMag_IncendiaryRounds.BP_Item_AssaultRifle_LowTier_01_MoreReload_DrumMag_IncendiaryRounds_C",
            ItemActorClass: LowTierActorClass,
            DefaultPickupMesh: LowTierPickupMesh,
            WeaponVisualsOverride: LowTierDrumMagVisuals,
            WeaponQualityVisual: LowTierQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 6,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.44,
            UnequipTimeToItems: 0.25,
            EquipTime: 1,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rattler",
            Classifications: s_rifleClassifications,
            DisplayTags: s_assaultRifleDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_lowTierDrumMagTags,
            QuestTags: s_lowTierQuestTags,
            PickupEffectsImport: -6,
            DropEffectsImport: -5,
            ItemAnimationContainerImport: -18,
            SkinSlotImport: null,
            PersistenceDataAssetImport: -15,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Rattler (MoreReload, IncendiaryRounds) — <c>DA_Item_AssaultRifle_LowTier_01_MoreReload_IncendiaryRounds</c>.</summary>
    public static AscendedFirearmBatch1Definition AssaultRifleLowTier01MoreReloadIncendiaryRounds { get; } =
        new(
            Name: "AssaultRifle_LowTier_01_MoreReload_IncendiaryRounds",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_Item_AssaultRifle_LowTier_01_MoreReload_IncendiaryRounds",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/BP_Item_AssaultRifle_LowTier_01_MoreReload_IncendiaryRounds.BP_Item_AssaultRifle_LowTier_01_MoreReload_IncendiaryRounds_C",
            ItemActorClass: LowTierActorClass,
            DefaultPickupMesh: LowTierPickupMesh,
            WeaponVisualsOverride: LowTierDefaultVisuals,
            WeaponQualityVisual: LowTierQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 6,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.44,
            UnequipTimeToItems: 0.25,
            EquipTime: 1,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rattler",
            Classifications: s_rifleClassifications,
            DisplayTags: s_assaultRifleDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_lowTierSkinnableTags,
            QuestTags: s_lowTierQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Kettle (Ascended) — <c>DA_Item_AssaultRifle_Pneumatic_01_Ascended</c>.</summary>
    public static AscendedFirearmBatch1Definition AssaultRiflePneumatic01Ascended { get; } =
        new(
            Name: "AssaultRifle_Pneumatic_01_Ascended",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/DA_Item_AssaultRifle_Pneumatic_01_Ascended",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/BP_Item_AssaultRifle_Pneumatic_01_Ascended.BP_Item_AssaultRifle_Pneumatic_01_Ascended_C",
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
            DisplayTags: s_assaultRifleDisplayTags,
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

    /// <summary>Kettle (AntiShield) — <c>DA_Item_AssaultRifle_Pneumatic_01_AntiShield</c>.</summary>
    public static AscendedFirearmBatch1Definition AssaultRiflePneumatic01AntiShield { get; } =
        new(
            Name: "AssaultRifle_Pneumatic_01_AntiShield",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Item_AssaultRifle_Pneumatic_01_AntiShield",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/BP_Item_AssaultRifle_Pneumatic_01_AntiShield.BP_Item_AssaultRifle_Pneumatic_01_AntiShield_C",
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
            DisplayTags: s_assaultRifleDisplayTags,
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

    /// <summary>Kettle (AntiShield, FullAuto) — <c>DA_Item_AssaultRifle_Pneumatic_01_AntiShield_FullAuto</c>.</summary>
    public static AscendedFirearmBatch1Definition AssaultRiflePneumatic01AntiShieldFullAuto { get; } =
        new(
            Name: "AssaultRifle_Pneumatic_01_AntiShield_FullAuto",
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Item_AssaultRifle_Pneumatic_01_AntiShield_FullAuto",
            ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/BP_Item_AssaultRifle_Pneumatic_01_AntiShield_FullAuto.BP_Item_AssaultRifle_Pneumatic_01_AntiShield_FullAuto_C",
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
            DisplayTags: s_assaultRifleDisplayTags,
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

    /// <summary>All ten extracted Ascended assault rifle definitions from <c>next-batch-ascended-1.json</c>.</summary>
    public static ImmutableArray<AscendedFirearmBatch1Definition> All { get; } =
    [
        AssaultRifleHeavy01Ascended,
        AssaultRifleLowTier01Ascended,
        AssaultRifleLowTier01IncendiaryRounds,
        AssaultRifleLowTier01MoreReload,
        AssaultRifleLowTier01MoreReloadDrumMag,
        AssaultRifleLowTier01MoreReloadDrumMagIncendiaryRounds,
        AssaultRifleLowTier01MoreReloadIncendiaryRounds,
        AssaultRiflePneumatic01Ascended,
        AssaultRiflePneumatic01AntiShield,
        AssaultRiflePneumatic01AntiShieldFullAuto,
    ];
}
