namespace Ares.Structs.Game.Inventory;

/// <summary>
/// A decoded gameplay effect attached to a consumable (<c>GE_*</c>), captured from the game archives.
/// </summary>
/// <param name="EffectClass">Object path of the gameplay effect class.</param>
/// <param name="DurationPolicy">Duration policy (<c>Instant</c> or <c>HasDuration</c>).</param>
/// <param name="DurationSeconds">Duration in seconds, or <see langword="null"/> for instant effects.</param>
/// <param name="PeriodSeconds">Seconds between periodic executions.</param>
/// <param name="ExecutePeriodicOnApplication">Whether the effect fires immediately upon application.</param>
/// <param name="Attribute">Target attribute modified by the effect (for example, <c>Stamina</c>).</param>
/// <param name="Operation">Modifier operation (for example, <c>AddBase</c>).</param>
/// <param name="Coefficient">Magnitude coefficient applied per execution.</param>
public sealed record ConsumableEffectDefinition(
    string EffectClass,
    string DurationPolicy,
    double? DurationSeconds,
    double PeriodSeconds,
    bool ExecutePeriodicOnApplication,
    string Attribute,
    string Operation,
    double Coefficient);

/// <summary>
/// Extracted catalog entry for a healing, stamina, or revival consumable from <c>DA_Item_*</c>, <c>BP_Item_*</c>, and
/// decoded <c>GE_*</c> assets. Any property not present or not decodable in the current extraction is explicitly
/// <see langword="null"/>.
/// </summary>
/// <param name="AssetKey">Folder/identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset (<c>DA_Item_*</c>).</param>
/// <param name="ItemClass">Full class path of the item blueprint (<c>BP_Item_*</c>).</param>
/// <param name="ItemActorClass">Full class path of the item actor blueprint (<c>BP_ItemActor_*</c> / <c>BP_Actor_*</c>).</param>
/// <param name="Weight">Item weight from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="MaxStackCount">Maximum stack count from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="EquipTimeSeconds">Equip time in seconds from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="UnequipTimeSeconds">Unequip time in seconds from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="UnequipTimeToItemsSeconds">Unequip-to-items time in seconds from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="HoldDurationSeconds">Hold duration in seconds from <c>BP_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="DurabilityConsumedPerSecond">Durability drained per second while in use, or <see langword="null"/> when omitted.</param>
/// <param name="CanDrop">Whether the item can be dropped, or <see langword="null"/> when defaulted/omitted.</param>
/// <param name="ConsumedOnUse">Whether primary use consumes one item, or <see langword="null"/> when omitted.</param>
/// <param name="ConsumedOnUseSecondary">Whether secondary use consumes one item, or <see langword="null"/> when omitted.</param>
/// <param name="DestroyWhenConsumed">Whether the item is destroyed when depleted, or <see langword="null"/> when omitted.</param>
/// <param name="NonTransferable">Whether the item is non-transferable, or <see langword="null"/> when omitted.</param>
/// <param name="StopWhenAtMax">Whether use is blocked when the target attribute is full, or <see langword="null"/> when omitted.</param>
/// <param name="BlockUseWhileStaminaRegenBlocked">Whether use is blocked while stamina regeneration is suppressed, or <see langword="null"/> when omitted.</param>
/// <param name="ReleaseTag">Release tag from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="DropTags">Drop tags from <c>DA_Item_*</c>.</param>
/// <param name="DisplayTags">HUD display tags from <c>DA_Item_*</c>.</param>
/// <param name="Effects">Decoded gameplay effects (<c>GE_*</c>), or <see langword="null"/> when none were decoded.</param>
/// <param name="UndecodedEffectPaths">Package paths of <c>GE_*</c> assets whose base class could not be decoded.</param>
public sealed record ConsumableCatalogEntry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string ItemActorClass,
    double? Weight,
    int? MaxStackCount,
    double? EquipTimeSeconds,
    double? UnequipTimeSeconds,
    double? UnequipTimeToItemsSeconds,
    double? HoldDurationSeconds,
    double? DurabilityConsumedPerSecond,
    bool? CanDrop,
    bool? ConsumedOnUse,
    bool? ConsumedOnUseSecondary,
    bool? DestroyWhenConsumed,
    bool? NonTransferable,
    bool? StopWhenAtMax,
    bool? BlockUseWhileStaminaRegenBlocked,
    string? ReleaseTag,
    IReadOnlyList<string> DropTags,
    IReadOnlyList<string> DisplayTags,
    IReadOnlyList<ConsumableEffectDefinition>? Effects,
    IReadOnlyList<string> UndecodedEffectPaths);

