using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted catalog entry for a <c>_GENERATED_</c> item (<c>DA_Item_*</c>) in the final batch.
/// Absent or unresolved fields remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="AssetKey">Identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset.</param>
/// <param name="ItemClass">Full class path of <c>ItemClass</c>.</param>
/// <param name="ItemActorClass">Full class path of <c>ItemActorClass</c>, or <see langword="null"/> when omitted.</param>
/// <param name="DefaultPickupMesh">Full path of <c>DefaultPickupMesh</c>, or <see langword="null"/> when omitted.</param>
/// <param name="WeaponVisualsOverride">Full path of <c>WeaponVisualsOverride</c>, or <see langword="null"/> when omitted.</param>
/// <param name="DialogueObjectTag">Dialogue object tag (<c>DialogueObjectTag.TagName</c>).</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value, or <see langword="null"/> when omitted.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>), or <see langword="null"/> when omitted.</param>
/// <param name="Weight">Item weight, or <see langword="null"/> when omitted.</param>
/// <param name="MaxStackCount">Maximum stack count, or <see langword="null"/> when omitted.</param>
/// <param name="EquipTimeSeconds">Equip time in seconds, or <see langword="null"/> when omitted.</param>
/// <param name="UnequipTimeSeconds">Unequip time in seconds, or <see langword="null"/> when omitted.</param>
/// <param name="UnequipTimeToItemsSeconds">Unequip time to items in seconds, or <see langword="null"/> when omitted.</param>
/// <param name="EnablesZoom">Serialized <c>bEnablesZoom</c> flag, or <see langword="null"/> when omitted.</param>
/// <param name="EnablesPrediction">Serialized <c>bEnablesPrediction</c> flag, or <see langword="null"/> when omitted.</param>
/// <param name="ConsumedOnUse">Serialized <c>bConsumedOnUse</c> flag, or <see langword="null"/> when omitted.</param>
/// <param name="Tags">Gameplay tags from <c>DA_Item_*</c>.</param>
/// <param name="DropTags">Drop tags, or <see langword="null"/> when omitted.</param>
/// <param name="StaticLootAvoidGroups">Static loot avoid groups, or <see langword="null"/> when omitted.</param>
/// <param name="DisplayTags">Display tags, or <see langword="null"/> when omitted.</param>
/// <param name="QuestTags">Quest tags, or <see langword="null"/> when omitted.</param>
/// <param name="InventoryItemTypeTags">Inventory item type tags, or <see langword="null"/> when omitted.</param>
public sealed record GeneratedItemsFinalBatchEntry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string? ItemActorClass,
    string? DefaultPickupMesh,
    string? WeaponVisualsOverride,
    string DialogueObjectTag,
    int ItemCategory,
    int? Purpose,
    int DevelopmentAvailability,
    bool? CanDrop,
    double? Weight,
    int? MaxStackCount,
    double? EquipTimeSeconds,
    double? UnequipTimeSeconds,
    double? UnequipTimeToItemsSeconds,
    bool? EnablesZoom,
    bool? EnablesPrediction,
    bool? ConsumedOnUse,
    ImmutableArray<string> Tags,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<string>? DisplayTags,
    ImmutableArray<string>? QuestTags,
    ImmutableArray<string>? InventoryItemTypeTags);

