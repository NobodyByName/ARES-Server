using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_Salvage_*</c> entry from <c>next-batch-items-salvage-5.json</c>.</summary>
public sealed record ItemsSalvageBatch5PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>UIGameplayItemMetaDataItem_0</c> sub-export from <c>next-batch-items-salvage-5.json</c>.</summary>
public sealed record ItemsSalvageBatch5UiMetaDataItem(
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

/// <summary>Cooked <c>DA_UIMetaData_Salvage_*</c> package from <c>next-batch-items-salvage-5.json</c>. Undecoded outer export remains <see langword="null"/>.</summary>
public sealed record ItemsSalvageBatch5UiMetaDataAsset(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    ImmutableArray<ItemsSalvageBatch5UiMetaDataItem> Items);

/// <summary>
/// Verified catalog of all 25 cooked assets (37 exports) in <c>next-batch-items-salvage-5.json</c>
/// from <c>/Game/Pioneer/Items/Salvage/</c> (13 <c>DA_Persistence_Salvage_*</c>, 12 <c>DA_UIMetaData_Salvage_*</c>).
/// All 12 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved import references, and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsSalvageBatch5Catalog
{
    private const string ItemNamesNs = "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames";
    private const string ItemNamesSalvageNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage";
    private const string SpecialTrinketsNs = "/Game/Pioneer/UI/Localization/ST_SpecialTrinkets.ST_SpecialTrinkets";
    private const string ItemDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions";
    private const string ItemDescSalvageNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Salvage.ST_ItemDescriptions_Salvage";
    private const string ItemDescUseNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators";

    /// <summary>All 13 salvage persistence identifier definitions in batch 5.</summary>
    public static ImmutableArray<ItemsSalvageBatch5PersistenceDefinition> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Salvage_ComplexGunParts", "/Game/Pioneer/Items/Salvage/ComplexGunParts/DA_Persistence_Salvage_ComplexGunParts", "Online.Item.Salvage.ComplexGunParts", 1608603820),
        new("DA_Persistence_Salvage_Coolant", "/Game/Pioneer/Items/Salvage/Coolant/DA_Persistence_Salvage_Coolant", "Online.Item.Salvage.Coolant", -2089523165),
        new("DA_Persistence_Salvage_CoolingCoil", "/Game/Pioneer/Items/Salvage/CoolingCoil/DA_Persistence_Salvage_CoolingCoil", "Online.Item.Salvage.CoolingCoil", 1928875024),
        new("DA_Persistence_Salvage_CoolingFan", "/Game/Pioneer/Items/Salvage/CoolingFan/DA_Persistence_Salvage_CoolingFan", "Online.Item.Salvage.CoolingFan", 1694582967),
        new("DA_Persistence_Salvage_Corrupted_ARC_Part_01", "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_01/DA_Persistence_Salvage_Corrupted_ARC_Part_01", "Online.Item.Salvage.Corrupted_ARC_Part_01", -275547481),
        new("DA_Persistence_Salvage_Corrupted_ARC_Part_02", "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_02/DA_Persistence_Salvage_Corrupted_ARC_Part_02", "Online.Item.Salvage.Corrupted_ARC_Part_02", -1618907492),
        new("DA_Persistence_Salvage_Corrupted_ARC_Part_03", "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_03/DA_Persistence_Salvage_Corrupted_ARC_Part_03", "Online.Item.Salvage.Corrupted_ARC_Part_03", -1681764101),
        new("DA_Persistence_Salvage_Corrupted_ARC_Part_04", "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_04/DA_Persistence_Salvage_Corrupted_ARC_Part_04", "Online.Item.Salvage.Corrupted_ARC_Part_04", 438920241),
        new("DA_Persistence_Salvage_Corrupted_ARC_Part_05", "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_05/DA_Persistence_Salvage_Corrupted_ARC_Part_05", "Online.Item.Salvage.Corrupted_ARC_Part_05", 546579311),
        new("DA_Persistence_Salvage_CrumpledPlasticBottle", "/Game/Pioneer/Items/Salvage/CrumpledPlasticBottle/DA_Persistence_Salvage_CrumpledPlasticBottle", "Online.Item.Salvage.CrumpledPlasticBottle", -384403080),
        new("DA_Persistence_Salvage_Curtains", "/Game/Pioneer/Items/Salvage/Curtains/DA_Persistence_Salvage_Curtains", "Online.Item.Salvage.Curtains", 846870227),
        new("DA_Persistence_Salvage_DamControlledAccessZoneKey", "/Game/Pioneer/Items/Salvage/DamControlledAccessZoneKey/DA_Persistence_Salvage_DamControlledAccessZoneKey", "Online.Item.Salvage.DamControlledAccessZoneKey", 1616284588),
        new("DA_Persistence_Salvage_DamagedHeatSink", "/Game/Pioneer/Items/Salvage/DamagedHeatSink/DA_Persistence_Salvage_DamagedHeatSink", "Online.Item.Salvage.DamagedHeatSink", 2022140331),
    ];

    /// <summary>All 12 salvage UI metadata asset packages (12 complete sub-exports, 12 undecoded outer exports) in batch 5.</summary>
    public static ImmutableArray<ItemsSalvageBatch5UiMetaDataAsset> UiMetaDataAssets { get; } =
    [
        new("DA_UIMetaData_Salvage_Community_Event_TT1_Bunker_Key", "/Game/Pioneer/Items/Salvage/Community_Event_TT1_Bunker_Key/DA_UIMetaData_Salvage_Community_Event_TT1_Bunker_Key", null,
        [
            new ItemsSalvageBatch5UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 4, ItemNamesSalvageNs, "ID_ITEMNAMES_SALVAGE_OUTSKIRTS_BUNKER_KEY", null, ItemDescSalvageNs, "ID_ITEMDESCRIPTIONS_SALVAGE_A_MAKESHIFT_KEY_THAT_LETS_YOU_OPEN_THE_OUTSKIRTS_BUNKER_ON_SPACEPORT", null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/SpaceportUtilityKey3/T_UI_Icon_Salvage_SpaceportUtilityKey3.T_UI_Icon_Salvage_SpaceportUtilityKey3"),
        ]),
        new("DA_UIMetaData_Salvage_ComplexGunParts", "/Game/Pioneer/Items/Salvage/ComplexGunParts/DA_UIMetaData_Salvage_ComplexGunParts", null,
        [
            new ItemsSalvageBatch5UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 4, ItemNamesSalvageNs, "ID_ITEMNAMES_SALVAGE_COMPLEX_GUN_PARTS", null, ItemDescUseNs, "ID_ITEMDESC_CRAFTINGADVANCEDWEAPONS", null, ["UI.ItemClassification.Category.CraftingMaterial.Topside", "UI.ItemClassification.Theme.Security"], "/Game/Pioneer/Items/Salvage/ComplexGunParts/T_UI_Icon_Salvage_ComplexGunParts.T_UI_Icon_Salvage_ComplexGunParts"),
        ]),
        new("DA_UIMetaData_Salvage_Coolant", "/Game/Pioneer/Items/Salvage/Coolant/DA_UIMetaData_Salvage_Coolant", null,
        [
            new ItemsSalvageBatch5UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, ItemNamesNs, "ID_ITEMNAMES_COOLANT", null, ItemDescUseNs, "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.Mechanical", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Coolant/T_UI_Icon_Salvage_Coolant.T_UI_Icon_Salvage_Coolant"),
        ]),
        new("DA_UIMetaData_Salvage_CoolingCoil", "/Game/Pioneer/Items/Salvage/CoolingCoil/DA_UIMetaData_Salvage_CoolingCoil", null,
        [
            new ItemsSalvageBatch5UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, ItemNamesNs, "ID_ITEMNAMES_COOLING_COIL", null, ItemDescUseNs, "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.Industrial", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/CoolingCoil/T_UI_Icon_Salvage_CoolingCoil.T_UI_Icon_Salvage_CoolingCoil"),
        ]),
        new("DA_UIMetaData_Salvage_CoolingFan", "/Game/Pioneer/Items/Salvage/CoolingFan/DA_UIMetaData_Salvage_CoolingFan", null,
        [
            new ItemsSalvageBatch5UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, ItemNamesNs, "ID_ITEMNAMES_COOLING_FAN", null, ItemDescUseNs, "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.Technological", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/CoolingFan/T_UI_Icon_Salvage_CoolingFan.T_UI_Icon_Salvage_CoolingFan"),
        ]),
        new("DA_UIMetaData_Salvage_Corrupted_ARC_Part_01", "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_01/DA_UIMetaData_Salvage_Corrupted_ARC_Part_01", null,
        [
            new ItemsSalvageBatch5UiMetaDataItem("UIGameplayItemMetaDataItem_0", -9, null, 1, SpecialTrinketsNs, "ID_TRINKET_CORRUPTEDARCPART_01", null, SpecialTrinketsNs, "ID_TRINKET_CORRUPTEDARCPART_01_DESC", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_01/T_UI_Icon_Salvage_Corrupted_ARC_Part_01.T_UI_Icon_Salvage_Corrupted_ARC_Part_01"),
        ]),
        new("DA_UIMetaData_Salvage_Corrupted_ARC_Part_02", "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_02/DA_UIMetaData_Salvage_Corrupted_ARC_Part_02", null,
        [
            new ItemsSalvageBatch5UiMetaDataItem("UIGameplayItemMetaDataItem_0", -9, null, 2, SpecialTrinketsNs, "ID_TRINKET_CORRUPTEDARCPART_02", null, SpecialTrinketsNs, "ID_TRINKET_CORRUPTEDARCPART_02_DESC", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_02/T_UI_Icon_Salvage_Corrupted_ARC_Part_02.T_UI_Icon_Salvage_Corrupted_ARC_Part_02"),
        ]),
        new("DA_UIMetaData_Salvage_Corrupted_ARC_Part_03", "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_03/DA_UIMetaData_Salvage_Corrupted_ARC_Part_03", null,
        [
            new ItemsSalvageBatch5UiMetaDataItem("UIGameplayItemMetaDataItem_0", -9, null, 3, SpecialTrinketsNs, "ID_TRINKET_CORRUPTEDARCPART_03", null, SpecialTrinketsNs, "ID_TRINKET_CORRUPTEDARCPART_03_DESC", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_03/T_UI_Icon_Salvage_Corrupted_ARC_Part_03.T_UI_Icon_Salvage_Corrupted_ARC_Part_03"),
        ]),
        new("DA_UIMetaData_Salvage_Corrupted_ARC_Part_04", "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_04/DA_UIMetaData_Salvage_Corrupted_ARC_Part_04", null,
        [
            new ItemsSalvageBatch5UiMetaDataItem("UIGameplayItemMetaDataItem_0", -9, null, 4, SpecialTrinketsNs, "ID_TRINKET_CORRUPTEDARCPART_04", null, SpecialTrinketsNs, "ID_TRINKET_CORRUPTEDARCPART_04_DESC", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_04/T_UI_Icon_Salvage_Corrupted_ARC_Part_04.T_UI_Icon_Salvage_Corrupted_ARC_Part_04"),
        ]),
        new("DA_UIMetaData_Salvage_Corrupted_ARC_Part_05", "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_05/DA_UIMetaData_Salvage_Corrupted_ARC_Part_05", null,
        [
            new ItemsSalvageBatch5UiMetaDataItem("UIGameplayItemMetaDataItem_0", -9, null, 5, SpecialTrinketsNs, "ID_TRINKET_CORRUPTEDARCPART_05", null, SpecialTrinketsNs, "ID_TRINKET_CORRUPTEDARCPART_05_DESC", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Corrupted_ARC_Part_05/T_UI_Icon_Salvage_Corrupted_ARC_Part_05.T_UI_Icon_Salvage_Corrupted_ARC_Part_05"),
        ]),
        new("DA_UIMetaData_Salvage_CrumpledPlasticBottle", "/Game/Pioneer/Items/Salvage/CrumpledPlasticBottle/DA_UIMetaData_Salvage_CrumpledPlasticBottle", null,
        [
            new ItemsSalvageBatch5UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, ItemNamesNs, "ID_ITEMNAMES_CRUMPLED_PLASTIC_BOTTLE", null, ItemDescUseNs, "ID_ITEMDESC_RECYCLINGPLASTIC", null, ["UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/CrumpledPlasticBottle/T_UI_Icon_Salvage_CrumpledPlasticBottle.T_UI_Icon_Salvage_CrumpledPlasticBottle"),
        ]),
        new("DA_UIMetaData_Salvage_DamControlledAccessZoneKey", "/Game/Pioneer/Items/Salvage/DamControlledAccessZoneKey/DA_UIMetaData_Salvage_DamControlledAccessZoneKey", null,
        [
            new ItemsSalvageBatch5UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, ItemNamesNs, "ID_ITEMNAMES_DAM_CONTROLLED_ACCESS_ZONE_KEY", null, ItemDescNs, "ID_ITEMDESC_DAMKEY5", null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/DamControlledAccessZoneKey/T_UI_Icon_Salvage_DamControlledAccessZoneKey.T_UI_Icon_Salvage_DamControlledAccessZoneKey"),
        ]),
    ];
}
