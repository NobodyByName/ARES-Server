namespace Ares.Structs.Game;

public static partial class GameNames
{
    /// <summary>Gameplay tags of crafting, salvaging and repairing during a raid, by tag name.</summary>
    public static class FieldWorkTags
    {
        /// <summary>The tag a character has while it crafts: animation graphs play the crafting animation only then.</summary>
        public const string Crafting = "Ability.Craft.FieldCraft";

        /// <summary>The skill that opens the crafting screen during a raid (In-Round Crafting).</summary>
        public const string UnlockCrafting = "CharacterSkillEffect.UnlockFieldCraft";

        /// <summary>The skill that adds recipes to it (Traveling Tinkerer).</summary>
        public const string BonusRecipes = "CharacterSkillEffect.BonusFieldCraftRecipes";

        /// <summary>The skill that adds more of them (Nomadic Crafting).</summary>
        public const string SuperCrafting = "CharacterSkillEffect.SuperFieldCrafting";

        /// <summary>The skill that makes salvaging give all that recycling does (Road Warrior).</summary>
        public const string ExpertScavenging = "CharacterSkillEffect.ExpertScavenging";

        /// <summary>The skill that lets a raider repair items during a raid (Field Repair).</summary>
        public const string FieldRepair = "CharacterSkillEffect.FieldRepair";
    }
}
