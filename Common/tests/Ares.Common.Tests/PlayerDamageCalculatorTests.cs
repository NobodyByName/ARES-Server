using Ares.Common.Game.Inventory;
using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;

namespace Ares.Common.Tests;

/// <summary><see cref="PlayerDamageCalculator"/> with the shipped player damage rules made not lethal (health floor 1).</summary>
public sealed class PlayerDamageCalculatorTests
{
    private const double Precision = 1e-9;
    private const double WaspBullet = 2.5;
    private const string NoBone = "no_such_bone";

    private static readonly PlayerDamageRules s_rules = ShippedContent.Value.PlayerDamage with { Lethal = false };

    /// <summary>A full light shield: 40 shield health, 40% mitigation per plate, covering the body.</summary>
    private static readonly PlayerShield s_light = new(40, 40, 0.4, PlayerArmorCoverage.Body, 0.2);

    [Fact]
    public void Without_a_shield_a_body_hit_takes_its_full_damage()
    {
        PlayerDamageOutcome outcome = Damage(Hit(ArmorZone.Body), PlayerShield.None, 100);
        Assert.Equal(ArcDamageType.Blunt, outcome.DamageType);
        Assert.Equal((2.5, 2.5, 0.0), (outcome.RawDamage, outcome.HealthDamage, outcome.MitigatedByShield));
        Assert.Equal((100.0, 97.5, false), (outcome.PreviousHealth, outcome.CurrentHealth, outcome.FloorClamped));
        Assert.Equal((0.0, 0.0, 0.0, false, 0.0), (outcome.PreviousShieldHealth, outcome.CurrentShieldHealth, outcome.ShieldDamage, outcome.ShieldBroke, outcome.DurabilityLost));
    }

    [Fact]
    public void A_light_shield_mitigates_a_body_hit_and_takes_the_raw_damage()
    {
        PlayerDamageOutcome outcome = Damage(Hit(ArmorZone.Body), s_light, 100);
        Assert.Equal(2.5, outcome.RawDamage, Precision);
        Assert.Equal(1.5, outcome.HealthDamage, Precision);
        Assert.Equal(1.5, outcome.HealthDealt, Precision);
        Assert.Equal(1.0, outcome.MitigatedByShield, Precision);
        Assert.Equal(98.5, outcome.CurrentHealth, Precision);
        Assert.Equal(37.5, outcome.CurrentShieldHealth, Precision);
        Assert.Equal(2.5, outcome.ShieldDamage, Precision);
        Assert.False(outcome.ShieldBroke);
        Assert.Equal(0.2 * 2.5 / 40, outcome.DurabilityLost, Precision);
    }

    [Fact]
    public void A_head_hit_passes_a_body_shield_by()
    {
        PlayerDamageOutcome outcome = Damage(Hit(ArmorZone.Head), s_light, 100);
        Assert.Equal((2.5, 97.5, 0.0), (outcome.HealthDamage, outcome.CurrentHealth, outcome.MitigatedByShield));
        Assert.Equal((40.0, 0.0), (outcome.CurrentShieldHealth, outcome.DurabilityLost));
    }

    [Fact]
    public void A_hit_that_breaks_the_shield_is_still_mitigated_in_full()
    {
        PlayerDamageOutcome outcome = Damage(Hit(ArmorZone.Body), s_light with { Health = 1 }, 100);
        Assert.Equal(1.5, outcome.HealthDamage, Precision);
        Assert.Equal((1.0, 0.0, 1.0, true), (outcome.PreviousShieldHealth, outcome.CurrentShieldHealth, outcome.ShieldDamage, outcome.ShieldBroke));
        Assert.Equal(0.2 * 1 / 40, outcome.DurabilityLost, Precision);

        PlayerDamageOutcome broken = Damage(Hit(ArmorZone.Body), s_light with { Health = 0 }, 100);
        Assert.Equal((2.5, 0.0, 0.0, false), (broken.HealthDamage, broken.MitigatedByShield, broken.ShieldDamage, broken.ShieldBroke));
    }

    [Fact]
    public void Armor_bypass_damage_meets_neither_shield_nor_resistance()
    {
        PlayerHit hit = Hit(ArmorZone.Body, ArcDamageType.ArmorBypass) with { BoneMultiplier = 2 };
        PlayerDamageOutcome outcome = PlayerDamageCalculator.Damage(s_rules, hit, s_light, 100, Resist(ArcDamageType.ArmorBypass, 0.5));
        Assert.Equal((2.5, 5.0, 0.0), (outcome.RawDamage, outcome.HealthDamage, outcome.MitigatedByShield));
        Assert.Equal((40.0, 0.0), (outcome.CurrentShieldHealth, outcome.DurabilityLost));
    }

