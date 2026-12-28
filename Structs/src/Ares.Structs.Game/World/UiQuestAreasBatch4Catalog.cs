using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Decoded string table reference for <c>POIName</c> or <c>POIDescription</c>.
/// Empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch4StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Verified cooked properties for an extracted <c>DA_UIMetaData_QuestArea_*</c> asset in
/// <c>/Game/Pioneer/UI/QuestAreas/</c> batch 4.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads and unresolved <c>WorldQuestDataAsset</c> import refs
/// remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch4Definition(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ItemExportName,
    int ItemSerialSize,
    string? WorldQuestDataAsset,
    UiQuestAreasBatch4StringRef PoiName,
    UiQuestAreasBatch4StringRef PoiDescription);

/// <summary>
/// Extracted UI quest area definitions (batch 4: 25 packages / 50 exports from
/// <c>/Game/Pioneer/UI/QuestAreas/</c>; 189 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Undecoded outer exports, empty <c>Source</c> strings, and unresolved refs remain explicitly <c>null</c>.
/// </summary>
public static class UiQuestAreasBatch4Catalog
{
    /// <summary>All 25 decoded UI quest area metadata entries in batch 4.</summary>
    public static ImmutableArray<UiQuestAreasBatch4Definition> AllQuestAreas { get; } = ImmutableArray.Create<UiQuestAreasBatch4Definition>(
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_FallenARCLeg_01",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_FallenARCLeg_01",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_FallenARCLeg_02",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_FallenARCLeg_02",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_FallenARCLeg_03",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_FallenARCLeg_03",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_FallenARCWreckage",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_FallenARCWreckage",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_FallenCollector",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_FallenCollector",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_FallenCollector_Balcony",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_FallenCollector_Balcony",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_FALLENCOLLECTOR", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_IndustrialEastBank",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_IndustrialEastBank",
            null,
            "UIQuestAreaMetaDataItem_0",
            110,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_EASTBANK", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_EASTBANK", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_IndustrialEastBank_GasStation",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_IndustrialEastBank_GasStation",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_GASSTATION", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_GASSTATION", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_IndustrialEastBank_SubStation",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_IndustrialEastBank_SubStation",
            null,
            "UIQuestAreaMetaDataItem_0",
            116,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATIONS_FROZENTRAIL_SUBSTATION", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATIONS_FROZENTRAIL_SUBSTATION", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_LoadingPlatform",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_LoadingPlatform",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_LOADINGPLATFORM", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_LOADINGPLATFORM", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_MainPOI",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_MainPOI",
            null,
            "UIQuestAreaMetaDataItem_0",
            92,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_NorthenTracks",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_NorthenTracks",
            null,
            "UIQuestAreaMetaDataItem_0",
            122,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_NORTHERNTRACKS", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_NORTHERNTRACKS", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_NorthenTracks_ResearcherLodgings",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_NorthenTracks_ResearcherLodgings",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATIONS_FROZENTRAIL_OLDHAMLET_ALT1", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATIONS_FROZENTRAIL_OLDHAMLET_ALT1", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Observatory",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Observatory",
            null,
            "UIQuestAreaMetaDataItem_0",
            126,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_RADIOOBSERVATORY", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_RADIOOBSERVATORY", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_ObservatoryHill",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_ObservatoryHill",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_OBSERVATORYHILL", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_OBSERVATORYHILL", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_RadioTower",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_RadioTower",
            null,
            "UIQuestAreaMetaDataItem_0",
            122,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_RADIOTELESCOPE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_RADIOTELESCOPE", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Railyard",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Railyard",
            null,
            "UIQuestAreaMetaDataItem_0",
            110,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_RAILYARD", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_RAILYARD", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Railyard_Sewers",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Railyard_Sewers",
            null,
            "UIQuestAreaMetaDataItem_0",
            110,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_RAILYARD", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_RAILYARD", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_SouthernPass",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_SouthernPass",
            null,
            "UIQuestAreaMetaDataItem_0",
            118,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_SOUTHERNROAD", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_SOUTHERNROAD", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_SupermarketInterior",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_SupermarketInterior",
            null,
            "UIQuestAreaMetaDataItem_0",
            116,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_SUPERMARKET", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_SUPERMARKET", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_TrainTracks_South01",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_TrainTracks_South01",
            null,
            "UIQuestAreaMetaDataItem_0",
            122,
            null,
            new("/Game/Pioneer/UI/Localization/ST_MapSelection.ST_MapSelection", "ID_MAPSELECTION_FROZENTRAIL_TITLE_ALT1", null),
            new("/Game/Pioneer/UI/Localization/ST_MapSelection.ST_MapSelection", "ID_MAPSELECTION_FROZENTRAIL_TITLE_ALT1", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Village",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Village",
            null,
            "UIQuestAreaMetaDataItem_0",
            110,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATIONS_FROZENTRAIL_VILLAGE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATIONS_FROZENTRAIL_VILLAGE", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Village_CentralStation",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Village_CentralStation",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATIONS_FROZENTRAIL_CENTRALSTATION", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATIONS_FROZENTRAIL_CENTRALSTATION", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Village_Church",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Village_Church",
            null,
            "UIQuestAreaMetaDataItem_0",
            106,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_CHURCH", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_CHURCH", null)),
        new(
            "DA_UIMetaData_QuestArea_FrozenTrails_Village_OldTown",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_FrozenTrails_Village_OldTown",
            null,
            "UIQuestAreaMetaDataItem_0",
            109,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATIONS_FROZENTRAIL_OLDTOWN", null),
            new("/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail", "ID_LOCATION_FROZENTRAIL_OLDTOWN", null))
    );
}
