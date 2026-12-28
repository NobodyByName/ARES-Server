using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked persistence data asset (<c>DA_Persistence_OutpostFurnitureRecipeUnlock_*</c>) in online items batch 26.
/// </summary>
public sealed record OnlineItemBatchTwentySixPersistenceDefinition(
    string Name,
    string PackagePath,
    string ClassImport,
    long SerialSize,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked online item unlock asset (<c>DA_OI_OutpostFurnitureRecipeUnlock_*</c>) in online items batch 26.
/// Unresolved <c>PersistenceDataAsset</c> references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record OnlineItemBatchTwentySixItemDefinition(
    string Name,
    string PackagePath,
    string ClassImport,
    long SerialSize,
    int? PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked UI unlock metadata asset (<c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_*</c>) in online items batch 26.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> paths, and empty <c>Source</c> strings remain <see langword="null"/>.
/// </summary>
public sealed record OnlineItemBatchTwentySixUiMetaDataDefinition(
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
/// Catalog of the 25 extracted online outpost furniture recipe unlock assets (9 persistence + 8 online items + 8 UI metadata)
/// sourced from <c>next-batch-online-items-26.json</c>.
/// </summary>
public static class OnlineItemsBatchTwentySixCatalog
{
    /// <summary>All 9 extracted <c>DA_Persistence_OutpostFurnitureRecipeUnlock_*</c> definitions.</summary>
    public static ImmutableArray<OnlineItemBatchTwentySixPersistenceDefinition> PersistenceAssets { get; } =
    [
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Sofa_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Sofa_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Sofa_01_A",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Sofa_01_A",
            AssetId: 554938639),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_South_Forest_Bush_Holly_01_C",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/South_Forest_Bush_Holly_01_C/DA_Persistence_OutpostFurnitureRecipeUnlock_South_Forest_Bush_Holly_01_C",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.South_Forest_Bush_Holly_01_C",
            AssetId: -156488949),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Stash_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Stash_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Stash_01_A",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Stash_01_A",
            AssetId: -911629060),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Stash_01_B",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Stash_01_B/DA_Persistence_OutpostFurnitureRecipeUnlock_Stash_01_B",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Stash_01_B",
            AssetId: -982954724),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Stash_01_C",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Stash_01_C/DA_Persistence_OutpostFurnitureRecipeUnlock_Stash_01_C",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Stash_01_C",
            AssetId: 117617243),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Stash_01_D",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Stash_01_D/DA_Persistence_OutpostFurnitureRecipeUnlock_Stash_01_D",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Stash_01_D",
            AssetId: 1268275006),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_VenetianDresser_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/VenetianDresser_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_VenetianDresser_01_A",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.VenetianDresser_01_A",
            AssetId: 440089301),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Wardrobe_01_B",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wardrobe_01_B/DA_Persistence_OutpostFurnitureRecipeUnlock_Wardrobe_01_B",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Wardrobe_01_B",
            AssetId: -1675003090),
        new(
            Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Wardrobe_01_C",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wardrobe_01_C/DA_Persistence_OutpostFurnitureRecipeUnlock_Wardrobe_01_C",
            ClassImport: "ScriptImport:3a2e3362c240f94b",
            SerialSize: 24,
            IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Wardrobe_01_C",
            AssetId: -1897331861),
    ];

    /// <summary>All 8 extracted <c>DA_OI_OutpostFurnitureRecipeUnlock_*</c> definitions.</summary>
    public static ImmutableArray<OnlineItemBatchTwentySixItemDefinition> OnlineItemAssets { get; } =
    [
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_South_Forest_Bush_Holly_01_C",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/South_Forest_Bush_Holly_01_C/DA_OI_OutpostFurnitureRecipeUnlock_South_Forest_Bush_Holly_01_C",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Stash_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Stash_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Stash_01_A",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Stash_01_B",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Stash_01_B/DA_OI_OutpostFurnitureRecipeUnlock_Stash_01_B",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Stash_01_C",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Stash_01_C/DA_OI_OutpostFurnitureRecipeUnlock_Stash_01_C",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Stash_01_D",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Stash_01_D/DA_OI_OutpostFurnitureRecipeUnlock_Stash_01_D",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_VenetianDresser_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/VenetianDresser_01_A/DA_OI_OutpostFurnitureRecipeUnlock_VenetianDresser_01_A",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Wardrobe_01_B",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wardrobe_01_B/DA_OI_OutpostFurnitureRecipeUnlock_Wardrobe_01_B",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OI_OutpostFurnitureRecipeUnlock_Wardrobe_01_C",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wardrobe_01_C/DA_OI_OutpostFurnitureRecipeUnlock_Wardrobe_01_C",
            ClassImport: "ScriptImport:1a9fbe246dd25956",
            SerialSize: 51,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
    ];

    /// <summary>All 8 extracted <c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_*</c> definitions.</summary>
    public static ImmutableArray<OnlineItemBatchTwentySixUiMetaDataDefinition> UiMetaDataAssets { get; } =
    [
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Sofa_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Sofa_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Sofa_01_A",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_South_Forest_Bush_Holly_01_C",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/South_Forest_Bush_Holly_01_C/DA_UIMetaData_OutpostFurnitureRecipeUnlock_South_Forest_Bush_Holly_01_C",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Stash_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Stash_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Stash_01_A",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Stash_01_B",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Stash_01_B/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Stash_01_B",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Stash_01_C",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Stash_01_C/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Stash_01_C",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Stash_01_D",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Stash_01_D/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Stash_01_D",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_VenetianDresser_01_A",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/VenetianDresser_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_VenetianDresser_01_A",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null),
        new(
            Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wardrobe_01_B",
            PackagePath: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Wardrobe_01_B/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wardrobe_01_B",
            OuterClassImport: "ScriptImport:2b79c39079edd6b7",
            OuterSerialSize: 14,
            OuterProperties: null,
            InnerExportName: "UIUnlockMetaDataItem_0",
            InnerClassImport: "ScriptImport:25d483b14c588b7a",
            InnerSerialSize: 69,
            PersistenceDataAssetImport: -8,
            PersistenceDataAssetPath: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            UnlockDescriptionKey: "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT",
            UnlockDescriptionSource: null),
    ];
}
