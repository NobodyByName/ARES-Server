using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World;

/// <summary>Focused unit tests for Trigger 'Nade (<c>DA_Item_StickyRemoteGrenade</c> / <c>BP_WItem_StickyRemoteGrenade</c>).</summary>
public sealed class TriggerNadeTests
{
    private static readonly RoundShooter s_owner = new(1, 100, 1, new Vector3D(0, 0, 100), false);
    private static readonly RoundShooter s_other = new(2, 200, 2, new Vector3D(300, 0, 100), false);

    private static ThrowableDefinition TriggerNadeDefinition(bool remoteTrigger = true) => new(
        TriggerNadeDefaults.TechnicalName,
        "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StickyRemoteGrenade/BP_Item_StickyRemoteGrenade.BP_Item_StickyRemoteGrenade_C",
        900001,
        TriggerNadeDefaults.ThrowActorClass,
        RemoteTrigger: remoteTrigger,
        ThrowingDuration: 1,
        MaxLaunchVelocity: 1800,
        LowestLaunchVelocityFactor: 0.05,
        SpawnOnThrow: true,
        Blast: TriggerNadeDefaults.Blast,
        Push: TriggerNadeDefaults.Push);

    [Fact]
    public void Extracted_defaults_match_sticky_remote_grenade_blueprint()
    {
        Assert.Equal("DA_Item_StickyRemoteGrenade", TriggerNadeDefaults.TechnicalName);
        Assert.Equal("WORLDITEM_RemoteUse", TriggerNadeDefaults.RemoteUseTrigger);
        Assert.Equal("OnDetonationStart", TriggerNadeDefaults.DetonationStartTrigger);
        Assert.Equal("OnDetonationEnd", TriggerNadeDefaults.DetonationEndTrigger);
        Assert.Equal("OnDead", TriggerNadeDefaults.DeadTrigger);
        Assert.Equal("OnDisasrmed_Server", TriggerNadeDefaults.DisarmedTrigger);
        Assert.Equal("WorldItem.Status.Exhausted", TriggerNadeDefaults.ExhaustedTag);
        Assert.Equal("WorldItem.Status.Disarmed", TriggerNadeDefaults.DisarmedTag);
        Assert.Equal("WorldItem.Status.Dead", TriggerNadeDefaults.DeadTag);
        Assert.Equal(1.5, TriggerNadeDefaults.DetonationDelaySeconds);
        Assert.Equal(5.0, TriggerNadeDefaults.MaxHealth);
        Assert.True(TriggerNadeDefaults.FriendlyFire);
        Assert.Equal(2.0, TriggerNadeDefaults.DisarmHoldDurationSeconds);
        Assert.True(TriggerNadeDefaults.CanDamageInstigator);
        Assert.Equal(750.0, TriggerNadeDefaults.BlastRadius);
        Assert.Equal(90.0, TriggerNadeDefaults.ExplosiveDamage);
        Assert.Equal(ForceMagnitude.Heavy, TriggerNadeDefaults.ForceClass);
        Assert.Equal(ForceMagnitude.Medium, TriggerNadeDefaults.RadiusClass);

        JumpMineBlast blast = TriggerNadeDefaults.Blast;
        Assert.Equal(750.0, blast.Area.Radius);
        Assert.True(blast.HurtsOwner);
        Assert.NotNull(blast.Damage);
        Assert.Equal(ArcDamageType.Explosive, blast.Damage!.Type);
        Assert.Equal(90.0, blast.Damage.Amount);
    }

    [Fact]
    public void Is_trigger_nade_matches_remote_sticky_grenade_only()
    {
        ThrowableDefinition trigger = TriggerNadeDefinition();
        Assert.True(TriggerNadeDefaults.IsTriggerNade(trigger));
        Assert.False(TriggerNadeDefaults.IsTriggerNade(trigger with { RemoteTrigger = false }));
        Assert.False(TriggerNadeDefaults.IsTriggerNade(trigger with
        {
            TechnicalName = "DA_Item_HEGrenade",
            ThrowActorClass = "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/BP_WItem_HEGrenade.BP_WItem_HEGrenade_C",
        }));
    }

