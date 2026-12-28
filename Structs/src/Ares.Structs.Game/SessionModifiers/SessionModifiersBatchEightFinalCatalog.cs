using System.Collections.Immutable;

namespace Ares.Structs.Game.SessionModifiers;

/// <summary>
/// Verified cooked properties for the final extracted <c>DA_SessionMod_Weather_*</c> assets in batch 8.
/// Unresolved import references (<c>GameplayEffectType</c>, <c>PersistenceDataAsset</c>) remain explicitly <c>null</c>.
/// </summary>
public sealed record SessionModifiersBatchEightFinalDefinition(
    string Name,
    string DataAssetPackage,
    int TargetType,
    int ModifierTypeExportIndex,
    string? PersistenceDataAssetPath,
    string? GameplayEffectTypePath);

/// <summary>
/// Verified final session modifier weather definitions (batch 8) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty packages (forty exports) decoded with <c>schemaStatus: complete</c>;
/// unresolved import references remain explicitly <c>null</c>.
/// </summary>
public static class SessionModifiersBatchEightFinalCatalog
{
    /// <summary><c>DA_SessionMod_Weather_TheBlueGate_ColdDay</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherTheBlueGateColdDay { get; } = new(
        Name: "DA_SessionMod_Weather_TheBlueGate_ColdDay",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheBlueGate_ColdDay",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheBlueGate_BlueHour</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherTheBlueGateBlueHour { get; } = new(
        Name: "DA_SessionMod_Weather_TheBlueGate_BlueHour",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheBlueGate_BlueHour",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_Spaceport_WinterSnow_01</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherSpaceportWinterSnow01 { get; } = new(
        Name: "DA_SessionMod_Weather_Spaceport_WinterSnow_01",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_Spaceport_WinterSnow_01",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_Spaceport_WindyStorm</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherSpaceportWindyStorm { get; } = new(
        Name: "DA_SessionMod_Weather_Spaceport_WindyStorm",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_Spaceport_WindyStorm",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_Spaceport_Thunderstorm</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherSpaceportThunderstorm { get; } = new(
        Name: "DA_SessionMod_Weather_Spaceport_Thunderstorm",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_Spaceport_Thunderstorm",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_Spaceport_PinkMorning</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherSpaceportPinkMorning { get; } = new(
        Name: "DA_SessionMod_Weather_Spaceport_PinkMorning",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_Spaceport_PinkMorning",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_Spaceport_OrangeSunset</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherSpaceportOrangeSunset { get; } = new(
        Name: "DA_SessionMod_Weather_Spaceport_OrangeSunset",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_Spaceport_OrangeSunset",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_Spaceport_Night</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherSpaceportNight { get; } = new(
        Name: "DA_SessionMod_Weather_Spaceport_Night",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_Spaceport_Night",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_Spaceport_Frigate_Overcast</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherSpaceportFrigateOvercast { get; } = new(
        Name: "DA_SessionMod_Weather_Spaceport_Frigate_Overcast",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_Spaceport_Frigate_Overcast",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_Spaceport_BrightOvercast</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherSpaceportBrightOvercast { get; } = new(
        Name: "DA_SessionMod_Weather_Spaceport_BrightOvercast",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_Spaceport_BrightOvercast",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_Spaceport_BrightDay</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherSpaceportBrightDay { get; } = new(
        Name: "DA_SessionMod_Weather_Spaceport_BrightDay",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_Spaceport_BrightDay",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_Riventides_Frigate_Overcast</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherRiventidesFrigateOvercast { get; } = new(
        Name: "DA_SessionMod_Weather_Riventides_Frigate_Overcast",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_Riventides_Frigate_Overcast",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_RivenTides_WinterSnow_01</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherRivenTidesWinterSnow01 { get; } = new(
        Name: "DA_SessionMod_Weather_RivenTides_WinterSnow_01",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_RivenTides_WinterSnow_01",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_RivenTides_SandStorm</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherRivenTidesSandStorm { get; } = new(
        Name: "DA_SessionMod_Weather_RivenTides_SandStorm",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_RivenTides_SandStorm",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_RivenTides_RedDawn</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherRivenTidesRedDawn { get; } = new(
        Name: "DA_SessionMod_Weather_RivenTides_RedDawn",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_RivenTides_RedDawn",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_RivenTides_Night</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherRivenTidesNight { get; } = new(
        Name: "DA_SessionMod_Weather_RivenTides_Night",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_RivenTides_Night",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_RivenTides_MistyMorning</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherRivenTidesMistyMorning { get; } = new(
        Name: "DA_SessionMod_Weather_RivenTides_MistyMorning",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_RivenTides_MistyMorning",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_RivenTides_GoldenOvercast</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherRivenTidesGoldenOvercast { get; } = new(
        Name: "DA_SessionMod_Weather_RivenTides_GoldenOvercast",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_RivenTides_GoldenOvercast",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_RivenTides_BuriedDay</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherRivenTidesBuriedDay { get; } = new(
        Name: "DA_SessionMod_Weather_RivenTides_BuriedDay",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_RivenTides_BuriedDay",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_Night</c>.</summary>
    public static SessionModifiersBatchEightFinalDefinition WeatherNight { get; } = new(
        Name: "DA_SessionMod_Weather_Night",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_Night",
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary>All twenty final extracted weather session modifier definitions in batch 8.</summary>
    public static ImmutableArray<SessionModifiersBatchEightFinalDefinition> All { get; } = [
        WeatherTheBlueGateColdDay,
        WeatherTheBlueGateBlueHour,
        WeatherSpaceportWinterSnow01,
        WeatherSpaceportWindyStorm,
        WeatherSpaceportThunderstorm,
        WeatherSpaceportPinkMorning,
        WeatherSpaceportOrangeSunset,
        WeatherSpaceportNight,
        WeatherSpaceportFrigateOvercast,
        WeatherSpaceportBrightOvercast,
        WeatherSpaceportBrightDay,
        WeatherRiventidesFrigateOvercast,
        WeatherRivenTidesWinterSnow01,
        WeatherRivenTidesSandStorm,
        WeatherRivenTidesRedDawn,
        WeatherRivenTidesNight,
        WeatherRivenTidesMistyMorning,
        WeatherRivenTidesGoldenOvercast,
        WeatherRivenTidesBuriedDay,
        WeatherNight,
    ];
}
