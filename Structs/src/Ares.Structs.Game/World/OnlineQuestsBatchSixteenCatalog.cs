using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_InteractionQuest_*</c> or <c>DA_QuestArea_*</c> asset
/// under <c>/Game/Pioneer/Online/Quests/</c> in batch 16.
/// </summary>
public sealed record OnlineQuestBatchSixteenDefinition(
    string AssetName,
    string DataAssetPackage,
    string? Name,
    bool? LimitInteractionToQuestHavers,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified online quest definitions (batch 16) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty-five packages (24 <c>DA_InteractionQuest_*</c> + 1 <c>DA_QuestArea_*</c>)
/// decoded with <c>schemaStatus: complete</c>; absent <c>Name</c> and <c>bLimitInteractionToQuestHavers</c> on
/// <c>DA_QuestArea_POI_FieldDepot_DustOnTheWire</c> are preserved explicitly as <see langword="null"/>.
/// </summary>
public static class OnlineQuestsBatchSixteenCatalog
{
    /// <summary><c>DA_InteractionQuest_LineInTheSand1_3</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition LineInTheSand13 { get; } = new(
        AssetName: "DA_InteractionQuest_LineInTheSand1_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_LineInTheSand1_3",
        Name: "Line in the Sand",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.LineInTheSand.Interaction3",
        AssetId: 233001095);

    /// <summary><c>DA_InteractionQuest_LineInTheSand1_2</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition LineInTheSand12 { get; } = new(
        AssetName: "DA_InteractionQuest_LineInTheSand1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_LineInTheSand1_2",
        Name: "Line in the Sand",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.LineInTheSand.Interaction2",
        AssetId: 1621627737);

    /// <summary><c>DA_InteractionQuest_LineInTheSand1_1</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition LineInTheSand11 { get; } = new(
        AssetName: "DA_InteractionQuest_LineInTheSand1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_LineInTheSand1_1",
        Name: "Line in the Sand",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.LineInTheSand.Interaction1",
        AssetId: -785241521);

    /// <summary><c>DA_InteractionQuest_BuryingIn1_2</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition BuryingIn12 { get; } = new(
        AssetName: "DA_InteractionQuest_BuryingIn1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_BuryingIn1_2",
        Name: "Burying In",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.RivenTides.BuryingIn.Interaction2",
        AssetId: 1823039945);

    /// <summary><c>DA_InteractionQuest_BuryingIn1_1</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition BuryingIn11 { get; } = new(
        AssetName: "DA_InteractionQuest_BuryingIn1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_BuryingIn1_1",
        Name: "Burying In",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.RivenTides.BuryingIn.Interaction1",
        AssetId: 988632579);

    /// <summary><c>DA_InteractionQuest_BatteningDown_SandSample</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition BatteningDownSandSample { get; } = new(
        AssetName: "DA_InteractionQuest_BatteningDown_SandSample",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_BatteningDown_SandSample",
        Name: "Battening Down",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.RivenTides.BatteningDown.Interaction3",
        AssetId: 1103241281);

    /// <summary><c>DA_InteractionQuest_BatteningDown_Pipe</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition BatteningDownPipe { get; } = new(
        AssetName: "DA_InteractionQuest_BatteningDown_Pipe",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_BatteningDown_Pipe",
        Name: "Battening Down",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.RivenTides.BatteningDown.Interaction2",
        AssetId: 114982968);

    /// <summary><c>DA_InteractionQuest_BatteningDown_Cracks</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition BatteningDownCracks { get; } = new(
        AssetName: "DA_InteractionQuest_BatteningDown_Cracks",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_BatteningDown_Cracks",
        Name: "Battening Down",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.RivenTides.BatteningDown.Interaction1",
        AssetId: 450020041);

    /// <summary><c>DA_InteractionQuest_AWrenchInTheWorks1_2</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition AWrenchInTheWorks12 { get; } = new(
        AssetName: "DA_InteractionQuest_AWrenchInTheWorks1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_AWrenchInTheWorks1_2",
        Name: "A Wrench in the Works",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.AWrenchInTheWorks.Interaction2",
        AssetId: -1739386986);

    /// <summary><c>DA_InteractionQuest_AWrenchInTheWorks1_1</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition AWrenchInTheWorks11 { get; } = new(
        AssetName: "DA_InteractionQuest_AWrenchInTheWorks1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_AWrenchInTheWorks1_1",
        Name: "A Wrench in the Works",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.AWrenchInTheWorks.Interaction1",
        AssetId: 845698124);

    /// <summary><c>DA_QuestArea_POI_FieldDepot_DustOnTheWire</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition AreaPoiFieldDepotDustOnTheWire { get; } = new(
        AssetName: "DA_QuestArea_POI_FieldDepot_DustOnTheWire",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_QuestArea_POI_FieldDepot_DustOnTheWire",
        Name: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.ColonyFieldDepot.DustOnTheWire",
        AssetId: 1389541503);

    /// <summary><c>DA_InteractionQuest_WakingTheGrid1_4</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition WakingTheGrid14 { get; } = new(
        AssetName: "DA_InteractionQuest_WakingTheGrid1_4",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_WakingTheGrid1_4",
        Name: "Waking The Grid 4",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.WalkingTheGrid.CuttingWire",
        AssetId: 1329581030);

    /// <summary><c>DA_InteractionQuest_WakingTheGrid1_3</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition WakingTheGrid13 { get; } = new(
        AssetName: "DA_InteractionQuest_WakingTheGrid1_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_WakingTheGrid1_3",
        Name: "Waking The Grid 3",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.WalkingTheGrid.SecurityCenter",
        AssetId: 128261814);

    /// <summary><c>DA_InteractionQuest_WakingTheGrid1_2</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition WakingTheGrid12 { get; } = new(
        AssetName: "DA_InteractionQuest_WakingTheGrid1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_WakingTheGrid1_2",
        Name: "Waking The Grid 2",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.WalkingTheGrid.SecurityHut",
        AssetId: -1803188987);

    /// <summary><c>DA_InteractionQuest_WakingTheGrid1_1</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition WakingTheGrid11 { get; } = new(
        AssetName: "DA_InteractionQuest_WakingTheGrid1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_WakingTheGrid1_1",
        Name: "Waking The Grid 1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.WalkingTheGrid.GuardTower",
        AssetId: -798680631);

    /// <summary><c>DA_InteractionQuest_OutstandingBalance1_2</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition OutstandingBalance12 { get; } = new(
        AssetName: "DA_InteractionQuest_OutstandingBalance1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_OutstandingBalance1_2",
        Name: "Outstanding Balance",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.OutstandingBalance.Interaction1_2",
        AssetId: -629764928);

    /// <summary><c>DA_InteractionQuest_OutstandingBalance1_1</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition OutstandingBalance11 { get; } = new(
        AssetName: "DA_InteractionQuest_OutstandingBalance1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_OutstandingBalance1_1",
        Name: "Outstanding Balance",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.OutstandingBalance.Interaction1_1",
        AssetId: -21948251);

    /// <summary><c>DA_InteractionQuest_OffTheRecord1_4</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition OffTheRecord14 { get; } = new(
        AssetName: "DA_InteractionQuest_OffTheRecord1_4",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_OffTheRecord1_4",
        Name: "Off the Record",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.StellaMontis.OffTheRecord.Interaction4",
        AssetId: 1130403976);

    /// <summary><c>DA_InteractionQuest_OffTheRecord1_3</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition OffTheRecord13 { get; } = new(
        AssetName: "DA_InteractionQuest_OffTheRecord1_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_OffTheRecord1_3",
        Name: "Off the Record",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.StellaMontis.OffTheRecord.Interaction3",
        AssetId: 389292638);

    /// <summary><c>DA_InteractionQuest_OffTheRecord1_2</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition OffTheRecord12 { get; } = new(
        AssetName: "DA_InteractionQuest_OffTheRecord1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_OffTheRecord1_2",
        Name: "Off the Record",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.StellaMontis.OffTheRecord.Interaction2",
        AssetId: 1936293286);

    /// <summary><c>DA_InteractionQuest_OffTheRecord1_1</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition OffTheRecord11 { get; } = new(
        AssetName: "DA_InteractionQuest_OffTheRecord1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_OffTheRecord1_1",
        Name: "Off the Record",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.StellaMontis.OffTheRecord.Interaction1",
        AssetId: -811422618);

    /// <summary><c>DA_InteractionQuest_NoiseTrap1_3</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition NoiseTrap13 { get; } = new(
        AssetName: "DA_InteractionQuest_NoiseTrap1_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_NoiseTrap1_3",
        Name: "Noise Trap 3",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.NoiseTrap.Objective1_3",
        AssetId: -1507062418);

    /// <summary><c>DA_InteractionQuest_NoiseTrap1_2</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition NoiseTrap12 { get; } = new(
        AssetName: "DA_InteractionQuest_NoiseTrap1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_NoiseTrap1_2",
        Name: "Noise Trap 2",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.NoiseTrap.Objective1_2",
        AssetId: -1438792357);

    /// <summary><c>DA_InteractionQuest_NoiseTrap1_1</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition NoiseTrap11 { get; } = new(
        AssetName: "DA_InteractionQuest_NoiseTrap1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_NoiseTrap1_1",
        Name: "Noise Trap 1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.NoiseTrap.Objective1_1",
        AssetId: -758541679);

    /// <summary><c>DA_InteractionQuest_LastEntry1_4</c>.</summary>
    public static OnlineQuestBatchSixteenDefinition LastEntry14 { get; } = new(
        AssetName: "DA_InteractionQuest_LastEntry1_4",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release1_5/DA_InteractionQuest_LastEntry1_4",
        Name: "Last Entry",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.StellaMontis.LastEntry.Interaction4",
        AssetId: 1590531563);

    /// <summary>All twenty-five extracted quest definitions in batch 16.</summary>
    public static ImmutableArray<OnlineQuestBatchSixteenDefinition> All { get; } = [
        LineInTheSand13,
        LineInTheSand12,
        LineInTheSand11,
        BuryingIn12,
        BuryingIn11,
        BatteningDownSandSample,
        BatteningDownPipe,
        BatteningDownCracks,
        AWrenchInTheWorks12,
        AWrenchInTheWorks11,
        AreaPoiFieldDepotDustOnTheWire,
        WakingTheGrid14,
        WakingTheGrid13,
        WakingTheGrid12,
        WakingTheGrid11,
        OutstandingBalance12,
        OutstandingBalance11,
        OffTheRecord14,
        OffTheRecord13,
        OffTheRecord12,
        OffTheRecord11,
        NoiseTrap13,
        NoiseTrap12,
        NoiseTrap11,
        LastEntry14,
    ];
}
