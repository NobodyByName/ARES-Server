using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted catalog entry for a launcher Ascended/permutation item (<c>DA_Item_Launcher_*</c>) in the final batch.
/// Absent or unresolved fields remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="AssetKey">Variant identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset.</param>
/// <param name="ItemClass">Full class path of <c>ItemClass</c>.</param>
/// <param name="ItemActorClass">Full class path of <c>ItemActorClass</c>.</param>
/// <param name="DefaultPickupMesh">Full path of <c>DefaultPickupMesh</c>.</param>
/// <param name="WeaponVisualsOverride">Full path of <c>WeaponVisualsOverride</c>.</param>
/// <param name="DialogueObjectTag">Dialogue object tag (<c>DialogueObjectTag.TagName</c>).</param>
/// <param name="BaseQualityLevel">Serialized <c>BaseQualityLevel</c> value.</param>
/// <param name="IsUpgradedVariation">Serialized <c>bIsUpgradedVariation</c> flag.</param>
/// <param name="EnablesZoom">Serialized <c>bEnablesZoom</c> flag.</param>
/// <param name="EnablesPrediction">Serialized <c>bEnablesPrediction</c> flag.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="Weight">Item weight.</param>
/// <param name="MaxStackCount">Maximum stack count, or <see langword="null"/> when omitted.</param>
/// <param name="EquipTimeSeconds">Equip time in seconds.</param>
/// <param name="UnequipTimeSeconds">Unequip time in seconds.</param>
/// <param name="UnequipTimeToItemsSeconds">Unequip time to items in seconds.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>), or <see langword="null"/> when omitted.</param>
/// <param name="Classifications">Classification tags.</param>
/// <param name="DisplayTags">Display tags.</param>
/// <param name="Tags">Gameplay tags from <c>DA_Item_Launcher_*</c>.</param>
/// <param name="QuestTags">Quest tags.</param>
/// <param name="DropTags">Drop tags, or <see langword="null"/> when omitted.</param>
/// <param name="InventoryItemTypeTags">Inventory item type tags.</param>
public sealed record LaunchersFinalBatchEntry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string ItemActorClass,
    string DefaultPickupMesh,
    string WeaponVisualsOverride,
    string DialogueObjectTag,
    int BaseQualityLevel,
    bool IsUpgradedVariation,
    bool EnablesZoom,
    bool EnablesPrediction,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    double Weight,
    int? MaxStackCount,
    double EquipTimeSeconds,
    double UnequipTimeSeconds,
    double UnequipTimeToItemsSeconds,
    bool? CanDrop,
    ImmutableArray<string> Classifications,
    ImmutableArray<string> DisplayTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> QuestTags,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string> InventoryItemTypeTags);

