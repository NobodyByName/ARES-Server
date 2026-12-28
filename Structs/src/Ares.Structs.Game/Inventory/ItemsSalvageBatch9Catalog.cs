using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_Salvage_*</c> entry from <c>next-batch-items-salvage-9.json</c>.</summary>
public sealed record ItemsSalvageBatch9PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>UIGameplayItemMetaDataItem_0</c> sub-export from <c>next-batch-items-salvage-9.json</c>.</summary>
public sealed record ItemsSalvageBatch9UiMetaDataItem(
    string SubExportName,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    int? QualityLevel,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string? DescriptionNamespace,
    string? DescriptionKey,
    string? DescriptionSource,
    ImmutableArray<string> DisplayTags,
    string? IconPath);

/// <summary>Cooked <c>DA_UIMetaData_Salvage_*</c> package from <c>next-batch-items-salvage-9.json</c>. Undecoded outer export remains <see langword="null"/>.</summary>
public sealed record ItemsSalvageBatch9UiMetaDataAsset(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    ImmutableArray<ItemsSalvageBatch9UiMetaDataItem> Items);

/// <summary>
/// Verified catalog of all 25 cooked assets (38 exports) in <c>next-batch-items-salvage-9.json</c>
/// from <c>/Game/Pioneer/Items/Salvage/</c> (12 <c>DA_Persistence_Salvage_*</c>, 13 <c>DA_UIMetaData_Salvage_*</c>; 535 remaining).
/// All 13 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved import references, absent fields, and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsSalvageBatch9Catalog
{
    /// <summary>All 12 salvage persistence identifier definitions in batch 9.</summary>
    public static ImmutableArray<ItemsSalvageBatch9PersistenceDefinition> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Salvage_FrozenTrailMechanical2", "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical2/DA_Persistence_Salvage_FrozenTrailMechanical2", "Online.Item.Salvage.FrozenTrailMechanical2", -605737193),
        new("DA_Persistence_Salvage_FrozenTrailMechanical3", "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical3/DA_Persistence_Salvage_FrozenTrailMechanical3", "Online.Item.Salvage.FrozenTrailMechanical3", -236284933),
        new("DA_Persistence_Salvage_FrozenTrailMechanical4", "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical4/DA_Persistence_Salvage_FrozenTrailMechanical4", "Online.Item.Salvage.FrozenTrailMechanical4", 713324351),
        new("DA_Persistence_Salvage_FrozenTrailObservatoryKey_01", "/Game/Pioneer/Items/Salvage/FrozenTrailObservatoryKey1/DA_Persistence_Salvage_FrozenTrailObservatoryKey_01", "Online.Item.Salvage.FrozenTrailObservatoryKey", 634094223),
        new("DA_Persistence_Salvage_FrozenTrailRailYardKey_01", "/Game/Pioneer/Items/Salvage/FrozenTrailRailYardKey1/DA_Persistence_Salvage_FrozenTrailRailYardKey_01", "Online.Item.Salvage.FrozenTrailRailYardKey", -1191443357),
        new("DA_Persistence_Salvage_FrozenTrailTech1", "/Game/Pioneer/Items/Salvage/FrozenTrailTech1/DA_Persistence_Salvage_FrozenTrailTech1", "Online.Item.Salvage.FrozenTrailTech1", -1729529998),
        new("DA_Persistence_Salvage_FrozenTrailTech2", "/Game/Pioneer/Items/Salvage/FrozenTrailTech2/DA_Persistence_Salvage_FrozenTrailTech2", "Online.Item.Salvage.FrozenTrailTech2", -315100731),
        new("DA_Persistence_Salvage_FrozenTrailTech3", "/Game/Pioneer/Items/Salvage/FrozenTrailTech3/DA_Persistence_Salvage_FrozenTrailTech3", "Online.Item.Salvage.FrozenTrailTech3", 327409590),
        new("DA_Persistence_Salvage_FrozenTrailTech4", "/Game/Pioneer/Items/Salvage/FrozenTrailTech4/DA_Persistence_Salvage_FrozenTrailTech4", "Online.Item.Salvage.FrozenTrailTech4", -504807066),
        new("DA_Persistence_Salvage_FrozenTrailVillageKey", "/Game/Pioneer/Items/Salvage/FrozenTrailVillageKey/DA_Persistence_Salvage_FrozenTrailVillageKey", "Online.Item.Salvage.FrozenTrailVillageKey", 879765414),
        new("DA_Persistence_Salvage_FrozenTrailStationKey_01", "/Game/Pioneer/Items/Salvage/FrozenTrail_CentralStationKey1/DA_Persistence_Salvage_FrozenTrailStationKey_01", "Online.Item.Salvage.FrozenTrailStationKey", 1151468237),
        new("DA_Persistence_Salvage_FryingPan", "/Game/Pioneer/Items/Salvage/FryingPan_01/DA_Persistence_Salvage_FryingPan", "Online.Item.Salvage.FryingPan", -1423582397),
    ];

    /// <summary>All 13 salvage UI metadata asset packages (13 complete sub-exports, 13 undecoded outer exports) in batch 9.</summary>
    public static ImmutableArray<ItemsSalvageBatch9UiMetaDataAsset> UiMetaDataAssets { get; } =
    [
        new("DA_UIMetaData_Salvage_FrozenTrailMechanical1", "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical1/DA_UIMetaData_Salvage_FrozenTrailMechanical1", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FROZENTRAILMECHANICAL1", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTING", null, ["UI.ItemClassification.Category.CraftingMaterial.Topside", "UI.ItemClassification.Theme.Mechanical", "UI.ItemClassification.Theme.Industrial"], "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical1/T_UI_Icon_Salvage_FrozenTrailMechanical1.T_UI_Icon_Salvage_FrozenTrailMechanical1"),
        ]),
        new("DA_UIMetaData_Salvage_FrozenTrailMechanical2", "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical2/DA_UIMetaData_Salvage_FrozenTrailMechanical2", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FROZENTRAILMECHANICAL2", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTING", null, ["UI.ItemClassification.Theme.Mechanical", "UI.ItemClassification.Theme.Industrial", "UI.ItemClassification.Category.CraftingMaterial.Topside"], "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical2/T_UI_Icon_Salvage_FrozenTrailMechanical2.T_UI_Icon_Salvage_FrozenTrailMechanical2"),
        ]),
        new("DA_UIMetaData_Salvage_FrozenTrailMechanical3", "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical3/DA_UIMetaData_Salvage_FrozenTrailMechanical3", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 4, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FROZENTRAILMECHANICAL3", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.Mechanical", "UI.ItemClassification.Theme.Industrial", "UI.ItemClassification.Category.CraftingMaterial.Topside"], "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical3/T_UI_Icon_Salvage_FrozenTrailMechanical3.T_UI_Icon_Salvage_FrozenTrailMechanical3"),
        ]),
        new("DA_UIMetaData_Salvage_FrozenTrailMechanical4", "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical4/DA_UIMetaData_Salvage_FrozenTrailMechanical4", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 4, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FROZENTRAILMECHANICAL4", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTING", null, ["UI.ItemClassification.Theme.Mechanical", "UI.ItemClassification.Theme.Industrial", "UI.ItemClassification.Category.CraftingMaterial.Topside"], "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical4/T_UI_Icon_Salvage_FrozenTrailMechanical4.T_UI_Icon_Salvage_FrozenTrailMechanical4"),
        ]),
        new("DA_UIMetaData_Salvage_FrozenTrailObservatoryKey_01", "/Game/Pioneer/Items/Salvage/FrozenTrailObservatoryKey1/DA_UIMetaData_Salvage_FrozenTrailObservatoryKey_01", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 4, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ST_ITEMNAMES_FROZEN_TRAIL_OBSERVATORY_KEY", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_FROZEN_TRAIL_OBSERVATORY_KEY", null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/FrozenTrailObservatoryKey1/T_UI_Icon_Salvage_FrozenTrailObservatoryKey_01.T_UI_Icon_Salvage_FrozenTrailObservatoryKey_01"),
        ]),
        new("DA_UIMetaData_Salvage_FrozenTrailRailYardKey_01", "/Game/Pioneer/Items/Salvage/FrozenTrailRailYardKey1/DA_UIMetaData_Salvage_FrozenTrailRailYardKey_01", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ST_ITEMNAMES_FROZEN_TRAIL_RAILYARD_KEY", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_FROZEN_TRAIL_RAILYARD_KEY", null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/FrozenTrailRailYardKey1/T_UI_Icon_Salvage_FrozenTrailRailYardKey_01.T_UI_Icon_Salvage_FrozenTrailRailYardKey_01"),
        ]),
        new("DA_UIMetaData_Salvage_FrozenTrailTech1", "/Game/Pioneer/Items/Salvage/FrozenTrailTech1/DA_UIMetaData_Salvage_FrozenTrailTech1", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FROZENTRAILTECH1", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Technological", "UI.ItemClassification.Theme.Electrical"], "/Game/Pioneer/Items/Salvage/FrozenTrailTech1/T_UI_Icon_Salvage_FrozenTrailTech1.T_UI_Icon_Salvage_FrozenTrailTech1"),
        ]),
        new("DA_UIMetaData_Salvage_FrozenTrailTech2", "/Game/Pioneer/Items/Salvage/FrozenTrailTech2/DA_UIMetaData_Salvage_FrozenTrailTech2", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FROZENTRAILTECH2", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTING", null, ["UI.ItemClassification.Theme.Technological", "UI.ItemClassification.Category.CraftingMaterial.Topside", "UI.ItemClassification.Theme.Electrical"], "/Game/Pioneer/Items/Salvage/FrozenTrailTech2/T_UI_Icon_Salvage_FrozenTrailTech2.T_UI_Icon_Salvage_FrozenTrailTech2"),
        ]),
        new("DA_UIMetaData_Salvage_FrozenTrailTech3", "/Game/Pioneer/Items/Salvage/FrozenTrailTech3/DA_UIMetaData_Salvage_FrozenTrailTech3", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FROZENTRAILTECH3", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Technological", "UI.ItemClassification.Theme.Electrical"], "/Game/Pioneer/Items/Salvage/FrozenTrailTech3/T_UI_Icon_Salvage_FrozenTrailTech3.T_UI_Icon_Salvage_FrozenTrailTech3"),
        ]),
        new("DA_UIMetaData_Salvage_FrozenTrailTech4", "/Game/Pioneer/Items/Salvage/FrozenTrailTech4/DA_UIMetaData_Salvage_FrozenTrailTech4", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 4, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FROZENTRAILTECH4", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.Technological", "UI.ItemClassification.Theme.Electrical", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/FrozenTrailTech4/T_UI_Icon_Salvage_FrozenTrailTech4.T_UI_Icon_Salvage_FrozenTrailTech4"),
        ]),
        new("DA_UIMetaData_Salvage_FrozenTrailVillageKey", "/Game/Pioneer/Items/Salvage/FrozenTrailVillageKey/DA_UIMetaData_Salvage_FrozenTrailVillageKey", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ST_ITEMNAMES_FROZEN_TRAIL_VILLAGE_KEY", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_FROZEN_TRAIL_VILLAGE_KEY", null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/FrozenTrailVillageKey/T_UI_Icon_Salvage_FrozenTrailVillageKey.T_UI_Icon_Salvage_FrozenTrailVillageKey"),
        ]),
        new("DA_UIMetaData_Salvage_FrozenTrailStationKey_01", "/Game/Pioneer/Items/Salvage/FrozenTrail_CentralStationKey1/DA_UIMetaData_Salvage_FrozenTrailStationKey_01", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ST_ITEMNAMES_FROZEN_TRAIL_STATION_KEY", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_FROZEN_TRAIL_STATION_KEY", null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/FrozenTrail_CentralStationKey1/T_UI_Icon_Salvage_FrozenTrailStationKey_01.T_UI_Icon_Salvage_FrozenTrailStationKey_01"),
        ]),
        new("DA_UIMetaData_Salvage_FryingPan", "/Game/Pioneer/Items/Salvage/FryingPan_01/DA_UIMetaData_Salvage_FryingPan", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FRYING_PAN", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Residential"], "/Game/Pioneer/Items/Salvage/FryingPan_01/T_UI_Icon_Salvage_FryingPan.T_UI_Icon_Salvage_FryingPan"),
        ]),
    ];
}
