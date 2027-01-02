using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;
using static Ares.Raid.Tests.World.FirearmRig;

namespace Ares.Raid.Tests.World;

/// <summary>What a shot does besides its damage: ARCs hear it as far as its gun carries, and incendiary rounds burn what they hit.</summary>
public sealed class ShotEffectsTests
{
    private const long ShooterId = 42;
    private const long VictimId = 43;
    private const string Rifle = "DA_Item_AssaultRifle_LowTier_01";
    private const string Incendiary = "DA_Item_AssaultRifle_LowTier_01_IncendiaryRounds";
    private const string SilencedPistol = "DA_Item_Pistol_Silenced_01";
    private const string Railgun = "DA_Item_Special_Railgun_01";
    private const string Launcher = "DA_Item_Launcher_AntiArc_Medium_01";

    [Theory]
    [InlineData(Rifle, 1)]
    [InlineData(Launcher, 1)]
    [InlineData(SilencedPistol, 0.252)]
    [InlineData("DA_Item_Pistol_01", 0.8)]
    [InlineData(Railgun, 1.26)]
    public void A_gun_carries_as_far_as_its_loudness(string name, double reach) => Assert.Equal(reach, Shot(name).Reach, 1e-9);

    [Fact]
    public void A_silencer_shortens_how_far_a_gun_carries()
    {
        FiredShot silenced = Shot(Rifle, "DA_Item_WeaponMod_Muzzle_Silencer_01");
        Assert.Equal(-15, silenced.Stats.AiNoise, 1e-9);
        Assert.Equal(Math.Pow(10, -0.5), silenced.Reach, 1e-9);
    }

    [Theory]
    [InlineData(Rifle, true)]
    [InlineData(SilencedPistol, false)]
    public void Arcs_hear_a_shot_that_hits_nothing_within_the_reach_of_its_gun(string name, bool heard)
    {
        ScriptedPlayer session = new();
        session.Possess();
        session.Settle(30, 100, session.Member.Spawn.Location);
        Vector3D at = session.Member.Motion!.Motion.Position;
        WorldArcs arcs = session.Raid.Arcs;
        double range = TestGameData.Arc(Arcs.Wasp).Profile.Awareness.Hearing.GunshotRange;
        WorldArc wasp = arcs.Spawn(Arcs.Wasp, at with { X = at.X + (range / 2), Z = at.Z + 2000 }, default)!;
        WorldArc distant = arcs.Spawn(Arcs.Wasp, at with { X = at.X - (range * 1.1), Z = at.Z + 2000 }, default)!;

        session.Member.Weapons.Fired!(Shot(name));

        Assert.Equal(heard ? at : null, arcs.Perception(wasp).Stimulus);
        Assert.Null(arcs.Perception(distant).Stimulus);
    }

    [Fact]
    public void An_arc_that_did_not_hear_a_shot_hears_its_bullet_fly_past()
    {
        ScriptedPlayer session = new();
        WorldArcs arcs = session.Raid.Arcs;
        Vector3D shooter = new(0, 0, 30000);
        double range = TestGameData.Arc(Arcs.Wasp).Profile.Awareness.Hearing.GunshotRange;
        WorldArc wasp = arcs.Spawn(Arcs.Wasp, shooter with { X = range / 2 }, default)!;
        Vector3D end = shooter with { X = range };

        arcs.HearBullet(1, shooter, 1, shooter, end, 1);
        Assert.Null(arcs.Perception(wasp).Stimulus);
        arcs.HearBullet(1, shooter, 0.1, shooter, end, 1);
        Assert.Equal(shooter, arcs.Perception(wasp).Stimulus);
    }

    [Fact]
    public void Only_incendiary_rounds_burn()
    {
        Assert.Equal(BurningEffects.IncendiaryRounds, Shot(Incendiary).Burn);
        Assert.Null(Shot(Rifle).Burn);
        Assert.Null(Shot(Launcher).Burn);
    }

