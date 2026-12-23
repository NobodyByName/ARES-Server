using Ares.Raid.World.Movement;
using Ares.Structs.Game;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Replication;

namespace Ares.Raid.World.Players;

/// <summary>What a player's skills make of their character, for the systems that run it. A skill the player does not have leaves its value at the default.</summary>
internal static class SkilledCharacter
{
    /// <summary>The character's stamina.</summary>
    /// <param name="skills">The player's skills.</param>
    /// <returns>The profile, without the load the character carries.</returns>
    public static StaminaProfile Stamina(CharacterSkills skills)
    {
        ArgumentNullException.ThrowIfNull(skills);
        StaminaProfile unskilled = StaminaProfile.Default;
        return unskilled with
        {
            Maximum = skills.Has(GameNames.SkillTags.IncreasedMaxStamina) ? (float)StaminaParameters.IncreasedMaximumStamina : unskilled.Maximum,
            RechargeWeightBuffer = (float)skills.Attribute(PropertyNames.StaminaRechargeWeightBuffer, unskilled.RechargeWeightBuffer),
            TraversalCostMultiplier = skills.Value(GameNames.SkillTags.TraversalStaminaCost) ?? unskilled.TraversalCostMultiplier,
            DodgeRollCostMultiplier = skills.Value(GameNames.SkillTags.DodgeRollStaminaCost) ?? unskilled.DodgeRollCostMultiplier,
            FreeVaults = skills.Has(GameNames.SkillTags.StaminaFreeVault),
            ExhaustedExitThreshold = skills.Value(GameNames.SkillTags.ExhaustedStateExitThreshold) ?? unskilled.ExhaustedExitThreshold,
            ExhaustedVaultsDisabled = skills.Has(GameNames.SkillTags.DisableExhaustedVault),
        };
    }
}
