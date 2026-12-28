using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Decoded string table reference for <c>POIName</c> or <c>POIDescription</c>.
/// Empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch9StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Verified cooked properties for an extracted <c>DA_UIMetaData_QuestArea_*</c> asset in
/// <c>/Game/Pioneer/UI/QuestAreas/</c> batch 9.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads, absent optional <c>POIDescription</c>,
/// empty <c>Source</c> strings, and unresolved <c>WorldQuestDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch9Definition(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ItemExportName,
    int ItemSerialSize,
    string? WorldQuestDataAsset,
    UiQuestAreasBatch9StringRef PoiName,
    UiQuestAreasBatch9StringRef? PoiDescription);

/// <summary>
/// Extracted UI quest area definitions (batch 9: 25 packages / 50 exports from
/// <c>/Game/Pioneer/UI/QuestAreas/</c>; 64 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Undecoded outer exports, empty <c>Source</c> strings, absent optional fields, and unresolved refs remain explicitly <c>null</c>.
/// </summary>
public static class UiQuestAreasBatch9Catalog
{
    /// <summary>All 25 decoded UI quest area metadata entries in batch 9.</summary>
    public static ImmutableArray<UiQuestAreasBatch9Definition> AllQuestAreas { get; } = ImmutableArray.Create<UiQuestAreasBatch9Definition>(
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_HydroponicDome",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_HydroponicDome",
            null,
            "UIQuestAreaMetaDataItem_0",
            106,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_HYDROPONICDOME", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_HYDROPONICDOME", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_HydroponicDomeComplex",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_HydroponicDomeComplex",
            null,
            "UIQuestAreaMetaDataItem_0",
            120,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_HYDROPONICDOMECOMPLEX", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_HYDROPONICDOMECOMPLEX", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_LoadingBay",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_LoadingBay",
            null,
            "UIQuestAreaMetaDataItem_0",
            98,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_LOADINGBAY", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_LOADINGBAY", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_Maintenance",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_Maintenance",
            null,
            "UIQuestAreaMetaDataItem_0",
            100,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_MAINTENANCE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_MAINTENANCE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_OldBattleground",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_OldBattleground",
            null,
            "UIQuestAreaMetaDataItem_0",
            108,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_OLDBATTLEGROUND", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_OLDBATTLEGROUND", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_PatternHouse",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_PatternHouse",
            null,
            "UIQuestAreaMetaDataItem_0",
            102,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_PATTERNHOUSE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_PATTERNHOUSE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_RaiderOutpostEast",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_RaiderOutpostEast",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_RAIDEROUTPOSTEAST", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_RAIDEROUTPOSTEAST", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_RedLake",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_RedLake",
            null,
            "UIQuestAreaMetaDataItem_0",
            92,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_REDLAKE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_REDLAKE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_RedLake_ElectricalTower",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_RedLake_ElectricalTower",
            null,
            "UIQuestAreaMetaDataItem_0",
            108,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_ELECTRICALTOWER", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_ELECTRICALTOWER", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_ResearchCenter",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_ResearchCenter",
            null,
            "UIQuestAreaMetaDataItem_0",
            102,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_TESTINGANNEX", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_TESTINGANNEX", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_ResearchLab",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_ResearchLab",
            null,
            "UIQuestAreaMetaDataItem_0",
            100,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_RESEARCHLAB", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_RESEARCHLAB", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_ResearchStation",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_ResearchStation",
            null,
            "UIQuestAreaMetaDataItem_0",
            65,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_THEDAMRESEARCHSTATION", null),
            null),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_SouthSwampOutpost",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_SouthSwampOutpost",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_SOUTHSWAMPOUTPOST", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_SOUTHSWAMPOUTPOST", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_SpillwayGates",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_SpillwayGates",
            null,
            "UIQuestAreaMetaDataItem_0",
            104,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_SPILLWAYGATES", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_SPILLWAYGATES", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_SpilwayGates",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_SpilwayGates",
            null,
            "UIQuestAreaMetaDataItem_0",
            104,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_SPILLWAYGATES", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_SPILLWAYGATES", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_Swamp_FloodSpillIntake",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_Swamp_FloodSpillIntake",
            null,
            "UIQuestAreaMetaDataItem_0",
            110,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_FLOODSPILLINTAKE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_FLOODSPILLINTAKE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_SwampsideElevatorCourtyard",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_SwampsideElevatorCourtyard",
            null,
            "UIQuestAreaMetaDataItem_0",
            128,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_WATER_TREATMENT_COURTYARD", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_WATER_TREATMENT_COURTYARD", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_TestingAnnex_FloodedCellar",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_TestingAnnex_FloodedCellar",
            null,
            "UIQuestAreaMetaDataItem_0",
            104,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_FLOODEDCELLAR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_FLOODEDCELLAR", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_TestingAnnex_Information",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_TestingAnnex_Information",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_TESTINGANNEXINFORMATION", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_TESTINGANNEXINFORMATION", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_TestingAnnex_LockedRoomA",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_TestingAnnex_LockedRoomA",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_TESTING_ANNEX_SECURE_ROOM_A", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_TESTING_ANNEX_SECURE_ROOM_A", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_TestingAnnex_LockedRoomB",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_TestingAnnex_LockedRoomB",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_TESTING_ANNEX_SECURE_ROOM_B", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_TESTING_ANNEX_SECURE_ROOM_B", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_TestingAnnex_Monitoringroom1",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_TestingAnnex_Monitoringroom1",
            null,
            "UIQuestAreaMetaDataItem_0",
            126,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_TESTINGANNEXMONITORROOM1", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_TESTINGANNEXMONITORROOM1", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_TheBreach",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_TheBreach",
            null,
            "UIQuestAreaMetaDataItem_0",
            90,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_BREACH", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_BREACH", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_WasabiWreckage",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_WasabiWreckage",
            null,
            "UIQuestAreaMetaDataItem_0",
            96,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_BARONHUSK", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_BARONHUSK", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_TheDam_WaterControlBuilding",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_TheDam_WaterControlBuilding",
            null,
            "UIQuestAreaMetaDataItem_0",
            106,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_WATERTREATMENT", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_WATERTREATMENT", null))
    );
}