    [Fact]
    public void Armor_only_damage_takes_only_shield_health()
    {
        PlayerDamageOutcome outcome = Damage(Hit(ArmorZone.Body, ArcDamageType.ArmorOnly) with { BoneMultiplier = 2 }, s_light, 100);
        Assert.Equal((2.5, 0.0, 100.0), (outcome.RawDamage, outcome.HealthDamage, outcome.CurrentHealth));
        Assert.Equal(37.5, outcome.CurrentShieldHealth, Precision);
    }

    [Fact]
    public void Health_stops_at_the_floor_unless_damage_is_lethal()
    {
        PlayerDamageOutcome floored = Damage(Hit(ArmorZone.Body), PlayerShield.None, 2);
        Assert.Equal((2.5, 1.0, 1.0, true, false), (floored.HealthDamage, floored.CurrentHealth, floored.HealthDealt, floored.FloorClamped, floored.ReachedZero));

        PlayerDamageOutcome atFloor = Damage(Hit(ArmorZone.Body), PlayerShield.None, 1);
        Assert.Equal((1.0, 0.0, true), (atFloor.CurrentHealth, atFloor.HealthDealt, atFloor.FloorClamped));

        PlayerDamageOutcome below = Damage(Hit(ArmorZone.Body), PlayerShield.None, 0.5);
        Assert.Equal((0.5, true), (below.CurrentHealth, below.FloorClamped));

        PlayerDamageOutcome lethal = PlayerDamageCalculator.Damage(s_rules with { Lethal = true }, Hit(ArmorZone.Body), PlayerShield.None, 2);
        Assert.Equal((0.0, 2.0, true, true), (lethal.CurrentHealth, lethal.HealthDealt, lethal.FloorClamped, lethal.ReachedZero));

        PlayerDamageOutcome exact = PlayerDamageCalculator.Damage(s_rules with { Lethal = true }, Hit(ArmorZone.Body), PlayerShield.None, 2.5);
        Assert.Equal((0.0, false, true), (exact.CurrentHealth, exact.FloorClamped, exact.ReachedZero));
    }

    [Fact]
    public void Resistance_bone_multiplier_falloff_and_the_damage_multiplier_scale_the_damage()
    {
        Assert.Equal(0.75, PlayerDamageCalculator.Damage(s_rules, Hit(ArmorZone.Body), s_light, 100, Resist(ArcDamageType.Blunt, 0.5)).HealthDamage, Precision);
        Assert.Equal(0, PlayerDamageCalculator.Damage(s_rules, Hit(ArmorZone.Body), PlayerShield.None, 100, Resist(ArcDamageType.Blunt, 3)).HealthDamage);
        Assert.Equal(2.5, PlayerDamageCalculator.Damage(s_rules, Hit(ArmorZone.Body), PlayerShield.None, 100, Resist(ArcDamageType.Thermal, 1)).HealthDamage);

        PlayerDamageOutcome boned = Damage(Hit(ArmorZone.Body) with { BoneMultiplier = 2 }, s_light, 100);
        Assert.Equal(3, boned.HealthDamage, Precision);
        Assert.Equal(2.5, boned.ShieldDamage, Precision);
        Assert.Equal(2.5, Damage(Hit(ArmorZone.Body, ArcDamageType.Melee) with { BoneMultiplier = 2 }, PlayerShield.None, 100).HealthDamage);

        Assert.Equal(1.25, Damage(Hit(ArmorZone.Body) with { Falloff = 0.5 }, PlayerShield.None, 100).RawDamage);
        Assert.Equal(2.5, Damage(Hit(ArmorZone.Body, ArcDamageType.Explosive) with { Falloff = 0.5 }, PlayerShield.None, 100).RawDamage);
        Assert.Equal(5, PlayerDamageCalculator.Damage(s_rules with { DamageMultiplier = 2 }, Hit(ArmorZone.Body), PlayerShield.None, 100).RawDamage);
    }

    [Fact]
    public void A_shield_lets_through_at_least_a_twentieth_and_nothing_for_weapons_that_spare_armored_health()
    {
        Assert.Equal(0.05, PlayerDamageCalculator.Mitigation(Hit(ArmorZone.Body), s_light with { MitigationPerPlate = 2 }), Precision);
        PlayerHit spare = Hit(ArmorZone.Body) with { NoHealthDamageWhileArmored = true };
        Assert.Equal(0, PlayerDamageCalculator.Mitigation(spare, s_light));
        Assert.Equal(1, PlayerDamageCalculator.Mitigation(spare with { Zone = ArmorZone.Legs }, s_light));
        Assert.Equal(1, PlayerDamageCalculator.Mitigation(spare, s_light with { Health = 0 }));
    }

