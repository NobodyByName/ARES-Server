using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Structs.Game.Replication;

namespace Ares.Raid.World.Players;

/// <summary>The carried weight and the carrying limit as the character attribute set holds them.</summary>
/// <param name="Weight">Carried weight.</param>
/// <param name="MaxWeight">Carrying limit, skills included.</param>
/// <param name="BaseMaxWeight">Carrying limit without the skills: the attribute's base value.</param>
public readonly record struct WeightAttributes(float Weight, float MaxWeight, float BaseMaxWeight)
{
    /// <summary>The inventory's weight and the character's limit; float precision, so noise in the summed weight changes nothing.</summary>
    /// <param name="inventory">The inventory, whose augment sets the limit's base value.</param>
    /// <param name="skills">The character's skills.</param>
    /// <returns>The attributes.</returns>
    public static WeightAttributes Of(RaidInventory inventory, CharacterSkills skills)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        ArgumentNullException.ThrowIfNull(skills);
        return new WeightAttributes((float)inventory.Weight, (float)skills.Attribute(PropertyNames.MaxWeight, inventory.MaxWeight), (float)inventory.MaxWeight);
    }
}

/// <summary>The character's stamina as the character attribute set holds it.</summary>
/// <param name="Stamina">Stamina.</param>
/// <param name="MaxStamina">Maximum stamina.</param>
/// <param name="RechargeRate">Stamina the character's stance and locomotion recharge per second, before its load slows it.</param>
public readonly record struct StaminaAttributes(float Stamina, float MaxStamina, float RechargeRate)
{
    /// <summary>The values an attribute set is created with, which a creation leaves out.</summary>
    public static StaminaAttributes Default { get; } = Of(StaminaState.Full(StaminaProfile.Default));

    /// <summary>The simulated stamina's values.</summary>
    /// <param name="state">The character's stamina.</param>
    /// <returns>The attributes.</returns>
    public static StaminaAttributes Of(StaminaState state) => new(state.Stamina, state.Maximum, state.RechargeRate);
}

/// <summary>The character's health as the character attribute set holds it.</summary>
/// <param name="Health">Health.</param>
/// <param name="MaxHealth">Maximum health.</param>
/// <param name="DbnoHealth">Health while downed.</param>
/// <param name="DbnoMaxHealth">Maximum health while downed.</param>
public readonly record struct HealthAttributes(float Health, float MaxHealth, float DbnoHealth, float DbnoMaxHealth)
{
    /// <summary>The vitals' health values, at float precision.</summary>
    /// <param name="vitals">The vitals.</param>
    /// <returns>The attributes.</returns>
    public static HealthAttributes Of(PlayerVitals vitals)
    {
        ArgumentNullException.ThrowIfNull(vitals);
        return new HealthAttributes((float)vitals.Health, (float)vitals.MaxHealth, (float)vitals.DbnoHealth, (float)vitals.DbnoMaxHealth);
    }
}
