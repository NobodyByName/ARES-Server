using Ares.Raid.World.Actors;

namespace Ares.Raid.Tests.World;

/// <summary>Focused unit tests for the extracted lure/decoy, tagging, firecracker, and tether throwable definitions.</summary>
public sealed class LureTaggingGrenadeTests
{
    [Fact]
    public void Catalog_contains_only_the_four_extracted_throwables()
    {
        Assert.Equal(4, LureTaggingGrenadeCatalog.All.Count);
        Assert.True(LureTaggingGrenadeCatalog.TryGet("DA_Item_ThrowableDecoy", out LureTaggingGrenadeDefinition? decoy));
        Assert.True(LureTaggingGrenadeCatalog.TryGet("DA_Item_Throwable_TaggingGrenade", out LureTaggingGrenadeDefinition? tagging));
        Assert.True(LureTaggingGrenadeCatalog.TryGet("DA_Item_Firecrackers", out LureTaggingGrenadeDefinition? firecrackers));
        Assert.True(LureTaggingGrenadeCatalog.TryGet("DA_Item_Throwable_TetherGrenade", out LureTaggingGrenadeDefinition? tether));
        Assert.False(LureTaggingGrenadeCatalog.TryGet("DA_Item_Unknown", out _));

        Assert.NotNull(decoy);
        Assert.NotNull(tagging);
        Assert.NotNull(firecrackers);
        Assert.NotNull(tether);
    }

    [Fact]
    public void Throwable_decoy_matches_extracted_properties_and_trigger_timings()
    {
        LureTaggingGrenadeDefinition def = LureTaggingGrenadeCatalog.ThrowableDecoy;
        Assert.Equal("DA_Item_ThrowableDecoy", def.TechnicalName);
        Assert.Equal("/Game/Pioneer/Items/Throwable/ThrowableDecoy/BP_WItem_ThrowableDecoy", def.ActorPath);
        Assert.Equal("/Game/Pioneer/Items/Throwable/ThrowableDecoy/DA_Item_ThrowableDecoy", def.ItemDataAssetPath);
        Assert.Equal(500, def.LightIntensity);
        Assert.False(def.DisableCollisionOnAttach);
        Assert.Null(def.TagRange);
        Assert.Null(def.TagDurationSeconds);
        Assert.Null(def.ManualRadius);
        Assert.Null(def.TimeUntilDetonationSeconds);
        Assert.Null(def.ActiveDurationSeconds);
        Assert.Null(def.AllowAttachingGoOffables);
        Assert.Null(def.NearbyRadius);
        Assert.Null(def.AiNoiseEvent);
        Assert.Null(def.TetherConfig);

        Assert.NotNull(def.Health);
        Assert.Equal(30, def.Health.MaxHealth);
        Assert.True(def.Health.FriendlyFire);

        Assert.NotNull(def.Noise);
        Assert.Equal("OnDetonate", def.Noise.ServerActivationTriggerName);
        Assert.Equal("AI.Audio.Detonation.Air", def.Noise.SoundTag);

        Assert.Equal(4, def.ServerTriggers.Count);
        ThrowableTriggerStep onHealthDead = def.ServerTriggers.Single(step => step.Name == "OnHealthDead");
        Assert.Equal(3, onHealthDead.TriggerType);
        Assert.True(onHealthDead.DestroyItem);
        Assert.Equal(0, onHealthDead.DelaySeconds);
        Assert.Equal("WorldItem.Status.Dead", Assert.Single(onHealthDead.RequiredTags));
        Assert.Empty(onHealthDead.BlockedTags);
        Assert.Empty(onHealthDead.TagsToAdd);

        // OnStart (0s) -> OnDestroy (15s, destroy).
        Assert.Equal(15, LureTaggingGrenadeCatalog.TriggerChainDestroyDelaySeconds(def, "OnStart"));
        Assert.Equal(15, LureTaggingGrenadeCatalog.TriggerChainDestroyDelaySeconds(def, "OnDestroy"));
        Assert.Equal(0, LureTaggingGrenadeCatalog.TriggerChainDestroyDelaySeconds(def, "OnHealthDead"));
        Assert.Null(LureTaggingGrenadeCatalog.TriggerChainDestroyDelaySeconds(def, "OnImpact"));
    }

