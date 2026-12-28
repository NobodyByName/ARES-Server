using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_Salvage_*</c> asset in items salvage batch 1.</summary>
public sealed record ItemsSalvageBatch1PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked trait entry inside a salvage UI metadata export.</summary>
public sealed record ItemsSalvageBatch1TraitDefinition(
    int DisplayType,
    string? DescriptionNamespace,
    string? DescriptionKey,
    string? DescriptionSource,
    double ModifierValue);

/// <summary>
/// Verified cooked properties for a nested <c>UIGameplayItemMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_Salvage_*</c> package in items salvage batch 1. Undecoded outer
/// <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> import
/// references, empty localized source strings, and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsSalvageBatch1MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string? ItemNameNamespace,
    string? ItemNameKey,
    string? ItemNameSource,
    string? DescriptionNamespace,
    string? DescriptionKey,
    string? DescriptionSource,
    int? QualityLevel,
    ImmutableArray<string>? DisplayTags,
    string? IconPath,
    string? BigIconPath,
    ImmutableArray<ItemsSalvageBatch1TraitDefinition>? Traits,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Items salvage batch 1 (25 packages / 37 exports: 13 <c>DA_Persistence_Salvage_*</c> and
/// 12 <c>DA_UIMetaData_Salvage_*</c>) extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640)
/// assets under <c>/Game/Pioneer/Items/Salvage/</c>. Undecoded, absent, unresolved, or empty
/// fields remain explicitly <c>null</c>.
/// </summary>
public static class ItemsSalvageBatchOneCatalog
{
    private const string NsNames = "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames";
    private const string NsDesc = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions";
    private const string NsDescUseIndicators = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators";

    /// <summary><c>DA_Persistence_Salvage_ARCMemoryCard</c>.</summary>
    public static ItemsSalvageBatch1PersistenceDefinition PersistenceARCMemoryCard { get; } = new(
        Name: "DA_Persistence_Salvage_ARCMemoryCard",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/ARCMemoryCard/DA_Persistence_Salvage_ARCMemoryCard",
        IdentifierTag: "Online.Item.Salvage.ARCMemoryCard",
        AssetId: 1923062356);

    /// <summary><c>DA_UIMetaData_Salvage_ARCMemoryCard</c>.</summary>
    public static ItemsSalvageBatch1MetaDataDefinition UiARCMemoryCard { get; } = new(
        Name: "DA_UIMetaData_Salvage_ARCMemoryCard",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/ARCMemoryCard/DA_UIMetaData_Salvage_ARCMemoryCard",
        ItemNameNamespace: NsNames,
        ItemNameKey: "ID_ITEMNAMES_ARCMEMORYCARD",
        ItemNameSource: null,
        DescriptionNamespace: NsDesc,
        DescriptionKey: "ID_ITEMDESCRIPTIONS_ARCMEMORYCARD_DESCRIPTION",
        DescriptionSource: null,
        QualityLevel: 4,
        DisplayTags: ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.Misc.StudyItem"],
        IconPath: "/Game/Pioneer/Items/Salvage/ARCMemoryCard/T_UI_Icon_Salvage_ARCMemoryCard.T_UI_Icon_Salvage_ARCMemoryCard",
        BigIconPath: "/Game/Pioneer/Items/Salvage/ARCMemoryCard/T_UI_Icon_Salvage_ARCMemoryCard.T_UI_Icon_Salvage_ARCMemoryCard",
        Traits: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Salvage_ARCRaidToken</c>.</summary>
    public static ItemsSalvageBatch1PersistenceDefinition PersistenceARCRaidToken { get; } = new(
        Name: "DA_Persistence_Salvage_ARCRaidToken",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/ARCRaidToken/DA_Persistence_Salvage_ARCRaidToken",
        IdentifierTag: "Online.Item.Salvage.ARCRaidToken",
        AssetId: 1814042366);

    /// <summary><c>DA_Persistence_Salvage_Accordion_01</c>.</summary>
    public static ItemsSalvageBatch1PersistenceDefinition PersistenceAccordion01 { get; } = new(
        Name: "DA_Persistence_Salvage_Accordion_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Accordion_01/DA_Persistence_Salvage_Accordion_01",
        IdentifierTag: "Online.Item.Salvage.Accordion_01",
        AssetId: -141877207);

    /// <summary><c>DA_UIMetaData_Salvage_Accordion_01</c>.</summary>
    public static ItemsSalvageBatch1MetaDataDefinition UiAccordion01 { get; } = new(
        Name: "DA_UIMetaData_Salvage_Accordion_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Accordion_01/DA_UIMetaData_Salvage_Accordion_01",
        ItemNameNamespace: NsNames,
        ItemNameKey: "ST_ITEMNAMES_BROKENACCORDION",
        ItemNameSource: null,
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_RECYCLINGBROAD",
        DescriptionSource: null,
        QualityLevel: 3,
        DisplayTags: ["UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"],
        IconPath: "/Game/Pioneer/Items/Salvage/Accordion_01/T_UI_Icon_Salvage_Accordion_01.T_UI_Icon_Salvage_Accordion_01",
        BigIconPath: "/Game/Pioneer/Items/Salvage/Accordion_01/T_UI_Icon_Salvage_Accordion_01.T_UI_Icon_Salvage_Accordion_01",
        Traits: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Salvage_AdvancedARCPowercell</c>.</summary>
    public static ItemsSalvageBatch1PersistenceDefinition PersistenceAdvancedARCPowercell { get; } = new(
        Name: "DA_Persistence_Salvage_AdvancedARCPowercell",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AdvancedARCPowercell/DA_Persistence_Salvage_AdvancedARCPowercell",
        IdentifierTag: "Online.Item.Salvage.AdvancedARCPowercell",
        AssetId: 246081482);

    /// <summary><c>DA_UIMetaData_Salvage_AdvancedARCPowercell</c>.</summary>
    public static ItemsSalvageBatch1MetaDataDefinition UiAdvancedARCPowercell { get; } = new(
        Name: "DA_UIMetaData_Salvage_AdvancedARCPowercell",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AdvancedARCPowercell/DA_UIMetaData_Salvage_AdvancedARCPowercell",
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage",
        ItemNameKey: "ID_ITEMNAMES_SALVAGE_ADVANCED_ARC_POWERCELL",
        ItemNameSource: null,
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESCRIPTIONS_USEINDICATORS_ADVANCED_ARC_POWERCELL_DESCRIPTION",
        DescriptionSource: null,
        QualityLevel: 3,
        DisplayTags: ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Topside"],
        IconPath: "/Game/Pioneer/Items/Salvage/AdvancedARCPowercell/T_UI_Icon_Salvage_AdvancedARCPowercell.T_UI_Icon_Salvage_AdvancedARCPowercell",
        BigIconPath: "/Game/Pioneer/Items/Salvage/AdvancedARCPowercell/T_UI_Icon_Salvage_AdvancedARCPowercell.T_UI_Icon_Salvage_AdvancedARCPowercell",
        Traits: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Salvage_AdvancedElectricalComponents</c>.</summary>
    public static ItemsSalvageBatch1PersistenceDefinition PersistenceAdvancedElectricalComponents { get; } = new(
        Name: "DA_Persistence_Salvage_AdvancedElectricalComponents",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AdvancedElectricalComponents/DA_Persistence_Salvage_AdvancedElectricalComponents",
        IdentifierTag: "Online.Item.Salvage.AdvancedElectricalComponents",
        AssetId: -770265029);

    /// <summary><c>DA_UIMetaData_Salvage_AdvancedElectricalComponents</c>.</summary>
    public static ItemsSalvageBatch1MetaDataDefinition UiAdvancedElectricalComponents { get; } = new(
        Name: "DA_UIMetaData_Salvage_AdvancedElectricalComponents",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AdvancedElectricalComponents/DA_UIMetaData_Salvage_AdvancedElectricalComponents",
        ItemNameNamespace: NsNames,
        ItemNameKey: "ID_ITEMNAMES_ADVANCED_ELECTRICAL_COMPONENTS",
        ItemNameSource: null,
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESCRIPTIONS_USEINDICATORS_MECHANICAL_COMPONENTS",
        DescriptionSource: null,
        QualityLevel: 3,
        DisplayTags: ["UI.ItemClassification.Theme.Electrical", "UI.ItemClassification.Category.CraftingMaterial.Refined"],
        IconPath: "/Game/Pioneer/Items/Salvage/AdvancedElectricalComponents/T_UI_Icon_Salvage_AdvancedElectricalComponents.T_UI_Icon_Salvage_AdvancedElectricalComponents",
        BigIconPath: "/Game/Pioneer/Items/Salvage/AdvancedElectricalComponents/T_UI_Icon_Salvage_AdvancedElectricalComponents.T_UI_Icon_Salvage_AdvancedElectricalComponents",
        Traits: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Salvage_AdvancedGunParts</c>.</summary>
    public static ItemsSalvageBatch1PersistenceDefinition PersistenceAdvancedGunParts { get; } = new(
        Name: "DA_Persistence_Salvage_AdvancedGunParts",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AdvancedGunParts/DA_Persistence_Salvage_AdvancedGunParts",
        IdentifierTag: "Online.Item.Salvage.AdvancedGunParts",
        AssetId: -926389249);

    /// <summary><c>DA_UIMetaData_Salvage_AdvancedGunParts</c>.</summary>
    public static ItemsSalvageBatch1MetaDataDefinition UiAdvancedGunParts { get; } = new(
        Name: "DA_UIMetaData_Salvage_AdvancedGunParts",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AdvancedGunParts/DA_UIMetaData_Salvage_AdvancedGunParts",
        ItemNameNamespace: NsNames,
        ItemNameKey: "ID_ITEMNAMES_ADVANCED_MECHANICAL_COMPONENTS",
        ItemNameSource: null,
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_CRAFTINGADVANCEDWEAPONSRECYCLING",
        DescriptionSource: null,
        QualityLevel: 3,
        DisplayTags: ["UI.ItemClassification.Theme.Mechanical", "UI.ItemClassification.Category.CraftingMaterial.Refined"],
        IconPath: "/Game/Pioneer/Items/Salvage/AdvancedGunParts/T_UI_Icon_Salvage_AdvancedGunParts.T_UI_Icon_Salvage_AdvancedGunParts",
        BigIconPath: "/Game/Pioneer/Items/Salvage/AdvancedGunParts/T_UI_Icon_Salvage_AdvancedGunParts.T_UI_Icon_Salvage_AdvancedGunParts",
        Traits: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Salvage_AlarmClock</c>.</summary>
    public static ItemsSalvageBatch1PersistenceDefinition PersistenceAlarmClock { get; } = new(
        Name: "DA_Persistence_Salvage_AlarmClock",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AlarmClock/DA_Persistence_Salvage_AlarmClock",
        IdentifierTag: "Online.Item.Salvage.AlarmClock",
        AssetId: -428713325);

    /// <summary><c>DA_UIMetaData_Salvage_AlarmClock</c>.</summary>
    public static ItemsSalvageBatch1MetaDataDefinition UiAlarmClock { get; } = new(
        Name: "DA_UIMetaData_Salvage_AlarmClock",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AlarmClock/DA_UIMetaData_Salvage_AlarmClock",
        ItemNameNamespace: NsNames,
        ItemNameKey: "ID_ITEMNAMES_ALARM_CLOCK",
        ItemNameSource: null,
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_RECYCLINGBROAD",
        DescriptionSource: null,
        QualityLevel: 3,
        DisplayTags: ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Residential"],
        IconPath: "/Game/Pioneer/Items/Salvage/AlarmClock/T_UI_Icon_Salvage_AlarmClock.T_UI_Icon_Salvage_AlarmClock",
        BigIconPath: "/Game/Pioneer/Items/Salvage/AlarmClock/T_UI_Icon_Salvage_AlarmClock.T_UI_Icon_Salvage_AlarmClock",
        Traits: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Salvage_AncientFortSecurityCode</c>.</summary>
    public static ItemsSalvageBatch1PersistenceDefinition PersistenceAncientFortSecurityCode { get; } = new(
        Name: "DA_Persistence_Salvage_AncientFortSecurityCode",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AncientFortSecurityCode/DA_Persistence_Salvage_AncientFortSecurityCode",
        IdentifierTag: "Online.Item.Salvage.AncientFortSecurityCode",
        AssetId: -2134681974);

    /// <summary><c>DA_UIMetaData_Salvage_AncientFortSecurityCode</c>.</summary>
    public static ItemsSalvageBatch1MetaDataDefinition UiAncientFortSecurityCode { get; } = new(
        Name: "DA_UIMetaData_Salvage_AncientFortSecurityCode",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AncientFortSecurityCode/DA_UIMetaData_Salvage_AncientFortSecurityCode",
        ItemNameNamespace: NsNames,
        ItemNameKey: "ID_ITEMNAMES_ANCIENT_FORT_SECURITY_CODE",
        ItemNameSource: null,
        DescriptionNamespace: NsDesc,
        DescriptionKey: "ID_ITEMDESC_SECURITYCODE",
        DescriptionSource: null,
        QualityLevel: null,
        DisplayTags: ["UI.ItemClassification.Category.Utility.Key"],
        IconPath: "/Game/Pioneer/Items/Shared/SecurityCode_01/T_UI_Icon_Salvage_AncientFortSecurityCode.T_UI_Icon_Salvage_AncientFortSecurityCode",
        BigIconPath: "/Game/Pioneer/Items/Shared/SecurityCode_01/T_UI_Icon_Salvage_AncientFortSecurityCode.T_UI_Icon_Salvage_AncientFortSecurityCode",
        Traits: [new ItemsSalvageBatch1TraitDefinition(DisplayType: 1, DescriptionNamespace: NsDescUseIndicators, DescriptionKey: "ID_ITEMDESCRIPTIONS_USEINDICATORS_USED_LOCKED_GATE", DescriptionSource: null, ModifierValue: 0.0)],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Salvage_AntiSeptic</c>.</summary>
    public static ItemsSalvageBatch1PersistenceDefinition PersistenceAntiSeptic { get; } = new(
        Name: "DA_Persistence_Salvage_AntiSeptic",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AntiSeptic/DA_Persistence_Salvage_AntiSeptic",
        IdentifierTag: "Online.Item.Salvage.AntiSeptic",
        AssetId: 1332241414);

    /// <summary><c>DA_UIMetaData_Salvage_AntiSeptic</c>.</summary>
    public static ItemsSalvageBatch1MetaDataDefinition UiAntiSeptic { get; } = new(
        Name: "DA_UIMetaData_Salvage_AntiSeptic",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AntiSeptic/DA_UIMetaData_Salvage_AntiSeptic",
        ItemNameNamespace: NsNames,
        ItemNameKey: "ID_ITEMNAMES_ANTISEPTIC",
        ItemNameSource: null,
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_INDIRECTMEDSRECYCLINGCHEMICALS",
        DescriptionSource: null,
        QualityLevel: 3,
        DisplayTags: ["UI.ItemClassification.Theme.Medical", "UI.ItemClassification.Category.CraftingMaterial.Refined"],
        IconPath: "/Game/Pioneer/Items/Salvage/AntiSeptic/T_UI_Icon_Salvage_AntiSeptic.T_UI_Icon_Salvage_AntiSeptic",
        BigIconPath: "/Game/Pioneer/Items/Salvage/AntiSeptic/T_UI_Icon_Salvage_AntiSeptic.T_UI_Icon_Salvage_AntiSeptic",
        Traits: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Salvage_ArcCoolant_01</c>.</summary>
    public static ItemsSalvageBatch1PersistenceDefinition PersistenceArcCoolant01 { get; } = new(
        Name: "DA_Persistence_Salvage_ArcCoolant_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/ArcCoolant_01/DA_Persistence_Salvage_ArcCoolant_01",
        IdentifierTag: "Online.Item.Salvage.Mat_Intact_Baron_Reagents",
        AssetId: 421801273);

    /// <summary><c>DA_UIMetaData_Salvage_ArcCoolant_01</c>.</summary>
    public static ItemsSalvageBatch1MetaDataDefinition UiArcCoolant01 { get; } = new(
        Name: "DA_UIMetaData_Salvage_ArcCoolant_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/ArcCoolant_01/DA_UIMetaData_Salvage_ArcCoolant_01",
        ItemNameNamespace: NsNames,
        ItemNameKey: "ID_ITEMNAMES_ARC_COOLANT",
        ItemNameSource: null,
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_RECYCLINGBROAD",
        DescriptionSource: null,
        QualityLevel: 3,
        DisplayTags: ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"],
        IconPath: "/Game/Pioneer/Items/Salvage/ArcCoolant_01/T_UI_Icon_Salvage_ArcCoolant_01.T_UI_Icon_Salvage_ArcCoolant_01",
        BigIconPath: "/Game/Pioneer/Items/Salvage/ArcCoolant_01/T_UI_Icon_Salvage_ArcCoolant_01.T_UI_Icon_Salvage_ArcCoolant_01",
        Traits: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Salvage_ArcImpureCoolant_01</c>.</summary>
    public static ItemsSalvageBatch1PersistenceDefinition PersistenceArcImpureCoolant01 { get; } = new(
        Name: "DA_Persistence_Salvage_ArcImpureCoolant_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/ArcImpureCoolant_01/DA_Persistence_Salvage_ArcImpureCoolant_01",
        IdentifierTag: "Online.Item.Salvage.Mat_Baron_Reagents",
        AssetId: 1729534311);

    /// <summary><c>DA_UIMetaData_Salvage_ArcImpureCoolant_01</c>.</summary>
    public static ItemsSalvageBatch1MetaDataDefinition UiArcImpureCoolant01 { get; } = new(
        Name: "DA_UIMetaData_Salvage_ArcImpureCoolant_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/ArcImpureCoolant_01/DA_UIMetaData_Salvage_ArcImpureCoolant_01",
        ItemNameNamespace: NsNames,
        ItemNameKey: "ID_ITEMNAMES_IMPURE_ARC_COOLANT",
        ItemNameSource: null,
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_RECYCLINGBROAD",
        DescriptionSource: null,
        QualityLevel: 2,
        DisplayTags: ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"],
        IconPath: "/Game/Pioneer/Items/Salvage/ArcImpureCoolant_01/T_UI_Icon_Salvage_ArcImpureCoolant_01.T_UI_Icon_Salvage_ArcImpureCoolant_01",
        BigIconPath: "/Game/Pioneer/Items/Salvage/ArcImpureCoolant_01/T_UI_Icon_Salvage_ArcImpureCoolant_01.T_UI_Icon_Salvage_ArcImpureCoolant_01",
        Traits: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Salvage_ArchiveDeskLamp</c>.</summary>
    public static ItemsSalvageBatch1PersistenceDefinition PersistenceArchiveDeskLamp { get; } = new(
        Name: "DA_Persistence_Salvage_ArchiveDeskLamp",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/ArchiveDeskLamp/DA_Persistence_Salvage_ArchiveDeskLamp",
        IdentifierTag: "Online.Item.Salvage.ArchiveDeskLamp",
        AssetId: 922990939);

    /// <summary><c>DA_UIMetaData_Salvage_ArchiveDeskLamp</c>.</summary>
    public static ItemsSalvageBatch1MetaDataDefinition UiArchiveDeskLamp { get; } = new(
        Name: "DA_UIMetaData_Salvage_ArchiveDeskLamp",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/ArchiveDeskLamp/DA_UIMetaData_Salvage_ArchiveDeskLamp",
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture",
        ItemNameKey: "ID_OUTPOST_FURNITURE_CA_LAMPDESK_01_A",
        ItemNameSource: null,
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_SELLINGLOW",
        DescriptionSource: null,
        QualityLevel: 4,
        DisplayTags: ["UI.ItemClassification.Theme.Commercial", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld"],
        IconPath: "/Game/Pioneer/Items/Salvage/ArchiveDeskLamp/T_UI_Icon_Salvage_ArchiveDeskLamp.T_UI_Icon_Salvage_ArchiveDeskLamp",
        BigIconPath: "/Game/Pioneer/Items/Salvage/ArchiveDeskLamp/T_UI_Icon_Salvage_ArchiveDeskLamp.T_UI_Icon_Salvage_ArchiveDeskLamp",
        Traits: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_Persistence_Salvage_AscensionFragments</c>.</summary>
    public static ItemsSalvageBatch1PersistenceDefinition PersistenceAscensionFragments { get; } = new(
        Name: "DA_Persistence_Salvage_AscensionFragments",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AscensionFragments/DA_Persistence_Salvage_AscensionFragments",
        IdentifierTag: "Online.Item.Salvage.AscensionFragments",
        AssetId: 1358208668);

    /// <summary><c>DA_UIMetaData_Salvage_AscensionFragments</c>.</summary>
    public static ItemsSalvageBatch1MetaDataDefinition UiAscensionFragments { get; } = new(
        Name: "DA_UIMetaData_Salvage_AscensionFragments",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AscensionFragments/DA_UIMetaData_Salvage_AscensionFragments",
        ItemNameNamespace: NsNames,
        ItemNameKey: "ID_ITEMNAMES_ASCENSIONFRAGMENTS",
        ItemNameSource: null,
        DescriptionNamespace: NsDesc,
        DescriptionKey: "ID_ITEMDESCRIPTIONS_ASCENSIONFRAGMENTS_DESCRIPTION",
        DescriptionSource: null,
        QualityLevel: 4,
        DisplayTags: ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Topside"],
        IconPath: "/Game/Pioneer/Items/Salvage/AscensionFragments/T_UI_Icon_Salvage_AscensionFragments.T_UI_Icon_Salvage_AscensionFragments",
        BigIconPath: "/Game/Pioneer/Items/Salvage/AscensionFragments/T_UI_Icon_Salvage_AscensionFragments.T_UI_Icon_Salvage_AscensionFragments",
        Traits: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All 13 extracted <c>DA_Persistence_Salvage_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<ItemsSalvageBatch1PersistenceDefinition> AllPersistence { get; } =
    [
        PersistenceARCMemoryCard,
        PersistenceARCRaidToken,
        PersistenceAccordion01,
        PersistenceAdvancedARCPowercell,
        PersistenceAdvancedElectricalComponents,
        PersistenceAdvancedGunParts,
        PersistenceAlarmClock,
        PersistenceAncientFortSecurityCode,
        PersistenceAntiSeptic,
        PersistenceArcCoolant01,
        PersistenceArcImpureCoolant01,
        PersistenceArchiveDeskLamp,
        PersistenceAscensionFragments
    ];

    /// <summary>All 12 extracted <c>DA_UIMetaData_Salvage_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<ItemsSalvageBatch1MetaDataDefinition> AllMetaData { get; } =
    [
        UiARCMemoryCard,
        UiAccordion01,
        UiAdvancedARCPowercell,
        UiAdvancedElectricalComponents,
        UiAdvancedGunParts,
        UiAlarmClock,
        UiAncientFortSecurityCode,
        UiAntiSeptic,
        UiArcCoolant01,
        UiArcImpureCoolant01,
        UiArchiveDeskLamp,
        UiAscensionFragments
    ];
}
