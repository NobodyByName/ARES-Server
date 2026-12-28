using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>UIQuestAreaMetaDataItem_0</c> inner export extracted from
/// <c>/Game/Pioneer/UI/QuestAreas/</c> in batch 11. Undecoded outer
/// <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved <c>WorldQuestDataAsset</c>
/// import references, empty <c>Source</c> strings, and absent <c>POIDescription</c> fields
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record UiQuestAreaBatchElevenDefinition(
    string PackagePath,
    string OuterExportName,
    string InnerExportName,
    string? OuterPayload,
    string? WorldQuestDataAsset,
    string PoiNameNamespace,
    string PoiNameKey,
    string? PoiNameSource,
    string? PoiDescriptionNamespace,
    string? PoiDescriptionKey,
    string? PoiDescriptionSource);

/// <summary>
/// Records an undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> export from
/// <c>next-batch-ui-questareas-11.json</c> with its decoded payload explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record UiQuestAreaBatchElevenUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified UI quest area definitions (batch 11) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 50 exports under
/// <c>/Game/Pioneer/UI/QuestAreas/</c> covering <c>RustBeltMutiny5</c> (2), <c>SM_*</c> (4),
/// <c>Spaceport_*</c> (18), and <c>StellaMontis</c> (1) (25 <c>complete</c> inner exports
/// and 25 undecoded outer <c>UIMetaDataAsset</c> exports explicitly left
/// <see langword="null"/>).
/// </summary>
public static class UiQuestAreasBatchElevenCatalog
{
    private const string LocationNs = "/Game/Pioneer/UI/Localization/ST_Location.ST_Location";
    private const string MountainCompoundNs = "/Game/Pioneer/UI/Localization/ST_Location_MountainCompound.ST_Location_MountainCompound";
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 25 extracted <c>UIQuestAreaMetaDataItem_0</c> inner exports in batch 11.</summary>
    public static ImmutableArray<UiQuestAreaBatchElevenDefinition> QuestAreas { get; } = [
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_RustBeltMutiny5_Photo_SecurityBooth", "DA_UIMetaData_QuestArea_RustBeltMutiny5_Photo_SecurityBooth", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_ACERRA", null, LocationNs, "ID_LOCATION_ACERRA", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_RustBeltMutiny5_WaterTower", "DA_UIMetaData_QuestArea_RustBeltMutiny5_WaterTower", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_WATER_TOWERS", null, LocationNs, "ID_LOCATION_SPACEPORT_WATER_TOWERS", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_SM_Assembly_ControlRooms", "DA_UIMetaData_QuestArea_SM_Assembly_ControlRooms", "UIQuestAreaMetaDataItem_0", null, null, MountainCompoundNs, "ID_LOCATION_MOUNTAINCOMPOUND_CONTROL_ROOM", null, MountainCompoundNs, "ID_LOCATION_MOUNTAINCOMPOUND_CONTROL_ROOM", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_SM_Cafeteria", "DA_UIMetaData_QuestArea_SM_Cafeteria", "UIQuestAreaMetaDataItem_0", null, null, MountainCompoundNs, "ID_LOCATION_MOUNTAINCOMPOUND_CAFETERIA", null, MountainCompoundNs, "ID_LOCATION_MOUNTAINCOMPOUND_CAFETERIA", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_SM_LoadingBay", "DA_UIMetaData_QuestArea_SM_LoadingBay", "UIQuestAreaMetaDataItem_0", null, null, MountainCompoundNs, "ID_LOCATION_MOUNTAINCOMPOUND_LOADING_BAY", null, MountainCompoundNs, "ID_LOCATION_MOUNTAINCOMPOUND_LOADING_BAY", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_SM_MedicalArea", "DA_UIMetaData_QuestArea_SM_MedicalArea", "UIQuestAreaMetaDataItem_0", null, null, MountainCompoundNs, "ID_LOCATION_MOUNTAINCOMPOUND_MEDICAL_RESEARCH", null, MountainCompoundNs, "ID_LOCATION_MOUNTAINCOMPOUND_MEDICAL_RESEARCH", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_BunkerInterior", "DA_UIMetaData_QuestArea_Spaceport_BunkerInterior", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_DepartureBuilding_Lobby", "DA_UIMetaData_QuestArea_Spaceport_DepartureBuilding_Lobby", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_DEPARTUREBUILDING", null, null, null, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_FlightControlBuilding_UpperFloor", "DA_UIMetaData_QuestArea_Spaceport_FlightControlBuilding_UpperFloor", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_FLIGHTCONTROL", null, LocationNs, "ID_LOCATION_SPACEPORT_FLIGHTCONTROL", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_Entrance", "DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_Entrance", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_FloodedCellar", "DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_FloodedCellar", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_MonitoringRoom", "DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_MonitoringRoom", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_PowerRoom", "DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_PowerRoom", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_ServerHall", "DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_ServerHall", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_Sphere", "DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_Sphere", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null, LocationNs, "ID_LOCATION_SPACEPORT_BUNKERINTERIOR", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_JiangsuWarehouse", "DA_UIMetaData_QuestArea_Spaceport_JiangsuWarehouse", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_JIANGSU_WAREHOUSE", null, LocationNs, "ID_LOCATION_SPACEPORT_JIANGSU_WAREHOUSE", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_JiangsuWarehouse_LockedRoom", "DA_UIMetaData_QuestArea_Spaceport_JiangsuWarehouse_LockedRoom", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_JIANGSU_WAREHOUSE_LOCKED_ROOM", null, LocationNs, "ID_LOCATION_JIANGSU_WAREHOUSE_LOCKED_ROOM", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_OutskirtsBunker", "DA_UIMetaData_QuestArea_Spaceport_OutskirtsBunker", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_OUTSKIRTSBUNKER", null, LocationNs, "ID_LOCATION_SPACEPORT_OUTSKIRTSBUNKER", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_RocketAssembly", "DA_UIMetaData_QuestArea_Spaceport_RocketAssembly", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_ROCKET_ASSEMBLY", null, LocationNs, "ID_LOCATION_SPACEPORT_ROCKET_ASSEMBLY", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_TopOfLaunchTowers", "DA_UIMetaData_QuestArea_Spaceport_TopOfLaunchTowers", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_TOP_OF_LAUNCH_TOWERS", null, LocationNs, "ID_LOCATION_TOP_OF_LAUNCH_TOWERS", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_TrenchTowerD1_LockedRoom", "DA_UIMetaData_QuestArea_Spaceport_TrenchTowerD1_LockedRoom", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SOUTH_TRENCH_TOWER_LOCKED_ROOM", null, LocationNs, "ID_LOCATION_SOUTH_TRENCH_TOWER_LOCKED_ROOM", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_TrenchTowerD2", "DA_UIMetaData_QuestArea_Spaceport_TrenchTowerD2", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_TRENCHTOWER_NORTH", null, LocationNs, "ID_LOCATION_SPACEPORT_TRENCHTOWER_NORTH", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_TrenchTowerD2_LockedRoom", "DA_UIMetaData_QuestArea_Spaceport_TrenchTowerD2_LockedRoom", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_NORTH_TRENCH_TOWER_LOCKED_ROOM", null, LocationNs, "ID_LOCATION_NORTH_TRENCH_TOWER_LOCKED_ROOM", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_TrenchTowers", "DA_UIMetaData_QuestArea_Spaceport_TrenchTowers", "UIQuestAreaMetaDataItem_0", null, null, LocationNs, "ID_LOCATION_SPACEPORT_THE_TRENCH", null, LocationNs, "ID_LOCATION_SPACEPORT_THE_TRENCH", null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_StellaMontis", "DA_UIMetaData_QuestArea_StellaMontis", "UIQuestAreaMetaDataItem_0", null, null, MountainCompoundNs, "ID_LOCATION_MOUNTAINCOMPOUND", null, MountainCompoundNs, "ID_LOCATION_MOUNTAINCOMPOUND", null),
    ];

