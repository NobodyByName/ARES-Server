using System.Collections.Immutable;

namespace Ares.Structs.Game.Items;

/// <summary>
/// Decoded string table reference for salvage item UI metadata.
/// Empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsSalvageBatch25StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Verified persistence identifier entry extracted from <c>DA_Persistence_Salvage_*</c> in batch 25.
/// </summary>
public sealed record ItemsSalvageBatch25PersistenceEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified gameplay item UI metadata export entry extracted from <c>DA_UIMetaData_Salvage_*</c> in batch 25.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads, empty <c>Source</c> strings, absent <c>QualityLevel</c> /
/// <c>TinyIcon</c>, and unresolved <c>PersistenceDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsSalvageBatch25UiMetaDataEntry(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ExportName,
    int SerialSize,
    string? PersistenceDataAsset,
    ItemsSalvageBatch25StringRef ItemName,
    ItemsSalvageBatch25StringRef Description,
    int? QualityLevel,
    ImmutableArray<string> DisplayTags,
    string? TinyIconPath,
    string IconPath,
    string BigIconPath);

/// <summary>
/// Extracted salvage item definitions (batch 25: 25 packages / 37 exports from
/// <c>/Game/Pioneer/Items/Salvage/</c>; 160 remaining of 1,130) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Undecoded outer exports, empty <c>Source</c> strings, absent fields, and unresolved import refs remain explicitly <c>null</c>.
/// </summary>
public static class ItemsSalvageBatch25Catalog
{
    private const string ItemNamesNamespace = "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames";
    private const string ItemNamesSalvageNamespace = "/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage";
    private const string SpecialTrinketsNamespace = "/Game/Pioneer/UI/Localization/ST_SpecialTrinkets.ST_SpecialTrinkets";
    private const string UseIndicatorsDescNamespace = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators";
    private const string ItemDescriptionsNamespace = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions";

    /// <summary>All 13 decoded persistence entries in batch 25 (<c>SignalAmplifier</c> is persistence-only in this batch).</summary>
    public static ImmutableArray<ItemsSalvageBatch25PersistenceEntry> PersistenceEntries { get; } = ImmutableArray.Create<ItemsSalvageBatch25PersistenceEntry>(
        new("DA_Persistence_Salvage_RustedBolts", "/Game/Pioneer/Items/Salvage/RustedBolts/DA_Persistence_Salvage_RustedBolts", 24, "Online.Item.Salvage.RustedBolts", 866985065),
        new("DA_Persistence_Salvage_RustedGear", "/Game/Pioneer/Items/Salvage/RustedGear/DA_Persistence_Salvage_RustedGear", 24, "Online.Item.Salvage.RustedGear", 287464378),
        new("DA_Persistence_Salvage_RustedTools", "/Game/Pioneer/Items/Salvage/RustedTools_01/DA_Persistence_Salvage_RustedTools", 24, "Online.Item.Salvage.RustedTools", -741882707),
        new("DA_Persistence_Salvage_RustedWeapon", "/Game/Pioneer/Items/Salvage/RustedWeapon/DA_Persistence_Salvage_RustedWeapon", 24, "Online.Item.Salvage.RustedWeapon", -1311488653),
        new("DA_Persistence_Salvage_SampleCleaner", "/Game/Pioneer/Items/Salvage/SampleCleaner/DA_Persistence_Salvage_SampleCleaner", 24, "Online.Item.Salvage.SampleCleaner", -1997648523),
        new("DA_Persistence_Salvage_ScrapMetal", "/Game/Pioneer/Items/Salvage/ScrapMetal/DA_Persistence_Salvage_ScrapMetal", 24, "Online.Item.Salvage.ScrapMetal", -1437131902),
        new("DA_Persistence_Salvage_SecurityCode", "/Game/Pioneer/Items/Salvage/SecurityCode/DA_Persistence_Salvage_SecurityCode", 24, "Online.Item.Salvage.SecurityCode", -700849739),
        new("DA_Persistence_Salvage_Seeds", "/Game/Pioneer/Items/Salvage/Seeds/DA_Persistence_Salvage_Seeds", 24, "Online.Item.Salvage.Seeds", 1051518749),
        new("DA_Persistence_Salvage_Sensors", "/Game/Pioneer/Items/Salvage/Sensors/DA_Persistence_Salvage_Sensors", 24, "Online.Item.Salvage.Sensors", -17247411),
        new("DA_Persistence_Salvage_Sextant", "/Game/Pioneer/Items/Salvage/Sextant/DA_Persistence_Salvage_Sextant", 24, "Online.Item.Salvage.Sextant", -1362534625),
        new("DA_Persistence_Salvage_SheetMetal", "/Game/Pioneer/Items/Salvage/SheetMetal/DA_Persistence_Salvage_SheetMetal", 24, "Online.Item.Salvage.SheetMetal", -730174445),
        new("DA_Persistence_Salvage_ShotgunParts", "/Game/Pioneer/Items/Salvage/ShotgunParts/DA_Persistence_Salvage_ShotgunParts", 24, "Online.Item.Salvage.ShotgunParts", 772095082),
        new("DA_Persistence_Salvage_SignalAmplifier", "/Game/Pioneer/Items/Salvage/SignalAmplifier/DA_Persistence_Salvage_SignalAmplifier", 24, "Online.Item.Salvage.SignalAmplifier", 731997966)
    );

