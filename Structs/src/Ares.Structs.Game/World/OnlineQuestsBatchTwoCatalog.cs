using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_*</c> quest asset under <c>/Game/Pioneer/Online/Quests/</c>
/// in batch 2. Fields absent from photo-objective and quest-area assets remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineQuestBatchTwoDefinition(
    string Name,
    string DataAssetPackage,
    string Kind,
    string? DisplayName,
    bool? LimitInteractionToQuestHavers,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified online quest definitions (batch 2) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty-five assets decoded with <c>schemaStatus: complete</c>:
/// six <c>DA_InteractionQuest_*</c>, fifteen <c>DA_QuestPhotoObjective_*</c>, and four <c>DA_QuestArea_*</c>.
/// </summary>
public static class OnlineQuestsBatchTwoCatalog
{
    /// <summary><c>DA_InteractionQuest_RocketAssembly1_2</c>.</summary>
    public static OnlineQuestBatchTwoDefinition InteractionRocketAssembly1_2 { get; } = new(
        Name: "DA_InteractionQuest_RocketAssembly1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/ReleaseFuture/DA_InteractionQuest_RocketAssembly1_2",
        Kind: "InteractionQuest",
        DisplayName: "Rocket Assembly",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.RocketAssembly.Interaction2",
        AssetId: 1711073323);

    /// <summary><c>DA_InteractionQuest_RocketAssembly1_1</c>.</summary>
    public static OnlineQuestBatchTwoDefinition InteractionRocketAssembly1_1 { get; } = new(
        Name: "DA_InteractionQuest_RocketAssembly1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/ReleaseFuture/DA_InteractionQuest_RocketAssembly1_1",
        Kind: "InteractionQuest",
        DisplayName: "Rocket Assembly",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.RocketAssembly.Interaction1",
        AssetId: -1041631774);

    /// <summary><c>DA_InteractionQuest_ReachingForTheStars1_2</c>.</summary>
    public static OnlineQuestBatchTwoDefinition InteractionReachingForTheStars1_2 { get; } = new(
        Name: "DA_InteractionQuest_ReachingForTheStars1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/ReleaseFuture/DA_InteractionQuest_ReachingForTheStars1_2",
        Kind: "InteractionQuest",
        DisplayName: "Reaching for the Stars",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.ReachingForTheStars.Interaction1_2",
        AssetId: -1803849413);

    /// <summary><c>DA_InteractionQuest_ReachingForTheStars1_1</c>.</summary>
    public static OnlineQuestBatchTwoDefinition InteractionReachingForTheStars1_1 { get; } = new(
        Name: "DA_InteractionQuest_ReachingForTheStars1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/ReleaseFuture/DA_InteractionQuest_ReachingForTheStars1_1",
        Kind: "InteractionQuest",
        DisplayName: "Reaching for the Stars",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.ReachingForTheStars.Interaction1_1",
        AssetId: 1730008687);

    /// <summary><c>DA_InteractionQuest_ExploreFrozenTrails1_2</c>.</summary>
    public static OnlineQuestBatchTwoDefinition InteractionExploreFrozenTrails1_2 { get; } = new(
        Name: "DA_InteractionQuest_ExploreFrozenTrails1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/UXR/DA_InteractionQuest_ExploreFrozenTrails1_2",
        Kind: "InteractionQuest",
        DisplayName: "Explore Frozen Trails 2",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.FrozenTrail.ExploreFrozenTrails1_2",
        AssetId: -1540223545);

    /// <summary><c>DA_InteractionQuest_ExploreFrozenTrails1_1</c>.</summary>
    public static OnlineQuestBatchTwoDefinition InteractionExploreFrozenTrails1_1 { get; } = new(
        Name: "DA_InteractionQuest_ExploreFrozenTrails1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/UXR/DA_InteractionQuest_ExploreFrozenTrails1_1",
        Kind: "InteractionQuest",
        DisplayName: "Explore Frozen Trails",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.FrozenTrail.ExploreFrozenTrails1_1",
        AssetId: -92993359);

    /// <summary><c>DA_QuestPhotoObjective_WhenEverythingFalls1_7</c>.</summary>
    public static OnlineQuestBatchTwoDefinition PhotoWhenEverythingFalls1_7 { get; } = new(
        Name: "DA_QuestPhotoObjective_WhenEverythingFalls1_7",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_WhenEverythingFalls1_7",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.WhenEverythingFalls.1_7",
        AssetId: 796182739);

