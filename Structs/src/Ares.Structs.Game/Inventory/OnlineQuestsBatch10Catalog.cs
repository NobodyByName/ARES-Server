namespace Ares.Structs.Game.Inventory;

public sealed record OnlineQuestInteractionBatch10Entry(
    string PackageName,
    string AssetPath,
    string DisplayName,
    bool? LimitInteractionToQuestHavers,
    string IdentifierTag,
    int AssetId);

public static class OnlineQuestsBatch10Catalog
{
    public static OnlineQuestInteractionBatch10Entry BrokenMonumentItem13 { get; } = new(
        PackageName: "DA_InteractionQuest_BrokenMonument_Item1_3",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BrokenMonument_Item1_3",
        DisplayName: "Item 3",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Dam.BrokenMonument.Item1_3",
        AssetId: 2051954910);

    public static OnlineQuestInteractionBatch10Entry HatchRepair { get; } = new(
        PackageName: "DA_InteractionQuest_HatchRepair",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_HatchRepair",
        DisplayName: "HatchRepair1_1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.HatchRepair",
        AssetId: -1460031747);

    public static OnlineQuestInteractionBatch10Entry ProbeAndCargo { get; } = new(
        PackageName: "DA_InteractionQuest_ProbeAndCargo",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_ProbeAndCargo",
        DisplayName: "Probe and Cargo",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.ProbeAndCargo",
        AssetId: -268023036);

    public static OnlineQuestInteractionBatch10Entry SpaceportControlTower11 { get; } = new(
        PackageName: "DA_InteractionQuest_Spaceport_ControlTower1_1",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_Spaceport_ControlTower1_1",
        DisplayName: "Spaceport_ControlTower1_1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.ControlTower1_1",
        AssetId: -2089527755);

    public static OnlineQuestInteractionBatch10Entry TheDamNewTypeOfPlant11 { get; } = new(
        PackageName: "DA_InteractionQuest_TheDam_NewTypeOfPlant1_1",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_TheDam_NewTypeOfPlant1_1",
        DisplayName: "New Type Of Plant",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Dam.NewTypeOfPlant1_1",
        AssetId: 374639668);

    public static OnlineQuestInteractionBatch10Entry LootHuskWasp { get; } = new(
        PackageName: "DA_InteractQuest_LootHusk_Wasp",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootHusk_Wasp",
        DisplayName: "LootHuskWasp",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.LootHusk.Wasp",
        AssetId: 1207811304);

    public static OnlineQuestInteractionBatch10Entry LootKitchenCabinets { get; } = new(
        PackageName: "DA_InteractQuest_LootKitchenCabinets",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootKitchenCabinets",
        DisplayName: "LootKitchenCabinets",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.LootKitchenCabinets",
        AssetId: 1331754162);

    public static OnlineQuestInteractionBatch10Entry LootLockers { get; } = new(
        PackageName: "DA_InteractQuest_LootLockers",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootLockers",
        DisplayName: "LootLockers",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.LootLockers",
        AssetId: 1728451559);

    public static OnlineQuestInteractionBatch10Entry LootProbe { get; } = new(
        PackageName: "DA_InteractQuest_LootProbe",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootProbe",
        DisplayName: "LootProbe",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.LootProbe",
        AssetId: 1634435054);

    public static OnlineQuestInteractionBatch10Entry LootProbeAny { get; } = new(
        PackageName: "DA_InteractQuest_LootProbeAny",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootProbeAny",
        DisplayName: "LootProbeCrashed",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.LootProbeAny",
        AssetId: 1845378443);

    public static OnlineQuestInteractionBatch10Entry LootProbeCourierAssessor { get; } = new(
        PackageName: "DA_InteractQuest_LootProbeCourierAssessor",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootProbeCourierAssessor",
        DisplayName: "LootProbeCourierAssessor",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.LootProbeCourierAssessor",
        AssetId: -1998796556);

    public static OnlineQuestInteractionBatch10Entry LootProbeCrashed { get; } = new(
        PackageName: "DA_InteractQuest_LootProbeCrashed",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootProbeCrashed",
        DisplayName: "LootProbeCrashed",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.LootProbeCrashed",
        AssetId: -1059371054);

    public static OnlineQuestInteractionBatch10Entry LootRaider { get; } = new(
        PackageName: "DA_InteractQuest_LootRaider",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootRaider",
        DisplayName: "LootRaider",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.LootRaider",
        AssetId: -516620271);

