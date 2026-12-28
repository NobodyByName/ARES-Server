namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted outpost furniture recipe unlock definition combining paired
/// <c>DA_OI_OutpostFurnitureRecipeUnlock_*</c>, <c>DA_Persistence_OutpostFurnitureRecipeUnlock_*</c>,
/// and <c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_*</c> assets.
/// Absent or undecoded fields and unresolved references remain <see langword="null"/>.
/// </summary>
public sealed record OutpostFurnitureRecipeUnlockBatchFifteenDefinition(
    string TechnicalName,
    string? OnlineItemPackagePath,
    int? DevelopmentAvailability,
    IReadOnlyList<string>? Tags,
    string PersistencePackagePath,
    string Identifier,
    int AssetId,
    string? UiMetaDataPackagePath,
    string? UnlockDescriptionKey,
    string? PersistenceDataAssetPath);

/// <summary>
/// Catalog of 9 outpost furniture recipe unlock entries covering all 25 extracted packages
/// (9 <c>DA_Persistence_OutpostFurnitureRecipeUnlock_*</c>,
/// 8 <c>DA_OI_OutpostFurnitureRecipeUnlock_*</c>,
/// 8 <c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_*</c>) sourced from
/// <c>next-batch-online-items-15.json</c>.
/// </summary>
public static class OnlineItemsOutpostFurnitureBatchFifteenCatalog
{
    public static IReadOnlyList<OutpostFurnitureRecipeUnlockBatchFifteenDefinition> Unlocks { get; } =
    [
        new(
            TechnicalName: "HOR_Chair_01_A",
            OnlineItemPackagePath: null,
            DevelopmentAvailability: null,
            Tags: null,
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/HOR_Chair_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_HOR_Chair_01_A",
            Identifier: "Online.Item.Unlock.OutpostFurniture.HOR_Chair_01_A",
            AssetId: -1974284995,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/HOR_Chair_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_HOR_Chair_01_A",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Hme_Stool_01_A",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Hme_Stool_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Hme_Stool_01_A",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Hme_Stool_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Hme_Stool_01_A",
            Identifier: "Online.Item.Unlock.OutpostFurniture.Hme_Stool_01_A",
            AssetId: 620589235,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Hme_Stool_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Hme_Stool_01_A",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "OfferingsConsole",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/OfferingsConsole/DA_OI_OutpostFurnitureRecipeUnlock_OfferingsConsole",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.3", "Item.Flag.Unique"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/OfferingsConsole/DA_Persistence_OutpostFurnitureRecipeUnlock_OfferingsConsole",
            Identifier: "Online.Item.Unlock.OutpostFurniture.OfferingsConsole",
            AssetId: -442893912,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/OfferingsConsole/DA_UIMetaData_OutpostFurnitureRecipeUnlock_OfferingsConsole",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "ProjectWinter_Table_01_A",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/ProjectWinter_Table_01_A/DA_OI_OutpostFurnitureRecipeUnlock_ProjectWinter_Table_01_A",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/ProjectWinter_Table_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_ProjectWinter_Table_01_A",
            Identifier: "Online.Item.Unlock.OutpostFurniture.ProjectWinter_Table_01_A",
            AssetId: -1662626162,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/ProjectWinter_Table_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_ProjectWinter_Table_01_A",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "RST_Table_01_A",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RST_Table_01_A/DA_OI_OutpostFurnitureRecipeUnlock_RST_Table_01_A",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RST_Table_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_RST_Table_01_A",
            Identifier: "Online.Item.Unlock.OutpostFurniture.RST_Table_01_A",
            AssetId: 1904262865,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RST_Table_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_RST_Table_01_A",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "RaiderDen_Bed_01",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RaiderDen_Bed_01/DA_OI_OutpostFurnitureRecipeUnlock_RaiderDen_Bed_01",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RaiderDen_Bed_01/DA_Persistence_OutpostFurnitureRecipeUnlock_RaiderDen_Bed_01",
            Identifier: "Online.Item.Unlock.OutpostFurniture.RaiderDen_Bed_01",
            AssetId: -1010109652,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RaiderDen_Bed_01/DA_UIMetaData_OutpostFurnitureRecipeUnlock_RaiderDen_Bed_01",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "RaiderDen_Bed_02",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RaiderDen_Bed_02/DA_OI_OutpostFurnitureRecipeUnlock_RaiderDen_Bed_02",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RaiderDen_Bed_02/DA_Persistence_OutpostFurnitureRecipeUnlock_RaiderDen_Bed_02",
            Identifier: "Online.Item.Unlock.OutpostFurniture.RaiderDen_Bed_02",
            AssetId: 2133830889,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RaiderDen_Bed_02/DA_UIMetaData_OutpostFurnitureRecipeUnlock_RaiderDen_Bed_02",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "RaiderDen_Bed_03",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RaiderDen_Bed_03/DA_OI_OutpostFurnitureRecipeUnlock_RaiderDen_Bed_03",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RaiderDen_Bed_03/DA_Persistence_OutpostFurnitureRecipeUnlock_RaiderDen_Bed_03",
            Identifier: "Online.Item.Unlock.OutpostFurniture.RaiderDen_Bed_03",
            AssetId: 290656301,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RaiderDen_Bed_03/DA_UIMetaData_OutpostFurnitureRecipeUnlock_RaiderDen_Bed_03",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "RaiderDen_Bed_04",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RaiderDen_Bed_04/DA_OI_OutpostFurnitureRecipeUnlock_RaiderDen_Bed_04",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/RaiderDen_Bed_04/DA_Persistence_OutpostFurnitureRecipeUnlock_RaiderDen_Bed_04",
            Identifier: "Online.Item.Unlock.OutpostFurniture.RaiderDen_Bed_04",
            AssetId: 487506596,
            UiMetaDataPackagePath: null,
            UnlockDescriptionKey: null,
            PersistenceDataAssetPath: null),
    ];

    public static IReadOnlyDictionary<string, OutpostFurnitureRecipeUnlockBatchFifteenDefinition> ByTechnicalName { get; } =
        Unlocks.ToDictionary(unlock => unlock.TechnicalName, StringComparer.Ordinal);
}
