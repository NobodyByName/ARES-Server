using Ares.Raid.World.Actors;

namespace Ares.Raid.Tests.World;

/// <summary>Focused unit tests for the extracted smoke and stamina-DoT gas throwable definitions.</summary>
public sealed class CloudGasGrenadeTests
{
    [Fact]
    public void Catalog_contains_only_the_three_extracted_throwables()
    {
        Assert.Equal(3, CloudGasGrenadeCatalog.All.Count);
        Assert.True(CloudGasGrenadeCatalog.TryGet("DA_Item_SmokeGrenade", out CloudGasGrenadeDefinition? smoke));
        Assert.True(CloudGasGrenadeCatalog.TryGet("DA_Item_Throwable_SmokeGrenade_Small", out CloudGasGrenadeDefinition? smokeSmall));
        Assert.True(CloudGasGrenadeCatalog.TryGet("DA_Item_Throwable_StaminaDoTGrenade", out CloudGasGrenadeDefinition? staminaDot));
        Assert.False(CloudGasGrenadeCatalog.TryGet("DA_Item_Unknown", out _));

        Assert.NotNull(smoke);
        Assert.NotNull(smokeSmall);
        Assert.NotNull(staminaDot);
    }

    [Fact]
    public void Smoke_grenade_matches_extracted_properties()
    {
        CloudGasGrenadeDefinition def = CloudGasGrenadeCatalog.SmokeGrenade;
        Assert.Equal("DA_Item_SmokeGrenade", def.TechnicalName);
        Assert.Equal("/Game/Pioneer/Items/Throwable/SmokeGrenade/DA_Item_SmokeGrenade", def.ItemDataAssetPath);
        Assert.Equal("/Game/Pioneer/Items/Throwable/SmokeGrenade/BP_WItem_SmokeGrenade_NEW", def.WorldItemActorPath);
        Assert.Equal("/Game/Pioneer/Items/Throwable/SmokeGrenade/BP_Item_SmokeGrenade", def.ItemClassPath);
        Assert.Equal("/Game/Pioneer/Items/Throwable/SmokeGrenade/BP_ItemActor_SmokeGrenade", def.ItemActorClassPath);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Explosions/Grenades/DA_SmokeGrenade", def.ExplosionEffectAssetPath);
        Assert.Equal(350, def.VisionObstructingRadius);
        Assert.Equal(20, def.MaxEffectDurationSeconds);
        Assert.False(def.AllowAttachingGoOffables);
        Assert.Equal(2160, def.MaxLaunchVelocity);
        Assert.Equal(3.5, def.ChargeTimerDurationSeconds);
        Assert.Equal(0.2, def.Weight);
        Assert.Equal(5, def.MaxStackCount);
        Assert.Equal(3, def.AudioFadeOutTimeSeconds);
        Assert.Equal("/Game/Pioneer/Effects/Systems/Items/Smoke/NS_SmokeGrenade", def.NiagaraSystemPath);
        Assert.Equal("/Game/Pioneer/Audio/Gadgets/Grenades/SmokeGrenade/SmokeGrenade_Explosion", def.AudioSoundPath);
        Assert.Null(def.GameplayEffect);
    }

    [Fact]
    public void Smoke_grenade_small_matches_extracted_properties_and_leaves_absent_fields_null()
    {
        CloudGasGrenadeDefinition def = CloudGasGrenadeCatalog.SmokeGrenadeSmall;
        Assert.Equal("DA_Item_Throwable_SmokeGrenade_Small", def.TechnicalName);
        Assert.Equal("/Game/Pioneer/Items/Throwable/SmokeGrenade_Small/BP_WItem_Throwable_SmokeGrenade_Small", def.WorldItemActorPath);
        Assert.Equal(6, def.MaxEffectDurationSeconds);
        Assert.Equal(0.15, def.Weight);
        Assert.Equal(5, def.MaxStackCount);
        Assert.Equal(4, def.AudioFadeOutTimeSeconds);
        Assert.Equal("/Game/Pioneer/Effects/Systems/Items/Smoke/NS_SmokeGrenade_Small", def.NiagaraSystemPath);
        Assert.Equal("/Game/Pioneer/Audio/Gadgets/Grenades/SmokeGrenade/SmokeGrenade_Small_Explosion", def.AudioSoundPath);

        Assert.Null(def.VisionObstructingRadius);
        Assert.Null(def.AllowAttachingGoOffables);
        Assert.Null(def.MaxLaunchVelocity);
        Assert.Null(def.ChargeTimerDurationSeconds);
        Assert.Null(def.GameplayEffect);
    }

