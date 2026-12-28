using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted weapon, weapon mod, or shield <c>ItemDataAsset</c> and its paired
/// <c>PersistenceDataAsset</c>. Trailing fields not decoded because <c>ReadPrefix</c> returned <c>complete = false</c>
/// (and fields not serialized on the asset) remain explicitly <c>null</c> (or empty arrays).
/// </summary>
/// <param name="Package">Unreal package path of the <c>ItemDataAsset</c>.</param>
/// <param name="PersistenceIdentifier">Serialized <c>PersistenceDataAsset.Identifier.TagName</c>.</param>
/// <param name="AssetId">Serialized <c>PersistenceDataAsset.AssetId</c>.</param>
/// <param name="PersistenceDataAssetPath">Asset path of <c>PersistenceDataAsset</c>.</param>
/// <param name="ItemActorClass">Soft object path of <c>ItemActorClass</c>, or null when absent/undecoded.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="IsUpgradedVariation">Serialized <c>bIsUpgradedVariation</c>, or null when absent.</param>
/// <param name="BaseQualityLevel">Serialized <c>BaseQualityLevel</c>, or null when absent.</param>
/// <param name="EnablesZoom">Serialized <c>bEnablesZoom</c>, or null when absent.</param>
/// <param name="EnablesPrediction">Serialized <c>bEnablesPrediction</c>, or null when absent.</param>
/// <param name="EquipTimeSeconds">Serialized <c>EquipTime</c> in seconds, or null when absent.</param>
/// <param name="UnequipTimeSeconds">Serialized <c>UnequipTime</c> in seconds, or null when absent.</param>
/// <param name="UnequipTimeToItemsSeconds">Serialized <c>UnequipTimeToItems</c> in seconds, or null when absent.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="Classifications">Serialized <c>Classifications</c> gameplay tags.</param>
/// <param name="DisplayTags">Serialized <c>DisplayTags</c> gameplay tags.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags.</param>
/// <param name="StaticLootAvoidGroups">Serialized <c>StaticLootAvoidGroups</c> gameplay tags.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="QuestTags">Serialized <c>QuestTags</c> gameplay tags.</param>
/// <param name="PickupEffectsPath">Asset path of <c>PickupEffects</c>.</param>
/// <param name="DropEffectsPath">Asset path of <c>DropEffects</c>.</param>
/// <param name="ItemAnimationContainerPath">Asset path of <c>ItemAnimationContainer</c>, or null when absent.</param>
/// <param name="AnimationTag">Decoded <c>WeaponItemAnimationContainer.AnimationTag.TagName</c>, or null when undecoded/absent.</param>
/// <param name="HasFiringAction">Decoded <c>WeaponItemAnimationContainer.bHasFiringAction</c>, or null when undecoded/absent.</param>
/// <param name="FiringActionDelaySeconds">Decoded <c>WeaponItemAnimationContainer.FiringActionDelay</c> in seconds, or null when undecoded/absent.</param>
/// <param name="FiringAnimationAlpha">Decoded <c>WeaponItemAnimationContainer.FiringAnimationAlpha</c>, or null when undecoded/absent.</param>
/// <param name="SkinSlotPath">Asset path of <c>SkinSlot</c>, or null when absent.</param>
/// <param name="WeaponVisualsOverridePath">Soft object path of <c>WeaponVisualsOverride</c>, or null when absent.</param>
/// <param name="WeaponQualityVisualPath">Soft object path of <c>WeaponQualityVisual</c>, or null when absent.</param>
/// <param name="ItemDataReadComplete">False when <c>ItemDataAsset</c> had undecoded trailing properties.</param>
/// <param name="AnimationReadComplete">Whether <c>ItemAnimationContainer</c> decoded completely, or null when none is referenced.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded trailing fields; always null.</param>
public sealed record ExtractedWeaponOrModDefinition(
    string Package,
    string PersistenceIdentifier,
    int AssetId,
    string PersistenceDataAssetPath,
    string? ItemActorClass,
    string DefaultPickupMesh,
    double Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    bool? IsUpgradedVariation,
    int? BaseQualityLevel,
    bool? EnablesZoom,
    bool? EnablesPrediction,
    double? EquipTimeSeconds,
    double? UnequipTimeSeconds,
    double? UnequipTimeToItemsSeconds,
    string DialogueObjectTag,
    ImmutableArray<string> Classifications,
    ImmutableArray<string> DisplayTags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> StaticLootAvoidGroups,
    ImmutableArray<string> Tags,
    ImmutableArray<string> QuestTags,
    string PickupEffectsPath,
    string DropEffectsPath,
    string? ItemAnimationContainerPath,
    string? AnimationTag,
    bool? HasFiringAction,
    double? FiringActionDelaySeconds,
    double? FiringAnimationAlpha,
    string? SkinSlotPath,
    string? WeaponVisualsOverridePath,
    string? WeaponQualityVisualPath,
    bool ItemDataReadComplete,
    bool? AnimationReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified Tracker Rounds weapon permutations, Heavy Shield, Kinetic Converter, and Silencer I definitions extracted from
/// cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Undecoded trailing properties remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedWeaponsAndMods
{
    private const string DropItemEffect = "/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem";
    private const string AssaultRiflePickupEffect = "/Game/Pioneer/Effects/DataAssets/Items/DA_PickupWeapon_AssaultRifle.DA_PickupWeapon_AssaultRifle";
    private const string OspreyActorClass = "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/BP_WeaponActor_SniperRifle_BoltAction_Medium_01.BP_WeaponActor_SniperRifle_BoltAction_Medium_01_C";
    private const string OspreyPickupMesh = "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/SM_SniperRifle_BoltAction_Medium_01_A.SM_SniperRifle_BoltAction_Medium_01_A";
    private const string OspreySkinSlot = "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/DA_ItemSkinSlot_SniperRifleBoltActionMedium01.DA_ItemSkinSlot_SniperRifleBoltActionMedium01";
    private const string OspreyVisualsOverride = "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Ascended/Default/DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01_Ascended_Default_A_01.DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01_Ascended_Default_A_01";
    private const string OspreyQualityVisual = "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/DA_QualityVisual_SniperRifle_BoltAction_Medium_01.DA_QualityVisual_SniperRifle_BoltAction_Medium_01";

    /// <summary>Amplified Hairpin (Tracker Rounds) — <c>DA_Item_Pistol_Silenced_01_TrackerRounds</c>.</summary>
    public static ExtractedWeaponOrModDefinition HairpinTrackerRounds { get; } = new(
        Package: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_Item_Pistol_Silenced_01_TrackerRounds",
        PersistenceIdentifier: "Online.Item.Weapon.Firearm.Pistol.Silenced_01.Ascended.TrackerRounds",
        AssetId: 2024651392,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_Persistence_Pistol_Silenced_01_TrackerRounds.DA_Persistence_Pistol_Silenced_01_TrackerRounds",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/BP_WeaponActor_Pistol_Silenced_01.BP_WeaponActor_Pistol_Silenced_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/SM_Pistol_Silenced_01_A.SM_Pistol_Silenced_01_A",
        Weight: 3.0,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        IsUpgradedVariation: true,
        BaseQualityLevel: 3,
        EnablesZoom: true,
        EnablesPrediction: true,
        EquipTimeSeconds: 0.55,
        UnequipTimeSeconds: 0.35,
        UnequipTimeToItemsSeconds: 0.25,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Hairpin",
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"],
        DropTags: [],
        StaticLootAvoidGroups: [],
        Tags:
        [
            "Mod.Visual.Mag.Pistol.Light",
            "Item.Flag.Upgraded",
            "Online.Release.2.0",
            "ItemSkin.ItemType.SkinnableItem",
            "ItemSkin.SkinnableItem.PistolSilenced01",
        ],
        QuestTags:
        [
            "Quest.Groups.Items.AllWeapons",
            "Quest.Groups.Items.LightAmmoWeapon",
            "Quest.Groups.Items.SpecificWeapon.Hairpin",
        ],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_PickupWeapon_Pistol.DA_PickupWeapon_Pistol",
        DropEffectsPath: DropItemEffect,
        ItemAnimationContainerPath: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_ItemAnimationContainer_Pistol_Silenced_01.DA_ItemAnimationContainer_Pistol_Silenced_01",
        AnimationTag: "Animation.Item.Weapon.Firearm.Pistol.Silenced",
        HasFiringAction: true,
        FiringActionDelaySeconds: 0.1,
        FiringAnimationAlpha: 1.0,
        SkinSlotPath: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_ItemSkinSlot_PistolSilenced01.DA_ItemSkinSlot_PistolSilenced01",
        WeaponVisualsOverridePath: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Default/DA_WeaponVisuals_Pistol_Silenced_01_Ascended_Default_A.DA_WeaponVisuals_Pistol_Silenced_01_Ascended_Default_A",
        WeaponQualityVisualPath: "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_QualityVisual_Pistol_Silenced_01.DA_QualityVisual_Pistol_Silenced_01",
        ItemDataReadComplete: false,
        AnimationReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Amplified Osprey (Tracker Rounds) — <c>DA_Item_SniperRifle_BoltAction_Medium_01_TrackerRounds</c>.</summary>
    public static ExtractedWeaponOrModDefinition OspreyTrackerRounds { get; } = new(
        Package: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Ascended/Permutations/DA_Item_SniperRifle_BoltAction_Medium_01_TrackerRounds",
        PersistenceIdentifier: "Online.Item.Weapon.Firearm.SniperRifle.BoltAction_Medium_01.Ascended.TrackerRounds",
        AssetId: 1482804312,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Ascended/Permutations/DA_Persistence_SniperRifle_BoltAction_Medium_01_TrackerRounds.DA_Persistence_SniperRifle_BoltAction_Medium_01_TrackerRounds",
        ItemActorClass: OspreyActorClass,
        DefaultPickupMesh: OspreyPickupMesh,
        Weight: 7.0,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        IsUpgradedVariation: true,
        BaseQualityLevel: 3,
        EnablesZoom: true,
        EnablesPrediction: true,
        EquipTimeSeconds: 1.1,
        UnequipTimeSeconds: 0.6,
        UnequipTimeToItemsSeconds: 0.25,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Osprey",
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Scope.Sniper"],
        DropTags: [],
        StaticLootAvoidGroups: [],
        Tags:
        [
            "Item.Flag.Upgraded",
            "Online.Release.2.0",
            "ItemSkin.ItemType.SkinnableItem",
            "ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01",
        ],
        QuestTags:
        [
            "Quest.Groups.Items.MediumAmmoWeapon",
            "Quest.Groups.Items.AllWeapons",
            "Quest.Groups.Items.SpecificWeapon.Osprey",
        ],
        PickupEffectsPath: AssaultRiflePickupEffect,
        DropEffectsPath: DropItemEffect,
        ItemAnimationContainerPath: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/DA_ItemAnimationContainer_SniperRifle_BoltAction_Medium_01.DA_ItemAnimationContainer_SniperRifle_BoltAction_Medium_01",
        AnimationTag: null,
        HasFiringAction: null,
        FiringActionDelaySeconds: null,
        FiringAnimationAlpha: null,
        SkinSlotPath: OspreySkinSlot,
        WeaponVisualsOverridePath: OspreyVisualsOverride,
        WeaponQualityVisualPath: OspreyQualityVisual,
        ItemDataReadComplete: false,
        AnimationReadComplete: false,
        TrailingUnverifiedPayload: null);

    /// <summary>Amplified Osprey (Tracker Rounds, Straight Bolt) — <c>DA_Item_SniperRifle_BoltAction_Medium_01_TrackerRounds_StraightBolt</c>.</summary>
    public static ExtractedWeaponOrModDefinition OspreyTrackerRoundsStraightBolt { get; } = new(
        Package: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Ascended/Permutations/DA_Item_SniperRifle_BoltAction_Medium_01_TrackerRounds_StraightBolt",
        PersistenceIdentifier: "Online.Item.Weapon.Firearm.SniperRifle.BoltAction_Medium_01.Ascended.TrackerRounds_StraightBolt",
        AssetId: -1127816138,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Ascended/Permutations/DA_Persistence_SniperRifle_BoltAction_Medium_01_TrackerRounds_StraightBolt.DA_Persistence_SniperRifle_BoltAction_Medium_01_TrackerRounds_StraightBolt",
        ItemActorClass: OspreyActorClass,
        DefaultPickupMesh: OspreyPickupMesh,
        Weight: 7.0,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        IsUpgradedVariation: true,
        BaseQualityLevel: 3,
        EnablesZoom: true,
        EnablesPrediction: true,
        EquipTimeSeconds: 1.1,
        UnequipTimeSeconds: 0.6,
        UnequipTimeToItemsSeconds: 0.25,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Osprey",
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Scope.Sniper"],
        DropTags: [],
        StaticLootAvoidGroups: [],
        Tags:
        [
            "Item.Flag.Upgraded",
            "Online.Release.2.0",
            "ItemSkin.ItemType.SkinnableItem",
            "ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01",
        ],
        QuestTags:
        [
            "Quest.Groups.Items.MediumAmmoWeapon",
            "Quest.Groups.Items.AllWeapons",
            "Quest.Groups.Items.SpecificWeapon.Osprey",
        ],
        PickupEffectsPath: AssaultRiflePickupEffect,
        DropEffectsPath: DropItemEffect,
        ItemAnimationContainerPath: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Ascended/Permutations/DA_ItemAnimationContainer_SniperRifle_BoltAction_Medium_01_StraightBolt.DA_ItemAnimationContainer_SniperRifle_BoltAction_Medium_01_StraightBolt",
        AnimationTag: null,
        HasFiringAction: null,
        FiringActionDelaySeconds: null,
        FiringAnimationAlpha: null,
        SkinSlotPath: OspreySkinSlot,
        WeaponVisualsOverridePath: OspreyVisualsOverride,
        WeaponQualityVisualPath: OspreyQualityVisual,
        ItemDataReadComplete: false,
        AnimationReadComplete: false,
        TrailingUnverifiedPayload: null);

    /// <summary>Heavy Shield — <c>DA_Item_Armor_HeavyBody</c>.</summary>
    public static ExtractedWeaponOrModDefinition HeavyShield { get; } = new(
        Package: "/Game/Pioneer/Items/Armor/HeavyBody/DA_Item_Armor_HeavyBody",
        PersistenceIdentifier: "Online.Item.Armor.HeavyBody",
        AssetId: 103801093,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/Armor/HeavyBody/DA_Persistence_Armor_HeavyBody.DA_Persistence_Armor_HeavyBody",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Armor/HeavyBody/SM_Armor_01_Default_Heavy_Pickup.SM_Armor_01_Default_Heavy_Pickup",
        Weight: 9.0,
        ItemCategory: 10,
        Purpose: 11,
        DevelopmentAvailability: 2,
        IsUpgradedVariation: null,
        BaseQualityLevel: null,
        EnablesZoom: null,
        EnablesPrediction: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        UnequipTimeToItemsSeconds: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.HeavyArmor",
        Classifications: [],
        DisplayTags: [],
        DropTags: ["Item.Drop.Type.Equipment.Armor", "Item.Drop.Tier.High"],
        StaticLootAvoidGroups: [],
        Tags: ["Online.Release.Base"],
        QuestTags: ["Quest.Groups.Items.AllArmor"],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_PickupArmour.DA_PickupArmour",
        DropEffectsPath: DropItemEffect,
        ItemAnimationContainerPath: null,
        AnimationTag: null,
        HasFiringAction: null,
        FiringActionDelaySeconds: null,
        FiringAnimationAlpha: null,
        SkinSlotPath: null,
        WeaponVisualsOverridePath: null,
        WeaponQualityVisualPath: null,
        ItemDataReadComplete: false,
        AnimationReadComplete: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Kinetic Converter stock mod — <c>DA_Item_WeaponMod_Stock_ActiveStabilizer_01</c>.</summary>
    public static ExtractedWeaponOrModDefinition KineticConverter { get; } = new(
        Package: "/Game/Pioneer/Items/WeaponMod/Stock_ActiveStabilizer_01/DA_Item_WeaponMod_Stock_ActiveStabilizer_01",
        PersistenceIdentifier: "Online.Item.WeaponMod.Stock_ActiveStabilizer_01",
        AssetId: 668021707,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/WeaponMod/Stock_ActiveStabilizer_01/DA_Persistence_WeaponMod_Stock_ActiveStabilizer_01.DA_Persistence_WeaponMod_Stock_ActiveStabilizer_01",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Stock_ActiveStabilizer_01/SM_Stock_ActiveStabilizer_01_A.SM_Stock_ActiveStabilizer_01_A",
        Weight: 0.75,
        ItemCategory: 8,
        Purpose: 1,
        DevelopmentAvailability: 2,
        IsUpgradedVariation: null,
        BaseQualityLevel: null,
        EnablesZoom: null,
        EnablesPrediction: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        UnequipTimeToItemsSeconds: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Mod.KineticConverter",
        Classifications: [],
        DisplayTags: [],
        DropTags: ["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Equipment", "Item.Drop.Type.Consumable"],
        Tags: ["Online.Release.Base"],
        QuestTags: [],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Stock.DA_Grab_Stock",
        DropEffectsPath: DropItemEffect,
        ItemAnimationContainerPath: null,
        AnimationTag: null,
        HasFiringAction: null,
        FiringActionDelaySeconds: null,
        FiringAnimationAlpha: null,
        SkinSlotPath: null,
        WeaponVisualsOverridePath: null,
        WeaponQualityVisualPath: null,
        ItemDataReadComplete: false,
        AnimationReadComplete: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Silencer I muzzle mod — <c>DA_Item_WeaponMod_Muzzle_Silencer_01</c>.</summary>
    public static ExtractedWeaponOrModDefinition SilencerI { get; } = new(
        Package: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_01/DA_Item_WeaponMod_Muzzle_Silencer_01",
        PersistenceIdentifier: "Online.Item.WeaponMod.Muzzle_Silencer_01",
        AssetId: -409081322,
        PersistenceDataAssetPath: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_01/DA_Persistence_WeaponMod_Muzzle_Silencer_01.DA_Persistence_WeaponMod_Muzzle_Silencer_01",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_01/SM_Muzzle_Silencer_01_A.SM_Muzzle_Silencer_01_A",
        Weight: 0.25,
        ItemCategory: 8,
        Purpose: 1,
        DevelopmentAvailability: 2,
        IsUpgradedVariation: null,
        BaseQualityLevel: null,
        EnablesZoom: null,
        EnablesPrediction: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        UnequipTimeToItemsSeconds: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Mod.SilencerI",
        Classifications: [],
        DisplayTags: [],
        DropTags: ["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Modification.Weapon"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Equipment", "Item.Drop.Type.Consumable"],
        Tags: ["Online.Release.Base"],
        QuestTags: [],
        PickupEffectsPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Silencer.DA_Grab_Silencer",
        DropEffectsPath: DropItemEffect,
        ItemAnimationContainerPath: null,
        AnimationTag: null,
        HasFiringAction: null,
        FiringActionDelaySeconds: null,
        FiringAnimationAlpha: null,
        SkinSlotPath: null,
        WeaponVisualsOverridePath: null,
        WeaponQualityVisualPath: null,
        ItemDataReadComplete: false,
        AnimationReadComplete: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All six extracted weapon, shield, and weapon mod definitions.</summary>
    public static ImmutableArray<ExtractedWeaponOrModDefinition> All { get; } =
    [
        HairpinTrackerRounds,
        OspreyTrackerRounds,
        OspreyTrackerRoundsStraightBolt,
        HeavyShield,
        KineticConverter,
        SilencerI,
    ];
}
