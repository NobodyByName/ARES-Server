using Ares.Common.Game.Enemies;
using Ares.Common.Game.Inventory;
using Ares.Common.Game.Players;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

/// <summary>
/// Player bullets landing on another player's character: the raid applies the shooter's firearm damage on the hit bone's
/// zone through the victim's vitals.
/// </summary>
public sealed class PlayerVsPlayerTests
{
    private const long ShooterId = 42;
    private const long VictimId = 43;
    private const string Body = "spine_03";

    // Distances from the shooter in centimetres.
    private const double Near = 300;
    private const double Far = 20000;

    [Theory]
    [InlineData(Body, Near, false)]
    [InlineData("head", Near, true)]
    [InlineData("thigh_l", Near, false)]
    [InlineData(Body, Far, false)]
    public void A_hit_takes_the_guns_damage_at_its_distance_times_the_hit_bones_multiplier_or_its_own_critical_one(string bone, double distance, bool critical)
    {
        (_, ScriptedPlayer victim) = Pair();
        RaidWorld raid = victim.Raid;
        PlayerHitZones zones = raid.GameData.PlayerHitZones;
        ShotDamage gun = FirearmRig.InHand(raid.Player(ShooterId)!.Inventory)!.Damage;
        ArcDamageRules rules = raid.GameData.ArcDamage.Rules;
        double falloff = ArcDamageCalculator.Falloff(rules, gun, distance);
        Assert.True(ArcDamageCalculator.Falloff(rules, gun, Far) < ArcDamageCalculator.Falloff(rules, gun, Near));

        PlayerDamageOutcome outcome = raid.ApplyPlayerBullet(Shot(victim, bone, distance))!;

        Assert.Equal(ArcDamageType.Blunt, outcome.DamageType);
        Assert.Equal(gun.Damage.Physical * falloff, outcome.RawDamage, 1e-6);
        Assert.Equal(outcome.RawDamage * (critical ? gun.Damage.CriticalMultiplier : zones.BoneMultiplier(bone)), outcome.HealthDamage, 1e-6);
        Assert.Equal(victim.Member.Vitals.MaxHealth - outcome.HealthDealt, victim.Member.Vitals.Health, 1e-6);
        Assert.Equal(zones.BoneZone(bone) == ArmorZone.Head, Assert.Single(victim.Member.Hits.Since(0)).Headshot);
    }

    [Fact]
    public void A_hit_is_credited_to_the_shooters_pawn()
    {
        (ScriptedPlayer shooter, ScriptedPlayer victim) = Pair();
        BulletHit shot = Shot(victim, Body);

        Assert.NotNull(victim.Raid.ApplyPlayerBullet(shot));

        PlayerHitSource source = Assert.Single(victim.Member.Hits.Since(0)).Source;
        Assert.Equal((shooter.Player.Pawn, null, null), (source.Instigator, source.Arc, source.ProjectileClass));
        Assert.Equal((shot.TraceStart, shot.ImpactPoint), (source.AttackOrigin, source.ImpactLocation));
        Assert.Contains($"player {VictimId} hit by player {ShooterId}", Assert.Single(victim.Raid.PlayerDamage.Events), StringComparison.Ordinal);
    }

    [Fact]
    public void Hits_down_the_victim_then_kill_them_for_the_shooter()
    {
        (_, ScriptedPlayer victim) = Pair();
        PlayerVitals vitals = victim.Member.Vitals;

        HitUntil(PlayerStateStatus.Dbno);
        Assert.Equal((0, PlayerDeathCause.Damage), (vitals.Health, vitals.DownedCause));
        Assert.Null(vitals.Death);
        Assert.Equal("head", vitals.LatestDamage?.AffectedBone);

        HitUntil(PlayerStateStatus.Dead);
        Assert.Equal((PlayerDeathCause.Damage, ShooterId), (vitals.Death?.Cause, vitals.Death?.Killer));

        return;

        void HitUntil(PlayerStateStatus status)
        {
            for (int shot = 0; shot < 200 && vitals.Status != status; shot++)
            {
                Assert.NotNull(victim.Raid.ApplyPlayerBullet(Shot(victim, "head")));
            }

            Assert.Equal(status, vitals.Status);
        }
    }

