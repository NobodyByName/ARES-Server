using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted Ascended/upgraded firearm <c>ItemDataAsset</c> from
/// <c>next-batch-ascended-5.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical firearm item name (for example <c>SMG_Medium_01_Ascended</c>).</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="ItemActorClass">Soft class path of <c>ItemActorClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="WeaponVisualsOverride">Soft object path of <c>WeaponVisualsOverride</c>.</param>
/// <param name="WeaponQualityVisual">Soft object path of <c>WeaponQualityVisual</c>.</param>
/// <param name="IsUpgradedVariation">Serialized <c>bIsUpgradedVariation</c>.</param>
/// <param name="BaseQualityLevel">Serialized <c>BaseQualityLevel</c>.</param>
/// <param name="EnablesZoom">Serialized <c>bEnablesZoom</c>.</param>
/// <param name="EnablesPrediction">Serialized <c>bEnablesPrediction</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="MaxStackCount">Serialized <c>MaxStackCount</c>, or <c>null</c> when absent.</param>
/// <param name="Rarity">Serialized <c>Rarity</c>, or <c>null</c> when absent.</param>
/// <param name="CanDrop">Serialized <c>CanDrop</c>, or <c>null</c> when absent.</param>
/// <param name="EquipTime">Serialized <c>EquipTime</c>.</param>
/// <param name="UnequipTime">Serialized <c>UnequipTime</c>.</param>
/// <param name="UnequipTimeToItems">Serialized <c>UnequipTimeToItems</c>, or <c>null</c> when absent.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="Classifications">Serialized <c>Classifications</c> gameplay tags.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="DisplayTags">Serialized <c>DisplayTags</c> gameplay tags.</param>
/// <param name="QuestTags">Serialized <c>QuestTags</c> gameplay tags.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="PickupEffectsImport">Raw import index of <c>PickupEffects</c>.</param>
/// <param name="DropEffectsImport">Raw import index of <c>DropEffects</c>.</param>
/// <param name="ItemAnimationContainerImport">Raw import index of <c>ItemAnimationContainer</c>.</param>
/// <param name="SkinSlotImport">Raw import index of <c>SkinSlot</c>, or <c>null</c> when absent.</param>
/// <param name="PersistenceDataAssetImport">Raw import index of <c>PersistenceDataAsset</c>.</param>
/// <param name="PickupEffectsPath">Asset path of <c>PickupEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DropEffectsPath">Asset path of <c>DropEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="ItemAnimationContainerPath">Asset path of <c>ItemAnimationContainer</c>, or <c>null</c> when unresolved.</param>
/// <param name="SkinSlotPath">Asset path of <c>SkinSlot</c>, or <c>null</c> when unresolved.</param>
/// <param name="PersistenceDataAssetPath">Asset path of <c>PersistenceDataAsset</c>, or <c>null</c> when unresolved.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record AscendedFirearmBatch5Definition(
    string Name,
    string DataAssetPackage,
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
    int DevelopmentAvailability,
    int? MaxStackCount,
    string? Rarity,
    bool? CanDrop,
    double EquipTime,
    double UnequipTime,
    double? UnequipTimeToItems,
    string DialogueObjectTag,
    ImmutableArray<string> Classifications,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> DisplayTags,
    ImmutableArray<string> QuestTags,
    ImmutableArray<string> Tags,
    int PickupEffectsImport,
    int DropEffectsImport,
    int ItemAnimationContainerImport,
    int? SkinSlotImport,
    int PersistenceDataAssetImport,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? ItemAnimationContainerPath,
    string? SkinSlotPath,
    string? PersistenceDataAssetPath,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Batch 5 extracted Ascended/upgraded firearm item definitions from cooked <c>next-batch-ascended-5.json</c>.
/// Absent, null, and unresolved asset reference paths remain explicitly <c>null</c>.
/// </summary>
public static class AscendedFirearmsBatch5Catalog
{
    private const string HairpinActorClass =
        "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/BP_WeaponActor_Pistol_Silenced_01.BP_WeaponActor_Pistol_Silenced_01_C";

    private const string HairpinPickupMesh =
        "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/SM_Pistol_Silenced_01_A.SM_Pistol_Silenced_01_A";