/// <summary>
/// Verified catalog definitions for the final 11 extracted launcher Ascended/permutation items (completing 15/15)
/// from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public static class LaunchersFinalBatchCatalog
{
    private const string MediumActor = "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/BP_WeaponActor_Launcher_AntiArc_Medium_01.BP_WeaponActor_Launcher_AntiArc_Medium_01_C";
    private const string MediumMesh = "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/SM_Launcher_AntiArc_Medium_01_A.SM_Launcher_AntiArc_Medium_01_A";
    private const string MediumVisualsDefault = "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Default/DA_WeaponVisuals_Launcher_AntiArc_Medium_01_Ascended_Default_A.DA_WeaponVisuals_Launcher_AntiArc_Medium_01_Ascended_Default_A";
    private const string MediumVisualsMagReload = "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/MagReload/DA_WeaponVisuals_Launcher_AntiArc_Medium_01_MagReload_A.DA_WeaponVisuals_Launcher_AntiArc_Medium_01_MagReload_A";

    private const string SingleShotActor = "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/BP_WeaponActor_Launcher_AntiArc_SingleShot_01.BP_WeaponActor_Launcher_AntiArc_SingleShot_01_C";
    private const string SingleShotMesh = "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/SM_Launcher_AntiArc_SingleShot_01_A.SM_Launcher_AntiArc_SingleShot_01_A";
    private const string SingleShotVisualsDefault = "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Default/DA_WeaponVisuals_Launcher_AntiArc_SingleShot_01_Ascended_Default_A_02.DA_WeaponVisuals_Launcher_AntiArc_SingleShot_01_Ascended_Default_A_02";

    /// <summary>Hullcracker Incendiary Rounds (<c>DA_Item_Launcher_AntiArc_Medium_01_IncendiaryRounds</c>).</summary>
    public static LaunchersFinalBatchEntry MediumIncendiaryRounds { get; } = new(
        AssetKey: "Launcher_AntiArc_Medium_01_IncendiaryRounds",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Permutations/DA_Item_Launcher_AntiArc_Medium_01_IncendiaryRounds",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Permutations/BP_Item_Launcher_AntiArc_Medium_01_IncendiaryRounds.BP_Item_Launcher_AntiArc_Medium_01_IncendiaryRounds_C",
        ItemActorClass: MediumActor,
        DefaultPickupMesh: MediumMesh,
        WeaponVisualsOverride: MediumVisualsDefault,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Hullcracker",
        BaseQualityLevel: 3,
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        Weight: 7.0,
        MaxStackCount: null,
        EquipTimeSeconds: 1.05,
        UnequipTimeSeconds: 0.45,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: false,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.LauncherAntiArcMedium01"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LauncherAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Hullcracker"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Hullcracker Incendiary Rounds Mag Reload (<c>DA_Item_Launcher_AntiArc_Medium_01_IncendiaryRounds_MagReload</c>).</summary>
    public static LaunchersFinalBatchEntry MediumIncendiaryRoundsMagReload { get; } = new(
        AssetKey: "Launcher_AntiArc_Medium_01_IncendiaryRounds_MagReload",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Permutations/DA_Item_Launcher_AntiArc_Medium_01_IncendiaryRounds_MagReload",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Permutations/BP_Item_Launcher_AntiArc_Medium_01_IncendiaryRounds_MagReload.BP_Item_Launcher_AntiArc_Medium_01_IncendiaryRounds_MagReload_C",
        ItemActorClass: MediumActor,
        DefaultPickupMesh: MediumMesh,
        WeaponVisualsOverride: MediumVisualsMagReload,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Hullcracker",
        BaseQualityLevel: 3,
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        Weight: 7.0,
        MaxStackCount: null,
        EquipTimeSeconds: 1.05,
        UnequipTimeSeconds: 0.45,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: false,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.LauncherAntiArcMedium01"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LauncherAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Hullcracker"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Hullcracker Mag Reload (<c>DA_Item_Launcher_AntiArc_Medium_01_MagReload</c>).</summary>
    public static LaunchersFinalBatchEntry MediumMagReload { get; } = new(
        AssetKey: "Launcher_AntiArc_Medium_01_MagReload",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Permutations/DA_Item_Launcher_AntiArc_Medium_01_MagReload",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Permutations/BP_Item_Launcher_AntiArc_Medium_01_MagReload.BP_Item_Launcher_AntiArc_Medium_01_MagReload_C",
        ItemActorClass: MediumActor,
        DefaultPickupMesh: MediumMesh,
        WeaponVisualsOverride: MediumVisualsMagReload,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Hullcracker",
        BaseQualityLevel: 3,
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        Weight: 7.0,
        MaxStackCount: null,
        EquipTimeSeconds: 1.05,
        UnequipTimeSeconds: 0.45,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: false,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.LauncherAntiArcMedium01"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LauncherAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Hullcracker"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Rascal Ascended (<c>DA_Item_Launcher_AntiArc_SingleShot_01_Ascended</c>).</summary>
    public static LaunchersFinalBatchEntry SingleShotAscended { get; } = new(
        AssetKey: "Launcher_AntiArc_SingleShot_01_Ascended",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/DA_Item_Launcher_AntiArc_SingleShot_01_Ascended",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/BP_Item_Launcher_AntiArc_SingleShot_01_Ascended.BP_Item_Launcher_AntiArc_SingleShot_01_Ascended_C",
        ItemActorClass: SingleShotActor,
        DefaultPickupMesh: SingleShotMesh,
        WeaponVisualsOverride: SingleShotVisualsDefault,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rascal",
        BaseQualityLevel: 3,
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        Weight: 4.0,
        MaxStackCount: null,
        EquipTimeSeconds: 0.65,
        UnequipTimeSeconds: 0.4,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LauncherAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Rascal"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Rascal High Velocity (<c>DA_Item_Launcher_AntiArc_SingleShot_01_HighVelocity</c>).</summary>
    public static LaunchersFinalBatchEntry SingleShotHighVelocity { get; } = new(
        AssetKey: "Launcher_AntiArc_SingleShot_01_HighVelocity",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Item_Launcher_AntiArc_SingleShot_01_HighVelocity",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/BP_Item_Launcher_AntiArc_SingleShot_01_HighVelocity.BP_Item_Launcher_AntiArc_SingleShot_01_HighVelocity_C",
        ItemActorClass: SingleShotActor,
        DefaultPickupMesh: SingleShotMesh,
        WeaponVisualsOverride: SingleShotVisualsDefault,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rascal",
        BaseQualityLevel: 3,
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        Weight: 4.0,
        MaxStackCount: null,
        EquipTimeSeconds: 0.65,
        UnequipTimeSeconds: 0.4,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LauncherAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Rascal"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Rascal High Velocity Incendiary Rounds (<c>DA_Item_Launcher_AntiArc_SingleShot_01_HighVelocity_IncendiaryRounds</c>).</summary>
    public static LaunchersFinalBatchEntry SingleShotHighVelocityIncendiaryRounds { get; } = new(
        AssetKey: "Launcher_AntiArc_SingleShot_01_HighVelocity_IncendiaryRounds",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Item_Launcher_AntiArc_SingleShot_01_HighVelocity_IncendiaryRounds",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/BP_Item_Launcher_AntiArc_SingleShot_01_HighVelocity_IncendiaryRounds.BP_Item_Launcher_AntiArc_SingleShot_01_HighVelocity_IncendiaryRounds_C",
        ItemActorClass: SingleShotActor,
        DefaultPickupMesh: SingleShotMesh,
        WeaponVisualsOverride: SingleShotVisualsDefault,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rascal",
        BaseQualityLevel: 3,
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        Weight: 4.0,
        MaxStackCount: null,
        EquipTimeSeconds: 0.65,
        UnequipTimeSeconds: 0.4,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LauncherAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Rascal"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Rascal High Velocity Sprint Shooting (<c>DA_Item_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting</c>).</summary>
    public static LaunchersFinalBatchEntry SingleShotHighVelocitySprintShooting { get; } = new(
        AssetKey: "Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Item_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/BP_Item_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting.BP_Item_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting_C",
        ItemActorClass: SingleShotActor,
        DefaultPickupMesh: SingleShotMesh,
        WeaponVisualsOverride: SingleShotVisualsDefault,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rascal",
        BaseQualityLevel: 3,
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        Weight: 4.0,
        MaxStackCount: null,
        EquipTimeSeconds: 0.65,
        UnequipTimeSeconds: 0.4,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LauncherAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Rascal"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Rascal High Velocity Sprint Shooting Incendiary Rounds (<c>DA_Item_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting_IncendiaryRounds</c>).</summary>
    public static LaunchersFinalBatchEntry SingleShotHighVelocitySprintShootingIncendiaryRounds { get; } = new(
        AssetKey: "Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting_IncendiaryRounds",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Item_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting_IncendiaryRounds",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/BP_Item_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting_IncendiaryRounds.BP_Item_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting_IncendiaryRounds_C",
        ItemActorClass: SingleShotActor,
        DefaultPickupMesh: SingleShotMesh,
        WeaponVisualsOverride: SingleShotVisualsDefault,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rascal",
        BaseQualityLevel: 3,
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        Weight: 4.0,
        MaxStackCount: null,
        EquipTimeSeconds: 0.65,
        UnequipTimeSeconds: 0.4,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LauncherAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Rascal"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Rascal Incendiary Rounds (<c>DA_Item_Launcher_AntiArc_SingleShot_01_IncendiaryRounds</c>).</summary>
    public static LaunchersFinalBatchEntry SingleShotIncendiaryRounds { get; } = new(
        AssetKey: "Launcher_AntiArc_SingleShot_01_IncendiaryRounds",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Item_Launcher_AntiArc_SingleShot_01_IncendiaryRounds",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/BP_Item_Launcher_AntiArc_SingleShot_01_IncendiaryRounds.BP_Item_Launcher_AntiArc_SingleShot_01_IncendiaryRounds_C",
        ItemActorClass: SingleShotActor,
        DefaultPickupMesh: SingleShotMesh,
        WeaponVisualsOverride: SingleShotVisualsDefault,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rascal",
        BaseQualityLevel: 3,
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        Weight: 4.0,
        MaxStackCount: null,
        EquipTimeSeconds: 0.65,
        UnequipTimeSeconds: 0.4,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LauncherAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Rascal"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Rascal Sprint Shooting (<c>DA_Item_Launcher_AntiArc_SingleShot_01_SprintShooting</c>).</summary>
    public static LaunchersFinalBatchEntry SingleShotSprintShooting { get; } = new(
        AssetKey: "Launcher_AntiArc_SingleShot_01_SprintShooting",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Item_Launcher_AntiArc_SingleShot_01_SprintShooting",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/BP_Item_Launcher_AntiArc_SingleShot_01_SprintShooting.BP_Item_Launcher_AntiArc_SingleShot_01_SprintShooting_C",
        ItemActorClass: SingleShotActor,
        DefaultPickupMesh: SingleShotMesh,
        WeaponVisualsOverride: SingleShotVisualsDefault,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rascal",
        BaseQualityLevel: 3,
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        Weight: 4.0,
        MaxStackCount: null,
        EquipTimeSeconds: 0.65,
        UnequipTimeSeconds: 0.4,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LauncherAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Rascal"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>Rascal Sprint Shooting Incendiary Rounds (<c>DA_Item_Launcher_AntiArc_SingleShot_01_SprintShooting_IncendiaryRounds</c>).</summary>
    public static LaunchersFinalBatchEntry SingleShotSprintShootingIncendiaryRounds { get; } = new(
        AssetKey: "Launcher_AntiArc_SingleShot_01_SprintShooting_IncendiaryRounds",
        DataAssetPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Item_Launcher_AntiArc_SingleShot_01_SprintShooting_IncendiaryRounds",
        ItemClass: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/BP_Item_Launcher_AntiArc_SingleShot_01_SprintShooting_IncendiaryRounds.BP_Item_Launcher_AntiArc_SingleShot_01_SprintShooting_IncendiaryRounds_C",
        ItemActorClass: SingleShotActor,
        DefaultPickupMesh: SingleShotMesh,
        WeaponVisualsOverride: SingleShotVisualsDefault,
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rascal",
        BaseQualityLevel: 3,
        IsUpgradedVariation: true,
        EnablesZoom: true,
        EnablesPrediction: true,
        ItemCategory: 1,
        Purpose: 8,
        DevelopmentAvailability: 2,
        Weight: 4.0,
        MaxStackCount: null,
        EquipTimeSeconds: 0.65,
        UnequipTimeSeconds: 0.4,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        Classifications: ["Item.Classification.Rifle"],
        DisplayTags: ["UI.Crosshair.Firearm.Pistol"],
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LauncherAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Rascal"],
        DropTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"]);

    /// <summary>All eleven extracted launcher Ascended/permutation definitions in the final batch.</summary>
    public static ImmutableArray<LaunchersFinalBatchEntry> All { get; } =
    [
        MediumIncendiaryRounds,
        MediumIncendiaryRoundsMagReload,
        MediumMagReload,
        SingleShotAscended,
        SingleShotHighVelocity,
        SingleShotHighVelocityIncendiaryRounds,
        SingleShotHighVelocitySprintShooting,
        SingleShotHighVelocitySprintShootingIncendiaryRounds,
        SingleShotIncendiaryRounds,
        SingleShotSprintShooting,
        SingleShotSprintShootingIncendiaryRounds,
    ];
}
