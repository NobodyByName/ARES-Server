using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted throwable <c>ItemDataAsset</c> in the final throwable batch.
/// Fields absent from an asset or referencing unresolved imports remain explicitly <c>null</c>.
/// </summary>
public sealed record ThrowableFinalBatchItemDefinition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string ItemActorClass,
    string DefaultPickupMesh,
    ImmutableArray<string>? MaterialOverrides,
    bool? CanDrop,
    bool ConsumedOnUse,
    double Weight,
    int ItemCategory,
    int? Purpose,
    int DevelopmentAvailability,
    int? MaxStackCount,
    double? EquipTime,
    double? UnequipTime,
    double? UnequipTimeToItems,
    double? ReEquipTimeFromItem,
    double? ProjectileSpeedMultiplier,
    string DialogueObjectTag,
    string? OnUseEffectDataAssetPath,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<string> DisplayTags,
    ImmutableArray<string>? QuestTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? ItemAnimationContainerPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Final batch of verified throwable item definitions (13 items) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ThrowableFinalBatchCatalog
{
    /// <summary><c>DA_Item_Salvage_CometPart</c>.</summary>
    public static ThrowableFinalBatchItemDefinition CometPart { get; } = new(
        Name: "CometPart",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/CometPart_01/DA_Item_Salvage_CometPart",
        ItemClass: "/Game/Pioneer/Items/Throwable/CometPart_01/BP_Item_Salvage_CometPart.BP_Item_Salvage_CometPart_C",
        ItemActorClass: "/Game/Pioneer/Items/Throwable/CometPart_01/BP_ItemActor_CometPart.BP_ItemActor_CometPart_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/CometPart_01/SM_CometPart_01_A.SM_CometPart_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        ConsumedOnUse: true,
        Weight: 1.0,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        ReEquipTimeFromItem: null,
        ProjectileSpeedMultiplier: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.CometIgniter",
        OnUseEffectDataAssetPath: null,
        DropTags: null,
        StaticLootAvoidGroups: null,
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: null,
        Tags: [
            "Online.Release.1.17",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
            "Inventory.ItemType.Throwable",
            "Inventory.ItemType.Improvised",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_DoTGrenade</c>.</summary>
    public static ThrowableFinalBatchItemDefinition DoTGrenade { get; } = new(
        Name: "DoTGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/DoTGrenade/DA_Item_DoTGrenade",
        ItemClass: "/Game/Pioneer/Items/Throwable/DoTGrenade/BP_Item_DoTGrenade.BP_Item_DoTGrenade_C",
        ItemActorClass: "/Game/Pioneer/Items/Throwable/DoTGrenade/BP_ItemActor_DoTGrenade.BP_ItemActor_DoTGrenade_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/DoTGrenade/SM_GrenadeUtility_02_A.SM_GrenadeUtility_02_A",
        MaterialOverrides: null,
        CanDrop: null,
        ConsumedOnUse: true,
        Weight: 0.2,
        ItemCategory: 6,
        Purpose: null,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        ReEquipTimeFromItem: null,
        ProjectileSpeedMultiplier: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.BlazeGrenade",
        OnUseEffectDataAssetPath: "/Game/Pioneer/Audio/Gadgets/Grenades/DA_GrenadeDetonatorSwitch.DA_GrenadeDetonatorSwitch",
        DropTags: [
            "Item.Drop.Type.Consumable.Throwable.Grenade",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Consumable",
            "Item.Drop.Type.Equipment",
        ],
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: [
            "Quest.Groups.Items.Grenade",
            "Quest.Groups.Items.FireDamageItems",
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Hornetflamethrower_Part</c>.</summary>
    public static ThrowableFinalBatchItemDefinition HornetflamethrowerPart { get; } = new(
        Name: "Hornetflamethrower_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/FireflyPart_01/DA_Item_Salvage_Hornetflamethrower_Part",
        ItemClass: "/Game/Pioneer/Items/Throwable/FireflyPart_01/BP_Item_Salvage_Hornetflamethrower_Part.BP_Item_Salvage_Hornetflamethrower_Part_C",
        ItemActorClass: "/Game/Pioneer/Items/Throwable/FireflyPart_01/BP_ItemActor_Salvage_Hornetflamethrower_Part.BP_ItemActor_Salvage_Hornetflamethrower_Part_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/FireflyPart_01/SM_FireflyPart_01_A.SM_FireflyPart_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        ConsumedOnUse: true,
        Weight: 0.75,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        ReEquipTimeFromItem: null,
        ProjectileSpeedMultiplier: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.FireflyBurner",
        OnUseEffectDataAssetPath: null,
        DropTags: null,
        StaticLootAvoidGroups: null,
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: [
            "Quest.Groups.Items.FireDamageItems",
        ],
        Tags: [
            "Online.Release.1.17",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
            "Inventory.ItemType.Improvised",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Throwable_Glowstick_Blue</c>.</summary>
    public static ThrowableFinalBatchItemDefinition GlowstickBlue { get; } = new(
        Name: "Glowstick_Blue",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/Glowstick_Blue/DA_Item_Throwable_Glowstick_Blue",
        ItemClass: "/Game/Pioneer/Items/Throwable/Glowstick_Blue/BP_Item_Throwable_Glowstick_Blue.BP_Item_Throwable_Glowstick_Blue_C",
        ItemActorClass: "/Game/Pioneer/Items/Throwable/Glowstick_Blue/BP_ItemActor_Throwable_Glowstick_Blue.BP_ItemActor_Throwable_Glowstick_Blue_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/Shared/Glowstick_01/SM_Glowstick_01_A.SM_Glowstick_01_A",
        MaterialOverrides: [
            "/Game/Pioneer/Items/Throwable/Shared/Glowstick_01/MI_Glowstick_01_Blue_A.MI_Glowstick_01_Blue_A",
        ],
        CanDrop: false,
        ConsumedOnUse: true,
        Weight: 0.15,
        ItemCategory: 6,
        Purpose: 1,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        ReEquipTimeFromItem: null,
        ProjectileSpeedMultiplier: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.BlueGlowstick",
        OnUseEffectDataAssetPath: null,
        DropTags: [
            "Item.Drop.Type.Consumable.Throwable.Glowstick",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: null,
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Throwable_Glowstick_Green</c>.</summary>
    public static ThrowableFinalBatchItemDefinition GlowstickGreen { get; } = new(
        Name: "Glowstick_Green",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/Glowstick_Green/DA_Item_Throwable_Glowstick_Green",
        ItemClass: "/Game/Pioneer/Items/Throwable/Glowstick_Green/BP_Item_Throwable_Glowstick_Green.BP_Item_Throwable_Glowstick_Green_C",
        ItemActorClass: "/Game/Pioneer/Items/Throwable/Glowstick_Green/BP_ItemActor_Throwable_Glowstick_Green.BP_ItemActor_Throwable_Glowstick_Green_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/Shared/Glowstick_01/SM_Glowstick_01_A.SM_Glowstick_01_A",
        MaterialOverrides: null,
        CanDrop: false,
        ConsumedOnUse: true,
        Weight: 0.15,
        ItemCategory: 6,
        Purpose: 1,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        ReEquipTimeFromItem: null,
        ProjectileSpeedMultiplier: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.GreenGlowstick",
        OnUseEffectDataAssetPath: null,
        DropTags: [
            "Item.Drop.Type.Consumable.Throwable.Glowstick",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: null,
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Throwable_Glowstick_Red</c>.</summary>
    public static ThrowableFinalBatchItemDefinition GlowstickRed { get; } = new(
        Name: "Glowstick_Red",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/Glowstick_Red/DA_Item_Throwable_Glowstick_Red",
        ItemClass: "/Game/Pioneer/Items/Throwable/Glowstick_Red/BP_Item_Throwable_Glowstick_Red.BP_Item_Throwable_Glowstick_Red_C",
        ItemActorClass: "/Game/Pioneer/Items/Throwable/Glowstick_Red/BP_ItemActor_Throwable_Glowstick_Red.BP_ItemActor_Throwable_Glowstick_Red_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/Shared/Glowstick_01/SM_Glowstick_01_A.SM_Glowstick_01_A",
        MaterialOverrides: [
            "/Game/Pioneer/Items/Throwable/Shared/Glowstick_01/MI_Glowstick_01_Red_A.MI_Glowstick_01_Red_A",
        ],
        CanDrop: false,
        ConsumedOnUse: true,
        Weight: 0.15,
        ItemCategory: 6,
        Purpose: 1,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        ReEquipTimeFromItem: null,
        ProjectileSpeedMultiplier: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.RedGlowstick",
        OnUseEffectDataAssetPath: null,
        DropTags: [
            "Item.Drop.Type.Consumable.Throwable.Glowstick",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: null,
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Throwable_Glowstick_Yellow</c>.</summary>
    public static ThrowableFinalBatchItemDefinition GlowstickYellow { get; } = new(
        Name: "Glowstick_Yellow",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/Glowstick_Yellow/DA_Item_Throwable_Glowstick_Yellow",
        ItemClass: "/Game/Pioneer/Items/Throwable/Glowstick_Yellow/BP_Item_Throwable_Glowstick_Yellow.BP_Item_Throwable_Glowstick_Yellow_C",
        ItemActorClass: "/Game/Pioneer/Items/Throwable/Glowstick_Yellow/BP_ItemActor_Throwable_Glowstick_Yellow.BP_ItemActor_Throwable_Glowstick_Yellow_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/Shared/Glowstick_01/SM_Glowstick_01_A.SM_Glowstick_01_A",
        MaterialOverrides: [
            "/Game/Pioneer/Items/Throwable/Shared/Glowstick_01/MI_Glowstick_01_Yellow_A.MI_Glowstick_01_Yellow_A",
        ],
        CanDrop: false,
        ConsumedOnUse: true,
        Weight: 0.15,
        ItemCategory: 6,
        Purpose: 1,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        ReEquipTimeFromItem: null,
        ProjectileSpeedMultiplier: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.YellowGlowstick",
        OnUseEffectDataAssetPath: null,
        DropTags: [
            "Item.Drop.Type.Consumable.Throwable.Glowstick",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: null,
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_HomingMissileGrenade</c>.</summary>
    public static ThrowableFinalBatchItemDefinition HomingMissileGrenade { get; } = new(
        Name: "HomingMissileGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/HomingMissileGrenade_01/DA_Item_HomingMissileGrenade",
        ItemClass: "/Game/Pioneer/Items/Throwable/HomingMissileGrenade_01/BP_Item_HomingMissileGrenade.BP_Item_HomingMissileGrenade_C",
        ItemActorClass: "/Game/Pioneer/Items/Throwable/HomingMissileGrenade_01/BP_ItemActor_HomingMissileGrenade.BP_ItemActor_HomingMissileGrenade_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/HomingMissileGrenade_01/SM_HomingMissileGrenade_01_A.SM_HomingMissileGrenade_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        ConsumedOnUse: true,
        Weight: 0.2,
        ItemCategory: 6,
        Purpose: null,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        ReEquipTimeFromItem: null,
        ProjectileSpeedMultiplier: 2.0,
        DialogueObjectTag: "DialogueBucketParameter.Item.SeekerGrenade",
        OnUseEffectDataAssetPath: "/Game/Pioneer/Items/Throwable/HomingMissileGrenade_01/DA_Effect_HomingMissileGrenade_GrenadeArmed.DA_Effect_HomingMissileGrenade_GrenadeArmed",
        DropTags: [
            "Item.Drop.Type.Consumable.Throwable.Grenade",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Consumable.Throwable",
        ],
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: [
            "Quest.Groups.Items.Grenade",
        ],
        Tags: [
            "Online.Release.1.2",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Throwable_ImpactGrenade_Small</c>.</summary>
    public static ThrowableFinalBatchItemDefinition ImpactGrenadeSmall { get; } = new(
        Name: "ImpactGrenade_Small",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/ImpactGrenade_Small/DA_Item_Throwable_ImpactGrenade_Small",
        ItemClass: "/Game/Pioneer/Items/Throwable/ImpactGrenade_Small/BP_Item_Throwable_ImpactGrenade_Small.BP_Item_Throwable_ImpactGrenade_Small_C",
        ItemActorClass: "/Game/Pioneer/Items/Throwable/ImpactGrenade_Small/BP_Actor_Throwable_ImpactGrenade_Small.BP_Actor_Throwable_ImpactGrenade_Small_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/ImpactGrenade_Small/SM_GrenadeImpact_Small_01_A.SM_GrenadeImpact_Small_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        ConsumedOnUse: true,
        Weight: 0.1,
        ItemCategory: 6,
        Purpose: null,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        ReEquipTimeFromItem: null,
        ProjectileSpeedMultiplier: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.LightImpactGrenade",
        OnUseEffectDataAssetPath: null,
        DropTags: [
            "Item.Drop.Type.Consumable.Throwable.Grenade",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Consumable",
            "Item.Drop.Type.Equipment",
        ],
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: [
            "Quest.Groups.Items.Grenade",
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_ScatterMissileGrenade</c>.</summary>
    public static ThrowableFinalBatchItemDefinition ScatterMissileGrenade { get; } = new(
        Name: "ScatterMissileGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/ScatterMissileGrenade/DA_Item_ScatterMissileGrenade",
        ItemClass: "/Game/Pioneer/Items/Throwable/ScatterMissileGrenade/BP_Item_ScatterMissileGrenade.BP_Item_ScatterMissileGrenade_C",
        ItemActorClass: "/Game/Pioneer/Items/Throwable/ScatterMissileGrenade/BP_ItemActor_ScatterMissileGrenade.BP_ItemActor_ScatterMissileGrenade_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/ScatterMissileGrenade/SM_ScatterMissileGrenade_01_A.SM_ScatterMissileGrenade_01_A",
        MaterialOverrides: null,
        CanDrop: null,
        ConsumedOnUse: true,
        Weight: 1.0,
        ItemCategory: 6,
        Purpose: null,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        ReEquipTimeFromItem: null,
        ProjectileSpeedMultiplier: 2.0,
        DialogueObjectTag: "DialogueBucketParameter.Item.Wolfpack",
        OnUseEffectDataAssetPath: "/Game/Pioneer/Audio/Gadgets/Grenades/DA_GrenadeArmedPocketNuke.DA_GrenadeArmedPocketNuke",
        DropTags: [
            "Item.Drop.Tier.High",
            "Item.Drop.Type.Consumable.Throwable.Grenade",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Consumable",
            "Item.Drop.Type.Equipment",
        ],
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: [
            "Quest.Groups.Items.Grenade",
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Throwable_ShrapnelGrenade</c>.</summary>
    public static ThrowableFinalBatchItemDefinition ShrapnelGrenade { get; } = new(
        Name: "ShrapnelGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/ShrapnelGrenade/DA_Item_Throwable_ShrapnelGrenade",
        ItemClass: "/Game/Pioneer/Items/Throwable/ShrapnelGrenade/BP_Item_Throwable_ShrapnelGrenade.BP_Item_Throwable_ShrapnelGrenade_C",
        ItemActorClass: "/Game/Pioneer/Items/Throwable/ShrapnelGrenade/BP_ItemActor_Throwable_ShrapnelGrenade.BP_ItemActor_Throwable_ShrapnelGrenade_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/ShrapnelGrenade/SM_ShrapnelGrenade_01_A.SM_ShrapnelGrenade_01_A",
        MaterialOverrides: null,
        CanDrop: false,
        ConsumedOnUse: true,
        Weight: 0.15,
        ItemCategory: 6,
        Purpose: null,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        ReEquipTimeFromItem: null,
        ProjectileSpeedMultiplier: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.ShrapnelGrenade",
        OnUseEffectDataAssetPath: null,
        DropTags: null,
        StaticLootAvoidGroups: null,
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: [
            "Quest.Groups.Items.Grenade",
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Tarragon_Part</c>.</summary>
    public static ThrowableFinalBatchItemDefinition TarragonPart { get; } = new(
        Name: "Tarragon_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/TarragonPart_01/DA_Item_Salvage_Tarragon_Part",
        ItemClass: "/Game/Pioneer/Items/Throwable/TarragonPart_01/BP_Item_Salvage_Tarragon_Part.BP_Item_Salvage_Tarragon_Part_C",
        ItemActorClass: "/Game/Pioneer/Items/Throwable/TarragonPart_01/BP_ItemActor_Salvage_Tarragon_Part.BP_ItemActor_Salvage_Tarragon_Part_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/TarragonPart_01/SM_Salvage_Tarragon_Part.SM_Salvage_Tarragon_Part",
        MaterialOverrides: null,
        CanDrop: null,
        ConsumedOnUse: true,
        Weight: 0.4,
        ItemCategory: 6,
        Purpose: null,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        EquipTime: 0.25,
        UnequipTime: null,
        UnequipTimeToItems: 0.3,
        ReEquipTimeFromItem: 0.25,
        ProjectileSpeedMultiplier: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.BullyFragmenter",
        OnUseEffectDataAssetPath: null,
        DropTags: [
            "Item.Drop.Tier.Mid",
            "Item.Drop.Enemy.Tarragon",
            "Item.Drop.Category.Area.ARC",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Consumable",
            "Item.Drop.Type.Equipment",
        ],
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: [
            "Quest.Groups.Items.Grenade",
            "Quest.Groups.Items.DronePart",
        ],
        Tags: [
            "Online.Release.2.0",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
            "Inventory.ItemType.Improvised",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Throwable_Trailblazer</c>.</summary>
    public static ThrowableFinalBatchItemDefinition Trailblazer { get; } = new(
        Name: "Trailblazer",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/Trailblazer/DA_Item_Throwable_Trailblazer",
        ItemClass: "/Game/Pioneer/Items/Throwable/Trailblazer/BP_Item_Throwable_Trailblazer.BP_Item_Throwable_Trailblazer_C",
        ItemActorClass: "/Game/Pioneer/Items/Throwable/Trailblazer/BP_ItemActor_Throwable_Trailblazer.BP_ItemActor_Throwable_Trailblazer_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/Trailblazer/SM_GrenadeTrail_A_01.SM_GrenadeTrail_A_01",
        MaterialOverrides: null,
        CanDrop: null,
        ConsumedOnUse: true,
        Weight: 1.0,
        ItemCategory: 6,
        Purpose: null,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        ReEquipTimeFromItem: null,
        ProjectileSpeedMultiplier: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Trailblazer",
        OnUseEffectDataAssetPath: null,
        DropTags: [
            "Item.Drop.Tier.High",
            "Item.Drop.Type.Consumable.Throwable.Grenade",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Consumable.Throwable",
        ],
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        QuestTags: [
            "Quest.Groups.Items.Grenade",
        ],
        Tags: [
            "Online.Release.1.2",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All 13 final extracted throwable item definitions.</summary>
    public static ImmutableArray<ThrowableFinalBatchItemDefinition> All { get; } =
    [
        CometPart,
        DoTGrenade,
        HornetflamethrowerPart,
        GlowstickBlue,
        GlowstickGreen,
        GlowstickRed,
        GlowstickYellow,
        HomingMissileGrenade,
        ImpactGrenadeSmall,
        ScatterMissileGrenade,
        ShrapnelGrenade,
        TarragonPart,
        Trailblazer,
    ];
}
