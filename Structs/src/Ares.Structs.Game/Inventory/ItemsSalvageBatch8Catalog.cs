using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_Salvage_*</c> entry from <c>next-batch-items-salvage-8.json</c>.</summary>
public sealed record ItemsSalvageBatch8PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>UIGameplayItemMetaDataItem_0</c> sub-export from <c>next-batch-items-salvage-8.json</c>.</summary>
public sealed record ItemsSalvageBatch8UiMetaDataItem(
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

/// <summary>Cooked <c>DA_UIMetaData_Salvage_*</c> package from <c>next-batch-items-salvage-8.json</c>. Undecoded outer export remains <see langword="null"/>.</summary>
public sealed record ItemsSalvageBatch8UiMetaDataAsset(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    ImmutableArray<ItemsSalvageBatch8UiMetaDataItem> Items);

/// <summary>
/// Verified catalog of all 25 cooked assets (37 exports) in <c>next-batch-items-salvage-8.json</c>
/// from <c>/Game/Pioneer/Items/Salvage/</c> (13 <c>DA_Persistence_Salvage_*</c>, 12 <c>DA_UIMetaData_Salvage_*</c>; 560 remaining).
/// All 12 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved import references, absent fields, and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsSalvageBatch8Catalog
{
    /// <summary>All 13 salvage persistence identifier definitions in batch 8.</summary>
    public static ImmutableArray<ItemsSalvageBatch8PersistenceDefinition> PersistenceEntries { get; } =
    [
        new ItemsSalvageBatch8PersistenceDefinition("DA_Persistence_Salvage_FlowController", "/Game/Pioneer/Items/Salvage/FlowController/DA_Persistence_Salvage_FlowController", "Online.Item.Salvage.FlowController", 42589958),
        new ItemsSalvageBatch8PersistenceDefinition("DA_Persistence_Salvage_FootballShoes_01_Green", "/Game/Pioneer/Items/Salvage/FootballShoes_01_Green/DA_Persistence_Salvage_FootballShoes_01_Green", "Online.Item.Salvage.FootballShoes_01_Green", -1526934024),
        new ItemsSalvageBatch8PersistenceDefinition("DA_Persistence_Salvage_FootballShoes_01_Red", "/Game/Pioneer/Items/Salvage/FootballShoes_01_Red/DA_Persistence_Salvage_FootballShoes_01_Red", "Online.Item.Salvage.FootballShoes_01_Red", -486136037),
        new ItemsSalvageBatch8PersistenceDefinition("DA_Persistence_Salvage_FootballShoes_01_Silver", "/Game/Pioneer/Items/Salvage/FootballShoes_01_Silver/DA_Persistence_Salvage_FootballShoes_01_Silver", "Online.Item.Salvage.FootballShoes_01_Silver", -1088151347),
        new ItemsSalvageBatch8PersistenceDefinition("DA_Persistence_Salvage_FossilizedLightning", "/Game/Pioneer/Items/Salvage/FossilizedLightning/DA_Persistence_Salvage_FossilizedLightning", "Online.Item.Salvage.FossilizedLightning", 1545024611),
        new ItemsSalvageBatch8PersistenceDefinition("DA_Persistence_Salvage_FrequencyModulationBox", "/Game/Pioneer/Items/Salvage/FrequencyModulationBox/DA_Persistence_Salvage_FrequencyModulationBox", "Online.Item.Salvage.FrequencyModulationBox", -729027837),
        new ItemsSalvageBatch8PersistenceDefinition("DA_Persistence_Salvage_FriedMotherboard", "/Game/Pioneer/Items/Salvage/FriedMotherboard/DA_Persistence_Salvage_FriedMotherboard", "Online.Item.Salvage.FriedMotherboard", 748926448),
        new ItemsSalvageBatch8PersistenceDefinition("DA_Persistence_Salvage_Frigate1", "/Game/Pioneer/Items/Salvage/Frigate1/DA_Persistence_Salvage_Frigate1", "Online.Item.Salvage.Frigate1", -1947855047),
        new ItemsSalvageBatch8PersistenceDefinition("DA_Persistence_Salvage_FrigateMemoryModule", "/Game/Pioneer/Items/Salvage/FrigateMemoryModule/DA_Persistence_Salvage_FrigateMemoryModule", "Online.Item.Salvage.FrigateMemoryModule", -1509481691),
        new ItemsSalvageBatch8PersistenceDefinition("DA_Persistence_Salvage_FrozenTrailMat1", "/Game/Pioneer/Items/Salvage/FrozenTrailMat1/DA_Persistence_Salvage_FrozenTrailMat1", "Online.Item.Salvage.FrozenTrailMat1", -1872918924),
        new ItemsSalvageBatch8PersistenceDefinition("DA_Persistence_Salvage_FrozenTrailMat2", "/Game/Pioneer/Items/Salvage/FrozenTrailMat2/DA_Persistence_Salvage_FrozenTrailMat2", "Online.Item.Salvage.FrozenTrailMat2", -1472796710),
        new ItemsSalvageBatch8PersistenceDefinition("DA_Persistence_Salvage_FrozenTrailMat3", "/Game/Pioneer/Items/Salvage/FrozenTrailMat3/DA_Persistence_Salvage_FrozenTrailMat3", "Online.Item.Salvage.FrozenTrailMat3", 1369039748),
        new ItemsSalvageBatch8PersistenceDefinition("DA_Persistence_Salvage_FrozenTrailMechanical1", "/Game/Pioneer/Items/Salvage/FrozenTrailMechanical1/DA_Persistence_Salvage_FrozenTrailMechanical1", "Online.Item.Salvage.FrozenTrailMechanical1", 1018894577),
    ];

    /// <summary>All 12 salvage UI metadata asset packages (12 complete sub-exports, 12 undecoded outer exports) in batch 8.</summary>
    public static ImmutableArray<ItemsSalvageBatch8UiMetaDataAsset> UiMetaDataAssets { get; } =
    [
        new ItemsSalvageBatch8UiMetaDataAsset("DA_UIMetaData_Salvage_FlowController", "/Game/Pioneer/Items/Salvage/FlowController/DA_UIMetaData_Salvage_FlowController", null,
        [
            new ItemsSalvageBatch8UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FLOW_CONTROLLER", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.Exodus", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/FlowController/T_UI_Icon_Salvage_FlowController.T_UI_Icon_Salvage_FlowController"),
        ]),
        new ItemsSalvageBatch8UiMetaDataAsset("DA_UIMetaData_Salvage_FootballShoes_01_Green", "/Game/Pioneer/Items/Salvage/FootballShoes_01_Green/DA_UIMetaData_Salvage_FootballShoes_01_Green", null,
        [
            new ItemsSalvageBatch8UiMetaDataItem("UIGameplayItemMetaDataItem_0", -9, null, 3, "/Game/Pioneer/UI/Localization/ST_SpecialTrinkets.ST_SpecialTrinkets", "ID_TRINKET_FOOTBALLERSHOES", null, "/Game/Pioneer/UI/Localization/ST_SpecialTrinkets.ST_SpecialTrinkets", "ID_TRINKET_FOOTBALLERSHOES_DESC", null, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld", "UI.ItemClassification.Theme.Residential"], "/Game/Pioneer/Items/Shared/T_UI_Icon_Salvage_FootballShoes_01_Red.T_UI_Icon_Salvage_FootballShoes_01_Red"),
        ]),
        new ItemsSalvageBatch8UiMetaDataAsset("DA_UIMetaData_Salvage_FootballShoes_01_Red", "/Game/Pioneer/Items/Salvage/FootballShoes_01_Red/DA_UIMetaData_Salvage_FootballShoes_01_Red", null,
        [
            new ItemsSalvageBatch8UiMetaDataItem("UIGameplayItemMetaDataItem_0", -9, null, 4, "/Game/Pioneer/UI/Localization/ST_SpecialTrinkets.ST_SpecialTrinkets", "ID_TRINKET_FOOTBALLERSHOES", null, "/Game/Pioneer/UI/Localization/ST_SpecialTrinkets.ST_SpecialTrinkets", "ID_TRINKET_FOOTBALLERSHOES_DESC", null, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld", "UI.ItemClassification.Theme.Residential"], "/Game/Pioneer/Items/Shared/T_UI_Icon_Salvage_FootballShoes_01_Green.T_UI_Icon_Salvage_FootballShoes_01_Green"),
        ]),
        new ItemsSalvageBatch8UiMetaDataAsset("DA_UIMetaData_Salvage_FootballShoes_01_Silver", "/Game/Pioneer/Items/Salvage/FootballShoes_01_Silver/DA_UIMetaData_Salvage_FootballShoes_01_Silver", null,
        [
            new ItemsSalvageBatch8UiMetaDataItem("UIGameplayItemMetaDataItem_0", -9, null, 5, "/Game/Pioneer/UI/Localization/ST_SpecialTrinkets.ST_SpecialTrinkets", "ID_TRINKET_FOOTBALLERSHOES", null, "/Game/Pioneer/UI/Localization/ST_SpecialTrinkets.ST_SpecialTrinkets", "ID_TRINKET_FOOTBALLERSHOES_DESC", null, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld", "UI.ItemClassification.Theme.Residential"], "/Game/Pioneer/Items/Salvage/FootballShoes_01_Silver/T_UI_Icon_Salvage_FootballShoes_01_Silver.T_UI_Icon_Salvage_FootballShoes_01_Silver"),
        ]),
        new ItemsSalvageBatch8UiMetaDataAsset("DA_UIMetaData_Salvage_FossilizedLightning", "/Game/Pioneer/Items/Salvage/FossilizedLightning/DA_UIMetaData_Salvage_FossilizedLightning", null,
        [
            new ItemsSalvageBatch8UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 4, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FOSSILIZED_LIGHTNING", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Category.Misc.Nature", "UI.ItemClassification.Theme.Nature"], "/Game/Pioneer/Items/Salvage/FossilizedLightning/T_UI_Icon_Salvage_FossilizedLightning.T_UI_Icon_Salvage_FossilizedLightning"),
        ]),
        new ItemsSalvageBatch8UiMetaDataAsset("DA_UIMetaData_Salvage_FrequencyModulationBox", "/Game/Pioneer/Items/Salvage/FrequencyModulationBox/DA_UIMetaData_Salvage_FrequencyModulationBox", null,
        [
            new ItemsSalvageBatch8UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FREQUENCY_MODULATION_BOX", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.Exodus", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/FrequencyModulationBox/T_UI_Icon_Salvage_FrequencyModulationBox.T_UI_Icon_Salvage_FrequencyModulationBox"),
        ]),
        new ItemsSalvageBatch8UiMetaDataAsset("DA_UIMetaData_Salvage_FriedMotherboard", "/Game/Pioneer/Items/Salvage/FriedMotherboard/DA_UIMetaData_Salvage_FriedMotherboard", null,
        [
            new ItemsSalvageBatch8UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FRIED_MOTHERBOARD", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.Technological", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/FriedMotherboard/T_UI_Icon_Salvage_FriedMotherboard.T_UI_Icon_Salvage_FriedMotherboard"),
        ]),
        new ItemsSalvageBatch8UiMetaDataAsset("DA_UIMetaData_Salvage_Frigate1", "/Game/Pioneer/Items/Salvage/Frigate1/DA_UIMetaData_Salvage_Frigate1", null,
        [
            new ItemsSalvageBatch8UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 5, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FRIGATE1", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESCRIPTIONS_FRIGATE1_DESCRIPTION", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Topside"], "/Game/Pioneer/Items/Salvage/Frigate1/T_UI_Icon_Salvage_Frigate1.T_UI_Icon_Salvage_Frigate1"),
        ]),
        new ItemsSalvageBatch8UiMetaDataAsset("DA_UIMetaData_Salvage_FrigateMemoryModule", "/Game/Pioneer/Items/Salvage/FrigateMemoryModule/DA_UIMetaData_Salvage_FrigateMemoryModule", null,
        [
            new ItemsSalvageBatch8UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 5, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FRIGATEMEMORYMODULE", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESCRIPTIONS_FRIGATEMEMORYMODULE_DESCRIPTION", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.Misc.StudyItem"], "/Game/Pioneer/Items/Salvage/FrigateMemoryModule/T_UI_Icon_Salvage_FrigateMemoryModule.T_UI_Icon_Salvage_FrigateMemoryModule"),
        ]),
        new ItemsSalvageBatch8UiMetaDataAsset("DA_UIMetaData_Salvage_FrozenTrailMat1", "/Game/Pioneer/Items/Salvage/FrozenTrailMat1/DA_UIMetaData_Salvage_FrozenTrailMat1", null,
        [
            new ItemsSalvageBatch8UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FROZENTRAILMAT1", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/FrozenTrailMat1/T_UI_Icon_Salvage_FrozenTrailMat1.T_UI_Icon_Salvage_FrozenTrailMat1"),
        ]),
        new ItemsSalvageBatch8UiMetaDataAsset("DA_UIMetaData_Salvage_FrozenTrailMat2", "/Game/Pioneer/Items/Salvage/FrozenTrailMat2/DA_UIMetaData_Salvage_FrozenTrailMat2", null,
        [
            new ItemsSalvageBatch8UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FROZENTRAILMAT2", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/FrozenTrailMat2/T_UI_Icon_Salvage_FrozenTrailMat2.T_UI_Icon_Salvage_FrozenTrailMat2"),
        ]),
        new ItemsSalvageBatch8UiMetaDataAsset("DA_UIMetaData_Salvage_FrozenTrailMat3", "/Game/Pioneer/Items/Salvage/FrozenTrailMat3/DA_UIMetaData_Salvage_FrozenTrailMat3", null,
        [
            new ItemsSalvageBatch8UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 4, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FROZENTRAILMAT3", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/FrozenTrailMat3/T_UI_Icon_Salvage_FrozenTrailMat3.T_UI_Icon_Salvage_FrozenTrailMat3"),
        ]),
    ];
}
