using Ares.GameDataExtract.Characters;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Skills;

namespace Ares.GameDataExtract.Tests;

/// <summary>How a skill data asset's stored members, its effect and the script defaults make a character skill.</summary>
public sealed class CharacterSkillReaderTests
{
    private const string EffectPath = "/Game/Skills/GE_Climb.GE_Climb_C";

    private static readonly GameplayEffectDefinition s_effect =
        new(EffectPath, GameplayEffectDurationPolicy.Infinite, null, 0, false, GameplayPeriodInhibitionPolicy.NeverReset, [], [], [], [], [], []);

    [Fact]
    public void Members_a_data_asset_does_not_store_take_the_script_defaults()
    {
        CharacterSkillDefinition skill = CharacterSkillReader.Definition("DA_Climb", 7, null, Block([]), s_effect, (null, []));

        Assert.Equal((CharacterSkillCategory.Conditioning, CharacterSkillAssets.DefaultMaxLevel, CharacterSkillAssets.FirstTreeVersion), (skill.Category, skill.MaxLevel, skill.TreeVersion));
        Assert.False(skill.IsLevelable);
    }

    [Fact]
    public void Stored_members_override_the_defaults()
    {
        PropertyBag values = Block(new Dictionary<string, object> { ["SkillCategory"] = (byte)CharacterSkillCategory.Mobility, ["MaxLevel"] = 5, ["BelongsToSkillTreeVersion"] = 2 });

        CharacterSkillDefinition skill = CharacterSkillReader.Definition("DA_Climb", 7, "Climber", values, s_effect, ("SkillData.Climb", [1.5]));

        Assert.Equal(("DA_Climb", 7L, "Climber"), (skill.Name, skill.AssetId, skill.DisplayName));
        Assert.Equal((CharacterSkillCategory.Mobility, 5, 2), (skill.Category, skill.MaxLevel, skill.TreeVersion));
        Assert.Equal(1.5, skill.ValueAt(1));
    }

    [Fact]
    public void An_unknown_category_is_refused() =>
        Assert.Throws<InvalidDataException>(() => CharacterSkillReader.Definition("DA_Climb", 7, null, Block(new Dictionary<string, object> { ["SkillCategory"] = (byte)4 }), s_effect, (null, [])));

    [Fact]
    public void A_levelable_effect_gives_its_tag_and_a_value_per_level()
    {
        PropertyBag values = Block(new Dictionary<string, object>
        {
            ["LevelableGameplayValue"] = Tag("SkillData.Climb"),
            ["ValuePerLevelData"] = new object[] { 1.25f, 1.5f },
            ["Modifiers"] = new object[] { SetByCaller("SkillData.Climb") },
        });

        (string? tag, IReadOnlyList<double> levels) = CharacterSkillReader.Levels(EffectPath, true, values);

        Assert.Equal("SkillData.Climb", tag);
        Assert.Equal([1.25, 1.5], levels);
    }

    [Fact]
    public void A_skill_that_is_on_or_off_has_no_tag_and_no_values()
    {
        (string? tag, IReadOnlyList<double> levels) = CharacterSkillReader.Levels(EffectPath, false, Block([]));

        Assert.Null(tag);
        Assert.Empty(levels);
    }

    [Fact]
    public void A_levelable_effect_without_a_tag_or_with_a_magnitude_set_by_another_tag_is_refused()
    {
        PropertyBag other = Block(new Dictionary<string, object> { ["LevelableGameplayValue"] = Tag("SkillData.Climb"), ["Modifiers"] = new object[] { SetByCaller("SkillData.Other") } });

        Assert.Throws<InvalidDataException>(() => CharacterSkillReader.Levels(EffectPath, true, Block([])));
        Assert.Throws<InvalidDataException>(() => CharacterSkillReader.Levels(EffectPath, true, other));
        Assert.Throws<InvalidDataException>(() => CharacterSkillReader.Levels(EffectPath, false, Block(new Dictionary<string, object> { ["Modifiers"] = new object[] { SetByCaller("SkillData.Climb") } })));
    }

    private static PropertyBag SetByCaller(string tag) => Block(new Dictionary<string, object>
    {
        ["ModifierMagnitude"] = Block(new Dictionary<string, object>
        {
            ["MagnitudeCalculationType"] = (byte)GameplayMagnitudeKind.SetByCaller,
            ["SetByCallerMagnitude"] = Block(new Dictionary<string, object> { ["DataTag"] = Tag(tag) }),
        }),
    });

    private static PropertyBag Tag(string name) => new(EngineStructs.GameplayTag, new Dictionary<string, object> { ["TagName"] = name });

    private static PropertyBag Block(Dictionary<string, object> values) => new(new StructSchema(CookedPackage.NoneName, []), values);
}