    [Fact]
    public void Area_damage_is_mitigated_by_the_covered_share_of_the_body()
    {
        PlayerHit area = Hit(null, ArcDamageType.Explosive);
        Assert.Equal(1 - (0.4 * 10 / 23), PlayerDamageCalculator.Mitigation(area, s_light), Precision);
        Assert.Equal(0.6, PlayerDamageCalculator.Mitigation(area, s_light with { Coverage = PlayerArmorCoverage.Head | PlayerArmorCoverage.Body | PlayerArmorCoverage.Legs }), Precision);
        Assert.Equal(1, PlayerDamageCalculator.Mitigation(area, PlayerShield.None));
        Assert.Equal(0, PlayerDamageCalculator.Mitigation(area with { NoHealthDamageWhileArmored = true }, s_light));
        Assert.Equal(37.5, Damage(area, s_light, 100).CurrentShieldHealth, Precision);
    }

    [Fact]
    public void A_fire_tick_of_thermal_and_armor_bypass_damage_takes_the_shield_once_and_health_from_both()
    {
        PlayerHit fire = new([new PlayerDamagePart(ArcDamageType.Thermal, 0.45), new PlayerDamagePart(ArcDamageType.ArmorBypass, 0.54)], null);

        PlayerDamageOutcome outcome = Damage(fire, s_light with { Coverage = PlayerArmorCoverage.Head | PlayerArmorCoverage.Body | PlayerArmorCoverage.Legs }, 100);

        Assert.Equal(0.99, outcome.RawDamage, Precision);
        Assert.Equal(0.81, outcome.HealthDealt, Precision);
        Assert.Equal(0.45, outcome.ShieldDamage, Precision);
        Assert.Equal(0.45 * 0.4, outcome.MitigatedByShield, Precision);
    }

    [Fact]
    public void A_hit_of_several_types_adds_them_up_and_reports_the_type_that_took_the_most_health()
    {
        PlayerHit mixed = new([new PlayerDamagePart(ArcDamageType.Shock, 1), new PlayerDamagePart(ArcDamageType.ArmorOnly, 2), new PlayerDamagePart(ArcDamageType.Shock, 1)],
            ArmorZone.Body);
        PlayerDamageOutcome outcome = Damage(mixed, s_light, 100);
        Assert.Equal((4.0, ArcDamageType.Shock), (outcome.RawDamage, outcome.DamageType));
        Assert.Equal(1.2, outcome.HealthDealt, Precision);
        Assert.Equal(4, outcome.ShieldDamage, Precision);

        // A tie goes to the first type in the game's order; armor-only damage alone takes no health and reports blunt.
        PlayerHit tie = new([new PlayerDamagePart(ArcDamageType.Thermal, 1), new PlayerDamagePart(ArcDamageType.Explosive, 1)], ArmorZone.Body);
        Assert.Equal(ArcDamageType.Explosive, Damage(tie, PlayerShield.None, 100).DamageType);
        Assert.Equal(ArcDamageType.Blunt, Damage(Hit(ArmorZone.Body, ArcDamageType.ArmorOnly), s_light, 100).DamageType);
        Assert.Equal(new PlayerHit(ArcDamageType.Shock, 1, null), new PlayerHit([new PlayerDamagePart(ArcDamageType.Shock, 1)], null));
    }

    [Fact]
    public void A_hit_without_damage_changes_nothing()
    {
        PlayerDamageOutcome outcome = Damage(new PlayerHit(ArcDamageType.Blunt, 0, ArmorZone.Body), s_light, 50);
        Assert.Equal((0.0, 0.0, 50.0, 40.0, false), (outcome.RawDamage, outcome.HealthDamage, outcome.CurrentHealth, outcome.CurrentShieldHealth, outcome.FloorClamped));
    }

    [Fact]
    public void Capsule_hits_land_on_the_head_body_or_legs_by_height()
    {
        Assert.Equal(ArmorZone.Head, s_rules.ZoneAt(0.95));
        Assert.Equal(ArmorZone.Head, s_rules.ZoneAt(2));
        Assert.Equal(ArmorZone.Body, s_rules.ZoneAt(0.5));
        Assert.Equal(ArmorZone.Body, s_rules.ZoneAt(0.4));
        Assert.Equal(ArmorZone.Legs, s_rules.ZoneAt(0.39));
        Assert.Equal(ArmorZone.Legs, s_rules.ZoneAt(-1));

    }

