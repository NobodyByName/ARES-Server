using Ares.Common.Game.Inventory;
using Ares.Common.Game.Players;
using Ares.Common.Game.Skills;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Skills;

namespace Ares.Raid.Tests.World;

/// <summary>The character skills that come with augments, verified against the extracted game data.</summary>
public sealed class AugmentSkillTests
{
    private const double Start = 10;
    private const double Quiet = CriticalHealthRegeneration.CooldownAfterDamageSeconds;

    [Theory]
    [InlineData("DA_CharacterSkill_HealthRegen1", 1693686894L, GameNames.SkillTags.HealthRegenerationBasic, 1.0)]
    [InlineData("DA_CharacterSkill_HealthRegen2", -468568924L, GameNames.SkillTags.HealthRegenerationAdvanced, 2.0)]
    public void Levelable_augment_health_regen_skills_load_and_are_applied(string name, long assetId, string levelTag, double expectedValue)
    {
        CharacterSkillDefinition? skill = TestGameData.Data.Skills.Find(assetId);
        Assert.NotNull(skill);
        Assert.Equal(name, skill.Name);
        Assert.Equal(levelTag, skill.LevelTag);
        Assert.Equal([expectedValue], skill.LevelValues);
        Assert.Contains(levelTag, AppliedSkills.Tags);
        Assert.True(TestGameData.Raid.Skills.Contains(skill));
    }

    [Theory]
    [InlineData("DA_CharacterSkill_Quickdraw", -1803869487L, GameNames.SkillTags.Quickdraw)]
    [InlineData("DA_CharacterSkill_EmergencySmoke", -726496223L, GameNames.SkillTags.EmergencySmoke)]
    [InlineData("DA_CharacterSkill_MobileRepair", -1383736721L, GameNames.SkillTags.MobileRepair)]
    [InlineData("DA_CharacterSkill_RevivalTopUp", 157122774L, GameNames.SkillTags.RevivalTopUp)]
    public void Switched_augment_skills_load_with_expected_tags_and_are_applied(string name, long assetId, string grantedTag)
    {
        CharacterSkillDefinition? skill = TestGameData.Data.Skills.Find(assetId);
        Assert.NotNull(skill);
        Assert.Equal(name, skill.Name);
        Assert.Null(skill.LevelTag);
        Assert.Equal([grantedTag], skill.Effect.GrantedTags);
        Assert.Contains(grantedTag, AppliedSkills.Tags);
        Assert.True(TestGameData.Raid.Skills.Contains(skill));
    }

    [Fact]
    public void Health_regeneration_uses_custom_rate_and_stops_at_ceiling()
    {
        double[] clock = [Start];
        PlayerVitals vitals = new(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage with { Lethal = true },
            new RaidInventory(TestGameData.Items, InventoryTests.StandardLoadout()), TestGameData.Data.PlayerDowned, PlayerDownedSettings.Default, () => clock[0]);
        HealthRegeneration regeneration = new(vitals, healthPerPeriod: 2);

        vitals.ApplyDamage(new PlayerHit(ArcDamageType.ArmorBypass, vitals.MaxHealth - 35, ArmorZone.Body));
        regeneration.Advance(Start + Quiet - 0.01);
        Assert.Equal((35, false), (vitals.Health, regeneration.IsRunning));

        regeneration.Advance(Start + Quiet);
        Assert.Equal((37, true), (vitals.Health, regeneration.IsRunning));
        regeneration.Advance(Start + Quiet + 1);
        Assert.Equal((39, true), (vitals.Health, regeneration.IsRunning));
        regeneration.Advance(Start + Quiet + 2);
        Assert.Equal((41, false), (vitals.Health, regeneration.IsRunning));
    }

