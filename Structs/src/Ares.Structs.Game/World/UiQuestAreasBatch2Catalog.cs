using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Decoded string table reference for <c>POIName</c> or <c>POIDescription</c>.
/// Empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch2StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Verified cooked properties for an extracted <c>DA_UIMetaData_QuestArea_*</c> asset in
/// <c>/Game/Pioneer/UI/QuestAreas/</c> batch 2.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads and unresolved <c>WorldQuestDataAsset</c> import refs
/// remain explicitly <c>null</c>.
/// </summary>
public sealed record UiQuestAreasBatch2Definition(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ItemExportName,
    int ItemSerialSize,
    string? WorldQuestDataAsset,
    UiQuestAreasBatch2StringRef PoiName,
    UiQuestAreasBatch2StringRef PoiDescription);

/// <summary>
/// Extracted UI quest area definitions (batch 2: 25 packages / 50 exports from
/// <c>/Game/Pioneer/UI/QuestAreas/</c>; 239 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Undecoded outer exports, empty <c>Source</c> strings, and unresolved refs remain explicitly <c>null</c>.
/// </summary>
public static class UiQuestAreasBatch2Catalog
{
    /// <summary>All 25 decoded UI quest area metadata entries in batch 2.</summary>
    public static ImmutableArray<UiQuestAreasBatch2Definition> AllQuestAreas { get; } = ImmutableArray.Create<UiQuestAreasBatch2Definition>(
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_BreachableSpaceTravel",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_BreachableSpaceTravel",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_SPACETRAVEL", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_SPACETRAVEL", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_DiggingUpDirt",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_DiggingUpDirt",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_BLOCK_SANTAMARIA", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_BLOCK_SANTAMARIA", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_EastMainTower",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_EastMainTower",
            null,
            "UIQuestAreaMetaDataItem_3",
            120,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_BLOCK_REDTOWER", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_BLOCK_REDTOWER", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_FloodedSunCells",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_FloodedSunCells",
            null,
            "UIQuestAreaMetaDataItem_0",
            110,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_FLOODED_SOLAR_PANELS", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_FLOODED_SOLAR_PANELS", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_Galleria",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_Galleria",
            null,
            "UIQuestAreaMetaDataItem_0",
            108,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_GALLERIA", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_GALLERIA", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_GasStation",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_GasStation",
            null,
            "UIQuestAreaMetaDataItem_0",
            114,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_GAS_STATION", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_GAS_STATION", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_GrandiosoApartments",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_GrandiosoApartments",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_APARTMENTCOMPLEX", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_APARTMENTCOMPLEX", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_GrandiosoApartments_LockedRoom",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_GrandiosoApartments_LockedRoom",
            null,
            "UIQuestAreaMetaDataItem_0",
            134,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_GRANDIOSO_APARTMENTS_LOCKED_ROOM", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_GRANDIOSO_APARTMENTS_LOCKED_ROOM", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_Hospital",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_Hospital",
            null,
            "UIQuestAreaMetaDataItem_0",
            108,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_HOSPITAL", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_HOSPITAL", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_Hospital_LockedRoom",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_Hospital_LockedRoom",
            null,
            "UIQuestAreaMetaDataItem_0",
            110,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_HOSPITAL_LOCKED_ROOM", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_HOSPITAL_LOCKED_ROOM", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_Library",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_Library",
            null,
            "UIQuestAreaMetaDataItem_0",
            106,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_LIBRARY", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_LIBRARY", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_MainStreetDepot",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_MainStreetDepot",
            null,
            "UIQuestAreaMetaDataItem_0",
            124,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_BLOCK_MAINSTREET", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_BLOCK_MAINSTREET", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_MainStreet_LockedRoom",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_MainStreet_LockedRoom",
            null,
            "UIQuestAreaMetaDataItem_0",
            116,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_MAIN_STREET_LOCKED_ROOM", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_MAIN_STREET_LOCKED_ROOM", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_MarkedForDeath",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_MarkedForDeath",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_WAREHOUSES", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_WAREHOUSES", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_MarketCorrection",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_MarketCorrection",
            null,
            "UIQuestAreaMetaDataItem_0",
            116,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_TRAINSTATION", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_TRAINSTATION", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_MutinyBlock_LockedRoom",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_MutinyBlock_LockedRoom",
            null,
            "UIQuestAreaMetaDataItem_0",
            118,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_MUTINY_BLOCK_LOCKED_ROOM", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_MUTINY_BLOCK_LOCKED_ROOM", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_OldTown",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_OldTown",
            null,
            "UIQuestAreaMetaDataItem_0",
            106,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_OLDTOWN", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_OLDTOWN", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_PiazzaArbusto_Pharmacy",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_PiazzaArbusto_Pharmacy",
            null,
            "UIQuestAreaMetaDataItem_0",
            102,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ARBUSTO_FARMACIA", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_ARBUSTO_FARMACIA", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_PiazzaRoma",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_PiazzaRoma",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_PIAZZAROMA", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_PIAZZAROMA", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_PlazaRosa",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_PlazaRosa",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_BLOCK_ROSA", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_BLOCK_ROSA", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_PlazaRosa_Farmacia",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_PlazaRosa_Farmacia",
            null,
            "UIQuestAreaMetaDataItem_0",
            108,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_FARMACIA", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_FARMACIA", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_SoakingUpTheSun",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_SoakingUpTheSun",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SECLUDED_ROOF_TERRACE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SECLUDED_ROOF_TERRACE", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_SolarTampering",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_SolarTampering",
            null,
            "UIQuestAreaMetaDataItem_0",
            112,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SECLUDED_ROOF_TERRACE", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_SECLUDED_ROOF_TERRACE", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_SpaceTravel_LockedRoom",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_SpaceTravel_LockedRoom",
            null,
            "UIQuestAreaMetaDataItem_0",
            142,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIED_CITY_SPACE_TRAVEL_LOCKED_ROOM", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIED_CITY_SPACE_TRAVEL_LOCKED_ROOM", null)),
        new(
            "DA_UIMetaData_QuestArea_BuriedCity_TownHall",
            "/Game/Pioneer/UI/QuestAreas/DA_UIMetaData_QuestArea_BuriedCity_TownHall",
            null,
            "UIQuestAreaMetaDataItem_0",
            108,
            null,
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_TOWNHALL", null),
            new("/Game/Pioneer/UI/Localization/ST_Location.ST_Location", "ID_LOCATION_BURIEDCITY_TOWNHALL", null))
    );
}