    [Fact]
    public void Capsule_hits_take_the_bone_multiplier_of_their_zone_and_arc_weapons_their_damage()
    {
        PlayerHitZones zones = new(s_rules, new SyntheticGameData().Build().PlayerHealth);
        Assert.Equal((2.0, 1.0, 0.75), (zones.ZoneMultiplier(ArmorZone.Head), zones.ZoneMultiplier(ArmorZone.Body), zones.ZoneMultiplier(ArmorZone.Legs)));
        Assert.Equal(new PlayerHit(ArcDamageType.Explosive, 3, ArmorZone.Head, 2), zones.CapsuleHit(ArcDamageType.Explosive, 3, 0.99));

        ArcWeapon gun = ArcWeaponsTests.Gun;
        Assert.Equal(new PlayerHit(ArcDamageType.Blunt, 4, ArmorZone.Body), zones.ArcWeaponHit(gun, 0.5));
        Assert.Equal(new PlayerHit(ArcDamageType.Blunt, 4, ArmorZone.Legs, 0.75), zones.ArcWeaponHit(gun, 0.1));
        Assert.Null(zones.ArcWeaponHit(gun with { Damage = new ArcAttackDamage(ArcDamageType.Blunt, 0) }, 0.5));

        // A zone whose bones have no modifier takes the default one.
        PlayerHitZones plain = new(s_rules, new SyntheticGameData().Build().PlayerHealth with { BoneModifiers = [], DefaultDamageMultiplier = 1.5 });
        Assert.Equal(1.5, plain.ZoneMultiplier(ArmorZone.Head));
    }

    [Fact]
    public void A_shot_takes_the_guns_critical_multiplier_on_a_critical_bone_and_the_bones_own_elsewhere()
    {
        PlayerHealthDefinition health = new SyntheticGameData().Build().PlayerHealth;
        string head = health.BoneModifiers.Single(bone => bone.Critical).Bone;
        PlayerHitZones zones = new(s_rules, health);
        FirearmDefinition gun = SyntheticFirearms.Ferro with { Damage = SyntheticFirearms.Ferro.Damage with { CriticalMultiplier = 2.5 } };
        ShotDamage shot = FirearmStats.Of(gun, 0, []).Damage;

        Assert.Equal(new PlayerHit(ArcDamageType.Blunt, 40, zones.BoneZone(head), 2.5, 0.5), zones.ShotHit(shot, head, 0.5));
        Assert.Equal(new PlayerHit(ArcDamageType.Blunt, 40, zones.BoneZone(NoBone), health.DefaultDamageMultiplier), zones.ShotHit(shot, NoBone, 1));
    }

    [Fact]
    public void An_anti_shield_shot_takes_more_from_the_shield_and_nothing_from_health_while_there_is_one()
    {
        PlayerHitZones zones = new(s_rules, new SyntheticGameData().Build().PlayerHealth);
        WeaponModifiers bonus = WeaponModifiers.None with { Stats = new Dictionary<WeaponStat, WeaponStatModifier> { [WeaponStat.PlayerArmorDamageBonus] = new(1.5, 1, 1) } };
        FirearmDefinition gun = SyntheticFirearms.Ferro with
        {
            Damage = SyntheticFirearms.Ferro.Damage with { SparesHealthWhileShielded = true },
            Upgrades = [bonus],
        };

        PlayerHit hit = zones.ShotHit(FirearmStats.Of(gun, 0, []).Damage, NoBone, 1);

        Assert.Equal([new PlayerDamagePart(ArcDamageType.Blunt, 40), new PlayerDamagePart(ArcDamageType.ArmorOnly, 60)], hit.Damage);
        Assert.True(hit.NoHealthDamageWhileArmored);
    }

    [RealDataFact]
    public void A_wasp_bullet_on_the_body_of_a_player_with_a_light_shield_takes_the_shield_and_health_as_the_game_does()
    {
        GameDataSet data = RealGameData.Data;
        PlayerHitZones zones = new(s_rules, data.PlayerHealth);
        ArcWeapon rifle = Assert.Single(data.ArcWeapons.ByClass[Arcs.Wasp.Class.Class].Weapons);
        ShieldDefinition light = data.Items.Shields.Single(shield => shield.MaxArmorHealth.Equals(40));
        PlayerShield shield = new(40, 40, light.DamageMitigationPerPlate, PlayerShield.CoverageOf(light.ArmorZones), light.DurabilityLossFromArmorDamage);

        PlayerDamageOutcome outcome = Damage(zones.ArcWeaponHit(rifle, 0.5)!, shield, 100);

        Assert.Equal((2.5, 1.5, 37.5), (outcome.RawDamage, Math.Round(outcome.HealthDealt, 9), outcome.CurrentShieldHealth));
        Assert.Equal(0.0125, outcome.DurabilityLost, Precision);
        Assert.Equal((2.0, 0.75), (zones.ZoneMultiplier(ArmorZone.Head), zones.ZoneMultiplier(ArmorZone.Legs)));
    }

    private static PlayerHit Hit(ArmorZone? zone, ArcDamageType type = ArcDamageType.Blunt) => new(type, WaspBullet, zone);

    private static Dictionary<ArcDamageType, double> Resist(ArcDamageType type, double resistance) => new() { [type] = resistance };

    private static PlayerDamageOutcome Damage(PlayerHit hit, PlayerShield shield, double health) => PlayerDamageCalculator.Damage(s_rules, hit, shield, health);
}
