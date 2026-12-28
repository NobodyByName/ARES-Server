using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_Salvage_*</c> entry from <c>next-batch-items-salvage-4.json</c>.</summary>
public sealed record ItemsSalvageBatch4PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>UIGameplayItemMetaDataItem_0</c> sub-export from <c>next-batch-items-salvage-4.json</c>.</summary>
public sealed record ItemsSalvageBatch4UiMetaDataItem(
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

/// <summary>Cooked <c>DA_UIMetaData_Salvage_*</c> package from <c>next-batch-items-salvage-4.json</c>. Undecoded outer export remains <see langword="null"/>.</summary>
public sealed record ItemsSalvageBatch4UiMetaDataAsset(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    ImmutableArray<ItemsSalvageBatch4UiMetaDataItem> Items);

/// <summary>
/// Verified catalog of all 25 cooked assets (36 exports) in <c>next-batch-items-salvage-4.json</c>
/// from <c>/Game/Pioneer/Items/Salvage/</c> (14 <c>DA_Persistence_Salvage_*</c>, 11 <c>DA_UIMetaData_Salvage_*</c>).
/// All 11 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved import references, and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsSalvageBatch4Catalog
{
    private const string ItemNamesNs = "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames";
    private const string ItemNamesSalvageNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage";
    private const string ItemDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions";
    private const string ItemDescUseNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators";

    /// <summary>All 14 salvage persistence identifier definitions in batch 4.</summary>
    public static ImmutableArray<ItemsSalvageBatch4PersistenceDefinition> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Salvage_CatBed_01", "/Game/Pioneer/Items/Salvage/CatBed_01/DA_Persistence_Salvage_CatBed_01", "Online.Item.Salvage.CatBed_01", 1793382961),
        new("DA_Persistence_Salvage_Chemicals", "/Game/Pioneer/Items/Salvage/Chemicals/DA_Persistence_Salvage_Chemicals", "Online.Item.Salvage.Chemicals", -1565478080),
        new("DA_Persistence_Salvage_Chemshroom", "/Game/Pioneer/Items/Salvage/Chemshroom/DA_Persistence_Salvage_Chemshroom", "Online.Item.Salvage.Chemshroom", -2058741675),
        new("DA_Persistence_Salvage_Chonk_Part", "/Game/Pioneer/Items/Salvage/Chonk_Part/DA_Persistence_Salvage_Chonk_Part", "Online.Item.Salvage.Chonk_Part", 1266019904),
        new("DA_Persistence_Salvage_CircuitBoard", "/Game/Pioneer/Items/Salvage/CircuitBoard/DA_Persistence_Salvage_CircuitBoard", "Online.Item.Salvage.CircuitBoard", 813040872),
        new("DA_Persistence_Salvage_CoffeeMachine", "/Game/Pioneer/Items/Salvage/CoffeeMachine/DA_Persistence_Salvage_CoffeeMachine", "Online.Item.Salvage.CoffeeMachine", 194857771),
        new("DA_Persistence_Salvage_Collector1", "/Game/Pioneer/Items/Salvage/Collector1/DA_Persistence_Salvage_Collector1", "Online.Item.Salvage.Collector1", -1061683355),
        new("DA_Persistence_Salvage_CollectorKeyComponent_01", "/Game/Pioneer/Items/Salvage/CollectorKeyComponent_01/DA_Persistence_Salvage_CollectorKeyComponent_01", "Online.Item.Salvage.CollectorKeyComponent_01", 708062176),
        new("DA_Persistence_Salvage_CollectorKeyComponent_02", "/Game/Pioneer/Items/Salvage/CollectorKeyComponent_02/DA_Persistence_Salvage_CollectorKeyComponent_02", "Online.Item.Salvage.CollectorKeyComponent_02", -921338830),
        new("DA_Persistence_Salvage_CollectorKeyComponent_03", "/Game/Pioneer/Items/Salvage/CollectorKeyComponent_03/DA_Persistence_Salvage_CollectorKeyComponent_03", "Online.Item.Salvage.CollectorKeyComponent_03", -224268867),
        new("DA_Persistence_Salvage_CollectorKey_01", "/Game/Pioneer/Items/Salvage/CollectorKey_01/DA_Persistence_Salvage_CollectorKey_01", "Online.Item.Salvage.CollectorKey_01", 1055806817),
        new("DA_Persistence_Salvage_ComfortablePillow_01", "/Game/Pioneer/Items/Salvage/ComfortablePillow_01/DA_Persistence_Salvage_ComfortablePillow_01", "Online.Item.Salvage.ComfortablePillow_01", -1286103237),
        new("DA_Persistence_Salvage_CommonAscensionModule", "/Game/Pioneer/Items/Salvage/CommonAscensionModule/DA_Persistence_Salvage_CommonAscensionModule", "Online.Item.Salvage.CommonAscensionModule", -1983820470),
        new("DA_Persistence_Salvage_Community_Event_TT1_Bunker_Key", "/Game/Pioneer/Items/Salvage/Community_Event_TT1_Bunker_Key/DA_Persistence_Salvage_Community_Event_TT1_Bunker_Key", "Online.Item.Salvage.Community_Event_TT1_Bunker_Key", -1916425237),
    ];

    /// <summary>All 11 salvage UI metadata asset packages (11 complete sub-exports, 11 undecoded outer exports) in batch 4.</summary>
    public static ImmutableArray<ItemsSalvageBatch4UiMetaDataAsset> UiMetaDataAssets { get; } =
    [
        new("DA_UIMetaData_Salvage_Canister", "/Game/Pioneer/Items/Salvage/Canister/DA_UIMetaData_Salvage_Canister", null,
        [
            new ItemsSalvageBatch4UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, ItemNamesNs, "ID_ITEMNAMES_CANISTER", null, ItemDescUseNs, "ID_ITEMDESC_CRAFTINGBROADRECYCLINGARCPLASTIC", null, ["UI.ItemClassification.Category.CraftingMaterial.Topside", "UI.ItemClassification.Theme.Commercial"], "/Game/Pioneer/Items/Salvage/Canister/T_UI_Icon_Salvage_Canister.T_UI_Icon_Salvage_Canister"),
        ]),
        new("DA_UIMetaData_Salvage_CatBed_01", "/Game/Pioneer/Items/Salvage/CatBed_01/DA_UIMetaData_Salvage_CatBed_01", null,
        [
            new ItemsSalvageBatch4UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, ItemNamesNs, "ID_ITEMNAMES_CAT_BED", null, ItemDescNs, "ID_ITEMDESC_CAT_BED", null, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Commercial"], "/Game/Pioneer/Items/Salvage/CatBed_01/T_UI_Icon_Salvage_CatBed_01.T_UI_Icon_Salvage_CatBed_01"),
        ]),
        new("DA_UIMetaData_Salvage_Chemicals", "/Game/Pioneer/Items/Salvage/Chemicals/DA_UIMetaData_Salvage_Chemicals", null,
        [
            new ItemsSalvageBatch4UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 1, ItemNamesSalvageNs, "ID_ITEMNAMES_SALVAGE_CHEMICALS", null, ItemDescUseNs, "ID_ITEMDESC_CRAFTINGMEDSEXPLOSIVESUTILITY", null, ["UI.ItemClassification.Category.CraftingMaterial.Basic", "UI.ItemClassification.Theme.Medical", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Mechanical"], "/Game/Pioneer/Items/Salvage/Chemicals/T_UI_Icon_Salvage_Chemicals.T_UI_Icon_Salvage_Chemicals"),
        ]),
        new("DA_UIMetaData_Salvage_Chonk_Part", "/Game/Pioneer/Items/Salvage/Chonk_Part/DA_UIMetaData_Salvage_Chonk_Part", null,
        [
            new ItemsSalvageBatch4UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 4, ItemNamesNs, "ID_ITEMNAMES_CHONK_PART", null, ItemDescUseNs, "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Chonk_Part/T_UI_Icon_Salvage_Chonk_Part.T_UI_Icon_Salvage_Chonk_Part"),
        ]),
        new("DA_UIMetaData_Salvage_Collector1", "/Game/Pioneer/Items/Salvage/Collector1/DA_UIMetaData_Salvage_Collector1", null,
        [
            new ItemsSalvageBatch4UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 5, ItemNamesNs, "ID_ITEMNAMES_COLLECTOR1", null, ItemDescNs, "ID_ITEMDESCRIPTIONS_COLLECTOR1_DESCRIPTION", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Topside"], "/Game/Pioneer/Items/Salvage/Collector1/T_UI_Icon_Salvage_Collector1.T_UI_Icon_Salvage_Collector1"),
        ]),
        new("DA_UIMetaData_Salvage_CollectorKeyComponent_01", "/Game/Pioneer/Items/Salvage/CollectorKeyComponent_01/DA_UIMetaData_Salvage_CollectorKeyComponent_01", null,
        [
            new ItemsSalvageBatch4UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 4, ItemNamesNs, "ID_ITEMNAMES_FROZENTRAIL_COLLECTORKEYCOMPONENT_01", null, ItemDescNs, "ID_ITEMDESC_FROZENTRAIL_COLLECTORKEYCOMPONENT_01", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Topside"], "/Game/Pioneer/Items/Salvage/CollectorKeyComponent_01/T_UI_Icon_Salvage_CollectorKeyComponent_01.T_UI_Icon_Salvage_CollectorKeyComponent_01"),
        ]),
        new("DA_UIMetaData_Salvage_CollectorKeyComponent_02", "/Game/Pioneer/Items/Salvage/CollectorKeyComponent_02/DA_UIMetaData_Salvage_CollectorKeyComponent_02", null,
        [
            new ItemsSalvageBatch4UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 4, ItemNamesNs, "ID_ITEMNAMES_FROZENTRAIL_COLLECTORKEYCOMPONENT_02", null, ItemDescNs, "ID_ITEMDESC_FROZENTRAIL_COLLECTORKEYCOMPONENT_01", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Topside"], "/Game/Pioneer/Items/Salvage/CollectorKeyComponent_02/T_UI_Icon_Salvage_CollectorKeyComponent_02.T_UI_Icon_Salvage_CollectorKeyComponent_02"),
        ]),
        new("DA_UIMetaData_Salvage_CollectorKeyComponent_03", "/Game/Pioneer/Items/Salvage/CollectorKeyComponent_03/DA_UIMetaData_Salvage_CollectorKeyComponent_03", null,
        [
            new ItemsSalvageBatch4UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 4, ItemNamesNs, "ID_ITEMNAMES_FROZENTRAIL_COLLECTORKEYCOMPONENT_03", null, ItemDescNs, "ID_ITEMDESC_FROZENTRAIL_COLLECTORKEYCOMPONENT_01", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Topside"], "/Game/Pioneer/Items/Salvage/CollectorKeyComponent_03/T_UI_Icon_Salvage_CollectorKeyComponent_03.T_UI_Icon_Salvage_CollectorKeyComponent_03"),
        ]),
        new("DA_UIMetaData_Salvage_CollectorKey_01", "/Game/Pioneer/Items/Salvage/CollectorKey_01/DA_UIMetaData_Salvage_CollectorKey_01", null,
        [
            new ItemsSalvageBatch4UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 5, ItemNamesNs, "ID_ITEMNAMES_FROZENTRAIL_COLLECTORKEY", null, ItemDescNs, "ID_ITEMDESC_FROZENTRAIL_COLLECTORKEY", null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/CollectorKey_01/T_UI_Icon_Salvage_CollectorKey_01.T_UI_Icon_Salvage_CollectorKey_01"),
        ]),
        new("DA_UIMetaData_Salvage_ComfortablePillow_01", "/Game/Pioneer/Items/Salvage/ComfortablePillow_01/DA_UIMetaData_Salvage_ComfortablePillow_01", null,
        [
            new ItemsSalvageBatch4UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, ItemNamesNs, "ID_ITEMNAMES_VERY_COMFORTABLE_PILLOW", null, ItemDescNs, "ID_ITEMDESC_VERY_COMFORTABLE_PILLOW", null, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Commercial"], "/Game/Pioneer/Items/Salvage/ComfortablePillow_01/T_UI_Icon_Salvage_ComfortablePillow_01.T_UI_Icon_Salvage_ComfortablePillow_01"),
        ]),
        new("DA_UIMetaData_Salvage_CommonAscensionModule", "/Game/Pioneer/Items/Salvage/CommonAscensionModule/DA_UIMetaData_Salvage_CommonAscensionModule", null,
        [
            new ItemsSalvageBatch4UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 6, ItemNamesNs, "ID_ITEMNAMES_AMPLIFICATION_MODULE_MK1", null, ItemDescNs, "ID_ITEMDESC_AMPLIFICATION_MODULE_MK1", null, ["UI.ItemClassification.Category.CraftingMaterial.Topside", "UI.ItemClassification.Theme.ARC"], "/Game/Pioneer/Items/Salvage/CommonAscensionModule/T_UI_Icon_Salvage_CommonAscensionModule.T_UI_Icon_Salvage_CommonAscensionModule"),
        ]),
    ];
}
