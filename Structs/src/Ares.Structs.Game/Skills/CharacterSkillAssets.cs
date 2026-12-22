namespace Ares.Structs.Game.Skills;

/// <summary>The script classes and members cooked character skills are read by, and their script class defaults.</summary>
public static class CharacterSkillAssets
{
    /// <summary>Script path of <c>UCharacterSkillDataAsset</c>.</summary>
    public const string DataAssetClass = "/Script/Angelscript.CharacterSkillDataAsset";

    /// <summary>Script path of <c>UCharacterSkillGameplayEffect</c>: the effect of a skill that is on or off.</summary>
    public const string EffectClass = "/Script/Angelscript.CharacterSkillGameplayEffect";

    /// <summary>Script path of <c>ULevelableSkillGameplayEffect</c>: the effect of a skill with a value per level.</summary>
    public const string LevelableEffectClass = "/Script/Angelscript.LevelableSkillGameplayEffect";

    /// <summary>Script path of <c>UUICharacterSkillMetaDataItem</c>: a skill's name and description in the menu.</summary>
    public const string MetaDataItemClass = "/Script/Angelscript.UICharacterSkillMetaDataItem";

    /// <summary>Tag every skill effect has (<c>UCharacterSkillGameplayEffect</c> adds it to its asset tags).</summary>
    public const string EffectTag = "CharacterSkillEffect";

    /// <summary><c>UCharacterSkillDataAsset.MaxLevel</c>.</summary>
    public const int DefaultMaxLevel = 1;

    /// <summary><c>UCharacterSkillDataAsset.BelongsToSkillTreeVersion</c> of the skills of the first skill tree; also the class default.</summary>
    public const int FirstTreeVersion = 1;
}
