using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for a consumable item group extracted from <c>/Game/Pioneer/Items/Consumables/</c>
/// in batch 1. Undecoded outer <c>UIMetaDataAsset</c> exports and absent companion packages are preserved
/// explicitly as <see langword="null"/>.
/// </summary>
public sealed record ItemConsumableBatchOneDefinition(
    string ItemKey,
    string PersistencePackage,
    string PersistenceAssetName,
    string IdentifierTag,
    int AssetId,
    string? UiMetaDataPackage,
    string? UiMetaDataOuterPayload,
    string? UiStatsMetaDataPackage,
    string? AnimationContainerPackage);

/// <summary>
/// Verified consumable item definitions (batch 1) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: all 36 remaining packages / 55 exports under <c>/Game/Pioneer/Items/Consumables/</c>
/// (18 <c>DA_Persistence_*</c>, 17 <c>DA_UIMetaData_*</c>, 1 <c>DA_Animation_Container_Bandage_02</c>).
/// </summary>
public static class ItemsConsumablesBatchOneCatalog
{
    /// <summary><c>Agave</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition Agave { get; } = new(
        ItemKey: "Agave",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/Agave/DA_Persistence_Consumable_Agave",
        PersistenceAssetName: "DA_Persistence_Consumable_Agave",
        IdentifierTag: "Online.Item.Gadget.Consumable.Consumable.Agave",
        AssetId: -127927282,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/Agave/DA_UIMetaData_Consumable_Agave",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>AgaveJuice</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition AgaveJuice { get; } = new(
        ItemKey: "AgaveJuice",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/AgaveJuice/DA_Persistence_Consumable_AgaveJuice",
        PersistenceAssetName: "DA_Persistence_Consumable_AgaveJuice",
        IdentifierTag: "Online.Item.Gadget.Consumable.AgaveJuice",
        AssetId: 1648154470,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/AgaveJuice/DA_UIMetaData_Consumable_AgaveJuice",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>Apricot</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition Apricot { get; } = new(
        ItemKey: "Apricot",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/Apricot/DA_Persistence_Consumable_Apricot",
        PersistenceAssetName: "DA_Persistence_Consumable_Apricot",
        IdentifierTag: "Online.Item.Gadget.Consumable.Consumable.Apricot",
        AssetId: 1219069540,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/Apricot/DA_UIMetaData_Consumable_Apricot",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>Bandage_01</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition Bandage01 { get; } = new(
        ItemKey: "Bandage_01",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/Bandage_01/DA_Persistence_HealingHoT_Small",
        PersistenceAssetName: "DA_Persistence_HealingHoT_Small",
        IdentifierTag: "Online.Item.Gadget.Consumable.Healing.HoT.Small",
        AssetId: 583877119,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/Bandage_01/DA_UIMetaData_HealingHoT_Small",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>Defib</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition Defib { get; } = new(
        ItemKey: "Defib",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/Defib/DA_Persistence_Defibrillator",
        PersistenceAssetName: "DA_Persistence_Defibrillator",
        IdentifierTag: "Online.Item.Gadget.Consumable.Defib",
        AssetId: -1688501435,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/Defib/DA_UIMetaData_Defibrillator",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: "/Game/Pioneer/Items/Consumables/Defib/DA_UIMetaData_Defib_Stats",
        AnimationContainerPackage: null);

    /// <summary><c>Flowers</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition Flowers { get; } = new(
        ItemKey: "Flowers",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/Flowers/DA_Persistence_Consumable_Flowers",
        PersistenceAssetName: "DA_Persistence_Consumable_Flowers",
        IdentifierTag: "Online.Item.Gadget.Consumable.Consumable.Flowers",
        AssetId: -931438121,
        UiMetaDataPackage: null,
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>FruitMix</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition FruitMix { get; } = new(
        ItemKey: "FruitMix",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/FruitMix/DA_Persistence_Consumable_FruitMix",
        PersistenceAssetName: "DA_Persistence_Consumable_FruitMix",
        IdentifierTag: "Online.Item.Gadget.Consumable.FruitMix",
        AssetId: 561161842,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/FruitMix/DA_UIMetaData_Consumable_FruitMix",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>HealingHoT_Improvised</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition HealingHoTImprovised { get; } = new(
        ItemKey: "HealingHoT_Improvised",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/HealingHoT_Improvised/DA_Persistence_HealingHoT_Improvised",
        PersistenceAssetName: "DA_Persistence_HealingHoT_Improvised",
        IdentifierTag: "Online.Item.Gadget.Consumable.HealingHoT_Improvised",
        AssetId: 1827408349,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/HealingHoT_Improvised/DA_UIMetaData_HealingHoT_Improvised",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>Lemon</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition Lemon { get; } = new(
        ItemKey: "Lemon",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/Lemon/DA_Persistence_Consumable_Lemon",
        PersistenceAssetName: "DA_Persistence_Consumable_Lemon",
        IdentifierTag: "Online.Item.Gadget.Consumable.Consumable.Lemon",
        AssetId: 599997416,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/Lemon/DA_UIMetaData_Consumable_Lemon",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>Moss</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition Moss { get; } = new(
        ItemKey: "Moss",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/Moss/DA_Persistence_Consumable_Moss",
        PersistenceAssetName: "DA_Persistence_Consumable_Moss",
        IdentifierTag: "Online.Item.Gadget.Consumable.Consumable.Moss",
        AssetId: 1146379657,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/Moss/DA_UIMetaData_Consumable_Moss",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>Mushroom</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition Mushroom { get; } = new(
        ItemKey: "Mushroom",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/Mushroom/DA_Persistence_Consumable_Mushroom",
        PersistenceAssetName: "DA_Persistence_Consumable_Mushroom",
        IdentifierTag: "Online.Item.Gadget.Consumable.Consumable.Mushroom",
        AssetId: -2014230306,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/Mushroom/DA_UIMetaData_Consumable_Mushroom",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>Olives</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition Olives { get; } = new(
        ItemKey: "Olives",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/Olives/DA_Persistence_Consumable_Olives",
        PersistenceAssetName: "DA_Persistence_Consumable_Olives",
        IdentifierTag: "Online.Item.Gadget.Consumable.Consumable.Olives",
        AssetId: -944742704,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/Olives/DA_UIMetaData_Consumable_Olives",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>PricklyPear</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition PricklyPear { get; } = new(
        ItemKey: "PricklyPear",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/PricklyPear/DA_Persistence_Consumable_PricklyPear",
        PersistenceAssetName: "DA_Persistence_Consumable_PricklyPear",
        IdentifierTag: "Online.Item.Gadget.Consumable.Consumable.PricklyPear",
        AssetId: 721769094,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/PricklyPear/DA_UIMetaData_Consumable_PricklyPear",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>Resin</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition Resin { get; } = new(
        ItemKey: "Resin",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/Resin/DA_Persistence_Consumable_Resin",
        PersistenceAssetName: "DA_Persistence_Consumable_Resin",
        IdentifierTag: "Online.Item.Gadget.Consumable.Consumable.Resin",
        AssetId: 1962618186,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/Resin/DA_UIMetaData_Consumable_Resin",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>ShieldOverTimePack</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition ShieldOverTimePack { get; } = new(
        ItemKey: "ShieldOverTimePack",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/ShieldOverTimePack/DA_Persistence_Consumable_ShieldOverTimePack",
        PersistenceAssetName: "DA_Persistence_Consumable_ShieldOverTimePack",
        IdentifierTag: "Online.Item.Gadget.Consumable.ShieldOverTimePack",
        AssetId: -34507507,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/ShieldOverTimePack/DA_UIMetaData_Consumable_ShieldOverTimePack",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>SonicLure</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition SonicLure { get; } = new(
        ItemKey: "SonicLure",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/SonicLure/DA_Persistence_SonicLure",
        PersistenceAssetName: "DA_Persistence_SonicLure",
        IdentifierTag: "Online.Item.Gadget.Consumable.PocketTrumpet",
        AssetId: 83535496,
        UiMetaDataPackage: null,
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary><c>SterilizedBandage_01</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition SterilizedBandage01 { get; } = new(
        ItemKey: "SterilizedBandage_01",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/SterilizedBandage_01/DA_Persistence_HealingHoT_Medium",
        PersistenceAssetName: "DA_Persistence_HealingHoT_Medium",
        IdentifierTag: "Online.Item.Gadget.Consumable.Healing.HoT.Medium",
        AssetId: 951468812,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/SterilizedBandage_01/DA_UIMetaData_HealingHoT_Medium",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: "/Game/Pioneer/Items/Consumables/SterilizedBandage_01/DA_Animation_Container_Bandage_02");

    /// <summary><c>VitaSpray_01</c> consumable item group.</summary>
    public static ItemConsumableBatchOneDefinition VitaSpray01 { get; } = new(
        ItemKey: "VitaSpray_01",
        PersistencePackage: "/Game/Pioneer/Items/Consumables/VitaSpray_01/DA_Persistence_HealthSpray",
        PersistenceAssetName: "DA_Persistence_HealthSpray",
        IdentifierTag: "Online.Item.Gadget.Consumable.HealthSpray",
        AssetId: 1795670982,
        UiMetaDataPackage: "/Game/Pioneer/Items/Consumables/VitaSpray_01/DA_UIMetaData_HealthSpray",
        UiMetaDataOuterPayload: null,
        UiStatsMetaDataPackage: null,
        AnimationContainerPackage: null);

    /// <summary>All eighteen extracted consumable item groups in batch 1.</summary>
    public static ImmutableArray<ItemConsumableBatchOneDefinition> All { get; } = [
        Agave,
        AgaveJuice,
        Apricot,
        Bandage01,
        Defib,
        Flowers,
        FruitMix,
        HealingHoTImprovised,
        Lemon,
        Moss,
        Mushroom,
        Olives,
        PricklyPear,
        Resin,
        ShieldOverTimePack,
        SonicLure,
        SterilizedBandage01,
        VitaSpray01,
    ];
}
