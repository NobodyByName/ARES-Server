using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_PingAction_*</c> entry from <c>next-batch-core-blueprints-2.json</c>.</summary>
public sealed record CoreBlueprintsBatch2PingActionDefinition(
    string Name,
    string DataAssetPath,
    int PingIntent,
    string IconAssetName,
    string IconPath,
    string TextNamespace,
    string TextKey,
    string? TextSource);

/// <summary>
/// Verified catalog of all 5 remaining cooked <c>DA_PingAction_*</c> assets (5 <c>complete</c> exports)
/// in <c>next-batch-core-blueprints-2.json</c> from <c>/Game/Pioneer/Core/Blueprints/</c>.
/// All empty <c>Text.Source</c> strings and absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class CoreBlueprintsBatch2Catalog
{
    private const string PingNs = "/Game/Pioneer/UI/Localization/ST_Ping.ST_Ping";
    private const string MapNs = "/Game/Pioneer/UI/Localization/ST_Map.ST_Map";

    /// <summary>All 5 remaining ping action definitions in final batch 2.</summary>
    public static ImmutableArray<CoreBlueprintsBatch2PingActionDefinition> PingActions { get; } =
    [
        new("DA_PingAction_RemoveOwnPing", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_RemoveOwnPing", 3, "T_UI_Ping_Player_Interaction_RemovePing", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_Player_Interaction_RemovePing.T_UI_Ping_Player_Interaction_RemovePing", PingNs, "ID_PING_REMOVE", null),
        new("DA_PingAction_SomeonesBeenHerePing", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_SomeonesBeenHerePing", 11, "T_UI_Ping_SomeonesBeenHere", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_SomeonesBeenHere.T_UI_Ping_SomeonesBeenHere", PingNs, "ID_PING_SOMEONES_BEEN_HERE", null),
        new("DA_PingAction_Warning", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_Warning", 9, "T_UI_Ping_Warning", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_Warning.T_UI_Ping_Warning", PingNs, "ID_PING_WARNING", null),
        new("DA_PingAction_WatchingPing", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_WatchingPing", 13, "T_UI_Ping_Watching", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_Watching.T_UI_Ping_Watching", PingNs, "ID_PING_WATCHING", null),
        new("DA_PingAction_Waypoint", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_Waypoint", 18, "T_UI_Icon_General-Map-Pin", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_General-Map-Pin.T_UI_Icon_General-Map-Pin", MapNs, "ID_MARKER_WAYPOINT", null),
    ];
}
