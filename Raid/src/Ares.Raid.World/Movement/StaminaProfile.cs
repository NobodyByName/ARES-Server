using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Movement;

/// <summary>
/// What a character's attributes and skill values make of its stamina: the limits, the recharge, the costs and the
/// exhausted state. The defaults are those of a new character; skills, augments and items change them for a player
/// through <see cref="Players.RaidPlayer.Stamina"/>.
/// </summary>
public sealed record StaminaProfile
{
    /// <summary>The attributes of a new character.</summary>
    public static StaminaProfile Default { get; } = new();

    /// <summary>Attribute <c>MaxStamina</c>; a character starts a raid with it full.</summary>
    public float Maximum { get; init; } = (float)StaminaParameters.MaximumStamina;

    /// <summary>Carried weight above the carrying limit (attributes <c>Weight</c> and <c>MaxWeight</c>); 0 below it.</summary>
    public float ExcessWeight { get; init; }

    /// <summary>Attribute <c>MaxWeight</c>: the carrying limit.</summary>
    public float CarryingLimit { get; init; } = (float)StaminaParameters.StartingMaximumWeight;

    /// <summary>
    /// Attribute <c>StaminaRechargeWeightBuffer</c>: the recharge stops at an excess weight of the carrying limit plus this
    /// buffer.
    /// </summary>
    public float RechargeWeightBuffer { get; init; } = (float)StaminaParameters.StartingRechargeWeightBuffer;

    /// <summary>Share of the recharge the load leaves: all of it up to the carrying limit, then evenly less with the excess weight.</summary>
    public float RechargeShare
    {
        get
        {
            float limit = CarryingLimit + RechargeWeightBuffer;
            return ExcessWeight <= 0 ? 1 : ExcessWeight >= limit ? 0 : 1 - (ExcessWeight / limit);
        }
    }

    /// <summary>Skill value <c>StaminaRegenRateMultiplier</c>, times the ones for healing or critical health while they apply.</summary>
    public double RechargeMultiplier { get; init; } = 1;

    /// <summary>Skill value <c>CrouchedStaminaRegenMultiplier</c>.</summary>
    public double CrouchedRechargeMultiplier { get; init; } = 1;

    /// <summary>Skill effect <c>WalkingRegeneratesMoreStamina</c>: walking recharges as standing still does, and walking to aim as walking does.</summary>
    public bool WalkingRechargesMore { get; init; }

    /// <summary>Skill value <c>TraversalStaminaCostMultiplier</c>: scales sprinting, jumping, vaulting and sprinting up a ladder.</summary>
    public double TraversalCostMultiplier { get; init; } = 1;

    /// <summary>Skill value <c>DodgeRollStaminaCostMultiplier</c>.</summary>
    public double DodgeRollCostMultiplier { get; init; } = 1;

    /// <summary>Skill value <c>MeleeStaminaCostMultiplier</c>: scales the attacks of a melee item.</summary>
    public double MeleeCostMultiplier { get; init; } = 1;

    /// <summary>Tag <c>GameplayEffect.StaminaFreeVault</c>: vaults cost nothing.</summary>
    public bool FreeVaults { get; init; }

    /// <summary>Tag <c>Attribute.Stamina.BlockDrain</c>: nothing costs stamina; a sprint still stops the recharge.</summary>
    public bool CostsBlocked { get; init; }

    /// <summary>Skill value <c>ExhaustedStateExitThreshold</c>: the stamina that ends the exhausted state.</summary>
    public double ExhaustedExitThreshold { get; init; } = StaminaParameters.ExhaustedStateExitThreshold;

    /// <summary>Tag <c>GameplayEffect.DisableExhaustedVault</c>: an exhausted character vaults as a rested one.</summary>
    public bool ExhaustedVaultsDisabled { get; init; }

    /// <summary>Skill effect <c>RunForrest</c>: a sprint goes on for free with next to no stamina left (<see cref="StaminaState.Fumes"/>).</summary>
    public bool RunsOnFumes { get; init; }
}