    [Fact]
    public void Stamina_dot_grenade_matches_extracted_properties_and_effect_spec()
    {
        (
            string technicalName,
            _,
            string worldItemActorPath,
            _,
            _,
            double weight,
            int maxStackCount,
            _,
            string niagaraSystemPath,
            string audioSoundPath,
            double audioFadeOutTimeSeconds,
            double? visionObstructingRadius,
            double? maxEffectDurationSeconds,
            bool? allowAttachingGoOffables,
            double? maxLaunchVelocity,
            double? chargeTimerDurationSeconds,
            CloudGasGameplayEffectSpec? gameplayEffect) = CloudGasGrenadeCatalog.StaminaDoTGrenade;
        Assert.Equal("DA_Item_Throwable_StaminaDoTGrenade", technicalName);
        Assert.Equal("/Game/Pioneer/Items/Throwable/StaminaDoTGrenade/BP_WItem_Throwable_StaminaDoTGrenade", worldItemActorPath);
        Assert.Equal(0.2, weight);
        Assert.Equal(3, maxStackCount);
        Assert.Equal(3, audioFadeOutTimeSeconds);
        Assert.Equal("/Game/Pioneer/Effects/Systems/Items/Smoke/NS_StaminaGrenade", niagaraSystemPath);
        Assert.Equal("/Game/Pioneer/Audio/Gadgets/Grenades/GasGrenade/GasGrenade_Explosion", audioSoundPath);

        Assert.Null(visionObstructingRadius);
        Assert.Null(maxEffectDurationSeconds);
        Assert.Null(allowAttachingGoOffables);
        Assert.Null(maxLaunchVelocity);
        Assert.Null(chargeTimerDurationSeconds);

        Assert.NotNull(gameplayEffect);
        Assert.Equal("/Game/Pioneer/Core/Gameplay/StatusEffects/GE_StaminaDotGrenade.GE_StaminaDotGrenade_C", gameplayEffect.EffectClassPath);
        Assert.Equal("HasDuration", gameplayEffect.DurationPolicy);
        Assert.Equal(1.5, gameplayEffect.DurationSeconds);
        Assert.Equal(0.1, gameplayEffect.PeriodSeconds);
        Assert.False(gameplayEffect.ExecutePeriodicOnApplication);
        Assert.Equal("NeverReset", gameplayEffect.PeriodInhibitionPolicy);

        CloudGasGameplayEffectModifier modifier = Assert.Single(gameplayEffect.Modifiers);
        Assert.Equal("Stamina", modifier.Attribute);
        Assert.Equal("AddBase", modifier.Operation);
        Assert.Equal("ScalableFloat", modifier.MagnitudeKind);
        Assert.Equal(-6, modifier.Coefficient);

        Assert.Equal(
            ["Status.StaminaDrain", "Ability.Block.Sprint", "Status.Gassed"],
            gameplayEffect.GrantedTags);
    }

    [Fact]
    public void Stamina_dot_effect_executes_fifteen_periodic_ticks_without_initial_tick()
    {
        CloudGasGameplayEffectSpec effect = CloudGasGrenadeCatalog.StaminaDoTGrenade.GameplayEffect!;
        int ticks = CloudGasGrenadeCatalog.ComputePeriodicTickCount(effect);
        Assert.Equal(15, ticks);
        Assert.Equal(-90, ticks * Assert.Single(effect.Modifiers).Coefficient);
    }

    [Fact]
    public void Periodic_tick_count_includes_initial_tick_when_execute_on_application_is_true()
    {
        CloudGasGameplayEffectSpec effect = CloudGasGrenadeCatalog.StaminaDoTGrenade.GameplayEffect! with
        {
            ExecutePeriodicOnApplication = true,
        };
        Assert.Equal(16, CloudGasGrenadeCatalog.ComputePeriodicTickCount(effect));
    }
}