    [Fact]
    public void Tagging_grenade_matches_extracted_properties_and_detonation_chain()
    {
        LureTaggingGrenadeDefinition def = LureTaggingGrenadeCatalog.TaggingGrenade;
        Assert.Equal("DA_Item_Throwable_TaggingGrenade", def.TechnicalName);
        Assert.Equal(1500, def.TagRange);
        Assert.Equal(10, def.TagDurationSeconds);
        Assert.Equal(100, def.ManualRadius);
        Assert.Null(def.LightIntensity);
        Assert.Null(def.Health);
        Assert.Null(def.AiNoiseEvent);
        Assert.Null(def.TimeUntilDetonationSeconds);
        Assert.Null(def.ActiveDurationSeconds);
        Assert.Null(def.AllowAttachingGoOffables);
        Assert.Null(def.NearbyRadius);
        Assert.Null(def.TetherConfig);

        Assert.NotNull(def.Noise);
        Assert.Null(def.Noise.ServerActivationTriggerName);
        Assert.Equal("AI.Audio.Explosion.Small", def.Noise.SoundTag);

        Assert.Equal(2, def.ServerTriggers.Count);
        // OnDetonationStart (3s) -> OnDetonationEnd (0s, destroy).
        Assert.Equal(3, LureTaggingGrenadeCatalog.TriggerChainDestroyDelaySeconds(def, "OnDetonationStart"));
        Assert.Equal(0, LureTaggingGrenadeCatalog.TriggerChainDestroyDelaySeconds(def, "OnDetonationEnd"));
    }

    [Fact]
    public void Firecrackers_matches_extracted_properties_and_noise_event()
    {
        LureTaggingGrenadeDefinition def = LureTaggingGrenadeCatalog.Firecrackers;
        Assert.Equal("DA_Item_Firecrackers", def.TechnicalName);
        Assert.Equal(2, def.TimeUntilDetonationSeconds);
        Assert.Equal(7.5, def.ActiveDurationSeconds);
        Assert.False(def.AllowAttachingGoOffables);
        Assert.Null(def.LightIntensity);
        Assert.Null(def.Health);
        Assert.Null(def.Noise);
        Assert.Null(def.TagRange);
        Assert.Null(def.TagDurationSeconds);
        Assert.Null(def.ManualRadius);
        Assert.Null(def.NearbyRadius);
        Assert.Null(def.TetherConfig);

        Assert.NotNull(def.AiNoiseEvent);
        Assert.Equal("AI.Audio.SoundTrap.Loud", def.AiNoiseEvent.SoundTag);
        Assert.True(def.AiNoiseEvent.Looping);
        Assert.Equal(7, def.AiNoiseEvent.NoiseTimeoutSeconds);

        ThrowableTriggerStep endStep = Assert.Single(def.ServerTriggers);
        Assert.Equal("OnEndExplosion_Server", endStep.Name);
        Assert.Equal(0, endStep.DelaySeconds);
        Assert.True(endStep.DestroyItem);
        Assert.Equal(0, LureTaggingGrenadeCatalog.TriggerChainDestroyDelaySeconds(def, "OnEndExplosion_Server"));
    }

    [Fact]
    public void Tether_grenade_matches_extracted_properties_and_tether_config()
    {
        LureTaggingGrenadeDefinition def = LureTaggingGrenadeCatalog.TetherGrenade;
        Assert.Equal("DA_Item_Throwable_TetherGrenade", def.TechnicalName);
        Assert.Equal(850, def.NearbyRadius);
        Assert.Empty(def.ServerTriggers);
        Assert.Null(def.LightIntensity);
        Assert.Null(def.Health);
        Assert.Null(def.Noise);
        Assert.Null(def.AiNoiseEvent);
        Assert.Null(def.TagRange);
        Assert.Null(def.TagDurationSeconds);
        Assert.Null(def.ManualRadius);
        Assert.Null(def.TimeUntilDetonationSeconds);
        Assert.Null(def.ActiveDurationSeconds);
        Assert.Null(def.AllowAttachingGoOffables);

        Assert.NotNull(def.TetherConfig);
        Assert.Equal(50, def.TetherConfig.RestLength);
        Assert.Equal(1010, def.TetherConfig.BreakLength);
        Assert.Equal(1, def.TetherConfig.TimeToLiveSeconds);
        Assert.Equal(1, def.TetherConfig.LuckPercentage);
        Assert.Equal(0.75, def.TetherConfig.Springiness);
        Assert.Equal("/Game/Pioneer/Effects/Prototype/NS_RopeFromPoints.NS_RopeFromPoints", def.TetherConfig.VisualSystemPath);
        Assert.Equal("/Game/Pioneer/Audio/Gadgets/Tether/TetherSounds.TetherSounds", def.TetherConfig.SoundsPath);
    }

    [Fact]
    public void Unknown_trigger_chain_returns_null()
    {
        Assert.Null(LureTaggingGrenadeCatalog.TriggerChainDestroyDelaySeconds(LureTaggingGrenadeCatalog.TaggingGrenade, "MissingTrigger"));
    }
}