    private const string HairpinVisualsOverride =
        "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Default/DA_WeaponVisuals_Pistol_Silenced_01_Ascended_Default_A.DA_WeaponVisuals_Pistol_Silenced_01_Ascended_Default_A";

    private const string HairpinQualityVisual =
        "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_QualityVisual_Pistol_Silenced_01.DA_QualityVisual_Pistol_Silenced_01";

    private const string CantoActorClass =
        "/Game/Pioneer/Items/Firearms/SMG_Medium_01/BP_WeaponActor_SMG_Medium_01.BP_WeaponActor_SMG_Medium_01_C";

    private const string CantoPickupMesh =
        "/Game/Pioneer/Items/Firearms/Shared/DefaultWhiteboxes/SM_WhiteBox_SMG.SM_WhiteBox_SMG";

    private const string CantoDefaultVisualsOverride =
        "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Default/DA_WeaponVisuals_SMG_Medium_01_Ascended_Default_A.DA_WeaponVisuals_SMG_Medium_01_Ascended_Default_A";

    private const string CantoCarbineVisualsOverride =
        "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Carbine/DA_WeaponVisuals_SMG_Medium_01_Ascended_Carbine_A.DA_WeaponVisuals_SMG_Medium_01_Ascended_Carbine_A";

    private const string CantoSprintShootingVisualsOverride =
        "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/SprintShooting/DA_WeaponVisuals_SMG_Medium_01_Ascended_SprintShooting_A.DA_WeaponVisuals_SMG_Medium_01_Ascended_SprintShooting_A";

    private const string CantoQualityVisual =
        "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_QualityVisual_SMG_Medium_01.DA_QualityVisual_SMG_Medium_01";

    private static readonly ImmutableArray<string> s_rifleClassifications = ["Item.Classification.Rifle"];
    private static readonly ImmutableArray<string> s_firearmItemTypeTags = ["Inventory.ItemType.Weapon.Firearm"];
    private static readonly ImmutableArray<string> s_pistolDisplayTags = ["UI.Crosshair.Firearm.Pistol"];
    private static readonly ImmutableArray<string> s_smgDisplayTags = ["UI.Crosshair.Firearm.SMG"];
    private static readonly ImmutableArray<string> s_assaultRifleDisplayTags = ["UI.Crosshair.Firearm.AssaultRifle"];
    private static readonly ImmutableArray<string> s_shotgunDisplayTags = ["UI.Crosshair.Firearm.Shotgun"];

    private static readonly ImmutableArray<string> s_hairpinTags =
    [
        "Mod.Visual.Mag.Pistol.Light",
        "Item.Flag.Upgraded",
        "Online.Release.2.0",
        "ItemSkin.ItemType.SkinnableItem",
        "ItemSkin.SkinnableItem.PistolSilenced01"
    ];

    private static readonly ImmutableArray<string> s_hairpinQuestTags =
    [
        "Quest.Groups.Items.AllWeapons",
        "Quest.Groups.Items.LightAmmoWeapon",
        "Quest.Groups.Items.SpecificWeapon.Hairpin"
    ];

    private static readonly ImmutableArray<string> s_cantoSkinnableTags =
    [
        "Mod.Visual.Mag.SMG.Medium",
        "Item.Flag.Upgraded",
        "Online.Release.2.0",
        "ItemSkin.ItemType.SkinnableItem",
        "ItemSkin.SkinnableItem.SMGMedium01"
    ];

    private static readonly ImmutableArray<string> s_cantoCarbineTags =
    [
        "Mod.Visual.Mag.SMG.Medium",
        "Item.Flag.Upgraded",
        "Online.Release.2.0"
    ];

    private static readonly ImmutableArray<string> s_cantoQuestTags =
    [
        "Quest.Groups.Items.AllWeapons",
        "Quest.Groups.Items.MediumAmmoWeapon",
        "Quest.Groups.Items.SpecificWeapon.Canto"
    ];

    private static readonly ImmutableArray<string> s_ilToroTags =
    [
        "ItemSkin.ItemType.SkinnableItem",
        "ItemSkin.SkinnableItem.ShotgunPumpAction01",
        "Item.Flag.Upgraded",
        "Online.Release.2.0"
    ];

