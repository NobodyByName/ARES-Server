using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Decoded shield-repair-over-time config (<c>FArmorOverTimeConfig</c>) on a shield consumable Blueprint CDO.
/// Absent fields remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="ArmorPerSecond">Shield restored per second (<c>ArmorPerSecond</c>).</param>
/// <param name="InitialExtraDelaySeconds">Seconds before the first repair step (<c>InitialExtraDelay</c>).</param>
public sealed record ShieldOverTimeRepairConfig(
    double ArmorPerSecond,
    double InitialExtraDelaySeconds);

/// <summary>
/// Extracted catalog entry for a bandage, health pack, shield pack, or food consumable from <c>DA_Item_*</c>,
/// <c>BP_Item_*</c>, and <c>BP_ItemActor_*</c>/<c>BP_Actor_*</c> assets (batch 2). Any property absent from the
/// cooked asset or not decodable in the current extraction is explicitly <see langword="null"/>.
/// </summary>
/// <param name="AssetKey">Folder/identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset (<c>DA_Item_*</c>).</param>
/// <param name="ItemClass">Full class path of the item blueprint (<c>BP_Item_*</c>).</param>
/// <param name="ItemActorClass">Full class path of the item actor blueprint (<c>BP_ItemActor_*</c> / <c>BP_Actor_*</c>).</param>
/// <param name="Weight">Item weight from <c>DA_Item_*</c>.</param>
/// <param name="MaxStackCount">Maximum stack count from <c>DA_Item_*</c>.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value from <c>DA_Item_*</c>.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="EquipTimeSeconds">Equip time in seconds from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="UnequipTimeSeconds">Unequip time in seconds from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="UnequipTimeToItemsSeconds">Unequip-to-items time in seconds from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="ConsumedOnUse">Whether primary use consumes one item.</param>
/// <param name="ConsumedOnUseSecondary">Whether secondary use consumes one item.</param>
/// <param name="Healing">Total health restored (<c>Healing</c>), or <see langword="null"/> when absent.</param>
/// <param name="OverTime">Whether healing is applied over time (<c>bOverTime</c>), or <see langword="null"/> when absent.</param>
/// <param name="DurationSeconds">Duration of healing over time (<c>Duration</c>), or <see langword="null"/> when absent.</param>
/// <param name="HoldDurationSeconds">Hold duration before completion (<c>HoldDuration</c>), or <see langword="null"/> when absent.</param>
/// <param name="StabilizeOnDbno">Whether use stabilizes a downed raider (<c>bStabilizeOnDBNO</c>), or <see langword="null"/> when absent.</param>
/// <param name="DbnoEffectDurationSeconds">Duration of DBNO stabilization (<c>DBNOEffectDuration</c>), or <see langword="null"/> when absent.</param>
/// <param name="WalkOnPrimaryUse">Whether walking is enabled during primary use (<c>bWalkOnPrimaryUse</c>), or <see langword="null"/> when absent.</param>
/// <param name="BlockUseWhenBeingHealedOverTime">Whether a running heal-over-time blocks use (<c>bBlockUseWhenBeingHealedOverTime</c>), or <see langword="null"/> when absent.</param>
/// <param name="ArmorToRepair">Total shield restored (<c>ArmorToRepair</c>), or <see langword="null"/> when absent.</param>
/// <param name="RepairOverTime">Whether shield repair is applied over time (<c>bRepairOverTime</c>), or <see langword="null"/> when absent.</param>
/// <param name="RepairOverTimeConfig">Decoded <c>RepairOverTimeConfig</c>, or <see langword="null"/> when absent.</param>
/// <param name="StopWhenAtMax">Whether use is blocked when the target attribute is full (<c>bStopWhenAtMax</c>), or <see langword="null"/> when absent.</param>
/// <param name="BlockUseWhileStaminaRegenBlocked">Whether use is blocked while stamina regen is suppressed (<c>bBlockUseWhileStaminaRegenBlockedByForrestRun</c>), or <see langword="null"/> when absent.</param>
/// <param name="Tags">Gameplay tags from <c>DA_Item_*</c>.</param>
/// <param name="DropTags">Drop tags from <c>DA_Item_*</c>.</param>
/// <param name="DisplayTags">HUD display tags from <c>DA_Item_*</c>.</param>
/// <param name="UndecodedEffectPaths">Package paths of <c>GE_*</c> assets whose base class could not be decoded by <c>GameplayEffectReader</c>.</param>
public sealed record ConsumableBatch2Entry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string ItemActorClass,
    double Weight,
    int MaxStackCount,
    int ItemCategory,
    int? Purpose,
    double? EquipTimeSeconds,
    double? UnequipTimeSeconds,
    double? UnequipTimeToItemsSeconds,
    bool ConsumedOnUse,
    bool ConsumedOnUseSecondary,
    double? Healing,
    bool? OverTime,
    double? DurationSeconds,
    double? HoldDurationSeconds,
    bool? StabilizeOnDbno,
    double? DbnoEffectDurationSeconds,
    bool? WalkOnPrimaryUse,
    bool? BlockUseWhenBeingHealedOverTime,
    double? ArmorToRepair,
    bool? RepairOverTime,
    ShieldOverTimeRepairConfig? RepairOverTimeConfig,
    bool? StopWhenAtMax,
    bool? BlockUseWhileStaminaRegenBlocked,
    ImmutableArray<string> Tags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> DisplayTags,
    ImmutableArray<string> UndecodedEffectPaths);