    /// <summary>All 12 decoded UI metadata item exports in batch 25.</summary>
    public static ImmutableArray<ItemsSalvageBatch25UiMetaDataEntry> UiMetaDataEntries { get; } = ImmutableArray.Create<ItemsSalvageBatch25UiMetaDataEntry>(
        new("DA_UIMetaData_Salvage_RustedBolts", "/Game/Pioneer/Items/Salvage/RustedBolts/DA_UIMetaData_Salvage_RustedBolts", null, "UIGameplayItemMetaDataItem_0", 172, null, new(ItemNamesNamespace, "ID_ITEMNAMES_RUSTED_BOLTS", null), new(UseIndicatorsDescNamespace, "ID_ITEMDESC_RECYCLINGSCRAP", null), 2, ImmutableArray.Create(item1: "UI.ItemClassification.Category.CraftingMaterial.Recyclable", item2: "UI.ItemClassification.Theme.Industrial", item3: "UI.ItemClassification.Theme.Mechanical"), null, "/Game/Pioneer/Items/Salvage/RustedBolts/T_UI_Icon_Salvage_RustedBolts.T_UI_Icon_Salvage_RustedBolts", "/Game/Pioneer/Items/Salvage/RustedBolts/T_UI_Icon_Salvage_RustedBolts.T_UI_Icon_Salvage_RustedBolts"),
        new("DA_UIMetaData_Salvage_RustedGear", "/Game/Pioneer/Items/Salvage/RustedGear/DA_UIMetaData_Salvage_RustedGear", null, "UIGameplayItemMetaDataItem_0", 163, null, new(ItemNamesNamespace, "ID_ITEMNAMES_RUSTED_GEAR", null), new(UseIndicatorsDescNamespace, "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ImmutableArray.Create("UI.ItemClassification.Theme.Industrial", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"), null, "/Game/Pioneer/Items/Salvage/RustedGear/T_UI_Icon_Salvage_RustedGear.T_UI_Icon_Salvage_RustedGear", "/Game/Pioneer/Items/Salvage/RustedGear/T_UI_Icon_Salvage_RustedGear.T_UI_Icon_Salvage_RustedGear"),
        new("DA_UIMetaData_Salvage_RustedTools", "/Game/Pioneer/Items/Salvage/RustedTools_01/DA_UIMetaData_Salvage_RustedTools", null, "UIGameplayItemMetaDataItem_0", 172, null, new(ItemNamesNamespace, "ID_ITEMNAMES_RUSTED_TOOLS", null), new(UseIndicatorsDescNamespace, "ID_ITEMDESC_RECYCLINGSCRAP", null), 3, ImmutableArray.Create(item1: "UI.ItemClassification.Theme.Mechanical", item2: "UI.ItemClassification.Category.CraftingMaterial.Recyclable", item3: "UI.ItemClassification.Theme.Industrial"), null, "/Game/Pioneer/Items/Salvage/RustedTools_01/T_UI_Icon_Salvage_RustedTools.T_UI_Icon_Salvage_RustedTools", "/Game/Pioneer/Items/Salvage/RustedTools_01/T_UI_Icon_Salvage_RustedTools.T_UI_Icon_Salvage_RustedTools"),
        new("DA_UIMetaData_Salvage_RustedWeapon", "/Game/Pioneer/Items/Salvage/RustedWeapon/DA_UIMetaData_Salvage_RustedWeapon", null, "UIGameplayItemMetaDataItem_0", 167, null, new(ItemNamesNamespace, "ID_ITEMNAMES_UNUSABLE_WEAPON", null), new(UseIndicatorsDescNamespace, "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ImmutableArray.Create("UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Security"), null, "/Game/Pioneer/Items/Salvage/RustedWeapon/T_UI_Icon_Salvage_RustedWeapon.T_UI_Icon_Salvage_RustedWeapon", "/Game/Pioneer/Items/Salvage/RustedWeapon/T_UI_Icon_Salvage_RustedWeapon.T_UI_Icon_Salvage_RustedWeapon"),
        new("DA_UIMetaData_Salvage_SampleCleaner", "/Game/Pioneer/Items/Salvage/SampleCleaner/DA_UIMetaData_Salvage_SampleCleaner", null, "UIGameplayItemMetaDataItem_0", 166, null, new(ItemNamesNamespace, "ID_ITEMNAMES_SAMPLE_CLEANER", null), new(UseIndicatorsDescNamespace, "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ImmutableArray.Create("UI.ItemClassification.Theme.Exodus", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"), null, "/Game/Pioneer/Items/Salvage/SampleCleaner/T_UI_Icon_Salvage_SampleCleaner.T_UI_Icon_Salvage_SampleCleaner", "/Game/Pioneer/Items/Salvage/SampleCleaner/T_UI_Icon_Salvage_SampleCleaner.T_UI_Icon_Salvage_SampleCleaner"),
        new("DA_UIMetaData_Salvage_ScrapMetal", "/Game/Pioneer/Items/Salvage/ScrapMetal/DA_UIMetaData_Salvage_ScrapMetal", null, "UIGameplayItemMetaDataItem_0", 186, null, new(ItemNamesNamespace, "ID_ITEMNAMES_METAL_PARTS", null), new(UseIndicatorsDescNamespace, "ID_ITEMDESC_CRAFTINGBROAD", null), 1, ImmutableArray.Create("UI.ItemClassification.Category.CraftingMaterial.Basic", "UI.ItemClassification.Theme.Mechanical", "UI.ItemClassification.Theme.Industrial", "UI.ItemClassification.Theme.Electrical", "UI.ItemClassification.Theme.Technological"), null, "/Game/Pioneer/Items/Salvage/ScrapMetal/T_UI_Icon_Salvage_ScrapMetal.T_UI_Icon_Salvage_ScrapMetal", "/Game/Pioneer/Items/Salvage/ScrapMetal/T_UI_Icon_Salvage_ScrapMetal.T_UI_Icon_Salvage_ScrapMetal"),
        new("DA_UIMetaData_Salvage_SecurityCode", "/Game/Pioneer/Items/Salvage/SecurityCode/DA_UIMetaData_Salvage_SecurityCode", null, "UIGameplayItemMetaDataItem_0", 241, null, new(ItemNamesNamespace, "ID_ITEMNAMES_SECURITY_CODE", null), new(ItemDescriptionsNamespace, "ID_ITEMDESC_SECURITYCODE", null), null, ImmutableArray.Create(item: "UI.ItemClassification.Category.Utility.Key"), null, "/Game/Pioneer/Items/Shared/SecurityCode_01/T_UI_Icon_Salvage_AncientFortSecurityCode.T_UI_Icon_Salvage_AncientFortSecurityCode", "/Game/Pioneer/Items/Shared/SecurityCode_01/T_UI_Icon_Salvage_AncientFortSecurityCode.T_UI_Icon_Salvage_AncientFortSecurityCode"),
        new("DA_UIMetaData_Salvage_Seeds", "/Game/Pioneer/Items/Salvage/Seeds/DA_UIMetaData_Salvage_Seeds", null, "UIGameplayItemMetaDataItem_0", 199, null, new(ItemNamesSalvageNamespace, "ID_ITEMNAMES_SALVAGE_ASSORTED_SEEDS", null), new(UseIndicatorsDescNamespace, "ID_ITEMDESCRIPTIONS_USEINDICATORS_SEEDS_DESCRIPTION", null), 1, ImmutableArray.Create("UI.ItemClassification.Theme.Nature", "UI.ItemClassification.Category.Misc.Nature"), null, "/Game/Pioneer/Items/Salvage/Seeds/T_UI_Icon_Salvage_Seeds.T_UI_Icon_Salvage_Seeds", "/Game/Pioneer/Items/Salvage/Seeds/T_UI_Icon_Salvage_Seeds.T_UI_Icon_Salvage_Seeds"),
        new("DA_UIMetaData_Salvage_Sensors", "/Game/Pioneer/Items/Salvage/Sensors/DA_UIMetaData_Salvage_Sensors", null, "UIGameplayItemMetaDataItem_0", 161, null, new(ItemNamesNamespace, "ID_ITEMNAMES_SENSORS", null), new(UseIndicatorsDescNamespace, "ID_ITEMDESC_CRAFTING", null), 3, ImmutableArray.Create(item1: "UI.ItemClassification.Category.CraftingMaterial.Topside", item2: "UI.ItemClassification.Theme.Security", item3: "UI.ItemClassification.Theme.Technological"), null, "/Game/Pioneer/Items/Salvage/Sensors/T_UI_Icon_Salvage_Sensors.T_UI_Icon_Salvage_Sensors", "/Game/Pioneer/Items/Salvage/Sensors/T_UI_Icon_Salvage_Sensors.T_UI_Icon_Salvage_Sensors"),
        new("DA_UIMetaData_Salvage_Sextant", "/Game/Pioneer/Items/Salvage/Sextant/DA_UIMetaData_Salvage_Sextant", null, "UIGameplayItemMetaDataItem_0", 154, null, new(SpecialTrinketsNamespace, "ID_TRINKET_SEXTANT", null), new(SpecialTrinketsNamespace, "ID_TRINKET_SEXTANT_DESC", null), 2, ImmutableArray.Create("UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld"), null, "/Game/Pioneer/Items/Salvage/Sextant/T_UI_Icon_Salvage_Sextant.T_UI_Icon_Salvage_Sextant", "/Game/Pioneer/Items/Salvage/Sextant/T_UI_Icon_Salvage_Sextant.T_UI_Icon_Salvage_Sextant"),
        new("DA_UIMetaData_Salvage_SheetMetal", "/Game/Pioneer/Items/Salvage/SheetMetal/DA_UIMetaData_Salvage_SheetMetal", null, "UIGameplayItemMetaDataItem_0", 148, null, new(ItemNamesNamespace, "ID_ITEMNAMES_SHEETMETAL", null), new(UseIndicatorsDescNamespace, "ID_ITEMDESC_CRAFTING", null), 1, ImmutableArray.Create(item: "UI.ItemClassification.Category.CraftingMaterial.Basic"), null, "/Game/Pioneer/Items/Salvage/SheetMetal/T_UI_Icon_Salvage_SheetMetal.T_UI_Icon_Salvage_SheetMetal", "/Game/Pioneer/Items/Salvage/SheetMetal/T_UI_Icon_Salvage_SheetMetal.T_UI_Icon_Salvage_SheetMetal"),
        new("DA_UIMetaData_Salvage_ShotgunParts", "/Game/Pioneer/Items/Salvage/ShotgunParts/DA_UIMetaData_Salvage_ShotgunParts", null, "UIGameplayItemMetaDataItem_0", 171, null, new(ItemNamesNamespace, "ID_ITEMNAMES_SHOTGUN_PARTS", null), new(ItemDescriptionsNamespace, "ID_ITEMDESC_SHOTGUNPARTS", null), 3, ImmutableArray.Create(item1: "UI.ItemClassification.Category.CraftingMaterial.Topside", item2: "UI.ItemClassification.Theme.Raider", item3: "UI.ItemClassification.Theme.Security"), null, "/Game/Pioneer/Items/Salvage/ShotgunParts/T_UI_Icon_Salvage_ShotgunParts.T_UI_Icon_Salvage_ShotgunParts", "/Game/Pioneer/Items/Salvage/ShotgunParts/T_UI_Icon_Salvage_ShotgunParts.T_UI_Icon_Salvage_ShotgunParts")
    );
}
