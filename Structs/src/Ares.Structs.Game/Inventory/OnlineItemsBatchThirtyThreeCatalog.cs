using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked persistence data asset (<c>DA_Persistence_Unlock_*</c>) in online items batch 33.
/// </summary>
public sealed record OnlineItemBatchThirtyThreePersistenceDefinition(
    string Name,
    string PackagePath,
    string ClassImport,
    long SerialSize,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked online item unlock asset (<c>DA_OI_Unlock_*</c>) in online items batch 33.
/// Unresolved <c>PersistenceDataAsset</c> references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record OnlineItemBatchThirtyThreeItemDefinition(
    string Name,
    string PackagePath,
    string ClassImport,
    long SerialSize,
    int? PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked UI unlock metadata asset (<c>DA_UIMetaData_Unlock_*</c>) in online items batch 33.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> paths, and empty <c>Source</c> strings remain <see langword="null"/>.
/// </summary>
public sealed record OnlineItemBatchThirtyThreeUiMetaDataDefinition(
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
    string? UnlockDescriptionKey,
    string? UnlockDescriptionSource);

/// <summary>
/// Catalog of the 25 extracted online unlock assets (9 UI metadata + 8 persistence + 8 online items)
/// sourced from <c>next-batch-online-items-33.json</c>.
/// </summary>
public static class OnlineItemsBatchThirtyThreeCatalog
{
    /// <summary>All 8 extracted <c>DA_Persistence_Unlock_*</c> definitions.</summary>
    public static ImmutableArray<OnlineItemBatchThirtyThreePersistenceDefinition> PersistenceAssets { get; } =
    [
        new(
            Name: "DA_Persistence_Unlock_CraftPaddedStock",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftPaddedStock/DA_Persistence_Unlock_CraftPaddedStock",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.CraftPaddedStock",
            AssetId: -1579789796),
        new(
            Name: "DA_Persistence_Unlock_CraftOsprey",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftOsprey/DA_Persistence_Unlock_CraftOsprey",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.CraftOsprey",
            AssetId: -416709269),
        new(
            Name: "DA_Persistence_Unlock_CraftMuzzleBrakeIII",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftMuzzleBrakeIII/DA_Persistence_Unlock_CraftMuzzleBrakeIII",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.CraftMuzzleBrakeIII",
            AssetId: -365144095),
        new(
            Name: "DA_Persistence_Unlock_CraftMuzzleBrakeII",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftMuzzleBrakeII/DA_Persistence_Unlock_CraftMuzzleBrakeII",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.CraftMuzzleBrakeII",
            AssetId: -157133671),
        new(
            Name: "DA_Persistence_Unlock_CraftModComponents",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftModComponents/DA_Persistence_Unlock_CraftModComponents",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.CraftModComponents",
            AssetId: 95601247),
        new(
            Name: "DA_Persistence_Unlock_CraftMediumGunParts",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftMediumGunParts/DA_Persistence_Unlock_CraftMediumGunParts",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.CraftMediumGunParts",
            AssetId: 756742443),
        new(
            Name: "DA_Persistence_Unlock_CraftLureGrenade",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftLureGrenade/DA_Persistence_Unlock_CraftLureGrenade",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.CraftLureGrenade",
            AssetId: -801495741),
        new(
            Name: "DA_Persistence_Unlock_CraftLootingAgumentT3DBNO",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftLootingAgumentT3DBNO/DA_Persistence_Unlock_CraftLootingAgumentT3DBNO",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.CraftLootingAgumentT3DBNO",
            AssetId: 2012717296),
    ];

    /// <summary>All 8 extracted <c>DA_OI_Unlock_*</c> definitions.</summary>
    public static ImmutableArray<OnlineItemBatchThirtyThreeItemDefinition> OnlineItemAssets { get; } =
    [
        new(
            Name: "DA_OI_Unlock_CraftPaddedStock",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftPaddedStock/DA_OI_Unlock_CraftPaddedStock",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 43,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_Unlock_CraftOsprey",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftOsprey/DA_OI_Unlock_CraftOsprey",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 43,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_Unlock_CraftMuzzleBrakeIII",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftMuzzleBrakeIII/DA_OI_Unlock_CraftMuzzleBrakeIII",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 43,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_Unlock_CraftMuzzleBrakeII",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftMuzzleBrakeII/DA_OI_Unlock_CraftMuzzleBrakeII",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 43,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_Unlock_CraftModComponents",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftModComponents/DA_OI_Unlock_CraftModComponents",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 43,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_Unlock_CraftMediumGunParts",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftMediumGunParts/DA_OI_Unlock_CraftMediumGunParts",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 43,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_Unlock_CraftLureGrenade",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftLureGrenade/DA_OI_Unlock_CraftLureGrenade",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 43,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_Unlock_CraftLootingAgumentT3DBNO",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftLootingAgumentT3DBNO/DA_OI_Unlock_CraftLootingAgumentT3DBNO",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 43,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"],
            DevelopmentAvailability: 2),
    ];

    /// <summary>All 9 extracted <c>DA_UIMetaData_Unlock_*</c> definitions.</summary>
    public static ImmutableArray<OnlineItemBatchThirtyThreeUiMetaDataDefinition> UiMetaDataAssets { get; } =
    [
        new(
            Name: "DA_UIMetaData_Unlock_CraftPaddedStock",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftPaddedStock/DA_UIMetaData_Unlock_CraftPaddedStock",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 57,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_Unlock_CraftOsprey",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftOsprey/DA_UIMetaData_Unlock_CraftOsprey",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 57,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_Unlock_CraftMuzzleBrakeIII",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftMuzzleBrakeIII/DA_UIMetaData_Unlock_CraftMuzzleBrakeIII",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 57,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_Unlock_CraftMuzzleBrakeII",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftMuzzleBrakeII/DA_UIMetaData_Unlock_CraftMuzzleBrakeII",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 57,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_Unlock_CraftModComponents",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftModComponents/DA_UIMetaData_Unlock_CraftModComponents",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 57,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_Unlock_CraftMediumGunParts",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftMediumGunParts/DA_UIMetaData_Unlock_CraftMediumGunParts",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 57,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_Unlock_CraftLureGrenade",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftLureGrenade/DA_UIMetaData_Unlock_CraftLureGrenade",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 57,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_Unlock_CraftLootingAgumentT3DBNO",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftLootingAgumentT3DBNO/DA_UIMetaData_Unlock_CraftLootingAgumentT3DBNO",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 57,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_Unlock_CraftLightweightStock",
            PackagePath: "/Game/Pioneer/Online/Items/Unlocks/CraftLightweightStock/DA_UIMetaData_Unlock_CraftLightweightStock",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 57,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
            UnlockDescriptionSource: null),
    ];
}