/// <summary>
/// Verified catalog definitions for extracted bandages, health/shield packs, and food consumables (batch 2) from
/// cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent or undecoded fields remain explicitly <see langword="null"/>.
/// </summary>
public static class ConsumablesBatch2Catalog
{
    /// <summary>Small Bandage (<c>DA_Item_HealingHoT_Small</c>).</summary>
    public static ConsumableBatch2Entry BandageSmall { get; } = new ConsumableBatch2Entry(
        AssetKey: "Bandage_01",
        DataAssetPath: "/Game/Pioneer/Items/Consumables/Bandage_01/DA_Item_HealingHoT_Small",
        ItemClass: "/Game/Pioneer/Items/Consumables/Bandage_01/BP_Item_HealingHoT_Small.BP_Item_HealingHoT_Small_C",
        ItemActorClass: "/Game/Pioneer/Items/Consumables/Bandage_01/BP_ItemActor_HealingHoT_Small.BP_ItemActor_HealingHoT_Small_C",
        Weight: 0.1,
        MaxStackCount: 5,
        ItemCategory: 2,
        Purpose: 3,
        EquipTimeSeconds: 0.2,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        Healing: 20.0,
        OverTime: true,
        DurationSeconds: 10.0,
        HoldDurationSeconds: 1.5,
        StabilizeOnDbno: true,
        DbnoEffectDurationSeconds: 15.0,
        WalkOnPrimaryUse: true,
        BlockUseWhenBeingHealedOverTime: true,
        ArmorToRepair: null,
        RepairOverTime: null,
        RepairOverTimeConfig: null,
        StopWhenAtMax: null,
        BlockUseWhileStaminaRegenBlocked: null,
        Tags: ["Online.Release.Base"],
        DropTags: ["Item.Drop.Type.Consumable.Healing.Health", "Item.Drop.Tier.Low"],
        DisplayTags: [],
        UndecodedEffectPaths: []);

