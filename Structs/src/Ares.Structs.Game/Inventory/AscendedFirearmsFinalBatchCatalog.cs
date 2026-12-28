using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted catalog entry for an Ascended/upgraded firearm item (<c>DA_Item_Special_*</c>) in the final batch (7).
/// Absent or unresolved fields remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="AssetKey">Variant identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset.</param>
/// <param name="ItemClass">Full class path of <c>ItemClass</c>.</param>
/// <param name="ItemActorClass">Full class path of <c>ItemActorClass</c>.</param>
/// <param name="DefaultPickupMesh">Full path of <c>DefaultPickupMesh</c>.</param>
/// <param name="WeaponVisualsOverride">Full path of <c>WeaponVisualsOverride</c>.</param>
/// <param name="WeaponQualityVisual">Full path of <c>WeaponQualityVisual</c>.</param>
/// <param name="DialogueObjectTag">Dialogue object tag (<c>DialogueObjectTag.TagName</c>).</param>
/// <param name="IsUpgradedVariation">Serialized <c>bIsUpgradedVariation</c> flag.</param>
/// <param name="EnablesZoom">Serialized <c>bEnablesZoom</c> flag.</param>
/// <param name="EnablesPrediction">Serialized <c>bEnablesPrediction</c> flag.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>).</param>
/// <param name="Weight">Item weight.</param>
/// <param name="MaxStackCount">Maximum stack count, or <see langword="null"/> when omitted.</param>
/// <param name="Rarity">Item rarity, or <see langword="null"/> when omitted.</param>
/// <param name="EquipTimeSeconds">Equip time in seconds.</param>
/// <param name="UnequipTimeSeconds">Unequip time in seconds.</param>
/// <param name="UnequipTimeToItemsSeconds">Unequip time to items in seconds.</param>
/// <param name="Classifications">Classification tags.</param>
/// <param name="DisplayTags">Display tags.</param>
/// <param name="Tags">Gameplay tags from <c>DA_Item_*</c>.</param>
/// <param name="QuestTags">Quest tags.</param>
/// <param name="DropTags">Drop tags, or <see langword="null"/> when omitted.</param>
/// <param name="InventoryItemTypeTags">Inventory item type tags.</param>
public sealed record AscendedFirearmsFinalBatchEntry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string ItemActorClass,
    string DefaultPickupMesh,
    string WeaponVisualsOverride,
    string WeaponQualityVisual,
    string DialogueObjectTag,
    bool IsUpgradedVariation,
    bool EnablesZoom,
    bool EnablesPrediction,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    bool CanDrop,
    double Weight,
    int? MaxStackCount,
    string? Rarity,
    double EquipTimeSeconds,
    double UnequipTimeSeconds,
    double UnequipTimeToItemsSeconds,
    ImmutableArray<string> Classifications,
    ImmutableArray<string> DisplayTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> QuestTags,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string> InventoryItemTypeTags);

