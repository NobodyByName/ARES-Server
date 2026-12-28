using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for an unlock item group extracted from <c>/Game/Pioneer/Online/Items/Unlocks/</c>
/// in batch 37. Unresolved <c>PersistenceDataAsset</c> import refs, undecoded outer <c>UIMetaDataAsset</c> exports,
/// absent companion packages, and empty localization <c>Source</c> strings are preserved explicitly as <see langword="null"/>.
/// </summary>
public sealed record OnlineItemBatch37Definition(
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
/// Verified online item unlock definitions (batch 37) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 33 exports (9 <c>DA_OI_*</c>, 8 <c>DA_Persistence_*</c>, 8 <c>DA_UIMetaData_*</c>).
/// </summary>
public static class OnlineItemsBatch37Catalog
{
    /// <summary><c>CraftHullcracker</c> unlock item group.</summary>
    public static OnlineItemBatch37Definition CraftHullcracker { get; } = new(
        ItemKey: "CraftHullcracker",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftHullcracker/DA_OI_Unlock_CraftHullcracker",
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

    /// <summary><c>CraftHomingMissileGrenade</c> unlock item group.</summary>
    public static OnlineItemBatch37Definition CraftHomingMissileGrenade { get; } = new(
        ItemKey: "CraftHomingMissileGrenade",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftHomingMissileGrenade/DA_OI_Unlock_CraftHomingMissileGrenade",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftHomingMissileGrenade/DA_Persistence_Unlock_CraftHomingMissileGrenade",
        IdentifierTag: "Online.Item.Unlock.CraftHomingMissileGrenade",
        AssetId: 40017501,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftHomingMissileGrenade/DA_UIMetaData_Unlock_CraftHomingMissileGrenade",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftHeavyGunParts</c> unlock item group.</summary>
    public static OnlineItemBatch37Definition CraftHeavyGunParts { get; } = new(
        ItemKey: "CraftHeavyGunParts",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftHeavyGunParts/DA_OI_Unlock_CraftHeavyGunParts",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftHeavyGunParts/DA_Persistence_Unlock_CraftHeavyGunParts",
        IdentifierTag: "Online.Item.Unlock.CraftHeavyGunParts",
        AssetId: -964057226,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftHeavyGunParts/DA_UIMetaData_Unlock_CraftHeavyGunParts",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftHeavyFuzeGrenade</c> unlock item group.</summary>
    public static OnlineItemBatch37Definition CraftHeavyFuzeGrenade { get; } = new(
        ItemKey: "CraftHeavyFuzeGrenade",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftHeavyFuzeGrenade/DA_OI_Unlock_CraftHeavyFuzeGrenade",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftHeavyFuzeGrenade/DA_Persistence_Unlock_CraftHeavyFuzeGrenade",
        IdentifierTag: "Online.Item.Unlock.CraftHeavyFuzeGrenade",
        AssetId: -360306445,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftHeavyFuzeGrenade/DA_UIMetaData_Unlock_CraftHeavyFuzeGrenade",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftGreenGlowstick</c> unlock item group.</summary>
    public static OnlineItemBatch37Definition CraftGreenGlowstick { get; } = new(
        ItemKey: "CraftGreenGlowstick",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftGreenGlowstick/DA_OI_Unlock_CraftGreenGlowstick",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftGreenGlowstick/DA_Persistence_Unlock_CraftGreenGlowstick",
        IdentifierTag: "Online.Item.Unlock.CraftGreenGlowstick",
        AssetId: -1389069418,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftGreenGlowstick/DA_UIMetaData_Unlock_CraftGreenGlowstick",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftGasMine</c> unlock item group.</summary>
    public static OnlineItemBatch37Definition CraftGasMine { get; } = new(
        ItemKey: "CraftGasMine",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftGasMine/DA_OI_Unlock_CraftGasMine",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftGasMine/DA_Persistence_Unlock_CraftGasMine",
        IdentifierTag: "Online.Item.Unlock.CraftGasMine",
        AssetId: 614092262,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftGasMine/DA_UIMetaData_Unlock_CraftGasMine",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftGasGrenade</c> unlock item group.</summary>
    public static OnlineItemBatch37Definition CraftGasGrenade { get; } = new(
        ItemKey: "CraftGasGrenade",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftGasGrenade/DA_OI_Unlock_CraftGasGrenade",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftGasGrenade/DA_Persistence_Unlock_CraftGasGrenade",
        IdentifierTag: "Online.Item.Unlock.CraftGasGrenade",
        AssetId: 2020602195,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftGasGrenade/DA_UIMetaData_Unlock_CraftGasGrenade",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftFireworksBox</c> unlock item group.</summary>
    public static OnlineItemBatch37Definition CraftFireworksBox { get; } = new(
        ItemKey: "CraftFireworksBox",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftFireworksBox/DA_OI_Unlock_CraftFireworksBox",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.1.7"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftFireworksBox/DA_Persistence_Unlock_CraftFireworksBox",
        IdentifierTag: "Online.Item.Unlock.CraftFireworksBox",
        AssetId: 302973322,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftFireworksBox/DA_UIMetaData_Unlock_CraftFireworksBox",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary><c>CraftExtendedShotgunMagIII</c> unlock item group.</summary>
    public static OnlineItemBatch37Definition CraftExtendedShotgunMagIII { get; } = new(
        ItemKey: "CraftExtendedShotgunMagIII",
        OnlineItemPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedShotgunMagIII/DA_OI_Unlock_CraftExtendedShotgunMagIII",
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2,
        PersistencePackage: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedShotgunMagIII/DA_Persistence_Unlock_CraftExtendedShotgunMagIII",
        IdentifierTag: "Online.Item.Unlock.CraftExtendedShotgunMagIII",
        AssetId: -2025344611,
        UiMetaDataPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftExtendedShotgunMagIII/DA_UIMetaData_Unlock_CraftExtendedShotgunMagIII",
        UiMetaDataOuterPayload: null,
        UnlockDescriptionTable: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetRef: null);

    /// <summary>All nine extracted unlock item groups in batch 37.</summary>
    public static ImmutableArray<OnlineItemBatch37Definition> All { get; } = [
        CraftHullcracker,
        CraftHomingMissileGrenade,
        CraftHeavyGunParts,
        CraftHeavyFuzeGrenade,
        CraftGreenGlowstick,
        CraftGasMine,
        CraftGasGrenade,
        CraftFireworksBox,
        CraftExtendedShotgunMagIII,
    ];
}