    /// <summary>Sterilized (Medium) Bandage (<c>DA_Item_HealingHoT_Medium</c>).</summary>
    public static ConsumableBatch2Entry SterilizedBandageMedium { get; } = new ConsumableBatch2Entry(
        AssetKey: "SterilizedBandage_01",
        DataAssetPath: "/Game/Pioneer/Items/Consumables/SterilizedBandage_01/DA_Item_HealingHoT_Medium",
        ItemClass: "/Game/Pioneer/Items/Consumables/SterilizedBandage_01/BP_Item_HealingHoT_Medium.BP_Item_HealingHoT_Medium_C",
        ItemActorClass: "/Game/Pioneer/Items/Consumables/SterilizedBandage_01/BP_ItemActor_HealingHoT_Medium.BP_ItemActor_HealingHoT_Medium_C",
        Weight: 0.2,
        MaxStackCount: 3,
        ItemCategory: 2,
        Purpose: 3,
        EquipTimeSeconds: 0.2,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        Healing: 50.0,
        OverTime: true,
        DurationSeconds: 10.0,
        HoldDurationSeconds: 1.5,
        StabilizeOnDbno: true,
        DbnoEffectDurationSeconds: 35.0,
        WalkOnPrimaryUse: true,
        BlockUseWhenBeingHealedOverTime: true,
        ArmorToRepair: null,
        RepairOverTime: null,
        RepairOverTimeConfig: null,
        StopWhenAtMax: null,
        BlockUseWhileStaminaRegenBlocked: null,
        Tags: ["Online.Release.Base"],
        DropTags: ["Item.Drop.Type.Consumable.Healing.Health", "Item.Drop.Tier.High"],
        DisplayTags: [],
        UndecodedEffectPaths: []);

    /// <summary>Improvised Bandage (<c>DA_Item_HealingHoT_Improvised</c>).</summary>
    public static ConsumableBatch2Entry ImprovisedBandage { get; } = new ConsumableBatch2Entry(
        AssetKey: "HealingHoT_Improvised",
        DataAssetPath: "/Game/Pioneer/Items/Consumables/HealingHoT_Improvised/DA_Item_HealingHoT_Improvised",
        ItemClass: "/Game/Pioneer/Items/Consumables/HealingHoT_Improvised/BP_Item_HealingHoT_Improvised.BP_Item_HealingHoT_Improvised_C",
        ItemActorClass: "/Game/Pioneer/Items/Consumables/HealingHoT_Improvised/BP_Actor_HealingHoT_Improvised.BP_Actor_HealingHoT_Improvised_C",
        Weight: 0.15,
        MaxStackCount: 5,
        ItemCategory: 2,
        Purpose: 3,
        EquipTimeSeconds: 0.2,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        Healing: 35.0,
        OverTime: true,
        DurationSeconds: 10.0,
        HoldDurationSeconds: 1.5,
        StabilizeOnDbno: true,
        DbnoEffectDurationSeconds: 20.0,
        WalkOnPrimaryUse: true,
        BlockUseWhenBeingHealedOverTime: true,
        ArmorToRepair: null,
        RepairOverTime: null,
        RepairOverTimeConfig: null,
        StopWhenAtMax: null,
        BlockUseWhileStaminaRegenBlocked: null,
        Tags: ["Online.Release.Base"],
        DropTags: ["Item.Drop.Tier.Mid", "Item.Drop.Type.Consumable.Healing.Health"],
        DisplayTags: ["UI.HUD.Throwable"],
        UndecodedEffectPaths: []);

    /// <summary>Health Pack / Vita Shot (<c>DA_Item_HealthPack_01</c>).</summary>
    public static ConsumableBatch2Entry HealthPack { get; } = new ConsumableBatch2Entry(
        AssetKey: "HealthPack_01",
        DataAssetPath: "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/HealthPack_01/DA_Item_HealthPack_01",
        ItemClass: "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/HealthPack_01/BP_Item_HealthPack_01.BP_Item_HealthPack_01_C",
        ItemActorClass: "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/HealthPack_01/BP_ItemActor_HealthPack_01.BP_ItemActor_HealthPack_01_C",
        Weight: 0.4,
        MaxStackCount: 3,
        ItemCategory: 2,
        Purpose: 3,
        EquipTimeSeconds: 0.2,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        Healing: 50.0,
        OverTime: null,
        DurationSeconds: null,
        HoldDurationSeconds: 4.0,
        StabilizeOnDbno: true,
        DbnoEffectDurationSeconds: 35.0,
        WalkOnPrimaryUse: true,
        BlockUseWhenBeingHealedOverTime: null,
        ArmorToRepair: null,
        RepairOverTime: null,
        RepairOverTimeConfig: null,
        StopWhenAtMax: null,
        BlockUseWhileStaminaRegenBlocked: null,
        Tags: ["Online.Release.Base"],
        DropTags: ["Item.Drop.Type.Consumable.Healing.Health", "Item.Drop.Tier.High"],
        DisplayTags: [],
        UndecodedEffectPaths: []);