    /// <summary><c>DA_QuestPhotoObjective_WhenEverythingFalls1_6</c>.</summary>
    public static OnlineQuestBatchTwoDefinition PhotoWhenEverythingFalls1_6 { get; } = new(
        Name: "DA_QuestPhotoObjective_WhenEverythingFalls1_6",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_WhenEverythingFalls1_6",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.WhenEverythingFalls.1_6",
        AssetId: 1490768897);

    /// <summary><c>DA_QuestPhotoObjective_WhenEverythingFalls1_5</c>.</summary>
    public static OnlineQuestBatchTwoDefinition PhotoWhenEverythingFalls1_5 { get; } = new(
        Name: "DA_QuestPhotoObjective_WhenEverythingFalls1_5",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_WhenEverythingFalls1_5",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.WhenEverythingFalls.1_5",
        AssetId: 1975239844);

    /// <summary><c>DA_QuestPhotoObjective_WhenEverythingFalls1_4</c>.</summary>
    public static OnlineQuestBatchTwoDefinition PhotoWhenEverythingFalls1_4 { get; } = new(
        Name: "DA_QuestPhotoObjective_WhenEverythingFalls1_4",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_WhenEverythingFalls1_4",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.WhenEverythingFalls.1_4",
        AssetId: -1096365403);

    /// <summary><c>DA_QuestPhotoObjective_WhenEverythingFalls1_3</c>.</summary>
    public static OnlineQuestBatchTwoDefinition PhotoWhenEverythingFalls1_3 { get; } = new(
        Name: "DA_QuestPhotoObjective_WhenEverythingFalls1_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_WhenEverythingFalls1_3",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.WhenEverythingFalls.1_3",
        AssetId: -39385092);

    /// <summary><c>DA_QuestPhotoObjective_WhenEverythingFalls1_2</c>.</summary>
    public static OnlineQuestBatchTwoDefinition PhotoWhenEverythingFalls1_2 { get; } = new(
        Name: "DA_QuestPhotoObjective_WhenEverythingFalls1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_WhenEverythingFalls1_2",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.WhenEverythingFalls.1_2",
        AssetId: -877714020);

    /// <summary><c>DA_QuestPhotoObjective_WhenEverythingFalls1_1</c>.</summary>
    public static OnlineQuestBatchTwoDefinition PhotoWhenEverythingFalls1_1 { get; } = new(
        Name: "DA_QuestPhotoObjective_WhenEverythingFalls1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_WhenEverythingFalls1_1",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.WhenEverythingFalls.1_1",
        AssetId: -518777032);

    /// <summary><c>DA_QuestPhotoObjective_TheLeague1_3</c>.</summary>
    public static OnlineQuestBatchTwoDefinition PhotoTheLeague1_3 { get; } = new(
        Name: "DA_QuestPhotoObjective_TheLeague1_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_TheLeague1_3",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.TheLeague.1_3",
        AssetId: -1461288426);

    /// <summary><c>DA_QuestPhotoObjective_TheLeague1_2</c>.</summary>
    public static OnlineQuestBatchTwoDefinition PhotoTheLeague1_2 { get; } = new(
        Name: "DA_QuestPhotoObjective_TheLeague1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_TheLeague1_2",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.TheLeague.1_2",
        AssetId: -670941503);

    /// <summary><c>DA_QuestPhotoObjective_ReducedtoRubble1_highway</c>.</summary>
    public static OnlineQuestBatchTwoDefinition PhotoReducedToRubble1Highway { get; } = new(
        Name: "DA_QuestPhotoObjective_ReducedtoRubble1_highway",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_ReducedtoRubble1_highway",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.ReducedToRubble1_Highway",
        AssetId: -873848592);

    /// <summary><c>DA_QuestPhotoObjective_NomadsQuestline2_2</c> (tag uses singular <c>NomadQuestline2_2</c>).</summary>
    public static OnlineQuestBatchTwoDefinition PhotoNomadsQuestline2_2 { get; } = new(
        Name: "DA_QuestPhotoObjective_NomadsQuestline2_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_NomadsQuestline2_2",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.NomadQuestline2_2",
        AssetId: -623920490);

    /// <summary><c>DA_QuestPhotoObjective_NomadsQuestline2_1</c> (tag uses singular <c>NomadQuestline2_1</c>).</summary>
    public static OnlineQuestBatchTwoDefinition PhotoNomadsQuestline2_1 { get; } = new(
        Name: "DA_QuestPhotoObjective_NomadsQuestline2_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_NomadsQuestline2_1",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.NomadQuestline2_1",
        AssetId: 265921410);

