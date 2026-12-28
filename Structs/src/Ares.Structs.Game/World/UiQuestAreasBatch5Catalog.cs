using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Decoded string table reference for <c>POIName</c> or <c>POIDescription</c>.
/// Empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch5StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Verified cooked properties for an extracted <c>DA_UIMetaData_QuestArea_*</c> asset in
/// <c>/Game/Pioneer/UI/QuestAreas/</c> batch 5.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads, absent optional <c>POIDescription</c>,
/// and unresolved <c>WorldQuestDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch5Definition(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ItemExportName,
    int ItemSerialSize,
    string? WorldQuestDataAsset,
    UiQuestAreasBatch5StringRef PoiName,
    UiQuestAreasBatch5StringRef? PoiDescription);

/// <summary>
/// Extracted UI quest area definitions (batch 5: 25 packages / 50 exports from
/// <c>/Game/Pioneer/UI/QuestAreas/</c>; 164 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Undecoded outer exports, empty <c>Source</c> strings, absent optional fields, and unresolved refs remain explicitly <c>null</c>.
/// </summary>
public static class UiQuestAreasBatch5Catalog
{
    /// <summary>All 25 decoded UI quest area metadata entries in batch 5.</summary>
    public static ImmutableArray<UiQuestAreasBatch5Definition> AllQuestAreas { get; } = ImmutableArray.Create<UiQuestAreasBatch5Definition>(
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Village_Supermarket",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Village_Supermarket",
            null,
            "UIQuestAreaMetaDataItem_0",
            116,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_SUPERMARKET", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_SUPERMARKET", null)),
        new(
            "DA_UIMetaData_QuestArea_GondolaPrototype_BlueGate",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_GondolaPrototype_BlueGate",
            null,
            "UIQuestAreaMetaDataItem_0",
            106,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_FARMLANDS", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_FARMLANDS", null)),
        new(
            "DA_UIMetaData_QuestArea_GondolaPrototype_Dam",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_GondolaPrototype_Dam",
            null,
            "UIQuestAreaMetaDataItem_0",
            104,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ALCANTARA_REDLAKE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ALCANTARA_REDLAKE", null)),
        new(
            "DA_UIMetaData_QuestArea_GondolaPrototype_RivenTides",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_GondolaPrototype_RivenTides",
            null,
            "UIQuestAreaMetaDataItem_0",
            108,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_RivenTides.ST_Location_RivenTides", "ID_LOCATION_RIVENTIDES_RIVERBED", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_RivenTides.ST_Location_RivenTides", "ID_LOCATION_RIVENTIDES_RIVERBED", null)),
        new(
            "DA_UIMetaData_QuestArea_GondolaPrototype_Spaceport",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_GondolaPrototype_Spaceport",
            null,
            "UIQuestAreaMetaDataItem_0",
            96,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ACERRA_PLAINS", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ACERRA_PLAINS", null)),
        new(
            "DA_UIMetaData_QuestArea_Harvester",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_Harvester",
            null,
            "UIQuestAreaMetaDataItem_0",
            52,
            null,
            new("/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects", "ID_WORLDOBJECT_HARVESTER", null),
            null),
        new(
            "DA_UIMetaData_QuestArea_HighlightedLootArea",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_HighlightedLootArea",
            null,
            "UIQuestAreaMetaDataItem_0",
            130,
            null,
            new("/Game/Pioneer/UI/Localization/ST_QuestInteractions.ST_QuestInteractions", "ID_QUESTINTERACTIONS_HIGHLIGHTED_LOOT_AREA", null),
            new("/Game/Pioneer/UI/Localization/ST_QuestInteractions.ST_QuestInteractions", "ID_QUESTINTERACTIONS_HIGHLIGHTED_LOOT_AREA", null)),
        new(
            "DA_UIMetaData_QuestArea_LockedGate_TunnelInterior",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_LockedGate_TunnelInterior",
            null,
            "UIQuestAreaMetaDataItem_0",
            116,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_TRAFFIC_TUNNEL", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_TRAFFIC_TUNNEL", null)),
        new(
            "DA_UIMetaData_QuestArea_OfferRefuse_Caches",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_OfferRefuse_Caches",
            null,
            "UIQuestAreaMetaDataItem_0",
            106,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_PLATFORM", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SPACEPORT_PLATFORM", null)),
        new(
            "DA_UIMetaData_QuestArea_OfferRefuse_Fort",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_OfferRefuse_Fort",
            null,
            "UIQuestAreaMetaDataItem_0",
            104,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_FORTRESS", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_FORTRESS", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_ARCDeforestationZone",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_ARCDeforestationZone",
            null,
            "UIQuestAreaMetaDataItem_0",
            132,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_ARC_DEFORESTATION_ZONE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_ARC_DEFORESTATION_ZONE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_AbandonedHousingProject",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_AbandonedHousingProject",
            null,
            "UIQuestAreaMetaDataItem_0",
            138,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_ABANDONED_HOUSING_PROJECT", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_ABANDONED_HOUSING_PROJECT", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_BrokenEarth",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_BrokenEarth",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_BROKEN_EARTH", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_BROKEN_EARTH", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_BrokenEarth_Deforester",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_BrokenEarth_Deforester",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_BROKEN_EARTH", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_BROKEN_EARTH", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_Checkpoint",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_Checkpoint",
            null,
            "UIQuestAreaMetaDataItem_0",
            108,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_CHECKPOINT", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_CHECKPOINT", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_CommunicationTower",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_CommunicationTower",
            null,
            "UIQuestAreaMetaDataItem_0",
            126,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_COMMUNICATION_TOWER", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_COMMUNICATION_TOWER", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_GateProper",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_GateProper",
            null,
            "UIQuestAreaMetaDataItem_0",
            110,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_GATE_PROPER", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_GATE_PROPER", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_HighwayCollapse",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_HighwayCollapse",
            null,
            "UIQuestAreaMetaDataItem_0",
            120,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_HIGHWAY_COLLAPSE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_HIGHWAY_COLLAPSE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_LoadingDock",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_LoadingDock",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_LOADING_DOCK", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_LOADING_DOCK", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_LogisticsOffice",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_LogisticsOffice",
            null,
            "UIQuestAreaMetaDataItem_0",
            120,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_LOGISTICS_OFFICE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_LOGISTICS_OFFICE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_MantikorSiteEntrance",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_MantikorSiteEntrance",
            null,
            "UIQuestAreaMetaDataItem_0",
            132,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_MANTIKOR_SITE_ENTRANCE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_MANTIKOR_SITE_ENTRANCE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_ModifiedWreck",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_ModifiedWreck",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_MODDED_WRECK", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_MODDED_WRECK", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_RaidersRefuge",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_RaidersRefuge",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_RAIDERSREFUGE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_RAIDERSREFUGE", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_ResearchCenter",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_ResearchCenter",
            null,
            "UIQuestAreaMetaDataItem_0",
            132,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_HOUSING_PROJECT_RESEARCH_CENTER", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_HOUSING_PROJECT_RESEARCH_CENTER", null)),
        new(
            "DA_UIMetaData_QuestArea_POI_BG_Ridgeline",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_POI_BG_Ridgeline",
            null,
            "UIQuestAreaMetaDataItem_0",
            106,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_RIDGELINE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BLUEGATE_RIDGELINE", null))
    );
}
