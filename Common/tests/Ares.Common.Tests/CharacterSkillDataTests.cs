using System.Text.Json;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Skills;

namespace Ares.Common.Tests;

/// <summary>
/// The character skill table: its JSON form and checks on made-up data, and the extracted skills
/// (<see cref="RealGameData.DirectoryVariable"/>).
/// </summary>
public sealed class CharacterSkillDataTests
{
    [Fact]
    public void Skills_read_back_from_their_json()
    {
        foreach (CharacterSkillDefinition skill in SyntheticSkills.All)
        {
            string json = JsonSerializer.Serialize(skill, GameDataJsonContext.Default.CharacterSkillDefinition);
            CharacterSkillDefinition read = JsonSerializer.Deserialize(json, GameDataJsonContext.Default.CharacterSkillDefinition)!;

            Assert.Equal(json, JsonSerializer.Serialize(read, GameDataJsonContext.Default.CharacterSkillDefinition));
            Assert.Equal((skill.LevelTag, skill.IsLevelable), (read.LevelTag, read.IsLevelable));
        }
    }

    [Fact]
    public void A_skill_is_found_by_its_asset_id()
    {
        CharacterSkillCatalog skills = new SyntheticGameData().Build().Skills;

        Assert.Same(SyntheticSkills.Strength, skills.Find(SyntheticSkills.Strength.AssetId));
        Assert.Null(skills.Find(1));
        Assert.Equal(1, skills.Registry.IndexOf(SyntheticSkills.Strength));
    }

    [Theory]
    [InlineData("asset id")]
    [InlineData("highest level")]
    [InlineData("missing level value")]
    [InlineData("level value")]
    [InlineData("category")]
    [InlineData("duration")]
    [InlineData("name")]
    public void Skills_with_unusable_values_are_refused(string fault)
    {
        CharacterSkillDefinition skill = SyntheticSkills.Strength;
        CharacterSkillDefinition broken = fault switch
        {
            "asset id" => skill with { AssetId = 0 },
            "highest level" => skill with { MaxLevel = 0 },
            "missing level value" => skill with { MaxLevel = 4 },
            "level value" => skill with { LevelValues = [1, 2, double.NaN] },
            "category" => skill with { Category = (CharacterSkillCategory)9 },
            "duration" => skill with { Effect = skill.Effect with { DurationPolicy = GameplayEffectDurationPolicy.Instant } },
            _ => skill with { Name = SyntheticSkills.Landing.Name },
        };

        GameDataException error = Assert.Throws<GameDataException>(
            () => new SyntheticGameData().With(content => content with { CharacterSkills = [SyntheticSkills.Landing, broken] }).Build());

        Assert.Contains(GameTables.CharacterSkills, error.Message, StringComparison.Ordinal);
    }

    [RealDataFact]
    public void The_extracted_carried_weight_skill_adds_its_level_value_to_the_highest_weight()
    {
        CharacterSkillDefinition skill = Assert.Single(RealGameData.Data.Skills.All, skill => skill.Name == "DA_CharacterSkill_CarryWeightIncrease_OctTree");

        Assert.Equal(("Broad Shoulders", CharacterSkillCategory.Conditioning, 5), (skill.DisplayName, skill.Category, skill.MaxLevel));
        Assert.Equal([2, 4, 6, 8, 10], skill.LevelValues);
        GameplayEffectModifier modifier = Assert.Single(skill.Effect.Modifiers);
        Assert.Equal(("MaxWeight", GameplayModifierOperation.AddBase, GameplayMagnitudeKind.SetByCaller), (modifier.Attribute, modifier.Operation, modifier.MagnitudeKind));
    }

    [RealDataFact]
    public void The_extracted_skills_fit_the_skill_state_and_give_one_tag_or_a_value_each()
    {
        CharacterSkillCatalog skills = RealGameData.Data.Skills;

        Assert.Equal((114, 32, 34), (skills.All.Length, skills.Registry.Levelable.Length, skills.Registry.Switched.Length));
        Assert.All(skills.Registry.Switched, skill => Assert.Single(skill.Effect.GrantedTags));
        Assert.Equal(skills.Registry.Levelable.Length, skills.Registry.Levelable.Select(skill => skill.LevelTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(2, skills.Registry.IndexOf(Assert.Single(skills.All, skill => skill.Name == "DA_CharacterSkill_CarryWeightIncrease_OctTree")));
    }
}
