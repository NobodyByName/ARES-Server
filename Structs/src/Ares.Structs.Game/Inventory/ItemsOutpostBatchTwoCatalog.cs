using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>3D vector extracted verbatim from an outpost furniture asset.</summary>
public sealed record ItemsOutpostBatch2Vector3(double X, double Y, double Z);

/// <summary>Euler rotation extracted verbatim from an outpost furniture slot.</summary>
public sealed record ItemsOutpostBatch2Rotator(double Pitch, double Yaw, double Roll);

/// <summary>Quaternion rotation extracted verbatim from an outpost furniture transform.</summary>
public sealed record ItemsOutpostBatch2Quaternion(double X, double Y, double Z, double W);

/// <summary>
/// Optional transform components extracted verbatim from an outpost furniture asset.
/// Absent components remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch2Transform(
    ItemsOutpostBatch2Quaternion? Rotation,
    ItemsOutpostBatch2Vector3? Translation,
    ItemsOutpostBatch2Vector3? Scale3D);

/// <summary>
/// Slot placement extracted from a <c>DA_OutpostFurniture_*</c> asset.
/// Unresolved <c>SlotDataAsset</c> import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch2Slot(
    ItemsOutpostBatch2Vector3 Location,
    ItemsOutpostBatch2Rotator Rotation,
    string? SlotDataAssetPath,
    int GridOrder);

/// <summary>
/// Verified cooked <c>DA_OutpostFurniture_*</c> asset definition in items outpost batch 2.
/// Unresolved import references and absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch2FurnitureDefinition(
    string PackagePath,
    string AssetName,
    int? ItemType,
    string? MeshPath,
    string? ActorClassPath,
    ItemsOutpostBatch2Transform? OffsetTransform,
    ItemsOutpostBatch2Vector3? SlotAlignment,
    double? RandomYawRange,
    ImmutableArray<ItemsOutpostBatch2Slot> Slots,
    bool? AutomaticallyCalculateSizeTags,
    bool? OverrideSlotCameraTransformFlag,
    ItemsOutpostBatch2Transform? OverrideSlotCameraTransform,
    ItemsOutpostBatch2Transform? AnimationOffset,
    string? CharacterAnimationsPath,
    string? PersistenceDataAssetPath,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked <c>DA_Persistence_OutpostFurniture_*</c> definition in items outpost batch 2.
/// </summary>
public sealed record ItemsOutpostBatch2PersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked <c>DA_UIMetaData_OutpostFurniture_*</c> package entry in items outpost batch 2.
/// The undecoded outer <c>UIMetaDataAsset</c> export, unresolved <c>PersistenceDataAsset</c>
/// import reference, empty localization <c>Source</c>, and absent <c>QualityLevel</c> remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch2UiMetaDataDefinition(
    string PackagePath,
    string OuterAssetName,
    string OuterSchemaStatus,
    string? OuterProperties,
    string InnerExportName,
    string? PersistenceDataAssetPath,
    string IconPath,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource,
    ImmutableArray<string> DisplayTags,
    int? QualityLevel);

/// <summary>
/// Verified items outpost definitions (batch 2) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 34 exports under
/// <c>/Game/Pioneer/Items/Outpost/</c> (7 <c>DA_OutpostFurniture_*</c>,
/// 9 <c>DA_Persistence_OutpostFurniture_*</c>, 9 inner <c>UIOutpostItemMetaDataItem_0</c>,
/// and 9 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports left explicitly
/// <see langword="null"/>).
/// </summary>
public static class ItemsOutpostBatchTwoCatalog
{
    private const string UiMetaDataSchemaError =
        "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    private const string StringTableNamespace =
        "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture";

