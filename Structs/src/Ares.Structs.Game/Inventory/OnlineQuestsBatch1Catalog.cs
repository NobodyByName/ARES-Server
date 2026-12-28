namespace Ares.Structs.Game.Inventory;

public sealed record OnlineQuestInteractionBatch1Entry(
    string PackageName,
    string AssetPath,
    string? DisplayName,
    bool? LimitInteractionToQuestHavers,
    string IdentifierTag,
    int AssetId);

public sealed record OnlineQuestTargetBatch1Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public static class OnlineQuestsBatch1Catalog
{
    public static OnlineQuestInteractionBatch1Entry InteractionLightCandle { get; } = new(
        PackageName: "DA_InteractionQuest_LightCandle",
        AssetPath: "/Game/Pioneer/Online/Quests/BulletinBoard/Interaction/DA_InteractionQuest_LightCandle",
        DisplayName: "Light Candle",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BulletinBoard.LightCandle",
        AssetId: 518608826);

    public static OnlineQuestInteractionBatch1Entry InteractionAnyDownedArc { get; } = new(
        PackageName: "DA_InteractionQuest_AnyDownedARC",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_AnyDownedARC",
        DisplayName: "AnyDownedARC",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.AnyDownedARC",
        AssetId: 1864392375);

    public static OnlineQuestInteractionBatch1Entry InteractionBgArcDeforestationClue { get; } = new(
        PackageName: "DA_InteractionQuest_BG_ARCDeforestation_Clue",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BG_ARCDeforestation_Clue",
        DisplayName: "ARC Deforestation",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.ARCDeforestation_Clue",
        AssetId: 1486647024);

    public static OnlineQuestInteractionBatch1Entry InteractionBgArmoredKeyCard { get; } = new(
        PackageName: "DA_InteractionQuest_BG_ArmoredKeyCard",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BG_ArmoredKeyCard",
        DisplayName: "Armored Key Card",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.ArmoredKeyCard",
        AssetId: -1332789504);

    public static OnlineQuestInteractionBatch1Entry InteractionBgArmoredTruck { get; } = new(
        PackageName: "DA_InteractionQuest_BG_ArmoredTruck",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BG_ArmoredTruck",
        DisplayName: "Armored Vehicle",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.BlueGate.ArmoredVehicle",
        AssetId: -1096866704);

    public static OnlineQuestInteractionBatch1Entry InteractionBgBrokenEarthClue { get; } = new(
        PackageName: "DA_InteractionQuest_BG_BrokenEarth_Clue",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BG_BrokenEarth_Clue",
        DisplayName: "Broken Earth",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.BrokenEarth_Clue",
        AssetId: -787308222);

    public static OnlineQuestInteractionBatch1Entry InteractionBgIntro1Item1 { get; } = new(
        PackageName: "DA_InteractionQuest_BG_Intro1_1",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BG_Intro1_1",
        DisplayName: "Interaction 1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.Intro1_1",
        AssetId: -998181577);

    public static OnlineQuestInteractionBatch1Entry InteractionBgIntro1Item2 { get; } = new(
        PackageName: "DA_InteractionQuest_BG_Intro1_2",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BG_Intro1_2",
        DisplayName: "Interaction 2",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.Intro1_2",
        AssetId: -1725787101);

    public static OnlineQuestInteractionBatch1Entry InteractionBgIntro1Item3 { get; } = new(
        PackageName: "DA_InteractionQuest_BG_Intro1_3",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BG_Intro1_3",
        DisplayName: "Interaction 3",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.Intro1_3",
        AssetId: 1121616952);

    public static OnlineQuestInteractionBatch1Entry InteractionBgIntro1Item4 { get; } = new(
        PackageName: "DA_InteractionQuest_BG_Intro1_4",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BG_Intro1_4",
        DisplayName: "Interaction 4",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.Intro1_4",
        AssetId: 2099848814);

