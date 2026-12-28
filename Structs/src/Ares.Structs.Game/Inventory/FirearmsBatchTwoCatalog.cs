namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Base UI stat readout decoded from a firearm Blueprint's <c>BaseVisualStats</c> struct.
/// </summary>
/// <param name="Damage">Displayed damage stat.</param>
/// <param name="FireRate">Displayed fire-rate stat.</param>
/// <param name="Range">Displayed range stat.</param>
/// <param name="Stability">Displayed stability stat.</param>
/// <param name="Agility">Displayed agility stat.</param>
/// <param name="Stealth">Displayed stealth stat.</param>
public sealed record FirearmVisualStats(
    double Damage,
    double FireRate,
    double Range,
    double Stability,
    double Agility,
    double Stealth);

/// <summary>
/// Extracted base firearm definition from <c>DA_Item_*</c> and <c>BP_Item_*</c> in <c>next-batch-firearms-2.json</c>.
/// Any property absent from the extracted CDO or data asset remains explicitly <see langword="null"/>.
/// </summary>
/// <param name="AssetKey">Folder/identifier key from the game archives.</param>
/// <param name="DisplayName">In-game weapon name from <c>DialogueObjectTag</c>.</param>
/// <param name="DataAssetPath">Package path of the item data asset (<c>DA_Item_*</c>).</param>
/// <param name="ItemClass">Full class path of the item blueprint (<c>BP_Item_*</c>).</param>
/// <param name="ItemActorClass">Full class path of the weapon actor blueprint (<c>BP_WeaponActor_*</c>).</param>
/// <param name="DefaultPickupMesh">Object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="DialogueObjectTag">Dialogue object tag.</param>
/// <param name="Weight">Item weight from <c>DA_Item_*</c>.</param>
/// <param name="EquipTimeSeconds">Equip time in seconds.</param>
/// <param name="UnequipTimeSeconds">Unequip time in seconds.</param>
/// <param name="UnequipTimeToItemsSeconds">Unequip-to-items time in seconds.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>), or <see langword="null"/> when omitted.</param>
/// <param name="DevelopmentAvailability">Raw <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="DropTags">Drop tags from <c>DropTags</c> (empty when absent from the data asset).</param>
/// <param name="StaticLootAvoidGroups">Static loot avoid groups (empty when absent).</param>
/// <param name="DisplayTags">Display tags from <c>DisplayTags</c>.</param>
/// <param name="Tags">Asset tags from <c>Tags</c>.</param>
/// <param name="QuestTags">Quest tags from <c>QuestTags</c>.</param>
/// <param name="BasePhysicalDamage">Base physical damage from <c>BP_Item_*</c>.</param>
/// <param name="BaseFirePower">Base fire power, or <see langword="null"/> when omitted.</param>
/// <param name="BaseClipSize">Base magazine/clip size.</param>
/// <param name="BaseFireRate">Base fire rate in rounds per minute.</param>
/// <param name="BaseReloadTimeSeconds">Base reload time in seconds, or <see langword="null"/> when omitted.</param>
/// <param name="CriticalDamageMultiplier">Critical damage multiplier, or <see langword="null"/> when omitted.</param>
/// <param name="BaseBurnRate">Base durability burn rate, or <see langword="null"/> when omitted.</param>
/// <param name="GamepadTriggerDepth">Gamepad trigger depth, or <see langword="null"/> when omitted.</param>
/// <param name="AiArmorDamageMultiplier">AI armor damage multiplier, or <see langword="null"/> when omitted.</param>
/// <param name="AiArmorPropagationMultiplier">AI armor propagation multiplier, or <see langword="null"/> when omitted.</param>
/// <param name="FiringMode">Raw <c>FiringMode</c> enum value, or <see langword="null"/> when omitted.</param>
/// <param name="BurstSize">Burst size, or <see langword="null"/> when omitted.</param>
/// <param name="LoopingReloads">Whether <c>bLoopingReloads</c> is set, or <see langword="null"/> when omitted.</param>
/// <param name="PartialReload">Whether <c>bPartialReload</c> is set, or <see langword="null"/> when omitted.</param>
/// <param name="BaseCameraZoomTimeSeconds">Base camera zoom time in seconds, or <see langword="null"/> when omitted.</param>
/// <param name="BaseCooldownTimeSeconds">Base cooldown time in seconds, or <see langword="null"/> when omitted.</param>
/// <param name="OneAmmoReloadsFullClip">Whether <c>bOneAmmoReloadsFullClip</c> is set, or <see langword="null"/> when omitted.</param>
/// <param name="WeaponType">Raw <c>WeaponType</c> enum value, or <see langword="null"/> when omitted.</param>
/// <param name="ModSlotCount">Number of <c>ModSlots</c> entries declared on the base Blueprint CDO.</param>
/// <param name="VisualStats">Decoded <c>BaseVisualStats</c> readout.</param>
public sealed record FirearmBatchTwoEntry(
    string AssetKey,
    string DisplayName,
    string DataAssetPath,
    string ItemClass,
    string ItemActorClass,
    string DefaultPickupMesh,
    string DialogueObjectTag,
    double Weight,
    double EquipTimeSeconds,
    double UnequipTimeSeconds,
    double UnequipTimeToItemsSeconds,
    bool? CanDrop,
    int DevelopmentAvailability,
    IReadOnlyList<string> DropTags,
    IReadOnlyList<string> StaticLootAvoidGroups,
    IReadOnlyList<string> DisplayTags,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> QuestTags,
    double BasePhysicalDamage,
    double? BaseFirePower,
    int BaseClipSize,
    double BaseFireRate,
    double? BaseReloadTimeSeconds,
    double? CriticalDamageMultiplier,
    double? BaseBurnRate,
    double? GamepadTriggerDepth,
    double? AiArmorDamageMultiplier,
    double? AiArmorPropagationMultiplier,
    int? FiringMode,
    int? BurstSize,
    bool? LoopingReloads,
    bool? PartialReload,
    double? BaseCameraZoomTimeSeconds,
    double? BaseCooldownTimeSeconds,
    bool? OneAmmoReloadsFullClip,
    int? WeaponType,
    int ModSlotCount,
    FirearmVisualStats VisualStats);

