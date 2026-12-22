using System.Collections.Immutable;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Skills;

namespace Ares.Common.Testing;

/// <summary>The made-up character skills of <see cref="SyntheticGameData"/>, one of each way a skill acts.</summary>
public static class SyntheticSkills
{
    /// <summary>A skill of three levels whose effect adds its value to the raider's highest carried weight.</summary>
    public static readonly CharacterSkillDefinition Strength = Levels("DA_CharacterSkill_Synthetic_Strength", 9_100_001, CharacterSkillCategory.Conditioning, [3, 5, 8],
        new GameplayEffectModifier("MaxWeight", GameplayModifierOperation.AddBase, GameplayMagnitudeKind.SetByCaller, 0, 0, 0, null, GameplayAttributeSource.Source, false));

    /// <summary>A skill of two levels game code reads the value of.</summary>
    public static readonly CharacterSkillDefinition Landing = Levels("DA_CharacterSkill_Synthetic_Landing", 9_100_002, CharacterSkillCategory.Mobility, [0.9, 0.7]);

    /// <summary>A skill that is on or off and grants a tag.</summary>
    public static readonly CharacterSkillDefinition Whistle = new("DA_CharacterSkill_Synthetic_Whistle", 9_100_003, "Whistle", CharacterSkillCategory.Survival, 1, 2,
        Effect("Whistle", [], ["Synthetic.Skill.Whistle"]), null, []);

    /// <summary>A skill of the first skill tree, which a client of the revamped tree leaves out.</summary>
    public static readonly CharacterSkillDefinition Retired = new("DA_CharacterSkill_Synthetic_Retired", 9_100_004, "Retired", CharacterSkillCategory.Survival, 1,
        CharacterSkillAssets.FirstTreeVersion, Effect("Retired", [], ["Synthetic.Skill.Retired"]), null, []);

    /// <summary>Every made-up skill, ordered by name.</summary>
    public static ImmutableArray<CharacterSkillDefinition> All { get; } = [Landing, Retired, Strength, Whistle];

    private static CharacterSkillDefinition Levels(string name, long assetId, CharacterSkillCategory category, double[] values, params GameplayEffectModifier[] modifiers)
    {
        string shortName = name[(name.LastIndexOf('_') + 1)..];
        return new CharacterSkillDefinition(name, assetId, shortName, category, values.Length, 2, Effect(shortName, modifiers, []), $"Synthetic.SkillData.{shortName}", values);
    }

    private static GameplayEffectDefinition Effect(string name, GameplayEffectModifier[] modifiers, string[] grantedTags) =>
        new($"/Game/Synthetic/Skills/GE_{name}.GE_{name}_C", GameplayEffectDurationPolicy.Infinite, null, 0, false, GameplayPeriodInhibitionPolicy.NeverReset, modifiers,
            [CharacterSkillAssets.EffectTag], grantedTags, [], [], []);
}
