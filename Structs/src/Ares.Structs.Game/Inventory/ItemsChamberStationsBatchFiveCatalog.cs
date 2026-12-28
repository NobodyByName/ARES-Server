using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_*</c> asset in items chamber stations batch 5.</summary>
public sealed record ItemsChamberStationsBatch5PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a station <c>DA_UIMetaData_*</c> package (nested
/// <c>UIGameplayItemMetaDataItem_*</c> and <c>UIGeneratorItemMetaDataItem_*</c> exports) in items
/// chamber stations batch 5. Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved
/// <c>PersistenceDataAsset</c> imports, and empty localized source strings remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsChamberStationsBatch5StationMetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    int UpgradeLevel,
    ImmutableArray<string> DisplayTags,
    string TinyIconPath,
    string IconPath,
    string BigIconPath,
    string? PersistenceDataAssetPath,
    string? GeneratorPersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Verified cooked properties for an unlock <c>DA_UIMetaData_*Unlock*</c> package (nested
/// <c>UIUnlockMetaDataItem_0</c> export) in items chamber stations batch 5. Undecoded outer
/// <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> imports, and empty
/// localized source strings remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsChamberStationsBatch5UnlockMetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Final batch of chamber station definitions (batch 5, 11 packages / 17 exports) extracted from
/// cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Items/ChamberStations/</c>.
/// Undecoded, unresolved, or empty fields remain explicitly <c>null</c>.
/// </summary>
public static class ItemsChamberStationsBatchFiveCatalog
{
    private const string NsChamberStations = "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations";
    private const string NsDescChamberStations = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_ChamberStations.ST_ItemDescriptions_ChamberStations";

    /// <summary><c>DA_Persistence_ModBench_02</c>.</summary>
    public static ItemsChamberStationsBatch5PersistenceDefinition PersistenceModBench02 { get; } = new(
        Name: "DA_Persistence_ModBench_02",
        DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/ModBench_02/DA_Persistence_ModBench_02",
        IdentifierTag: "Online.Item.ChamberStation.ModBench02",
        AssetId: -1803248853);

    /// <summary><c>DA_Persistence_ModBench_03</c>.</summary>
    public static ItemsChamberStationsBatch5PersistenceDefinition PersistenceModBench03 { get; } = new(
        Name: "DA_Persistence_ModBench_03",
        DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/ModBench_03/DA_Persistence_ModBench_03",
        IdentifierTag: "Online.Item.ChamberStation.ModBench03",
        AssetId: -1307439125);

    /// <summary><c>DA_Persistence_ChamberStation_ModBench_04</c>.</summary>
    public static ItemsChamberStationsBatch5PersistenceDefinition PersistenceModBench04 { get; } = new(
        Name: "DA_Persistence_ChamberStation_ModBench_04",
        DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/ModBench_04/DA_Persistence_ChamberStation_ModBench_04",
        IdentifierTag: "Online.Item.ChamberStation.ModBench_04",
        AssetId: 1542511922);

    /// <summary><c>DA_Persistence_ChamberStation_ModBench_05</c>.</summary>
    public static ItemsChamberStationsBatch5PersistenceDefinition PersistenceModBench05 { get; } = new(
        Name: "DA_Persistence_ChamberStation_ModBench_05",
        DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/ModBench_05/DA_Persistence_ChamberStation_ModBench_05",
        IdentifierTag: "Online.Item.ChamberStation.ModBench_05",
        AssetId: -1943704329);

    /// <summary><c>DA_Persistence_PotionStation_01</c>.</summary>
    public static ItemsChamberStationsBatch5PersistenceDefinition PersistencePotionStation01 { get; } = new(
        Name: "DA_Persistence_PotionStation_01",
        DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/PotionStation_01/DA_Persistence_PotionStation_01",
        IdentifierTag: "Online.Item.ChamberStation.PotionStation01",
        AssetId: -1840090314);

    /// <summary><c>DA_Persistence_ChamberStation_PotionStation_02</c>.</summary>
    public static ItemsChamberStationsBatch5PersistenceDefinition PersistencePotionStation02 { get; } = new(
        Name: "DA_Persistence_ChamberStation_PotionStation_02",
        DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/PotionStation_02/DA_Persistence_ChamberStation_PotionStation_02",
        IdentifierTag: "Online.Item.ChamberStation.PotionStation_02",
        AssetId: -1409422086);

    /// <summary><c>DA_Persistence_ChamberStation_PotionStation_03</c>.</summary>
    public static ItemsChamberStationsBatch5PersistenceDefinition PersistencePotionStation03 { get; } = new(
        Name: "DA_Persistence_ChamberStation_PotionStation_03",
        DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/PotionStation_03/DA_Persistence_ChamberStation_PotionStation_03",
        IdentifierTag: "Online.Item.ChamberStation.PotionStation_03",
        AssetId: 1157010858);

    /// <summary><c>DA_UIMetaData_PotionStation_01</c>.</summary>
    public static ItemsChamberStationsBatch5StationMetaDataDefinition UiPotionStation01 { get; } = new(
        Name: "DA_UIMetaData_PotionStation_01",
        DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/PotionStation_01/DA_UIMetaData_PotionStation_01",
        ItemNameNamespace: NsChamberStations,
        ItemNameKey: "ID_CHAMBERSTATIONS_MED_STATION",
        ItemNameSource: null,
        DescriptionNamespace: NsDescChamberStations,
        DescriptionKey: "ID_ITEMDESC_MEDSTATION",
        DescriptionSource: null,
        UpgradeLevel: 1,
        DisplayTags: [
            "UI.ItemClassification.Category.Generator",
        ],
        TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Regenerative.T_UI_Utility_Regenerative",
        IconPath: "/Game/Pioneer/Items/ChamberStations/PotionStation_01/T_UI_Icon_PotionStation_01.T_UI_Icon_PotionStation_01",
        BigIconPath: "/Game/Pioneer/Items/ChamberStations/PotionStation_01/T_UI_Icon_PotionStation_01.T_UI_Icon_PotionStation_01",
        PersistenceDataAssetPath: null,
        GeneratorPersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_ChamberStation_PotionStation_02</c>.</summary>
    public static ItemsChamberStationsBatch5StationMetaDataDefinition UiPotionStation02 { get; } = new(
        Name: "DA_UIMetaData_ChamberStation_PotionStation_02",
        DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/PotionStation_02/DA_UIMetaData_ChamberStation_PotionStation_02",
        ItemNameNamespace: NsChamberStations,
        ItemNameKey: "ID_CHAMBERSTATIONS_MED_STATION",
        ItemNameSource: null,
        DescriptionNamespace: NsDescChamberStations,
        DescriptionKey: "ID_ITEMDESC_MEDSTATION",
        DescriptionSource: null,
        UpgradeLevel: 2,
        DisplayTags: [
            "UI.ItemClassification.Category.Generator",
        ],
        TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Regenerative.T_UI_Utility_Regenerative",
        IconPath: "/Game/Pioneer/Items/ChamberStations/PotionStation_02/T_UI_Icon_ChamberStation_PotionStation_02.T_UI_Icon_ChamberStation_PotionStation_02",
        BigIconPath: "/Game/Pioneer/Items/ChamberStations/PotionStation_02/T_UI_Icon_ChamberStation_PotionStation_02.T_UI_Icon_ChamberStation_PotionStation_02",
        PersistenceDataAssetPath: null,
        GeneratorPersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_Unlock_PotionStation_01</c>.</summary>
    public static ItemsChamberStationsBatch5UnlockMetaDataDefinition UiUnlockPotionStation01 { get; } = new(
        Name: "DA_UIMetaData_Unlock_PotionStation_01",
        DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/PotionStation_01/DA_UIMetaData_Unlock_PotionStation_01",
        UnlockDescriptionNamespace: NsChamberStations,
        UnlockDescriptionKey: "ID_CHAMBERSTATIONS_REQUIRESMEDSTATION",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_ChamberStation_Unlock_PotionStation_02</c>.</summary>
    public static ItemsChamberStationsBatch5UnlockMetaDataDefinition UiUnlockPotionStation02 { get; } = new(
        Name: "DA_UIMetaData_ChamberStation_Unlock_PotionStation_02",
        DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/PotionStation_02/DA_UIMetaData_ChamberStation_Unlock_PotionStation_02",
        UnlockDescriptionNamespace: NsChamberStations,
        UnlockDescriptionKey: "ID_CHAMBERSTATIONS_REQUIRESLEVEL2",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All 7 extracted <c>DA_Persistence_*</c> definitions in items chamber stations batch 5.</summary>
    public static ImmutableArray<ItemsChamberStationsBatch5PersistenceDefinition> AllPersistence { get; } =
    [
        PersistenceModBench02,
        PersistenceModBench03,
        PersistenceModBench04,
        PersistenceModBench05,
        PersistencePotionStation01,
        PersistencePotionStation02,
        PersistencePotionStation03,
    ];

    /// <summary>All 2 extracted station <c>DA_UIMetaData_*</c> definitions in items chamber stations batch 5.</summary>
    public static ImmutableArray<ItemsChamberStationsBatch5StationMetaDataDefinition> AllStationMetaData { get; } =
    [
        UiPotionStation01,
        UiPotionStation02,
    ];

    /// <summary>All 2 extracted unlock <c>DA_UIMetaData_*Unlock*</c> definitions in items chamber stations batch 5.</summary>
    public static ImmutableArray<ItemsChamberStationsBatch5UnlockMetaDataDefinition> AllUnlockMetaData { get; } =
    [
        UiUnlockPotionStation01,
        UiUnlockPotionStation02,
    ];
}