    [Fact]
    public void Remote_use_waits_1_5_seconds_then_adds_exhausted_and_destroys_item()
    {
        List<RaidTriggerNade> detonated = [];
        WorldTriggerNades nades = new(detonated.Add);
        RaidTriggerNade nade = nades.Place(s_owner, new Vector3D(10, 20, 30), default, now: 10.0);

        Assert.Equal(TriggerNadePhase.Armed, nade.Phase);
        Assert.Equal(new Vector3D(10, 20, 30), nade.Location);
        Assert.Equal(default, nade.Rotation);
        Assert.Equal(10.0, nade.PlacedAt);
        Assert.Same(TriggerNadeDefaults.Blast, nade.Blast);
        Assert.Same(nade, Assert.Single(nades.All));
        Assert.Equal(5.0, nade.Health);
        Assert.False(nade.Destroyed);
        Assert.Empty(nade.Tags);

        Assert.True(nades.RemoteUse(nade.Index, now: 12.0));
        Assert.Equal(TriggerNadePhase.Detonating, nade.Phase);
        Assert.Equal(13.5, nade.DetonateAt);
        Assert.False(nade.IsExhausted);
        Assert.False(nade.Destroyed);

        // Re-triggering while counting down is ignored.
        Assert.False(nades.RemoteUse(nade.Index, now: 12.5));

        nades.Tick(13.49);
        Assert.Equal(TriggerNadePhase.Detonating, nade.Phase);
        Assert.False(nade.IsExhausted);
        Assert.Empty(detonated);

        nades.Tick(13.5);
        Assert.Equal(TriggerNadePhase.Detonated, nade.Phase);
        Assert.True(nade.IsExhausted);
        Assert.True(nade.Destroyed);
        Assert.Equal(13.5, nade.DestroyedAt);
        Assert.Null(nade.DetonateAt);
        Assert.Single(detonated);

        // Subsequent ticks and damage do not double-detonate.
        nades.Tick(20.0);
        Assert.False(nades.Damage(nade.Index, 10, now: 20.0));
        Assert.Single(detonated);
    }

    [Fact]
    public void Disarm_requires_full_2s_hold_and_blocks_remote_use_and_pending_detonation()
    {
        List<RaidTriggerNade> detonated = [];
        WorldTriggerNades nades = new(detonated.Add);
        RaidTriggerNade nade = nades.Place(s_owner, default, default, now: 0.0);

        Assert.False(nades.Disarm(nade.Index, heldSeconds: 1.99));
        Assert.Equal(TriggerNadePhase.Armed, nade.Phase);
        Assert.False(nade.IsDisarmed);

        Assert.True(nades.RemoteUse(nade.Index, now: 5.0));
        Assert.Equal(TriggerNadePhase.Detonating, nade.Phase);

        Assert.True(nades.Disarm(nade.Index, heldSeconds: 2.0));
        Assert.Equal(TriggerNadePhase.Disarmed, nade.Phase);
        Assert.True(nade.IsDisarmed);
        Assert.Null(nade.DetonateAt);
        Assert.False(nades.RemoteUse(nade.Index, now: 6.0));

        nades.Tick(10.0);
        Assert.Empty(detonated);
        Assert.False(nade.Destroyed);
    }

    [Fact]
    public void Shooting_to_zero_health_triggers_on_dead_detonation_immediately_unless_disarmed()
    {
        List<RaidTriggerNade> detonated = [];
        WorldTriggerNades nades = new(detonated.Add);
        RaidTriggerNade live = nades.Place(s_owner, default, default, now: 0.0);
        RaidTriggerNade disarmed = nades.Place(s_owner, new Vector3D(500, 0, 0), default, now: 0.0);

        Assert.False(nades.Damage(live.Index, 3.0, now: 1.0));
        Assert.Equal(2.0, live.Health);
        Assert.False(live.IsDead);
        Assert.Empty(detonated);

        Assert.True(nades.Damage(live.Index, 2.0, now: 1.5));
        Assert.Equal(0.0, live.Health);
        Assert.True(live.IsDead);
        Assert.True(live.Destroyed);
        Assert.Equal(TriggerNadePhase.Detonated, live.Phase);
        Assert.Equal(1.5, live.DestroyedAt);
        Assert.Single(detonated);

        Assert.True(nades.Disarm(disarmed.Index, heldSeconds: 2.0));
        Assert.True(nades.Damage(disarmed.Index, 5.0, now: 2.0));
        Assert.True(disarmed.IsDead);
        Assert.True(disarmed.IsDisarmed);
        Assert.True(disarmed.Destroyed);
        Assert.Equal(TriggerNadePhase.DestroyedWithoutBlast, disarmed.Phase);
        Assert.Single(detonated);
    }

    [Fact]
    public void Remote_use_all_triggers_only_the_owners_armed_grenades()
    {
        List<RaidTriggerNade> detonated = [];
        WorldTriggerNades nades = new(detonated.Add);
        RaidTriggerNade mine1 = nades.Place(s_owner, new Vector3D(0, 0, 0), default, now: 0.0);
        RaidTriggerNade mine2 = nades.Place(s_owner, new Vector3D(100, 0, 0), default, now: 0.0);
        RaidTriggerNade other = nades.Place(s_other, new Vector3D(200, 0, 0), default, now: 0.0);

        Assert.Equal(2, nades.RemoteUseAll(s_owner.Id, now: 4.0));
        Assert.Equal(TriggerNadePhase.Detonating, mine1.Phase);
        Assert.Equal(TriggerNadePhase.Detonating, mine2.Phase);
        Assert.Equal(TriggerNadePhase.Armed, other.Phase);

        nades.Tick(5.5);
        Assert.Equal(2, detonated.Count);
        Assert.Equal(TriggerNadePhase.Armed, other.Phase);
    }
}
