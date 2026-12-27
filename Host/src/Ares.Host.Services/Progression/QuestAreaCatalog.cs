namespace Ares.Host.Services.Progression;

/// <summary>A quest area asset from <c>docs/content-map/content.js</c> with no trader quest referencing it yet.</summary>
/// <param name="AreaId">The Unreal data asset name (<c>DA_QuestArea_*</c>).</param>
/// <param name="DisplayName">The human-readable label from the content map.</param>
/// <param name="MapGroup">The map group name from the content map.</param>
public sealed record QuestAreaEntry(string AreaId, string DisplayName, string MapGroup);

/// <summary>
/// Catalog of the 27 <c>DA_QuestArea_*</c> assets that currently have no trader quest referencing them in
/// <c>content/quests.json</c>. Identifiers match <c>docs/content-map/content.js</c> verbatim; no quest IDs or
/// rewards are invented for them.
/// </summary>
public static class QuestAreaCatalog
{
    public const string DamBattlegrounds = "Dam Battlegrounds";
    public const string BuriedCity = "Buried City";
    public const string Spaceport = "Spaceport";
    public const string BlueGate = "Blue Gate";
    public const string RivenTides = "Riven Tides";
    public const string PendolaPass = "Pendola Pass";
    public const string StellaMontis = "Stella Montis";
    public const string AnyMapOrUnresolved = "Any map or not resolved";

    /// <summary>All 27 unreferenced quest areas tracked in the content map.</summary>
    public static IReadOnlyList<QuestAreaEntry> UnreferencedAreas { get; } =
    [
        // Dam Battlegrounds (3)
        new("DA_QuestArea_POI_TheDam_OldBattleground", "POI The Dam Old Battleground", DamBattlegrounds),
        new("DA_QuestArea_POI_TheDam_RedLakes", "POI The Dam Red Lakes", DamBattlegrounds),
        new("DA_QuestArea_TheDam_Swamp", "The Dam Swamp", DamBattlegrounds),

        // Buried City (2)
        new("DA_QuestArea_BuriedCity_MarketCorrection", "Buried City Market Correction", BuriedCity),
        new("DA_QuestArea_BuriedCity_OldTown", "Buried City Old Town", BuriedCity),

        // Spaceport (4)
        new("DA_QuestArea_POI_Spaceport", "POI Spaceport", Spaceport),
        new("DA_QuestArea_POI_Spaceport_InsideWalls", "POI Spaceport Inside Walls", Spaceport),
        new("DA_QuestArea_POI_Spaceport_LaunchTowers", "POI Spaceport Launch Towers", Spaceport),
        new("DA_QuestArea_Spaceport_HiddenBunker_Sphere", "Spaceport Hidden Bunker Sphere", Spaceport),

        // Blue Gate (2)
        new("DA_QuestArea_BlueGate", "Blue Gate", BlueGate),
        new("DA_QuestArea_POI_BG_MantikorSiteEntrance", "POI BG Mantikor Site Entrance", BlueGate),

        // Riven Tides (3)
        new("DA_QuestArea_RivenTides_Beaches", "Riven Tides Beaches", RivenTides),
        new("DA_QuestArea_RivenTides_Hotel", "Riven Tides Hotel", RivenTides),
        new("DA_QuestArea_RT_POI_Wave_Breaker_Compound", "RT POI Wave Breaker Compound", RivenTides),

        // Pendola Pass (9)
        new("DA_QuestArea_FrozenTrails_IndustrialEastBank_GasStation", "Frozen Trails Industrial East Bank Gas Station", PendolaPass),
        new("DA_QuestArea_FrozenTrails_IndustrialEastBank_SubStation", "Frozen Trails Industrial East Bank Sub Station", PendolaPass),
        new("DA_QuestArea_FrozenTrails_NorthenTracks_ResearcherLodgings", "Frozen Trails Northen Tracks Researcher Lodgings", PendolaPass),
        new("DA_QuestArea_FrozenTrails_Observatory", "Frozen Trails Observatory", PendolaPass),
        new("DA_QuestArea_FrozenTrails_RadioTower", "Frozen Trails Radio Tower", PendolaPass),
        new("DA_QuestArea_FrozenTrails_Railyard", "Frozen Trails Railyard", PendolaPass),
        new("DA_QuestArea_FrozenTrails_Village_CentralStation", "Frozen Trails Village Central Station", PendolaPass),
        new("DA_QuestArea_FrozenTrails_Village_OldTown", "Frozen Trails Village Old Town", PendolaPass),
        new("DA_QuestArea_FrozenTrails_Village_Supermarket", "Frozen Trails Village Supermarket", PendolaPass),

        // Stella Montis (1)
        new("DA_QuestArea_StellaMontis_MedicalResearch", "Stella Montis Medical Research", StellaMontis),

        // Any map or not resolved (3)
        new("DA_QuestArea_Harvester", "Harvester", AnyMapOrUnresolved),
        new("DA_QuestArea_POI_PracticeRange", "POI Practice Range", AnyMapOrUnresolved),
        new("DA_QuestArea_LockedGate_TunnelInterior", "Locked Gate Tunnel Interior", AnyMapOrUnresolved),
    ];

    private static readonly Dictionary<string, QuestAreaEntry> s_byId =
        UnreferencedAreas.ToDictionary(entry => entry.AreaId, StringComparer.Ordinal);

    /// <summary>Returns true when <paramref name="areaId"/> is one of the 27 tracked unreferenced quest areas.</summary>
    public static bool IsKnown(string? areaId) => areaId is not null && s_byId.ContainsKey(areaId);

    /// <summary>Returns the entry for <paramref name="areaId"/>, or null if not in this catalog.</summary>
    public static QuestAreaEntry? Find(string? areaId) => areaId is not null && s_byId.TryGetValue(areaId, out QuestAreaEntry? entry) ? entry : null;

    /// <summary>Returns all tracked unreferenced quest areas belonging to <paramref name="mapGroup"/>.</summary>
    public static IReadOnlyList<QuestAreaEntry> ForMapGroup(string mapGroup)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mapGroup);
        return [.. UnreferencedAreas.Where(entry => string.Equals(entry.MapGroup, mapGroup, StringComparison.Ordinal))];
    }
}
