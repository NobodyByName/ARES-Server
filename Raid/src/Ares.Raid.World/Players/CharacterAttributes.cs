using Ares.Raid.World.Inventory;

namespace Ares.Raid.World.Players;

/// <summary>The carried weight and the carrying limit as the character attribute set holds them.</summary>
/// <param name="Weight">Carried weight.</param>
/// <param name="MaxWeight">Carrying limit.</param>
public readonly record struct WeightAttributes(float Weight, float MaxWeight)
{
    /// <summary>The inventory's weight and limit; float precision, so noise in the summed weight changes nothing.</summary>
    /// <param name="inventory">The inventory.</param>
    /// <returns>The attributes.</returns>
    public static WeightAttributes Of(RaidInventory inventory)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        return new WeightAttributes((float)inventory.Weight, (float)inventory.MaxWeight);
    }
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
