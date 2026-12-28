using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class SessionModifiersBatchSixCatalogTests
{
    [Fact]
    public void Persistence_weather_modifiers_match_extraction()
    {
        Assert.Equal(7, SessionModifiersBatchSixCatalog.PersistenceModifiers.Count);
        Assert.Equal(7, SessionModifiersBatchSixCatalog.PersistenceByName.Count);
        Assert.Equal(7, SessionModifiersBatchSixCatalog.PersistenceModifiers.Select(m => m.AssetId).Distinct().Count());

        SessionModifierBatchSixPersistenceDefinition pinkSunrise = SessionModifiersBatchSixCatalog.PersistenceByName["DA_Persistence_SessionMod_Weather_TheDam_PinkSunrise"];
        Assert.Equal("Online.SessionMod.Weather.PinkSunrise", pinkSunrise.Identifier);
        Assert.Equal(-11312189, pinkSunrise.AssetId);

        SessionModifierBatchSixPersistenceDefinition winterSnow = SessionModifiersBatchSixCatalog.PersistenceByName["DA_Persistence_SessionMod_Weather_TheDam_WinterSnowDam_01"];
        Assert.Equal("Online.SessionMod.Weather.WinterSnow.Dam", winterSnow.Identifier);
        Assert.Equal(789585082, winterSnow.AssetId);
    }

    [Fact]
    public void Gameplay_modifiers_preserve_values_and_nullable_fields()
    {
        Assert.Equal(18, SessionModifiersBatchSixCatalog.GameplayModifiers.Count);
        Assert.Equal(18, SessionModifiersBatchSixCatalog.GameplayByName.Count);

        foreach (SessionModifierBatchSixGameplayDefinition modifier in SessionModifiersBatchSixCatalog.GameplayModifiers)
        {
            Assert.Null(modifier.ModifierTypePath);
            Assert.Null(modifier.PersistenceDataAssetPath);
            Assert.Null(modifier.GameplayEffectTypePath);
        }

        SessionModifierBatchSixGameplayDefinition containers = SessionModifiersBatchSixCatalog.GameplayByName["DA_SessionMod_CeasefireContainers"];
        Assert.Null(containers.Magnitude);
        Assert.Equal(0.7, containers.Multiplier);
        Assert.Null(containers.RulesCount);
        Assert.Equal(3, containers.TargetType);

        SessionModifierBatchSixGameplayDefinition loot = SessionModifiersBatchSixCatalog.GameplayByName["DA_SessionMod_CeasefireLoot"];
        Assert.Null(loot.Magnitude);
        Assert.Null(loot.Multiplier);
        Assert.Equal(14, loot.RulesCount);
        Assert.Equal(3, loot.TargetType);

        Assert.Null(SessionModifiersBatchSixCatalog.GameplayByName["DA_SessionMod_BleedOutRate"].TargetType);
        Assert.Equal(5, SessionModifiersBatchSixCatalog.GameplayByName["DA_SessionMod_BleedOutRate_More"].Magnitude);
        Assert.Equal(20, SessionModifiersBatchSixCatalog.GameplayByName["DA_SessionMod_CollisionDamage"].Magnitude);
        Assert.Equal(2, SessionModifiersBatchSixCatalog.GameplayByName["DA_SessionMod_CollisionDamage"].TargetType);
        Assert.Equal(0.4000000059604645, SessionModifiersBatchSixCatalog.GameplayByName["DA_SessionMod_DamageDealt_Enemies_Less"].Magnitude);
        Assert.Equal(1.399999976158142, SessionModifiersBatchSixCatalog.GameplayByName["DA_SessionMod_DamageDealt_Player"].Magnitude);
        Assert.Equal(0.20000000298023224, SessionModifiersBatchSixCatalog.GameplayByName["DA_SessionMod_HealthRegen_Player"].Magnitude);
        Assert.Equal(10, SessionModifiersBatchSixCatalog.GameplayByName["DA_SessionMod_LootDropAmount"].Magnitude);
        Assert.Equal(3, SessionModifiersBatchSixCatalog.GameplayByName["DA_SessionMod_LootDropAmount"].TargetType);
    }
}