    public static OnlineQuestInteractionBatch1Entry InteractionBgIntro2Item1 { get; } = new(
        PackageName: "DA_InteractionQuest_BG_Intro2_1",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BG_Intro2_1",
        DisplayName: null,
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.Intro2_1",
        AssetId: 1392229875);

    public static OnlineQuestInteractionBatch1Entry InteractionBgModdedWreck { get; } = new(
        PackageName: "DA_InteractionQuest_BG_ModdedWreck",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BG_ModdedWreck",
        DisplayName: "Modded Wreck",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.ModdedWreck",
        AssetId: -1642872150);

    public static OnlineQuestInteractionBatch1Entry InteractionBgPhotographHighway { get; } = new(
        PackageName: "DA_InteractionQuest_BG_PhotographHighway",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BG_PhotographHighway",
        DisplayName: "Photograph Highway",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.PhotographHighway",
        AssetId: 237748583);

    public static OnlineQuestInteractionBatch1Entry InteractionBrokenMonumentItem11 { get; } = new(
        PackageName: "DA_InteractionQuest_BrokenMonument_Item1_1",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BrokenMonument_Item1_1",
        DisplayName: "Item 1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Dam.BrokenMonument.Item1_1",
        AssetId: 1871931354);

    public static OnlineQuestInteractionBatch1Entry InteractionBrokenMonumentItem12 { get; } = new(
        PackageName: "DA_InteractionQuest_BrokenMonument_Item1_2",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_InteractionQuest_BrokenMonument_Item1_2",
        DisplayName: "Item 2",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Dam.BrokenMonument.Item1_2",
        AssetId: 1756349608);

    public static OnlineQuestTargetBatch1Entry PhotoHotelDiscoBall { get; } = new(
        PackageName: "DA_Photo_BB_DocumentLife_Hotel_DiscoBall",
        AssetPath: "/Game/Pioneer/Online/Quests/BulletinBoard/Photo/DA_Photo_BB_DocumentLife_Hotel_DiscoBall",
        IdentifierTag: "Online.Quest.TakePhoto.BulletinBoard.RivenTides.Hotel.DiscoBall",
        AssetId: 729811810);

    public static OnlineQuestTargetBatch1Entry PhotoHotelPoolTower { get; } = new(
        PackageName: "DA_Photo_BB_DocumentLife_Hotel_PoolTower",
        AssetPath: "/Game/Pioneer/Online/Quests/BulletinBoard/Photo/DA_Photo_BB_DocumentLife_Hotel_PoolTower",
        IdentifierTag: "Online.Quest.TakePhoto.BulletinBoard.RivenTides.Hotel.PoolTower",
        AssetId: 1233906694);

    public static OnlineQuestTargetBatch1Entry PhotoHotelSign { get; } = new(
        PackageName: "DA_Photo_BB_DocumentLife_Hotel_Sign",
        AssetPath: "/Game/Pioneer/Online/Quests/BulletinBoard/Photo/DA_Photo_BB_DocumentLife_Hotel_Sign",
        IdentifierTag: "Online.Quest.TakePhoto.BulletinBoard.RivenTides.Hotel.Sign",
        AssetId: -1085259556);

    public static OnlineQuestTargetBatch1Entry PhotoMaranoParkTownHall { get; } = new(
        PackageName: "DA_Photo_BB_MaranoPark_TownHall",
        AssetPath: "/Game/Pioneer/Online/Quests/BulletinBoard/Photo/DA_Photo_BB_MaranoPark_TownHall",
        IdentifierTag: "Online.Quest.TakePhoto.BulletinBoard.BuriedCity.MaranoParkTower",
        AssetId: -1395334039);

    public static OnlineQuestTargetBatch1Entry PhotoPaleAptPhotos { get; } = new(
        PackageName: "DA_Photo_BB_PaleApt_Photos",
        AssetPath: "/Game/Pioneer/Online/Quests/BulletinBoard/Photo/DA_Photo_BB_PaleApt_Photos",
        IdentifierTag: "Online.Quest.TakePhoto.BulletinBoard.Dam.PaleApt.Paintings",
        AssetId: 2144621866);

