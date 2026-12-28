namespace Ares.Structs.Game.World;

/// <summary>
/// Extracted persistence currency data asset (<c>DA_Persistence_Currency_*</c>).
/// </summary>
public sealed record ExtractedCurrencyDefinition(
    string AssetName,
    string PackagePath,
    string Identifier,
    int AssetId);

/// <summary>
/// Extracted lighting scenario group entry count (<c>DA_RoundConfigurationLightingScenarios*</c>).
/// </summary>
public sealed record ExtractedLightingScenarioGroupDefinition(
    string AssetName,
    string PackagePath,
    int EntryCount);

/// <summary>
/// Extracted round configuration header (<c>DA_RoundConfig*</c>).
/// All 23 assets are decoded as <c>prefix</c>; absent or unread fields remain <see langword="null"/>.
/// </summary>
public sealed record ExtractedRoundConfigurationDefinition(
    string AssetName,
    string PackagePath,
    string ConfigurationName,
    bool? FallbackDefault,
    double? MaxAiSpawnBudgetMultiplier,
    int? DisallowLatejoinsAfter,
    int? AiDifficultyLevel,
    bool? FilterPlayerStarts,
    IReadOnlyList<string>? Tags);

/// <summary>
/// Extracted game mode asset (<c>DA_GameMode_Salvage</c>).
/// </summary>
public sealed record ExtractedGameModeDefinition(
    string AssetName,
    string PackagePath,
    string Identifier,
    string GameModeName,
    int ServerTime,
    int MaxPlayerCount,
    int DevelopmentAvailability,
    IReadOnlyList<string> CookTags);

/// <summary>
/// Extracted Flash Freeze dynamic event settings (<c>DA_FlashFreezeSettings</c>).
/// Unresolved asset references remain <see langword="null"/>.
/// </summary>
public sealed record ExtractedFlashFreezeSettingsDefinition(
    string AssetName,
    string PackagePath,
    double CoolDuration,
    double CoveredInSnowDuration,
    double MinTemperatureForDamage,
    string? GameplayEffectPath,
    string? ColdBreathingEffectPath,
    string? LocalPlayerFreezingSoundPath);

/// <summary>
/// Catalog of all 36 extracted assets from <c>/Game/Pioneer/GameMode/</c> (33) and
/// <c>/Game/Pioneer/Currencies/</c> (3), sourced from <c>next-batch-gamemode-currencies.json</c>.
/// </summary>
public static class GameModeAndCurrenciesCatalog
{
    public static ExtractedGameModeDefinition SalvageGameMode { get; } = new(
        AssetName: "DA_GameMode_Salvage",
        PackagePath: "/Game/Pioneer/GameMode/DA_GameMode_Salvage",
        Identifier: "GameMode.Matchmaking.Salvage",
        GameModeName: "Salvage",
        ServerTime: 30,
        MaxPlayerCount: 18,
        DevelopmentAvailability: 2,
        CookTags: ["Online.Release.Base"]);

    public static ExtractedFlashFreezeSettingsDefinition FlashFreezeSettings { get; } = new(
        AssetName: "DA_FlashFreezeSettings",
        PackagePath: "/Game/Pioneer/GameMode/DynamicEvents/DA_FlashFreezeSettings",
        CoolDuration: 30,
        CoveredInSnowDuration: 20,
        MinTemperatureForDamage: 0.1,
        GameplayEffectPath: null,
        ColdBreathingEffectPath: null,
        LocalPlayerFreezingSoundPath: null);

    public static string FlashFreezeEffectPackagePath { get; } =
        "/Game/Pioneer/GameMode/DynamicEvents/DA_FlashFreezeEffect";

    public static IReadOnlyList<ExtractedCurrencyDefinition> Currencies { get; } =
    [
        new(
            AssetName: "DA_Persistence_Currency_Seasonal",
            PackagePath: "/Game/Pioneer/Currencies/DA_Persistence_Currency_Seasonal",
            Identifier: "Online.Currency.Seasonal",
            AssetId: -1067639921),
        new(
            AssetName: "DA_Persistence_Currency_Soft",
            PackagePath: "/Game/Pioneer/Currencies/DA_Persistence_Currency_Soft",
            Identifier: "Online.Currency.Soft",
            AssetId: -553244611),
        new(
            AssetName: "DA_Persistence_Currency_Tech",
            PackagePath: "/Game/Pioneer/Currencies/DA_Persistence_Currency_Tech",
            Identifier: "Online.Currency.Tech",
            AssetId: -1531354920),
    ];

    public static IReadOnlyList<ExtractedLightingScenarioGroupDefinition> LightingScenarioGroups { get; } =
    [
        new(
            AssetName: "DA_RoundConfigurationLightingScenariosBuriedCity",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfigurationLightingScenariosBuriedCity",
            EntryCount: 8),
        new(
            AssetName: "DA_RoundConfigurationLightingScenariosDam",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfigurationLightingScenariosDam",
            EntryCount: 12),
        new(
            AssetName: "DA_RoundConfigurationLightingScenariosFrozenTrail",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfigurationLightingScenariosFrozenTrail",
            EntryCount: 4),
        new(
            AssetName: "DA_RoundConfigurationLightingScenariosMountainCompound",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfigurationLightingScenariosMountainCompound",
            EntryCount: 1),
        new(
            AssetName: "DA_RoundConfigurationLightingScenariosRivenTides",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfigurationLightingScenariosRivenTides",
            EntryCount: 4),
        new(
            AssetName: "DA_RoundConfigurationLightingScenariosSpaceport",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfigurationLightingScenariosSpaceport",
            EntryCount: 9),
        new(
            AssetName: "DA_RoundConfigurationLightingScenariosTheBlueGate",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfigurationLightingScenariosTheBlueGate",
            EntryCount: 8),
    ];

