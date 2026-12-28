using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked persistence data asset (<c>DA_Persistence_OutpostFurnitureRecipeUnlock_*</c>) in online items batch 9.
/// </summary>
public sealed record OnlineItemBatchNinePersistenceDefinition(
    string Name,
    string PackagePath,
    string ClassImport,
    long SerialSize,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked online item unlock asset (<c>DA_OI_OutpostFurnitureRecipeUnlock_*</c>) in online items batch 9.
/// Unresolved <c>PersistenceDataAsset</c> references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record OnlineItemBatchNineItemDefinition(
    string Name,
    string PackagePath,
    string ClassImport,
    long SerialSize,
    int? PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked UI unlock metadata asset (<c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_*</c>) in online items batch 9.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports and unresolved <c>PersistenceDataAsset</c> paths remain <see langword="null"/>.
/// </summary>
public sealed record OnlineItemBatchNineUiMetaDataDefinition(
    string Name,
    string PackagePath,
    string OuterClassImport,
    long OuterSerialSize,
    string? OuterProperties,
    string InnerExportName,
    string InnerClassImport,
    long InnerSerialSize,
    int? PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    string? UnlockDescriptionNamespace,
    string? UnlockDescriptionKey);

/// <summary>
/// Catalog of the 25 extracted online outpost furniture recipe unlock assets (9 persistence + 8 online items + 8 UI metadata)
/// sourced from <c>next-batch-online-items-9.json</c>.
/// </summary>
public static class OnlineItemsBatchNineCatalog
{
    /// <summary>All 9 extracted <c>DA_Persistence_OutpostFurnitureRecipeUnlock_*</c> definitions.</summary>
    public static ImmutableArray<OnlineItemBatchNinePersistenceDefinition> PersistenceAssets { get; } =
    [
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Chambers_Shelf_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Chambers_Shelf_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Chambers_Shelf_01_A",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Chambers_Shelf_01_A",
            AssetId: 570563805),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Chandelier_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Chandelier_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Chandelier_01_A",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Chandelier_01_A",
            AssetId: -1011734359),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_Chair_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Chair_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_Chair_01_A",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Cmr_Chair_01_A",
            AssetId: 439958094),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_Chair_03_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Chair_03_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_Chair_03_A",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Cmr_Chair_03_A",
            AssetId: -1246514915),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_CupboardCafe_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_CupboardCafe_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_CupboardCafe_01_A",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Cmr_CupboardCafe_01_A",
            AssetId: -151925308),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_LampCeiling_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_LampCeiling_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_LampCeiling_01_A",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Cmr_LampCeiling_01_A",
            AssetId: -994929265),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_Shelf_03_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Shelf_03_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_Shelf_03_A",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Cmr_Shelf_03_A",
            AssetId: 1809668450),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_Sofa_03_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Sofa_03_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_Sofa_03_A",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Cmr_Sofa_03_A",
            AssetId: 1748602439),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_Table_02_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Table_02_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Cmr_Table_02_A",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Cmr_Table_02_A",
            AssetId: -846971517),
    ];

    /// <summary>All 8 extracted <c>DA_OI_OutpostFurnitureRecipeUnlock_*</c> definitions.</summary>
    public static ImmutableArray<OnlineItemBatchNineItemDefinition> OnlineItemAssets { get; } =
    [
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Chandelier_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Chandelier_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Chandelier_01_A",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Cmr_Chair_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Chair_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Cmr_Chair_01_A",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Cmr_Chair_03_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Chair_03_A/DA_OI_OutpostFurnitureRecipeUnlock_Cmr_Chair_03_A",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Cmr_CupboardCafe_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_CupboardCafe_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Cmr_CupboardCafe_01_A",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Cmr_LampCeiling_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_LampCeiling_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Cmr_LampCeiling_01_A",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Cmr_Shelf_03_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Shelf_03_A/DA_OI_OutpostFurnitureRecipeUnlock_Cmr_Shelf_03_A",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Cmr_Sofa_03_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Sofa_03_A/DA_OI_OutpostFurnitureRecipeUnlock_Cmr_Sofa_03_A",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Cmr_Table_02_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Table_02_A/DA_OI_OutpostFurnitureRecipeUnlock_Cmr_Table_02_A",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
    ];

    /// <summary>All 8 extracted <c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_*</c> definitions.</summary>
    public static ImmutableArray<OnlineItemBatchNineUiMetaDataDefinition> UiMetaDataAssets { get; } =
    [
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Chambers_Shelf_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Chambers_Shelf_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Chambers_Shelf_01_A",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT"),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Chandelier_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Chandelier_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Chandelier_01_A",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT"),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_Chair_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Chair_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_Chair_01_A",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT"),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_Chair_03_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Chair_03_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_Chair_03_A",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT"),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_CupboardCafe_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_CupboardCafe_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_CupboardCafe_01_A",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT"),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_LampCeiling_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_LampCeiling_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_LampCeiling_01_A",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT"),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_Shelf_03_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Shelf_03_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_Shelf_03_A",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT"),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_Sofa_03_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Cmr_Sofa_03_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Cmr_Sofa_03_A",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT"),
    ];
}
