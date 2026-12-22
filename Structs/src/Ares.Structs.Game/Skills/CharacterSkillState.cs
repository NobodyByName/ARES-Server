namespace Ares.Structs.Game.Skills;

/// <summary>
/// The skill node's variable on the pawn's blackboard (<c>PendulumSkillNodeData</c>): the skills a character has, by their
/// numbers in the <see cref="CharacterSkillRegistry"/>. The client reads its own and other characters' skills from it.
/// </summary>
public static class CharacterSkillState
{
    /// <summary>Descriptor of the variable.</summary>
    public const int DescriptorId = 83;

    /// <summary>Field holding the skills that are on or off, one bit per skill (<see cref="CharacterSkillRegistry.Switched"/>).</summary>
    public const int SwitchedField = 1;

    /// <summary>
    /// Field holding the level of the first skill with a value per level (<see cref="CharacterSkillRegistry.Levelable"/>); the
    /// other levels follow, <see cref="CharacterSkillRegistry.Capacity"/> in all.
    /// </summary>
    public const int FirstLevelField = 2;
}
