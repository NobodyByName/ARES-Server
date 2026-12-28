using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted Ascended/upgraded variation <c>DA_Item_*</c> firearm asset from
/// <c>next-batch-ascended-4.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record AscendedFirearmBatch4Definition(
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
    double? UnequipTime,
    double UnequipTimeToItems,
    double? EquipTime,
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
/// Verified batch 4 Ascended firearm definitions extracted from cooked <c>next-batch-ascended-4.json</c>.
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class AscendedFirearmsBatch4Catalog
{
    private const string AnvilActorClass =
        "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/BP_WeaponActor_HandCannon_SingleAction_01.BP_WeaponActor_HandCannon_SingleAction_01_C";

    private const string AnvilPickupMesh =
        "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/SM_Handcannon_SingleAction_01.SM_Handcannon_SingleAction_01";

    private const string AnvilDefaultVisuals =
        "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Default/DA_WeaponVisuals_HandCannon_SingleAction_01_Ascended_Default_A.DA_WeaponVisuals_HandCannon_SingleAction_01_Ascended_Default_A";

    private const string AnvilQualityVisual =
        "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_QualityVisual_HandCannon_SingleAction_01.DA_QualityVisual_HandCannon_SingleAction_01";

    private const string BurlettaActorClass =
        "/Game/Pioneer/Items/Firearms/Pistol_01/BP_WeaponActor_Pistol_01.BP_WeaponActor_Pistol_01_C";

    private const string BurlettaPickupMesh =
        "/Game/Pioneer/Items/Firearms/Pistol_01/SM_Pistol_01_A.SM_Pistol_01_A";

    private const string BurlettaDefaultVisuals =
        "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Default/DA_WeaponVisuals_Pistol_01_Ascended_Default_A.DA_WeaponVisuals_Pistol_01_Ascended_Default_A";

    private const string BurlettaQualityVisual =
        "/Game/Pioneer/Items/Firearms/Pistol_01/DA_QualityVisual_Pistol_01.DA_QualityVisual_Pistol_01";

    private const string HairpinActorClass =
        "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/BP_WeaponActor_Pistol_Silenced_01.BP_WeaponActor_Pistol_Silenced_01_C";

    private const string HairpinPickupMesh =
        "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/SM_Pistol_Silenced_01_A.SM_Pistol_Silenced_01_A";

    private const string HairpinDefaultVisuals =
        "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Default/DA_WeaponVisuals_Pistol_Silenced_01_Ascended_Default_A.DA_WeaponVisuals_Pistol_Silenced_01_Ascended_Default_A";

    private const string HairpinQualityVisual =
        "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_QualityVisual_Pistol_Silenced_01.DA_QualityVisual_Pistol_Silenced_01";

    private static readonly ImmutableArray<string> s_rifleClassifications =
        ["Item.Classification.Rifle"];

    private static readonly ImmutableArray<string> s_firearmInventoryTags =
        ["Inventory.ItemType.Weapon.Firearm"];

    private static readonly ImmutableArray<string> s_anvilDisplayTags =
        ["UI.Crosshair.Firearm.RifleAndHandCannon"];

    private static readonly ImmutableArray<string> s_pistolDisplayTags =
        ["UI.Crosshair.Firearm.Pistol"];

    private static readonly ImmutableArray<string> s_anvilTags =
        ["ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.HandCannonSingleAction01", "Item.Flag.Upgraded", "Online.Release.2.0"];

    private static readonly ImmutableArray<string> s_anvilQuestTags =
        ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.HeavyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Anvil"];

    private static readonly ImmutableArray<string> s_burlettaTags =
        ["Mod.Visual.Mag.Pistol.Light", "Item.Flag.Upgraded", "Online.Release.2.0", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.Pistol01"];

    private static readonly ImmutableArray<string> s_burlettaBaseQuestTags =
        ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LightAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Burletta"];

    private static readonly ImmutableArray<string> s_burlettaBurstResearchQuestTags =
        ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LightAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Burletta", "Quest.Groups.Items.WeaponBurstResearch"];

    private static readonly ImmutableArray<string> s_hairpinTags =
        ["Mod.Visual.Mag.Pistol.Light", "Item.Flag.Upgraded", "Online.Release.2.0", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.PistolSilenced01"];

    private static readonly ImmutableArray<string> s_hairpinQuestTags =
        ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LightAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Hairpin"];

    /// <summary>Anvil (XRounds) — <c>DA_Item_HandCannon_SingleAction_01_XRounds</c>.</summary>
    public static AscendedFirearmBatch4Definition HandCannonSingleAction01XRounds { get; } =
        new(
            Name: "HandCannon_SingleAction_01_XRounds",
            PackagePath: "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Permutations/DA_Item_HandCannon_SingleAction_01_XRounds",
            ItemClass: "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Permutations/BP_Item_HandCannon_SingleAction_01_XRounds.BP_Item_HandCannon_SingleAction_01_XRounds_C",
            ItemActorClass: AnvilActorClass,
            DefaultPickupMesh: AnvilPickupMesh,
            WeaponVisualsOverride: AnvilDefaultVisuals,
            WeaponQualityVisual: AnvilQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 5,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.4,
            UnequipTimeToItems: 0.25,
            EquipTime: 0.65,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Anvil",
            Classifications: s_rifleClassifications,
            DisplayTags: s_anvilDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_anvilTags,
            QuestTags: s_anvilQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Burletta (Ascended) — <c>DA_Item_Pistol_01_Ascended</c>.</summary>
    public static AscendedFirearmBatch4Definition Pistol01Ascended { get; } =
        new(
            Name: "Pistol_01_Ascended",
            PackagePath: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/DA_Item_Pistol_01_Ascended",
            ItemClass: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/BP_Item_Pistol_01_Ascended.BP_Item_Pistol_01_Ascended_C",
            ItemActorClass: BurlettaActorClass,
            DefaultPickupMesh: BurlettaPickupMesh,
            WeaponVisualsOverride: BurlettaDefaultVisuals,
            WeaponQualityVisual: BurlettaQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 4,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: null,
            UnequipTimeToItems: 0.25,
            EquipTime: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Burletta",
            Classifications: s_rifleClassifications,
            DisplayTags: s_pistolDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_burlettaTags,
            QuestTags: s_burlettaBaseQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Burletta (Burst) — <c>DA_Item_Pistol_01_Burst</c>.</summary>
    public static AscendedFirearmBatch4Definition Pistol01Burst { get; } =
        new(
            Name: "Pistol_01_Burst",
            PackagePath: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Item_Pistol_01_Burst",
            ItemClass: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/BP_Item_Pistol_01_Burst.BP_Item_Pistol_01_Burst_C",
            ItemActorClass: BurlettaActorClass,
            DefaultPickupMesh: BurlettaPickupMesh,
            WeaponVisualsOverride: BurlettaDefaultVisuals,
            WeaponQualityVisual: BurlettaQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 4,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: null,
            UnequipTimeToItems: 0.25,
            EquipTime: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Burletta",
            Classifications: s_rifleClassifications,
            DisplayTags: s_pistolDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_burlettaTags,
            QuestTags: s_burlettaBurstResearchQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Burletta (Burst_IncreasedBurst) — <c>DA_Item_Pistol_01_Burst_IncreasedBurst</c>.</summary>
    public static AscendedFirearmBatch4Definition Pistol01BurstIncreasedBurst { get; } =
        new(
            Name: "Pistol_01_Burst_IncreasedBurst",
            PackagePath: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Item_Pistol_01_Burst_IncreasedBurst",
            ItemClass: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/BP_Item_Pistol_01_Burst_IncreasedBurst.BP_Item_Pistol_01_Burst_IncreasedBurst_C",
            ItemActorClass: BurlettaActorClass,
            DefaultPickupMesh: BurlettaPickupMesh,
            WeaponVisualsOverride: BurlettaDefaultVisuals,
            WeaponQualityVisual: BurlettaQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 4,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: null,
            UnequipTimeToItems: 0.25,
            EquipTime: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Burletta",
            Classifications: s_rifleClassifications,
            DisplayTags: s_pistolDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_burlettaTags,
            QuestTags: s_burlettaBurstResearchQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Burletta (Burst_IncreasedBurst_SprintShooting) — <c>DA_Item_Pistol_01_Burst_IncreasedBurst_SprintShooting</c>.</summary>
    public static AscendedFirearmBatch4Definition Pistol01BurstIncreasedBurstSprintShooting { get; } =
        new(
            Name: "Pistol_01_Burst_IncreasedBurst_SprintShooting",
            PackagePath: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Item_Pistol_01_Burst_IncreasedBurst_SprintShooting",
            ItemClass: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/BP_Item_Pistol_01_Burst_IncreasedBurst_SprintShooting.BP_Item_Pistol_01_Burst_IncreasedBurst_SprintShooting_C",
            ItemActorClass: BurlettaActorClass,
            DefaultPickupMesh: BurlettaPickupMesh,
            WeaponVisualsOverride: BurlettaDefaultVisuals,
            WeaponQualityVisual: BurlettaQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 4,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: null,
            UnequipTimeToItems: 0.25,
            EquipTime: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Burletta",
            Classifications: s_rifleClassifications,
            DisplayTags: s_pistolDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_burlettaTags,
            QuestTags: s_burlettaBurstResearchQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Burletta (Burst_SprintShooting) — <c>DA_Item_Pistol_01_Burst_SprintShooting</c>.</summary>
    public static AscendedFirearmBatch4Definition Pistol01BurstSprintShooting { get; } =
        new(
            Name: "Pistol_01_Burst_SprintShooting",
            PackagePath: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Item_Pistol_01_Burst_SprintShooting",
            ItemClass: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/BP_Item_Pistol_01_Burst_SprintShooting.BP_Item_Pistol_01_Burst_SprintShooting_C",
            ItemActorClass: BurlettaActorClass,
            DefaultPickupMesh: BurlettaPickupMesh,
            WeaponVisualsOverride: BurlettaDefaultVisuals,
            WeaponQualityVisual: BurlettaQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 4,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: null,
            UnequipTimeToItems: 0.25,
            EquipTime: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Burletta",
            Classifications: s_rifleClassifications,
            DisplayTags: s_pistolDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_burlettaTags,
            QuestTags: s_burlettaBurstResearchQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Burletta (FullAuto) — <c>DA_Item_Pistol_01_FullAuto</c>.</summary>
    public static AscendedFirearmBatch4Definition Pistol01FullAuto { get; } =
        new(
            Name: "Pistol_01_FullAuto",
            PackagePath: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Item_Pistol_01_FullAuto",
            ItemClass: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/BP_Item_Pistol_01_FullAuto.BP_Item_Pistol_01_FullAuto_C",
            ItemActorClass: BurlettaActorClass,
            DefaultPickupMesh: BurlettaPickupMesh,
            WeaponVisualsOverride: BurlettaDefaultVisuals,
            WeaponQualityVisual: BurlettaQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 4,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: null,
            UnequipTimeToItems: 0.25,
            EquipTime: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Burletta",
            Classifications: s_rifleClassifications,
            DisplayTags: s_pistolDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_burlettaTags,
            QuestTags: s_burlettaBaseQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Burletta (FullAuto_SprintShooting) — <c>DA_Item_Pistol_01_FullAuto_SprintShooting</c>.</summary>
    public static AscendedFirearmBatch4Definition Pistol01FullAutoSprintShooting { get; } =
        new(
            Name: "Pistol_01_FullAuto_SprintShooting",
            PackagePath: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Item_Pistol_01_FullAuto_SprintShooting",
            ItemClass: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/BP_Item_Pistol_01_FullAuto_SprintShooting.BP_Item_Pistol_01_FullAuto_SprintShooting_C",
            ItemActorClass: BurlettaActorClass,
            DefaultPickupMesh: BurlettaPickupMesh,
            WeaponVisualsOverride: BurlettaDefaultVisuals,
            WeaponQualityVisual: BurlettaQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 4,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: null,
            UnequipTimeToItems: 0.25,
            EquipTime: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Burletta",
            Classifications: s_rifleClassifications,
            DisplayTags: s_pistolDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_burlettaTags,
            QuestTags: s_burlettaBaseQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Burletta (SprintShooting) — <c>DA_Item_Pistol_01_SprintShooting</c>.</summary>
    public static AscendedFirearmBatch4Definition Pistol01SprintShooting { get; } =
        new(
            Name: "Pistol_01_SprintShooting",
            PackagePath: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Item_Pistol_01_SprintShooting",
            ItemClass: "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/BP_Item_Pistol_01_SprintShooting.BP_Item_Pistol_01_SprintShooting_C",
            ItemActorClass: BurlettaActorClass,
            DefaultPickupMesh: BurlettaPickupMesh,
            WeaponVisualsOverride: BurlettaDefaultVisuals,
            WeaponQualityVisual: BurlettaQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 4,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: null,
            UnequipTimeToItems: 0.25,
            EquipTime: null,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Burletta",
            Classifications: s_rifleClassifications,
            DisplayTags: s_pistolDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_burlettaTags,
            QuestTags: s_burlettaBaseQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Hairpin (Ascended) — <c>DA_Item_Pistol_Silenced_01_Ascended</c>.</summary>
    public static AscendedFirearmBatch4Definition PistolSilenced01Ascended { get; } =
        new(
            Name: "Pistol_Silenced_01_Ascended",
            PackagePath: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/DA_Item_Pistol_Silenced_01_Ascended",
            ItemClass: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/BP_Item_Pistol_Silenced_01_Ascended.BP_Item_Pistol_Silenced_01_Ascended_C",
            ItemActorClass: HairpinActorClass,
            DefaultPickupMesh: HairpinPickupMesh,
            WeaponVisualsOverride: HairpinDefaultVisuals,
            WeaponQualityVisual: HairpinQualityVisual,
            IsUpgradedVariation: true,
            BaseQualityLevel: 3,
            EnablesZoom: true,
            EnablesPrediction: true,
            Weight: 3,
            ItemCategory: 1,
            Purpose: 8,
            UnequipTime: 0.35,
            UnequipTimeToItems: 0.25,
            EquipTime: 0.55,
            DevelopmentAvailability: 2,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Hairpin",
            Classifications: s_rifleClassifications,
            DisplayTags: s_pistolDisplayTags,
            DropTags: null,
            InventoryItemTypeTags: s_firearmInventoryTags,
            Tags: s_hairpinTags,
            QuestTags: s_hairpinQuestTags,
            PickupEffectsImport: -7,
            DropEffectsImport: -6,
            ItemAnimationContainerImport: -22,
            SkinSlotImport: -10,
            PersistenceDataAssetImport: -19,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten verified Ascended firearm definitions in batch 4.</summary>
    public static ImmutableArray<AscendedFirearmBatch4Definition> All { get; } =
    [
        HandCannonSingleAction01XRounds,
        Pistol01Ascended,
        Pistol01Burst,
        Pistol01BurstIncreasedBurst,
        Pistol01BurstIncreasedBurstSprintShooting,
        Pistol01BurstSprintShooting,
        Pistol01FullAuto,
        Pistol01FullAutoSprintShooting,
        Pistol01SprintShooting,
        PistolSilenced01Ascended,
    ];
}