    /// <summary>Armor Pack / Shield Recharger (<c>DA_Item_Armorpack</c>).</summary>
    public static ConsumableBatch2Entry ArmorPack { get; } = new ConsumableBatch2Entry(
        AssetKey: "ArmorPack",
        DataAssetPath: "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/ArmorPack/DA_Item_Armorpack",
        ItemClass: "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/ArmorPack/BP_Item_Armorpack.BP_Item_Armorpack_C",
        ItemActorClass: "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/ArmorPack/BP_ItemActor_Armorpack.BP_ItemActor_Armorpack_C",
        Weight: 0.2,
        MaxStackCount: 5,
        ItemCategory: 2,
        Purpose: 4,
        EquipTimeSeconds: 0.2,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        Healing: null,
        OverTime: null,
        DurationSeconds: null,
        HoldDurationSeconds: null,
        StabilizeOnDbno: null,
        DbnoEffectDurationSeconds: null,
        WalkOnPrimaryUse: null,
        BlockUseWhenBeingHealedOverTime: null,
        ArmorToRepair: null,
        RepairOverTime: null,
        RepairOverTimeConfig: null,
        StopWhenAtMax: false,
        BlockUseWhileStaminaRegenBlocked: null,
        Tags: ["Online.Release.Base"],
        DropTags: ["Item.Drop.Type.Consumable.Healing.Armor", "Item.Drop.Tier.High"],
        DisplayTags: [],
        UndecodedEffectPaths: []);

    /// <summary>Shield Over Time Pack (<c>DA_Item_Consumable_ShieldOverTimePack</c>).</summary>
    public static ConsumableBatch2Entry ShieldOverTimePack { get; } = new ConsumableBatch2Entry(
        AssetKey: "ShieldOverTimePack",
        DataAssetPath: "/Game/Pioneer/Items/Consumables/ShieldOverTimePack/DA_Item_Consumable_ShieldOverTimePack",
        ItemClass: "/Game/Pioneer/Items/Consumables/ShieldOverTimePack/BP_Item_Consumable_ShieldOverTimePack.BP_Item_Consumable_ShieldOverTimePack_C",
        ItemActorClass: "/Game/Pioneer/Items/Consumables/ShieldOverTimePack/BP_ItemActor_Consumable_ShieldOverTimePack.BP_ItemActor_Consumable_ShieldOverTimePack_C",
        Weight: 0.15,
        MaxStackCount: 5,
        ItemCategory: 2,
        Purpose: 4,
        EquipTimeSeconds: 0.2,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        Healing: null,
        OverTime: null,
        DurationSeconds: null,
        HoldDurationSeconds: 2.0,
        StabilizeOnDbno: null,
        DbnoEffectDurationSeconds: null,
        WalkOnPrimaryUse: null,
        BlockUseWhenBeingHealedOverTime: null,
        ArmorToRepair: 40.0,
        RepairOverTime: true,
        RepairOverTimeConfig: new ShieldOverTimeRepairConfig(
            ArmorPerSecond: 4.0,
            InitialExtraDelaySeconds: 0.0),
        StopWhenAtMax: false,
        BlockUseWhileStaminaRegenBlocked: null,
        Tags: ["Online.Release.Base"],
        DropTags: ["Item.Drop.Type.Consumable.Healing.Armor", "Item.Drop.Tier.Low"],
        DisplayTags: [],
        UndecodedEffectPaths: []);

