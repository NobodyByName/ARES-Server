using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked 3D vector for an outpost furniture asset in batch 12.</summary>
public sealed record ItemsOutpostBatch12Vector3(double X, double Y, double Z);

/// <summary>Verified cooked Euler rotation for an outpost furniture slot in batch 12.</summary>
public sealed record ItemsOutpostBatch12Rotator(double Pitch, double Yaw, double Roll);

/// <summary>
/// Verified cooked slot entry for an outpost furniture asset in batch 12.
/// Unresolved <c>SlotDataAsset</c> import targets remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsOutpostBatch12SlotDefinition(
    ItemsOutpostBatch12Vector3? Location,
    ItemsOutpostBatch12Rotator? Rotation,
    int? SlotDataAssetImport,
    string? SlotDataAssetPath,
    int? GridOrder);

/// <summary>Verified cooked <c>DA_Persistence_OutpostFurniture_*</c> entry in batch 12.</summary>
public sealed record ItemsOutpostBatch12PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked <c>DA_UIMetaData_OutpostFurniture_*</c> entry in batch 12.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c>
/// imports, empty localization <c>Source</c> strings, and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsOutpostBatch12UiMetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string? OuterMetaData,
    int? PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    string? IconPath,
    string? DisplayNameNamespace,
    string? DisplayNameKey,
    ImmutableArray<string> DisplayTags,
    int? QualityLevel);

/// <summary>
/// Verified cooked <c>DA_OutpostFurniture_*</c> entry in batch 12.
/// Unresolved <c>PersistenceDataAsset</c> imports and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsOutpostBatch12FurnitureDefinition(
    string Name,
    string DataAssetPackage,
    int? ItemType,
    string? ActorClassPath,
    string? MeshPath,
    ItemsOutpostBatch12Vector3? OffsetTranslation,
    ItemsOutpostBatch12Vector3? SlotAlignment,
    double? RandomYawRange,
    bool? AutomaticallyCalculateSizeTags,
    ImmutableArray<ItemsOutpostBatch12SlotDefinition>? Slots,
    int? PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    ImmutableArray<string> Tags,
    int? DevelopmentAvailability);

