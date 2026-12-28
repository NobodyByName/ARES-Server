using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Decoded string table reference for <c>POIName</c> or <c>POIDescription</c>.
/// Empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch3StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Verified cooked properties for an extracted <c>DA_UIMetaData_QuestArea_*</c> asset in
/// <c>/Game/Pioneer/UI/QuestAreas/</c> batch 3.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads and unresolved <c>WorldQuestDataAsset</c> import refs
/// remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch3Definition(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ItemExportName,
    int ItemSerialSize,
    string? WorldQuestDataAsset,
    UiQuestAreasBatch3StringRef PoiName,
    UiQuestAreasBatch3StringRef PoiDescription);

/// <summary>
/// Extracted UI quest area definitions (batch 3: 25 packages / 50 exports from
/// <c>/Game/Pioneer/UI/QuestAreas/</c>; 214 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Undecoded outer exports, empty <c>Source</c> strings, and unresolved refs remain explicitly <c>null</c>.
/// </summary>
public static class UiQuestAreasBatch3Catalog
{
    /// <summary>All 25 decoded UI quest area metadata entries in batch 3.</summary>
    public static ImmutableArray<UiQuestAreasBatch3Definition> AllQuestAreas { get; } = ImmutableArray.Create<UiQuestAreasBatch3Definition>(
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_WV_AptBuildingA1",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_WV_AptBuildingA1",
            null,
            "UIQuestAreaMetaDataItem_0",
            130,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_APARTMENTBUILDINGA1", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_APARTMENTBUILDINGA1", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_WV_AptBuildingA2",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_WV_AptBuildingA2",
            null,
            "UIQuestAreaMetaDataItem_0",
            130,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_APARTMENTBUILDINGA2", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_APARTMENTBUILDINGA2", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_WV_TrattoriaPiccolo",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_WV_TrattoriaPiccolo",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_TRATTORIAPICCOLO", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_TRATTORIAPICCOLO", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_WestVillage",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_WestVillage",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_WESTVILLAGE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_WESTVILLAGE", null)),
        new(
            "DA_UIMetaData_QuestArea_Dam_BenWelderGarage",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Dam_BenWelderGarage",
            null,
            "UIQuestAreaMetaDataItem_0",
            90,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_GARAGE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_GARAGE", null)),
        new(
            "DA_UIMetaData_QuestArea_Dam_PaleApartments",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Dam_PaleApartments",
            null,
            "UIQuestAreaMetaDataItem_0",
            108,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_WHITEAPARTMENTS", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_WHITEAPARTMENTS", null)),
        new(
            "DA_UIMetaData_QuestArea_Dam_PowerControl",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Dam_PowerControl",
            null,
            "UIQuestAreaMetaDataItem_0",
            118,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_CONTROLLEDACCESSZONE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_CONTROLLEDACCESSZONE", null)),
        new(
            "DA_UIMetaData_QuestArea_Dam_RubyResidence",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Dam_RubyResidence",
            null,
            "UIQuestAreaMetaDataItem_0",
            104,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_REDAPARTMENTS", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_REDAPARTMENTS", null)),
        new(
            "DA_UIMetaData_QuestArea_EnelicaBuildings",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_EnelicaBuildings",
            null,
            "UIQuestAreaMetaDataItem_0",
            98,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ENELICABULDING", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ENELICABULDING", null)),
        new(
            "DA_UIMetaData_QuestArea_FormiciaOutpost",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FormiciaOutpost",
            null,
            "UIQuestAreaMetaDataItem_0",
            108,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_FORMICAIOUTPOST", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_DAM_FORMICAIOUTPOST", null)),
        new(
            "DA_UIMetaData_QuestArea_FrigateVolume_AnyMap",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrigateVolume_AnyMap",
            null,
            "UIQuestAreaMetaDataItem_0",
            80,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Quests.ST_Quests", "ID_QUESTS_FRIGATE", null),
            new("/Game/Pioneer/UI/Localization/ST_Quests.ST_Quests", "ID_QUESTS_FRIGATE", null)),
        new(
            "DA_UIMetaData_QuestArea_FrigateVolume_BlueGate",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrigateVolume_BlueGate",
            null,
            "UIQuestAreaMetaDataItem_0",
            80,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Quests.ST_Quests", "ID_QUESTS_FRIGATE", null),
            new("/Game/Pioneer/UI/Localization/ST_Quests.ST_Quests", "ID_QUESTS_FRIGATE", null)),
        new(
            "DA_UIMetaData_QuestArea_FrigateVolume_BuriedCity",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrigateVolume_BuriedCity",
            null,
            "UIQuestAreaMetaDataItem_0",
            90,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY", null)),
        new(
            "DA_UIMetaData_QuestArea_FrigateVolume_Dam",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrigateVolume_Dam",
            null,
            "UIQuestAreaMetaDataItem_0",
            80,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Quests.ST_Quests", "ID_QUESTS_FRIGATE", null),
            new("/Game/Pioneer/UI/Localization/ST_Quests.ST_Quests", "ID_QUESTS_FRIGATE", null)),
        new(
            "DA_UIMetaData_QuestArea_FrigateVolume_RivenTides",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrigateVolume_RivenTides",
            null,
            "UIQuestAreaMetaDataItem_0",
            80,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Quests.ST_Quests", "ID_QUESTS_FRIGATE", null),
            new("/Game/Pioneer/UI/Localization/ST_Quests.ST_Quests", "ID_QUESTS_FRIGATE", null)),
        new(
            "DA_UIMetaData_QuestArea_FrigateVolume_Spaceport",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrigateVolume_Spaceport",
            null,
            "UIQuestAreaMetaDataItem_0",
            80,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Quests.ST_Quests", "ID_QUESTS_FRIGATE", null),
            new("/Game/Pioneer/UI/Localization/ST_Quests.ST_Quests", "ID_QUESTS_FRIGATE", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrail_FrigateVolume",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrail_FrigateVolume",
            null,
            "UIQuestAreaMetaDataItem_0",
            80,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Quests.ST_Quests", "ID_QUESTS_FRIGATE", null),
            new("/Game/Pioneer/UI/Localization/ST_Quests.ST_Quests", "ID_QUESTS_FRIGATE", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_01",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_01",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_02",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_02",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_03",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_03",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_03_Top",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_03_Top",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_04",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_04",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_05",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_05",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_06",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Collector_Area_06",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_EmergencyShelter",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_EmergencyShelter",
            null,
            "UIQuestAreaMetaDataItem_0",
            128,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATIONS_FROZENTRAIL_FLASHFREEZE_ROOM", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATIONS_FROZENTRAIL_FLASHFREEZE_ROOM", null))
    );
}
