using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Decoded string table reference for <c>POIName</c> or <c>POIDescription</c>.
/// Empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch1StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Verified cooked properties for an extracted <c>DA_UIMetaData_QuestArea_*</c> asset in
/// <c>/Game/Pioneer/UI/QuestAreas/</c> batch 1.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads and unresolved <c>WorldQuestDataAsset</c> import refs
/// remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch1Definition(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ItemExportName,
    int ItemSerialSize,
    string? WorldQuestDataAsset,
    UiQuestAreasBatch1StringRef PoiName,
    UiQuestAreasBatch1StringRef PoiDescription);

/// <summary>
/// Extracted UI quest area definitions (batch 1: 25 packages / 50 exports from
/// <c>/Game/Pioneer/UI/QuestAreas/</c>; 264 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Undecoded outer exports, empty <c>Source</c> strings, and unresolved refs remain explicitly <c>null</c>.
/// </summary>
public static class UiQuestAreasBatch1Catalog
{
    /// <summary>All 25 decoded UI quest area metadata entries in batch 1.</summary>
    public static ImmutableArray<UiQuestAreasBatch1Definition> AllQuestAreas { get; } = ImmutableArray.Create<UiQuestAreasBatch1Definition>(
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_AWarmPlaceToRest_Grave",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_AWarmPlaceToRest_Grave",
            null,
            "UIQuestAreaMetaDataItem_0",
            92,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_RAIDER_CAMP", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_RAIDER_CAMP", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_AnyMap",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_AnyMap",
            null,
            "UIQuestAreaMetaDataItem_0",
            79,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_MAP_ANY_MAP", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ANY_MAP", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BC_POI_DerailedTrain",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BC_POI_DerailedTrain",
            null,
            "UIQuestAreaMetaDataItem_0",
            110,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_OUTSKIRTS", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_OUTSKIRTS", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BC_POI_MarketRuins",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BC_POI_MarketRuins",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_MARKETRUINS", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_MARKETRUINS", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BC_POI_ResistanceHQ",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BC_POI_ResistanceHQ",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_DESERTEDGE", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_DESERTEDGE", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BG_BackOfTunnel",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BG_BackOfTunnel",
            null,
            "UIQuestAreaMetaDataItem_0",
            116,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_TRAFFIC_TUNNEL", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_TRAFFIC_TUNNEL", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BG_Farmlands",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BG_Farmlands",
            null,
            "UIQuestAreaMetaDataItem_0",
            106,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_FARMLANDS", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_FARMLANDS", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BG_HomeToRoost_LockerRoom",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BG_HomeToRoost_LockerRoom",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_SECURITY_WING", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_SECURITY_WING", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BG_OliveGrove",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BG_OliveGrove",
            null,
            "UIQuestAreaMetaDataItem_0",
            110,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_OLIVE_GROVE", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_OLIVE_GROVE", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BG_SecurityWing",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BG_SecurityWing",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_SECURITY_WING", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_SECURITY_WING", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BG_SecurityWing_StrongRoom",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BG_SecurityWing_StrongRoom",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_SECURITY_WING", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_SECURITY_WING", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BG_TheForest",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BG_TheForest",
            null,
            "UIQuestAreaMetaDataItem_0",
            108,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_THE_FOREST", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_THE_FOREST", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BG_TheMountains",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BG_TheMountains",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_THE_MOUNTAINS", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_THE_MOUNTAINS", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_Bilguns_RaiderCamp",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Bilguns_RaiderCamp",
            null,
            "UIQuestAreaMetaDataItem_0",
            122,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_BILGUUNS_HIDEOUT", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_BILGUUNS_HIDEOUT", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BlueGate",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BlueGate",
            null,
            "UIQuestAreaMetaDataItem_0",
            104,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_DECIMARE", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_DECIMARE", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BlueGate_KeepingAnEyeOut_Hideout",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BlueGate_KeepingAnEyeOut_Hideout",
            null,
            "UIQuestAreaMetaDataItem_0",
            120,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_HIGHWAY_COLLAPSE", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_HIGHWAY_COLLAPSE", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BlueGate_Mantikor_Office",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BlueGate_Mantikor_Office",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_SECURITY_WING", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_SECURITY_WING", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BlueGate_PilgrimsPeak_Antenna",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BlueGate_PilgrimsPeak_Antenna",
            null,
            "UIQuestAreaMetaDataItem_0",
            102,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_ANTENNA", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_ANTENNA", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BlueGate_SecurityWing_ControlRoom",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BlueGate_SecurityWing_ControlRoom",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_SECURITY_WING", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_SECURITY_WING", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BlueGate_TheCleanDream",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BlueGate_TheCleanDream",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_BUNKER_MAINTENANCE", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_BUNKER_MAINTENANCE", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BrokenMonument_HallowedGrounds",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BrokenMonument_HallowedGrounds",
            null,
            "UIQuestAreaMetaDataItem_0",
            98,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_SCRAP_YARD", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_SCRAP_YARD", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BuriedCity",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity",
            null,
            "UIQuestAreaMetaDataItem_0",
            90,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BuriedCity_ApartmentBuildingB2",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_ApartmentBuildingB2",
            null,
            "UIQuestAreaMetaDataItem_0",
            130,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_APARTMENTBUILDINGB2", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_APARTMENTBUILDINGB2", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BuriedCity_BarricadedRoom",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_BarricadedRoom",
            null,
            "UIQuestAreaMetaDataItem_0",
            130,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_APARTMENTBUILDINGA2", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_APARTMENTBUILDINGA2", null)),
        new UiQuestAreasBatch1Definition(
            "DA_UIMetaData_QuestArea_BuriedCity_BreachableParkingGarage",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_BreachableParkingGarage",
            null,
            "UIQuestAreaMetaDataItem_0",
            106,
            null,
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_PARKING", null),
            new UiQuestAreasBatch1StringRef("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_PARKING", null))
    );
}
