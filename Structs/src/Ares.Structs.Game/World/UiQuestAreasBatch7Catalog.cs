using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Decoded string table reference for <c>POIName</c> or <c>POIDescription</c>.
/// Empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch7StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Verified cooked properties for an extracted <c>DA_UIMetaData_QuestArea_*</c> asset in
/// <c>/Game/Pioneer/UI/QuestAreas/</c> batch 7.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads, absent optional <c>POIDescription</c>,
/// empty <c>Source</c> strings, and unresolved <c>WorldQuestDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch7Definition(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ItemExportName,
    int ItemSerialSize,
    string? WorldQuestDataAsset,
    UiQuestAreasBatch7StringRef PoiName,
    UiQuestAreasBatch7StringRef? PoiDescription);

/// <summary>
/// Extracted UI quest area definitions (batch 7: 25 packages / 50 exports from
/// <c>/Game/Pioneer/UI/QuestAreas/</c>; 114 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Undecoded outer exports, empty <c>Source</c> strings, absent optional fields, and unresolved refs remain explicitly <c>null</c>.
/// </summary>
public static class UiQuestAreasBatch7Catalog
{
    /// <summary>All 25 decoded UI quest area metadata entries in batch 7.</summary>
    public static ImmutableArray<UiQuestAreasBatch7Definition> AllQuestAreas { get; } = ImmutableArray.Create<UiQuestAreasBatch7Definition>(
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_ElectricalSubstation",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_ElectricalSubstation",
            null,
            "UIQuestAreaMetaDataItem_0",
            118,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_ELECTRICALSUBSTATION", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_ELECTRICALSUBSTATION", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_EncampmentWasabi",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_EncampmentWasabi",
            null,
            "UIQuestAreaMetaDataItem_0",
            122,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_ENCAMPMENTWASABI", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_ENCAMPMENTWASABI", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_EncampmentWasabi_BaronHusk",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_EncampmentWasabi_BaronHusk",
            null,
            "UIQuestAreaMetaDataItem_0",
            96,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_BARONHUSK", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_BARONHUSK", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_FacilitySupport",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_FacilitySupport",
            null,
            "UIQuestAreaMetaDataItem_0",
            120,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_FACILITYSUPPORT", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_FACILITYSUPPORT", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_FacilitySupport_ContainerStorage",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_FacilitySupport_ContainerStorage",
            null,
            "UIQuestAreaMetaDataItem_0",
            122,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_CONTAINERSTORAGE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_CONTAINERSTORAGE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_FacilitySupport_VehicleMaintenance",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_FacilitySupport_VehicleMaintenance",
            null,
            "UIQuestAreaMetaDataItem_0",
            126,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_VEHICLEMAINTENANCE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_VEHICLEMAINTENANCE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_FacilitySupport_VehicleMaintenance_ControlRoom",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_FacilitySupport_VehicleMaintenance_ControlRoom",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_CONTROLROOM", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_CONTROLROOM", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_FoodCourt",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_FoodCourt",
            null,
            "UIQuestAreaMetaDataItem_0",
            108,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_FOODCOURT", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_FOODCOURT", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_FuelPipeline_Baron",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_FuelPipeline_Baron",
            null,
            "UIQuestAreaMetaDataItem_0",
            96,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_BARONHUSK", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_BARONHUSK", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_GasStation",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_GasStation",
            null,
            "UIQuestAreaMetaDataItem_0",
            110,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_GASSTATION", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_GASSTATION", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_Hatch",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_Hatch",
            null,
            "UIQuestAreaMetaDataItem_0",
            96,
            null,
            new("/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints", "SPACEPORT_DEPARTURE_TITLE", null),
            new("/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints", "SPACEPORT_DEPARTURE_TITLE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_HatchControl",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_HatchControl",
            null,
            "UIQuestAreaMetaDataItem_0",
            92,
            null,
            new("/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints", "SPACEPORT_CONTROL_TITLE", null),
            new("/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints", "SPACEPORT_CONTROL_TITLE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_HatchTrenchEast",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_HatchTrenchEast",
            null,
            "UIQuestAreaMetaDataItem_0",
            100,
            null,
            new("/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints", "SPACEPORT_TRENCH_EAST_TITLE", null),
            new("/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints", "SPACEPORT_TRENCH_EAST_TITLE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_HatchTrenchWest",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_HatchTrenchWest",
            null,
            "UIQuestAreaMetaDataItem_0",
            100,
            null,
            new("/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints", "SPACEPORT_TRENCH_WEST_TITLE", null),
            new("/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints", "SPACEPORT_TRENCH_WEST_TITLE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_HatchTunnels",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_HatchTunnels",
            null,
            "UIQuestAreaMetaDataItem_0",
            96,
            null,
            new("/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints", "SPACEPORT_DEPARTURE_TITLE", null),
            new("/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints", "SPACEPORT_DEPARTURE_TITLE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_InsideWalls",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_InsideWalls",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_MAINGROUNDS", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_MAINGROUNDS", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_LaChiesa",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_LaChiesa",
            null,
            "UIQuestAreaMetaDataItem_0",
            106,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_LACHIESA", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_LACHIESA", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_LaunchTower_LaunchPad",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_LaunchTower_LaunchPad",
            null,
            "UIQuestAreaMetaDataItem_0",
            90,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_LAUNCH_PAD", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_LAUNCH_PAD", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_LaunchTowers",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_LaunchTowers",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_LAUNCHTOWERS", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_LAUNCHTOWERS", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_LaunchTowersEast",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_LaunchTowersEast",
            null,
            "UIQuestAreaMetaDataItem_0",
            120,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_EASTLAUNCHTOWER", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_EASTLAUNCHTOWER", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_LaunchTowersWest",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_LaunchTowersWest",
            null,
            "UIQuestAreaMetaDataItem_0",
            120,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_WESTLAUNCHTOWER", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_WESTLAUNCHTOWER", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_MedicalBay",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_MedicalBay",
            null,
            "UIQuestAreaMetaDataItem_0",
            92,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_MEDICAL_BAY", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_MEDICAL_BAY", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_OutsideWalls",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_OutsideWalls",
            null,
            "UIQuestAreaMetaDataItem_0",
            56,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ACERRA_SPACEPORT", null),
            null),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_SecurityCheckpoints",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_SecurityCheckpoints",
            null,
            "UIQuestAreaMetaDataItem_0",
            126,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_SECURITYCHECKPOINT", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_SECURITYCHECKPOINT", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_Spaceport_TheSpaceport",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_Spaceport_TheSpaceport",
            null,
            "UIQuestAreaMetaDataItem_0",
            102,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ACERRA_SPACEPORT", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ACERRA_SPACEPORT", null))
    );
}
