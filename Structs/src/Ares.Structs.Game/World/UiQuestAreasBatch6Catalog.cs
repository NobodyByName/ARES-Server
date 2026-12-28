using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Decoded string table reference for <c>POIName</c> or <c>POIDescription</c>.
/// Empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch6StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Verified cooked properties for an extracted <c>DA_UIMetaData_QuestArea_*</c> asset in
/// <c>/Game/Pioneer/UI/QuestAreas/</c> batch 6.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads, empty <c>Source</c> strings,
/// and unresolved <c>WorldQuestDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch6Definition(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ItemExportName,
    int ItemSerialSize,
    string? WorldQuestDataAsset,
    UiQuestAreasBatch6StringRef PoiName,
    UiQuestAreasBatch6StringRef? PoiDescription);

/// <summary>
/// Extracted UI quest area definitions (batch 6: 25 packages / 50 exports from
/// <c>/Game/Pioneer/UI/QuestAreas/</c>; 139 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Undecoded outer exports, empty <c>Source</c> strings, and unresolved refs remain explicitly <c>null</c>.
/// </summary>
public static class UiQuestAreasBatch6Catalog
{
    /// <summary>All 25 decoded UI quest area metadata entries in batch 6.</summary>
    public static ImmutableArray<UiQuestAreasBatch6Definition> AllQuestAreas { get; } = ImmutableArray.Create<UiQuestAreasBatch6Definition>(
        new(
            "DA_UIMetaData_QuestArea_POI_BG_StationOffice",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_StationOffice",
            null,
            "UIQuestAreaMetaDataItem_0",
            140,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_COMMUNICATION_TOWER_OFFICE", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_COMMUNICATION_TOWER_OFFICE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_TrafficTunnel",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_TrafficTunnel",
            null,
            "UIQuestAreaMetaDataItem_0",
            116,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_TRAFFIC_TUNNEL", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_TRAFFIC_TUNNEL", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_WarehouseComplex",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_WarehouseComplex",
            null,
            "UIQuestAreaMetaDataItem_0",
            120,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_WAREHOUSECOMPLEX", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_WAREHOUSECOMPLEX", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BuriedCity_AbandonedHighwayCamp",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BuriedCity_AbandonedHighwayCamp",
            null,
            "UIQuestAreaMetaDataItem_0",
            132,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_ABANDONEDHIGHWAYCAMP", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_ABANDONEDHIGHWAYCAMP", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BuriedCity_ResearchBuilding",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BuriedCity_ResearchBuilding",
            null,
            "UIQuestAreaMetaDataItem_0",
            108,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_RESEARCH", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_RESEARCH", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BuriedCity_ResearchLab",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BuriedCity_ResearchLab",
            null,
            "UIQuestAreaMetaDataItem_0",
            100,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_RESEARCHLAB", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_RESEARCHLAB", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_FieldDepot_DustOnTheWire",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_FieldDepot_DustOnTheWire",
            null,
            "UIQuestAreaMetaDataItem_0",
            92,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Map.ST_Map", "ID_MARKER_FIELD_STATION", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Map.ST_Map", "ID_MARKER_FIELD_STATION", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_PracticeRange",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_PracticeRange",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_PRACTICERANGE_PRACTICERANGE", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_PRACTICERANGE_PRACTICERANGE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport",
            null,
            "UIQuestAreaMetaDataItem_0",
            82,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ACERRA", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ACERRA", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_AdminBuilding",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_AdminBuilding",
            null,
            "UIQuestAreaMetaDataItem_0",
            104,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DEPARTUREBUILDING", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DEPARTUREBUILDING", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_AdminBuilding_Lockers",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_AdminBuilding_Lockers",
            null,
            "UIQuestAreaMetaDataItem_0",
            104,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_LOCKERS", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_LOCKERS", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_AdminBuilding_MedicalExamRoom",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_AdminBuilding_MedicalExamRoom",
            null,
            "UIQuestAreaMetaDataItem_0",
            120,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_MEDICALEXAMROOM", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_MEDICALEXAMROOM", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_AdminBuilding_Security",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_AdminBuilding_Security",
            null,
            "UIQuestAreaMetaDataItem_0",
            106,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_SECURITY", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_SECURITY", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_ArrivalBuilding",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_ArrivalBuilding",
            null,
            "UIQuestAreaMetaDataItem_0",
            120,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_ARRIVALBUILDING", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_ARRIVALBUILDING", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_ArrivalBuilding_DataStorage",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_ArrivalBuilding_DataStorage",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_DATASTORAGE", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_DATASTORAGE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_BrokenPipes",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_BrokenPipes",
            null,
            "UIQuestAreaMetaDataItem_0",
            118,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_BROKENPIPELINE", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_BROKENPIPELINE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_ColonyFieldDepot",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_ColonyFieldDepot",
            null,
            "UIQuestAreaMetaDataItem_0",
            126,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_COLONYFIELDSTATION", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_COLONYFIELDSTATION", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_CommTower",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_CommTower",
            null,
            "UIQuestAreaMetaDataItem_0",
            128,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_COMMUNICATIONSTOWER", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_COMMUNICATIONSTOWER", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_ContainerStorageLockedRoom",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_ContainerStorageLockedRoom",
            null,
            "UIQuestAreaMetaDataItem_0",
            128,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_CONTAINER_STORAGE_LOCKED_ROOM", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_CONTAINER_STORAGE_LOCKED_ROOM", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_ContainerStorageRoom",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_ContainerStorageRoom",
            null,
            "UIQuestAreaMetaDataItem_0",
            130,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_CONTAINERSTORAGEROOM", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_CONTAINERSTORAGEROOM", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_ContainerYard",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_ContainerYard",
            null,
            "UIQuestAreaMetaDataItem_0",
            116,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_CONTAINERYARD", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_CONTAINERYARD", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_ControlTower",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_ControlTower",
            null,
            "UIQuestAreaMetaDataItem_0",
            120,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_CONTROLTOWER_B6", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_CONTROLTOWER_B6", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_ControlTowerTop",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_ControlTowerTop",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_CONTROLTOWER", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_CONTROLTOWER", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_ControlTower_Top",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_ControlTower_Top",
            null,
            "UIQuestAreaMetaDataItem_0",
            106,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_TOWERTOP", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_TOWERTOP", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_EastPlains",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_EastPlains",
            null,
            "UIQuestAreaMetaDataItem_0",
            110,
            null,
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_EASTPLAINS", null),
            new UiQuestAreasBatch6StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_EASTPLAINS", null))
    );
}