/// <summary>
/// Catalog of 8 extracted base firearm definitions from <c>next-batch-firearms-2.json</c>.
/// </summary>
public static class FirearmsBatchTwoCatalog
{
    /// <summary>Rattler (<c>AssaultRifle_LowTier_01</c>).</summary>
    public static FirearmBatchTwoEntry Rattler { get; } = new FirearmBatchTwoEntry(
        AssetKey: "AssaultRifle_LowTier_01",
        DisplayName: "Rattler",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_Item_AssaultRifle_LowTier_01",
        ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/BP_Item_AssaultRifle_LowTier_01.BP_Item_AssaultRifle_LowTier_01_C",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/BP_WeaponActor_AssaultRifle_LowTier_01.BP_WeaponActor_AssaultRifle_LowTier_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/SM_AssaultRifle_LowTier_01_A.SM_AssaultRifle_LowTier_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Rattler",
        Weight: 6.0,
        EquipTimeSeconds: 1.0,
        UnequipTimeSeconds: 0.44,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Tier.Low", "Item.Drop.Type.Equipment.Weapon.Firearm.MediumAmmo", "Item.Drop.Rarity.01Common"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Equipment.Weapon.Firearm"],
        DisplayTags: ["UI.Crosshair.Firearm.AssaultRifle"],
        Tags: ["Online.Release.Base", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.AssaultRifleLowTier01"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.MediumAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Rattler"],
        BasePhysicalDamage: 9.0,
        BaseFirePower: null,
        BaseClipSize: 16,
        BaseFireRate: 500.0,
        BaseReloadTimeSeconds: null,
        CriticalDamageMultiplier: 2.0,
        BaseBurnRate: 0.001945,
        GamepadTriggerDepth: 0.4,
        AiArmorDamageMultiplier: null,
        AiArmorPropagationMultiplier: null,
        FiringMode: null,
        BurstSize: null,
        LoopingReloads: true,
        PartialReload: null,
        BaseCameraZoomTimeSeconds: 0.6,
        BaseCooldownTimeSeconds: null,
        OneAmmoReloadsFullClip: null,
        WeaponType: null,
        ModSlotCount: 3,
        VisualStats: new FirearmVisualStats(9.0, 33.333, 56.061, 78.166, 54.183, 14.0));

    /// <summary>Kettle (<c>AssaultRifle_Pneumatic_01</c>).</summary>
    public static FirearmBatchTwoEntry Kettle { get; } = new FirearmBatchTwoEntry(
        AssetKey: "AssaultRifle_Pneumatic_01",
        DisplayName: "Kettle",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_Item_AssaultRifle_Pneumatic_01",
        ItemClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/BP_Item_AssaultRifle_Pneumatic_01.BP_Item_AssaultRifle_Pneumatic_01_C",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/BP_WeaponActor_AssaultRifle_Pneumatic_01.BP_WeaponActor_AssaultRifle_Pneumatic_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/SM_AssaultRifle_Pneumatic_01.SM_AssaultRifle_Pneumatic_01",
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Kettle",
        Weight: 7.0,
        EquipTimeSeconds: 1.0,
        UnequipTimeSeconds: 0.4,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Tier.Low", "Item.Drop.Type.Equipment.Weapon.Firearm.LightAmmo", "Item.Drop.Rarity.01Common"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Equipment.Weapon.Firearm"],
        DisplayTags: ["UI.Crosshair.Firearm.AssaultRifle"],
        Tags: ["Online.Release.Base", "Mod.Visual.Mag.SMG.Light", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.AssaultRiflePneumatic01"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LightAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Kettle"],
        BasePhysicalDamage: 8.5,
        BaseFirePower: 40000.0,
        BaseClipSize: 20,
        BaseFireRate: 450.0,
        BaseReloadTimeSeconds: 4.5,
        CriticalDamageMultiplier: 2.5,
        BaseBurnRate: 0.001607,
        GamepadTriggerDepth: 0.2,
        AiArmorDamageMultiplier: 0.2,
        AiArmorPropagationMultiplier: 0.1,
        FiringMode: 0,
        BurstSize: null,
        LoopingReloads: null,
        PartialReload: true,
        BaseCameraZoomTimeSeconds: 0.6,
        BaseCooldownTimeSeconds: null,
        OneAmmoReloadsFullClip: null,
        WeaponType: null,
        ModSlotCount: 4,
        VisualStats: new FirearmVisualStats(8.5, 30.0, 42.904, 73.256, 58.514, 26.0));

    /// <summary>Ferro (<c>BattleRifle_BreachAction_01</c>).</summary>
    public static FirearmBatchTwoEntry Ferro { get; } = new FirearmBatchTwoEntry(
        AssetKey: "BattleRifle_BreachAction_01",
        DisplayName: "Ferro",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_Item_BattleRifle_BreachAction_01",
        ItemClass: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/BP_Item_BattleRifle_BreachAction_01.BP_Item_BattleRifle_BreachAction_01_C",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/BP_WeaponActor_BattleRifle_BreachAction_01.BP_WeaponActor_BattleRifle_BreachAction_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/SM_BattleRifle_BreachAction_A.SM_BattleRifle_BreachAction_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Ferro",
        Weight: 8.0,
        EquipTimeSeconds: 1.3,
        UnequipTimeSeconds: 0.7,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Tier.Low", "Item.Drop.Type.Equipment.Weapon.Firearm.HeavyAmmo", "Item.Drop.Rarity.01Common"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Equipment.Weapon.Firearm"],
        DisplayTags: ["UI.Crosshair.Firearm.RifleAndHandCannon"],
        Tags: ["Online.Release.Base", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.BattleRifleBreachAction01"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.HeavyAmmoWeapon"],
        BasePhysicalDamage: 40.0,
        BaseFirePower: 50000.0,
        BaseClipSize: 1,
        BaseFireRate: 50.0,
        BaseReloadTimeSeconds: 2.5,
        CriticalDamageMultiplier: null,
        BaseBurnRate: 0.006611,
        GamepadTriggerDepth: 0.6,
        AiArmorDamageMultiplier: 1.5,
        AiArmorPropagationMultiplier: 1.0,
        FiringMode: null,
        BurstSize: null,
        LoopingReloads: false,
        PartialReload: true,
        BaseCameraZoomTimeSeconds: 1.0,
        BaseCooldownTimeSeconds: null,
        OneAmmoReloadsFullClip: null,
        WeaponType: null,
        ModSlotCount: 3,
        VisualStats: new FirearmVisualStats(40.0, 6.6, 53.09, 78.1, 31.5, 8.0));

    /// <summary>Aphelion (<c>BattleRifle_EnergyBurst_01</c>).</summary>
    public static FirearmBatchTwoEntry Aphelion { get; } = new FirearmBatchTwoEntry(
        AssetKey: "BattleRifle_EnergyBurst_01",
        DisplayName: "Aphelion",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_Item_BattleRifle_EnergyBurst_01",
        ItemClass: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/BP_Item_BattleRifle_EnergyBurst_01.BP_Item_BattleRifle_EnergyBurst_01_C",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/BP_WeaponActor_BattleRifle_EnergyBurst_01.BP_WeaponActor_BattleRifle_EnergyBurst_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/Shared/DefaultWhiteboxes/SM_WhiteBox_BattleRifle.SM_WhiteBox_BattleRifle",
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Aphelion",
        Weight: 10.0,
        EquipTimeSeconds: 1.1,
        UnequipTimeSeconds: 0.6,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: false,
        DevelopmentAvailability: 2,
        DropTags: [],
        StaticLootAvoidGroups: [],
        DisplayTags: ["UI.Crosshair.Firearm.RifleAndHandCannon"],
        Tags: ["Online.Release.1.2", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.BattleRifleEnergyBurst01"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.EnergyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Aphelion"],
        BasePhysicalDamage: 25.0,
        BaseFirePower: 5000000.0,
        BaseClipSize: 10,
        BaseFireRate: 700.0,
        BaseReloadTimeSeconds: null,
        CriticalDamageMultiplier: 2.0,
        BaseBurnRate: 0.0009,
        GamepadTriggerDepth: null,
        AiArmorDamageMultiplier: 2.5,
        AiArmorPropagationMultiplier: 1.0,
        FiringMode: 1,
        BurstSize: 2,
        LoopingReloads: false,
        PartialReload: true,
        BaseCameraZoomTimeSeconds: null,
        BaseCooldownTimeSeconds: 0.7,
        OneAmmoReloadsFullClip: true,
        WeaponType: null,
        ModSlotCount: 2,
        VisualStats: new FirearmVisualStats(25.0, 10.182, 75.597, 76.449, 46.689, 16.0));

    /// <summary>Renegade (<c>BattleRifle_LeverAction_01</c>).</summary>
    public static FirearmBatchTwoEntry Renegade { get; } = new FirearmBatchTwoEntry(
        AssetKey: "BattleRifle_LeverAction_01",
        DisplayName: "Renegade",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_Item_BattleRifle_LeverAction_01",
        ItemClass: "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/BP_Item_BattleRifle_LeverAction_01.BP_Item_BattleRifle_LeverAction_01_C",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/BP_WeaponActor_BattleRifle_LeverAction_01.BP_WeaponActor_BattleRifle_LeverAction_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/SM_BattleRifle_LeverAction_01_A.SM_BattleRifle_LeverAction_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Renegade",
        Weight: 10.0,
        EquipTimeSeconds: 1.1,
        UnequipTimeSeconds: 0.6,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Weapon.Firearm.MediumAmmo", "Item.Drop.Rarity.03Rare"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Equipment.Weapon.Firearm"],
        DisplayTags: ["UI.Crosshair.Firearm.RifleAndHandCannon"],
        Tags: ["Online.Release.Base", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.BattleRifleLeverAction01"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.MediumAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Renegade"],
        BasePhysicalDamage: 35.0,
        BaseFirePower: 90000.0,
        BaseClipSize: 8,
        BaseFireRate: 60.0,
        BaseReloadTimeSeconds: 3.5,
        CriticalDamageMultiplier: 2.25,
        BaseBurnRate: 0.003719,
        GamepadTriggerDepth: 0.4,
        AiArmorDamageMultiplier: 0.8,
        AiArmorPropagationMultiplier: null,
        FiringMode: null,
        BurstSize: 1,
        LoopingReloads: true,
        PartialReload: null,
        BaseCameraZoomTimeSeconds: 0.8,
        BaseCooldownTimeSeconds: null,
        OneAmmoReloadsFullClip: null,
        WeaponType: 7,
        ModSlotCount: 3,
        VisualStats: new FirearmVisualStats(35.0, 9.0, 68.751, 85.371, 43.823, 16.0));

    /// <summary>Stiletto (<c>BattleRifle_SemiAuto_Light_01</c>).</summary>
    public static FirearmBatchTwoEntry Stiletto { get; } = new FirearmBatchTwoEntry(
        AssetKey: "BattleRifle_SemiAuto_Light_01",
        DisplayName: "Stiletto",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_Item_BattleRifle_SemiAuto_Light_01",
        ItemClass: "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/BP_Item_BattleRifle_SemiAuto_Light_01.BP_Item_BattleRifle_SemiAuto_Light_01_C",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/BP_WeaponActor_BattleRifle_SemiAuto_Light_01.BP_WeaponActor_BattleRifle_SemiAuto_Light_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/SM_BattleRifle_SemiAuto_Light_01_A.SM_BattleRifle_SemiAuto_Light_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Stiletto",
        Weight: 6.0,
        EquipTimeSeconds: 0.65,
        UnequipTimeSeconds: 0.55,
        UnequipTimeToItemsSeconds: 0.15,
        CanDrop: null,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Type.Equipment.Weapon.Firearm.LightAmmo", "Item.Drop.Rarity.02Uncommon"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Equipment.Weapon.Firearm"],
        DisplayTags: ["UI.Crosshair.Firearm.RifleAndHandCannon"],
        Tags: ["Online.Release.2.0", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.BattleRifleSemiAutoLight01"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.LightAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Stiletto"],
        BasePhysicalDamage: 19.0,
        BaseFirePower: 75000.0,
        BaseClipSize: 12,
        BaseFireRate: 190.0,
        BaseReloadTimeSeconds: 2.8,
        CriticalDamageMultiplier: 1.8,
        BaseBurnRate: null,
        GamepadTriggerDepth: null,
        AiArmorDamageMultiplier: 0.4,
        AiArmorPropagationMultiplier: 0.2,
        FiringMode: null,
        BurstSize: null,
        LoopingReloads: false,
        PartialReload: true,
        BaseCameraZoomTimeSeconds: null,
        BaseCooldownTimeSeconds: null,
        OneAmmoReloadsFullClip: null,
        WeaponType: null,
        ModSlotCount: 3,
        VisualStats: new FirearmVisualStats(19.0, 12.667, 51.763, 75.578, 66.498, 20.0));

    /// <summary>Bantam (<c>HandCannon_DoubleAction_Snubnose_01</c>).</summary>
    public static FirearmBatchTwoEntry Bantam { get; } = new FirearmBatchTwoEntry(
        AssetKey: "HandCannon_DoubleAction_Snubnose_01",
        DisplayName: "Bantam",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_Item_HandCannon_DoubleAction_Snubnose_01",
        ItemClass: "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/BP_Item_HandCannon_DoubleAction_Snubnose_01.BP_Item_HandCannon_DoubleAction_Snubnose_01_C",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/BP_WeaponActor_HandCannon_DoubleAction_Snubnose_01.BP_WeaponActor_HandCannon_DoubleAction_Snubnose_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/SM_HandCannon_DoubleAction_Snubnose_01_A.SM_HandCannon_DoubleAction_Snubnose_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Bantam",
        Weight: 3.0,
        EquipTimeSeconds: 0.65,
        UnequipTimeSeconds: 0.4,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Type.Equipment.Weapon.Firearm.HeavyAmmo", "Item.Drop.Rarity.02Uncommon"],
        StaticLootAvoidGroups: [],
        DisplayTags: ["UI.Crosshair.Firearm.RifleAndHandCannon"],
        Tags: ["Online.Release.2.0", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.HandCannonDoubleActionSnubnose01"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.HeavyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Bantam"],
        BasePhysicalDamage: 24.0,
        BaseFirePower: 37000.0,
        BaseClipSize: 8,
        BaseFireRate: 300.0,
        BaseReloadTimeSeconds: 2.9,
        CriticalDamageMultiplier: 1.5,
        BaseBurnRate: null,
        GamepadTriggerDepth: 0.065,
        AiArmorDamageMultiplier: 1.5,
        AiArmorPropagationMultiplier: 1.0,
        FiringMode: null,
        BurstSize: 1,
        LoopingReloads: null,
        PartialReload: true,
        BaseCameraZoomTimeSeconds: 0.25,
        BaseCooldownTimeSeconds: null,
        OneAmmoReloadsFullClip: null,
        WeaponType: 8,
        ModSlotCount: 0,
        VisualStats: new FirearmVisualStats(24.0, 23.333, 32.398, 55.596, 73.357, 9.0));

    /// <summary>Anvil (<c>HandCannon_SingleAction_01</c>).</summary>
    public static FirearmBatchTwoEntry Anvil { get; } = new FirearmBatchTwoEntry(
        AssetKey: "HandCannon_SingleAction_01",
        DisplayName: "Anvil",
        DataAssetPath: "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_Item_HandCannon_SingleAction_01",
        ItemClass: "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/BP_Item_HandCannon_SingleAction_01.BP_Item_HandCannon_SingleAction_01_C",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/BP_WeaponActor_HandCannon_SingleAction_01.BP_WeaponActor_HandCannon_SingleAction_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/SM_Handcannon_SingleAction_01.SM_Handcannon_SingleAction_01",
        DialogueObjectTag: "DialogueBucketParameter.Item.Weapon.Anvil",
        Weight: 5.0,
        EquipTimeSeconds: 0.65,
        UnequipTimeSeconds: 0.4,
        UnequipTimeToItemsSeconds: 0.25,
        CanDrop: null,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Weapon.Firearm.HeavyAmmo", "Item.Drop.Rarity.03Rare"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Equipment.Weapon.Firearm"],
        DisplayTags: ["UI.Crosshair.Firearm.RifleAndHandCannon"],
        Tags: ["Online.Release.Base", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.HandCannonSingleAction01"],
        QuestTags: ["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.HeavyAmmoWeapon", "Quest.Groups.Items.SpecificWeapon.Anvil"],
        BasePhysicalDamage: 40.0,
        BaseFirePower: 50000.0,
        BaseClipSize: 6,
        BaseFireRate: 50.0,
        BaseReloadTimeSeconds: 2.5,
        CriticalDamageMultiplier: 2.5,
        BaseBurnRate: 0.005333,
        GamepadTriggerDepth: 0.8,
        AiArmorDamageMultiplier: 1.5,
        AiArmorPropagationMultiplier: 1.0,
        FiringMode: null,
        BurstSize: 1,
        LoopingReloads: true,
        PartialReload: null,
        BaseCameraZoomTimeSeconds: 0.4,
        BaseCooldownTimeSeconds: null,
        OneAmmoReloadsFullClip: null,
        WeaponType: 8,
        ModSlotCount: 1,
        VisualStats: new FirearmVisualStats(40.0, 8.333, 50.21, 75.769, 69.105, 10.0));

    /// <summary>All 8 base firearms in this batch.</summary>
    public static IReadOnlyList<FirearmBatchTwoEntry> All { get; } =
    [
        Rattler,
        Kettle,
        Ferro,
        Aphelion,
        Renegade,
        Stiletto,
        Bantam,
        Anvil
    ];
}
