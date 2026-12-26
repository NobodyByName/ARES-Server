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
    [InlineData("DA_CharacterSkill_Quickdraw", -1803869487L, "CharacterSkillEffect.Quickdraw")]
    [InlineData("DA_CharacterSkill_AntiTickField", 888005088L, "CharacterSkillEffect.AutomaticTickDetach")]
    [InlineData("DA_CharacterSkill_EmergencyADDS", 1105715491L, "CharacterSkillEffect.ArmorBreakAdrenalineShot")]
    [InlineData("DA_CharacterSkill_EmergencySmoke", -726496223L, "CharacterSkillEffect.EmergencySmoke")]
    [InlineData("DA_CharacterSkill_MobileRepair", -1383736721L, "CharacterSkillEffect.MobileRepair")]
    [InlineData("DA_CharacterSkill_RevivalTopUp", 157122774L, "CharacterSkillEffect.RevivalTopUp")]
    public void Switched_augment_skills_load_with_expected_tags_and_remain_unapplied(string name, long assetId, string grantedTag)
    {
        CharacterSkillDefinition? skill = TestGameData.Data.Skills.Find(assetId);
        Assert.NotNull(skill);
        Assert.Equal(name, skill.Name);
        Assert.Null(skill.LevelTag);
        Assert.Equal([grantedTag], skill.Effect.GrantedTags);
        Assert.False(TestGameData.Raid.Skills.Contains(skill));
    }

    [Fact]
    public void Health_regeneration_of_an_augment_goes_on_to_full_health()
    {
        double[] clock = [Start];
        PlayerVitals vitals = new(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage with { Lethal = true },
            new RaidInventory(TestGameData.Items, InventoryTests.StandardLoadout()), TestGameData.Data.PlayerDowned, PlayerDownedSettings.Default, () => clock[0]);
        HealthRegeneration regeneration = new(vitals, 2, AugmentHealthRegeneration.PeriodSeconds, vitals.MaxHealth);
        double full = vitals.MaxHealth;

        vitals.ApplyDamage(new PlayerHit(ArcDamageType.ArmorBypass, 5, ArmorZone.Body));
        regeneration.Advance(Start + Quiet - 0.01);
        Assert.Equal((full - 5, false), (vitals.Health, regeneration.IsRunning));

        regeneration.Advance(Start + Quiet);
        Assert.Equal((full - 3, true), (vitals.Health, regeneration.IsRunning));
        regeneration.Advance(Start + Quiet + AugmentHealthRegeneration.PeriodSeconds - 0.01);
        Assert.Equal((full - 3, true), (vitals.Health, regeneration.IsRunning));
        regeneration.Advance(Start + Quiet + AugmentHealthRegeneration.PeriodSeconds);
        Assert.Equal((full - 1, true), (vitals.Health, regeneration.IsRunning));
        regeneration.Advance(Start + Quiet + (2 * AugmentHealthRegeneration.PeriodSeconds));
        Assert.Equal((full, false), (vitals.Health, regeneration.IsRunning));
    }

    // Of two augment skills the better one counts; Back On Your Feet works on its own next to it.
    [Theory]
    [InlineData(new[] { GameNames.SkillTags.HealthRegenerationBasic }, 1.0)]
    [InlineData(new[] { GameNames.SkillTags.HealthRegenerationAdvanced }, 2.0)]
    [InlineData(new[] { GameNames.SkillTags.HealthRegenerationBasic, GameNames.SkillTags.HealthRegenerationAdvanced }, 2.0)]
    [InlineData(new[] { GameNames.SkillTags.HealthRegeneration, GameNames.SkillTags.HealthRegenerationAdvanced }, 3.0)]
    public void Raid_gives_health_back_at_the_rate_of_the_skills(string[] skillTags, double expectedRate)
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
        double ceiling = vitals.DbnoMaxHealth * FullBodyTourniquet.HealToFraction;

        Assert.True(vitals.Down());
        // Drop DBNO health well below 75% (past downing immunity).
        clock[0] = Start + 10;
        vitals.ApplyDamage(new PlayerHit(ArcDamageType.ArmorBypass, vitals.DbnoMaxHealth - 50, ArmorZone.Body));
        double lowHp = vitals.DbnoHealth;
        Assert.True(lowHp < ceiling);

        regen.Advance(clock[0]);
        Assert.True(regen.IsRunning);

        // One period later: healed by 1 HP, bleed-out paused.
        clock[0] += FullBodyTourniquet.PeriodSeconds;
        vitals.Advance(clock[0]);
        regen.Advance(clock[0]);
        Assert.Equal(lowHp + FullBodyTourniquet.HealthPerSecond, vitals.DbnoHealth, 6);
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
        Assert.Equal(hpAfterCrawl + FullBodyTourniquet.HealthPerSecond, vitals.DbnoHealth, 6);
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
        const long AttachedId = 1693686894L; // DA_CharacterSkill_HealthRegen1
        const long ExistingId = -468568924L; // DA_CharacterSkill_HealthRegen2

        Dictionary<long, AugmentDefinition> augments = new()
        {
            [augment.AssetId] = augment with { AttachedSkillAssetIds = [AttachedId, ExistingId] },
        };

        PlayerLoadout loadout = InventoryTests.StandardLoadout(augmentAssetId: augment.AssetId) with
        {
            Skills = [new SkillRank(ExistingId, 1)],
        };
        IReadOnlyList<SkillRank> combined = RaidPlayer.CombineSkills(loadout, TestGameData.Items.Definitions, augments);

        Assert.Equal(2, combined.Count);
        Assert.Contains(new SkillRank(ExistingId, 1), combined);
        Assert.Contains(new SkillRank(AttachedId, 1), combined);

        PlayerLoadout noAugment = InventoryTests.StandardLoadout() with { Skills = [new SkillRank(ExistingId, 1)] };
        Assert.Same(noAugment.Skills, RaidPlayer.CombineSkills(noAugment, TestGameData.Items.Definitions, augments));
    }
}