/// <summary>
/// Verified catalog definitions for extracted healing, stamina, and revival consumables (batch 1).
/// </summary>
public static class ConsumablesCatalog
{
    /// <summary>Adrenaline Shot (<c>DA_Item_AdrenalinShot</c>).</summary>
    public static ConsumableCatalogEntry AdrenalinShot { get; } = new ConsumableCatalogEntry(
        AssetKey: "AdrenalinShot",
        DataAssetPath: "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/AdrenalinShot/DA_Item_AdrenalinShot",
        ItemClass: "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/AdrenalinShot/BP_Item_AdrenalinShot.BP_Item_AdrenalinShot_C",
        ItemActorClass: "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/AdrenalinShot/BP_ItemActor_AdrenalinShot.BP_ItemActor_AdrenalinShot_C",
        Weight: 0.2,
        MaxStackCount: 5,
        EquipTimeSeconds: 0.2,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        HoldDurationSeconds: 1.0,
        DurabilityConsumedPerSecond: null,
        CanDrop: null,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        DestroyWhenConsumed: null,
        NonTransferable: null,
        StopWhenAtMax: false,
        BlockUseWhileStaminaRegenBlocked: true,
        ReleaseTag: "Online.Release.Base",
        DropTags: ["Item.Drop.Type.Consumable.Healing.Stamina", "Item.Drop.Tier.Low"],
        DisplayTags: [],
        Effects:
        [
            new ConsumableEffectDefinition(
                EffectClass: "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/AdrenalinShot/GE_AdrenalinShot_InitialRegen.GE_AdrenalinShot_InitialRegen_C",
                DurationPolicy: "Instant",
                DurationSeconds: null,
                PeriodSeconds: 0.1,
                ExecutePeriodicOnApplication: true,
                Attribute: "Stamina",
                Operation: "AddBase",
                Coefficient: 150.0),
            new ConsumableEffectDefinition(
                EffectClass: "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/AdrenalinShot/GE_AdrenalinShot.GE_AdrenalinShot_C",
                DurationPolicy: "HasDuration",
                DurationSeconds: 10.0,
                PeriodSeconds: 0.1,
                ExecutePeriodicOnApplication: true,
                Attribute: "Stamina",
                Operation: "AddBase",
                Coefficient: 0.5),
        ],
        UndecodedEffectPaths: []);

    /// <summary>Agave Juice (<c>DA_Item_Consumable_AgaveJuice</c>).</summary>
    public static ConsumableCatalogEntry AgaveJuice { get; } = new ConsumableCatalogEntry(
        AssetKey: "AgaveJuice",
        DataAssetPath: "/Game/Pioneer/Items/Consumables/AgaveJuice/DA_Item_Consumable_AgaveJuice",
        ItemClass: "/Game/Pioneer/Items/Consumables/AgaveJuice/BP_Item_Consumable_AgaveJuice.BP_Item_Consumable_AgaveJuice_C",
        ItemActorClass: "/Game/Pioneer/Items/Consumables/AgaveJuice/BP_Actor_Consumable_AgaveJuice.BP_Actor_Consumable_AgaveJuice_C",
        Weight: 0.2,
        MaxStackCount: 5,
        EquipTimeSeconds: 0.2,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        HoldDurationSeconds: null,
        DurabilityConsumedPerSecond: null,
        CanDrop: false,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        DestroyWhenConsumed: null,
        NonTransferable: null,
        StopWhenAtMax: false,
        BlockUseWhileStaminaRegenBlocked: true,
        ReleaseTag: "Online.Release.Base",
        DropTags: ["Item.Drop.Type.Consumable.Healing"],
        DisplayTags: [],
        Effects:
        [
            new ConsumableEffectDefinition(
                EffectClass: "/Game/Pioneer/Items/Consumables/AgaveJuice/GE_Consumable_AgaveJuice_StaminaRegen.GE_Consumable_AgaveJuice_StaminaRegen_C",
                DurationPolicy: "HasDuration",
                DurationSeconds: 12.5,
                PeriodSeconds: 0.2,
                ExecutePeriodicOnApplication: true,
                Attribute: "Stamina",
                Operation: "AddBase",
                Coefficient: 0.8),
        ],
        UndecodedEffectPaths: ["/Game/Pioneer/Items/Consumables/AgaveJuice/GE_Consumable_AgaveJuice"]);

    /// <summary>Fruit Mix (<c>DA_Item_Consumable_FruitMix</c>).</summary>
    public static ConsumableCatalogEntry FruitMix { get; } = new ConsumableCatalogEntry(
        AssetKey: "FruitMix",
        DataAssetPath: "/Game/Pioneer/Items/Consumables/FruitMix/DA_Item_Consumable_FruitMix",
        ItemClass: "/Game/Pioneer/Items/Consumables/FruitMix/BP_Item_Consumable_FruitMix.BP_Item_Consumable_FruitMix_C",
        ItemActorClass: "/Game/Pioneer/Items/Consumables/FruitMix/BP_Actor_Consumable_FruitMix.BP_Actor_Consumable_FruitMix_C",
        Weight: 0.3,
        MaxStackCount: 5,
        EquipTimeSeconds: 0.2,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        HoldDurationSeconds: null,
        DurabilityConsumedPerSecond: null,
        CanDrop: false,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        DestroyWhenConsumed: null,
        NonTransferable: null,
        StopWhenAtMax: false,
        BlockUseWhileStaminaRegenBlocked: true,
        ReleaseTag: "Online.Release.Base",
        DropTags: ["Item.Drop.Type.Consumable.Healing"],
        DisplayTags: [],
        Effects: null,
        UndecodedEffectPaths: ["/Game/Pioneer/Items/Consumables/FruitMix/GE_Consumable_FruitMix"]);

