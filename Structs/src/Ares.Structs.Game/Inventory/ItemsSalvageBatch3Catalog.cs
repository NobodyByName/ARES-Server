using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_Salvage_*</c> entry from <c>next-batch-items-salvage-3.json</c>.</summary>
public sealed record ItemsSalvageBatch3PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>UIGameplayItemMetaDataItem_0</c> sub-export from <c>next-batch-items-salvage-3.json</c>.</summary>
public sealed record ItemsSalvageBatch3UiMetaDataItem(
    string SubExportName,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    int QualityLevel,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    ImmutableArray<string> DisplayTags,
    string IconPath);

/// <summary>Cooked <c>DA_UIMetaData_Salvage_*</c> package from <c>next-batch-items-salvage-3.json</c>. Undecoded outer export remains <see langword="null"/>.</summary>
public sealed record ItemsSalvageBatch3UiMetaDataAsset(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    ImmutableArray<ItemsSalvageBatch3UiMetaDataItem> Items);

/// <summary>
/// Verified catalog of all 25 cooked assets (37 exports) in <c>next-batch-items-salvage-3.json</c>
/// from <c>/Game/Pioneer/Items/Salvage/</c> (13 <c>DA_Persistence_Salvage_*</c>, 12 <c>DA_UIMetaData_Salvage_*</c>).
/// All 12 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved import references, and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsSalvageBatch3Catalog
{
    private const string ItemNamesNs = "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames";
    private const string ItemNamesSalvageNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage";
    private const string OutpostFurnitureNs = "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture";
    private const string ItemDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions";
    private const string ItemDescUseNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators";

    /// <summary>All 13 salvage persistence identifier definitions in batch 3.</summary>
    public static ImmutableArray<ItemsSalvageBatch3PersistenceDefinition> PersistenceEntries { get; } =
    [
        new ItemsSalvageBatch3PersistenceDefinition("DA_Persistence_Salvage_BlueGateUtilityKey4", "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey4/DA_Persistence_Salvage_BlueGateUtilityKey4", "Online.Item.Salvage.BlueGateUtilityKey4", -113802073),
        new ItemsSalvageBatch3PersistenceDefinition("DA_Persistence_Salvage_BrokenARCMechanism", "/Game/Pioneer/Items/Salvage/BrokenARCMechanism/DA_Persistence_Salvage_BrokenARCMechanism", "Online.Item.Salvage.BrokenARCMechanism", -1084994886),
        new ItemsSalvageBatch3PersistenceDefinition("DA_Persistence_Salvage_Scanner_01", "/Game/Pioneer/Items/Salvage/BrokenScanner_01/DA_Persistence_Salvage_Scanner_01", "Online.Item.Salvage.BrokenDefibrillator", 524538760),
        new ItemsSalvageBatch3PersistenceDefinition("DA_Persistence_Salvage_BronzeMaskFragment_01", "/Game/Pioneer/Items/Salvage/BronzeMaskFragment_01/DA_Persistence_Salvage_BronzeMaskFragment_01", "Online.Item.Salvage.BronzeMaskFragment_01", -1794703304),
        new ItemsSalvageBatch3PersistenceDefinition("DA_Persistence_Salvage_BronzeStatuette_01", "/Game/Pioneer/Items/Salvage/BronzeStatuette_01/DA_Persistence_Salvage_BronzeStatuette_01", "Online.Item.Salvage.BronzeStatuette_01", -1018214374),
        new ItemsSalvageBatch3PersistenceDefinition("DA_Persistence_Salvage_BureauDeskLamp", "/Game/Pioneer/Items/Salvage/BureauDeskLamp/DA_Persistence_Salvage_BureauDeskLamp", "Online.Item.Salvage.BureauDeskLamp", 1923562737),
        new ItemsSalvageBatch3PersistenceDefinition("DA_Persistence_Salvage_BuriedCityUtilityKey1", "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey1/DA_Persistence_Salvage_BuriedCityUtilityKey1", "Online.Item.Salvage.BuriedCityUtilityKey1", 1200348024),
        new ItemsSalvageBatch3PersistenceDefinition("DA_Persistence_Salvage_BuriedCityUtilityKey2", "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey2/DA_Persistence_Salvage_BuriedCityUtilityKey2", "Online.Item.Salvage.BuriedCityUtilityKey2", -1920319269),
        new ItemsSalvageBatch3PersistenceDefinition("DA_Persistence_Salvage_BuriedCityUtilityKey3", "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey3/DA_Persistence_Salvage_BuriedCityUtilityKey3", "Online.Item.Salvage.BuriedCityUtilityKey3", -1275287419),
        new ItemsSalvageBatch3PersistenceDefinition("DA_Persistence_Salvage_BuriedCityUtilityKey4", "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey4/DA_Persistence_Salvage_BuriedCityUtilityKey4", "Online.Item.Salvage.BuriedCityUtilityKey4", -1764906318),
        new ItemsSalvageBatch3PersistenceDefinition("DA_Persistence_Salvage_CameraLens_01", "/Game/Pioneer/Items/Salvage/CameraLens_01/DA_Persistence_Salvage_CameraLens_01", "Online.Item.Salvage.CameraLens_01", 285336333),
        new ItemsSalvageBatch3PersistenceDefinition("DA_Persistence_Salvage_CandleHolder", "/Game/Pioneer/Items/Salvage/CandleHolder_01/DA_Persistence_Salvage_CandleHolder", "Online.Item.Salvage.CandleHolder", -1599426473),
        new ItemsSalvageBatch3PersistenceDefinition("DA_Persistence_Salvage_Canister", "/Game/Pioneer/Items/Salvage/Canister/DA_Persistence_Salvage_Canister", "Online.Item.Salvage.Canister", -668588724),
    ];

    /// <summary>All 12 salvage UI metadata asset packages (12 complete sub-exports, 12 undecoded outer exports) in batch 3.</summary>
    public static ImmutableArray<ItemsSalvageBatch3UiMetaDataAsset> UiMetaDataAssets { get; } =
    [
        new ItemsSalvageBatch3UiMetaDataAsset("DA_UIMetaData_Salvage_BlueGateUtilityKey4", "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey4/DA_UIMetaData_Salvage_BlueGateUtilityKey4", null,
        [
            new ItemsSalvageBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, ItemNamesNs, "ID_ITEMNAMES_BLUE_GATE_CELLAR_KEY", null, ItemDescNs, "ID_ITEMDESC_BLUEGATEKEY5", null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey4/T_UI_Icon_Salvage_BlueGateUtilityKey4.T_UI_Icon_Salvage_BlueGateUtilityKey4"),
        ]),
        new ItemsSalvageBatch3UiMetaDataAsset("DA_UIMetaData_Salvage_BrokenARCMechanism", "/Game/Pioneer/Items/Salvage/BrokenARCMechanism/DA_UIMetaData_Salvage_BrokenARCMechanism", null,
        [
            new ItemsSalvageBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, ItemNamesNs, "ID_ITEMNAMES_DAMAGED_ARC_MOTION_CORE", null, ItemDescUseNs, "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/BrokenARCMechanism/T_UI_Icon_Salvage_BrokenARCMechanism.T_UI_Icon_Salvage_BrokenARCMechanism"),
        ]),
        new ItemsSalvageBatch3UiMetaDataAsset("DA_UIMetaData_Salvage_Scanner_01", "/Game/Pioneer/Items/Salvage/BrokenScanner_01/DA_UIMetaData_Salvage_Scanner_01", null,
        [
            new ItemsSalvageBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, ItemNamesNs, "ID_ITEMNAMES_CRACKED_BIOSCANNER", null, ItemDescUseNs, "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Medical"], "/Game/Pioneer/Items/Salvage/BrokenScanner_01/T_UI_Icon_Salvage_Scanner_01.T_UI_Icon_Salvage_Scanner_01"),
        ]),
        new ItemsSalvageBatch3UiMetaDataAsset("DA_UIMetaData_Salvage_BronzeMaskFragment_01", "/Game/Pioneer/Items/Salvage/BronzeMaskFragment_01/DA_UIMetaData_Salvage_BronzeMaskFragment_01", null,
        [
            new ItemsSalvageBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 4, ItemNamesNs, "ID_ITEMNAMES_MASKFRAGMENT", null, ItemDescNs, "ID_ITEMDESC_MASKFRAGMENT", null, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld"], "/Game/Pioneer/Items/Salvage/BronzeMaskFragment_01/T_UI_Icon_Salvage_BronzeMaskFragment_01.T_UI_Icon_Salvage_BronzeMaskFragment_01"),
        ]),
        new ItemsSalvageBatch3UiMetaDataAsset("DA_UIMetaData_Salvage_BronzeStatuette_01", "/Game/Pioneer/Items/Salvage/BronzeStatuette_01/DA_UIMetaData_Salvage_BronzeStatuette_01", null,
        [
            new ItemsSalvageBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 5, ItemNamesNs, "ID_ITEMNAMES_BRONZESTATUETTE", null, ItemDescNs, "ID_ITEMDESC_BRONZESTATUETTE", null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/BronzeStatuette_01/T_UI_Icon_Salvage_BronzeStatuette_01.T_UI_Icon_Salvage_BronzeStatuette_01"),
        ]),
        new ItemsSalvageBatch3UiMetaDataAsset("DA_UIMetaData_Salvage_BureauDeskLamp", "/Game/Pioneer/Items/Salvage/BureauDeskLamp/DA_UIMetaData_Salvage_BureauDeskLamp", null,
        [
            new ItemsSalvageBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, OutpostFurnitureNs, "ID_OUTPOST_FURNITURE_GVT_LAMPDESK_01_A", null, ItemDescUseNs, "ID_ITEMDESC_SELLINGLOW", null, ["UI.ItemClassification.Theme.Commercial", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld"], "/Game/Pioneer/Items/Salvage/BureauDeskLamp/T_UI_Icon_Salvage_BureauDeskLamp.T_UI_Icon_Salvage_BureauDeskLamp"),
        ]),
        new ItemsSalvageBatch3UiMetaDataAsset("DA_UIMetaData_Salvage_BuriedCityUtilityKey1", "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey1/DA_UIMetaData_Salvage_BuriedCityUtilityKey1", null,
        [
            new ItemsSalvageBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, ItemNamesNs, "ID_ITEMNAMES_BURIED_CITY_HOSPITAL_KEY", null, ItemDescNs, "ID_ITEMDESC_BURIEDCITYKEY1", null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey1/T_UI_Icon_Salvage_BuriedCityUtilityKey1.T_UI_Icon_Salvage_BuriedCityUtilityKey1"),
        ]),
        new ItemsSalvageBatch3UiMetaDataAsset("DA_UIMetaData_Salvage_BuriedCityUtilityKey2", "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey2/DA_UIMetaData_Salvage_BuriedCityUtilityKey2", null,
        [
            new ItemsSalvageBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, ItemNamesNs, "ID_ITEMNAMES_BURIED_CITY_JKV_EMPLOYEE_ACCESS_CARD", null, ItemDescNs, "ID_ITEMDESC_BURIEDCITYKEY2", null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey2/T_UI_Icon_Salvage_BuriedCityUtilityKey2.T_UI_Icon_Salvage_BuriedCityUtilityKey2"),
        ]),
        new ItemsSalvageBatch3UiMetaDataAsset("DA_UIMetaData_Salvage_BuriedCityUtilityKey3", "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey3/DA_UIMetaData_Salvage_BuriedCityUtilityKey3", null,
        [
            new ItemsSalvageBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 4, ItemNamesNs, "ID_ITEMNAMES_BURIED_CITY_TOWN_HALL_KEY", null, ItemDescNs, "ID_ITEMDESC_BURIEDCITYKEY3", null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey3/T_UI_Icon_Salvage_BuriedCityUtilityKey3.T_UI_Icon_Salvage_BuriedCityUtilityKey3"),
        ]),
        new ItemsSalvageBatch3UiMetaDataAsset("DA_UIMetaData_Salvage_BuriedCityUtilityKey4", "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey4/DA_UIMetaData_Salvage_BuriedCityUtilityKey4", null,
        [
            new ItemsSalvageBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, ItemNamesNs, "ID_ITEMNAMES_BURIED_CITY_RESIDENTIAL_MASTER_KEY", null, ItemDescNs, "ID_ITEMDESC_BURIEDCITYKEY4", null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey4/T_UI_Icon_Salvage_BuriedCityUtilityKey4.T_UI_Icon_Salvage_BuriedCityUtilityKey4"),
        ]),
        new ItemsSalvageBatch3UiMetaDataAsset("DA_UIMetaData_Salvage_CameraLens_01", "/Game/Pioneer/Items/Salvage/CameraLens_01/DA_UIMetaData_Salvage_CameraLens_01", null,
        [
            new ItemsSalvageBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, ItemNamesNs, "ID_ITEMNAMES_CAMERA_LENS", null, ItemDescUseNs, "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.Security", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/CameraLens_01/T_UI_Icon_Salvage_CameraLens_01.T_UI_Icon_Salvage_CameraLens_01"),
        ]),
        new ItemsSalvageBatch3UiMetaDataAsset("DA_UIMetaData_Salvage_CandleHolder", "/Game/Pioneer/Items/Salvage/CandleHolder_01/DA_UIMetaData_Salvage_CandleHolder", null,
        [
            new ItemsSalvageBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, ItemNamesSalvageNs, "ID_ITEMNAMES_SALVAGE_CANDLE_HOLDER", null, ItemDescUseNs, "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Residential"], "/Game/Pioneer/Items/Salvage/CandleHolder_01/T_UI_Icon_Salvage_CandleHolder.T_UI_Icon_Salvage_CandleHolder"),
        ]),
    ];
}
