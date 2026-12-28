using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_QuestArea_POI_*</c> asset
/// under <c>/Game/Pioneer/Online/Quests/</c> in batch 23.
/// </summary>
public sealed record OnlineQuestBatchTwentyThreeDefinition(
    string AssetName,
    string DataAssetPackage,
    string? Name,
    bool? LimitInteractionToQuestHavers,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified online quest area definitions (batch 23) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty-five <c>DA_QuestArea_POI_*</c> packages decoded with
/// <c>schemaStatus: complete</c>; absent <c>Name</c> and <c>bLimitInteractionToQuestHavers</c> fields
/// are preserved explicitly as <see langword="null"/>, and exact tag <c>Location.POI.Spaceport</c>
/// is preserved on <c>DA_QuestArea_POI_Spaceport</c>.
/// </summary>
public static class OnlineQuestsBatchTwentyThreeCatalog
{
    /// <summary><c>DA_QuestArea_POI_BG_ResearchCenter</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaBgResearchCenter { get; } = new(
        AssetName: "DA_QuestArea_POI_BG_ResearchCenter",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_BG_ResearchCenter",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.BlueGate.ResearchCenter",
        AssetId: 358693580);

    /// <summary><c>DA_QuestArea_POI_BG_Ridgeline</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaBgRidgeline { get; } = new(
        AssetName: "DA_QuestArea_POI_BG_Ridgeline",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_BG_Ridgeline",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.BlueGate.Ridgeline",
        AssetId: 365971738);

    /// <summary><c>DA_QuestArea_POI_BG_StationOffice</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaBgStationOffice { get; } = new(
        AssetName: "DA_QuestArea_POI_BG_StationOffice",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_BG_StationOffice",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.BlueGate.StationOffice",
        AssetId: 493334076);

    /// <summary><c>DA_QuestArea_POI_BG_TheForest</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaBgTheForest { get; } = new(
        AssetName: "DA_QuestArea_POI_BG_TheForest",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_BG_TheForest",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.BlueGate.TheForest",
        AssetId: 2014367248);

    /// <summary><c>DA_QuestArea_POI_BG_TheMountains</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaBgTheMountains { get; } = new(
        AssetName: "DA_QuestArea_POI_BG_TheMountains",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_BG_TheMountains",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.BlueGate.TheMountains",
        AssetId: 1563856344);

    /// <summary><c>DA_QuestArea_POI_BG_TrafficTunnel</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaBgTrafficTunnel { get; } = new(
        AssetName: "DA_QuestArea_POI_BG_TrafficTunnel",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_BG_TrafficTunnel",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.BlueGate.TrafficTunnel",
        AssetId: -1499474696);

    /// <summary><c>DA_QuestArea_POI_BG_WarehouseComplex</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaBgWarehouseComplex { get; } = new(
        AssetName: "DA_QuestArea_POI_BG_WarehouseComplex",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_BG_WarehouseComplex",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.BlueGate.WarehouseComplex",
        AssetId: 1062750404);

    /// <summary><c>DA_QuestArea_POI_BuriedCity_AbandonedHighwayCamp</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaBuriedCityAbandonedHighwayCamp { get; } = new(
        AssetName: "DA_QuestArea_POI_BuriedCity_AbandonedHighwayCamp",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_BuriedCity_AbandonedHighwayCamp",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.BuriedCity.AbandonedHighwayCamp",
        AssetId: 1206957264);

    /// <summary><c>DA_QuestArea_POI_BuriedCity_ResearchBuilding</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaBuriedCityResearchBuilding { get; } = new(
        AssetName: "DA_QuestArea_POI_BuriedCity_ResearchBuilding",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_BuriedCity_ResearchBuilding",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.BuriedCity.ResearchBuilding",
        AssetId: 662997562);

    /// <summary><c>DA_QuestArea_POI_BuriedCity_ResearchLab</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaBuriedCityResearchLab { get; } = new(
        AssetName: "DA_QuestArea_POI_BuriedCity_ResearchLab",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_BuriedCity_ResearchLab",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.BuriedCity.ResearchLab",
        AssetId: -333216775);

    /// <summary><c>DA_QuestArea_POI_PracticeRange</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaPracticeRange { get; } = new(
        AssetName: "DA_QuestArea_POI_PracticeRange",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_PracticeRange",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.PracticeRange",
        AssetId: 45759636);

    /// <summary><c>DA_QuestArea_POI_Spaceport</c> (verbatim tag <c>Location.POI.Spaceport</c>).</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceport { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Location.POI.Spaceport",
        AssetId: -77040171);

    /// <summary><c>DA_QuestArea_POI_Spaceport_AdminBuilding</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceportAdminBuilding { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport_AdminBuilding",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_AdminBuilding",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.AdminBuilding",
        AssetId: -905464294);

    /// <summary><c>DA_QuestArea_POI_Spaceport_AdminBuilding_Lockers</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceportAdminBuildingLockers { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport_AdminBuilding_Lockers",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_AdminBuilding_Lockers",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.AdminBuilding.Lockers",
        AssetId: -205460457);

    /// <summary><c>DA_QuestArea_POI_Spaceport_AdminBuilding_MedicalExamRoom</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceportAdminBuildingMedicalExamRoom { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport_AdminBuilding_MedicalExamRoom",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_AdminBuilding_MedicalExamRoom",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.AdminBuilding.MedicalExamRoom",
        AssetId: -405566393);

    /// <summary><c>DA_QuestArea_POI_Spaceport_AdminBuilding_Security</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceportAdminBuildingSecurity { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport_AdminBuilding_Security",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_AdminBuilding_Security",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.AdminBuilding.Security",
        AssetId: -1838951667);

    /// <summary><c>DA_QuestArea_POI_Spaceport_ArrivalBuilding</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceportArrivalBuilding { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport_ArrivalBuilding",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_ArrivalBuilding",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.ArrivalBuilding",
        AssetId: -121153821);

    /// <summary><c>DA_QuestArea_POI_Spaceport_ArrivalBuilding_DataStorage</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceportArrivalBuildingDataStorage { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport_ArrivalBuilding_DataStorage",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_ArrivalBuilding_DataStorage",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.ArrivalBuilding.DataStorage",
        AssetId: 790828960);

    /// <summary><c>DA_QuestArea_POI_Spaceport_BrokenPipeline</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceportBrokenPipeline { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport_BrokenPipeline",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_BrokenPipeline",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.BrokenPipeline",
        AssetId: -819209947);

    /// <summary><c>DA_QuestArea_POI_Spaceport_ColonyFieldDepot</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceportColonyFieldDepot { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport_ColonyFieldDepot",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_ColonyFieldDepot",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.ColonyFieldDepot",
        AssetId: 137216998);

    /// <summary><c>DA_QuestArea_POI_Spaceport_CommTower</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceportCommTower { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport_CommTower",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_CommTower",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.CommTower",
        AssetId: -1787396347);

    /// <summary><c>DA_QuestArea_POI_Spaceport_ContainerStorageLockedRoom</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceportContainerStorageLockedRoom { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport_ContainerStorageLockedRoom",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_ContainerStorageLockedRoom",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.FacilitySupport.ContainerStorage.LockedRoom",
        AssetId: -1120699699);

    /// <summary><c>DA_QuestArea_POI_Spaceport_ContainerStorageRoom</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceportContainerStorageRoom { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport_ContainerStorageRoom",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_ContainerStorageRoom",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.ContainerStorageRoom",
        AssetId: -1570898887);

    /// <summary><c>DA_QuestArea_POI_Spaceport_ContainerYard</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceportContainerYard { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport_ContainerYard",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_ContainerYard",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.ContainerYard",
        AssetId: 533083545);

    /// <summary><c>DA_QuestArea_POI_Spaceport_ControlTower</c>.</summary>
    public static OnlineQuestBatchTwentyThreeDefinition AreaSpaceportControlTower { get; } = new(
        AssetName: "DA_QuestArea_POI_Spaceport_ControlTower",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_ControlTower",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.ControlTower",
        AssetId: -905244423);

    /// <summary>All twenty-five extracted quest area definitions in batch 23.</summary>
    public static ImmutableArray<OnlineQuestBatchTwentyThreeDefinition> All { get; } = [
        AreaBgResearchCenter,
        AreaBgRidgeline,
        AreaBgStationOffice,
        AreaBgTheForest,
        AreaBgTheMountains,
        AreaBgTrafficTunnel,
        AreaBgWarehouseComplex,
        AreaBuriedCityAbandonedHighwayCamp,
        AreaBuriedCityResearchBuilding,
        AreaBuriedCityResearchLab,
        AreaPracticeRange,
        AreaSpaceport,
        AreaSpaceportAdminBuilding,
        AreaSpaceportAdminBuildingLockers,
        AreaSpaceportAdminBuildingMedicalExamRoom,
        AreaSpaceportAdminBuildingSecurity,
        AreaSpaceportArrivalBuilding,
        AreaSpaceportArrivalBuildingDataStorage,
        AreaSpaceportBrokenPipeline,
        AreaSpaceportColonyFieldDepot,
        AreaSpaceportCommTower,
        AreaSpaceportContainerStorageLockedRoom,
        AreaSpaceportContainerStorageRoom,
        AreaSpaceportContainerYard,
        AreaSpaceportControlTower,
    ];
}
