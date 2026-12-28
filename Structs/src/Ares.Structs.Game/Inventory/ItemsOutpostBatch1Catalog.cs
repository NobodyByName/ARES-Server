using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_OutpostFurniture_*</c> entry from <c>next-batch-items-outpost-1.json</c>.</summary>
public sealed record ItemsOutpostBatch1FurnitureDefinition(
    string Name,
    string DataAssetPath,
    int SerialSize,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    ImmutableArray<string> Tags,
    ImmutableArray<string> PropertyKeys);

/// <summary>Cooked <c>DA_Persistence_OutpostFurniture_*</c> entry from <c>next-batch-items-outpost-1.json</c>.</summary>
public sealed record ItemsOutpostBatch1PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>UIOutpostItemMetaDataItem_0</c> sub-export from <c>next-batch-items-outpost-1.json</c>.</summary>
public sealed record ItemsOutpostBatch1UiMetaDataItem(
    string SubExportName,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    int QualityLevel,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource,
    ImmutableArray<string>? DisplayTags,
    string IconPath);

/// <summary>Cooked <c>DA_UIMetaData_OutpostFurniture_*</c> package from <c>next-batch-items-outpost-1.json</c>. Undecoded outer export remains <see langword="null"/>.</summary>
public sealed record ItemsOutpostBatch1UiMetaDataAsset(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    ImmutableArray<ItemsOutpostBatch1UiMetaDataItem> Items);