    /// <summary><c>DA_QuestPhotoObjective_Groundbreaking1_3</c>.</summary>
    public static OnlineQuestBatchTwoDefinition PhotoGroundbreaking1_3 { get; } = new(
        Name: "DA_QuestPhotoObjective_Groundbreaking1_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_Groundbreaking1_3",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.Groundbreaking1_3",
        AssetId: 1196132961);

    /// <summary><c>DA_QuestPhotoObjective_BigFallenArc1_1</c>.</summary>
    public static OnlineQuestBatchTwoDefinition PhotoBigFallenArc1_1 { get; } = new(
        Name: "DA_QuestPhotoObjective_BigFallenArc1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_BigFallenArc1_1",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.BigFallenARC1_1",
        AssetId: -2138302035);

    /// <summary><c>DA_QuestPhotoObjective_BatteningDown_Cracks</c>.</summary>
    public static OnlineQuestBatchTwoDefinition PhotoBatteningDownCracks { get; } = new(
        Name: "DA_QuestPhotoObjective_BatteningDown_Cracks",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestPhotoObjective_BatteningDown_Cracks",
        Kind: "PhotoObjective",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.TakePhoto.BatteningDown_Cracks",
        AssetId: 304462558);

    /// <summary><c>DA_QuestArea_StellaMontis_HiddenBunker_Comms</c>.</summary>
    public static OnlineQuestBatchTwoDefinition AreaStellaMontisHiddenBunkerComms { get; } = new(
        Name: "DA_QuestArea_StellaMontis_HiddenBunker_Comms",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_StellaMontis_HiddenBunker_Comms",
        Kind: "QuestArea",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.StellaMontis.Comms",
        AssetId: 940408332);

    /// <summary><c>DA_QuestArea_Spaceport_TrenchTowers</c>.</summary>
    public static OnlineQuestBatchTwoDefinition AreaSpaceportTrenchTowers { get; } = new(
        Name: "DA_QuestArea_Spaceport_TrenchTowers",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_Spaceport_TrenchTowers",
        Kind: "QuestArea",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.Trench.TrenchTowerBuildings",
        AssetId: -357478490);

    /// <summary><c>DA_QuestArea_Spaceport_HiddenBunker_Sphere</c>.</summary>
    public static OnlineQuestBatchTwoDefinition AreaSpaceportHiddenBunkerSphere { get; } = new(
        Name: "DA_QuestArea_Spaceport_HiddenBunker_Sphere",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_Spaceport_HiddenBunker_Sphere",
        Kind: "QuestArea",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.Bunker.Sphere",
        AssetId: 622524548);

    /// <summary><c>DA_QuestArea_Spaceport_HiddenBunker_ServerHall</c>.</summary>
    public static OnlineQuestBatchTwoDefinition AreaSpaceportHiddenBunkerServerHall { get; } = new(
        Name: "DA_QuestArea_Spaceport_HiddenBunker_ServerHall",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_Spaceport_HiddenBunker_ServerHall",
        Kind: "QuestArea",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Spaceport.Bunker.ServerHall",
        AssetId: 2062657234);

    /// <summary>All twenty-five extracted online quest definitions in batch 2.</summary>
    public static ImmutableArray<OnlineQuestBatchTwoDefinition> All { get; } = [
        InteractionRocketAssembly1_2,
        InteractionRocketAssembly1_1,
        InteractionReachingForTheStars1_2,
        InteractionReachingForTheStars1_1,
        InteractionExploreFrozenTrails1_2,
        InteractionExploreFrozenTrails1_1,
        PhotoWhenEverythingFalls1_7,
        PhotoWhenEverythingFalls1_6,
        PhotoWhenEverythingFalls1_5,
        PhotoWhenEverythingFalls1_4,
        PhotoWhenEverythingFalls1_3,
        PhotoWhenEverythingFalls1_2,
        PhotoWhenEverythingFalls1_1,
        PhotoTheLeague1_3,
        PhotoTheLeague1_2,
        PhotoReducedToRubble1Highway,
        PhotoNomadsQuestline2_2,
        PhotoNomadsQuestline2_1,
        PhotoGroundbreaking1_3,
        PhotoBigFallenArc1_1,
        PhotoBatteningDownCracks,
        AreaStellaMontisHiddenBunkerComms,
        AreaSpaceportTrenchTowers,
        AreaSpaceportHiddenBunkerSphere,
        AreaSpaceportHiddenBunkerServerHall,
    ];
}
