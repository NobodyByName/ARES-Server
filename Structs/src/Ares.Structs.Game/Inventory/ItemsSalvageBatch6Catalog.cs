using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_Salvage_*</c> entry from <c>next-batch-items-salvage-6.json</c>.</summary>
public sealed record ItemsSalvageBatch6PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>UIGameplayItemMetaDataItem_0</c> sub-export from <c>next-batch-items-salvage-6.json</c>.</summary>
public sealed record ItemsSalvageBatch6UiMetaDataItem(
    string SubExportName,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    int QualityLevel,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string? DescriptionNamespace,
    string? DescriptionKey,
    string? DescriptionSource,
    ImmutableArray<string> DisplayTags,
    string? IconPath);

/// <summary>Cooked <c>DA_UIMetaData_Salvage_*</c> package from <c>next-batch-items-salvage-6.json</c>. Undecoded outer export remains <see langword="null"/>.</summary>
public sealed record ItemsSalvageBatch6UiMetaDataAsset(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    ImmutableArray<ItemsSalvageBatch6UiMetaDataItem> Items);

/// <summary>Cooked <c>DA_Animation_*</c> export from <c>next-batch-items-salvage-6.json</c>.</summary>
public sealed record ItemsSalvageBatch6AnimationAsset(
    string Name,
    string DataAssetPath,
    string ExportName,
    string ClassPath,
    long SerialSize,
    string PropertiesJson);