    /// <summary>Vita Spray (<c>DA_Item_HealthSpray</c>).</summary>
    public static ConsumableCatalogEntry VitaSpray { get; } = new ConsumableCatalogEntry(
        AssetKey: "VitaSpray_01",
        DataAssetPath: "/Game/Pioneer/Items/Consumables/VitaSpray_01/DA_Item_HealthSpray",
        ItemClass: "/Game/Pioneer/Items/Consumables/VitaSpray_01/BP_Item_HealthSpray.BP_Item_HealthSpray_C",
        ItemActorClass: "/Game/Pioneer/Items/Consumables/VitaSpray_01/BP_Actor_HealthSpray.BP_Actor_HealthSpray_C",
        Weight: 1.0,
        MaxStackCount: null,
        EquipTimeSeconds: 0.2,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        HoldDurationSeconds: null,
        DurabilityConsumedPerSecond: 0.066,
        CanDrop: null,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        DestroyWhenConsumed: false,
        NonTransferable: null,
        StopWhenAtMax: null,
        BlockUseWhileStaminaRegenBlocked: null,
        ReleaseTag: "Online.Release.Base",
        DropTags: ["Item.Drop.Type.Consumable.Healing.Health"],
        DisplayTags: ["UI.HUD.Durability"],
        Effects: null,
        UndecodedEffectPaths: []);

    /// <summary>Defibrillator (<c>DA_Item_Defibrillator</c>).</summary>
    public static ConsumableCatalogEntry Defibrillator { get; } = new ConsumableCatalogEntry(
        AssetKey: "Defib",
        DataAssetPath: "/Game/Pioneer/Items/Consumables/Defib/DA_Item_Defibrillator",
        ItemClass: "/Game/Pioneer/Items/Consumables/Defib/BP_Item_Defibrillator.BP_Item_Defibrillator_C",
        ItemActorClass: "/Game/Pioneer/Items/Consumables/Defib/BP_ItemActor_Defibrillator.BP_ItemActor_Defibrillator_C",
        Weight: 0.75,
        MaxStackCount: 3,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        UnequipTimeToItemsSeconds: null,
        HoldDurationSeconds: 1.5,
        DurabilityConsumedPerSecond: null,
        CanDrop: null,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        DestroyWhenConsumed: null,
        NonTransferable: null,
        StopWhenAtMax: null,
        BlockUseWhileStaminaRegenBlocked: null,
        ReleaseTag: "Online.Release.Base",
        DropTags: ["Item.Drop.Type.Consumable.Healing.Health", "Item.Drop.Tier.High"],
        DisplayTags: [],
        Effects: null,
        UndecodedEffectPaths: []);

    /// <summary>Integrated Defibrillator (<c>DA_Item_IntegratedDefibrillator</c>).</summary>
    public static ConsumableCatalogEntry IntegratedDefibrillator { get; } = new ConsumableCatalogEntry(
        AssetKey: "IntegratedDefibrilator",
        DataAssetPath: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedDefibrilator/DA_Item_IntegratedDefibrillator",
        ItemClass: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedDefibrilator/BP_Item_IntegratedDefibrillator.BP_Item_IntegratedDefibrillator_C",
        ItemActorClass: "/Game/Pioneer/Items/Augment/Shared/IntegratedItems/IntegratedDefibrilator/BP_ItemActor_IntegratedDefibrillator.BP_ItemActor_IntegratedDefibrillator_C",
        Weight: null,
        MaxStackCount: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        UnequipTimeToItemsSeconds: null,
        HoldDurationSeconds: 1.5,
        DurabilityConsumedPerSecond: null,
        CanDrop: false,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        DestroyWhenConsumed: null,
        NonTransferable: true,
        StopWhenAtMax: null,
        BlockUseWhileStaminaRegenBlocked: null,
        ReleaseTag: "Online.Release.1.13",
        DropTags: [],
        DisplayTags: [],
        Effects: null,
        UndecodedEffectPaths: []);

    /// <summary>All six extracted consumables in this catalog batch.</summary>
    public static IReadOnlyList<ConsumableCatalogEntry> All { get; } =
    [
        AdrenalinShot,
        AgaveJuice,
        FruitMix,
        VitaSpray,
        Defibrillator,
        IntegratedDefibrillator,
    ];
}
