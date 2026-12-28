namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted outpost furniture recipe unlock definition combining paired
/// <c>DA_OI_OutpostFurnitureRecipeUnlock_*</c>, <c>DA_Persistence_OutpostFurnitureRecipeUnlock_*</c>,
/// and <c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_*</c> assets.
/// Absent or undecoded fields, unresolved references, and empty source strings remain <see langword="null"/>.
/// </summary>
public sealed record OutpostFurnitureRecipeUnlockBatchTwentyFiveDefinition(
    string TechnicalName,
    string OnlineItemPackagePath,
    int DevelopmentAvailability,
    IReadOnlyList<string> Tags,
    string? PersistencePackagePath,
    string? Identifier,
    int? AssetId,
    string? UiMetaDataPackagePath,
    string? UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath);

/// <summary>
/// Catalog of 9 outpost furniture recipe unlock entries covering all 25 extracted packages
/// (9 <c>DA_OI_OutpostFurnitureRecipeUnlock_*</c>,
/// 8 <c>DA_Persistence_OutpostFurnitureRecipeUnlock_*</c>,
/// 8 <c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_*</c>) sourced from
/// <c>next-batch-online-items-25.json</c>.
/// </summary>
public static class OnlineItemsOutpostFurnitureBatchTwentyFiveCatalog
{
    public static IReadOnlyList<OutpostFurnitureRecipeUnlockBatchTwentyFiveDefinition> Unlocks { get; } =
    [
        new(
            TechnicalName: "SM_Res_Closet_01_A",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Res_Closet_01_A/DA_OI_OutpostFurnitureRecipeUnlock_SM_Res_Closet_01_A",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Res_Closet_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_SM_Res_Closet_01_A",
            Identifier: "Online.Item.Unlock.OutpostFurniture.SM_Res_Closet_01_A",
            AssetId: 359788982,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Res_Closet_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_SM_Res_Closet_01_A",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "SM_Res_TvUnit_01_A",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Res_TvUnit_01_A/DA_OI_OutpostFurnitureRecipeUnlock_SM_Res_TvUnit_01_A",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Res_TvUnit_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_SM_Res_TvUnit_01_A",
            Identifier: "Online.Item.Unlock.OutpostFurniture.SM_Res_TvUnit_01_A",
            AssetId: 874223046,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Res_TvUnit_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_SM_Res_TvUnit_01_A",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "SM_Rsr_Cabinet_M_02_X100cm_A",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Rsr_Cabinet_M_02_X100cm_A/DA_OI_OutpostFurnitureRecipeUnlock_SM_Rsr_Cabinet_M_02_X100cm_A",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Rsr_Cabinet_M_02_X100cm_A/DA_Persistence_OutpostFurnitureRecipeUnlock_SM_Rsr_Cabinet_M_02_X100cm_A",
            Identifier: "Online.Item.Unlock.OutpostFurniture.SM_Rsr_Cabinet_M_02_X100cm_A",
            AssetId: 641923779,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Rsr_Cabinet_M_02_X100cm_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_SM_Rsr_Cabinet_M_02_X100cm_A",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "SM_Rsr_Cabinet_M_02_X200cm_A",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Rsr_Cabinet_M_02_X200cm_A/DA_OI_OutpostFurnitureRecipeUnlock_SM_Rsr_Cabinet_M_02_X200cm_A",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Rsr_Cabinet_M_02_X200cm_A/DA_Persistence_OutpostFurnitureRecipeUnlock_SM_Rsr_Cabinet_M_02_X200cm_A",
            Identifier: "Online.Item.Unlock.OutpostFurniture.SM_Rsr_Cabinet_M_02_X200cm_A",
            AssetId: -1224610024,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Rsr_Cabinet_M_02_X200cm_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_SM_Rsr_Cabinet_M_02_X200cm_A",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "SM_Wrh_Desk_01_A",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Wrh_Desk_01_A/DA_OI_OutpostFurnitureRecipeUnlock_SM_Wrh_Desk_01_A",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Wrh_Desk_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_SM_Wrh_Desk_01_A",
            Identifier: "Online.Item.Unlock.OutpostFurniture.SM_Wrh_Desk_01_A",
            AssetId: 1612216954,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/SM_Wrh_Desk_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_SM_Wrh_Desk_01_A",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Sct_Chair_01_A",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Sct_Chair_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Sct_Chair_01_A",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Sct_Chair_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Sct_Chair_01_A",
            Identifier: "Online.Item.Unlock.OutpostFurniture.Sct_Chair_01_A",
            AssetId: 1539303283,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Sct_Chair_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Sct_Chair_01_A",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Shelves_02_A",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Shelves_02_A/DA_OI_OutpostFurnitureRecipeUnlock_Shelves_02_A",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Shelves_02_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Shelves_02_A",
            Identifier: "Online.Item.Unlock.OutpostFurniture.Shelves_02_A",
            AssetId: 1771952200,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Shelves_02_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Shelves_02_A",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Shelves_02_B",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Shelves_02_B/DA_OI_OutpostFurnitureRecipeUnlock_Shelves_02_B",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Shelves_02_B/DA_Persistence_OutpostFurnitureRecipeUnlock_Shelves_02_B",
            Identifier: "Online.Item.Unlock.OutpostFurniture.Shelves_02_B",
            AssetId: 2031776014,
            UiMetaDataPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Shelves_02_B/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Shelves_02_B",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
        new(
            TechnicalName: "Sofa_01_A",
            OnlineItemPackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Sofa_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Sofa_01_A",
            DevelopmentAvailability: 2,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            PersistencePackagePath: null,
            Identifier: null,
            AssetId: null,
            UiMetaDataPackagePath: null,
            UnlockDescriptionKey: null,
            UnlockDescriptionSource: null,
            PersistenceDataAssetPath: null),
    ];

    public static IReadOnlyDictionary<string, OutpostFurnitureRecipeUnlockBatchTwentyFiveDefinition> ByTechnicalName { get; } =
        Unlocks.ToDictionary(unlock => unlock.TechnicalName, StringComparer.Ordinal);
}