    /// <summary>Apricot (<c>DA_Item_Consumable_Apricot</c>).</summary>
    public static ConsumableBatch2Entry Apricot { get; } = new ConsumableBatch2Entry(
        AssetKey: "Apricot",
        DataAssetPath: "/Game/Pioneer/Items/Consumables/Apricot/DA_Item_Consumable_Apricot",
        ItemClass: "/Game/Pioneer/Items/Consumables/Apricot/BP_Item_Consumable_Apricot.BP_Item_Consumable_Apricot_C",
        ItemActorClass: "/Game/Pioneer/Items/Consumables/Apricot/BP_Actor_Consumable_Apricot.BP_Actor_Consumable_Apricot_C",
        Weight: 0.2,
        MaxStackCount: 10,
        ItemCategory: 2,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        UnequipTimeToItemsSeconds: null,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        Healing: null,
        OverTime: null,
        DurationSeconds: null,
        HoldDurationSeconds: 1.0,
        StabilizeOnDbno: null,
        DbnoEffectDurationSeconds: null,
        WalkOnPrimaryUse: null,
        BlockUseWhenBeingHealedOverTime: null,
        ArmorToRepair: null,
        RepairOverTime: null,
        RepairOverTimeConfig: null,
        StopWhenAtMax: null,
        BlockUseWhileStaminaRegenBlocked: true,
        Tags: ["FE.Actors.RaiderDen.Item.Shelf.Fruit", "ItemSize.Small", "Online.Release.Base"],
        DropTags: ["Item.Drop.Category.Area.Nature", "Item.Drop.Tier.Low", "Item.Drop.Type.QuestItem", "Item.Drop.Type.Salvage.Trinket.Birdnest"],
        DisplayTags: ["UI.HUD.Throwable"],
        UndecodedEffectPaths: ["/Game/Pioneer/Items/Consumables/Apricot/GE_Consumable_Apricot"]);

    /// <summary>Lemon (<c>DA_Item_Consumable_Lemon</c>).</summary>
    public static ConsumableBatch2Entry Lemon { get; } = new ConsumableBatch2Entry(
        AssetKey: "Lemon",
        DataAssetPath: "/Game/Pioneer/Items/Consumables/Lemon/DA_Item_Consumable_Lemon",
        ItemClass: "/Game/Pioneer/Items/Consumables/Lemon/BP_Item_Consumable_Lemon.BP_Item_Consumable_Lemon_C",
        ItemActorClass: "/Game/Pioneer/Items/Consumables/Lemon/BP_Actor_Consumable_Lemon.BP_Actor_Consumable_Lemon_C",
        Weight: 0.2,
        MaxStackCount: 10,
        ItemCategory: 2,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        UnequipTimeToItemsSeconds: null,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        Healing: null,
        OverTime: null,
        DurationSeconds: null,
        HoldDurationSeconds: 1.0,
        StabilizeOnDbno: null,
        DbnoEffectDurationSeconds: null,
        WalkOnPrimaryUse: null,
        BlockUseWhenBeingHealedOverTime: null,
        ArmorToRepair: null,
        RepairOverTime: null,
        RepairOverTimeConfig: null,
        StopWhenAtMax: null,
        BlockUseWhileStaminaRegenBlocked: true,
        Tags: ["FE.Actors.RaiderDen.Item.Shelf.Fruit", "ItemSize.Small", "Online.Release.Base"],
        DropTags: ["Item.Drop.Category.Area.Nature", "Item.Drop.Tier.Low", "Item.Drop.Type.QuestItem", "Item.Drop.Type.Salvage.Trinket.Birdnest"],
        DisplayTags: ["UI.HUD.Throwable"],
        UndecodedEffectPaths: ["/Game/Pioneer/Items/Consumables/Lemon/GE_Consumable_Lemon"]);