    private static readonly ImmutableArray<string> s_ilToroQuestTags =
    [
        "Quest.Groups.Items.AllWeapons",
        "Quest.Groups.Items.ShotgunAmmoWeapon",
        "Quest.Groups.Items.SpecificWeapon.IlToro",
        "Quest.Groups.Items.Shotguns"
    ];

    /// <summary>Pistol_Silenced_01_IncendiaryRounds — Hairpin upgraded permutation.</summary>
    public static AscendedFirearmBatch5Definition Pistol_Silenced_01_IncendiaryRounds { get; } = new(
        Name: "Pistol_Silenced_01_IncendiaryRounds",
        DataAssetPackage: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_Item_Pistol_Silenced_01_IncendiaryRounds",
        ItemClass: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/BP_Item_Pistol_Silenced_01_IncendiaryRounds.BP_Item_Pistol_Silenced_01_IncendiaryRounds_C",
        ItemActorClass: HairpinActorClass,
        DefaultPickupMesh: HairpinPickupMesh,
        WeaponVisualsOverride: HairpinVisualsOverride,
        WeaponQualityVisual: HairpinQualityVisual,
        IsUpgradedVariation: true,
        BaseQualityLevel: 3,
        EnablesZoom: true,
        EnablesPrediction: true,
        Weight: 3.0,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        Rarity: null,
        CanDrop: null,
        EquipTime: 0.55,
        UnequipTime: 0.35,
        UnequipTimeToItems: 0.25,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Hairpin",
        Classifications: s_rifleClassifications,
        InventoryItemTypeTags: s_firearmItemTypeTags,
        DisplayTags: s_pistolDisplayTags,
        QuestTags: s_hairpinQuestTags,
        Tags: s_hairpinTags,
        PickupEffectsImport: -7,
        DropEffectsImport: -6,
        ItemAnimationContainerImport: -22,
        SkinSlotImport: -10,
        PersistenceDataAssetImport: -19,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        SkinSlotPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Pistol_Silenced_01_SemiAuto — Hairpin upgraded permutation.</summary>
    public static AscendedFirearmBatch5Definition Pistol_Silenced_01_SemiAuto { get; } = new(
        Name: "Pistol_Silenced_01_SemiAuto",
        DataAssetPackage: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_Item_Pistol_Silenced_01_SemiAuto",
        ItemClass: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/BP_Item_Pistol_Silenced_01_SemiAuto.BP_Item_Pistol_Silenced_01_SemiAuto_C",
        ItemActorClass: HairpinActorClass,
        DefaultPickupMesh: HairpinPickupMesh,
        WeaponVisualsOverride: HairpinVisualsOverride,
        WeaponQualityVisual: HairpinQualityVisual,
        IsUpgradedVariation: true,
        BaseQualityLevel: 3,
        EnablesZoom: true,
        EnablesPrediction: true,
        Weight: 3.0,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        Rarity: null,
        CanDrop: null,
        EquipTime: 0.55,
        UnequipTime: 0.35,
        UnequipTimeToItems: 0.25,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Hairpin",
        Classifications: s_rifleClassifications,
        InventoryItemTypeTags: s_firearmItemTypeTags,
        DisplayTags: s_pistolDisplayTags,
        QuestTags: s_hairpinQuestTags,
        Tags: s_hairpinTags,
        PickupEffectsImport: -7,
        DropEffectsImport: -6,
        ItemAnimationContainerImport: -22,
        SkinSlotImport: -10,
        PersistenceDataAssetImport: -19,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        SkinSlotPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Pistol_Silenced_01_SemiAuto_SprintShooting — Hairpin upgraded permutation.</summary>
    public static AscendedFirearmBatch5Definition Pistol_Silenced_01_SemiAuto_SprintShooting { get; } = new(
        Name: "Pistol_Silenced_01_SemiAuto_SprintShooting",
        DataAssetPackage: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_Item_Pistol_Silenced_01_SemiAuto_SprintShooting",
        ItemClass: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/BP_Item_Pistol_Silenced_01_SemiAuto_SprintShooting.BP_Item_Pistol_Silenced_01_SemiAuto_SprintShooting_C",
        ItemActorClass: HairpinActorClass,
        DefaultPickupMesh: HairpinPickupMesh,
        WeaponVisualsOverride: HairpinVisualsOverride,
        WeaponQualityVisual: HairpinQualityVisual,
        IsUpgradedVariation: true,
        BaseQualityLevel: 3,
        EnablesZoom: true,
        EnablesPrediction: true,
        Weight: 3.0,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        Rarity: null,
        CanDrop: null,
        EquipTime: 0.55,
        UnequipTime: 0.35,
        UnequipTimeToItems: 0.25,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Hairpin",
        Classifications: s_rifleClassifications,
        InventoryItemTypeTags: s_firearmItemTypeTags,
        DisplayTags: s_pistolDisplayTags,
        QuestTags: s_hairpinQuestTags,
        Tags: s_hairpinTags,
        PickupEffectsImport: -7,
        DropEffectsImport: -6,
        ItemAnimationContainerImport: -22,
        SkinSlotImport: -10,
        PersistenceDataAssetImport: -19,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        SkinSlotPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>SMG_Medium_01_Ascended — Canto base upgraded variation.</summary>
    public static AscendedFirearmBatch5Definition SMG_Medium_01_Ascended { get; } = new(
        Name: "SMG_Medium_01_Ascended",
        DataAssetPackage: "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/DA_Item_SMG_Medium_01_Ascended",
        ItemClass: "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/BP_Item_SMG_Medium_01_Ascended.BP_Item_SMG_Medium_01_Ascended_C",
        ItemActorClass: CantoActorClass,
        DefaultPickupMesh: CantoPickupMesh,
        WeaponVisualsOverride: CantoDefaultVisualsOverride,
        WeaponQualityVisual: CantoQualityVisual,
        IsUpgradedVariation: true,
        BaseQualityLevel: 3,
        EnablesZoom: true,
        EnablesPrediction: true,
        Weight: 4.0,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        Rarity: null,
        CanDrop: false,
        EquipTime: 0.6,
        UnequipTime: 0.45,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Canto",
        Classifications: s_rifleClassifications,
        InventoryItemTypeTags: s_firearmItemTypeTags,
        DisplayTags: s_smgDisplayTags,
        QuestTags: s_cantoQuestTags,
        Tags: s_cantoSkinnableTags,
        PickupEffectsImport: -7,
        DropEffectsImport: -6,
        ItemAnimationContainerImport: -22,
        SkinSlotImport: -10,
        PersistenceDataAssetImport: -19,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        SkinSlotPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>SMG_Medium_01_Carbine — Canto carbine permutation (no <c>SkinSlot</c>).</summary>
    public static AscendedFirearmBatch5Definition SMG_Medium_01_Carbine { get; } = new(
        Name: "SMG_Medium_01_Carbine",
        DataAssetPackage: "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_Item_SMG_Medium_01_Carbine",
        ItemClass: "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/BP_Item_SMG_Medium_01_Carbine.BP_Item_SMG_Medium_01_Carbine_C",
        ItemActorClass: CantoActorClass,
        DefaultPickupMesh: CantoPickupMesh,
        WeaponVisualsOverride: CantoCarbineVisualsOverride,
        WeaponQualityVisual: CantoQualityVisual,
        IsUpgradedVariation: true,
        BaseQualityLevel: 3,
        EnablesZoom: true,
        EnablesPrediction: true,
        Weight: 4.0,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        Rarity: null,
        CanDrop: false,
        EquipTime: 0.6,
        UnequipTime: 0.45,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Canto",
        Classifications: s_rifleClassifications,
        InventoryItemTypeTags: s_firearmItemTypeTags,
        DisplayTags: s_assaultRifleDisplayTags,
        QuestTags: s_cantoQuestTags,
        Tags: s_cantoCarbineTags,
        PickupEffectsImport: -6,
        DropEffectsImport: -5,
        ItemAnimationContainerImport: -18,
        SkinSlotImport: null,
        PersistenceDataAssetImport: -15,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        SkinSlotPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>SMG_Medium_01_IncendiaryRounds — Canto incendiary rounds permutation.</summary>
    public static AscendedFirearmBatch5Definition SMG_Medium_01_IncendiaryRounds { get; } = new(
        Name: "SMG_Medium_01_IncendiaryRounds",
        DataAssetPackage: "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_Item_SMG_Medium_01_IncendiaryRounds",
        ItemClass: "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/BP_Item_SMG_Medium_01_IncendiaryRounds.BP_Item_SMG_Medium_01_IncendiaryRounds_C",
        ItemActorClass: CantoActorClass,
        DefaultPickupMesh: CantoPickupMesh,
        WeaponVisualsOverride: CantoDefaultVisualsOverride,
        WeaponQualityVisual: CantoQualityVisual,
        IsUpgradedVariation: true,
        BaseQualityLevel: 3,
        EnablesZoom: true,
        EnablesPrediction: true,
        Weight: 4.0,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        Rarity: null,
        CanDrop: false,
        EquipTime: 0.6,
        UnequipTime: 0.45,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Canto",
        Classifications: s_rifleClassifications,
        InventoryItemTypeTags: s_firearmItemTypeTags,
        DisplayTags: s_smgDisplayTags,
        QuestTags: s_cantoQuestTags,
        Tags: s_cantoSkinnableTags,
        PickupEffectsImport: -7,
        DropEffectsImport: -6,
        ItemAnimationContainerImport: -22,
        SkinSlotImport: -10,
        PersistenceDataAssetImport: -19,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        SkinSlotPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>SMG_Medium_01_IncendiaryRounds_Carbine — Canto incendiary rounds carbine permutation (no <c>SkinSlot</c>).</summary>
    public static AscendedFirearmBatch5Definition SMG_Medium_01_IncendiaryRounds_Carbine { get; } = new(
        Name: "SMG_Medium_01_IncendiaryRounds_Carbine",
        DataAssetPackage: "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_Item_SMG_Medium_01_IncendiaryRounds_Carbine",
        ItemClass: "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/BP_Item_SMG_Medium_01_IncendiaryRounds_Carbine.BP_Item_SMG_Medium_01_IncendiaryRounds_Carbine_C",
        ItemActorClass: CantoActorClass,
        DefaultPickupMesh: CantoPickupMesh,
        WeaponVisualsOverride: CantoCarbineVisualsOverride,
        WeaponQualityVisual: CantoQualityVisual,
        IsUpgradedVariation: true,
        BaseQualityLevel: 3,
        EnablesZoom: true,
        EnablesPrediction: true,
        Weight: 4.0,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        Rarity: null,
        CanDrop: false,
        EquipTime: 0.6,
        UnequipTime: 0.45,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Canto",
        Classifications: s_rifleClassifications,
        InventoryItemTypeTags: s_firearmItemTypeTags,
        DisplayTags: s_assaultRifleDisplayTags,
        QuestTags: s_cantoQuestTags,
        Tags: s_cantoCarbineTags,
        PickupEffectsImport: -6,
        DropEffectsImport: -5,
        ItemAnimationContainerImport: -18,
        SkinSlotImport: null,
        PersistenceDataAssetImport: -15,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        SkinSlotPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>SMG_Medium_01_IncendiaryRounds_SprintShooting — Canto incendiary rounds sprint-shooting permutation.</summary>
    public static AscendedFirearmBatch5Definition SMG_Medium_01_IncendiaryRounds_SprintShooting { get; } = new(
        Name: "SMG_Medium_01_IncendiaryRounds_SprintShooting",
        DataAssetPackage: "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_Item_SMG_Medium_01_IncendiaryRounds_SprintShooting",
        ItemClass: "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/BP_Item_SMG_Medium_01_IncendiaryRounds_SprintShooting.BP_Item_SMG_Medium_01_IncendiaryRounds_SprintShooting_C",
        ItemActorClass: CantoActorClass,
        DefaultPickupMesh: CantoPickupMesh,
        WeaponVisualsOverride: CantoSprintShootingVisualsOverride,
        WeaponQualityVisual: CantoQualityVisual,
        IsUpgradedVariation: true,
        BaseQualityLevel: 3,
        EnablesZoom: true,
        EnablesPrediction: true,
        Weight: 4.0,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        Rarity: null,
        CanDrop: false,
        EquipTime: 0.6,
        UnequipTime: 0.45,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Canto",
        Classifications: s_rifleClassifications,
        InventoryItemTypeTags: s_firearmItemTypeTags,
        DisplayTags: s_smgDisplayTags,
        QuestTags: s_cantoQuestTags,
        Tags: s_cantoSkinnableTags,
        PickupEffectsImport: -7,
        DropEffectsImport: -6,
        ItemAnimationContainerImport: -22,
        SkinSlotImport: -10,
        PersistenceDataAssetImport: -19,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        SkinSlotPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>SMG_Medium_01_SprintShooting — Canto sprint-shooting permutation.</summary>
    public static AscendedFirearmBatch5Definition SMG_Medium_01_SprintShooting { get; } = new(
        Name: "SMG_Medium_01_SprintShooting",
        DataAssetPackage: "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_Item_SMG_Medium_01_SprintShooting",
        ItemClass: "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/BP_Item_SMG_Medium_01_SprintShooting.BP_Item_SMG_Medium_01_SprintShooting_C",
        ItemActorClass: CantoActorClass,
        DefaultPickupMesh: CantoPickupMesh,
        WeaponVisualsOverride: CantoSprintShootingVisualsOverride,
        WeaponQualityVisual: CantoQualityVisual,
        IsUpgradedVariation: true,
        BaseQualityLevel: 3,
        EnablesZoom: true,
        EnablesPrediction: true,
        Weight: 4.0,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        Rarity: null,
        CanDrop: false,
        EquipTime: 0.6,
        UnequipTime: 0.45,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Canto",
        Classifications: s_rifleClassifications,
        InventoryItemTypeTags: s_firearmItemTypeTags,
        DisplayTags: s_smgDisplayTags,
        QuestTags: s_cantoQuestTags,
        Tags: s_cantoSkinnableTags,
        PickupEffectsImport: -7,
        DropEffectsImport: -6,
        ItemAnimationContainerImport: -22,
        SkinSlotImport: -10,
        PersistenceDataAssetImport: -19,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        SkinSlotPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Shotgun_PumpAction_01_Ascended — IlToro base upgraded variation.</summary>
    public static AscendedFirearmBatch5Definition Shotgun_PumpAction_01_Ascended { get; } = new(
        Name: "Shotgun_PumpAction_01_Ascended",
        DataAssetPackage: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Ascended/DA_Item_Shotgun_PumpAction_01_Ascended",
        ItemClass: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Ascended/BP_Item_Shotgun_PumpAction_01_Ascended.BP_Item_Shotgun_PumpAction_01_Ascended_C",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/BP_WeaponActor_Shotgun_PumpAction_01.BP_WeaponActor_Shotgun_PumpAction_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/SM_Shotgun_PumpAction_01_A.SM_Shotgun_PumpAction_01_A",
        WeaponVisualsOverride: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Ascended/Default/DA_WeaponVisuals_Shotgun_PumpAction_01_Ascended_Default_A.DA_WeaponVisuals_Shotgun_PumpAction_01_Ascended_Default_A",
        WeaponQualityVisual: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_QualityVisual_Shotgun_PumpAction_01.DA_QualityVisual_Shotgun_PumpAction_01",
        IsUpgradedVariation: true,
        BaseQualityLevel: 3,
        EnablesZoom: true,
        EnablesPrediction: true,
        Weight: 8.0,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        Rarity: null,
        CanDrop: null,
        EquipTime: 0.85,
        UnequipTime: 0.5,
        UnequipTimeToItems: 0.25,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.IlToro",
        Classifications: s_rifleClassifications,
        InventoryItemTypeTags: s_firearmItemTypeTags,
        DisplayTags: s_shotgunDisplayTags,
        QuestTags: s_ilToroQuestTags,
        Tags: s_ilToroTags,
        PickupEffectsImport: -7,
        DropEffectsImport: -6,
        ItemAnimationContainerImport: -22,
        SkinSlotImport: -10,
        PersistenceDataAssetImport: -19,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        SkinSlotPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>All ten verified Ascended/upgraded firearm definitions from batch 5.</summary>
    public static ImmutableArray<AscendedFirearmBatch5Definition> All { get; } =
    [
        Pistol_Silenced_01_IncendiaryRounds,
        Pistol_Silenced_01_SemiAuto,
        Pistol_Silenced_01_SemiAuto_SprintShooting,
        SMG_Medium_01_Ascended,
        SMG_Medium_01_Carbine,
        SMG_Medium_01_IncendiaryRounds,
        SMG_Medium_01_IncendiaryRounds_Carbine,
        SMG_Medium_01_IncendiaryRounds_SprintShooting,
        SMG_Medium_01_SprintShooting,
        Shotgun_PumpAction_01_Ascended
    ];
}
