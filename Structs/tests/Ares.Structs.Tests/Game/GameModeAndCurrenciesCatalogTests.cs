using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class GameModeAndCurrenciesCatalogTests
{
    [Fact]
    public void Currencies_match_extracted_asset_ids_and_identifiers()
    {
        Assert.Equal(3, GameModeAndCurrenciesCatalog.Currencies.Count);
        Assert.Equal(3, GameModeAndCurrenciesCatalog.CurrenciesByName.Count);

        ExtractedCurrencyDefinition seasonal = GameModeAndCurrenciesCatalog.CurrenciesByName["DA_Persistence_Currency_Seasonal"];
        Assert.Equal("Online.Currency.Seasonal", seasonal.Identifier);
        Assert.Equal(-1067639921, seasonal.AssetId);

        ExtractedCurrencyDefinition soft = GameModeAndCurrenciesCatalog.CurrenciesByName["DA_Persistence_Currency_Soft"];
        Assert.Equal("Online.Currency.Soft", soft.Identifier);
        Assert.Equal(-553244611, soft.AssetId);

        ExtractedCurrencyDefinition tech = GameModeAndCurrenciesCatalog.CurrenciesByName["DA_Persistence_Currency_Tech"];
        Assert.Equal("Online.Currency.Tech", tech.Identifier);
        Assert.Equal(-1531354920, tech.AssetId);
    }

    [Fact]
    public void Core_game_mode_flash_freeze_and_lighting_scenarios_match_extraction()
    {
        ExtractedGameModeDefinition salvage = GameModeAndCurrenciesCatalog.SalvageGameMode;
        Assert.Equal("GameMode.Matchmaking.Salvage", salvage.Identifier);
        Assert.Equal("Salvage", salvage.GameModeName);
        Assert.Equal(30, salvage.ServerTime);
        Assert.Equal(18, salvage.MaxPlayerCount);
        Assert.Equal(2, salvage.DevelopmentAvailability);
        Assert.Equal(["Online.Release.Base"], salvage.CookTags);

        ExtractedFlashFreezeSettingsDefinition ff = GameModeAndCurrenciesCatalog.FlashFreezeSettings;
        Assert.Equal(30, ff.CoolDuration);
        Assert.Equal(20, ff.CoveredInSnowDuration);
        Assert.Equal(0.1, ff.MinTemperatureForDamage);
        Assert.Null(ff.GameplayEffectPath);
        Assert.Null(ff.ColdBreathingEffectPath);
        Assert.Null(ff.LocalPlayerFreezingSoundPath);

        Assert.Equal("/Game/Pioneer/GameMode/DynamicEvents/DA_FlashFreezeEffect", GameModeAndCurrenciesCatalog.FlashFreezeEffectPackagePath);

        Assert.Equal(7, GameModeAndCurrenciesCatalog.LightingScenarioGroups.Count);
        Assert.Equal(46, GameModeAndCurrenciesCatalog.LightingScenarioGroups.Sum(group => group.EntryCount));
    }

    [Fact]
    public void Round_configurations_preserve_exact_names_and_nullable_fields()
    {
        Assert.Equal(23, GameModeAndCurrenciesCatalog.RoundConfigurations.Count);
        Assert.Equal(23, GameModeAndCurrenciesCatalog.RoundConfigurationsByName.Count);

        ExtractedRoundConfigurationDefinition extractor = GameModeAndCurrenciesCatalog.RoundConfigurationsByName["DA_RoundConfigiration_Extractor"];
        Assert.Equal(1.15, extractor.MaxAiSpawnBudgetMultiplier);
        Assert.Null(extractor.FallbackDefault);
        Assert.Null(extractor.DisallowLatejoinsAfter);

        ExtractedRoundConfigurationDefinition nightRaid = GameModeAndCurrenciesCatalog.RoundConfigurationsByName["DA_RoundConfigiration_NightRaid"];
        Assert.Equal("Night Raid", nightRaid.ConfigurationName);
        Assert.Null(nightRaid.MaxAiSpawnBudgetMultiplier);

        ExtractedRoundConfigurationDefinition ceasefire = GameModeAndCurrenciesCatalog.RoundConfigurationsByName["DA_RoundConfiguration_Ceasefire"];
        Assert.Equal(1.2, ceasefire.MaxAiSpawnBudgetMultiplier);
        Assert.Equal(3, ceasefire.AiDifficultyLevel);

        ExtractedRoundConfigurationDefinition frigate = GameModeAndCurrenciesCatalog.RoundConfigurationsByName["DA_RoundConfiguration_Frigate"];
        Assert.True(frigate.FallbackDefault);
        Assert.Equal(360, frigate.DisallowLatejoinsAfter);
        Assert.True(frigate.FilterPlayerStarts);

        Assert.Equal("Harvest Season ", GameModeAndCurrenciesCatalog.RoundConfigurationsByName["DA_RoundConfiguration_HarvestSeason"].ConfigurationName);
        Assert.Equal("Wind Storm", GameModeAndCurrenciesCatalog.RoundConfigurationsByName["DA_RoundConfiguration_Turbulence"].ConfigurationName);
        Assert.Equal("Landing Probes", GameModeAndCurrenciesCatalog.RoundConfigurationsByName["DA_RoundConfiguration_ProbeHeist"].ConfigurationName);
        Assert.Equal(600, GameModeAndCurrenciesCatalog.RoundConfigurationsByName["DA_RoundConfiguration_HiddenBunker"].DisallowLatejoinsAfter);
        Assert.Equal(600, GameModeAndCurrenciesCatalog.RoundConfigurationsByName["DA_RoundConfiguration_LockedGate"].DisallowLatejoinsAfter);
        Assert.Equal(1800, GameModeAndCurrenciesCatalog.RoundConfigurationsByName["DA_RoundConfiguration_OnboardingArray_Default"].DisallowLatejoinsAfter);
    }
}