    /// <summary>All 25 undecoded outer <c>UIMetaDataAsset</c> exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<UiQuestAreaBatchElevenUndecodedExportDefinition> UndecodedExports { get; } = [
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_RustBeltMutiny5_Photo_SecurityBooth", "DA_UIMetaData_QuestArea_RustBeltMutiny5_Photo_SecurityBooth", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_RustBeltMutiny5_WaterTower", "DA_UIMetaData_QuestArea_RustBeltMutiny5_WaterTower", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_SM_Assembly_ControlRooms", "DA_UIMetaData_QuestArea_SM_Assembly_ControlRooms", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_SM_Cafeteria", "DA_UIMetaData_QuestArea_SM_Cafeteria", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_SM_LoadingBay", "DA_UIMetaData_QuestArea_SM_LoadingBay", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_SM_MedicalArea", "DA_UIMetaData_QuestArea_SM_MedicalArea", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_BunkerInterior", "DA_UIMetaData_QuestArea_Spaceport_BunkerInterior", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_DepartureBuilding_Lobby", "DA_UIMetaData_QuestArea_Spaceport_DepartureBuilding_Lobby", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_FlightControlBuilding_UpperFloor", "DA_UIMetaData_QuestArea_Spaceport_FlightControlBuilding_UpperFloor", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_Entrance", "DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_Entrance", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_FloodedCellar", "DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_FloodedCellar", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_MonitoringRoom", "DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_MonitoringRoom", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_PowerRoom", "DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_PowerRoom", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_ServerHall", "DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_ServerHall", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_Sphere", "DA_UIMetaData_QuestArea_Spaceport_HiddenBunker_Sphere", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_JiangsuWarehouse", "DA_UIMetaData_QuestArea_Spaceport_JiangsuWarehouse", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_JiangsuWarehouse_LockedRoom", "DA_UIMetaData_QuestArea_Spaceport_JiangsuWarehouse_LockedRoom", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_OutskirtsBunker", "DA_UIMetaData_QuestArea_Spaceport_OutskirtsBunker", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_RocketAssembly", "DA_UIMetaData_QuestArea_Spaceport_RocketAssembly", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_TopOfLaunchTowers", "DA_UIMetaData_QuestArea_Spaceport_TopOfLaunchTowers", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_TrenchTowerD1_LockedRoom", "DA_UIMetaData_QuestArea_Spaceport_TrenchTowerD1_LockedRoom", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_TrenchTowerD2", "DA_UIMetaData_QuestArea_Spaceport_TrenchTowerD2", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_TrenchTowerD2_LockedRoom", "DA_UIMetaData_QuestArea_Spaceport_TrenchTowerD2_LockedRoom", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Spaceport_TrenchTowers", "DA_UIMetaData_QuestArea_Spaceport_TrenchTowers", UiMetaDataError, null),
        new("/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_StellaMontis", "DA_UIMetaData_QuestArea_StellaMontis", UiMetaDataError, null),
    ];
}
