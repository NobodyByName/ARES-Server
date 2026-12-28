namespace Ares.Structs.Game.Quests;

/// <summary>
/// Extracted online quest, quest area, or outpost project definition from
/// <c>/Game/Pioneer/Online/Quests/</c>.
/// Absent fields remain <see langword="null"/>.
/// </summary>
public sealed record OnlineQuestBatchTwentyTwoDefinition(
    string AssetName,
    string PackagePath,
    string Identifier,
    int AssetId,
    string? Name,
    bool? LimitInteractionToQuestHavers);

/// <summary>
/// Catalog of 25 <c>complete</c> online quest, quest area, and outpost project assets
/// sourced from <c>next-batch-online-quests-22.json</c>.
/// </summary>
public static class OnlineQuestsBatchTwentyTwoCatalog
{
    public static IReadOnlyList<OnlineQuestBatchTwentyTwoDefinition> Assets { get; } =
    [
        new(
            AssetName: "DA_InteractionQuest_ProjectEcho1_2",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_3/DA_InteractionQuest_ProjectEcho1_2",
            Identifier: "Online.Quest.Interact.StellaMontis.ProjectEchostride1_2",
            AssetId: -503265023,
            Name: "Project Echostride 2",
            LimitInteractionToQuestHavers: true),
        new(
            AssetName: "DA_InteractionQuest_ProjectEcho1_1",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_3/DA_InteractionQuest_ProjectEcho1_1",
            Identifier: "Online.Quest.Interact.StellaMontis.ProjectEchostride1_1",
            AssetId: -1335660632,
            Name: "Project Echostride 1",
            LimitInteractionToQuestHavers: true),
        new(
            AssetName: "DA_QuestArea_ResearchersFloor",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_2/DA_QuestArea_ResearchersFloor",
            Identifier: "Online.Quest.Area.BuriedCity.WestVillage.AptBuildingA1.ResearchersFloor",
            AssetId: 756762597,
            Name: null,
            LimitInteractionToQuestHavers: null),
        new(
            AssetName: "DA_QuestArea_EnelicaBuildings",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_2/DA_QuestArea_EnelicaBuildings",
            Identifier: "Online.Quest.Area.EnelicaBuilding",
            AssetId: -2095523250,
            Name: null,
            LimitInteractionToQuestHavers: null),
        new(
            AssetName: "DA_QuestArea_BG_SecurityWing_StrongRoom",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_2/DA_QuestArea_BG_SecurityWing_StrongRoom",
            Identifier: "Online.Quest.Area.BlueGate.SecurityWing.StrongRoom",
            AssetId: -355837200,
            Name: null,
            LimitInteractionToQuestHavers: null),
        new(
            AssetName: "DA_QuestArea_BG_SecurityWing",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_2/DA_QuestArea_BG_SecurityWing",
            Identifier: "Online.Quest.Area.BlueGate.SecurityWing",
            AssetId: 1177597147,
            Name: null,
            LimitInteractionToQuestHavers: null),
        new(
            AssetName: "DA_InteractQuest_PavingTheWay1_2",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_2/DA_InteractQuest_PavingTheWay1_2",
            Identifier: "Online.Quest.Interact.PavingTheWay1_2",
            AssetId: 17135446,
            Name: "Paving the Way 1",
            LimitInteractionToQuestHavers: true),
        new(
            AssetName: "DA_InteractQuest_PavingTheWay1_1",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_2/DA_InteractQuest_PavingTheWay1_1",
            Identifier: "Online.Quest.Interact.PavingTheWay1_1",
            AssetId: -1248479839,
            Name: "Paving the Way 1",
            LimitInteractionToQuestHavers: true),
        new(
            AssetName: "DA_InteractQuest_Groundbreaking_Key",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_2/DA_InteractQuest_Groundbreaking_Key",
            Identifier: "Online.Quest.Interact.Groundbreaking_Key",
            AssetId: -689603018,
            Name: "Paving the Way 1",
            LimitInteractionToQuestHavers: true),
        new(
            AssetName: "DA_InteractQuest_Groundbreaking1_5",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_2/DA_InteractQuest_Groundbreaking1_5",
            Identifier: "Online.Quest.Interact.Groundbreaking1_5",
            AssetId: 602829164,
            Name: "Paving the Way 1",
            LimitInteractionToQuestHavers: true),
        new(
            AssetName: "DA_InteractQuest_Groundbreaking1_4",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_2/DA_InteractQuest_Groundbreaking1_4",
            Identifier: "Online.Quest.Interact.Groundbreaking1_4",
            AssetId: -1105672745,
            Name: "Paving the Way 1",
            LimitInteractionToQuestHavers: true),
        new(
            AssetName: "DA_InteractQuest_Groundbreaking1_3",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_2/DA_InteractQuest_Groundbreaking1_3",
            Identifier: "Online.Quest.Interact.Groundbreaking1_3",
            AssetId: -1310986995,
            Name: "Paving the Way 1",
            LimitInteractionToQuestHavers: true),
        new(
            AssetName: "DA_InteractQuest_Groundbreaking1_2",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_2/DA_InteractQuest_Groundbreaking1_2",
            Identifier: "Online.Quest.Interact.Groundbreaking1_2",
            AssetId: 1474997458,
            Name: "Paving the Way 1",
            LimitInteractionToQuestHavers: true),
        new(
            AssetName: "DA_InteractQuest_Groundbreaking1_1",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_2/DA_InteractQuest_Groundbreaking1_1",
            Identifier: "Online.Quest.Interact.Groundbreaking1_1",
            AssetId: -1360558433,
            Name: "Paving the Way 1",
            LimitInteractionToQuestHavers: true),
        new(
            AssetName: "DA_InteractQuest_Groundbreaking1_0",
            PackagePath: "/Game/Pioneer/Online/Quests/Release1_2/DA_InteractQuest_Groundbreaking1_0",
            Identifier: "Online.Quest.Interact.Groundbreaking1_0",
            AssetId: 1296726786,
            Name: "Paving the Way 1",
            LimitInteractionToQuestHavers: true),
        new(
            AssetName: "DA_ProjectQuest_BirdCage",
            PackagePath: "/Game/Pioneer/Online/Quests/ProjectQuests/DA_ProjectQuest_BirdCage",
            Identifier: "Online.Quest.Projects.BirdCage",
            AssetId: -1405856153,
            Name: "Bird Cage Step",
            LimitInteractionToQuestHavers: true),
        new(
            AssetName: "DA_ProjectQuest_AntennaUpgrade",
            PackagePath: "/Game/Pioneer/Online/Quests/ProjectQuests/DA_ProjectQuest_AntennaUpgrade",
            Identifier: "Online.Quest.Projects.AntennaUpgrade",
            AssetId: -440910864,
            Name: "Upgrade Antenna",
            LimitInteractionToQuestHavers: true),
        new(
            AssetName: "DA_OutpostProject_Photograph_Farmhouses",
            PackagePath: "/Game/Pioneer/Online/Quests/ProjectQuests/DA_OutpostProject_Photograph_Farmhouses",
            Identifier: "Online",
            AssetId: -953810689,
            Name: null,
            LimitInteractionToQuestHavers: null),
        new(
            AssetName: "DA_QuestInteract_LockedGate_DisarmMine",
            PackagePath: "/Game/Pioneer/Online/Quests/MapConditionSpecific/DA_QuestInteract_LockedGate_DisarmMine",
            Identifier: "Online.Quest.Interact.LockedGate.DisarmMine",
            AssetId: -881891634,
            Name: "Disarm Buried Mine",
            LimitInteractionToQuestHavers: null),
        new(
            AssetName: "DA_QuestInteract_LockedGate_DeliverSecurityCode",
            PackagePath: "/Game/Pioneer/Online/Quests/MapConditionSpecific/DA_QuestInteract_LockedGate_DeliverSecurityCode",
            Identifier: "Online.Quest.Interact.LockedGate.DeliverSecurityCode",
            AssetId: 1513263628,
            Name: "Security Code",
            LimitInteractionToQuestHavers: null),
        new(
            AssetName: "DA_QuestInteract_BirdCity_SearchBirdNests",
            PackagePath: "/Game/Pioneer/Online/Quests/MapConditionSpecific/DA_QuestInteract_BirdCity_SearchBirdNests",
            Identifier: "Online.Quest.Interact.BirdCity.SearchBirdNests",
            AssetId: 1286026845,
            Name: "Search Bird Nests",
            LimitInteractionToQuestHavers: null),
        new(
            AssetName: "DA_QuestArea_LockedGate_TunnelInterior",
            PackagePath: "/Game/Pioneer/Online/Quests/MapConditionSpecific/DA_QuestArea_LockedGate_TunnelInterior",
            Identifier: "Online.Quest.Area.BlueGate.TunnelInterior",
            AssetId: -1503502736,
            Name: null,
            LimitInteractionToQuestHavers: null),
        new(
            AssetName: "DA_InteractQuest_ToxicSwamp_Delivery",
            PackagePath: "/Game/Pioneer/Online/Quests/MapConditionSpecific/DA_InteractQuest_ToxicSwamp_Delivery",
            Identifier: "Online.Quest.Interact.ToxicSwamp.Delivery",
            AssetId: -1818333990,
            Name: "Toxic Swamp Delivery",
            LimitInteractionToQuestHavers: null),
        new(
            AssetName: "DA_InteractQuest_ToxicSwamp_ActivatePurifier",
            PackagePath: "/Game/Pioneer/Online/Quests/MapConditionSpecific/DA_InteractQuest_ToxicSwamp_ActivatePurifier",
            Identifier: "Online.Quest.Interact.ToxicSwamp.ActivatePurifier",
            AssetId: 1441666842,
            Name: "Activate Purifier",
            LimitInteractionToQuestHavers: null),
        new(
            AssetName: "DA_InteractQuest_HiddenBunker_UnlockBunker",
            PackagePath: "/Game/Pioneer/Online/Quests/MapConditionSpecific/DA_InteractQuest_HiddenBunker_UnlockBunker",
            Identifier: "Online.Quest.Interact.HiddenBunker.UnlockBunker",
            AssetId: -778201156,
            Name: "Unlock Bunker",
            LimitInteractionToQuestHavers: null),
    ];

    public static IReadOnlyDictionary<string, OnlineQuestBatchTwentyTwoDefinition> ByAssetName { get; } =
        Assets.ToDictionary(asset => asset.AssetName, StringComparer.Ordinal);
}