/// <summary>
/// Items outpost batch 12 (25 packages / 33 exports: 25 <c>complete</c>, 8 undecoded outer
/// <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports left <c>null</c>; 280 remaining) extracted from
/// cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public static class ItemsOutpostBatchTwelveCatalog
{
    /// <summary>All 9 <c>DA_Persistence_OutpostFurniture_*</c> entries in batch 12.</summary>
    public static ImmutableArray<ItemsOutpostBatch12PersistenceDefinition> PersistenceEntries { get; } =
    [
        new(
            Name: "DA_Persistence_OutpostFurniture_VenetianDresser_01_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/VenetianDresser_01_A/DA_Persistence_OutpostFurniture_VenetianDresser_01_A",
            IdentifierTag: "Online.Item.OutpostFurniture.VenetianDresser_01_A",
            AssetId: 1084445573),
        new(
            Name: "DA_Persistence_OutpostFurniture_Wardrobe_01_B",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/Wardrobe_01_B/DA_Persistence_OutpostFurniture_Wardrobe_01_B",
            IdentifierTag: "Online.Item.OutpostFurniture.Wardrobe_01_B",
            AssetId: 665256998),
        new(
            Name: "DA_Persistence_OutpostFurniture_Wardrobe_01_C",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/Wardrobe_01_C/DA_Persistence_OutpostFurniture_Wardrobe_01_C",
            IdentifierTag: "Online.Item.OutpostFurniture.Wardrobe_01_C",
            AssetId: -982824351),
        new(
            Name: "DA_Persistence_OutpostFurniture_Wardrobe_01_D",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/Wardrobe_01_D/DA_Persistence_OutpostFurniture_Wardrobe_01_D",
            IdentifierTag: "Online.Item.OutpostFurniture.Wardrobe_01_D",
            AssetId: 1680345707),
        new(
            Name: "DA_Persistence_OutpostFurniture_WeaponDisplay_01_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeaponDisplay_01_A/DA_Persistence_OutpostFurniture_WeaponDisplay_01_A",
            IdentifierTag: "Online.Item.OutpostFurniture.WeaponDisplay_01_A",
            AssetId: -1758756),
        new(
            Name: "DA_Persistence_OutpostFurniture_WeaponDisplay_01_B",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeaponDisplay_01_B/DA_Persistence_OutpostFurniture_WeaponDisplay_01_B",
            IdentifierTag: "Online.Item.OutpostFurniture.WeaponDisplay_01_B",
            AssetId: 758430792),
        new(
            Name: "DA_Persistence_OutpostFurniture_WeaponDisplay_01_C",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeaponDisplay_01_C/DA_Persistence_OutpostFurniture_WeaponDisplay_01_C",
            IdentifierTag: "Online.Item.OutpostFurniture.WeaponDisplay_01_C",
            AssetId: 207988713),
        new(
            Name: "DA_Persistence_OutpostFurniture_WeatherMonitor_01_Chair",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeatherMonitor_01_Chair/DA_Persistence_OutpostFurniture_WeatherMonitor_01_Chair",
            IdentifierTag: "Online.Item.OutpostFurniture.WeatherMonitor_01_Chair",
            AssetId: -1672729571),
        new(
            Name: "DA_Persistence_OutpostFurniture_WeatherMonitor_01_Table",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeatherMonitor_01_Table/DA_Persistence_OutpostFurniture_WeatherMonitor_01_Table",
            IdentifierTag: "Online.Item.OutpostFurniture.WeatherMonitor_01_Table",
            AssetId: -1913188016),
    ];

    /// <summary>All 8 <c>DA_UIMetaData_OutpostFurniture_*</c> entries in batch 12.</summary>
    public static ImmutableArray<ItemsOutpostBatch12UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new(
            Name: "DA_UIMetaData_OutpostFurniture_VenetianDresser_01_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/VenetianDresser_01_A/DA_UIMetaData_OutpostFurniture_VenetianDresser_01_A",
            OuterMetaData: null,
            PersistenceDataAssetImport: -9,
            PersistenceDataAssetPath: null,
            IconPath: "/Game/Pioneer/Items/Outpost/Furniture/VenetianDresser_01_A/T_UI_Icon_OutpostFurniture_VenetianDresser_01_A.T_UI_Icon_OutpostFurniture_VenetianDresser_01_A",
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture",
            DisplayNameKey: "ID_OUTPOST_FURNITURE_VENETIANDRESSER_01_A",
            DisplayTags: ["UI.ItemClassification.Category.Furniture.Storage"],
            QualityLevel: 4),
        new(
            Name: "DA_UIMetaData_OutpostFurniture_Wardrobe_01_B",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/Wardrobe_01_B/DA_UIMetaData_OutpostFurniture_Wardrobe_01_B",
            OuterMetaData: null,
            PersistenceDataAssetImport: -9,
            PersistenceDataAssetPath: null,
            IconPath: "/Game/Pioneer/Items/Outpost/Furniture/Wardrobe_01_B/T_UI_Icon_OutpostFurniture_Wardrobe_01_B.T_UI_Icon_OutpostFurniture_Wardrobe_01_B",
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture",
            DisplayNameKey: "ID_OUTPOST_FURNITURE_WARDROBE_01_B",
            DisplayTags: ["UI.ItemClassification.Category.Furniture.Storage"],
            QualityLevel: 1),
        new(
            Name: "DA_UIMetaData_OutpostFurniture_Wardrobe_01_C",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/Wardrobe_01_C/DA_UIMetaData_OutpostFurniture_Wardrobe_01_C",
            OuterMetaData: null,
            PersistenceDataAssetImport: -9,
            PersistenceDataAssetPath: null,
            IconPath: "/Game/Pioneer/Items/Outpost/Furniture/Wardrobe_01_C/T_UI_Icon_OutpostFurniture_Wardrobe_01_C.T_UI_Icon_OutpostFurniture_Wardrobe_01_C",
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture",
            DisplayNameKey: "ID_OUTPOST_FURNITURE_WARDROBE_01_C",
            DisplayTags: ["UI.ItemClassification.Category.Furniture.Storage"],
            QualityLevel: 3),
        new(
            Name: "DA_UIMetaData_OutpostFurniture_Wardrobe_01_D",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/Wardrobe_01_D/DA_UIMetaData_OutpostFurniture_Wardrobe_01_D",
            OuterMetaData: null,
            PersistenceDataAssetImport: -9,
            PersistenceDataAssetPath: null,
            IconPath: "/Game/Pioneer/Items/Outpost/Furniture/Wardrobe_01_D/T_UI_Icon_OutpostFurniture_Wardrobe_01_D.T_UI_Icon_OutpostFurniture_Wardrobe_01_D",
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture",
            DisplayNameKey: "ID_OUTPOST_FURNITURE_WARDROBE_01_D",
            DisplayTags: ["UI.ItemClassification.Category.Furniture.Storage"],
            QualityLevel: 4),
        new(
            Name: "DA_UIMetaData_OutpostFurniture_WeaponDisplay_01_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeaponDisplay_01_A/DA_UIMetaData_OutpostFurniture_WeaponDisplay_01_A",
            OuterMetaData: null,
            PersistenceDataAssetImport: -9,
            PersistenceDataAssetPath: null,
            IconPath: "/Game/Pioneer/Items/Outpost/Furniture/WeaponDisplay_01_A/T_UI_Icon_OutpostFurniture_WeaponDisplay_01_A.T_UI_Icon_OutpostFurniture_WeaponDisplay_01_A",
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture",
            DisplayNameKey: "ID_OUTPOST_FURNITURE_WEAPONDISPLAY_01_A",
            DisplayTags: ["UI.ItemClassification.Category.Furniture.Decoration"],
            QualityLevel: null),
        new(
            Name: "DA_UIMetaData_OutpostFurniture_WeaponDisplay_01_B",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeaponDisplay_01_B/DA_UIMetaData_OutpostFurniture_WeaponDisplay_01_B",
            OuterMetaData: null,
            PersistenceDataAssetImport: -9,
            PersistenceDataAssetPath: null,
            IconPath: "/Game/Pioneer/Items/Outpost/Furniture/WeaponDisplay_01_B/T_UI_Icon_OutpostFurniture_WeaponDisplay_01_B.T_UI_Icon_OutpostFurniture_WeaponDisplay_01_B",
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture",
            DisplayNameKey: "ID_OUTPOST_FURNITURE_WEAPONDISPLAY_01_B",
            DisplayTags: ["UI.ItemClassification.Category.Furniture.Decoration"],
            QualityLevel: null),
        new(
            Name: "DA_UIMetaData_OutpostFurniture_WeaponDisplay_01_C",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeaponDisplay_01_C/DA_UIMetaData_OutpostFurniture_WeaponDisplay_01_C",
            OuterMetaData: null,
            PersistenceDataAssetImport: -9,
            PersistenceDataAssetPath: null,
            IconPath: "/Game/Pioneer/Items/Outpost/Furniture/WeaponDisplay_01_C/T_UI_Icon_OutpostFurniture_WeaponDisplay_01_C.T_UI_Icon_OutpostFurniture_WeaponDisplay_01_C",
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture",
            DisplayNameKey: "ID_OUTPOST_FURNITURE_WEAPONDISPLAY_01_C",
            DisplayTags: ["UI.ItemClassification.Category.Furniture.Decoration"],
            QualityLevel: 4),
        new(
            Name: "DA_UIMetaData_OutpostFurniture_WeatherMonitor_01_Chair",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeatherMonitor_01_Chair/DA_UIMetaData_OutpostFurniture_WeatherMonitor_01_Chair",
            OuterMetaData: null,
            PersistenceDataAssetImport: -9,
            PersistenceDataAssetPath: null,
            IconPath: "/Game/Pioneer/Items/Outpost/Furniture/WeatherMonitor_01_Chair/T_UI_Icon_OutpostFurniture_WeatherMonitor_01_Chair.T_UI_Icon_OutpostFurniture_WeatherMonitor_01_Chair",
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture",
            DisplayNameKey: "ID_OUTPOST_FURNITURE_WEATHERMONITOR_01_CHAIR",
            DisplayTags: ["UI.ItemClassification.Category.Furniture.Seating"],
            QualityLevel: 1),
    ];

    /// <summary>All 8 <c>DA_OutpostFurniture_*</c> entries in batch 12.</summary>
    public static ImmutableArray<ItemsOutpostBatch12FurnitureDefinition> FurnitureEntries { get; } =
    [
        new(
            Name: "DA_OutpostFurniture_Wardrobe_01_B",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/Wardrobe_01_B/DA_OutpostFurniture_Wardrobe_01_B",
            ItemType: 1,
            ActorClassPath: "/Game/Pioneer/Items/Outpost/Furniture/Wardrobe_01_B/BP_Outpost_Wardrobe_01_B.BP_Outpost_Wardrobe_01_B_C",
            MeshPath: null,
            OffsetTranslation: new(-15, 0, 0),
            SlotAlignment: new(-0.5, 0, 0),
            RandomYawRange: null,
            AutomaticallyCalculateSizeTags: null,
            Slots: null,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Wardrobe", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.200", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OutpostFurniture_Wardrobe_01_C",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/Wardrobe_01_C/DA_OutpostFurniture_Wardrobe_01_C",
            ItemType: null,
            ActorClassPath: null,
            MeshPath: "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/Wardrobe_01/SM_Wardrobe_01_C.SM_Wardrobe_01_C",
            OffsetTranslation: null,
            SlotAlignment: new(-1, 0, 0),
            RandomYawRange: 1,
            AutomaticallyCalculateSizeTags: null,
            Slots: null,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Wardrobe", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.200", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OutpostFurniture_Wardrobe_01_D",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/Wardrobe_01_D/DA_OutpostFurniture_Wardrobe_01_D",
            ItemType: null,
            ActorClassPath: null,
            MeshPath: "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/Wardrobe_01/SM_Wardrobe_01_D.SM_Wardrobe_01_D",
            OffsetTranslation: null,
            SlotAlignment: new(-1, 0, 0),
            RandomYawRange: 1,
            AutomaticallyCalculateSizeTags: false,
            Slots: null,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Wardrobe", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.100", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OutpostFurniture_WeaponDisplay_01_A",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeaponDisplay_01_A/DA_OutpostFurniture_WeaponDisplay_01_A",
            ItemType: null,
            ActorClassPath: null,
            MeshPath: "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/WeaponDisplay_01/SM_WeaponDisplay_01_A.SM_WeaponDisplay_01_A",
            OffsetTranslation: null,
            SlotAlignment: new(-1, 0, 0),
            RandomYawRange: 0,
            AutomaticallyCalculateSizeTags: null,
            Slots:
            [
                new(new(5, 0, 40), new(0, -90, 90), -5, null, 10),
                new(new(5, 0, 8), new(0, -90, 90), -5, null, 20),
                new(new(5, 0, -24), new(0, -90, 90), -5, null, 30),
            ],
            PersistenceDataAssetImport: -11,
            PersistenceDataAssetPath: null,
            Tags: ["Outpost.ItemType.Furniture.Wall", "Outpost.Furniture.DisplayCase.Weapon", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.100", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OutpostFurniture_WeaponDisplay_01_B",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeaponDisplay_01_B/DA_OutpostFurniture_WeaponDisplay_01_B",
            ItemType: null,
            ActorClassPath: null,
            MeshPath: "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/WeaponDisplay_01/SM_WeaponDisplay_01_B.SM_WeaponDisplay_01_B",
            OffsetTranslation: null,
            SlotAlignment: new(-1, 0, 0),
            RandomYawRange: 0,
            AutomaticallyCalculateSizeTags: null,
            Slots:
            [
                new(new(6, 0, 56), new(0, -90, 90), -5, null, 10),
                new(new(6, 0, 16), new(0, -90, 90), -5, null, 20),
                new(new(6, 0, -24), new(0, -90, 90), -5, null, 30),
                new(new(6, 0, -64), new(0, -90, 90), -5, null, 40),
            ],
            PersistenceDataAssetImport: -11,
            PersistenceDataAssetPath: null,
            Tags: ["Outpost.ItemType.Furniture.Wall", "Outpost.Furniture.DisplayCase.Weapon", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.200", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OutpostFurniture_WeaponDisplay_01_C",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeaponDisplay_01_C/DA_OutpostFurniture_WeaponDisplay_01_C",
            ItemType: null,
            ActorClassPath: null,
            MeshPath: "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/WeaponDisplay_01/SM_WeaponDisplay_01_C.SM_WeaponDisplay_01_C",
            OffsetTranslation: null,
            SlotAlignment: new(-1, 0, 0),
            RandomYawRange: 0,
            AutomaticallyCalculateSizeTags: false,
            Slots:
            [
                new(new(16, 0, 80), new(0, -90, 90), -5, null, 10),
                new(new(16, 0, 40), new(0, -90, 90), -5, null, 20),
                new(new(16, 0, 0), new(0, -90, 90), -5, null, 30),
                new(new(16, 0, -40), new(0, -90, 90), -5, null, 40),
            ],
            PersistenceDataAssetImport: -11,
            PersistenceDataAssetPath: null,
            Tags: ["Outpost.ItemType.Furniture.Wall", "Outpost.Furniture.DisplayCase.Weapon", "Outpost.ItemSize.Y.200", "Outpost.ItemSize.X.50", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OutpostFurniture_WeatherMonitor_01_Chair",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeatherMonitor_01_Chair/DA_OutpostFurniture_WeatherMonitor_01_Chair",
            ItemType: null,
            ActorClassPath: null,
            MeshPath: "/Game/Pioneer/Environment/Props/FrontEnd/WeatherMonitor_01/SM_Chair.SM_Chair",
            OffsetTranslation: null,
            SlotAlignment: null,
            RandomYawRange: null,
            AutomaticallyCalculateSizeTags: null,
            Slots: null,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            Tags: ["Outpost.Furniture.Chair", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50", "Online.Release.2.0", "Outpost.Furniture.Stool"],
            DevelopmentAvailability: 2),
        new(
            Name: "DA_OutpostFurniture_WeatherMonitor_01_Table",
            DataAssetPackage: "/Game/Pioneer/Items/Outpost/Furniture/WeatherMonitor_01_Table/DA_OutpostFurniture_WeatherMonitor_01_Table",
            ItemType: null,
            ActorClassPath: null,
            MeshPath: "/Game/Pioneer/Environment/Props/FrontEnd/WeatherMonitor_01/SM_Table.SM_Table",
            OffsetTranslation: null,
            SlotAlignment: null,
            RandomYawRange: null,
            AutomaticallyCalculateSizeTags: null,
            Slots:
            [
                new(new(-64, -32, 100), new(0, 0, 0), -6, null, -1),
                new(new(64.000005, 36.736179, 100), new(0, -179.999999, 0), -6, null, -1),
                new(new(64.000005, -27.263821, 100), new(0, -179.999999, 0), -6, null, -1),
                new(new(8.74734184636195, -6.32763676479414, 99.8641844460225), new(0, 0, 0), -5, null, 20),
                new(new(1.56319401867222E-13, 42.9869318228018, 99.8641844460225), new(0, 0, 0), -5, null, 10),
                new(new(0, -58.9251205746023, 99.8213944320017), new(0, 0, 0), -5, null, 30),
                new(new(-64, 32, 100), new(0, 0, 0), -6, null, -1),
            ],
            PersistenceDataAssetImport: -13,
            PersistenceDataAssetPath: null,
            Tags: ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Table", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.200", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
    ];
}
