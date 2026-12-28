using System.Collections.Immutable;

namespace Ares.Structs.Game.SessionModifiers;

/// <summary>
/// Verified cooked properties for an extracted <c>SessionModifier</c> data asset
/// (<c>DA_Persistence_SessionMod_*</c> or <c>DA_SessionMod_Weather_*</c>) in batch 5.
/// Absent fields and unresolved import references remain explicitly <c>null</c>.
/// </summary>
public sealed record SessionModifiersBatchFiveDefinition(
    string Name,
    string DataAssetPackage,
    string? IdentifierTag,
    int? AssetId,
    int? TargetType,
    int? ModifierTypeExportIndex,
    string? PersistenceDataAssetPath,
    string? GameplayEffectTypePath);

/// <summary>
/// Verified session modifier definitions (batch 5) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty-five assets decoded with <c>schemaStatus: complete</c>;
/// absent fields and unresolved import references remain explicitly <c>null</c>.
/// </summary>
public static class SessionModifiersBatchFiveCatalog
{
    /// <summary><c>DA_Persistence_SessionMod_Loot_RarityLegendary</c>.</summary>
    public static SessionModifiersBatchFiveDefinition LootRarityLegendary { get; } = new(
        Name: "DA_Persistence_SessionMod_Loot_RarityLegendary",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/Online/DA_Persistence_SessionMod_Loot_RarityLegendary",
        IdentifierTag: "Online.SessionMod.Loot.RarityLegendary",
        AssetId: -1068363778,
        TargetType: null,
        ModifierTypeExportIndex: null,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_Persistence_SessionMod_Loot_RarityEpic</c>.</summary>
    public static SessionModifiersBatchFiveDefinition LootRarityEpic { get; } = new(
        Name: "DA_Persistence_SessionMod_Loot_RarityEpic",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/Online/DA_Persistence_SessionMod_Loot_RarityEpic",
        IdentifierTag: "Online.SessionMod.Loot.RarityEpic",
        AssetId: -808704936,
        TargetType: null,
        ModifierTypeExportIndex: null,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_Persistence_SessionMod_Loot_RarityCommon</c>.</summary>
    public static SessionModifiersBatchFiveDefinition LootRarityCommon { get; } = new(
        Name: "DA_Persistence_SessionMod_Loot_RarityCommon",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/Online/DA_Persistence_SessionMod_Loot_RarityCommon",
        IdentifierTag: "Online.SessionMod.Loot.RarityCommon",
        AssetId: -2031249980,
        TargetType: null,
        ModifierTypeExportIndex: null,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_Persistence_SessionMod_Loot_Boost200</c>.</summary>
    public static SessionModifiersBatchFiveDefinition LootBoost200 { get; } = new(
        Name: "DA_Persistence_SessionMod_Loot_Boost200",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/Online/DA_Persistence_SessionMod_Loot_Boost200",
        IdentifierTag: "Online.SessionMod.Loot.Boost200",
        AssetId: 780990464,
        TargetType: null,
        ModifierTypeExportIndex: null,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_Persistence_SessionMod_Loot_Boost100</c>.</summary>
    public static SessionModifiersBatchFiveDefinition LootBoost100 { get; } = new(
        Name: "DA_Persistence_SessionMod_Loot_Boost100",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/Online/DA_Persistence_SessionMod_Loot_Boost100",
        IdentifierTag: "Online.SessionMod.Loot.Boost100",
        AssetId: 1566300018,
        TargetType: null,
        ModifierTypeExportIndex: null,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_Persistence_SessionMod_Loot_Boost050</c>.</summary>
    public static SessionModifiersBatchFiveDefinition LootBoost050 { get; } = new(
        Name: "DA_Persistence_SessionMod_Loot_Boost050",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/Online/DA_Persistence_SessionMod_Loot_Boost050",
        IdentifierTag: "Online.SessionMod.Loot.Boost050",
        AssetId: 5430581,
        TargetType: null,
        ModifierTypeExportIndex: null,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_Persistence_SessionMod_Loot_Boost020</c>.</summary>
    public static SessionModifiersBatchFiveDefinition LootBoost020 { get; } = new(
        Name: "DA_Persistence_SessionMod_Loot_Boost020",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/Online/DA_Persistence_SessionMod_Loot_Boost020",
        IdentifierTag: "Online.SessionMod.Loot.Boost020",
        AssetId: 830585599,
        TargetType: null,
        ModifierTypeExportIndex: null,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheDam_WinterSnowDam_01</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheDamWinterSnowDam01 { get; } = new(
        Name: "DA_SessionMod_Weather_TheDam_WinterSnowDam_01",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheDam_WinterSnowDam_01",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheDam_WindyStorm</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheDamWindyStorm { get; } = new(
        Name: "DA_SessionMod_Weather_TheDam_WindyStorm",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheDam_WindyStorm",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheDam_Thunderstorm</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheDamThunderstorm { get; } = new(
        Name: "DA_SessionMod_Weather_TheDam_Thunderstorm",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheDam_Thunderstorm",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheDam_Rainstorm</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheDamRainstorm { get; } = new(
        Name: "DA_SessionMod_Weather_TheDam_Rainstorm",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheDam_Rainstorm",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheDam_PinkSunrise</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheDamPinkSunrise { get; } = new(
        Name: "DA_SessionMod_Weather_TheDam_PinkSunrise",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheDam_PinkSunrise",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheDam_Night</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheDamNight { get; } = new(
        Name: "DA_SessionMod_Weather_TheDam_Night",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheDam_Night",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheDam_HazyDay</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheDamHazyDay { get; } = new(
        Name: "DA_SessionMod_Weather_TheDam_HazyDay",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheDam_HazyDay",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheDam_GreyMorning</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheDamGreyMorning { get; } = new(
        Name: "DA_SessionMod_Weather_TheDam_GreyMorning",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheDam_GreyMorning",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheDam_Frigate_Overcast</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheDamFrigateOvercast { get; } = new(
        Name: "DA_SessionMod_Weather_TheDam_Frigate_Overcast",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheDam_Frigate_Overcast",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheDam_ForestFire</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheDamForestFire { get; } = new(
        Name: "DA_SessionMod_Weather_TheDam_ForestFire",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheDam_ForestFire",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheDam_Foggy</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheDamFoggy { get; } = new(
        Name: "DA_SessionMod_Weather_TheDam_Foggy",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheDam_Foggy",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheBlueGate_WindyStorm</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheBlueGateWindyStorm { get; } = new(
        Name: "DA_SessionMod_Weather_TheBlueGate_WindyStorm",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheBlueGate_WindyStorm",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheBlueGate_Thunderstorm</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheBlueGateThunderstorm { get; } = new(
        Name: "DA_SessionMod_Weather_TheBlueGate_Thunderstorm",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheBlueGate_Thunderstorm",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheBlueGate_Snowy</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheBlueGateSnowy { get; } = new(
        Name: "DA_SessionMod_Weather_TheBlueGate_Snowy",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheBlueGate_Snowy",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheBlueGate_Night</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheBlueGateNight { get; } = new(
        Name: "DA_SessionMod_Weather_TheBlueGate_Night",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheBlueGate_Night",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheBlueGate_HeavyRain</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheBlueGateHeavyRain { get; } = new(
        Name: "DA_SessionMod_Weather_TheBlueGate_HeavyRain",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheBlueGate_HeavyRain",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheBlueGate_FrostyMorning</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheBlueGateFrostyMorning { get; } = new(
        Name: "DA_SessionMod_Weather_TheBlueGate_FrostyMorning",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheBlueGate_FrostyMorning",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary><c>DA_SessionMod_Weather_TheBlueGate_Frigate_Overcast</c>.</summary>
    public static SessionModifiersBatchFiveDefinition WeatherTheBlueGateFrigateOvercast { get; } = new(
        Name: "DA_SessionMod_Weather_TheBlueGate_Frigate_Overcast",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_TheBlueGate_Frigate_Overcast",
        IdentifierTag: null,
        AssetId: null,
        TargetType: 3,
        ModifierTypeExportIndex: 1,
        PersistenceDataAssetPath: null,
        GameplayEffectTypePath: null);

    /// <summary>All twenty-five extracted session modifier definitions in batch 5.</summary>
    public static ImmutableArray<SessionModifiersBatchFiveDefinition> All { get; } = [
        LootRarityLegendary,
        LootRarityEpic,
        LootRarityCommon,
        LootBoost200,
        LootBoost100,
        LootBoost050,
        LootBoost020,
        WeatherTheDamWinterSnowDam01,
        WeatherTheDamWindyStorm,
        WeatherTheDamThunderstorm,
        WeatherTheDamRainstorm,
        WeatherTheDamPinkSunrise,
        WeatherTheDamNight,
        WeatherTheDamHazyDay,
        WeatherTheDamGreyMorning,
        WeatherTheDamFrigateOvercast,
        WeatherTheDamForestFire,
        WeatherTheDamFoggy,
        WeatherTheBlueGateWindyStorm,
        WeatherTheBlueGateThunderstorm,
        WeatherTheBlueGateSnowy,
        WeatherTheBlueGateNight,
        WeatherTheBlueGateHeavyRain,
        WeatherTheBlueGateFrostyMorning,
        WeatherTheBlueGateFrigateOvercast,
    ];
}