    /// <summary>Olives (<c>DA_Item_Consumable_Olives</c>).</summary>
    public static ConsumableBatch2Entry Olives { get; } = new ConsumableBatch2Entry(
        AssetKey: "Olives",
        DataAssetPath: "/Game/Pioneer/Items/Consumables/Olives/DA_Item_Consumable_Olives",
        ItemClass: "/Game/Pioneer/Items/Consumables/Olives/BP_Item_Consumable_Olives.BP_Item_Consumable_Olives_C",
        ItemActorClass: "/Game/Pioneer/Items/Consumables/Olives/BP_Actor_Consumable_Olives.BP_Actor_Consumable_Olives_C",
        Weight: 0.2,
        MaxStackCount: 10,
        ItemCategory: 2,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        UnequipTimeToItemsSeconds: null,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        Healing: null,
        OverTime: null,
        DurationSeconds: null,
        HoldDurationSeconds: 1.0,
        StabilizeOnDbno: null,
        DbnoEffectDurationSeconds: null,
        WalkOnPrimaryUse: null,
        BlockUseWhenBeingHealedOverTime: null,
        ArmorToRepair: null,
        RepairOverTime: null,
        RepairOverTimeConfig: null,
        StopWhenAtMax: null,
        BlockUseWhileStaminaRegenBlocked: true,
        Tags: ["Online.Release.Base"],
        DropTags: ["Item.Drop.Category.Area.Nature", "Item.Drop.Tier.Low", "Item.Drop.Type.Salvage.Trinket.Birdnest"],
        DisplayTags: ["UI.HUD.Throwable"],
        UndecodedEffectPaths: ["/Game/Pioneer/Items/Consumables/Olives/GE_Consumable_Olives"]);

    /// <summary>Prickly Pear (<c>DA_Item_Consumable_PricklyPear</c>).</summary>
    public static ConsumableBatch2Entry PricklyPear { get; } = new ConsumableBatch2Entry(
        AssetKey: "PricklyPear",
        DataAssetPath: "/Game/Pioneer/Items/Consumables/PricklyPear/DA_Item_Consumable_PricklyPear",
        ItemClass: "/Game/Pioneer/Items/Consumables/PricklyPear/BP_Item_Consumable_PricklyPear.BP_Item_Consumable_PricklyPear_C",
        ItemActorClass: "/Game/Pioneer/Items/Consumables/PricklyPear/BP_Actor_Consumable_PricklyPear.BP_Actor_Consumable_PricklyPear_C",
        Weight: 0.2,
        MaxStackCount: 10,
        ItemCategory: 2,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        UnequipTimeToItemsSeconds: null,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        Healing: null,
        OverTime: null,
        DurationSeconds: null,
        HoldDurationSeconds: 1.0,
        StabilizeOnDbno: null,
        DbnoEffectDurationSeconds: null,
        WalkOnPrimaryUse: null,
        BlockUseWhenBeingHealedOverTime: null,
        ArmorToRepair: null,
        RepairOverTime: null,
        RepairOverTimeConfig: null,
        StopWhenAtMax: null,
        BlockUseWhileStaminaRegenBlocked: true,
        Tags: ["FE.Actors.RaiderDen.Item.Shelf.Fruit", "Online.Release.Base"],
        DropTags: ["Item.Drop.Category.Area.Nature", "Item.Drop.Tier.Low", "Item.Drop.Type.Salvage.Trinket.Birdnest"],
        DisplayTags: ["UI.HUD.Throwable"],
        UndecodedEffectPaths: ["/Game/Pioneer/Items/Consumables/PricklyPear/GE_Consumable_PricklyPear"]);

    /// <summary>All ten extracted consumable definitions in batch 2.</summary>
    public static ImmutableArray<ConsumableBatch2Entry> All { get; } =
    [
        BandageSmall,
        SterilizedBandageMedium,
        ImprovisedBandage,
        HealthPack,
        ArmorPack,
        ShieldOverTimePack,
        Apricot,
        Lemon,
        Olives,
        PricklyPear,
    ];
}
