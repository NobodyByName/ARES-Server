namespace Ares.Structs.Game.Inventory;

public sealed record OnlineQuestAreaBatch29Entry(
    string PackageName,
    string AssetPath,
    string? DisplayName,
    bool? LimitInteractionToQuestHavers,
    string IdentifierTag,
    int AssetId);

public static class OnlineQuestsBatch29Catalog
{
    public static OnlineQuestAreaBatch29Entry HatchSpillway { get; } = new(
        PackageName: "DA_QuestArea_POI_TheDam_HatchSpillway",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_HatchSpillway",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.HatchSpillway",
        AssetId: 1988919606);

    public static OnlineQuestAreaBatch29Entry HydroponicDome { get; } = new(
        PackageName: "DA_QuestArea_POI_TheDam_HydroponicDome",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_HydroponicDome",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.HydroponicDome",
        AssetId: 256074077);

    public static OnlineQuestAreaBatch29Entry HydroponicDomeComplex { get; } = new(
        PackageName: "DA_QuestArea_POI_TheDam_HydroponicDomeComplex",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_HydroponicDomeComplex",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.HydroponicDomeComplex",
        AssetId: -527895382);

    public static OnlineQuestAreaBatch29Entry LoadingBay { get; } = new(
        PackageName: "DA_QuestArea_POI_TheDam_LoadingBay",
        AssetPath: "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_LoadingBay",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Area.Dam.LoadingBay",
        AssetId: -805911420);

    public static IReadOnlyList<OnlineQuestAreaBatch29Entry> QuestAreas { get; } =
    [
        HatchSpillway,
        HydroponicDome,
        HydroponicDomeComplex,
        LoadingBay,
    ];
}
