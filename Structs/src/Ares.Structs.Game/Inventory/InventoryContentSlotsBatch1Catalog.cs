namespace Ares.Structs.Game.Inventory;

public sealed record InventoryContentSlotQueryBatch1(
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream,
    string AutoDescription);

public sealed record InventoryContentSlotBatch1Entry(
    string PackageName,
    string AssetPath,
    InventoryContentSlotQueryBatch1 AllowedItemsQuery,
    string? PersistenceDataAssetPath,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

public sealed record InventoryContentSlotPersistenceBatch1Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public static class InventoryContentSlotsBatch1Catalog
{
    public static InventoryContentSlotBatch1Entry ContentSlotAnyItem { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_AnyItem",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_AnyItem",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType"],
            QueryTokenStream: [0, 1, 1, 1, 0],
            AutoDescription: " ANY( Inventory.ItemType )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotArmorGeneric { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_Armor_Generic",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_Armor_Generic",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType.Armor"],
            QueryTokenStream: [0, 1, 1, 1, 0],
            AutoDescription: " ANY( Inventory.ItemType.Armor )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotArmorHeavy { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_Armor_Heavy",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_Armor_Heavy",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType.Armor.Heavy", "Inventory.ItemType.Armor.Light", "Inventory.ItemType.Armor.Medium"],
            QueryTokenStream: [0, 1, 1, 3, 0, 1, 2],
            AutoDescription: " ANY( Inventory.ItemType.Armor.Heavy,\n Inventory.ItemType.Armor.Light,\n Inventory.ItemType.Armor.Medium )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotArmorLight { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_Armor_Light",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_Armor_Light",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType.Armor.Light"],
            QueryTokenStream: [0, 1, 1, 1, 0],
            AutoDescription: " ANY( Inventory.ItemType.Armor.Light )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotArmorMedium { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_Armor_Medium",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_Armor_Medium",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType.Armor.Medium", "Inventory.ItemType.Armor.Light"],
            QueryTokenStream: [0, 1, 1, 2, 0, 1],
            AutoDescription: " ANY( Inventory.ItemType.Armor.Medium,\n Inventory.ItemType.Armor.Light )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotAugmentGeneric { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_Augment_Generic",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_Augment_Generic",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType.Augment"],
            QueryTokenStream: [0, 1, 1, 1, 0],
            AutoDescription: " ANY( Inventory.ItemType.Augment )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotAuxiliaryGrenade { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_Auxiliary_Grenade",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_Auxiliary_Grenade",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType.Throwable"],
            QueryTokenStream: [0, 1, 1, 1, 0],
            AutoDescription: " ANY( Inventory.ItemType.Throwable )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotAuxiliaryHealing { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_Auxiliary_Healing",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_Auxiliary_Healing",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType.Consumable"],
            QueryTokenStream: [0, 1, 1, 1, 0],
            AutoDescription: " ANY( Inventory.ItemType.Consumable )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotAuxiliaryTrinket { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_Auxiliary_Trinket",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_Auxiliary_Trinket",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType.Misc.Trinket"],
            QueryTokenStream: [0, 1, 1, 1, 0],
            AutoDescription: " ANY( Inventory.ItemType.Misc.Trinket )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotAuxiliaryUtility { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_Auxiliary_Utility",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_Auxiliary_Utility",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType.Deployable"],
            QueryTokenStream: [0, 1, 1, 1, 0],
            AutoDescription: " ANY( Inventory.ItemType.Deployable )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotBeltGeneric { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_Belt_Generic",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_Belt_Generic",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType.Consumable", "Inventory.ItemType.Deployable", "Inventory.ItemType.Throwable", "Inventory.ItemType.Gadget"],
            QueryTokenStream: [0, 1, 1, 4, 0, 1, 2, 3],
            AutoDescription: " ANY( Inventory.ItemType.Consumable,\n Inventory.ItemType.Deployable,\n Inventory.ItemType.Throwable,\n Inventory.ItemType.Gadget )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotFirearmGeneric { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_Firearm_Generic",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_Firearm_Generic",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType.Weapon.Firearm"],
            QueryTokenStream: [0, 1, 1, 1, 0],
            AutoDescription: " ANY( Inventory.ItemType.Weapon.Firearm )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotGadgetGeneric { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_Gadget_Generic",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_Gadget_Generic",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType.Gadget"],
            QueryTokenStream: [0, 1, 1, 1, 0],
            AutoDescription: " ANY( Inventory.ItemType.Gadget )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotMeleeWeaponGeneric { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_MeleeWeapon_Generic",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_MeleeWeapon_Generic",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType.Weapon.Melee"],
            QueryTokenStream: [0, 1, 1, 1, 0],
            AutoDescription: " ANY( Inventory.ItemType.Weapon.Melee )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotSafePocket { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_SafePocket",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_SafePocket",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType", "Inventory.ItemType.Armor", "Inventory.ItemType.Weapon"],
            QueryTokenStream: [0, 1, 5, 2, 1, 1, 0, 3, 2, 1, 2],
            AutoDescription: " ALL(  ANY( Inventory.ItemType ),\n  NONE( Inventory.ItemType.Armor,\n Inventory.ItemType.Weapon ) )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotBatch1Entry ContentSlotXLSafePocket { get; } = new(
        PackageName: "DA_Inventory_ContentSlot_XLSafePocket",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Inventory_ContentSlot_XLSafePocket",
        AllowedItemsQuery: new InventoryContentSlotQueryBatch1(
            TagDictionary: ["Inventory.ItemType"],
            QueryTokenStream: [0, 1, 5, 1, 1, 1, 0],
            AutoDescription: " ALL(  ANY( Inventory.ItemType ) )"),
        PersistenceDataAssetPath: null,
        Tags: ["Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static InventoryContentSlotPersistenceBatch1Entry PersistenceAnyItem { get; } = new(
        PackageName: "DA_Persistence_Inventory_ContentSlot_AnyItem",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Persistence_Inventory_ContentSlot_AnyItem",
        IdentifierTag: "Online.Item.Inventory.ContentSlot.Generic",
        AssetId: 1440007245);

    public static InventoryContentSlotPersistenceBatch1Entry PersistenceArmorGeneric { get; } = new(
        PackageName: "DA_Persistence_Inventory_ContentSlot_Armor_Generic",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Persistence_Inventory_ContentSlot_Armor_Generic",
        IdentifierTag: "Online.Item.Inventory.ContentSlot.Armor.Any",
        AssetId: -729631616);

    public static InventoryContentSlotPersistenceBatch1Entry PersistenceArmorHeavy { get; } = new(
        PackageName: "DA_Persistence_Inventory_ContentSlot_Armor_Heavy",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Persistence_Inventory_ContentSlot_Armor_Heavy",
        IdentifierTag: "Online.Item.Inventory.ContentSlot.Armor.Heavy",
        AssetId: 1185506783);

    public static InventoryContentSlotPersistenceBatch1Entry PersistenceArmorLight { get; } = new(
        PackageName: "DA_Persistence_Inventory_ContentSlot_Armor_Light",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Persistence_Inventory_ContentSlot_Armor_Light",
        IdentifierTag: "Online.Item.Inventory.ContentSlot.Armor.Light",
        AssetId: -1537698006);

    public static InventoryContentSlotPersistenceBatch1Entry PersistenceArmorMedium { get; } = new(
        PackageName: "DA_Persistence_Inventory_ContentSlot_Armor_Medium",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Persistence_Inventory_ContentSlot_Armor_Medium",
        IdentifierTag: "Online.Item.Inventory.ContentSlot.Armor.Medium",
        AssetId: 719434862);

    public static InventoryContentSlotPersistenceBatch1Entry PersistenceAugmentGeneric { get; } = new(
        PackageName: "DA_Persistence_Inventory_ContentSlot_Augment_Generic",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Persistence_Inventory_ContentSlot_Augment_Generic",
        IdentifierTag: "Online.Item.Inventory.ContentSlot.Augment",
        AssetId: -875777364);

    public static InventoryContentSlotPersistenceBatch1Entry PersistenceAuxiliaryGrenade { get; } = new(
        PackageName: "DA_Persistence_Inventory_ContentSlot_Auxiliary_Grenade",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Persistence_Inventory_ContentSlot_Auxiliary_Grenade",
        IdentifierTag: "Online.Item.Inventory.ContentSlot.Auxiliary.Grenade",
        AssetId: 662320250);

    public static InventoryContentSlotPersistenceBatch1Entry PersistenceAuxiliaryHealing { get; } = new(
        PackageName: "DA_Persistence_Inventory_ContentSlot_Auxiliary_Healing",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Persistence_Inventory_ContentSlot_Auxiliary_Healing",
        IdentifierTag: "Online.Item.Inventory.ContentSlot.Auxiliary.Healing",
        AssetId: 1251573558);

    public static InventoryContentSlotPersistenceBatch1Entry PersistenceAuxiliaryTrinket { get; } = new(
        PackageName: "DA_Persistence_Inventory_ContentSlot_Auxiliary_Trinket",
        AssetPath: "/Game/Pioneer/InventoryAssets/ContentSlots/DA_Persistence_Inventory_ContentSlot_Auxiliary_Trinket",
        IdentifierTag: "Online.Item.Inventory.ContentSlot.Auxiliary.Trinket",
        AssetId: -385059589);

    public static IReadOnlyList<InventoryContentSlotBatch1Entry> ContentSlotEntries { get; } =
    [
        ContentSlotAnyItem,
        ContentSlotArmorGeneric,
        ContentSlotArmorHeavy,
        ContentSlotArmorLight,
        ContentSlotArmorMedium,
        ContentSlotAugmentGeneric,
        ContentSlotAuxiliaryGrenade,
        ContentSlotAuxiliaryHealing,
        ContentSlotAuxiliaryTrinket,
        ContentSlotAuxiliaryUtility,
        ContentSlotBeltGeneric,
        ContentSlotFirearmGeneric,
        ContentSlotGadgetGeneric,
        ContentSlotMeleeWeaponGeneric,
        ContentSlotSafePocket,
        ContentSlotXLSafePocket,
    ];

    public static IReadOnlyList<InventoryContentSlotPersistenceBatch1Entry> PersistenceEntries { get; } =
    [
        PersistenceAnyItem,
        PersistenceArmorGeneric,
        PersistenceArmorHeavy,
        PersistenceArmorLight,
        PersistenceArmorMedium,
        PersistenceAugmentGeneric,
        PersistenceAuxiliaryGrenade,
        PersistenceAuxiliaryHealing,
        PersistenceAuxiliaryTrinket,
    ];
}