/// <summary>
/// Verified catalog definitions for the final 5 extracted <c>_GENERATED_</c> items (completing all non-Salvage,
/// non-Firearms items under <c>/Game/Pioneer/Items/</c>) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Absent or unresolved fields remain explicitly <see langword="null"/>.
/// </summary>
public static class GeneratedItemsFinalBatchCatalog
{
    /// <summary>Common binoculars (<c>DA_Item_CommonBinoculars</c>).</summary>
    public static GeneratedItemsFinalBatchEntry CommonBinoculars { get; } = new(
        AssetKey: "CommonBinoculars",
        DataAssetPath: "/Game/Pioneer/Items/_GENERATED_/Binoculars/CommonBinoculars/DA_Item_CommonBinoculars",
        ItemClass: "/Game/Pioneer/Items/_GENERATED_/Binoculars/CommonBinoculars/BP_Item_CommonBinoculars.BP_Item_CommonBinoculars_C",
        ItemActorClass: "/Game/Pioneer/Items/_GENERATED_/Binoculars/CommonBinoculars/BP_ItemActor_CommonBinoculars.BP_ItemActor_CommonBinoculars_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/_GENERATED_/Binoculars/CommonBinoculars/SM_Binoculars_01_A.SM_Binoculars_01_A",
        WeaponVisualsOverride: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Binoculars",
        ItemCategory: 9,
        Purpose: 1,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: 0.5,
        MaxStackCount: null,
        EquipTimeSeconds: 0.35,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        EnablesZoom: true,
        EnablesPrediction: null,
        ConsumedOnUse: null,
        Tags: ["Online.Release.Base"],
        DropTags: ["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Gadget"],
        StaticLootAvoidGroups: null,
        DisplayTags: ["UI.Crosshair.Scope.Binoculars", "UI.HUD.SimpleItemWithContextAndCount"],
        QuestTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Gadget"]);

    /// <summary>Stun grenade / Showstopper (<c>DA_Item_StunGrenade</c>).</summary>
    public static GeneratedItemsFinalBatchEntry StunGrenade { get; } = new(
        AssetKey: "StunGrenade",
        DataAssetPath: "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StunGrenade/DA_Item_StunGrenade",
        ItemClass: "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StunGrenade/BP_Item_StunGrenade.BP_Item_StunGrenade_C",
        ItemActorClass: "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StunGrenade/BP_ItemActor_StunGrenade.BP_ItemActor_StunGrenade_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Throwable/StunGrenade_01/SM_StunGrenade_01_A.SM_StunGrenade_01_A",
        WeaponVisualsOverride: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.Showstopper",
        ItemCategory: 6,
        Purpose: 1,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: 0.4,
        MaxStackCount: 5,
        EquipTimeSeconds: 0.2,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        EnablesZoom: null,
        EnablesPrediction: null,
        ConsumedOnUse: true,
        Tags: ["Online.Release.Base"],
        DropTags: ["Item.Drop.Type.Consumable.Throwable.Grenade", "Item.Drop.Tier.Mid"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"],
        DisplayTags: ["UI.HUD.Throwable"],
        QuestTags: ["Quest.Groups.Items.Grenade"],
        InventoryItemTypeTags: ["Inventory.ItemType.Throwable"]);

    /// <summary>Raider hatch key (<c>DA_Item_KeyItem_RaiderHatchKey</c>).</summary>
    public static GeneratedItemsFinalBatchEntry KeyItemRaiderHatchKey { get; } = new(
        AssetKey: "KeyItem_RaiderHatchKey",
        DataAssetPath: "/Game/Pioneer/Items/_GENERATED_/Lootable/KeyItem_RaiderHatchKey/DA_Item_KeyItem_RaiderHatchKey",
        ItemClass: "/Game/Pioneer/Items/_GENERATED_/Lootable/KeyItem_RaiderHatchKey/BP_Item_KeyItem_RaiderHatchKey.BP_Item_KeyItem_RaiderHatchKey_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Misc/KeyHatch_01/SM_KeyHatch_01_A.SM_KeyHatch_01_A",
        WeaponVisualsOverride: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.RaiderHatchKey",
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        CanDrop: null,
        Weight: 0.01,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        UnequipTimeToItemsSeconds: null,
        EnablesZoom: null,
        EnablesPrediction: null,
        ConsumedOnUse: null,
        Tags: ["Online.Release.Base"],
        DropTags: ["Item.Drop.Type.Salvage.Material.RaiderKey"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Key"],
        DisplayTags: null,
        QuestTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"]);

    /// <summary>Basic melee weapon / Raider tool (<c>DA_Item_BasicMeleeWeapon</c>).</summary>
    public static GeneratedItemsFinalBatchEntry BasicMeleeWeapon { get; } = new(
        AssetKey: "BasicMeleeWeapon",
        DataAssetPath: "/Game/Pioneer/Items/_GENERATED_/P2Prototype/BasicMeleeWeapon/DA_Item_BasicMeleeWeapon",
        ItemClass: "/Game/Pioneer/Items/_GENERATED_/P2Prototype/BasicMeleeWeapon/BP_Item_BasicMeleeWeapon.BP_Item_BasicMeleeWeapon_C",
        ItemActorClass: "/Game/Pioneer/Items/_GENERATED_/P2Prototype/BasicMeleeWeapon/BP_ItemActor_BasicMeleeWeapon.BP_ItemActor_BasicMeleeWeapon_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Melee/MeleeWeapon_01/SM_MeleeWeapon_01.SM_MeleeWeapon_01",
        WeaponVisualsOverride: "/Game/Pioneer/Items/Melee/MeleeWeapon_01/DA_WeaponVisuals_MeleeWeapon.DA_WeaponVisuals_MeleeWeapon",
        DialogueObjectTag: "DialogueBucketParameter.Item.RaiderTool",
        ItemCategory: 15,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: 0.3,
        UnequipTimeSeconds: null,
        UnequipTimeToItemsSeconds: 0.2,
        EnablesZoom: null,
        EnablesPrediction: true,
        ConsumedOnUse: null,
        Tags: ["Online.Release.Base"],
        DropTags: null,
        StaticLootAvoidGroups: null,
        DisplayTags: null,
        QuestTags: null,
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Melee"]);

    /// <summary>Grind currency (<c>DA_Item_GrindCurrency</c>).</summary>
    public static GeneratedItemsFinalBatchEntry GrindCurrency { get; } = new(
        AssetKey: "GrindCurrency",
        DataAssetPath: "/Game/Pioneer/Items/_GENERATED_/P2Prototype/GrindCurrency/DA_Item_GrindCurrency",
        ItemClass: "/Game/Pioneer/Items/_GENERATED_/P2Prototype/GrindCurrency/BP_Item_GrindCurrency.BP_Item_GrindCurrency_C",
        ItemActorClass: null,
        DefaultPickupMesh: null,
        WeaponVisualsOverride: null,
        DialogueObjectTag: "DialogueBucketParameter.Item",
        ItemCategory: 17,
        Purpose: null,
        DevelopmentAvailability: 2,
        CanDrop: false,
        Weight: null,
        MaxStackCount: 2000000000,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        UnequipTimeToItemsSeconds: null,
        EnablesZoom: null,
        EnablesPrediction: null,
        ConsumedOnUse: null,
        Tags: ["Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"],
        DropTags: null,
        StaticLootAvoidGroups: null,
        DisplayTags: null,
        QuestTags: null,
        InventoryItemTypeTags: null);

    /// <summary>All five extracted <c>_GENERATED_</c> item definitions in the final batch.</summary>
    public static ImmutableArray<GeneratedItemsFinalBatchEntry> All { get; } =
    [
        CommonBinoculars,
        StunGrenade,
        KeyItemRaiderHatchKey,
        BasicMeleeWeapon,
        GrindCurrency,
    ];
}