    [Fact]
    public void An_incendiary_round_burns_the_part_of_an_arc_it_hits_for_the_shooter()
    {
        ScriptedPlayer session = Armed(Incendiary);
        WorldArcs arcs = session.Raid.Arcs;
        Vector3D at = new(0, 0, 30000);
        WorldArc arc = arcs.Spawn(Arcs.Rocketeer, at, default)!;
        ArcHealth health = arcs.Health(arc)!;
        ArcDamagePart frame = health.Model.Parts[health.Model.FramePartId];
        double now = session.Raid.Clock();
        arcs.Advance(now);

        session.Raid.BulletHits.Sink!.Hit(Hit(BulletHitTarget.Arc, at, frame.Bone) with { Actor = arc.Guid, Arc = arc, At = now });
        double shot = health.FrameHealth;
        Assert.True(shot < frame.MaxHealth);
        for (int step = 1; step <= 10; step++)
        {
            arcs.Advance(now + (step * 0.1));
        }

        double half = shot - health.FrameHealth;
        arcs.Advance(now + 5);

        BurningEffect burn = BurningEffects.IncendiaryRounds;
        double each = burn.Damage * (1 - TestGameData.Raid.ArcDamage.Resistance(frame.ResistanceGroup, ArcDamageType.Thermal));
        Assert.Equal(each * 10, half, 1e-6);
        Assert.Equal(each * 20, shot - health.FrameHealth, 1e-6);
        Assert.Equal(checked((uint)session.Player.Pawn), health.LastInstigator);
        Assert.Contains(health.Table.Entries, entry => entry.DamageType == ArcDamageType.Thermal);
    }

    [Fact]
    public void Another_incendiary_round_keeps_an_arc_burning_at_the_same_rate()
    {
        ScriptedPlayer session = new();
        WorldArcs arcs = session.Raid.Arcs;
        WorldArc arc = arcs.Spawn(Arcs.Rocketeer, new Vector3D(0, 0, 30000), default)!;
        ArcHealth health = arcs.Health(arc)!;
        ArcDamagePart frame = health.Model.Parts[health.Model.FramePartId];
        arcs.Advance(0);
        for (int step = 0; step < 20; step++)
        {
            Assert.True(arcs.Ignite(arc, frame.Bone, BurningEffects.IncendiaryRounds, 7, step * 0.05));
            arcs.Advance(step * 0.05);
        }

        arcs.Advance(10);

        // The last round, at 0.95 s, burns until 2.95 s.
        double each = BurningEffects.IncendiaryRounds.Damage * (1 - TestGameData.Raid.ArcDamage.Resistance(frame.ResistanceGroup, ArcDamageType.Thermal));
        Assert.Equal(each * 29, frame.MaxHealth - health.FrameHealth, 1e-6);
        Assert.False(arcs.Ignite(arc, "no such bone", BurningEffects.IncendiaryRounds, 7, 10));
    }

    [Fact]
    public void An_incendiary_round_burns_a_player_for_the_shooter()
    {
        ScriptedPlayer shooter = Armed(Incendiary);
        ScriptedPlayer victim = new(shooter, VictimId);
        victim.Possess();

        Assert.NotNull(shooter.Raid.ApplyPlayerBullet(Hit(BulletHitTarget.Player, victim.Member.Spawn.Location, "spine_03") with { Actor = victim.Player.Pawn, Victim = VictimId }));

        PlayerBurn burn = Assert.Single(victim.Member.Burning.Burns);
        Assert.Equal((BurningEffects.IncendiaryRounds, (long?)ShooterId), (burn.Effect, burn.Source.Attacker));
        Assert.Equal((shooter.Player.Pawn, shooter.Raid.GameData.Data.Names.ThermalDamageTag), (burn.Source.Shown.Instigator, burn.Source.Shown.DamageTag));
    }

    [Fact]
    public void An_incendiary_round_burns_a_squadmate_whom_its_bullet_does_not_hurt()
    {
        ScriptedPlayer shooter = new(loadout: Loadout(Incendiary, 60), party: [ShooterId, VictimId]);
        shooter.Possess();
        ScriptedPlayer mate = new(shooter, VictimId, reserved: true);
        mate.Possess();

        Assert.Null(shooter.Raid.ApplyPlayerBullet(Hit(BulletHitTarget.Player, mate.Member.Spawn.Location, "spine_03") with { Actor = mate.Player.Pawn, Victim = VictimId }));

        Assert.Equal(0, mate.Member.Hits.End);
        Assert.Equal(BurningEffects.IncendiaryRounds, Assert.Single(mate.Member.Burning.Burns).Effect);
    }

    private static ScriptedPlayer Armed(string name)
    {
        ScriptedPlayer session = new(loadout: Loadout(name, 60));
        session.Possess();
        return session;
    }

    private static FiredShot Shot(string name, params string[] mods) => InHand(FirearmRig.Armed(name, 20, 0, mods).Inventory)!;

    private static BulletHit Hit(BulletHitTarget target, Vector3D at, string bone)
    {
        HitResult result = new()
        {
            BlockingHit = true,
            Location = at,
            ImpactPoint = at,
            TraceStart = at with { X = at.X - 300 },
            TraceEnd = at with { X = at.X + 1000 },
            BoneName = new NetworkName(bone, 0),
        };
        return new BulletHit(ShooterId, FunctionNames.ServerHandleClientHitOnPawn, 1, target, 0, null, result, 19000, at, 0) { Shot = Shot(Incendiary) };
    }
}
