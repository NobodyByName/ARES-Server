using Ares.Common.Game.Content;
using Ares.Common.Game.Players;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

/// <summary>
/// Player bullets landing on another player's character: the raid resolves the hit on the victim's pawn, applies the
/// shooter's firearm damage on the hit bone's zone through the victim's vitals, and the victim's channels settle death.
/// </summary>
public sealed class PlayerVsPlayerTests
{
    private const long ShooterId = 42;
    private const long VictimId = 43;

    [Fact]
    public void A_body_shot_takes_the_victims_health_and_the_hit_bones_multiplier_scales_head_and_leg_hits()
    {
        (_, _, RaidWorld raid) = Pair();
        RaidPlayer target = raid.Player(VictimId)!;
        FirearmDefinition ferro = raid.GameData.ArcDamage.Firearm(GameNames.Items.FerroI)!;
        double body = Damage(raid, "spine_03");
        Assert.True(body > 0);
        Assert.Equal(ArcDamageType.Blunt, target.Hits.Since(0)[0].Outcome.DamageType);

        target.Vitals.SetHealth(target.Vitals.MaxHealth);
        double head = Damage(raid, "head");
        target.Vitals.SetHealth(target.Vitals.MaxHealth);
        double leg = Damage(raid, "thigh_l");

        double headRatio = raid.GameData.PlayerHitZones.BoneMultiplier("head") / raid.GameData.PlayerHitZones.BoneMultiplier("spine_03");
        double legRatio = raid.GameData.PlayerHitZones.BoneMultiplier("thigh_l") / raid.GameData.PlayerHitZones.BoneMultiplier("spine_03");
        Assert.Equal(body * headRatio, head, 1e-6);
        Assert.Equal(body * legRatio, leg, 1e-6);
        Assert.True(ferro.BasePhysicalDamage > 0);
    }

    [Fact]
    public void The_hit_is_credited_to_the_shooters_pawn_and_shows_the_victim_a_hit_reaction()
    {
        (_, _, RaidWorld raid) = Pair();
        RaidPlayer target = raid.Player(VictimId)!;
        ulong shooterPawn = raid.State.FindPlayer(ShooterId)!.Pawn;
        ulong victimPawn = raid.State.FindPlayer(VictimId)!.Pawn;

        PlayerDamageOutcome? outcome = raid.ApplyPlayerBullet(Shot(ShooterId, VictimId, victimPawn, "spine_03"));

        Assert.NotNull(outcome);
        PlayerHitReport report = target.Hits.Since(0).Single();
        Assert.Equal(shooterPawn, report.Source.Instigator);
        Assert.Null(report.Source.Arc);
        Assert.False(report.Headshot);
        Assert.Contains($"player {VictimId} hit by player {ShooterId}", raid.PlayerDamage.Events[0], StringComparison.Ordinal);
    }

    [Fact]
    public void Enough_shots_take_the_victims_last_health()
    {
        // Player damage is non-lethal by default (the shipped player-damage.json keeps health at 1); this raid turns it on.
        (_, _, RaidWorld raid) = Pair(s_lethal.Value);
        RaidPlayer target = raid.Player(VictimId)!;
        ulong pawn = raid.State.FindPlayer(VictimId)!.Pawn;
        PlayerDamageOutcome? last = null;
        for (int shot = 0; shot < 200 && target.Vitals.Health > 0; shot++)
        {
            last = raid.ApplyPlayerBullet(Shot(ShooterId, VictimId, pawn, "spine_03"));
        }

        Assert.Equal(0, target.Vitals.Health);
        Assert.True(last!.ReachedZero);
    }

    [Fact]
    public void A_victim_who_left_or_vanished_takes_nothing_and_a_hit_with_no_victim_is_ignored()
    {
        (_, ScriptedPlayer victim, RaidWorld raid) = Pair();
        RaidPlayer target = raid.Player(VictimId)!;
        ulong pawn = raid.State.FindPlayer(VictimId)!.Pawn;
        double before = target.Vitals.Health;

        Assert.Null(raid.ApplyPlayerBullet(Shot(ShooterId, 0, pawn, "spine_03")));

        victim.Channels.Vanish(true, out _);
        Assert.Null(raid.ApplyPlayerBullet(Shot(ShooterId, VictimId, pawn, "spine_03")));
        Assert.Equal(before, target.Vitals.Health);
    }

    [Fact]
    public void The_sink_routes_a_pawn_hit_to_the_victim()
    {
        (_, _, RaidWorld raid) = Pair();
        RaidPlayer target = raid.Player(VictimId)!;
        ulong pawn = raid.State.FindPlayer(VictimId)!.Pawn;
        double before = target.Vitals.Health;

        raid.BulletHits.Sink!.Hit(Shot(ShooterId, VictimId, pawn, "spine_03"));

        Assert.True(target.Vitals.Health < before);
        Assert.NotEmpty(target.Hits.Since(0));
    }

    // A body-shot's health damage on a fresh full-health victim.
    private static double Damage(RaidWorld raid, string bone)
    {
        ulong pawn = raid.State.FindPlayer(VictimId)!.Pawn;
        PlayerDamageOutcome outcome = raid.ApplyPlayerBullet(Shot(ShooterId, VictimId, pawn, bone))!;
        return outcome.HealthDealt;
    }

    // The shipped content with lethal player damage on, loaded once per test run.
    private static readonly Lazy<RaidGameData> s_lethal = new(() =>
    {
        string directory = Path.Combine(Path.GetTempPath(), "ares-pvp-lethal-" + Guid.NewGuid().ToString("N"));
        try
        {
            ShippedContent.CopyTo(directory);
            File.WriteAllText(Path.Combine(directory, AresContent.PlayerDamageFile),
                """{ "lethal": true, "healthFloor": 1, "damageMultiplier": 1, "hitZones": { "headTop": 0.13, "legsBottom": 0.4 } }""");
            return new RaidGameData(TestGameData.Data, AresContent.Load(directory));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    });

    private static (ScriptedPlayer Shooter, ScriptedPlayer Victim, RaidWorld Raid) Pair(RaidGameData? gameData = null)
    {
        ScriptedPlayer shooter = new(loadout: WeaponTests.WithWeapons(), gameData: gameData);
        shooter.Possess();
        ScriptedPlayer victim = new(shooter, VictimId);
        victim.Possess();
        return (shooter, victim, shooter.Raid);
    }

    private static BulletHit Shot(long shooter, long victim, ulong pawn, string bone)
    {
        Vector3D at = new(300, 0, 100);
        Vector3D start = at with { X = at.X - 300 };
        HitResult result = new()
        {
            BlockingHit = true,
            Location = at,
            ImpactPoint = at,
            TraceStart = start,
            TraceEnd = at with { X = at.X + 1000 },
            BoneName = new NetworkName(bone, 0),
        };
        return new BulletHit(shooter, FunctionNames.ServerHandleClientHitOnPawn, 1, BulletHitTarget.Player, pawn, null, result, 19000, at, 0, victim);
    }
}