    public static OnlineQuestTargetBatch1Entry PhotoSantaMariaTower { get; } = new(
        PackageName: "DA_Photo_BB_SantaMaria_Tower",
        AssetPath: "/Game/Pioneer/Online/Quests/BulletinBoard/Photo/DA_Photo_BB_SantaMaria_Tower",
        IdentifierTag: "Online.Quest.TakePhoto.BulletinBoard.BuriedCity.SantaMariaTower",
        AssetId: -1228777411);

    public static OnlineQuestTargetBatch1Entry PhotoSpaceportBackdrop { get; } = new(
        PackageName: "DA_Photo_BB_SpaceportBackdrop",
        AssetPath: "/Game/Pioneer/Online/Quests/BulletinBoard/Photo/DA_Photo_BB_SpaceportBackdrop",
        IdentifierTag: "Online.Quest.TakePhoto.BulletinBoard.SpaceportBackdrop",
        AssetId: -1345131977);

    public static OnlineQuestTargetBatch1Entry QuestAreaDamBenWelderGarage { get; } = new(
        PackageName: "DA_QuestArea_Dam_BenWelderGarage",
        AssetPath: "/Game/Pioneer/Online/Quests/BulletinBoard/POI/DA_QuestArea_Dam_BenWelderGarage",
        IdentifierTag: "Online.Quest.Area.Dam.BensSunroof.Garage",
        AssetId: 1851319228);

    public static OnlineQuestTargetBatch1Entry QuestAreaDamPaleApartments { get; } = new(
        PackageName: "DA_QuestArea_Dam_PaleApartments",
        AssetPath: "/Game/Pioneer/Online/Quests/BulletinBoard/POI/DA_QuestArea_Dam_PaleApartments",
        IdentifierTag: "Online.Quest.Area.Dam.PaleApartments",
        AssetId: 1315176629);

    public static OnlineQuestTargetBatch1Entry QuestAreaDamRubyResidence { get; } = new(
        PackageName: "DA_QuestArea_Dam_RubyResidence",
        AssetPath: "/Game/Pioneer/Online/Quests/BulletinBoard/POI/DA_QuestArea_Dam_RubyResidence",
        IdentifierTag: "Online.Quest.Area.Dam.RubyResidence",
        AssetId: 40273705);

    public static IReadOnlyList<OnlineQuestInteractionBatch1Entry> InteractionQuests { get; } =
    [
        InteractionLightCandle,
        InteractionAnyDownedArc,
        InteractionBgArcDeforestationClue,
        InteractionBgArmoredKeyCard,
        InteractionBgArmoredTruck,
        InteractionBgBrokenEarthClue,
        InteractionBgIntro1Item1,
        InteractionBgIntro1Item2,
        InteractionBgIntro1Item3,
        InteractionBgIntro1Item4,
        InteractionBgIntro2Item1,
        InteractionBgModdedWreck,
        InteractionBgPhotographHighway,
        InteractionBrokenMonumentItem11,
        InteractionBrokenMonumentItem12,
    ];

    public static IReadOnlyList<OnlineQuestTargetBatch1Entry> PhotoQuests { get; } =
    [
        PhotoHotelDiscoBall,
        PhotoHotelPoolTower,
        PhotoHotelSign,
        PhotoMaranoParkTownHall,
        PhotoPaleAptPhotos,
        PhotoSantaMariaTower,
        PhotoSpaceportBackdrop,
    ];

    public static IReadOnlyList<OnlineQuestTargetBatch1Entry> QuestAreas { get; } =
    [
        QuestAreaDamBenWelderGarage,
        QuestAreaDamPaleApartments,
        QuestAreaDamRubyResidence,
    ];
}
