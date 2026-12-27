using Ares.Raid.World.Actors;

namespace Ares.Raid.Tests.World;

/// <summary>Focused unit tests for the extracted homing, scatter, and comet grenade definitions.</summary>
public sealed class HomingGrenadeTests
{
    [Fact]
    public void Catalog_contains_only_the_three_extracted_grenades()
    {
        Assert.Equal(3, HomingGrenadeCatalog.All.Count);
        Assert.True(HomingGrenadeCatalog.TryGet("DA_Item_HomingMissileGrenade", out HomingGrenadeDefinition? homing));
        Assert.True(HomingGrenadeCatalog.TryGet("DA_Item_ScatterMissileGrenade", out HomingGrenadeDefinition? scatter));
        Assert.True(HomingGrenadeCatalog.TryGet("DA_Item_Salvage_CometPart", out HomingGrenadeDefinition? comet));
        Assert.False(HomingGrenadeCatalog.TryGet("DA_Item_Unknown", out _));

        Assert.NotNull(homing);
        Assert.NotNull(scatter);
        Assert.NotNull(comet);
    }

    [Fact]
    public void Native_only_max_speed_is_left_null_on_all_three_definitions()
    {
        foreach (HomingGrenadeDefinition definition in HomingGrenadeCatalog.All.Values)
        {
            Assert.Null(definition.MaxSpeedVal);
            Assert.Equal(HomingGrenadeCatalog.RadialDamageFalloffCurvePath, definition.DamageFalloffCurvePath);
        }
    }

    [Fact]
    public void Homing_missile_grenade_matches_extracted_properties_and_trigger_timings()
    {
        HomingGrenadeDefinition def = HomingGrenadeCatalog.HomingMissileGrenade;
        Assert.Equal("DA_Item_HomingMissileGrenade", def.TechnicalName);
        Assert.Equal(50, def.ExplosiveDamage);
        Assert.Equal(250, def.Radius);
        Assert.Equal(25000, def.AccelerationMagnitude);
        Assert.True(def.CanDamageInstigator);
        Assert.Equal(600, def.ManualRadius);
        Assert.Equal(1, def.ForceMagnitude);
        Assert.Equal(3, def.TimeoutSeconds);
        Assert.Null(def.ImpactForceMagnitude);
        Assert.Null(def.UseUpVectorAsNormalIfNotSet);
        Assert.Null(def.Scatter);

        Assert.NotNull(def.Homing);
        Assert.Equal(0.2, def.Homing.TargetDelaySeconds);
        Assert.True(def.Homing.AddWorldItemToDqm);
        Assert.Equal("OnArmed", def.Homing.ServerTargetReceivedTrigger);
        Assert.Equal("OnTargetReceived", def.Homing.ClientTargetReceivedTrigger);

        // Parent trigger chain: TargetFound (0s) -> OnSpawn (0.6s) -> OnSpawnEnd (0.2s, destroy).
        Assert.Equal(0.8, HomingGrenadeCatalog.TriggerChainDestroyDelaySeconds(def, "TargetFound"));
        Assert.Equal(0.8, HomingGrenadeCatalog.TriggerChainDestroyDelaySeconds(def, "OnSpawn"));
        // Timeout path: StartTimeOutTimer (3.0s) -> OnTimeOut (0s) -> DestroyActor (0.5s, destroy).
        Assert.Equal(3.5, HomingGrenadeCatalog.TriggerChainDestroyDelaySeconds(def, "StartTimeOutTimer"));
    }

    [Fact]
    public void Scatter_missile_grenade_matches_extracted_properties_and_scatter_timing()
    {
        HomingGrenadeDefinition def = HomingGrenadeCatalog.ScatterMissileGrenade;
        Assert.Equal("DA_Item_ScatterMissileGrenade", def.TechnicalName);
        Assert.Equal(50, def.ExplosiveDamage);
        Assert.Equal(250, def.Radius);
        Assert.Equal(25000, def.AccelerationMagnitude);
        Assert.True(def.CanDamageInstigator);
        Assert.Equal(3, def.ImpactForceMagnitude);
        Assert.Null(def.ManualRadius);
        Assert.Null(def.ForceMagnitude);
        Assert.Null(def.UseUpVectorAsNormalIfNotSet);
        Assert.Null(def.TimeoutSeconds);

        Assert.NotNull(def.Homing);
        Assert.Null(def.Homing.TargetDelaySeconds);
        Assert.Null(def.Homing.AddWorldItemToDqm);
        Assert.Equal("OnArmed", def.Homing.ServerTargetReceivedTrigger);
        Assert.Equal("OnTargetReceived", def.Homing.ClientTargetReceivedTrigger);

        Assert.NotNull(def.Scatter);
        Assert.Equal(12, def.Scatter.ScatterAmount);
        Assert.Equal(10000, def.Scatter.SearchRadius);
        Assert.Equal(10000, def.Scatter.TargetingRadiusBeyondFirstTarget);
        Assert.Equal(1000, def.Scatter.ScatterInitialVelocity);
        Assert.Equal(1, def.Scatter.ScatterPattern);
        Assert.True(def.Scatter.FilterByAttitude);

        Assert.Equal(1.0, HomingGrenadeCatalog.TriggerChainDestroyDelaySeconds(def, "OnScatter"));
        Assert.Equal("GameplayCue.Explosion.XSmall", Assert.Single(def.ParentServerTriggers).GameplayCueTag);
    }

    [Fact]
    public void Comet_part_matches_extracted_properties_and_spawn_and_destroy_chain()
    {
        HomingGrenadeDefinition def = HomingGrenadeCatalog.CometPart;
        Assert.Equal("DA_Item_Salvage_CometPart", def.TechnicalName);
        Assert.Equal(60, def.ExplosiveDamage);
        Assert.Equal(500, def.Radius);
        Assert.Equal(25000, def.AccelerationMagnitude);
        Assert.True(def.CanDamageInstigator);
        Assert.Equal(600, def.ManualRadius);
        Assert.Equal(1, def.ForceMagnitude);
        Assert.True(def.UseUpVectorAsNormalIfNotSet);
        Assert.Null(def.ImpactForceMagnitude);
        Assert.Null(def.Homing);
        Assert.Null(def.Scatter);
        Assert.Null(def.TimeoutSeconds);

        // Parent trigger chain: OnStartDelayed (0.6s) -> SpawnAndDestroy (0.2s, destroy).
        Assert.Equal(0.8, HomingGrenadeCatalog.TriggerChainDestroyDelaySeconds(def, "OnStartDelayed"));
    }

    [Fact]
    public void Unknown_trigger_chain_returns_null()
    {
        Assert.Null(HomingGrenadeCatalog.TriggerChainDestroyDelaySeconds(HomingGrenadeCatalog.CometPart, "MissingTrigger"));
    }
}
