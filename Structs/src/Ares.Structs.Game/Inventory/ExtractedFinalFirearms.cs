using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a base firearm <c>ItemDataAsset</c> from <c>next-batch-firearms-4.json</c>.
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ExtractedFinalFirearmDefinition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string ItemActorClass,
    string DefaultPickupMesh,
    string WeaponVisualsOverride,
    string WeaponQualityVisual,
    double Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    bool EnablesZoom,
    bool EnablesPrediction,
    bool? CanDrop,
    double EquipTime,
    double UnequipTime,
    double UnequipTimeToItems,
    string DialogueObjectTag,
    ImmutableArray<string> Classifications,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> StaticLootAvoidGroups,
    ImmutableArray<string> DisplayTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> QuestTags,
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
/// Verified final batch of five base firearm definitions extracted from cooked <c>next-batch-firearms-4.json</c>.
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedFinalFirearms
{
    private const string RifleClassification = "Item.Classification.Rifle";
    private const string FirearmItemTypeTag = "Inventory.ItemType.Weapon.Firearm";
    private const string FirearmAvoidGroup = "Item.Drop.Type.Equipment.Weapon.Firearm";
    private const string AllWeaponsQuestTag = "Quest.Groups.Items.AllWeapons";
    private const string BaseReleaseTag = "Online.Release.Base";

    private static readonly ImmutableArray<string> s_classifications = [RifleClassification];
    private static readonly ImmutableArray<string> s_inventoryTags = [FirearmItemTypeTag];
    private static readonly ImmutableArray<string> s_avoidGroups = [FirearmAvoidGroup];

    /// <summary>Il Toro pump-action shotgun — <c>Shotgun_PumpAction_01</c>.</summary>
    public static ExtractedFinalFirearmDefinition ShotgunPumpAction01 { get; } =
        new ExtractedFinalFirearmDefinition(
            Name: "Shotgun_PumpAction_01",
            DataAssetPackage: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_Item_Shotgun_PumpAction_01",
            ItemClass: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/BP_Item_Shotgun_PumpAction_01.BP_Item_Shotgun_PumpAction_01_C",
            ItemActorClass: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/BP_WeaponActor_Shotgun_PumpAction_01.BP_WeaponActor_Shotgun_PumpAction_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/SM_Shotgun_PumpAction_01_A.SM_Shotgun_PumpAction_01_A",
            WeaponVisualsOverride: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_WeaponVisuals_Shotgun_PumpAction_01.DA_WeaponVisuals_Shotgun_PumpAction_01",
            WeaponQualityVisual: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_QualityVisual_Shotgun_PumpAction_01.DA_QualityVisual_Shotgun_PumpAction_01",
            Weight: 8,
            ItemCategory: 1,
            Purpose: 8,
            DevelopmentAvailability: 2,
            EnablesZoom: true,
            EnablesPrediction: true,
            CanDrop: null,
            EquipTime: 0.85,
            UnequipTime: 0.5,
            UnequipTimeToItems: 0.25,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.IlToro",
            Classifications: s_classifications,
            InventoryItemTypeTags: s_inventoryTags,
            DropTags: ["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Weapon.Firearm.ShotgunAmmo", "Item.Drop.Rarity.02Uncommon"],
            StaticLootAvoidGroups: s_avoidGroups,
            DisplayTags: ["UI.Crosshair.Firearm.Shotgun"],
            Tags: [BaseReleaseTag, "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.ShotgunPumpAction01"],
            QuestTags: [AllWeaponsQuestTag, "Quest.Groups.Items.ShotgunAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.IlToro", "Quest.Groups.Items.Shotguns"],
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

    /// <summary>Vulcano semi-auto shotgun — <c>Shotgun_SemiAuto_01</c>.</summary>
    public static ExtractedFinalFirearmDefinition ShotgunSemiAuto01 { get; } =
        new ExtractedFinalFirearmDefinition(
            Name: "Shotgun_SemiAuto_01",
            DataAssetPackage: "/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_Item_Shotgun_SemiAuto_01",
            ItemClass: "/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/BP_Item_Shotgun_SemiAuto_01.BP_Item_Shotgun_SemiAuto_01_C",
            ItemActorClass: "/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/BP_WeaponActor_Shotgun_SemiAuto_01.BP_WeaponActor_Shotgun_SemiAuto_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/SM_Shotgun_SemiAuto_01_A.SM_Shotgun_SemiAuto_01_A",
            WeaponVisualsOverride: "/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_WeaponVisuals_Shotgun_SemiAuto_01.DA_WeaponVisuals_Shotgun_SemiAuto_01",
            WeaponQualityVisual: "/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_QualityVisual_Shotgun_SemiAuto_01.DA_QualityVisual_Shotgun_SemiAuto_01",
            Weight: 8,
            ItemCategory: 1,
            Purpose: 8,
            DevelopmentAvailability: 2,
            EnablesZoom: true,
            EnablesPrediction: true,
            CanDrop: null,
            EquipTime: 1.05,
            UnequipTime: 0.45,
            UnequipTimeToItems: 0.25,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Vulcano",
            Classifications: s_classifications,
            InventoryItemTypeTags: s_inventoryTags,
            DropTags: ["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Weapon.Firearm.ShotgunAmmo", "Item.Drop.Rarity.04Epic"],
            StaticLootAvoidGroups: s_avoidGroups,
            DisplayTags: ["UI.Crosshair.Firearm.Shotgun"],
            Tags: [BaseReleaseTag, "Mod.Visual.Mag.Shotgun.Auto", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.ShotgunSemiAuto01"],
            QuestTags: [AllWeaponsQuestTag, "Quest.Groups.Items.ShotgunAmmoWeapon", "Quest.Groups.Items.Shotguns"],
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

    /// <summary>Osprey bolt-action sniper rifle — <c>SniperRifle_BoltAction_Medium_01</c>.</summary>
    public static ExtractedFinalFirearmDefinition SniperRifleBoltActionMedium01 { get; } =
        new ExtractedFinalFirearmDefinition(
            Name: "SniperRifle_BoltAction_Medium_01",
            DataAssetPackage: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/DA_Item_SniperRifle_BoltAction_Medium_01",
            ItemClass: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/BP_Item_SniperRifle_BoltAction_Medium_01.BP_Item_SniperRifle_BoltAction_Medium_01_C",
            ItemActorClass: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/BP_WeaponActor_SniperRifle_BoltAction_Medium_01.BP_WeaponActor_SniperRifle_BoltAction_Medium_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/SM_SniperRifle_BoltAction_Medium_01_A.SM_SniperRifle_BoltAction_Medium_01_A",
            WeaponVisualsOverride: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01.DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01",
            WeaponQualityVisual: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/DA_QualityVisual_SniperRifle_BoltAction_Medium_01.DA_QualityVisual_SniperRifle_BoltAction_Medium_01",
            Weight: 7,
            ItemCategory: 1,
            Purpose: 8,
            DevelopmentAvailability: 2,
            EnablesZoom: true,
            EnablesPrediction: true,
            CanDrop: null,
            EquipTime: 1.1,
            UnequipTime: 0.6,
            UnequipTimeToItems: 0.25,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Osprey",
            Classifications: s_classifications,
            InventoryItemTypeTags: s_inventoryTags,
            DropTags: ["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Weapon.Firearm.MediumAmmo", "Item.Drop.Rarity.03Rare"],
            StaticLootAvoidGroups: s_avoidGroups,
            DisplayTags: ["UI.Crosshair.Scope.Sniper"],
            Tags: [BaseReleaseTag, "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01"],
            QuestTags: ["Quest.Groups.Items.MediumAmmoWeapon", AllWeaponsQuestTag, "Quest.Groups.Items.SpecificWeapon.Osprey"],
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

    /// <summary>Equalizer beam rifle — <c>Special_BeamRifle_01</c>.</summary>
    public static ExtractedFinalFirearmDefinition SpecialBeamRifle01 { get; } =
        new ExtractedFinalFirearmDefinition(
            Name: "Special_BeamRifle_01",
            DataAssetPackage: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/DA_Item_Special_BeamRifle_01",
            ItemClass: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/BP_Item_Special_BeamRifle_01.BP_Item_Special_BeamRifle_01_C",
            ItemActorClass: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/BP_WeaponActor_Special_BeamRifle_01.BP_WeaponActor_Special_BeamRifle_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/SM_Special_BeamRifle_01_A.SM_Special_BeamRifle_01_A",
            WeaponVisualsOverride: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/DA_WeaponVisuals_Special_BeamRifle_01.DA_WeaponVisuals_Special_BeamRifle_01",
            WeaponQualityVisual: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/DA_QualityVisual_Special_BeamRifle_01.DA_QualityVisual_Special_BeamRifle_01",
            Weight: 14,
            ItemCategory: 1,
            Purpose: 8,
            DevelopmentAvailability: 2,
            EnablesZoom: true,
            EnablesPrediction: true,
            CanDrop: false,
            EquipTime: 1.3,
            UnequipTime: 0.7,
            UnequipTimeToItems: 0.25,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Equalizer",
            Classifications: s_classifications,
            InventoryItemTypeTags: s_inventoryTags,
            DropTags: ["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Weapon.Firearm.EnergyAmmo", "Item.Drop.Rarity.05Legendary"],
            StaticLootAvoidGroups: s_avoidGroups,
            DisplayTags: ["UI.Crosshair.Firearm.SMG"],
            Tags: [BaseReleaseTag],
            QuestTags: [AllWeaponsQuestTag, "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Equalizer"],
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

    /// <summary>Jupiter railgun — <c>Special_Railgun_01</c>.</summary>
    public static ExtractedFinalFirearmDefinition SpecialRailgun01 { get; } =
        new ExtractedFinalFirearmDefinition(
            Name: "Special_Railgun_01",
            DataAssetPackage: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/DA_Item_Special_Railgun_01",
            ItemClass: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/BP_Item_Special_Railgun_01.BP_Item_Special_Railgun_01_C",
            ItemActorClass: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/BP_WeaponActor_Special_Railgun_01.BP_WeaponActor_Special_Railgun_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/SM_Special_Railgun_01_A.SM_Special_Railgun_01_A",
            WeaponVisualsOverride: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/DA_WeaponVisuals_Special_Railgun_01.DA_WeaponVisuals_Special_Railgun_01",
            WeaponQualityVisual: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/DA_QualityVisual_Special_Railgun_01.DA_QualityVisual_Special_Railgun_01",
            Weight: 9,
            ItemCategory: 1,
            Purpose: 8,
            DevelopmentAvailability: 2,
            EnablesZoom: true,
            EnablesPrediction: true,
            CanDrop: false,
            EquipTime: 1.05,
            UnequipTime: 0.75,
            UnequipTimeToItems: 0.25,
            DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Jupiter",
            Classifications: s_classifications,
            InventoryItemTypeTags: s_inventoryTags,
            DropTags: ["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Weapon.Firearm.HeavyAmmo", "Item.Drop.Rarity.05Legendary"],
            StaticLootAvoidGroups: s_avoidGroups,
            DisplayTags: ["UI.Crosshair.Firearm.SMG"],
            Tags: [BaseReleaseTag],
            QuestTags: [AllWeaponsQuestTag, "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Jupiter"],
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

    /// <summary>All five verified final base firearm definitions from <c>next-batch-firearms-4.json</c>.</summary>
    public static ImmutableArray<ExtractedFinalFirearmDefinition> All { get; } =
    [
        ShotgunPumpAction01,
        ShotgunSemiAuto01,
        SniperRifleBoltActionMedium01,
        SpecialBeamRifle01,
        SpecialRailgun01,
    ];
}