/// <summary>
/// Verified catalog definitions for the final 11 extracted Ascended/upgraded firearm items (batch 7, completing
/// 101/101 firearms) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public static class AscendedFirearmsFinalBatchCatalog
{
    private const string EqualizerActor = "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/BP_WeaponActor_Special_BeamRifle_01.BP_WeaponActor_Special_BeamRifle_01_C";
    private const string EqualizerMesh = "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/SM_Special_BeamRifle_01_A.SM_Special_BeamRifle_01_A";
    private const string EqualizerVisuals = "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Default/DA_WeaponVisuals_Special_BeamRifle_01_Ascended_Default_A.DA_WeaponVisuals_Special_BeamRifle_01_Ascended_Default_A";
    private const string EqualizerQualityVisual = "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/DA_QualityVisual_Special_BeamRifle_01.DA_QualityVisual_Special_BeamRifle_01";

    private const string JupiterActor = "/Game/Pioneer/Items/Firearms/Special_Railgun_01/BP_WeaponActor_Special_Railgun_01.BP_WeaponActor_Special_Railgun_01_C";
    private const string JupiterMesh = "/Game/Pioneer/Items/Firearms/Special_Railgun_01/SM_Special_Railgun_01_A.SM_Special_Railgun_01_A";
    private const string JupiterVisualsDefault = "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Default/DA_WeaponVisuals_Special_SniperRifle_Railgun_01_Ascended_Default_A.DA_WeaponVisuals_Special_SniperRifle_Railgun_01_Ascended_Default_A";
    private const string JupiterVisualsScoped = "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Scoped/DA_WeaponVisuals_Special_SniperRifle_Railgun_01_Ascended_Scoped_A.DA_WeaponVisuals_Special_SniperRifle_Railgun_01_Ascended_Scoped_A";
    private const string JupiterQualityVisual = "/Game/Pioneer/Items/Firearms/Special_Railgun_01/DA_QualityVisual_Special_Railgun_01.DA_QualityVisual_Special_Railgun_01";

    /// <summary>Equalizer BiggerMag (<c>DA_Item_Special_BeamRifle_01_BiggerMag</c>).</summary>
    public static AscendedFirearmsFinalBatchEntry EqualizerBiggerMag { get; } = new(
        AssetKey: "Special_BeamRifle_01_BiggerMag",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_Item_Special_BeamRifle_01_BiggerMag",
        ItemClass: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/BP_Item_Special_BeamRifle_01_BiggerMag.BP_Item_Special_BeamRifle_01_BiggerMag_C",
        ItemActorClass: EqualizerActor,
        DefaultPickupMesh: EqualizerMesh,
        WeaponVisualsOverride: EqualizerVisuals,
        WeaponQualityVisual: EqualizerQualityVisual,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Equalizer",
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: 14.0,
        MaxStackCount: null,
        Rarity: null,
        EquipTimeSeconds: 1.3,
        UnequipTimeSeconds: 0.7,
        UnequipTimeToItemsSeconds: 0.25,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.SMG"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Equalizer"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Equalizer RampingDamage (<c>DA_Item_Special_BeamRifle_01_RampingDamage</c>).</summary>
    public static AscendedFirearmsFinalBatchEntry EqualizerRampingDamage { get; } = new(
        AssetKey: "Special_BeamRifle_01_RampingDamage",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_Item_Special_BeamRifle_01_RampingDamage",
        ItemClass: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/BP_Item_Special_BeamRifle_01_RampingDamage.BP_Item_Special_BeamRifle_01_RampingDamage_C",
        ItemActorClass: EqualizerActor,
        DefaultPickupMesh: EqualizerMesh,
        WeaponVisualsOverride: EqualizerVisuals,
        WeaponQualityVisual: EqualizerQualityVisual,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Equalizer",
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: 14.0,
        MaxStackCount: null,
        Rarity: null,
        EquipTimeSeconds: 1.3,
        UnequipTimeSeconds: 0.7,
        UnequipTimeToItemsSeconds: 0.25,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.SMG"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Equalizer"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Equalizer RampingDamage BiggerMag (<c>DA_Item_Special_BeamRifle_01_RampingDamage_BiggerMag</c>).</summary>
    public static AscendedFirearmsFinalBatchEntry EqualizerRampingDamageBiggerMag { get; } = new(
        AssetKey: "Special_BeamRifle_01_RampingDamage_BiggerMag",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_Item_Special_BeamRifle_01_RampingDamage_BiggerMag",
        ItemClass: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/BP_Item_Special_BeamRifle_01_RampingDamage_BiggerMag.BP_Item_Special_BeamRifle_01_RampingDamage_BiggerMag_C",
        ItemActorClass: EqualizerActor,
        DefaultPickupMesh: EqualizerMesh,
        WeaponVisualsOverride: EqualizerVisuals,
        WeaponQualityVisual: EqualizerQualityVisual,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Equalizer",
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: 14.0,
        MaxStackCount: null,
        Rarity: null,
        EquipTimeSeconds: 1.3,
        UnequipTimeSeconds: 0.7,
        UnequipTimeToItemsSeconds: 0.25,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.SMG"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Equalizer"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Jupiter Ascended (<c>DA_Item_Special_Railgun_01_Ascended</c>).</summary>
    public static AscendedFirearmsFinalBatchEntry JupiterAscended { get; } = new(
        AssetKey: "Special_Railgun_01_Ascended",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/DA_Item_Special_Railgun_01_Ascended",
        ItemClass: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/BP_Item_Special_Railgun_01_Ascended.BP_Item_Special_Railgun_01_Ascended_C",
        ItemActorClass: JupiterActor,
        DefaultPickupMesh: JupiterMesh,
        WeaponVisualsOverride: JupiterVisualsDefault,
        WeaponQualityVisual: JupiterQualityVisual,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Jupiter",
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: 9.0,
        MaxStackCount: null,
        Rarity: null,
        EquipTimeSeconds: 1.05,
        UnequipTimeSeconds: 0.75,
        UnequipTimeToItemsSeconds: 0.25,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.SMG"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Jupiter"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Jupiter BiggerMag (<c>DA_Item_Special_Railgun_01_BiggerMag</c>).</summary>
    public static AscendedFirearmsFinalBatchEntry JupiterBiggerMag { get; } = new(
        AssetKey: "Special_Railgun_01_BiggerMag",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/DA_Item_Special_Railgun_01_BiggerMag",
        ItemClass: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/BP_Item_Special_Railgun_01_BiggerMag.BP_Item_Special_Railgun_01_BiggerMag_C",
        ItemActorClass: JupiterActor,
        DefaultPickupMesh: JupiterMesh,
        WeaponVisualsOverride: JupiterVisualsDefault,
        WeaponQualityVisual: JupiterQualityVisual,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Jupiter",
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: 9.0,
        MaxStackCount: null,
        Rarity: null,
        EquipTimeSeconds: 1.05,
        UnequipTimeSeconds: 0.75,
        UnequipTimeToItemsSeconds: 0.25,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.SMG"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Jupiter"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Jupiter BiggerMag Scoped (<c>DA_Item_Special_Railgun_01_BiggerMag_Scoped</c>).</summary>
    public static AscendedFirearmsFinalBatchEntry JupiterBiggerMagScoped { get; } = new(
        AssetKey: "Special_Railgun_01_BiggerMag_Scoped",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/DA_Item_Special_Railgun_01_BiggerMag_Scoped",
        ItemClass: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/BP_Item_Special_Railgun_01_BiggerMag_Scoped.BP_Item_Special_Railgun_01_BiggerMag_Scoped_C",
        ItemActorClass: JupiterActor,
        DefaultPickupMesh: JupiterMesh,
        WeaponVisualsOverride: JupiterVisualsScoped,
        WeaponQualityVisual: JupiterQualityVisual,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Jupiter",
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: 9.0,
        MaxStackCount: null,
        Rarity: null,
        EquipTimeSeconds: 1.05,
        UnequipTimeSeconds: 0.75,
        UnequipTimeToItemsSeconds: 0.25,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Scope.Sniper.Jupiter"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Jupiter"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Jupiter BiggerMag Scoped StraightBolt (<c>DA_Item_Special_Railgun_01_BiggerMag_Scoped_StraightBolt</c>).</summary>
    public static AscendedFirearmsFinalBatchEntry JupiterBiggerMagScopedStraightBolt { get; } = new(
        AssetKey: "Special_Railgun_01_BiggerMag_Scoped_StraightBolt",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/DA_Item_Special_Railgun_01_BiggerMag_Scoped_StraightBolt",
        ItemClass: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/BP_Item_Special_Railgun_01_BiggerMag_Scoped_StraightBolt.BP_Item_Special_Railgun_01_BiggerMag_Scoped_StraightBolt_C",
        ItemActorClass: JupiterActor,
        DefaultPickupMesh: JupiterMesh,
        WeaponVisualsOverride: JupiterVisualsScoped,
        WeaponQualityVisual: JupiterQualityVisual,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Jupiter",
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: 9.0,
        MaxStackCount: null,
        Rarity: null,
        EquipTimeSeconds: 1.05,
        UnequipTimeSeconds: 0.75,
        UnequipTimeToItemsSeconds: 0.25,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Scope.Sniper.Jupiter"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Jupiter"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Jupiter BiggerMag StraightBolt (<c>DA_Item_Special_Railgun_01_BiggerMag_StraightBolt</c>).</summary>
    public static AscendedFirearmsFinalBatchEntry JupiterBiggerMagStraightBolt { get; } = new(
        AssetKey: "Special_Railgun_01_BiggerMag_StraightBolt",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/DA_Item_Special_Railgun_01_BiggerMag_StraightBolt",
        ItemClass: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/BP_Item_Special_Railgun_01_BiggerMag_StraightBolt.BP_Item_Special_Railgun_01_BiggerMag_StraightBolt_C",
        ItemActorClass: JupiterActor,
        DefaultPickupMesh: JupiterMesh,
        WeaponVisualsOverride: JupiterVisualsDefault,
        WeaponQualityVisual: JupiterQualityVisual,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Jupiter",
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: 9.0,
        MaxStackCount: null,
        Rarity: null,
        EquipTimeSeconds: 1.05,
        UnequipTimeSeconds: 0.75,
        UnequipTimeToItemsSeconds: 0.25,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.SMG"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Jupiter"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Jupiter Scoped (<c>DA_Item_Special_Railgun_01_Scoped</c>).</summary>
    public static AscendedFirearmsFinalBatchEntry JupiterScoped { get; } = new(
        AssetKey: "Special_Railgun_01_Scoped",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/DA_Item_Special_Railgun_01_Scoped",
        ItemClass: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/BP_Item_Special_Railgun_01_Scoped.BP_Item_Special_Railgun_01_Scoped_C",
        ItemActorClass: JupiterActor,
        DefaultPickupMesh: JupiterMesh,
        WeaponVisualsOverride: JupiterVisualsScoped,
        WeaponQualityVisual: JupiterQualityVisual,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Jupiter",
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: 9.0,
        MaxStackCount: null,
        Rarity: null,
        EquipTimeSeconds: 1.05,
        UnequipTimeSeconds: 0.75,
        UnequipTimeToItemsSeconds: 0.25,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Scope.Sniper.Jupiter"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Jupiter"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Jupiter Scoped StraightBolt (<c>DA_Item_Special_Railgun_01_Scoped_StraightBolt</c>).</summary>
    public static AscendedFirearmsFinalBatchEntry JupiterScopedStraightBolt { get; } = new(
        AssetKey: "Special_Railgun_01_Scoped_StraightBolt",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/DA_Item_Special_Railgun_01_Scoped_StraightBolt",
        ItemClass: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/BP_Item_Special_Railgun_01_Scoped_StraightBolt.BP_Item_Special_Railgun_01_Scoped_StraightBolt_C",
        ItemActorClass: JupiterActor,
        DefaultPickupMesh: JupiterMesh,
        WeaponVisualsOverride: JupiterVisualsScoped,
        WeaponQualityVisual: JupiterQualityVisual,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Jupiter",
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: 9.0,
        MaxStackCount: null,
        Rarity: null,
        EquipTimeSeconds: 1.05,
        UnequipTimeSeconds: 0.75,
        UnequipTimeToItemsSeconds: 0.25,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Scope.Sniper.Jupiter"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Jupiter"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Jupiter StraightBolt (<c>DA_Item_Special_Railgun_01_StraightBolt</c>).</summary>
    public static AscendedFirearmsFinalBatchEntry JupiterStraightBolt { get; } = new(
        AssetKey: "Special_Railgun_01_StraightBolt",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/DA_Item_Special_Railgun_01_StraightBolt",
        ItemClass: "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/BP_Item_Special_Railgun_01_StraightBolt.BP_Item_Special_Railgun_01_StraightBolt_C",
        ItemActorClass: JupiterActor,
        DefaultPickupMesh: JupiterMesh,
        WeaponVisualsOverride: JupiterVisualsDefault,
        WeaponQualityVisual: JupiterQualityVisual,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Jupiter",
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: 9.0,
        MaxStackCount: null,
        Rarity: null,
        EquipTimeSeconds: 1.05,
        UnequipTimeSeconds: 0.75,
        UnequipTimeToItemsSeconds: 0.25,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.SMG"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Jupiter"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>All eleven extracted Ascended/upgraded firearm definitions in the final batch (7).</summary>
    public static ImmutableArray<AscendedFirearmsFinalBatchEntry> All { get; } =
    [
        EqualizerBiggerMag,
        EqualizerRampingDamage,
        EqualizerRampingDamageBiggerMag,
        JupiterAscended,
        JupiterBiggerMag,
        JupiterBiggerMagScoped,
        JupiterBiggerMagScopedStraightBolt,
        JupiterBiggerMagStraightBolt,
        JupiterScoped,
        JupiterScopedStraightBolt,
        JupiterStraightBolt,
    ];
}
