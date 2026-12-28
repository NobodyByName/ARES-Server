using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_SessionMod_*</c> entry from <c>next-batch-session-modifiers-4.json</c>.</summary>
public sealed record SessionModifierBatch4Definition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified catalog of all 25 cooked <c>DA_Persistence_SessionMod_*</c> weather assets in batch 4
/// from <c>next-batch-session-modifiers-4.json</c>. Exact tag strings and casing are preserved verbatim.
/// </summary>
public static class SessionModifiersBatch4Catalog
{
    /// <summary>All 25 extracted weather session modifier persistence definitions in batch 4.</summary>
    public static ImmutableArray<SessionModifierBatch4Definition> Definitions { get; } =
    [
        new("DA_Persistence_SessionMod_Weather_RivenTides_SandStorm", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_RivenTides_SandStorm", "Online.SessionMod.Weather.SandStorm.RivenTides", -2020484050),
        new("DA_Persistence_SessionMod_Weather_RivenTides_WinterSnow_01", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_RivenTides_WinterSnow_01", "Online.SessionMod.Weather.WinterSnow.RivenTides", 1155492495),
        new("DA_Persistence_SessionMod_Weather_Riventides_Frigate_Overcast", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_Riventides_Frigate_Overcast", "Online.SessionMod.Weather.frigate.Riventides", -1529707516),
        new("DA_Persistence_SessionMod_Weather_Spaceport_BrightDay", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_Spaceport_BrightDay", "Online.SessionMod.Weather.BrightDay", -1182516624),
        new("DA_Persistence_SessionMod_Weather_Spaceport_BrightOvercast", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_Spaceport_BrightOvercast", "Online.SessionMod.Weather.BrightOvercast", -1478307850),
        new("DA_Persistence_SessionMod_Weather_Spaceport_Frigate_Overcast", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_Spaceport_Frigate_Overcast", "Online.SessionMod.Weather.frigate.Spaceport", 785217751),
        new("DA_Persistence_SessionMod_Weather_Spaceport_Night", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_Spaceport_Night", "Online.SessionMod.Weather.Night.Spaceport", 1303381693),
        new("DA_Persistence_SessionMod_Weather_Spaceport_OrangeSunset", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_Spaceport_OrangeSunset", "Online.SessionMod.Weather.OrangeSunset", -1779296944),
        new("DA_Persistence_SessionMod_Weather_Spaceport_PinkMorning", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_Spaceport_PinkMorning", "Online.SessionMod.Weather.PinkMorning", 1186427492),
        new("DA_Persistence_SessionMod_Weather_Spaceport_Thunderstorm", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_Spaceport_Thunderstorm", "Online.SessionMod.Weather.Thunderstorm.Spaceport", 2039638434),
        new("DA_Persistence_SessionMod_Weather_Spaceport_WindyStorm", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_Spaceport_WindyStorm", "Online.SessionMod.Weather.WindyStorm", -685744961),
        new("DA_Persistence_SessionMod_Weather_Spaceport_WinterSnow_01", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_Spaceport_WinterSnow_01", "Online.SessionMod.Weather.WinterSnow", -754470392),
        new("DA_Persistence_SessionMod_Weather_TheBlueGate_BlueHour", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheBlueGate_BlueHour", "Online.SessionMod.Weather.BlueHour", 1012770703),
        new("DA_Persistence_SessionMod_Weather_TheBlueGate_ColdDay", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheBlueGate_ColdDay", "Online.SessionMod.Weather.ColdDay", 1420189259),
        new("DA_Persistence_SessionMod_Weather_TheBlueGate_Frigate_Overcast", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheBlueGate_Frigate_Overcast", "Online.SessionMod.Weather.frigate.TheBlueGate", -73506492),
        new("DA_Persistence_SessionMod_Weather_TheBlueGate_FrostyMorning", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheBlueGate_FrostyMorning", "Online.SessionMod.Weather.FrostyMorning", 458657297),
        new("DA_Persistence_SessionMod_Weather_TheBlueGate_HeavyRain", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheBlueGate_HeavyRain", "Online.SessionMod.Weather", -270782177),
        new("DA_Persistence_SessionMod_Weather_TheBlueGate_Night", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheBlueGate_Night", "Online.SessionMod.Weather.Night.TheBlueGate", 1947663213),
        new("DA_Persistence_SessionMod_Weather_TheBlueGate_Snowy", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheBlueGate_Snowy", "Online.SessionMod.Weather.Snowy", -1950183319),
        new("DA_Persistence_SessionMod_Weather_TheBlueGate_Thunderstorm", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheBlueGate_Thunderstorm", "Online.SessionMod.Weather.Thunderstorm.TheBlueGate", 215964565),
        new("DA_Persistence_SessionMod_Weather_TheBlueGate_WindyStorm", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheBlueGate_WindyStorm", "Online.SessionMod.Weather.WindyStorm.TheBlueGate", -298028176),
        new("DA_Persistence_SessionMod_Weather_TheDam_Foggy", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheDam_Foggy", "Online.SessionMod.Weather.Foggy", 422833396),
        new("DA_Persistence_SessionMod_Weather_TheDam_ForestFire", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheDam_ForestFire", "Online.SessionMod.Weather.ForestFire", 966468750),
        new("DA_Persistence_SessionMod_Weather_TheDam_Frigate_Overcast", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheDam_Frigate_Overcast", "Online.SessionMod.Weather.frigate.TheDam", 2029583093),
        new("DA_Persistence_SessionMod_Weather_TheDam_GreyMorning", "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheDam_GreyMorning", "Online.SessionMod.Weather.GreyMorning", -1500781565),
    ];
}
