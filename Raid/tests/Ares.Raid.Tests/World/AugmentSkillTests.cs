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
    [InlineData("DA_CharacterSkill_FullBodyTourniquet", 1582749621L, "CharacterSkillEffect.FullBodyTourniquet")]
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
}
