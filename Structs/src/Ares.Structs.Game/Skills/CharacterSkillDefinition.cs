using Ares.Structs.Game.Characters;

namespace Ares.Structs.Game.Skills;

/// <summary>What a character skill belongs to (<c>ECharacterSkillCategory</c>): a branch of the skill tree, or an augment.</summary>
public enum CharacterSkillCategory : byte
{
    /// <summary>The conditioning branch.</summary>
    Conditioning = 0,

    /// <summary>The mobility branch.</summary>
    Mobility = 1,

    /// <summary>The survival branch.</summary>
    Survival = 2,

    /// <summary>A skill an augment grants its wearer.</summary>
    Augment = 3,
}

/// <summary>
/// A character skill (<c>UCharacterSkillDataAsset</c>) and the gameplay effect it gives a raider who has it. A skill acts
/// through any of three things: the effect's attribute modifiers, the tag the effect grants, and a value per level game
/// code reads by <see cref="LevelTag"/>.
/// </summary>
/// <param name="Name">Asset name, for example <c>DA_CharacterSkill_CarryWeightIncrease_OctTree</c>.</param>
/// <param name="AssetId">The skill's asset id: the inventory item whose amount is the skill's level.</param>
/// <param name="DisplayName">The skill's name in the menu (English); null for a skill the menu does not name.</param>
/// <param name="Category">The branch the skill belongs to (<c>SkillCategory</c>).</param>
/// <param name="MaxLevel">Highest level of the skill (<c>MaxLevel</c>).</param>
/// <param name="TreeVersion">
/// The skill tree the skill belongs to (<c>BelongsToSkillTreeVersion</c>): 1 the first tree, 2 the revamped one; any other
/// value belongs to neither and is always available (skills augments grant).
/// </param>
/// <param name="Effect">The gameplay effect of the skill (<c>GameplayEffect</c>).</param>
/// <param name="LevelTag">
/// The tag game code reads a levelable skill's value by (<c>LevelableGameplayValue</c>); null for a skill without levels'
/// values, which is on or off.
/// </param>
/// <param name="LevelValues">
/// The value of each level of a levelable skill (<c>ValuePerLevelData</c>), level 1 first; empty for a skill that is on or off.
/// </param>
public sealed record CharacterSkillDefinition(
    string Name,
    long AssetId,
    string? DisplayName,
    CharacterSkillCategory Category,
    int MaxLevel,
    int TreeVersion,
    GameplayEffectDefinition Effect,
    string? LevelTag,
    IReadOnlyList<double> LevelValues)
{
    /// <summary>Whether the skill has a value per level (<c>ULevelableSkillGameplayEffect</c>) rather than being on or off.</summary>
    public bool IsLevelable => LevelTag is not null;

    /// <summary>
    /// The value of a levelable skill at <paramref name="level"/>, or null when the skill has none for it
    /// (<c>ULevelableSkillGameplayEffect::GetGameplayValueAtLevel</c>).
    /// </summary>
    public double? ValueAt(int level) => level > 0 && level <= LevelValues.Count ? LevelValues[level - 1] : null;
}
