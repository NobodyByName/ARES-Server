using Ares.Raid.World.Movement;
using Ares.Structs.Game;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Replication;

namespace Ares.Raid.World.Players;

/// <summary>What a player's skills make of their character, for the systems that run it. A skill the player does not have leaves its value at the default.</summary>
public static class SkilledCharacter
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

    /// <summary>How the character moves.</summary>
    /// <param name="skills">The player's skills.</param>
    /// <returns>The movement skills.</returns>
    public static MovementSkills Movement(CharacterSkills skills)
    {
        ArgumentNullException.ThrowIfNull(skills);
        MovementSkills none = MovementSkills.None;
        return none with
        {
            CrouchSpeedMultiplier = skills.Value(GameNames.SkillTags.CrouchMovementSpeed) ?? none.CrouchSpeedMultiplier,
            EncumberedSprinting = skills.Has(GameNames.SkillTags.EncumberedSprinting),
            EncumberedMoveSpeedMultiplier = skills.Value(GameNames.SkillTags.EncumberedMoveSpeed) ?? none.EncumberedMoveSpeedMultiplier,
            SprintBurstSeconds = skills.Value(GameNames.SkillTags.SprintBoostDuration) ?? none.SprintBurstSeconds,
            SlideFrictionMultiplier = skills.Value(GameNames.SkillTags.SlideFriction) ?? none.SlideFrictionMultiplier,
            ClimbSpeedMultiplier = skills.Value(GameNames.SkillTags.ClimbSpeed) ?? none.ClimbSpeedMultiplier,
            CrawlSpeedMultiplier = skills.Value(GameNames.SkillTags.DownedMovementSpeed) ?? none.CrawlSpeedMultiplier,
            QuickRoll = skills.Has(GameNames.SkillTags.NinjaRoll),
            RecoveryRollHeightAddend = skills.Value(GameNames.SkillTags.RecoveryRollHeight) ?? none.RecoveryRollHeightAddend,
            FastLandingRecovery = skills.Has(GameNames.SkillTags.FallRecoveryDuration),
        };
    }

    /// <summary>What falls do to the character.</summary>
    /// <param name="skills">The player's skills.</param>
    /// <returns>The fall damage modifiers.</returns>
    public static FallDamageModifiers Falls(CharacterSkills skills)
    {
        ArgumentNullException.ThrowIfNull(skills);
        FallDamageModifiers none = FallDamageModifiers.None;
        return none with { DamageMultiplier = skills.Value(GameNames.SkillTags.FallDamage) ?? none.DamageMultiplier };
    }
}