    /// <summary>All 7 <c>DA_OutpostFurniture_*</c> definitions in items outpost batch 2.</summary>
    public static ImmutableArray<ItemsOutpostBatch2FurnitureDefinition> FurnitureDefinitions { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Outpost/Furniture/Chambers_Shelf_01_A/DA_OutpostFurniture_Chambers_Shelf_01_A",
            AssetName: "DA_OutpostFurniture_Chambers_Shelf_01_A",
            ItemType: null,
            MeshPath: "/Game/Pioneer/Environment/Props/FrontEnd/Chambers/Shelf_01/SM_Chambers_Shelf_01_A.SM_Chambers_Shelf_01_A",
            ActorClassPath: null,
            OffsetTransform: new(Rotation: null, Translation: new(0, 0, -20), Scale3D: null),
            SlotAlignment: new(-1, 0, 0),
            RandomYawRange: 0,
            Slots: [
                new(new(23.82770627182039, 102.3409596692709, 71.00000002238025), new(0, 0, 0), null, 10),
                new(new(23.827706271820404, 61.70317288405664, 70.99999992859371), new(0, 0, 0), null, 20),
                new(new(23.827706271820404, 21.27696726081571, 70.99999997043248), new(0, 0, 0), null, 30),
                new(new(23.827706271820404, -18.447727611215853, 70.99999997938197), new(0, 0, 0), null, 40),
                new(new(23.827706271820404, -58.901363826123315, 71.00000006767617), new(0, 0, 0), null, 50),
                new(new(23.827706271820404, -98.55494508689848, 70.99999991606687), new(0, 0, 0), null, 60),
                new(new(23.827706271820347, -103.82486894006172, 12.837914424084907), new(0, 0, 0), null, 80),
                new(new(23.827706271820333, 97.07103581610767, 12.837914530398287), new(0, 0, 0), null, 70),
                new(new(23.827706271820347, -96.96756961912003, -40.45722606507773), new(0, 0, 0), null, 120),
                new(new(23.827706271820347, 16.007043769398194, -40.457225981362264), new(0, 0, 0), null, 110),
                new(new(23.827706271820347, 56.43324939263913, -40.45722602320104), new(0, 0, 0), null, 100),
                new(new(23.827706271820333, 97.07103617785339, -40.4572259294145), new(0, 0, 0), null, 90),
            ],
            AutomaticallyCalculateSizeTags: false,
            OverrideSlotCameraTransformFlag: true,
            OverrideSlotCameraTransform: new(
                Rotation: new(0.17013967570113833, 0.02740556161064371, -0.9725034186116902, 0.15664777921723752),
                Translation: new(261.5709966544494, 92.08076898571552, 125.43111291070635),
                Scale3D: null),
            AnimationOffset: null,
            CharacterAnimationsPath: null,
            PersistenceDataAssetPath: null,
            Tags: [
                "Outpost.ItemType.Furniture.Wall",
                "Outpost.Furniture.Shelves",
                "Outpost.ItemSize.X.50",
                "Outpost.ItemSize.Y.200",
                "Online.Release.2.0",
            ],
            DevelopmentAvailability: 2),
        new(
            PackagePath: "/Game/Pioneer/Items/Outpost/Furniture/Chandelier_01_A/DA_OutpostFurniture_Chandelier_01_A",
            AssetName: "DA_OutpostFurniture_Chandelier_01_A",
            ItemType: null,
            MeshPath: "/Game/Pioneer/Environment/Props/Residential/Chandelier_02/SM_Chandelier_02_A.SM_Chandelier_02_A",
            ActorClassPath: null,
            OffsetTransform: null,
            SlotAlignment: null,
            RandomYawRange: null,
            Slots: [],
            AutomaticallyCalculateSizeTags: null,
            OverrideSlotCameraTransformFlag: null,
            OverrideSlotCameraTransform: null,
            AnimationOffset: null,
            CharacterAnimationsPath: null,
            PersistenceDataAssetPath: null,
            Tags: [
                "Outpost.ItemType.Furniture.Ceiling",
                "Outpost.Furniture.Lamp",
                "Outpost.ItemSize.Y.100",
                "Online.Release.2.0",
                "Outpost.ItemSize.X.200",
            ],
            DevelopmentAvailability: 2),
        new(
            PackagePath: "/Game/Pioneer/Items/Outpost/Furniture/Cmr_CupboardCafe_01_A/DA_OutpostFurniture_Cmr_CupboardCafe_01_A",
            AssetName: "DA_OutpostFurniture_Cmr_CupboardCafe_01_A",
            ItemType: null,
            MeshPath: "/Game/Pioneer/Environment/Props/Commercial/CupboardCafe_01/SM_Cmr_CupboardCafe_01_A.SM_Cmr_CupboardCafe_01_A",
            ActorClassPath: null,
            OffsetTransform: new(Rotation: null, Translation: new(40, 0, 0), Scale3D: null),
            SlotAlignment: new(-1, 0, 0),
            RandomYawRange: 5,
            Slots: [
                new(new(-7.1054273576010019E-15, -62.66674212419457, 82.90541299781346), new(0, 0, 0), null, 160),
                new(new(7.1054273576010019E-15, -22.261667316299814, 82.90541283306017), new(0, 0, 0), null, 150),
                new(new(7.1054273576010019E-15, 65.26640808997567, 82.90541272705218), new(0, 0, 0), null, 130),
                new(new(-7.1054273576010019E-15, 24.861333282080935, 82.90541289180547), new(0, 0, 0), null, 140),
                new(new(-12.384969521396759, -62.66674231833177, 125.91407378690784), new(0, 0, 0), null, 120),
                new(new(-12.384969521396744, -22.26166751043703, 125.91407362215452), new(0, 0, 0), null, 110),
                new(new(-12.384969521396744, 65.26640789583844, 125.91407351614654), new(0, 0, 0), null, 90),
                new(new(-12.384969521396759, 24.86133308794372, 125.91407368089983), new(0, 0, 0), null, 100),
                new(new(-12.384970332856875, -62.66674231833177, 172.7623304052059), new(0, 0, 0), null, 80),
                new(new(-12.384970332856861, -22.26166751043703, 172.76233024045257), new(0, 0, 0), null, 70),
                new(new(-12.384970332856861, 65.26640789583844, 172.7623301344446), new(0, 0, 0), null, 50),
                new(new(-12.384970332856875, 24.86133308794372, 172.76233029919788), new(0, 0, 0), null, 60),
                new(new(-12.384969914007026, -62.6667423183318, 218.02995706922005), new(0, 0, 0), null, 40),
                new(new(-12.384969914007012, -22.261667510437057, 218.02995690446673), new(0, 0, 0), null, 30),
                new(new(-12.384969914007012, 65.26640789583841, 218.02995679845876), new(0, 0, 0), null, 10),
                new(new(-12.384969914007026, 24.86133308794369, 218.02995696321204), new(0, 0, 0), null, 20),
            ],
            AutomaticallyCalculateSizeTags: null,
            OverrideSlotCameraTransformFlag: null,
            OverrideSlotCameraTransform: null,
            AnimationOffset: null,
            CharacterAnimationsPath: null,
            PersistenceDataAssetPath: null,
            Tags: [
                "Outpost.ItemType.Furniture.Floor",
                "Outpost.Furniture.Cabinet",
                "Outpost.ItemSize.X.100",
                "Outpost.ItemSize.Y.200",
                "Online.Release.2.0",
            ],
            DevelopmentAvailability: 2),
        new(
            PackagePath: "/Game/Pioneer/Items/Outpost/Furniture/Cmr_LampCeiling_01_A/DA_OutpostFurniture_Cmr_LampCeiling_01_A",
            AssetName: "DA_OutpostFurniture_Cmr_LampCeiling_01_A",
            ItemType: 1,
            MeshPath: null,
            ActorClassPath: "/Game/Pioneer/Items/Outpost/Furniture/Cmr_LampCeiling_01_A/BP_Cmr_LampCeiling_01_A_Outpost.BP_Cmr_LampCeiling_01_A_Outpost_C",
            OffsetTransform: null,
            SlotAlignment: null,
            RandomYawRange: null,
            Slots: [],
            AutomaticallyCalculateSizeTags: null,
            OverrideSlotCameraTransformFlag: null,
            OverrideSlotCameraTransform: null,
            AnimationOffset: null,
            CharacterAnimationsPath: null,
            PersistenceDataAssetPath: null,
            Tags: [
                "Outpost.ItemType.Furniture.Ceiling",
                "Outpost.Furniture.Lamp",
                "Outpost.ItemSize.X.50",
                "Outpost.ItemSize.Y.50",
                "Online.Release.2.0",
            ],
            DevelopmentAvailability: 2),
        new(
            PackagePath: "/Game/Pioneer/Items/Outpost/Furniture/Cmr_Shelf_03_A/DA_OutpostFurniture_Cmr_Shelf_03_A",
            AssetName: "DA_OutpostFurniture_Cmr_Shelf_03_A",
            ItemType: null,
            MeshPath: "/Game/Pioneer/Environment/Props/Commercial/Shelf_03/SM_Cmr_Shelf_03_A.SM_Cmr_Shelf_03_A",
            ActorClassPath: null,
            OffsetTransform: new(Rotation: null, Translation: new(-20, 0, 0), Scale3D: null),
            SlotAlignment: new(-0.8, 0, 0),
            RandomYawRange: 5,
            Slots: [
                new(new(14.965218407565388, 24.18965614425991, 200), new(0, 0, 0), null, 10),
                new(new(14.978559044715823, -25.815082555560533, 200), new(0, 0, 0), null, 20),
            ],
            AutomaticallyCalculateSizeTags: null,
            OverrideSlotCameraTransformFlag: null,
            OverrideSlotCameraTransform: null,
            AnimationOffset: null,
            CharacterAnimationsPath: null,
            PersistenceDataAssetPath: null,
            Tags: [
                "Outpost.ItemType.Furniture.Floor",
                "Outpost.Furniture.Cabinet",
                "Outpost.ItemSize.X.50",
                "Outpost.ItemSize.Y.100",
                "Online.Release.2.0",
            ],
            DevelopmentAvailability: 2),
        new(
            PackagePath: "/Game/Pioneer/Items/Outpost/Furniture/Cmr_Sofa_03_A/DA_OutpostFurniture_Cmr_Sofa_03_A",
            AssetName: "DA_OutpostFurniture_Cmr_Sofa_03_A",
            ItemType: null,
            MeshPath: "/Game/Pioneer/Environment/Props/Commercial/Sofa_03/SM_Cmr_Sofa_03_A.SM_Cmr_Sofa_03_A",
            ActorClassPath: null,
            OffsetTransform: new(Rotation: null, Translation: new(-40, 80, 0), Scale3D: new(0.8, 0.8, 0.8)),
            SlotAlignment: new(-0.8, 0, 0),
            RandomYawRange: 5,
            Slots: [
                new(new(13.674412999999374, -32.23780629861168, 76.03712727319936), new(0, 91.297168, -69.945298), null, 10),
                new(new(13.674413, -83.38282647072408, 76.03712694412783), new(-1.2940163453140884E-06, -88.70283152218526, 69.94529800190176), null, 20),
                new(new(13.674413, -137.30744043916275, 76.03712697604065), new(0, 91.297168, -69.945298), null, 30),
            ],
            AutomaticallyCalculateSizeTags: null,
            OverrideSlotCameraTransformFlag: null,
            OverrideSlotCameraTransform: null,
            AnimationOffset: new(
                Rotation: new(0, 0, -0.7071067811865476, 0.7071067811865475),
                Translation: new(120, -40, 0),
                Scale3D: null),
            CharacterAnimationsPath: "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/Frontend/DA_FrontendAnimation_Outpost_Furniture_SofaNoArmrests_00.DA_FrontendAnimation_Outpost_Furniture_SofaNoArmrests_00",
            PersistenceDataAssetPath: null,
            Tags: [
                "Outpost.ItemType.Furniture.Floor",
                "Outpost.Furniture.Sofa",
                "Outpost.ItemSize.X.100",
                "Outpost.ItemSize.Y.200",
                "Online.Release.2.0",
            ],
            DevelopmentAvailability: 2),
        new(
            PackagePath: "/Game/Pioneer/Items/Outpost/Furniture/ConstructionLight_01_A/DA_OutpostFurniture_ConstructionLight_01_A",
            AssetName: "DA_OutpostFurniture_ConstructionLight_01_A",
            ItemType: 1,
            MeshPath: null,
            ActorClassPath: "/Game/Pioneer/Items/Outpost/Furniture/ConstructionLight_01_A/BP_ConstructionLight_01_A_Outpost.BP_ConstructionLight_01_A_Outpost_C",
            OffsetTransform: new(
                Rotation: new(0, 0, -0.7071067811865476, 0.7071067811865476),
                Translation: null,
                Scale3D: null),
            SlotAlignment: null,
            RandomYawRange: null,
            Slots: [],
            AutomaticallyCalculateSizeTags: null,
            OverrideSlotCameraTransformFlag: null,
            OverrideSlotCameraTransform: null,
            AnimationOffset: null,
            CharacterAnimationsPath: null,
            PersistenceDataAssetPath: null,
            Tags: [
                "Outpost.ItemType.Furniture.Floor",
                "Outpost.Furniture.Lamp",
                "Outpost.ItemSize.X.200",
                "Outpost.ItemSize.Y.200",
                "Online.Release.2.0",
            ],
            DevelopmentAvailability: 2),
    ];

    /// <summary>All 9 <c>DA_Persistence_OutpostFurniture_*</c> definitions in items outpost batch 2.</summary>
    public static ImmutableArray<ItemsOutpostBatch2PersistenceDefinition> PersistenceDefinitions { get; } = [
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Chambers_Lamp_01_A/DA_Persistence_OutpostFurniture_Chambers_Lamp_01_A",
            "DA_Persistence_OutpostFurniture_Chambers_Lamp_01_A",
            "Online.Item.OutpostFurniture.Chambers_Lamp_01_A",
            20541809),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Chambers_Shelf_01_A/DA_Persistence_OutpostFurniture_Chambers_Shelf_01_A",
            "DA_Persistence_OutpostFurniture_Chambers_Shelf_01_A",
            "Online.Item.OutpostFurniture.Chambers_Shelf_01_A",
            1327395612),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Chandelier_01_A/DA_Persistence_OutpostFurniture_Chandelier_01_A",
            "DA_Persistence_OutpostFurniture_Chandelier_01_A",
            "Online.Item.OutpostFurniture.Chandelier_01_A",
            144683837),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Cmr_CupboardCafe_01_A/DA_Persistence_OutpostFurniture_Cmr_CupboardCafe_01_A",
            "DA_Persistence_OutpostFurniture_Cmr_CupboardCafe_01_A",
            "Online.Item.OutpostFurniture.Cmr_CupboardCafe_01_A",
            1613837394),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Cmr_LampCeiling_01_A/DA_Persistence_OutpostFurniture_Cmr_LampCeiling_01_A",
            "DA_Persistence_OutpostFurniture_Cmr_LampCeiling_01_A",
            "Online.Item.OutpostFurniture.Cmr_LampCeiling_01_A",
            310795600),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Cmr_Shelf_03_A/DA_Persistence_OutpostFurniture_Cmr_Shelf_03_A",
            "DA_Persistence_OutpostFurniture_Cmr_Shelf_03_A",
            "Online.Item.OutpostFurniture.Cmr_Shelf_03_A",
            -1167553430),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Cmr_Sofa_03_A/DA_Persistence_OutpostFurniture_Cmr_Sofa_03_A",
            "DA_Persistence_OutpostFurniture_Cmr_Sofa_03_A",
            "Online.Item.OutpostFurniture.Cmr_Sofa_03_A",
            1685024765),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/ConsoleChest_01_A/DA_Persistence_OutpostFurniture_ConsoleChest_01_A",
            "DA_Persistence_OutpostFurniture_ConsoleChest_01_A",
            "Online.Item.OutpostFurniture.ConsoleChest_01_A",
            983493340),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/ConstructionLight_01_A/DA_Persistence_OutpostFurniture_ConstructionLight_01_A",
            "DA_Persistence_OutpostFurniture_ConstructionLight_01_A",
            "Online.Item.OutpostFurniture.ConstructionLight_01_A",
            -1560296593),
    ];

    /// <summary>All 9 <c>DA_UIMetaData_OutpostFurniture_*</c> entries in items outpost batch 2.</summary>
    public static ImmutableArray<ItemsOutpostBatch2UiMetaDataDefinition> UiMetaDataDefinitions { get; } = [
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Chambers_Lamp_01_A/DA_UIMetaData_OutpostFurniture_Chambers_Lamp_01_A",
            "DA_UIMetaData_OutpostFurniture_Chambers_Lamp_01_A",
            UiMetaDataSchemaError,
            null,
            "UIOutpostItemMetaDataItem_0",
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/Chambers_Lamp_01_A/T_UI_Icon_OutpostFurniture_Chambers_Lamp_01_A.T_UI_Icon_OutpostFurniture_Chambers_Lamp_01_A",
            StringTableNamespace,
            "ID_OUTPOST_FURNITURE_CHAMBERS_LAMP_01_A",
            null,
            ["UI.ItemClassification.Category.Furniture.Lighting"],
            2),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Chambers_Shelf_01_A/DA_UIMetaData_OutpostFurniture_Chambers_Shelf_01_A",
            "DA_UIMetaData_OutpostFurniture_Chambers_Shelf_01_A",
            UiMetaDataSchemaError,
            null,
            "UIOutpostItemMetaDataItem_0",
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/Chambers_Shelf_01_A/T_UI_Icon_OutpostFurniture_Chambers_Shelf_01_A.T_UI_Icon_OutpostFurniture_Chambers_Shelf_01_A",
            StringTableNamespace,
            "ID_OUTPOST_FURNITURE_CHAMBERS_SHELF_01_A",
            null,
            ["UI.ItemClassification.Category.Furniture.Storage"],
            null),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Chandelier_01_A/DA_UIMetaData_OutpostFurniture_Chandelier_01_A",
            "DA_UIMetaData_OutpostFurniture_Chandelier_01_A",
            UiMetaDataSchemaError,
            null,
            "UIOutpostItemMetaDataItem_0",
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/Chandelier_01_A/T_UI_Icon_OutpostFurniture_Chandelier_01_A.T_UI_Icon_OutpostFurniture_Chandelier_01_A",
            StringTableNamespace,
            "ID_OUTPOST_FURNITURE_CHANDELIER_01_A",
            null,
            ["UI.ItemClassification.Category.Furniture.Lighting"],
            5),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Cmr_CupboardCafe_01_A/DA_UIMetaData_OutpostFurniture_Cmr_CupboardCafe_01_A",
            "DA_UIMetaData_OutpostFurniture_Cmr_CupboardCafe_01_A",
            UiMetaDataSchemaError,
            null,
            "UIOutpostItemMetaDataItem_0",
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/Cmr_CupboardCafe_01_A/T_UI_Icon_OutpostFurniture_Cmr_CupboardCafe_01_A.T_UI_Icon_OutpostFurniture_Cmr_CupboardCafe_01_A",
            StringTableNamespace,
            "ID_OUTPOST_FURNITURE_CMR_CUPBOARDCAFE_01_A",
            null,
            ["UI.ItemClassification.Category.Furniture.Storage"],
            2),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Cmr_LampCeiling_01_A/DA_UIMetaData_OutpostFurniture_Cmr_LampCeiling_01_A",
            "DA_UIMetaData_OutpostFurniture_Cmr_LampCeiling_01_A",
            UiMetaDataSchemaError,
            null,
            "UIOutpostItemMetaDataItem_0",
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/Cmr_LampCeiling_01_A/T_UI_Icon_OutpostFurniture_Cmr_LampCeiling_01_A.T_UI_Icon_OutpostFurniture_Cmr_LampCeiling_01_A",
            StringTableNamespace,
            "ID_OUTPOST_FURNITURE_CMR_LAMPCEILING_01_A",
            null,
            ["UI.ItemClassification.Category.Furniture.Lighting"],
            3),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Cmr_Shelf_03_A/DA_UIMetaData_OutpostFurniture_Cmr_Shelf_03_A",
            "DA_UIMetaData_OutpostFurniture_Cmr_Shelf_03_A",
            UiMetaDataSchemaError,
            null,
            "UIOutpostItemMetaDataItem_0",
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/Cmr_Shelf_03_A/T_UI_Icon_OutpostFurniture_Cmr_Shelf_03_A.T_UI_Icon_OutpostFurniture_Cmr_Shelf_03_A",
            StringTableNamespace,
            "ID_OUTPOST_FURNITURE_CMR_SHELF_03_A",
            null,
            ["UI.ItemClassification.Category.Furniture.Storage"],
            3),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/Cmr_Sofa_03_A/DA_UIMetaData_OutpostFurniture_Cmr_Sofa_03_A",
            "DA_UIMetaData_OutpostFurniture_Cmr_Sofa_03_A",
            UiMetaDataSchemaError,
            null,
            "UIOutpostItemMetaDataItem_0",
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/Cmr_Sofa_03_A/T_UI_Icon_OutpostFurniture_Cmr_Sofa_03_A.T_UI_Icon_OutpostFurniture_Cmr_Sofa_03_A",
            StringTableNamespace,
            "ID_OUTPOST_FURNITURE_CMR_SOFA_03_A",
            null,
            ["UI.ItemClassification.Category.Furniture.Seating"],
            4),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/ConsoleChest_01_A/DA_UIMetaData_OutpostFurniture_ConsoleChest_01_A",
            "DA_UIMetaData_OutpostFurniture_ConsoleChest_01_A",
            UiMetaDataSchemaError,
            null,
            "UIOutpostItemMetaDataItem_0",
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/ConsoleChest_01_A/T_UI_Icon_OutpostFurniture_ConsoleChest_01_A.T_UI_Icon_OutpostFurniture_ConsoleChest_01_A",
            StringTableNamespace,
            "ID_OUTPOST_FURNITURE_CONSOLECHEST_01_A",
            null,
            ["UI.ItemClassification.Category.Furniture.Storage"],
            3),
        new(
            "/Game/Pioneer/Items/Outpost/Furniture/ConstructionLight_01_A/DA_UIMetaData_OutpostFurniture_ConstructionLight_01_A",
            "DA_UIMetaData_OutpostFurniture_ConstructionLight_01_A",
            UiMetaDataSchemaError,
            null,
            "UIOutpostItemMetaDataItem_0",
            null,
            "/Game/Pioneer/Items/Outpost/Furniture/ConstructionLight_01_A/T_UI_Icon_OutpostFurniture_ConstructionLight_01_A.T_UI_Icon_OutpostFurniture_ConstructionLight_01_A",
            StringTableNamespace,
            "ID_OUTPOST_FURNITURE_CONSTRUCTIONLIGHT_01_A",
            null,
            ["UI.ItemClassification.Category.Furniture.Lighting"],
            1),
    ];
}
