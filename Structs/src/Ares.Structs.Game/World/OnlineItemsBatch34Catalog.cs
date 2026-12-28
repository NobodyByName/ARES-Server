using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for an unlock item group extracted from <c>/Game/Pioneer/Online/Items/Unlocks/</c>
/// in batch 34. Unresolved <c>PersistenceDataAsset</c> import refs, undecoded outer <c>UIMetaDataAsset</c> exports,
/// absent companion packages, and empty localization <c>Source</c> strings are preserved explicitly as <see langword="null"/>.
/// </summary>
public sealed record OnlineItemBatch34Definition(
    string ItemKey,
    string OnlineItemPackage,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability,
    string? PersistencePackage,
    string? IdentifierTag,
    int? AssetId,
    string? UiMetaDataPackage,
    string? UiMetaDataOuterPayload,
    string? UnlockDescriptionTable,
    string? UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetRef);

/// <summary>
/// Verified online item unlock definitions (batch 34) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 33 exports (9 <c>DA_OI_*</c>, 8 <c>DA_Persistence_*</c>, 8 <c>DA_UIMetaData_*</c>).
/// </summary>
public static class OnlineItemsBatch34Catalog
{
    /// <summary><c>CraftCompensatorIII</c> unlock item group.</summary>
    public static OnlineItemBatch34Definition CraftCompensatorIII { get; } = new(
        ItemKey: "CraftCompensatorIII",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftCompensatorIII/DA_OI_Unlock_CraftCompensatorIII",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftCompensatorIII/DA_Persistence_Unlock_CraftCompensatorIII",
        IdentifierTag: "Online.Item.Unlock.CraftCompensatorIII",
        AssetId: -1822172140,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftCompensatorIII/DA_UIMetaData_Unlock_CraftCompensatorIII",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftComplexGunParts</c> unlock item group.</summary>
    public static OnlineItemBatch34Definition CraftComplexGunParts { get; } = new(
        ItemKey: "CraftComplexGunParts",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftComplexGunParts/DA_OI_Unlock_CraftComplexGunParts",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftComplexGunParts/DA_Persistence_Unlock_CraftComplexGunParts",
        IdentifierTag: "Online.Item.Unlock.CraftComplexGunParts",
        AssetId: 413288544,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftComplexGunParts/DA_UIMetaData_Unlock_CraftComplexGunParts",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftCrashPad</c> unlock item group.</summary>
    public static OnlineItemBatch34Definition CraftCrashPad { get; } = new(
        ItemKey: "CraftCrashPad",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftCrashPad/DA_OI_Unlock_CraftCrashPad",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.1.26"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftCrashPad/DA_Persistence_Unlock_CraftCrashPad",
        IdentifierTag: "Online.Item.Unlock.CraftCrashPad",
        AssetId: -1006059188,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftCrashPad/DA_UIMetaData_Unlock_CraftCrashPad",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftDefibrillator</c> unlock item group.</summary>
    public static OnlineItemBatch34Definition CraftDefibrillator { get; } = new(
        ItemKey: "CraftDefibrillator",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftDefibrillator/DA_OI_Unlock_CraftDefibrillator",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftDefibrillator/DA_Persistence_Unlock_CraftDefibrillator",
        IdentifierTag: "Online.Item.Unlock.CraftDefibrillator",
        AssetId: -588372902,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftDefibrillator/DA_UIMetaData_Unlock_CraftDefibrillator",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftDolabra</c> unlock item group.</summary>
    public static OnlineItemBatch34Definition CraftDolabra { get; } = new(
        ItemKey: "CraftDolabra",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftDolabra/DA_OI_Unlock_CraftDolabra",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.1.22"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftDolabra/DA_Persistence_Unlock_CraftDolabra",
        IdentifierTag: "Online.Item.Unlock.CraftDolabra",
        AssetId: -1022136874,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftDolabra/DA_UIMetaData_Unlock_CraftDolabra",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftDoorBlocker</c> unlock item group.</summary>
    public static OnlineItemBatch34Definition CraftDoorBlocker { get; } = new(
        ItemKey: "CraftDoorBlocker",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftDoorBlocker/DA_OI_Unlock_CraftDoorBlocker",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftDoorBlocker/DA_Persistence_Unlock_CraftDoorBlocker",
        IdentifierTag: "Online.Item.Unlock.CraftDoorBlocker",
        AssetId: 1700682331,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftDoorBlocker/DA_UIMetaData_Unlock_CraftDoorBlocker",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftEnergyAmmo</c> unlock item group.</summary>
    public static OnlineItemBatch34Definition CraftEnergyAmmo { get; } = new(
        ItemKey: "CraftEnergyAmmo",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftEnergyAmmo/DA_OI_Unlock_CraftEnergyAmmo",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftEnergyAmmo/DA_Persistence_Unlock_CraftEnergyAmmo",
        IdentifierTag: "Online.Item.Unlock.CraftEnergyAmmo",
        AssetId: 221116676,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftEnergyAmmo/DA_UIMetaData_Unlock_CraftEnergyAmmo",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftEqualizer</c> unlock item group.</summary>
    public static OnlineItemBatch34Definition CraftEqualizer { get; } = new(
        ItemKey: "CraftEqualizer",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftEqualizer/DA_OI_Unlock_CraftEqualizer",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftEqualizer/DA_Persistence_Unlock_CraftEqualizer",
        IdentifierTag: "Online.Item.Unlock.CraftEqualizer",
        AssetId: -242574218,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftEqualizer/DA_UIMetaData_Unlock_CraftEqualizer",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftExtendedBarrel</c> unlock item group.</summary>
    public static OnlineItemBatch34Definition CraftExtendedBarrel { get; } = new(
        ItemKey: "CraftExtendedBarrel",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedBarrel/DA_OI_Unlock_CraftExtendedBarrel",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: null,
        IdentifierTag: null,
        AssetId: null,
        UiMetaDataPackage: null,
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: null,
        UnlockDescriptionKey: null,
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary>All nine extracted unlock item groups in batch 34.</summary>
    public static ImmutableArray<OnlineItemBatch34Definition> All { get; } = [
        CraftCompensatorIII,
        CraftComplexGunParts,
        CraftCrashPad,
        CraftDefibrillator,
        CraftDolabra,
        CraftDoorBlocker,
        CraftEnergyAmmo,
        CraftEqualizer,
        CraftExtendedBarrel,
    ];
}