/// <summary>
/// Verified catalog of all 25 cooked assets (33 exports) in <c>next-batch-items-outpost-1.json</c>
/// from <c>/Game/Pioneer/Items/Outpost/</c> (9 <c>DA_OutpostFurniture_*</c>, 8 <c>DA_Persistence_OutpostFurniture_*</c>, 8 <c>DA_UIMetaData_OutpostFurniture_*</c>).
/// All 8 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved import references, absent fields, and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsOutpostBatch1Catalog
{
    private const string FurnitureNs = "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture";

    /// <summary>All 9 outpost furniture definitions in batch 1.</summary>
    public static ImmutableArray<ItemsOutpostBatch1FurnitureDefinition> Furniture { get; } =
    [
        new("DA_OutpostFurniture_AlpineWardrobe_01", "/Game/Pioneer/Items/Outpost/Furniture/AlpineWardrobe_01/DA_OutpostFurniture_AlpineWardrobe_01", 205, -7, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Wardrobe", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], ["ItemType", "ActorClass", "OffsetTransform", "SlotAlignment", "RandomYawRange", "bOverrideSlotCameraTransform", "OverrideSlotCameraTransform", "PersistenceDataAsset", "Tags", "DevelopmentAvailability"]),
        new("DA_OutpostFurniture_AntiqueItalianSofa_01_A", "/Game/Pioneer/Items/Outpost/Furniture/AntiqueItalianSofa_01_A/DA_OutpostFurniture_AntiqueItalianSofa_01_A", 81, -7, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Sofa", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.300", "Online.Release.2.9"], ["Mesh", "PersistenceDataAsset", "Tags", "DevelopmentAvailability"]),
        new("DA_OutpostFurniture_BarStool_01_A", "/Game/Pioneer/Items/Outpost/Furniture/BarStool_01_A/DA_OutpostFurniture_BarStool_01_A", 127, -7, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Stool", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50", "Online.Release.2.0"], ["Mesh", "OffsetTransform", "RandomYawRange", "PersistenceDataAsset", "Tags", "DevelopmentAvailability"]),
        new("DA_OutpostFurniture_BirdCageProject_Table_01_A", "/Game/Pioneer/Items/Outpost/Furniture/BirdCageProject_Table_01_A/DA_OutpostFurniture_BirdCageProject_Table_01_A", 448, -13, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Table", "Outpost.ItemSize.Y.200", "Outpost.ItemSize.X.100", "Online.Release.2.0"], ["Mesh", "Slots", "PersistenceDataAsset", "Tags", "DevelopmentAvailability"]),
        new("DA_OutpostFurniture_BirdCageProject_Table_02_A", "/Game/Pioneer/Items/Outpost/Furniture/BirdCageProject_Table_02_A/DA_OutpostFurniture_BirdCageProject_Table_02_A", 343, -13, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Table", "Outpost.ItemSize.X.200", "Outpost.ItemSize.Y.200", "Online.Release.2.0"], ["Mesh", "Slots", "PersistenceDataAsset", "Tags", "DevelopmentAvailability"]),
        new("DA_OutpostFurniture_CA_LampFloor_02_A", "/Game/Pioneer/Items/Outpost/Furniture/CA_LampFloor_02_A/DA_OutpostFurniture_CA_LampFloor_02_A", 146, -7, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Lamp", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50", "Online.Release.2.0"], ["ItemType", "ActorClass", "bAutomaticallyCalculateSizeTags", "bOverrideSlotCameraTransform", "OverrideSlotCameraTransform", "PersistenceDataAsset", "Tags", "DevelopmentAvailability"]),
        new("DA_OutpostFurniture_CastIronStove", "/Game/Pioneer/Items/Outpost/Furniture/CastIronStove/DA_OutpostFurniture_CastIronStove", 131, -7, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Stove", "Online.Release.2.9", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.100"], ["ItemType", "ActorClass", "bAutomaticallyCalculateSizeTags", "AmbientAudio", "AmbientAudioOffset", "PersistenceDataAsset", "Tags", "DevelopmentAvailability"]),
        new("DA_OutpostFurniture_Chambers_BedTable_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Chambers_BedTable_01_A/DA_OutpostFurniture_Chambers_BedTable_01_A", 212, -11, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Table", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50", "Online.Release.2.0"], ["Mesh", "OffsetTransform", "SlotAlignment", "RandomYawRange", "Slots", "PersistenceDataAsset", "Tags", "DevelopmentAvailability"]),
        new("DA_OutpostFurniture_Chambers_Lamp_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Chambers_Lamp_01_A/DA_OutpostFurniture_Chambers_Lamp_01_A", 117, -7, null, ["Outpost.ItemType.Furniture.Floor", "Outpost.Furniture.Lamp", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50", "Online.Release.2.0"], ["Mesh", "OffsetTransform", "PersistenceDataAsset", "Tags", "DevelopmentAvailability"]),
    ];

    /// <summary>All 8 outpost furniture persistence definitions in batch 1.</summary>
    public static ImmutableArray<ItemsOutpostBatch1PersistenceDefinition> PersistenceEntries { get; } =
    [
        new("DA_Persistence_OutpostFurniture_AlpineWardrobe_01", "/Game/Pioneer/Items/Outpost/Furniture/AlpineWardrobe_01/DA_Persistence_OutpostFurniture_AlpineWardrobe_01", "Online.Item.OutpostFurniture.AlpineWardrobe_01", 991302970),
        new("DA_Persistence_OutpostFurniture_AntiqueItalianSofa_01_A", "/Game/Pioneer/Items/Outpost/Furniture/AntiqueItalianSofa_01_A/DA_Persistence_OutpostFurniture_AntiqueItalianSofa_01_A", "Online.Item.OutpostFurniture.AntiqueItalianSofa_01_A", 1202968516),
        new("DA_Persistence_OutpostFurniture_BarStool_01_A", "/Game/Pioneer/Items/Outpost/Furniture/BarStool_01_A/DA_Persistence_OutpostFurniture_BarStool_01_A", "Online.Item.OutpostFurniture.BarStool_01_A", 1746435740),
        new("DA_Persistence_OutpostFurniture_BirdCageProject_Table_01_A", "/Game/Pioneer/Items/Outpost/Furniture/BirdCageProject_Table_01_A/DA_Persistence_OutpostFurniture_BirdCageProject_Table_01_A", "Online.Item.OutpostFurniture.BirdCageProject_Table_01_A", -452108960),
        new("DA_Persistence_OutpostFurniture_BirdCageProject_Table_02_A", "/Game/Pioneer/Items/Outpost/Furniture/BirdCageProject_Table_02_A/DA_Persistence_OutpostFurniture_BirdCageProject_Table_02_A", "Online.Item.OutpostFurniture.BirdCageProject_Table_02_A", 944123268),
        new("DA_Persistence_OutpostFurniture_CA_LampFloor_02_A", "/Game/Pioneer/Items/Outpost/Furniture/CA_LampFloor_02_A/DA_Persistence_OutpostFurniture_CA_LampFloor_02_A", "Online.Item.OutpostFurniture.CA_LampFloor_02_A", 481338536),
        new("DA_Persistence_OutpostFurniture_CastIronStove", "/Game/Pioneer/Items/Outpost/Furniture/CastIronStove/DA_Persistence_OutpostFurniture_CastIronStove", "Online.Item.OutpostFurniture.CastIronStove", 1420429334),
        new("DA_Persistence_OutpostFurniture_Chambers_BedTable_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Chambers_BedTable_01_A/DA_Persistence_OutpostFurniture_Chambers_BedTable_01_A", "Online.Item.OutpostFurniture.Chambers_BedTable_01_A", 634832190),
    ];

    /// <summary>All 8 outpost furniture UI metadata asset packages (8 complete sub-exports, 8 undecoded outer exports) in batch 1.</summary>
    public static ImmutableArray<ItemsOutpostBatch1UiMetaDataAsset> UiMetaDataAssets { get; } =
    [
        new("DA_UIMetaData_OutpostFurniture_AlpineWardrobe_01", "/Game/Pioneer/Items/Outpost/Furniture/AlpineWardrobe_01/DA_UIMetaData_OutpostFurniture_AlpineWardrobe_01", null,
        [
            new("UIOutpostItemMetaDataItem_0", -9, null, 4, FurnitureNs, "ID_OUTPOST_FURNITURE_ALPINEWARDROBE_01", null, ["UI.ItemClassification.Category.Furniture.Storage"], "/Game/Pioneer/Items/Outpost/Furniture/AlpineWardrobe_01/T_UI_Icon_OutpostFurniture_AlpineWardrobe_01.T_UI_Icon_OutpostFurniture_AlpineWardrobe_01"),
        ]),
        new("DA_UIMetaData_OutpostFurniture_AntiqueItalianSofa_01_A", "/Game/Pioneer/Items/Outpost/Furniture/AntiqueItalianSofa_01_A/DA_UIMetaData_OutpostFurniture_AntiqueItalianSofa_01_A", null,
        [
            new("UIOutpostItemMetaDataItem_0", -8, null, 4, FurnitureNs, "ID_OUTPOST_FURNITURE_ORNATECOTTAGESOFA", null, null, "/Game/Pioneer/Items/Outpost/Furniture/AntiqueItalianSofa_01_A/T_UI_Icon_OutpostFurniture_AntiqueItalianSofa_01_A.T_UI_Icon_OutpostFurniture_AntiqueItalianSofa_01_A"),
        ]),
        new("DA_UIMetaData_OutpostFurniture_BarStool_01_A", "/Game/Pioneer/Items/Outpost/Furniture/BarStool_01_A/DA_UIMetaData_OutpostFurniture_BarStool_01_A", null,
        [
            new("UIOutpostItemMetaDataItem_0", -9, null, 1, FurnitureNs, "ID_OUTPOST_FURNITURE_BARSTOOL_01_A", null, ["UI.ItemClassification.Category.Furniture.Seating"], "/Game/Pioneer/Items/Outpost/Furniture/BarStool_01_A/T_UI_Icon_OutpostFurniture_BarStool_01_A.T_UI_Icon_OutpostFurniture_BarStool_01_A"),
        ]),
        new("DA_UIMetaData_OutpostFurniture_BirdCageProject_Table_01_A", "/Game/Pioneer/Items/Outpost/Furniture/BirdCageProject_Table_01_A/DA_UIMetaData_OutpostFurniture_BirdCageProject_Table_01_A", null,
        [
            new("UIOutpostItemMetaDataItem_0", -9, null, 3, FurnitureNs, "ID_OUTPOST_FURNITURE_BIRDCAGEPROJECT_TABLE_01_A", null, ["UI.ItemClassification.Category.Furniture.Tables"], "/Game/Pioneer/Items/Outpost/Furniture/BirdCageProject_Table_01_A/T_UI_Icon_OutpostFurniture_BirdCageProject_Table_01_A.T_UI_Icon_OutpostFurniture_BirdCageProject_Table_01_A"),
        ]),
        new("DA_UIMetaData_OutpostFurniture_BirdCageProject_Table_02_A", "/Game/Pioneer/Items/Outpost/Furniture/BirdCageProject_Table_02_A/DA_UIMetaData_OutpostFurniture_BirdCageProject_Table_02_A", null,
        [
            new("UIOutpostItemMetaDataItem_0", -9, null, 4, FurnitureNs, "ID_OUTPOST_FURNITURE_BIRDCAGEPROJECT_TABLE_02_A", null, ["UI.ItemClassification.Category.Furniture.Tables"], "/Game/Pioneer/Items/Outpost/Furniture/BirdCageProject_Table_02_A/T_UI_Icon_OutpostFurniture_BirdCageProject_Table_02_A.T_UI_Icon_OutpostFurniture_BirdCageProject_Table_02_A"),
        ]),
        new("DA_UIMetaData_OutpostFurniture_CA_LampFloor_02_A", "/Game/Pioneer/Items/Outpost/Furniture/CA_LampFloor_02_A/DA_UIMetaData_OutpostFurniture_CA_LampFloor_02_A", null,
        [
            new("UIOutpostItemMetaDataItem_0", -9, null, 4, FurnitureNs, "ID_OUTPOST_FURNITURE_CA_LAMPFLOOR_02_A", null, ["UI.ItemClassification.Category.Furniture.Lighting"], "/Game/Pioneer/Items/Outpost/Furniture/CA_LampFloor_02_A/T_UI_Icon_OutpostFurniture_CA_LampFloor_02_A.T_UI_Icon_OutpostFurniture_CA_LampFloor_02_A"),
        ]),
        new("DA_UIMetaData_OutpostFurniture_CastIronStove", "/Game/Pioneer/Items/Outpost/Furniture/CastIronStove/DA_UIMetaData_OutpostFurniture_CastIronStove", null,
        [
            new("UIOutpostItemMetaDataItem_0", -8, null, 5, FurnitureNs, "ID_OUTPOST_FURNITURE_FLICKERINGFLAMESP2REWARD_CASTIRONSTOVE", null, null, "/Game/Pioneer/Items/Outpost/Furniture/CastIronStove/T_UI_Icon_OutpostFurniture_CastIronStove.T_UI_Icon_OutpostFurniture_CastIronStove"),
        ]),
        new("DA_UIMetaData_OutpostFurniture_Chambers_BedTable_01_A", "/Game/Pioneer/Items/Outpost/Furniture/Chambers_BedTable_01_A/DA_UIMetaData_OutpostFurniture_Chambers_BedTable_01_A", null,
        [
            new("UIOutpostItemMetaDataItem_0", -9, null, 3, FurnitureNs, "ID_OUTPOST_FURNITURE_CHAMBERS_BEDTABLE_01_A", null, ["UI.ItemClassification.Category.Furniture.Tables"], "/Game/Pioneer/Items/Outpost/Furniture/Chambers_BedTable_01_A/T_UI_Icon_OutpostFurniture_Chambers_BedTable_01_A.T_UI_Icon_OutpostFurniture_Chambers_BedTable_01_A"),
        ]),
    ];
}
