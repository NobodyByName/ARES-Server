using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_QuestArea_POI_TheDam_*</c> asset
/// under <c>/Game/Pioneer/Online/Quests/</c> in batch 26.
/// </summary>
public sealed record OnlineQuestBatchTwentySixDefinition(
    string AssetName,
    string DataAssetPackage,
    string? Name,
    bool? LimitInteractionToQuestHavers,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified online quest area definitions (batch 26) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty-five <c>DA_QuestArea_POI_TheDam_*</c> packages decoded
/// with <c>schemaStatus: complete</c>; absent <c>Name</c> and <c>bLimitInteractionToQuestHavers</c>
/// fields are preserved explicitly as <see langword="null"/>, and verbatim tag/name differences are
/// preserved exactly.
/// </summary>
public static class OnlineQuestsBatchTwentySixCatalog
{
    /// <summary><c>DA_QuestArea_POI_TheDam_WaterControlBuilding_LockedRoom</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamWaterControlBuildingLockedRoom { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_WaterControlBuilding_LockedRoom",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_WaterControlBuilding_LockedRoom",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.WaterControlBuilding.LockedRoom",
        AssetId: -338254251);

    /// <summary><c>DA_QuestArea_POI_TheDam_WaterControlBuilding_ControlRoom</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamWaterControlBuildingControlRoom { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_WaterControlBuilding_ControlRoom",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_WaterControlBuilding_ControlRoom",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.WaterControlBuilding.ControlRoom",
        AssetId: -250362939);

    /// <summary><c>DA_QuestArea_POI_TheDam_WaterControlBuilding</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamWaterControlBuilding { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_WaterControlBuilding",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_WaterControlBuilding",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.WaterControlBuilding",
        AssetId: 142232784);

    /// <summary><c>DA_QuestArea_POI_TheDam_WasabiWreckage</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamWasabiWreckage { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_WasabiWreckage",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_WasabiWreckage",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Location.POI.TheDam.WasabiWreckage",
        AssetId: -1929207142);

    /// <summary><c>DA_QuestArea_POI_TheDam_TheBreach</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamTheBreach { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_TheBreach",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_TheBreach",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.CollapsedSpillway",
        AssetId: 1348038343);

    /// <summary><c>DA_QuestArea_POI_TheDam_TestingAnnex_Monitoringroom1</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamTestingAnnexMonitoringroom1 { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_TestingAnnex_Monitoringroom1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_TestingAnnex_Monitoringroom1",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.TestingAnnex.Monitoringroom1",
        AssetId: -921667338);

    /// <summary><c>DA_QuestArea_POI_TheDam_TestingAnnex_LockedRoomB</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamTestingAnnexLockedRoomB { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_TestingAnnex_LockedRoomB",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_TestingAnnex_LockedRoomB",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.ResearchCenter.LockedRoomB",
        AssetId: 809188288);

    /// <summary><c>DA_QuestArea_POI_TheDam_TestingAnnex_LockedRoomA</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamTestingAnnexLockedRoomA { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_TestingAnnex_LockedRoomA",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_TestingAnnex_LockedRoomA",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.ResearchCenter.LockedRoomA",
        AssetId: 1772340967);

    /// <summary><c>DA_QuestArea_POI_TheDam_TestingAnnex_Information</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamTestingAnnexInformation { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_TestingAnnex_Information",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_TestingAnnex_Information",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.TestingAnnex.Information",
        AssetId: 799772164);

    /// <summary><c>DA_QuestArea_POI_TheDam_TestingAnnex_FloodedCellar</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamTestingAnnexFloodedCellar { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_TestingAnnex_FloodedCellar",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_TestingAnnex_FloodedCellar",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.TestingAnnex.FloodedCellar",
        AssetId: -1505197803);

    /// <summary><c>DA_QuestArea_POI_TheDam_TestingAnnex</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamTestingAnnex { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_TestingAnnex",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_TestingAnnex",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.ResearchCenter",
        AssetId: -1983962378);

    /// <summary><c>DA_QuestArea_POI_TheDam_SwampsideElevatorCourtyard</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamSwampsideElevatorCourtyard { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_SwampsideElevatorCourtyard",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_SwampsideElevatorCourtyard",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.SwampsideElevatorCourtyard",
        AssetId: -792004954);

    /// <summary><c>DA_QuestArea_POI_TheDam_Swamp_FloodSpillIntake</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamSwampFloodSpillIntake { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_Swamp_FloodSpillIntake",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_Swamp_FloodSpillIntake",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.FloodspillIntake",
        AssetId: -388218237);

    /// <summary><c>DA_QuestArea_POI_TheDam_SpilwayGates</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamSpilwayGates { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_SpilwayGates",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_SpilwayGates",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.SpilwayGates",
        AssetId: 1766798836);

    /// <summary><c>DA_QuestArea_POI_TheDam_SpillwayGates</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamSpillwayGates { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_SpillwayGates",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_SpillwayGates",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.SpillwayGates",
        AssetId: -670776006);

    /// <summary><c>DA_QuestArea_POI_TheDam_SouthSwampOutpost</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamSouthSwampOutpost { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_SouthSwampOutpost",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_SouthSwampOutpost",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.SouthSwampOutpost",
        AssetId: -1312336194);

    /// <summary><c>DA_QuestArea_POI_TheDam_ResearchStation</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamResearchStation { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_ResearchStation",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_ResearchStation",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.ResearchStation",
        AssetId: 807491167);

    /// <summary><c>DA_QuestArea_POI_TheDam_ResearchLab</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamResearchLab { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_ResearchLab",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_ResearchLab",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.ResearchLab",
        AssetId: 738078296);

    /// <summary><c>DA_QuestArea_POI_TheDam_RedLakes</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamRedLakes { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_RedLakes",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_RedLakes",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.RedLakes",
        AssetId: -775961073);

    /// <summary><c>DA_QuestArea_POI_TheDam_RedLake_ElectricalTower</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamRedLakeElectricalTower { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_RedLake_ElectricalTower",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_RedLake_ElectricalTower",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.RedLake.ElectricalTower",
        AssetId: 366290626);

    /// <summary><c>DA_QuestArea_POI_TheDam_RaiderOutpostEast</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamRaiderOutpostEast { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_RaiderOutpostEast",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_RaiderOutpostEast",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Location.POI.TheDam.Building.RaiderOutpostEast",
        AssetId: -860490854);

    /// <summary><c>DA_QuestArea_POI_TheDam_PrimaryFacilities</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamPrimaryFacilities { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_PrimaryFacilities",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_PrimaryFacilities",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.PrimaryFacilities",
        AssetId: 1245633312);

    /// <summary><c>DA_QuestArea_POI_TheDam_PatternHouse</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamPatternHouse { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_PatternHouse",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_PatternHouse",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.PatternHouse",
        AssetId: -1961745746);

    /// <summary><c>DA_QuestArea_POI_TheDam_OldBattleground</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamOldBattleground { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_OldBattleground",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_OldBattleground",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.OldBattleground",
        AssetId: 168714104);

    /// <summary><c>DA_QuestArea_POI_TheDam_Maintenance</c>.</summary>
    public static OnlineQuestBatchTwentySixDefinition AreaTheDamMaintenance { get; } = new(
        AssetName: "DA_QuestArea_POI_TheDam_Maintenance",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_Maintenance",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.Maintenance",
        AssetId: 772457118);

    /// <summary>All twenty-five extracted <c>DA_QuestArea_POI_TheDam_*</c> definitions in batch 26.</summary>
    public static ImmutableArray<OnlineQuestBatchTwentySixDefinition> Areas { get; } = [
        AreaTheDamWaterControlBuildingLockedRoom,
        AreaTheDamWaterControlBuildingControlRoom,
        AreaTheDamWaterControlBuilding,
        AreaTheDamWasabiWreckage,
        AreaTheDamTheBreach,
        AreaTheDamTestingAnnexMonitoringroom1,
        AreaTheDamTestingAnnexLockedRoomB,
        AreaTheDamTestingAnnexLockedRoomA,
        AreaTheDamTestingAnnexInformation,
        AreaTheDamTestingAnnexFloodedCellar,
        AreaTheDamTestingAnnex,
        AreaTheDamSwampsideElevatorCourtyard,
        AreaTheDamSwampFloodSpillIntake,
        AreaTheDamSpilwayGates,
        AreaTheDamSpillwayGates,
        AreaTheDamSouthSwampOutpost,
        AreaTheDamResearchStation,
        AreaTheDamResearchLab,
        AreaTheDamRedLakes,
        AreaTheDamRedLakeElectricalTower,
        AreaTheDamRaiderOutpostEast,
        AreaTheDamPrimaryFacilities,
        AreaTheDamPatternHouse,
        AreaTheDamOldBattleground,
        AreaTheDamMaintenance,
    ];
}