    [Theory]
    [InlineData(new[] { GameNames.SkillTags.HealthRegenerationBasic }, 1.0)]
    [InlineData(new[] { GameNames.SkillTags.HealthRegenerationAdvanced }, 2.0)]
    [InlineData(new[] { GameNames.SkillTags.HealthRegenerationBasic, GameNames.SkillTags.HealthRegenerationAdvanced }, 2.0)]
    [InlineData(new[] { GameNames.SkillTags.HealthRegeneration, GameNames.SkillTags.HealthRegenerationAdvanced }, 2.0)]
    public void Raid_uses_the_highest_health_regeneration_rate_without_stacking(string[] skillTags, double expectedRate)
    {
        SkillRank[] skills = [.. skillTags.Select(tag => PlayerSkillTests.Highest(PlayerSkillTests.Skill(tag)))];
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout() with { Skills = skills });
        session.Possess();
        (_, double at) = session.Settle(30, 100);

        double full = session.Member.Vitals.Health;
        session.Raid.Tick(at);
        session.Member.Vitals.ApplyDamage(new PlayerHit(ArcDamageType.ArmorBypass, full - 20, ArmorZone.Body));
        Assert.Equal(20, session.Member.Vitals.Health, 6);

        session.Raid.Tick(at + Quiet - 0.1);
        Assert.Equal(20, session.Member.Vitals.Health, 6);
        session.Raid.Tick(at + Quiet + 0.01);
        Assert.Equal(20 + expectedRate, session.Member.Vitals.Health, 6);
    }

    [Fact]
    public void Emergency_tourniquet_skill_loads_and_is_applied()
    {
        CharacterSkillDefinition? skill = TestGameData.Data.Skills.Find(1582749621L);
        Assert.NotNull(skill);
        Assert.Equal("DA_CharacterSkill_FullBodyTourniquet", skill.Name);
        Assert.Null(skill.LevelTag);
        Assert.Equal([GameNames.SkillTags.FullBodyTourniquet], skill.Effect.GrantedTags);
        Assert.Contains(GameNames.SkillTags.FullBodyTourniquet, AppliedSkills.Tags);
        Assert.True(TestGameData.Raid.Skills.Contains(skill));
    }

    [Fact]
    public void Downed_regeneration_heals_stationary_player_to_75_percent_ceiling_without_reviving()
    {
        double[] clock = [Start];
        PlayerVitals vitals = new(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage with { Lethal = true },
            new RaidInventory(TestGameData.Items, InventoryTests.StandardLoadout()), TestGameData.Data.PlayerDowned, PlayerDownedSettings.Default, () => clock[0]);
        DownedHealthRegeneration regen = new(vitals);
        double ceiling = vitals.DbnoMaxHealth * DownedHealthRegeneration.CeilingFraction;

        Assert.True(vitals.Down());
        // Drop DBNO health well below 75% (past downing immunity).
        clock[0] = Start + 10;
        vitals.ApplyDamage(new PlayerHit(ArcDamageType.ArmorBypass, vitals.DbnoMaxHealth - 50, ArmorZone.Body));
        double lowHp = vitals.DbnoHealth;
        Assert.True(lowHp < ceiling);

        regen.Advance(clock[0]);
        Assert.True(regen.IsRunning);

        // One period later: healed by 1 HP, bleed-out paused.
        clock[0] += DownedHealthRegeneration.DefaultPeriodSeconds;
        vitals.Advance(clock[0]);
        regen.Advance(clock[0]);
        Assert.Equal(lowHp + DownedHealthRegeneration.DefaultHealthPerPeriod, vitals.DbnoHealth, 6);
        Assert.True(vitals.IsDbno);

        // Advance far past the time needed to reach 75%.
        clock[0] += 200;
        vitals.Advance(clock[0]);
        regen.Advance(clock[0]);
        Assert.Equal(ceiling, vitals.DbnoHealth, 6);
        Assert.True(vitals.IsDbno);
        Assert.Equal(0, vitals.Health);
        Assert.False(regen.IsRunning);
    }

    [Fact]
    public void Downed_regeneration_pauses_while_crawling_and_resumes_when_stationary()
    {
        double[] clock = [Start];
        PlayerVitals vitals = new(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage with { Lethal = true },
            new RaidInventory(TestGameData.Items, InventoryTests.StandardLoadout()), TestGameData.Data.PlayerDowned, PlayerDownedSettings.Default, () => clock[0]);
        DownedHealthRegeneration regen = new(vitals);

        Assert.True(vitals.Down());
        clock[0] = Start + 10;
        vitals.ApplyDamage(new PlayerHit(ArcDamageType.ArmorBypass, vitals.DbnoMaxHealth - 60, ArmorZone.Body));
        double startHp = vitals.DbnoHealth;

        regen.Advance(clock[0]);
        Assert.True(regen.IsRunning);

        // Start crawling: regen stops and bleed resumes.
        vitals.SetCrawling(true);
        clock[0] += 2;
        vitals.Advance(clock[0]);
        regen.Advance(clock[0]);
        Assert.False(regen.IsRunning);
        Assert.True(vitals.DbnoHealth < startHp);

        // Stop crawling: regen resumes and heals up.
        double hpAfterCrawl = vitals.DbnoHealth;
        vitals.SetCrawling(false);
        regen.Advance(clock[0]);
        Assert.True(regen.IsRunning);
        clock[0] += 1;
        vitals.Advance(clock[0]);
        regen.Advance(clock[0]);
        Assert.Equal(hpAfterCrawl + DownedHealthRegeneration.DefaultHealthPerPeriod, vitals.DbnoHealth, 6);
    }

    [Fact]
    public void Downed_regeneration_does_not_trigger_when_alive_or_dead()
    {
        double[] clock = [Start];
        PlayerVitals vitals = new(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage with { Lethal = true },
            new RaidInventory(TestGameData.Items, InventoryTests.StandardLoadout()), TestGameData.Data.PlayerDowned, PlayerDownedSettings.Default, () => clock[0]);
        DownedHealthRegeneration regen = new(vitals);

        regen.Advance(clock[0]);
        Assert.False(regen.IsRunning);

        Assert.True(vitals.Kill());
        clock[0] += 5;
        regen.Advance(clock[0]);
        Assert.False(regen.IsRunning);
        Assert.True(vitals.IsDead);
        Assert.Equal(0, vitals.DbnoHealth);
    }

    [Fact]
    public void Raid_applies_downed_regeneration_only_when_skill_is_equipped()
    {
        ScriptedPlayer withoutSkill = new(loadout: InventoryTests.StandardLoadout());
        withoutSkill.Possess();
        Assert.Null(withoutSkill.Member.DownedRegeneration);

        SkillRank[] skills = [PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.FullBodyTourniquet))];
        ScriptedPlayer withSkill = new(loadout: InventoryTests.StandardLoadout() with { Skills = skills });
        withSkill.Possess();
        Assert.NotNull(withSkill.Member.DownedRegeneration);
    }

    [Fact]
    public void CombineSkills_adds_attached_augment_skills_without_duplicating_tree_skills()
    {
        AugmentDefinition augment = TestGameData.Data.Items.Augments[0];
        long attachedId = 1693686894L; // DA_CharacterSkill_HealthRegen1
        long existingId = -468568924L; // DA_CharacterSkill_HealthRegen2

        Dictionary<long, AugmentDefinition> augments = new()
        {
            [augment.AssetId] = augment with { AttachedSkillAssetIds = [attachedId, existingId] },
        };

        PlayerLoadout loadout = InventoryTests.StandardLoadout(augmentAssetId: augment.AssetId) with
        {
            Skills = [new SkillRank(existingId, 1)],
        };
        IReadOnlyList<SkillRank> combined = RaidPlayer.CombineSkills(loadout, TestGameData.Items.Definitions, augments);

        Assert.Equal(2, combined.Count);
        Assert.Contains(new SkillRank(existingId, 1), combined);
        Assert.Contains(new SkillRank(attachedId, 1), combined);

        PlayerLoadout noAugment = InventoryTests.StandardLoadout() with { Skills = [new SkillRank(existingId, 1)] };
        Assert.Same(noAugment.Skills, RaidPlayer.CombineSkills(noAugment, TestGameData.Items.Definitions, augments));
    }

    [Fact]
    public void Anti_tick_field_skill_loads_and_is_applied()
    {
        CharacterSkillDefinition? skill = TestGameData.Data.Skills.Find(888005088L);
        Assert.NotNull(skill);
        Assert.Equal("DA_CharacterSkill_AntiTickField", skill.Name);
        Assert.Null(skill.LevelTag);
        Assert.Equal([GameNames.SkillTags.AutomaticTickDetach], skill.Effect.GrantedTags);
        Assert.Contains(GameNames.SkillTags.AutomaticTickDetach, AppliedSkills.Tags);
        Assert.True(TestGameData.Raid.Skills.Contains(skill));
    }

    [Fact]
    public void Anti_tick_field_detaches_grabbers_after_delay_and_grants_release_immunity()
    {
        double[] clock = [Start];
        PlayerVitals vitals = new(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage with { Lethal = true },
            new RaidInventory(TestGameData.Items, InventoryTests.StandardLoadout()), TestGameData.Data.PlayerDowned, PlayerDownedSettings.Default, () => clock[0]);
        PlayerGrabs grabs = new(vitals, TestGameData.Raid.AugmentSkills.AntiTickDetachDelaySeconds);

        Assert.True(grabs.Grab(1, Start));
        Assert.True(grabs.Grab(2, Start + 0.1));
        Assert.Equal(GrabbedPhase.Held, grabs.PhaseAt(Start + 0.1));

        grabs.Advance(Start + TestGameData.Raid.AugmentSkills.AntiTickDetachDelaySeconds - 0.01);
        Assert.Equal(GrabbedPhase.Held, grabs.PhaseAt(Start + TestGameData.Raid.AugmentSkills.AntiTickDetachDelaySeconds - 0.01));

        double detachAt = Start + TestGameData.Raid.AugmentSkills.AntiTickDetachDelaySeconds;
        grabs.Advance(detachAt);
        Assert.Equal(GrabbedPhase.Released, grabs.PhaseAt(detachAt));
        Assert.False(grabs.HeldBy(1));
        Assert.False(grabs.HeldBy(2));
        Assert.False(grabs.Grab(3, detachAt + 0.1));
    }

    [Fact]
    public void Grabs_do_not_auto_detach_without_anti_tick_field()
    {
        PlayerVitals vitals = new(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage with { Lethal = true },
            new RaidInventory(TestGameData.Items, InventoryTests.StandardLoadout()), TestGameData.Data.PlayerDowned, PlayerDownedSettings.Default, () => Start);
        PlayerGrabs grabs = new(vitals);

        Assert.True(grabs.Grab(1, Start));
        grabs.Advance(Start + 10);
        Assert.Equal(GrabbedPhase.Held, grabs.PhaseAt(Start + 10));
        Assert.True(grabs.HeldBy(1));
    }

    [Fact]
    public void Raid_applies_anti_tick_field_only_when_skill_is_equipped()
    {
        ScriptedPlayer withoutSkill = new(loadout: InventoryTests.StandardLoadout());
        withoutSkill.Possess();
        (_, double atWithout) = withoutSkill.Settle(30, 100);
        double worldAtWithout = withoutSkill.Raid.WorldSeconds(atWithout);
        Assert.True(withoutSkill.Member.Grabs.Grab(1, worldAtWithout));
        withoutSkill.Raid.Tick(atWithout + TestGameData.Raid.AugmentSkills.AntiTickDetachDelaySeconds + 1);
        Assert.Equal(GrabbedPhase.Held, withoutSkill.Member.Grabs.PhaseAt(withoutSkill.Raid.WorldSeconds(atWithout + TestGameData.Raid.AugmentSkills.AntiTickDetachDelaySeconds + 1)));

        SkillRank[] skills = [PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.AutomaticTickDetach))];
        ScriptedPlayer withSkill = new(loadout: InventoryTests.StandardLoadout() with { Skills = skills });
        withSkill.Possess();
        (_, double atWith) = withSkill.Settle(30, 100);
        double worldAt = withSkill.Raid.WorldSeconds(atWith);
        Assert.True(withSkill.Member.Grabs.Grab(1, worldAt));
        withSkill.Raid.Tick(atWith + TestGameData.Raid.AugmentSkills.AntiTickDetachDelaySeconds + 0.05);
        Assert.NotEqual(GrabbedPhase.Held, withSkill.Member.Grabs.PhaseAt(withSkill.Raid.WorldSeconds(atWith + TestGameData.Raid.AugmentSkills.AntiTickDetachDelaySeconds + 0.05)));
    }

    [Fact]
    public void Emergency_adrenaline_skill_loads_and_is_applied()
    {
        CharacterSkillDefinition? skill = TestGameData.Data.Skills.Find(1105715491L);
        Assert.NotNull(skill);
        Assert.Equal("DA_CharacterSkill_EmergencyADDS", skill.Name);
        Assert.Null(skill.LevelTag);
        Assert.Equal([GameNames.SkillTags.ArmorBreakAdrenalineShot], skill.Effect.GrantedTags);
        Assert.Contains(GameNames.SkillTags.ArmorBreakAdrenalineShot, AppliedSkills.Tags);
        Assert.True(TestGameData.Raid.Skills.Contains(skill));
    }

    [Fact]
    public void Shield_break_boost_triggers_on_break_and_respects_cooldown()
    {
        double[] clock = [Start];
        PlayerVitals vitals = new(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage with { Lethal = true },
            new RaidInventory(TestGameData.Items, ShieldTests.WithShield()), TestGameData.Data.PlayerDowned, PlayerDownedSettings.Default, () => clock[0]);
        ShieldBreakStaminaBoost boost = new(vitals, TestGameData.Raid.AugmentSkills.EmergencyAdrenalineStamina);

        // Non-breaking hit does not trigger.
        PlayerDamageOutcome chip = vitals.ApplyDamage(new PlayerHit(ArcDamageType.Blunt, 1, ArmorZone.Body));
        Assert.False(chip.ShieldBroke);
        Assert.Equal(0, boost.Take());

        // First shield break fires boost and Take drains it.
        double fullShield = vitals.Shield.MaxHealth;
        PlayerDamageOutcome firstBreak = vitals.ApplyDamage(new PlayerHit(ArcDamageType.Blunt, fullShield, ArmorZone.Body));
        Assert.True(firstBreak.ShieldBroke);
        Assert.Equal((float)TestGameData.Raid.AugmentSkills.EmergencyAdrenalineStamina, boost.Take());
        Assert.Equal(0, boost.Take());

        // Second break during cooldown is ignored.
        vitals.Heal(vitals.MaxHealth);
        Assert.True(vitals.SetShieldHealth(fullShield));
        clock[0] = Start + ShieldBreakStaminaBoost.DefaultCooldownSeconds - 0.1;
        Assert.True(vitals.ApplyDamage(new PlayerHit(ArcDamageType.Blunt, fullShield, ArmorZone.Body)).ShieldBroke);
        Assert.Equal(0, boost.Take());

        // Break after cooldown fires again.
        vitals.Heal(vitals.MaxHealth);
        Assert.True(vitals.SetShieldHealth(fullShield));
        clock[0] = Start + ShieldBreakStaminaBoost.DefaultCooldownSeconds;
        Assert.True(vitals.ApplyDamage(new PlayerHit(ArcDamageType.Blunt, fullShield, ArmorZone.Body)).ShieldBroke);
        Assert.Equal((float)TestGameData.Raid.AugmentSkills.EmergencyAdrenalineStamina, boost.Take());
    }

    [Fact]
    public void Shield_break_boost_is_skipped_and_stays_ready_when_blocked()
    {
        double[] clock = [Start];
        bool[] fumes = [true];
        PlayerVitals vitals = new(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage with { Lethal = true },
            new RaidInventory(TestGameData.Items, ShieldTests.WithShield()), TestGameData.Data.PlayerDowned, PlayerDownedSettings.Default, () => clock[0]);
        ShieldBreakStaminaBoost boost = new(vitals, TestGameData.Raid.AugmentSkills.EmergencyAdrenalineStamina, blocked: () => fumes[0]);

        double fullShield = vitals.Shield.MaxHealth;
        Assert.True(vitals.ApplyDamage(new PlayerHit(ArcDamageType.Blunt, fullShield, ArmorZone.Body)).ShieldBroke);
        Assert.Equal(0, boost.Take());

        // Once unblocked, the very next break fires immediately without cooldown.
        fumes[0] = false;
        vitals.Heal(vitals.MaxHealth);
        Assert.True(vitals.SetShieldHealth(fullShield));
        clock[0] = Start + 1;
        Assert.True(vitals.ApplyDamage(new PlayerHit(ArcDamageType.Blunt, fullShield, ArmorZone.Body)).ShieldBroke);
        Assert.Equal((float)TestGameData.Raid.AugmentSkills.EmergencyAdrenalineStamina, boost.Take());
    }

    [Fact]
    public void Raid_applies_emergency_adrenaline_only_when_skill_is_equipped()
    {
        ScriptedPlayer withoutSkill = new(loadout: InventoryTests.StandardLoadout());
        withoutSkill.Possess();
        Assert.Null(withoutSkill.Member.ShieldBreakBoost);

        SkillRank[] skills = [PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.ArmorBreakAdrenalineShot))];
        ScriptedPlayer withSkill = new(loadout: InventoryTests.StandardLoadout() with { Skills = skills });
        withSkill.Possess();
        Assert.NotNull(withSkill.Member.ShieldBreakBoost);
    }

    [Fact]
    public void Quickdraw_applies_equip_time_multiplier_only_when_skill_is_equipped()
    {
        ScriptedPlayer withoutSkill = new(loadout: WeaponTests.WithWeapons());
        withoutSkill.Possess();
        Assert.Equal(1.0, withoutSkill.Member.Weapons.EquipTimeMultiplier);

        SkillRank[] skills = [PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.Quickdraw))];
        ScriptedPlayer withSkill = new(loadout: WeaponTests.WithWeapons() with { Skills = skills });
        withSkill.Possess();
        Assert.Equal(RaidWeapons.DefaultQuickdrawEquipMultiplier, withSkill.Member.Weapons.EquipTimeMultiplier);
    }

    [Fact]
    public void Mobile_repair_prevents_movement_cancel_only_when_skill_is_equipped()
    {
        ScriptedPlayer withoutSkill = new(loadout: ShieldTests.WithShield());
        withoutSkill.Possess();
        Assert.False(withoutSkill.Member.Healing.AllowMobileRepair);

        SkillRank[] skills = [PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.MobileRepair))];
        ScriptedPlayer withSkill = new(loadout: ShieldTests.WithShield() with { Skills = skills });
        withSkill.Possess();
        Assert.True(withSkill.Member.Healing.AllowMobileRepair);
        Assert.False(withSkill.Member.Healing.CancelShieldRepairOnMovement());
    }

    [Fact]
    public void Emergency_smoke_triggers_on_shield_break_with_cooldown()
    {
        double[] clock = [Start];
        PlayerVitals vitals = new(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage with { Lethal = true },
            new RaidInventory(TestGameData.Items, ShieldTests.WithShield()), TestGameData.Data.PlayerDowned, PlayerDownedSettings.Default, () => clock[0]);
        EmergencySmoke smoke = new(vitals, TestGameData.Raid.AugmentSkills.EmergencySmoke);

        double fullShield = vitals.Shield.MaxHealth;
        Assert.False(vitals.ApplyDamage(new PlayerHit(ArcDamageType.Blunt, 10, ArmorZone.Body)).ShieldBroke);
        Assert.False(smoke.Take());

        Assert.True(vitals.ApplyDamage(new PlayerHit(ArcDamageType.Blunt, fullShield, ArmorZone.Body)).ShieldBroke);
        Assert.True(smoke.Take());
        Assert.False(smoke.Take());

        // Still on cooldown.
        vitals.Heal(vitals.MaxHealth);
        Assert.True(vitals.SetShieldHealth(fullShield));
        clock[0] = Start + TestGameData.Raid.AugmentSkills.EmergencySmoke.CooldownSeconds - 1;
        Assert.True(vitals.ApplyDamage(new PlayerHit(ArcDamageType.Blunt, fullShield, ArmorZone.Body)).ShieldBroke);
        Assert.False(smoke.Take());

        // Off cooldown.
        vitals.Heal(vitals.MaxHealth);
        Assert.True(vitals.SetShieldHealth(fullShield));
        clock[0] = Start + TestGameData.Raid.AugmentSkills.EmergencySmoke.CooldownSeconds;
        Assert.True(vitals.ApplyDamage(new PlayerHit(ArcDamageType.Blunt, fullShield, ArmorZone.Body)).ShieldBroke);
        Assert.True(smoke.Take());
    }

    [Fact]
    public void Raid_applies_emergency_smoke_only_when_skill_is_equipped()
    {
        ScriptedPlayer withoutSkill = new(loadout: InventoryTests.StandardLoadout());
        withoutSkill.Possess();
        Assert.Null(withoutSkill.Member.EmergencySmoke);

        SkillRank[] skills = [PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.EmergencySmoke))];
        ScriptedPlayer withSkill = new(loadout: InventoryTests.StandardLoadout() with { Skills = skills });
        withSkill.Possess();
        Assert.NotNull(withSkill.Member.EmergencySmoke);
    }

    [Fact]
    public void Revival_top_up_heals_and_triggers_when_revived()
    {
        double[] clock = [Start];
        PlayerVitals vitals = new(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage with { Lethal = true },
            new RaidInventory(TestGameData.Items, InventoryTests.StandardLoadout()), TestGameData.Data.PlayerDowned, PlayerDownedSettings.Default, () => clock[0]);
        RevivalTopUp topUp = new(vitals, TestGameData.Raid.AugmentSkills.RevivalTopUp);

        Assert.False(vitals.Revive());
        Assert.False(topUp.Take());

        vitals.ApplyDamage(new PlayerHit(ArcDamageType.ArmorBypass, vitals.MaxHealth, ArmorZone.Body));
        Assert.True(vitals.IsDbno);
        Assert.True(vitals.Revive());
        Assert.True(topUp.Take());
        Assert.Equal(Math.Min(vitals.MaxHealth, PlayerDowning.ReviveHealth(vitals.MaxHealth) + TestGameData.Raid.AugmentSkills.RevivalTopUp.Health), vitals.Health, 6);
    }

    [Fact]
    public void Raid_applies_revival_top_up_only_when_skill_is_equipped()
    {
        ScriptedPlayer withoutSkill = new(loadout: InventoryTests.StandardLoadout());
        withoutSkill.Possess();
        Assert.Null(withoutSkill.Member.RevivalTopUp);

        SkillRank[] skills = [PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.RevivalTopUp))];
        ScriptedPlayer withSkill = new(loadout: InventoryTests.StandardLoadout() with { Skills = skills });
        withSkill.Possess();
        Assert.NotNull(withSkill.Member.RevivalTopUp);
    }
}
