namespace Ares.Structs.Game.Inventory;

public sealed record OnlineQuestBatch24Entry(
    string PackageName,
    string AssetPath,
    string? DisplayName,
    bool? LimitInteractionToQuestHavers,
    string IdentifierTag,
    int AssetId);

public static class OnlineQuestsBatch24Catalog
{
    public static OnlineQuestBatch24Entry HiddenBunkerDownloadInformation { get; } = new(
        PackageName: "DA_InteractQuest_HiddenBunker_DownloadInformation",
        AssetPath: "/Game/Pioneer/Online/Quests/MapConditionSpecific/DA_InteractQuest_HiddenBunker_DownloadInformation",
        DisplayName: "DownloadInformation",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.HiddenBunker.DownloadInformation",
        AssetId: -66739287);

    public static OnlineQuestBatch24Entry AreaFrozenTrailsTrainTracksSouth01 { get; } = new(
        PackageName: "DA_QuestArea_FrozenTrails_TrainTracks_South01",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_QuestArea_FrozenTrails_TrainTracks_South01",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.FrozenTrails.TrainTracks.South",
        AssetId: 1171154597);

    public static OnlineQuestBatch24Entry AreaFrozenTrailsFallenCollectorBalcony { get; } = new(
        PackageName: "DA_QuestArea_FrozenTrails_FallenCollector_Balcony",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_QuestArea_FrozenTrails_FallenCollector_Balcony",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.FrozenTrails.FallenCollector.Balcony",
        AssetId: -1129916235);

    public static OnlineQuestBatch24Entry AreaFrozenTrailsFallenARCWreckage { get; } = new(
        PackageName: "DA_QuestArea_FrozenTrails_FallenARCWreckage",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_QuestArea_FrozenTrails_FallenARCWreckage",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.FrozenTrails.FallenCollector.Wreckage",
        AssetId: 1325061919);

    public static OnlineQuestBatch24Entry AreaFrozenTrailsFallenARCLeg03 { get; } = new(
        PackageName: "DA_QuestArea_FrozenTrails_FallenARCLeg_03",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_QuestArea_FrozenTrails_FallenARCLeg_03",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.FrozenTrails.FallenCollector.Leg03",
        AssetId: -2124540308);

    public static OnlineQuestBatch24Entry AreaFrozenTrailsFallenARCLeg02 { get; } = new(
        PackageName: "DA_QuestArea_FrozenTrails_FallenARCLeg_02",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_QuestArea_FrozenTrails_FallenARCLeg_02",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.FrozenTrails.FallenCollector.Leg02",
        AssetId: 104100918);

    public static OnlineQuestBatch24Entry AreaFrozenTrailsFallenARCLeg01 { get; } = new(
        PackageName: "DA_QuestArea_FrozenTrails_FallenARCLeg_01",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_QuestArea_FrozenTrails_FallenARCLeg_01",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.FrozenTrails.FallenCollector.Leg01",
        AssetId: -1417027285);

    public static OnlineQuestBatch24Entry AreaFrozenTrailsCollectorArea06 { get; } = new(
        PackageName: "DA_QuestArea_FrozenTrails_Collector_Area_06",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_QuestArea_FrozenTrails_Collector_Area_06",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.FrozenTrails.FallenCollector.Areas.Area06",
        AssetId: -1201577739);

    public static OnlineQuestBatch24Entry AreaFrozenTrailsCollectorArea05 { get; } = new(
        PackageName: "DA_QuestArea_FrozenTrails_Collector_Area_05",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_QuestArea_FrozenTrails_Collector_Area_05",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.FrozenTrails.FallenCollector.Areas.Area05",
        AssetId: 196405529);

    public static OnlineQuestBatch24Entry AreaFrozenTrailsCollectorArea04 { get; } = new(
        PackageName: "DA_QuestArea_FrozenTrails_Collector_Area_04",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_QuestArea_FrozenTrails_Collector_Area_04",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.FrozenTrails.FallenCollector.Areas.Area04",
        AssetId: -664460606);

    public static OnlineQuestBatch24Entry AreaFrozenTrailsCollectorArea03Top { get; } = new(
        PackageName: "DA_QuestArea_FrozenTrails_Collector_Area_03_Top",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_QuestArea_FrozenTrails_Collector_Area_03_Top",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.FrozenTrails.FallenCollector.Areas.Area03.Top",
        AssetId: -1889381533);

    public static OnlineQuestBatch24Entry AreaFrozenTrailsCollectorArea03 { get; } = new(
        PackageName: "DA_QuestArea_FrozenTrails_Collector_Area_03",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_QuestArea_FrozenTrails_Collector_Area_03",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.FrozenTrails.FallenCollector.Areas.Area03",
        AssetId: -845963449);

    public static OnlineQuestBatch24Entry AreaFrozenTrailsCollectorArea02 { get; } = new(
        PackageName: "DA_QuestArea_FrozenTrails_Collector_Area_02",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_QuestArea_FrozenTrails_Collector_Area_02",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.FrozenTrails.FallenCollector.Areas.Area02",
        AssetId: -80664319);

