using Ares.Raid.World.Actors;

namespace Ares.Raid.Tests.World;

public sealed class HeavyFuzeGrenadeTests
{
    [Fact]
    public void Heavy_fuze_grenade_asset_paths_and_item_stats_match_extracted_data()
    {
        HeavyFuzeGrenadeDefinition grenade = HeavyFuzeGrenadeCatalog.HeavyFuzeGrenade;

        Assert.Equal("DA_Item_HEGrenade", grenade.TechnicalName);
        Assert.Equal("/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/DA_Item_HEGrenade", grenade.DataAssetPath);
        Assert.Equal("/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/BP_WItem_HEGrenade", grenade.WorldItemPath);
        Assert.Equal("/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/BP_Item_HEGrenade", grenade.ItemClassPath);
        Assert.Equal("/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/BP_ItemActor_HEGrenade", grenade.ItemActorClassPath);
        Assert.Equal("/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/GETT_HEGrenade", grenade.TargetTypePath);
        Assert.Equal(750, grenade.BlastRadiusCm);
        Assert.Equal(3, grenade.FuseDelaySeconds);
        Assert.Equal(2160, grenade.MaxLaunchVelocity);
        Assert.Equal(0.2, grenade.Weight);
        Assert.Equal(3, grenade.MaxStackCount);
        Assert.True(grenade.ConsumedOnUse);
        Assert.Equal(0.2, grenade.EquipTime);
        Assert.Equal(0.2, grenade.UnequipTime);
        Assert.Equal(0.2, grenade.UnequipTimeToItems);
        Assert.True(grenade.RemoteAudioEffect);
    }

    [Fact]
    public void Heavy_fuze_grenade_triggers_chain_from_fuse_start_to_detonation_end()
    {
        HeavyFuzeGrenadeDefinition grenade = HeavyFuzeGrenadeCatalog.HeavyFuzeGrenade;

        Assert.Equal(2, grenade.ServerTriggers.Count);
        HeavyFuzeTriggerStep end = grenade.ServerTriggers[0];
        Assert.Equal("OnDetonationEnd", end.Name);
        Assert.Equal(2, end.TriggerType);
        Assert.Equal(0, end.DelaySeconds);
        Assert.False(end.Repeatable);
        Assert.True(end.DestroyItem);
        Assert.Empty(end.NextTriggers);

        HeavyFuzeTriggerStep start = grenade.ServerTriggers[1];
        Assert.Equal("OnDetonationStart", start.Name);
        Assert.Equal(0, start.TriggerType);
        Assert.Equal(3, start.DelaySeconds);
        Assert.False(start.Repeatable);
        Assert.False(start.DestroyItem);
        Assert.Equal(["OnDetonationEnd"], start.NextTriggers);
    }

    [Fact]
    public void Heavy_fuze_grenade_radial_force_damage_and_noise_match_extracted_data()
    {
        HeavyFuzeGrenadeDefinition grenade = HeavyFuzeGrenadeCatalog.HeavyFuzeGrenade;

        Assert.Equal("OnDetonationEnd", grenade.RadialForce.ActivationTriggerName);
        Assert.Equal(3, grenade.RadialForce.ForceMagnitude);
        Assert.Equal(2, grenade.RadialForce.RadiusMagnitude);

        Assert.Equal("OnDetonationEnd", grenade.Damage.ActivationTriggerName);
        Assert.True(grenade.Damage.CanDamageInstigator);
        Assert.Null(grenade.Damage.DamageMagnitude);

        Assert.Equal("AI.Audio.Explosion.Medium", grenade.Noise.SoundTag);
    }
}
