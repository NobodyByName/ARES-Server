using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_*</c> entry from <c>next-batch-online-items-5.json</c>.</summary>
public sealed record OnlineItemBatch5PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>DA_OI_*</c> entry from <c>next-batch-online-items-5.json</c>.</summary>
public sealed record OnlineItemBatch5ItemDefinition(
    string Name,
    string DataAssetPath,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>Cooked <c>DA_UIMetaData_*</c> entry from <c>next-batch-online-items-5.json</c>. Undecoded primary <c>UIMetaDataAsset</c> export and unresolved persistence ref remain <see langword="null"/>.</summary>
public sealed record OnlineItemBatch5UiMetaDataDefinition(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    string SubExportName,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    string? UnlockDescriptionNamespace,
    string? UnlockDescriptionKey,
    string? ItemNameNamespace,
    string? ItemNameKey,
    ImmutableArray<string> DisplayTags,
    string? IconPath,
    string? BigIconPath);

/// <summary>
/// Verified catalog of all 25 cooked assets in <c>next-batch-online-items-5.json</c>
/// (9 <c>DA_Persistence_*</c>, 7 <c>DA_OI_*</c>, 9 <c>DA_UIMetaData_*</c>).
/// Undecoded primary <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports and unresolved <c>PersistenceDataAsset</c> refs are explicitly <see langword="null"/>.
/// </summary>
public static class OnlineItemsBatch5Catalog
{
    /// <summary>All 9 persistence identifier definitions in batch 5.</summary>
    public static ImmutableArray<OnlineItemBatch5PersistenceDefinition> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Unlock_OutpostBaseTier", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostBaseTier/DA_Persistence_Unlock_OutpostBaseTier", "Online.Item.Unlock.OutpostBaseTier", 443603237),
        new("DA_Persistence_Unlock_OutpostCodexEntry", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostCodexEntry/DA_Persistence_Unlock_OutpostCodexEntry", "Online.Item.Unlock.OutpostCodexEntry", 207949804),
        new("DA_Persistence_Unlock_OutpostExtendedModules01", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostExtendedModules01/DA_Persistence_Unlock_OutpostExtendedModules01", "Online.Item.Unlock.OutpostExtendedModules01", -313266401),
        new("DA_Persistence_Unlock_OutpostStationUpgrades01", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostStationUpgrades01/DA_Persistence_Unlock_OutpostStationUpgrades01", "Online.Item.Unlock.OutpostStationUpgrades01", 1621309230),
        new("DA_Persistence_Unlock_OutpostStationUpgrades02", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostStationUpgrades02/DA_Persistence_Unlock_OutpostStationUpgrades02", "Online.Item.Unlock.OutpostStationUpgrades02", 723874917),
        new("DA_Persistence_Unlock_OutpostStationUpgrades03", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostStationUpgrades03/DA_Persistence_Unlock_OutpostStationUpgrades03", "Online.Item.Unlock.OutpostStationUpgrades03", 671743089),
        new("DA_Persistence_OutpostFurnitureRecipeUnlock_AlpineWardrobe_01", "/Game/Pioneer/Online/Items/Outpost/Unlocks/AlpineWardrobe_01/DA_Persistence_OutpostFurnitureRecipeUnlock_AlpineWardrobe_01", "Online.Item.Unlock.OutpostFurniture.AlpineWardrobe_01", -1467748431),
        new("DA_Persistence_OutpostFurnitureRecipeUnlock_AntiqueItalianSofa_01_A", "/Game/Pioneer/Online/Items/Outpost/Unlocks/AntiqueItalianSofa_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_AntiqueItalianSofa_01_A", "Online.Item.Unlock.OutpostFurniture.AntiqueItalianSofa_01_A", 1204046084),
        new("DA_Persistence_OutpostFurnitureRecipeUnlock_BarStool_01_A", "/Game/Pioneer/Online/Items/Outpost/Unlocks/BarStool_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_BarStool_01_A", "Online.Item.Unlock.OutpostFurniture.BarStool_01_A", -1539558176),
    ];

    /// <summary>All 7 online item definitions (<c>DA_OI_*</c>) in batch 5.</summary>
    public static ImmutableArray<OnlineItemBatch5ItemDefinition> OnlineItems { get; } =
    [
        new("DA_OI_Unlock_OutpostExtendedModules01", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostExtendedModules01/DA_OI_Unlock_OutpostExtendedModules01", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"], 2),
        new("DA_OI_Unlock_OutpostStationUpgrades01", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostStationUpgrades01/DA_OI_Unlock_OutpostStationUpgrades01", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"], 2),
        new("DA_OI_Unlock_OutpostStationUpgrades02", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostStationUpgrades02/DA_OI_Unlock_OutpostStationUpgrades02", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"], 2),
        new("DA_OI_Unlock_OutpostStationUpgrades03", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostStationUpgrades03/DA_OI_Unlock_OutpostStationUpgrades03", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"], 2),
        new("DA_OI_OutpostFurnitureRecipeUnlock_AlpineWardrobe_01", "/Game/Pioneer/Online/Items/Outpost/Unlocks/AlpineWardrobe_01/DA_OI_OutpostFurnitureRecipeUnlock_AlpineWardrobe_01", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"], 2),
        new("DA_OI_OutpostFurnitureRecipeUnlock_AntiqueItalianSofa_01_A", "/Game/Pioneer/Online/Items/Outpost/Unlocks/AntiqueItalianSofa_01_A/DA_OI_OutpostFurnitureRecipeUnlock_AntiqueItalianSofa_01_A", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "Outpost.ItemType.Unlock", "Online.Release.2.9"], 2),
        new("DA_OI_OutpostFurnitureRecipeUnlock_BarStool_01_A", "/Game/Pioneer/Online/Items/Outpost/Unlocks/BarStool_01_A/DA_OI_OutpostFurnitureRecipeUnlock_BarStool_01_A", -7, null, ["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"], 2),
    ];

    /// <summary>All 9 UI metadata definitions (<c>DA_UIMetaData_*</c>) in batch 5.</summary>
    public static ImmutableArray<OnlineItemBatch5UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new("DA_UIMetaData_Unlock_OutpostBaseTier", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostBaseTier/DA_UIMetaData_Unlock_OutpostBaseTier", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost", "ID_OUTPOST_REQUIREMENT", null, null, [], null, null),
        new("DA_UIMetaData_Unlock_OutpostCodexEntry", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostCodexEntry/DA_UIMetaData_Unlock_OutpostCodexEntry", null, "UIGameplayItemMetaDataItem_0", -9, null, null, null, "/Game/Pioneer/UI/Localization/ST_Codex.ST_Codex", "ID_CODEX_TITLE", ["UI.ItemClassification.Category.Misc"], "/Game/Pioneer/Items/Shared/RivenTideHotelKey_01/T_UI_Icon_Salvage_RivenTidesHotelKey_Shared.T_UI_Icon_Salvage_RivenTidesHotelKey_Shared", "/Game/Pioneer/Items/Shared/RivenTideHotelKey_01/T_UI_Icon_Salvage_RivenTidesHotelKey_Shared.T_UI_Icon_Salvage_RivenTidesHotelKey_Shared"),
        new("DA_UIMetaData_Unlock_OutpostExtendedModules01", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostExtendedModules01/DA_UIMetaData_Unlock_OutpostExtendedModules01", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost", "ID_OUTPOST_REQUIRES_LEVEL_FORMAT", null, null, [], null, null),
        new("DA_UIMetaData_Unlock_OutpostStationUpgrades01", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostStationUpgrades01/DA_UIMetaData_Unlock_OutpostStationUpgrades01", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost", "ID_OUTPOST_REQUIRES_LEVEL_FORMAT", null, null, [], null, null),
        new("DA_UIMetaData_Unlock_OutpostStationUpgrades02", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostStationUpgrades02/DA_UIMetaData_Unlock_OutpostStationUpgrades02", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost", "ID_OUTPOST_REQUIRES_LEVEL_FORMAT", null, null, [], null, null),
        new("DA_UIMetaData_Unlock_OutpostStationUpgrades03", "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostStationUpgrades03/DA_UIMetaData_Unlock_OutpostStationUpgrades03", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost", "ID_OUTPOST_REQUIRES_LEVEL_FORMAT", null, null, [], null, null),
        new("DA_UIMetaData_OutpostFurnitureRecipeUnlock_AlpineWardrobe_01", "/Game/Pioneer/Online/Items/Outpost/Unlocks/AlpineWardrobe_01/DA_UIMetaData_OutpostFurnitureRecipeUnlock_AlpineWardrobe_01", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", null, null, [], null, null),
        new("DA_UIMetaData_OutpostFurnitureRecipeUnlock_AntiqueItalianSofa_01_A", "/Game/Pioneer/Online/Items/Outpost/Unlocks/AntiqueItalianSofa_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_AntiqueItalianSofa_01_A", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", null, null, [], null, null),
        new("DA_UIMetaData_OutpostFurnitureRecipeUnlock_BarStool_01_A", "/Game/Pioneer/Online/Items/Outpost/Unlocks/BarStool_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_BarStool_01_A", null, "UIUnlockMetaDataItem_0", -8, null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", null, null, [], null, null),
    ];
}