    public static OnlineQuestInteractionBatch10Entry LootRaiderCache { get; } = new(
        PackageName: "DA_InteractQuest_LootRaiderCache",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootRaiderCache",
        DisplayName: "LootRaiderCache",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.LootRaiderCache",
        AssetId: 788354919);

    public static OnlineQuestInteractionBatch10Entry LootResupply { get; } = new(
        PackageName: "DA_InteractQuest_LootResupply",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootResupply",
        DisplayName: "LootResupply",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.LootResupply",
        AssetId: -1993289304);

    public static OnlineQuestInteractionBatch10Entry LootSnowpile { get; } = new(
        PackageName: "DA_InteractQuest_LootSnowpile",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootSnowpile",
        DisplayName: "LootSnowpile",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.LootSnowpile",
        AssetId: -102010519);

    public static OnlineQuestInteractionBatch10Entry MarkedForDeath11 { get; } = new(
        PackageName: "DA_InteractQuest_MarkedForDeath1_1",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_MarkedForDeath1_1",
        DisplayName: "Marked for Death 1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.MarkedForDeath1_1",
        AssetId: 1934885930);

    public static OnlineQuestInteractionBatch10Entry MarkedForDeath12 { get; } = new(
        PackageName: "DA_InteractQuest_MarkedForDeath1_2",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_MarkedForDeath1_2",
        DisplayName: "Marked for Death 2",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.MarkedForDeath1_2",
        AssetId: -569073719);

    public static OnlineQuestInteractionBatch10Entry MarketCorrection11 { get; } = new(
        PackageName: "DA_InteractQuest_MarketCorrection1_1",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_MarketCorrection1_1",
        DisplayName: "Market Correction 1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.MarketCorrection1_1",
        AssetId: 285393400);

    public static OnlineQuestInteractionBatch10Entry MarketCorrection12 { get; } = new(
        PackageName: "DA_InteractQuest_MarketCorrection1_2",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_MarketCorrection1_2",
        DisplayName: "Market Correction 2",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.MarketCorrection1_2",
        AssetId: 404700991);

    public static OnlineQuestInteractionBatch10Entry MarkOutpostBlueGate { get; } = new(
        PackageName: "DA_InteractQuest_MarkOutpost_BlueGate",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_MarkOutpost_BlueGate",
        DisplayName: "Mark Outpost Blue Gate",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.MarkOutpost",
        AssetId: 450957891);

    public static OnlineQuestInteractionBatch10Entry MarkOutpostBuriedCity { get; } = new(
        PackageName: "DA_InteractQuest_MarkOutpost_BuriedCity",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_MarkOutpost_BuriedCity",
        DisplayName: "Mark Outpost Buried City",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.MarkOutpost",
        AssetId: 527959106);

    public static OnlineQuestInteractionBatch10Entry MarkOutpostSpaceport { get; } = new(
        PackageName: "DA_InteractQuest_MarkOutpost_Spaceport",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_MarkOutpost_Spaceport",
        DisplayName: "Mark Outpost Spaceport",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Spaceport.MarkOutpost",
        AssetId: -1912236281);

    public static OnlineQuestInteractionBatch10Entry MovieNightCamera { get; } = new(
        PackageName: "DA_InteractQuest_MovieNight_Camera",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_MovieNight_Camera",
        DisplayName: "Camera",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.MovieNight.Camera",
        AssetId: 1622351537);

    public static OnlineQuestInteractionBatch10Entry MovieNightFilm { get; } = new(
        PackageName: "DA_InteractQuest_MovieNight_Film",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractQuest_MovieNight_Film",
        DisplayName: "Film Tapes",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.MovieNight.Film",
        AssetId: 155949712);

    public static IReadOnlyList<OnlineQuestInteractionBatch10Entry> All { get; } =
    [
        BrokenMonumentItem13,
        HatchRepair,
        ProbeAndCargo,
        SpaceportControlTower11,
        TheDamNewTypeOfPlant11,
        LootHuskWasp,
        LootKitchenCabinets,
        LootLockers,
        LootProbe,
        LootProbeAny,
        LootProbeCourierAssessor,
        LootProbeCrashed,
        LootRaider,
        LootRaiderCache,
        LootResupply,
        LootSnowpile,
        MarkedForDeath11,
        MarkedForDeath12,
        MarketCorrection11,
        MarketCorrection12,
        MarkOutpostBlueGate,
        MarkOutpostBuriedCity,
        MarkOutpostSpaceport,
        MovieNightCamera,
        MovieNightFilm,
    ];
}
