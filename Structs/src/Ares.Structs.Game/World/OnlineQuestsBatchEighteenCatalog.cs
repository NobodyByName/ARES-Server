using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_InteractionQuest_*</c> or <c>DA_QuestArea_*</c> asset
/// under <c>/Game/Pioneer/Online/Quests/</c> in batch 18.
/// </summary>
public sealed record OnlineQuestBatchEighteenDefinition(
    string AssetName,
    string DataAssetPackage,
    string? Name,
    bool? LimitInteractionToQuestHavers,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified online quest definitions (batch 18) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty-five packages (18 <c>DA_InteractionQuest_*</c> + 7 <c>DA_QuestArea_*</c>)
/// decoded with <c>schemaStatus: complete</c>; absent <c>Name</c> and <c>bLimitInteractionToQuestHavers</c> on
/// the seven <c>DA_QuestArea_*</c> assets are preserved explicitly as <see langword="null"/>.
/// </summary>
public static class OnlineQuestsBatchEighteenCatalog
{
    /// <summary><c>DA_InteractionQuest_LastEntry1_3</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition LastEntry13 { get; } = new(
        AssetName: "DA_InteractionQuest_LastEntry1_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_LastEntry1_3",
        Name: "Last Entry",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.StellaMontis.LastEntry.Interaction3",
        AssetId: 1014720552);

    /// <summary><c>DA_InteractionQuest_LastEntry1_2</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition LastEntry12 { get; } = new(
        AssetName: "DA_InteractionQuest_LastEntry1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_LastEntry1_2",
        Name: "Last Entry",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.StellaMontis.LastEntry.Interaction2",
        AssetId: 637466654);

    /// <summary><c>DA_InteractionQuest_LastEntry1_1</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition LastEntry11 { get; } = new(
        AssetName: "DA_InteractionQuest_LastEntry1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_LastEntry1_1",
        Name: "Last Entry",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.StellaMontis.LastEntry.Interaction1",
        AssetId: -1296148721);

    /// <summary><c>DA_InteractionQuest_DustOnTheWires1_5</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition DustOnTheWires15 { get; } = new(
        AssetName: "DA_InteractionQuest_DustOnTheWires1_5",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_DustOnTheWires1_5",
        Name: "Dust on the Wires",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.DustOnTheWires.Interaction5",
        AssetId: -654095142);

    /// <summary><c>DA_InteractionQuest_DustOnTheWires1_4</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition DustOnTheWires14 { get; } = new(
        AssetName: "DA_InteractionQuest_DustOnTheWires1_4",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_DustOnTheWires1_4",
        Name: "Dust on the Wires",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.DustOnTheWires.Interaction4",
        AssetId: -1708207955);

    /// <summary><c>DA_InteractionQuest_DustOnTheWires1_3</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition DustOnTheWires13 { get; } = new(
        AssetName: "DA_InteractionQuest_DustOnTheWires1_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_DustOnTheWires1_3",
        Name: "Dust on the Wires",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.DustOnTheWires.Interaction3",
        AssetId: -921289821);

    /// <summary><c>DA_InteractionQuest_DustOnTheWires1_2</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition DustOnTheWires12 { get; } = new(
        AssetName: "DA_InteractionQuest_DustOnTheWires1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_DustOnTheWires1_2",
        Name: "Dust on the Wires",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.DustOnTheWires.Interaction2",
        AssetId: -934222965);

    /// <summary><c>DA_InteractionQuest_DustOnTheWires1_1</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition DustOnTheWires11 { get; } = new(
        AssetName: "DA_InteractionQuest_DustOnTheWires1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_DustOnTheWires1_1",
        Name: "Dust on the Wires",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.DustOnTheWires.Interaction1",
        AssetId: 791790413);

    /// <summary><c>DA_InteractionQuest_DormantState1_3</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition DormantState13 { get; } = new(
        AssetName: "DA_InteractionQuest_DormantState1_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_DormantState1_3",
        Name: "Dormant State",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.StellaMontis.DormantState.Interaction3",
        AssetId: 2139149063);

    /// <summary><c>DA_InteractionQuest_DormantState1_2</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition DormantState12 { get; } = new(
        AssetName: "DA_InteractionQuest_DormantState1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_DormantState1_2",
        Name: "Dormant State",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.StellaMontis.DormantState.Interaction2",
        AssetId: -1135134797);

    /// <summary><c>DA_InteractionQuest_DormantState1_1</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition DormantState11 { get; } = new(
        AssetName: "DA_InteractionQuest_DormantState1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_DormantState1_1",
        Name: "Dormant State",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.StellaMontis.DormantState.Interaction1",
        AssetId: 1402958936);

    /// <summary><c>DA_QuestArea_StellaMontis_SecurityCheckpoint_ControlRoom</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition AreaStellaMontisSecurityCheckpointControlRoom { get; } = new(
        AssetName: "DA_QuestArea_StellaMontis_SecurityCheckpoint_ControlRoom",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_QuestArea_StellaMontis_SecurityCheckpoint_ControlRoom",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.StellaMontis.SecurityCheckpoint.ControlRoom",
        AssetId: -1802734283);

    /// <summary><c>DA_QuestArea_StellaMontis_SecurityCheckpoint</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition AreaStellaMontisSecurityCheckpoint { get; } = new(
        AssetName: "DA_QuestArea_StellaMontis_SecurityCheckpoint",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_QuestArea_StellaMontis_SecurityCheckpoint",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.StellaMontis.SecurityCheckpoint",
        AssetId: 970479386);

    /// <summary><c>DA_QuestArea_Spaceport_RocketAssembly</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition AreaSpaceportRocketAssembly { get; } = new(
        AssetName: "DA_QuestArea_Spaceport_RocketAssembly",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_QuestArea_Spaceport_RocketAssembly",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.RocketAssembly",
        AssetId: -1042596689);

    /// <summary><c>DA_QuestArea_Dam_PowerControl</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition AreaDamPowerControl { get; } = new(
        AssetName: "DA_QuestArea_Dam_PowerControl",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_QuestArea_Dam_PowerControl",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.PowerControl.MainArea",
        AssetId: 817914040);

    /// <summary><c>DA_QuestArea_BuriedCity_MainStreetDepot</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition AreaBuriedCityMainStreetDepot { get; } = new(
        AssetName: "DA_QuestArea_BuriedCity_MainStreetDepot",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_QuestArea_BuriedCity_MainStreetDepot",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.BuriedCity.OldTown.MainStreetDepot",
        AssetId: -171613639);

    /// <summary><c>DA_QuestArea_BuriedCity_BarricadedRoom</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition AreaBuriedCityBarricadedRoom { get; } = new(
        AssetName: "DA_QuestArea_BuriedCity_BarricadedRoom",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_QuestArea_BuriedCity_BarricadedRoom",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.BuriedCity.WestVillage.AptBuildingA2.BarricadedRoom",
        AssetId: -760322373);

    /// <summary><c>DA_QuestArea_BlueGate_KeepingAnEyeOut_Hideout</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition AreaBlueGateKeepingAnEyeOutHideout { get; } = new(
        AssetName: "DA_QuestArea_BlueGate_KeepingAnEyeOut_Hideout",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_QuestArea_BlueGate_KeepingAnEyeOut_Hideout",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.BlueGate.KeepingAnEyeOut.Hideout",
        AssetId: 435384424);

    /// <summary><c>DA_InteractionQuest_WorthYourSalt1_6</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition WorthYourSalt16 { get; } = new(
        AssetName: "DA_InteractionQuest_WorthYourSalt1_6",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_InteractionQuest_WorthYourSalt1_6",
        Name: "Worth Your Salt 6",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.WorthYourSalt.Interaction6",
        AssetId: -1689629167);

    /// <summary><c>DA_InteractionQuest_WorthYourSalt1_5</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition WorthYourSalt15 { get; } = new(
        AssetName: "DA_InteractionQuest_WorthYourSalt1_5",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_InteractionQuest_WorthYourSalt1_5",
        Name: "Worth Your Salt 5",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.WorthYourSalt.Interaction5",
        AssetId: -669861668);

    /// <summary><c>DA_InteractionQuest_WorthYourSalt1_4</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition WorthYourSalt14 { get; } = new(
        AssetName: "DA_InteractionQuest_WorthYourSalt1_4",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_InteractionQuest_WorthYourSalt1_4",
        Name: "Worth Your Salt 4",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.WorthYourSalt.Interaction4",
        AssetId: 57996628);

    /// <summary><c>DA_InteractionQuest_WorthYourSalt1_3</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition WorthYourSalt13 { get; } = new(
        AssetName: "DA_InteractionQuest_WorthYourSalt1_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_InteractionQuest_WorthYourSalt1_3",
        Name: "Worth Your Salt 3",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.WorthYourSalt.Interaction3",
        AssetId: 484122272);

    /// <summary><c>DA_InteractionQuest_WorthYourSalt1_2</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition WorthYourSalt12 { get; } = new(
        AssetName: "DA_InteractionQuest_WorthYourSalt1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_InteractionQuest_WorthYourSalt1_2",
        Name: "Worth Your Salt 2",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.WorthYourSalt.Interaction2",
        AssetId: 945844224);

    /// <summary><c>DA_InteractionQuest_WorthYourSalt1_1</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition WorthYourSalt11 { get; } = new(
        AssetName: "DA_InteractionQuest_WorthYourSalt1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_InteractionQuest_WorthYourSalt1_1",
        Name: "Worth Your Salt 1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.WorthYourSalt.Interaction1",
        AssetId: -1417481079);

    /// <summary><c>DA_InteractionQuest_StableHouseing1_4</c>.</summary>
    public static OnlineQuestBatchEighteenDefinition StableHouseing14 { get; } = new(
        AssetName: "DA_InteractionQuest_StableHouseing1_4",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_4/DA_InteractionQuest_StableHouseing1_4",
        Name: "Stable Housing",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.StellaMontis.StableHousing.Interaction4",
        AssetId: 1491737012);

    /// <summary>All twenty-five extracted quest definitions in batch 18.</summary>
    public static ImmutableArray<OnlineQuestBatchEighteenDefinition> All { get; } = [
        LastEntry13,
        LastEntry12,
        LastEntry11,
        DustOnTheWires15,
        DustOnTheWires14,
        DustOnTheWires13,
        DustOnTheWires12,
        DustOnTheWires11,
        DormantState13,
        DormantState12,
        DormantState11,
        AreaStellaMontisSecurityCheckpointControlRoom,
        AreaStellaMontisSecurityCheckpoint,
        AreaSpaceportRocketAssembly,
        AreaDamPowerControl,
        AreaBuriedCityMainStreetDepot,
        AreaBuriedCityBarricadedRoom,
        AreaBlueGateKeepingAnEyeOutHideout,
        WorthYourSalt16,
        WorthYourSalt15,
        WorthYourSalt14,
        WorthYourSalt13,
        WorthYourSalt12,
        WorthYourSalt11,
        StableHouseing14,
    ];
}