/// <summary>
/// Verified catalog of all 25 cooked assets (35 exports) in <c>next-batch-items-salvage-6.json</c>
/// from <c>/Game/Pioneer/Items/Salvage/</c> (13 <c>DA_Persistence_Salvage_*</c>, 10 <c>DA_UIMetaData_Salvage_*</c>, 2 <c>DA_Animation_*</c>; 610 remaining).
/// All 10 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved import references, and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsSalvageBatch6Catalog
{
    /// <summary>All 13 salvage persistence identifier definitions in batch 6.</summary>
    public static ImmutableArray<ItemsSalvageBatch6PersistenceDefinition> PersistenceEntries { get; } =
    [
        new ItemsSalvageBatch6PersistenceDefinition("DA_Persistence_Salvage_DartBoard_01", "/Game/Pioneer/Items/Salvage/DartBoard_01/DA_Persistence_Salvage_DartBoard_01", "Online.Item.Salvage.DartBoard_01", 447242639),
        new ItemsSalvageBatch6PersistenceDefinition("DA_Persistence_Salvage_DeadFlowerBouquet_01", "/Game/Pioneer/Items/Salvage/DeadFlowerBouquet_01/DA_Persistence_Salvage_DeadFlowerBouquet_01", "Online.Item.Salvage.DeadFlowerBouquet_01", 156650833),
        new ItemsSalvageBatch6PersistenceDefinition("DA_Persistence_Salvage_DeskFan", "/Game/Pioneer/Items/Salvage/DeskFan/DA_Persistence_Salvage_DeskFan", "Online.Item.Salvage.DeskFan", -613260570),
        new ItemsSalvageBatch6PersistenceDefinition("DA_Persistence_Salvage_DeskLamp", "/Game/Pioneer/Items/Salvage/DeskLamp/DA_Persistence_Salvage_DeskLamp", "Online.Item.Salvage.DeskLamp", 1751488415),
        new ItemsSalvageBatch6PersistenceDefinition("DA_Persistence_Salvage_DeskPhone", "/Game/Pioneer/Items/Salvage/DeskPhone/DA_Persistence_Salvage_DeskPhone", "Online.Item.Salvage.DeskPhone", -1253252003),
        new ItemsSalvageBatch6PersistenceDefinition("DA_Persistence_Salvage_DivingGoggles_01", "/Game/Pioneer/Items/Salvage/DivingGoggles_01/DA_Persistence_Salvage_DivingGoggles_01", "Online.Item.Salvage.DivingGoggles_01", 1125489375),
        new ItemsSalvageBatch6PersistenceDefinition("DA_Persistence_Salvage_Doll_01", "/Game/Pioneer/Items/Salvage/Doll_01/DA_Persistence_Salvage_Doll_01", "Online.Item.Salvage.Doll_01", -1530555252),
        new ItemsSalvageBatch6PersistenceDefinition("DA_Persistence_Salvage_DuctTape", "/Game/Pioneer/Items/Salvage/DuctTape/DA_Persistence_Salvage_DuctTape", "Online.Item.Salvage.DuctTape", 1224404530),
        new ItemsSalvageBatch6PersistenceDefinition("DA_Persistence_Salvage_ElectricalComponents", "/Game/Pioneer/Items/Salvage/ElectricalComponents/DA_Persistence_Salvage_ElectricalComponents", "Online.Item.Salvage.ElectricalComponents", -923201933),
        new ItemsSalvageBatch6PersistenceDefinition("DA_Persistence_Salvage_ElephantObelisk", "/Game/Pioneer/Items/Salvage/ElephantObelisk_01/DA_Persistence_Salvage_ElephantObelisk", "Online.Item.Salvage.ElephantObelisk", -1203253669),
        new ItemsSalvageBatch6PersistenceDefinition("DA_Persistence_Salvage_EpicAscensionModule", "/Game/Pioneer/Items/Salvage/EpicAscensionModule/DA_Persistence_Salvage_EpicAscensionModule", "Online.Item.Salvage.EpicAscensionModule", 2088772304),
        new ItemsSalvageBatch6PersistenceDefinition("DA_Persistence_Salvage_EquatorialSundial", "/Game/Pioneer/Items/Salvage/EquatorialSundial/DA_Persistence_Salvage_EquatorialSundial", "Online.Item.Salvage.EquatorialSundial", 400537418),
        new ItemsSalvageBatch6PersistenceDefinition("DA_Persistence_Salvage_Event_Item_Candleberries", "/Game/Pioneer/Items/Salvage/Event_Item_Candleberries/DA_Persistence_Salvage_Event_Item_Candleberries", "Online.Item.Salvage.Event_Item_Candleberries", -373455872),
    ];

    /// <summary>All 10 salvage UI metadata asset packages (10 complete sub-exports, 10 undecoded outer exports) in batch 6.</summary>
    public static ImmutableArray<ItemsSalvageBatch6UiMetaDataAsset> UiMetaDataAssets { get; } =
    [
        new ItemsSalvageBatch6UiMetaDataAsset("DA_UIMetaData_Salvage_DamagedHeatSink", "/Game/Pioneer/Items/Salvage/DamagedHeatSink/DA_UIMetaData_Salvage_DamagedHeatSink", null,
        [
            new ItemsSalvageBatch6UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DAMAGED_HEAT_SINK", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.Technological", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/DamagedHeatSink/T_UI_Icon_Salvage_DamagedHeatSink.T_UI_Icon_Salvage_DamagedHeatSink"),
        ]),
        new ItemsSalvageBatch6UiMetaDataAsset("DA_UIMetaData_Salvage_DartBoard_01", "/Game/Pioneer/Items/Salvage/DartBoard_01/DA_UIMetaData_Salvage_DartBoard_01", null,
        [
            new ItemsSalvageBatch6UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DART_BOARD", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_DART_BOARD", null, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Commercial"], "/Game/Pioneer/Items/Salvage/DartBoard_01/T_UI_Icon_Salvage_DartBoard_01.T_UI_Icon_Salvage_DartBoard_01"),
        ]),
        new ItemsSalvageBatch6UiMetaDataAsset("DA_UIMetaData_Salvage_DeadFlowerBouquet_01", "/Game/Pioneer/Items/Salvage/DeadFlowerBouquet_01/DA_UIMetaData_Salvage_DeadFlowerBouquet_01", null,
        [
            new ItemsSalvageBatch6UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DEADFLOWERS", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_DEADFLOWERS", null, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Commercial"], "/Game/Pioneer/Items/Salvage/DeadFlowerBouquet_01/T_UI_Icon_Salvage_DeadFlowerBouquet_01.T_UI_Icon_Salvage_DeadFlowerBouquet_01"),
        ]),
        new ItemsSalvageBatch6UiMetaDataAsset("DA_UIMetaData_Salvage_DeskLamp", "/Game/Pioneer/Items/Salvage/DeskLamp/DA_UIMetaData_Salvage_DeskLamp", null,
        [
            new ItemsSalvageBatch6UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DESK_LAMP", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_SELLINGLOW", null, ["UI.ItemClassification.Theme.Commercial", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/DeskLamp/T_UI_Icon_Salvage_DeskLamp.T_UI_Icon_Salvage_DeskLamp"),
        ]),
        new ItemsSalvageBatch6UiMetaDataAsset("DA_UIMetaData_Salvage_DivingGoggles_01", "/Game/Pioneer/Items/Salvage/DivingGoggles_01/DA_UIMetaData_Salvage_DivingGoggles_01", null,
        [
            new ItemsSalvageBatch6UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DIVING_GOGGLES", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/DivingGoggles_01/T_UI_Icon_Salvage_DivingGoggles_01.T_UI_Icon_Salvage_DivingGoggles_01"),
        ]),
        new ItemsSalvageBatch6UiMetaDataAsset("DA_UIMetaData_Salvage_DuctTape", "/Game/Pioneer/Items/Salvage/DuctTape/DA_UIMetaData_Salvage_DuctTape", null,
        [
            new ItemsSalvageBatch6UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DUCT_TAPE", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESCRIPTIONS_USEINDICATORS_MECHANICAL_COMPONENTS", null, ["UI.ItemClassification.Category.CraftingMaterial.Topside", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Commercial"], "/Game/Pioneer/Items/Salvage/DuctTape/T_UI_Icon_Salvage_DuctTape.T_UI_Icon_Salvage_DuctTape"),
        ]),
        new ItemsSalvageBatch6UiMetaDataAsset("DA_UIMetaData_Salvage_ElectricalComponents", "/Game/Pioneer/Items/Salvage/ElectricalComponents/DA_UIMetaData_Salvage_ElectricalComponents", null,
        [
            new ItemsSalvageBatch6UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_ELECTRICAL_COMPONENTS", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESCRIPTIONS_USEINDICATORS_USED_TO_CRAFT_A_WIDE_RANGE_OF_ITEMS_CAN_BE_RECYCLED_INTO_CRAFTING_MATERIALS", null, ["UI.ItemClassification.Theme.Electrical", "UI.ItemClassification.Category.CraftingMaterial.Refined"], "/Game/Pioneer/Items/Salvage/ElectricalComponents/T_UI_Icon_Salvage_ElectricalComponents.T_UI_Icon_Salvage_ElectricalComponents"),
        ]),
        new ItemsSalvageBatch6UiMetaDataAsset("DA_UIMetaData_Salvage_ElephantObelisk", "/Game/Pioneer/Items/Salvage/ElephantObelisk_01/DA_UIMetaData_Salvage_ElephantObelisk", null,
        [
            new ItemsSalvageBatch6UiMetaDataItem("UIGameplayItemMetaDataItem_0", -9, null, 5, "/Game/Pioneer/UI/Localization/ST_SpecialTrinkets.ST_SpecialTrinkets", "ID_TRINKET_ELEPHANTOBELISK", null, "/Game/Pioneer/UI/Localization/ST_SpecialTrinkets.ST_SpecialTrinkets", "ID_TRINKET_ELEPHANTOBELISK_DESC", null, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld"], "/Game/Pioneer/Items/Salvage/ElephantObelisk_01/T_UI_Icon_Salvage_ElephantObelisk.T_UI_Icon_Salvage_ElephantObelisk"),
        ]),
        new ItemsSalvageBatch6UiMetaDataAsset("DA_UIMetaData_Salvage_EpicAscensionModule", "/Game/Pioneer/Items/Salvage/EpicAscensionModule/DA_UIMetaData_Salvage_EpicAscensionModule", null,
        [
            new ItemsSalvageBatch6UiMetaDataItem("UIGameplayItemMetaDataItem_0", -10, null, 6, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_AMPLIFICATION_MODULE_MK4", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_AMPLIFICATION_MODULE_MK4", null, ["UI.ItemClassification.Category.CraftingMaterial.Topside", "UI.ItemClassification.Theme.ARC"], "/Game/Pioneer/Items/Salvage/EpicAscensionModule/T_UI_Icon_Salvage_EpicAscensionModule.T_UI_Icon_Salvage_EpicAscensionModule"),
        ]),
        new ItemsSalvageBatch6UiMetaDataAsset("DA_UIMetaData_Salvage_EquatorialSundial", "/Game/Pioneer/Items/Salvage/EquatorialSundial/DA_UIMetaData_Salvage_EquatorialSundial", null,
        [
            new ItemsSalvageBatch6UiMetaDataItem("UIGameplayItemMetaDataItem_0", -9, null, 3, "/Game/Pioneer/UI/Localization/ST_SpecialTrinkets.ST_SpecialTrinkets", "ID_TRINKET_EQUATORIALSUNDAL", null, "/Game/Pioneer/UI/Localization/ST_SpecialTrinkets.ST_SpecialTrinkets", "ID_TRINKET_EQUATORIALSUNDAL_DESC", null, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld"], "/Game/Pioneer/Items/Salvage/EquatorialSundial/T_UI_Icon_Salvage_EquatorialSundial.T_UI_Icon_Salvage_EquatorialSundial"),
        ]),
    ];

    /// <summary>All 2 salvage animation data asset exports in batch 6.</summary>
    public static ImmutableArray<ItemsSalvageBatch6AnimationAsset> AnimationAssets { get; } =
    [
        new ItemsSalvageBatch6AnimationAsset("DA_Animation_Container_Candleberries", "/Game/Pioneer/Items/Salvage/Event_Item_Candleberries/DA_Animation_Container_Candleberries", "DA_Animation_Container_Candleberries", "ScriptImport:3e5eb6173cc15f29", 52L, "{\"BasePose\":{\"Value\":-1,\"IsNull\":false},\"PrimaryUseAnimations\":{\"Value\":-5,\"IsNull\":false},\"AnimationTag\":{\"TagName\":\"Animation.Item.Gadget.Handheld.Food\"},\"CombatLocomotionStyle\":1,\"RightHandItemShape\":1,\"RightHandItemSize\":7,\"LeftHandItemSize\":8}"),
        new ItemsSalvageBatch6AnimationAsset("DA_Animation_Gadget_Candleberries_Primary", "/Game/Pioneer/Items/Salvage/Event_Item_Candleberries/DA_Animation_Gadget_Candleberries_Primary", "DA_Animation_Gadget_Candleberries_Primary", "ScriptImport:1e6fbfdc95715811", 20L, "{\"CharacterGadgetAnimations\":{\"Action\":{\"Value\":-2,\"IsNull\":false},\"Loop\":{\"Value\":-3,\"IsNull\":false},\"Release\":{\"Value\":-1,\"IsNull\":false}}}"),
    ];
}