    [Fact]
    public void A_vanished_victim_takes_nothing_until_they_show_again()
    {
        (_, ScriptedPlayer victim) = Pair();

        victim.Channels.Vanish(true, out _);
        AssertUnhurtBy(Shot(victim, Body), victim);

        victim.Channels.Vanish(false, out _);
        Assert.NotNull(victim.Raid.ApplyPlayerBullet(Shot(victim, Body)));
    }

    [Fact]
    public void A_victim_who_left_the_raid_takes_nothing()
    {
        (_, ScriptedPlayer victim) = Pair();

        victim.Worlds.Leave(victim.Raid.MatchId, [VictimId]);

        Assert.True(victim.Member.Left);
        AssertUnhurtBy(Shot(victim, Body), victim);
    }

    [Fact]
    public void A_victim_who_departed_with_an_extraction_takes_nothing()
    {
        (_, ScriptedPlayer victim) = Pair();
        (_, double at) = victim.Settle(30, 101, victim.Member.Spawn.Location);

        victim.Channels.Extract();
        victim.Service(at + 0.05);

        Assert.True(victim.Member.Departed);
        AssertUnhurtBy(Shot(victim, Body), victim);
    }

    [Fact]
    public void A_hit_without_a_victim_or_from_a_shooter_without_a_gun_does_nothing()
    {
        (_, ScriptedPlayer victim) = Pair();

        AssertUnhurtBy(Shot(victim, Body) with { Victim = 0 }, victim);

        ScriptedPlayer unarmed = new(victim, 44, InventoryTests.StandardLoadout() with { UserId = 44 });
        Assert.Null(unarmed.Member.Weapons.Firearm);
        AssertUnhurtBy((Shot(victim, Body) with { Shooter = 44 }).FromHand(victim.Raid), victim);
    }

    [Fact]
    public void Squadmates_hurt_each_other()
    {
        ScriptedPlayer shooter = new(loadout: WeaponTests.WithWeapons(), party: [ShooterId, VictimId]);
        shooter.Possess();
        ScriptedPlayer mate = new(shooter, VictimId, reserved: true);
        mate.Possess();
        Assert.Equal(shooter.Player.Squad, mate.Player.Squad);

        Assert.NotNull(mate.Raid.ApplyPlayerBullet(Shot(mate, Body)));
        Assert.False(mate.Member.Vitals.IsFullHealth);
    }

    private static void AssertUnhurtBy(BulletHit shot, ScriptedPlayer victim)
    {
        Assert.Null(victim.Raid.ApplyPlayerBullet(shot));
        Assert.True(victim.Member.Vitals.IsFullHealth);
        Assert.Equal(0, victim.Member.Hits.End);
        Assert.Empty(victim.Raid.PlayerDamage.Events);
    }

    private static (ScriptedPlayer Shooter, ScriptedPlayer Victim) Pair()
    {
        ScriptedPlayer shooter = new(loadout: WeaponTests.WithWeapons());
        shooter.Possess();
        ScriptedPlayer victim = new(shooter, VictimId);
        victim.Possess();
        return (shooter, victim);
    }

    // The shooter's movement is not known in these raids, so the distance is that of the bullet's trace start.
    private static BulletHit Shot(ScriptedPlayer victim, string bone, double distance = Near)
    {
        Vector3D at = victim.Member.Spawn.Location;
        HitResult result = new()
        {
            BlockingHit = true,
            Location = at,
            ImpactPoint = at,
            TraceStart = at with { X = at.X - distance },
            TraceEnd = at with { X = at.X + 1000 },
            BoneName = new NetworkName(bone, 0),
        };
        return new BulletHit(ShooterId, FunctionNames.ServerHandleClientHitOnPawn, 1, BulletHitTarget.Player, victim.Player.Pawn, null, result, 19000, at, 0, VictimId)
            .FromHand(victim.Raid);
    }
}
