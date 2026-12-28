using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_QuestArea_POI_Spaceport_*</c> asset under
/// <c>/Game/Pioneer/Online/Quests/</c> in batch 27.
/// </summary>
public sealed record OnlineQuestBatch27Definition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified online quest area definitions (batch 27) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty-five <c>DA_QuestArea_POI_Spaceport_*</c> assets decoded
/// with <c>schemaStatus: complete</c>.
/// </summary>
public static class OnlineQuestsBatch27Catalog
{
    /// <summary><c>DA_QuestArea_POI_Spaceport_ControlTowerTop</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportControlTowerTopLocation { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_ControlTowerTop",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_ControlTowerTop",
        IdentifierTag: "Location.POI.Spaceport.Building.ControlTower",
        AssetId: 582605404);

    /// <summary><c>DA_QuestArea_POI_Spaceport_ControlTower_Top</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportControlTowerTopArea { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_ControlTower_Top",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_ControlTower_Top",
        IdentifierTag: "Online.Quest.Area.Spaceport.ControlTower.Top",
        AssetId: -1409140787);

    /// <summary><c>DA_QuestArea_POI_Spaceport_EastPlains</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportEastPlains { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_EastPlains",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_EastPlains",
        IdentifierTag: "Online.Quest.Area.Spaceport.EastPlains",
        AssetId: -648568094);

    /// <summary><c>DA_QuestArea_POI_Spaceport_ElectricalSubstation</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportElectricalSubstation { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_ElectricalSubstation",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_ElectricalSubstation",
        IdentifierTag: "Online.Quest.Area.Spaceport.ElectricalSubstation",
        AssetId: 339783171);

    /// <summary><c>DA_QuestArea_POI_Spaceport_EncampmentWasabi</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportEncampmentWasabi { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_EncampmentWasabi",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_EncampmentWasabi",
        IdentifierTag: "Online.Quest.Area.Spaceport.EncampmentWasabi",
        AssetId: -1103247329);

    /// <summary><c>DA_QuestArea_POI_Spaceport_EncampmentWasabi_BaronHusk</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportEncampmentWasabiBaronHusk { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_EncampmentWasabi_BaronHusk",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_EncampmentWasabi_BaronHusk",
        IdentifierTag: "Online.Quest.Area.Spaceport.EncampmentWasabi.BaronHusk",
        AssetId: 939865347);

    /// <summary><c>DA_QuestArea_POI_Spaceport_FacilitySupport</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportFacilitySupport { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_FacilitySupport",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_FacilitySupport",
        IdentifierTag: "Online.Quest.Area.Spaceport.FacilitySupport",
        AssetId: 1039435132);

    /// <summary><c>DA_QuestArea_POI_Spaceport_FacilitySupport_ContainerStorage</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportFacilitySupportContainerStorage { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_FacilitySupport_ContainerStorage",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_FacilitySupport_ContainerStorage",
        IdentifierTag: "Online.Quest.Area.Spaceport.FacilitySupport.ContainerStorage",
        AssetId: -128838787);

    /// <summary><c>DA_QuestArea_POI_Spaceport_FacilitySupport_VehicleMaintenance</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportFacilitySupportVehicleMaintenance { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_FacilitySupport_VehicleMaintenance",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_FacilitySupport_VehicleMaintenance",
        IdentifierTag: "Online.Quest.Area.Spaceport.FacilitySupport.VehicleMaintenance",
        AssetId: 864800413);

    /// <summary><c>DA_QuestArea_POI_Spaceport_FacilitySupport_VehicleMaintenance_ControlRoom</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportFacilitySupportVehicleMaintenanceControlRoom { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_FacilitySupport_VehicleMaintenance_ControlRoom",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_FacilitySupport_VehicleMaintenance_ControlRoom",
        IdentifierTag: "Online.Quest.Area.Spaceport.FacilitySupport.VehicleMaintenance.ControlRoom",
        AssetId: -154379789);

    /// <summary><c>DA_QuestArea_POI_Spaceport_FoodCourt</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportFoodCourt { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_FoodCourt",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_FoodCourt",
        IdentifierTag: "Location.POI.Spaceport.Building.Arrival.FoodCourt",
        AssetId: -1779270817);

    /// <summary><c>DA_QuestArea_POI_Spaceport_FuelPipeline_BaronHusk</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportFuelPipelineBaronHusk { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_FuelPipeline_BaronHusk",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_FuelPipeline_BaronHusk",
        IdentifierTag: "Online.Quest.Area.Spaceport.FuelPipeline.BaronHusk",
        AssetId: -281739897);

    /// <summary><c>DA_QuestArea_POI_Spaceport_GasStation</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportGasStation { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_GasStation",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_GasStation",
        IdentifierTag: "Location.POI.Spaceport.Building.GasStation",
        AssetId: -280392940);

    /// <summary><c>DA_QuestArea_POI_Spaceport_Hatch</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportHatch { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_Hatch",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_Hatch",
        IdentifierTag: "Location.POI.Spaceport.Hatch",
        AssetId: -944762361);

    /// <summary><c>DA_QuestArea_POI_Spaceport_HatchControl</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportHatchControl { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_HatchControl",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_HatchControl",
        IdentifierTag: "Online.Quest.Area.Spaceport.HatchControl",
        AssetId: -1024172470);

    /// <summary><c>DA_QuestArea_POI_Spaceport_HatchTrenchEast</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportHatchTrenchEast { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_HatchTrenchEast",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_HatchTrenchEast",
        IdentifierTag: "Online.Quest.Area.Spaceport.HatchTrench.East",
        AssetId: -947369263);

    /// <summary><c>DA_QuestArea_POI_Spaceport_HatchTrenchWest</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportHatchTrenchWest { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_HatchTrenchWest",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_HatchTrenchWest",
        IdentifierTag: "Online.Quest.Area.Spaceport.HatchTrench.West",
        AssetId: 983247932);

    /// <summary><c>DA_QuestArea_POI_Spaceport_HatchTunnels</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportHatchTunnels { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_HatchTunnels",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_HatchTunnels",
        IdentifierTag: "Online.Quest.Area.Spaceport.HatchTunnels",
        AssetId: -741436747);

    /// <summary><c>DA_QuestArea_POI_Spaceport_InsideWalls</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportInsideWalls { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_InsideWalls",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_InsideWalls",
        IdentifierTag: "Online.Quest.Area.Spaceport.InsideWalls",
        AssetId: -1547455771);

    /// <summary><c>DA_QuestArea_POI_Spaceport_LaChiesa</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportLaChiesa { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_LaChiesa",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_LaChiesa",
        IdentifierTag: "Online.Quest.Area.Spaceport.LaChiesa",
        AssetId: -1664616523);

    /// <summary><c>DA_QuestArea_POI_Spaceport_LaunchTower_LaunchPad</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportLaunchTowerLaunchPad { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_LaunchTower_LaunchPad",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_LaunchTower_LaunchPad",
        IdentifierTag: "Online.Quest.Area.Spaceport.LaunchTower.LaunchPad",
        AssetId: -813213193);

    /// <summary><c>DA_QuestArea_POI_Spaceport_LaunchTowers</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportLaunchTowers { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_LaunchTowers",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_LaunchTowers",
        IdentifierTag: "Location.POI.Building.Tower.LaunchTowers",
        AssetId: 1633835086);

    /// <summary><c>DA_QuestArea_POI_Spaceport_LaunchTowersEast</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportLaunchTowersEast { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_LaunchTowersEast",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_LaunchTowersEast",
        IdentifierTag: "Location.POI.Spaceport.Building.LaunchTowerEast",
        AssetId: 1093014723);

    /// <summary><c>DA_QuestArea_POI_Spaceport_LaunchTowersWest</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportLaunchTowersWest { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_LaunchTowersWest",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_LaunchTowersWest",
        IdentifierTag: "Location.POI.Spaceport.Building.LaunchTowerWest",
        AssetId: 126972331);

    /// <summary><c>DA_QuestArea_POI_Spaceport_MedicalBay</c>.</summary>
    public static OnlineQuestBatch27Definition SpaceportMedicalBay { get; } = new(
        Name: "DA_QuestArea_POI_Spaceport_MedicalBay",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_MedicalBay",
        IdentifierTag: "Online.Quest.Area.Spaceport.ArrivalBuilding.MedicalBay",
        AssetId: -612039539);

    /// <summary>All twenty-five extracted <c>DA_QuestArea_POI_Spaceport_*</c> definitions in batch 27.</summary>
    public static ImmutableArray<OnlineQuestBatch27Definition> All { get; } = [
        SpaceportControlTowerTopLocation,
        SpaceportControlTowerTopArea,
        SpaceportEastPlains,
        SpaceportElectricalSubstation,
        SpaceportEncampmentWasabi,
        SpaceportEncampmentWasabiBaronHusk,
        SpaceportFacilitySupport,
        SpaceportFacilitySupportContainerStorage,
        SpaceportFacilitySupportVehicleMaintenance,
        SpaceportFacilitySupportVehicleMaintenanceControlRoom,
        SpaceportFoodCourt,
        SpaceportFuelPipelineBaronHusk,
        SpaceportGasStation,
        SpaceportHatch,
        SpaceportHatchControl,
        SpaceportHatchTrenchEast,
        SpaceportHatchTrenchWest,
        SpaceportHatchTunnels,
        SpaceportInsideWalls,
        SpaceportLaChiesa,
        SpaceportLaunchTowerLaunchPad,
        SpaceportLaunchTowers,
        SpaceportLaunchTowersEast,
        SpaceportLaunchTowersWest,
        SpaceportMedicalBay,
    ];
}