    public static OnlineQuestBatch24Entry AreaFrozenTrailsCollectorArea01 { get; } = new(
        PackageName: "DA_QuestArea_FrozenTrails_Collector_Area_01",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_QuestArea_FrozenTrails_Collector_Area_01",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.FrozenTrails.FallenCollector.Areas.Area01",
        AssetId: 15428);

    public static OnlineQuestBatch24Entry BigFallenARC142 { get; } = new(
        PackageName: "DA_InteractQuest_BigFallenARC1_42",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_InteractQuest_BigFallenARC1_42",
        DisplayName: "BigFallenARC_1_42",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.FrozenTrail.BigFallenArc1_42",
        AssetId: 1665477875);

    public static OnlineQuestBatch24Entry BigFallenARC141 { get; } = new(
        PackageName: "DA_InteractQuest_BigFallenARC1_41",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_InteractQuest_BigFallenARC1_41",
        DisplayName: "BigFallenARC_1_41",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.FrozenTrail.BigFallenArc1_41",
        AssetId: -736107268);

    public static OnlineQuestBatch24Entry BigFallenARC131 { get; } = new(
        PackageName: "DA_InteractQuest_BigFallenARC1_31",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_InteractQuest_BigFallenARC1_31",
        DisplayName: "BigFallenARC_1_31",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.FrozenTrail.BigFallenArc1_31",
        AssetId: 1716723382);

    public static OnlineQuestBatch24Entry BigFallenARC121 { get; } = new(
        PackageName: "DA_InteractQuest_BigFallenARC1_21",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_InteractQuest_BigFallenARC1_21",
        DisplayName: "BigFallenARC_1_21",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.FrozenTrail.BigFallenArc1_21",
        AssetId: 916356246);

    public static OnlineQuestBatch24Entry BigFallenARC113 { get; } = new(
        PackageName: "DA_InteractQuest_BigFallenARC1_13",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_InteractQuest_BigFallenARC1_13",
        DisplayName: "BigFallenARC_1_13",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.FrozenTrail.BigFallenArc1_13",
        AssetId: 51686571);

    public static OnlineQuestBatch24Entry BigFallenARC111 { get; } = new(
        PackageName: "DA_InteractQuest_BigFallenARC1_11",
        AssetPath: "/Game/Pioneer/Online/Quests/FrozenTrails/UXR/DA_InteractQuest_BigFallenARC1_11",
        DisplayName: "BigFallenARC_1_11",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.FrozenTrail.BigFallenArc1_11",
        AssetId: -934395321);

    public static OnlineQuestBatch24Entry AreaWaterSiphoning { get; } = new(
        PackageName: "DA_QuestArea_WaterSiphoning",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_QuestArea_WaterSiphoning",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.WaterSiphoning",
        AssetId: 123831944);

    public static OnlineQuestBatch24Entry AreaTheStormFindShelter { get; } = new(
        PackageName: "DA_QuestArea_TheStorm_FindShelter",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_QuestArea_TheStorm_FindShelter",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.TheStorm.FindShelter",
        AssetId: -2047324821);

    public static OnlineQuestBatch24Entry AreaTheDamWaterControlRoom { get; } = new(
        PackageName: "DA_QuestArea_TheDam_WaterControlRoom",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_QuestArea_TheDam_WaterControlRoom",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.WaterControlRoom",
        AssetId: 104022740);

    public static OnlineQuestBatch24Entry AreaTheDamVictoryRidge { get; } = new(
        PackageName: "DA_QuestArea_TheDam_VictoryRidge",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_QuestArea_TheDam_VictoryRidge",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.VictoryRidge",
        AssetId: 317197348);

    public static OnlineQuestBatch24Entry AreaTheDamVentilationShaft { get; } = new(
        PackageName: "DA_QuestArea_TheDam_VentilationShaft",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_QuestArea_TheDam_VentilationShaft",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.VentilationShaft",
        AssetId: -1240644523);

    public static IReadOnlyList<OnlineQuestBatch24Entry> InteractionQuests { get; } =
    [
        HiddenBunkerDownloadInformation,
        BigFallenARC142,
        BigFallenARC141,
        BigFallenARC131,
        BigFallenARC121,
        BigFallenARC113,
        BigFallenARC111,
    ];

    public static IReadOnlyList<OnlineQuestBatch24Entry> QuestAreas { get; } =
    [
        AreaFrozenTrailsTrainTracksSouth01,
        AreaFrozenTrailsFallenCollectorBalcony,
        AreaFrozenTrailsFallenARCWreckage,
        AreaFrozenTrailsFallenARCLeg03,
        AreaFrozenTrailsFallenARCLeg02,
        AreaFrozenTrailsFallenARCLeg01,
        AreaFrozenTrailsCollectorArea06,
        AreaFrozenTrailsCollectorArea05,
        AreaFrozenTrailsCollectorArea04,
        AreaFrozenTrailsCollectorArea03Top,
        AreaFrozenTrailsCollectorArea03,
        AreaFrozenTrailsCollectorArea02,
        AreaFrozenTrailsCollectorArea01,
        AreaWaterSiphoning,
        AreaTheStormFindShelter,
        AreaTheDamWaterControlRoom,
        AreaTheDamVictoryRidge,
        AreaTheDamVentilationShaft,
    ];
}