    public static IReadOnlyList<ExtractedRoundConfigurationDefinition> RoundConfigurations { get; } =
    [
        new(
            AssetName: "DA_RoundConfigiration_Extractor",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfigiration_Extractor",
            ConfigurationName: "Extractor",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: 1.15,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: ["DialogueBucketParameter.RoundConfig.Extractor"]),
        new(
            AssetName: "DA_RoundConfigiration_NightRaid",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfigiration_NightRaid",
            ConfigurationName: "Night Raid",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: ["DialogueBucketParameter.RoundConfig.NightRaid"]),
        new(
            AssetName: "DA_RoundConfiguration_BirdCity",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_BirdCity",
            ConfigurationName: "Bird City",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: null),
        new(
            AssetName: "DA_RoundConfiguration_Blizzard",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_Blizzard",
            ConfigurationName: "Blizzard",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: ["DialogueBucketParameter.RoundConfig.Blizzard"]),
        new(
            AssetName: "DA_RoundConfiguration_BuriedTreasure",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_BuriedTreasure",
            ConfigurationName: "Buried Treasure",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: null),
        new(
            AssetName: "DA_RoundConfiguration_CacheThemAll",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_CacheThemAll",
            ConfigurationName: "Cache Them All",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: null),
        new(
            AssetName: "DA_RoundConfiguration_Ceasefire",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_Ceasefire",
            ConfigurationName: "Ceasefire",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: 1.2,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: 3,
            FilterPlayerStarts: null,
            Tags: ["DialogueBucketParameter.RoundConfig.Ceasefire"]),
        new(
            AssetName: "DA_RoundConfiguration_ColdSnap",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_ColdSnap",
            ConfigurationName: "Cold Snap",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: ["DialogueBucketParameter.RoundConfig.Frostbite"]),
        new(
            AssetName: "DA_RoundConfiguration_Default",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_Default",
            ConfigurationName: "Default",
            FallbackDefault: true,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: null),
        new(
            AssetName: "DA_RoundConfiguration_ElectromagneticStorm",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_ElectromagneticStorm",
            ConfigurationName: "Electromagnetic Storm",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: ["DialogueBucketParameter.RoundConfig.ElectroStorm"]),
        new(
            AssetName: "DA_RoundConfiguration_FTUE",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_FTUE",
            ConfigurationName: "FTUE",
            FallbackDefault: true,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: ["DialogueBucketParameter.RoundConfig.FTUE"]),
        new(
            AssetName: "DA_RoundConfiguration_Frigate",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_Frigate",
            ConfigurationName: "Frigate",
            FallbackDefault: true,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: 360,
            AiDifficultyLevel: null,
            FilterPlayerStarts: true,
            Tags: null),
        new(
            AssetName: "DA_RoundConfiguration_HarvestSeason",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_HarvestSeason",
            ConfigurationName: "Harvest Season ",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: null),
        new(
            AssetName: "DA_RoundConfiguration_Harvester",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_Harvester",
            ConfigurationName: "Harvester",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: ["DialogueBucketParameter.RoundConfig.Harvester"]),
        new(
            AssetName: "DA_RoundConfiguration_HiddenBunker",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_HiddenBunker",
            ConfigurationName: "Hidden Bunker",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: 600,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: ["DialogueBucketParameter.RoundConfig.HiddenBunker"]),
        new(
            AssetName: "DA_RoundConfiguration_HuskusPocus",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_HuskusPocus",
            ConfigurationName: "Huskus Pocus",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: null),
        new(
            AssetName: "DA_RoundConfiguration_LockedGate",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_LockedGate",
            ConfigurationName: "Locked Gate",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: 600,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: ["DialogueBucketParameter.RoundConfig.LockedGate"]),
        new(
            AssetName: "DA_RoundConfiguration_OnboardingArray_Default",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_OnboardingArray_Default",
            ConfigurationName: "Onboarding",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: 1800,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: null),
        new(
            AssetName: "DA_RoundConfiguration_ProbeHeist",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_ProbeHeist",
            ConfigurationName: "Landing Probes",
            FallbackDefault: true,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: null),
        new(
            AssetName: "DA_RoundConfiguration_Redirection",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_Redirection",
            ConfigurationName: "Redirection",
            FallbackDefault: true,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: ["DialogueBucketParameter.RoundConfig.Redirection"]),
        new(
            AssetName: "DA_RoundConfiguration_Spearmint",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_Spearmint",
            ConfigurationName: "Spearmint",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: true,
            Tags: ["DialogueBucketParameter.RoundConfig.Matriarch"]),
        new(
            AssetName: "DA_RoundConfiguration_TowerDefence",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_TowerDefence",
            ConfigurationName: "Tower Defence",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: null),
        new(
            AssetName: "DA_RoundConfiguration_Turbulence",
            PackagePath: "/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_Turbulence",
            ConfigurationName: "Wind Storm",
            FallbackDefault: null,
            MaxAiSpawnBudgetMultiplier: null,
            DisallowLatejoinsAfter: null,
            AiDifficultyLevel: null,
            FilterPlayerStarts: null,
            Tags: ["DialogueBucketParameter.RoundConfig.WindStorm"]),
    ];

    public static IReadOnlyDictionary<string, ExtractedCurrencyDefinition> CurrenciesByName { get; } =
        Currencies.ToDictionary(currency => currency.AssetName, StringComparer.Ordinal);

    public static IReadOnlyDictionary<string, ExtractedRoundConfigurationDefinition> RoundConfigurationsByName { get; } =
        RoundConfigurations.ToDictionary(config => config.AssetName, StringComparer.Ordinal);
}
