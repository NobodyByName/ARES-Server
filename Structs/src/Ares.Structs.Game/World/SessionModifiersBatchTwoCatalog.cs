namespace Ares.Structs.Game.World;

/// <summary>
/// Extracted persistence session modifier data asset (<c>DA_Persistence_SessionMod_*</c>).
/// </summary>
public sealed record SessionModifierBatchTwoDefinition(
    string AssetName,
    string PackagePath,
    string Identifier,
    int AssetId);

/// <summary>
/// Catalog of 25 extracted weather session modifier definitions sourced from
/// <c>next-batch-session-modifiers-2.json</c>.
/// </summary>
public static class SessionModifiersBatchTwoCatalog
{
    public static IReadOnlyList<SessionModifierBatchTwoDefinition> Modifiers { get; } =
    [
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_BuriedCity_MistyMorning",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_BuriedCity_MistyMorning",
            Identifier: "Online.SessionMod.Weather.MistyMorning",
            AssetId: 1190602320),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_BuriedCity_Night",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_BuriedCity_Night",
            Identifier: "Online.SessionMod.Weather.Night.BuriedCity",
            AssetId: -905186728),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_BuriedCity_RedDawn",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_BuriedCity_RedDawn",
            Identifier: "Online.SessionMod.Weather.RedDawn",
            AssetId: -1618706502),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_BuriedCity_SandStorm",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_BuriedCity_SandStorm",
            Identifier: "Online.SessionMod.Weather.SandStorm",
            AssetId: 736095967),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_BuriedCity_Thunderstorm",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_BuriedCity_Thunderstorm",
            Identifier: "Online.SessionMod.Weather.Thunderstorm.BuriedCity",
            AssetId: -1702475669),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_BuriedCity_WindyStorm",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_BuriedCity_WindyStorm",
            Identifier: "Online.SessionMod.Weather.WindyStorm.BuriedCity",
            AssetId: -1039160165),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_BuriedCity_WinterSnowBC_01",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_BuriedCity_WinterSnowBC_01",
            Identifier: "Online.SessionMod.Weather.WinterSnow.BuriedCity",
            AssetId: -637477386),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_FrozenTrail_BlizzardDay",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_FrozenTrail_BlizzardDay",
            Identifier: "Online.SessionMod.Weather.BlizzardDay",
            AssetId: -1648562069),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_FrozenTrail_CloudyMorning",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_FrozenTrail_CloudyMorning",
            Identifier: "Online.SessionMod.Weather.CloudyMorning",
            AssetId: -884173830),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_FrozenTrail_DefaultDay",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_FrozenTrail_DefaultDay",
            Identifier: "Online.SessionMod.Weather.DefaultDay.FrozenTrail",
            AssetId: 1903983168),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_FrozenTrail_Frigate_Overcast",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_FrozenTrail_Frigate_Overcast",
            Identifier: "Online.SessionMod.Weather.frigate.FrozenTrail",
            AssetId: 1211463663),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_FrozenTrail_FrozenDay",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_FrozenTrail_FrozenDay",
            Identifier: "Online.SessionMod.Weather.FrozenDay",
            AssetId: -2093383983),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_FrozenTrail_Night",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_FrozenTrail_Night",
            Identifier: "Online.SessionMod.Weather.Night.FrozenTrail",
            AssetId: -247570300),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_FrozenTrail_Redirection",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_FrozenTrail_Redirection",
            Identifier: "Online.SessionMod.Weather.Redirection",
            AssetId: 231088189),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_FrozenTrail_ThunderStorm",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_FrozenTrail_ThunderStorm",
            Identifier: "Online.SessionMod.Weather.Thunderstorm.FrozenTrail",
            AssetId: -1974575162),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_MountainCompound_DefaultDay",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_MountainCompound_DefaultDay",
            Identifier: "Online.SessionMod.Weather.DefaultDay",
            AssetId: -1089013112),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_MountainCompound_EmergencyEve",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_MountainCompound_EmergencyEve",
            Identifier: "Online.SessionMod.Weather.EmergencyEve",
            AssetId: 1966902955),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_MountainCompound_NightSM",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_MountainCompound_NightSM",
            Identifier: "Online.SessionMod.Weather.NightStellaMontis",
            AssetId: 1979177371),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_MountainCompound_SnowyDay",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_MountainCompound_SnowyDay",
            Identifier: "Online.SessionMod.Weather.SnowyDay",
            AssetId: -556667272),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_Night",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_Night",
            Identifier: "Online.SessionMod.Weather.Night",
            AssetId: 2004579680),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_RivenTides_BuriedDay",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_RivenTides_BuriedDay",
            Identifier: "Online.SessionMod.Weather.BuriedDay.RivenTides",
            AssetId: 483314232),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_RivenTides_GoldenOvercast",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_RivenTides_GoldenOvercast",
            Identifier: "Online.SessionMod.Weather.GoldenOvercast.RivenTides",
            AssetId: 1197209277),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_RivenTides_MistyMorning",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_RivenTides_MistyMorning",
            Identifier: "Online.SessionMod.Weather.MistyMorning.RivenTides",
            AssetId: -1967625309),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_RivenTides_Night",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_RivenTides_Night",
            Identifier: "Online.SessionMod.Weather.Night.RivenTides",
            AssetId: 385543525),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_RivenTides_RedDawn",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_RivenTides_RedDawn",
            Identifier: "Online.SessionMod.Weather.RedDawn.RivenTides",
            AssetId: 89374978),
    ];

    public static IReadOnlyDictionary<string, SessionModifierBatchTwoDefinition> ByAssetName { get; } =
        Modifiers.ToDictionary(modifier => modifier.AssetName, StringComparer.Ordinal);
}
