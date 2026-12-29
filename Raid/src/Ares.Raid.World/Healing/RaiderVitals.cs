namespace Ares.Raid.World.Healing;

/// <summary>What the healing rules read of a raider: health, shield, stamina and the healing already running on them.</summary>
/// <param name="Health">Current health (<c>Health</c>).</param>
/// <param name="MaxHealth">Maximum health (<c>MaxHealth</c>).</param>
/// <param name="IsDowned">Whether the raider is downed (<c>GameplayEffect.DBNOStatus</c>).</param>
/// <param name="ShieldHealth">Charge of the equipped shield (<c>Armor.Health</c>); 0 without a shield.</param>
/// <param name="ShieldMax">Maximum charge of the equipped shield (<c>CurrentMaxArmor</c>); 0 without a shield.</param>
/// <param name="HealOverTimeRunning">Whether a heal over time is running (<c>GameplayEffect.HealingOverTime</c>).</param>
/// <param name="ShieldRepairRunning">Whether a shield repair over time is running (<c>RepairOverTimeState.bIsActive</c>).</param>
public readonly record struct RaiderVitals(
    double Health,
    double MaxHealth,
    bool IsDowned,
    double ShieldHealth,
    double ShieldMax,
    bool HealOverTimeRunning,
    bool ShieldRepairRunning)
{
    /// <summary>Whether a shield is equipped: one with a positive maximum charge.</summary>
    public bool HasShield => ShieldMax > 0;

    /// <summary>Current stamina (<c>Stamina</c>); 0 when it is not known.</summary>
    public double Stamina { get; init; }

    /// <summary>Maximum stamina (<c>MaxStamina</c>); null when it is not known.</summary>
    public double? MaxStamina { get; init; }

    /// <summary>Whether a run on fumes, this one or the last, keeps the stamina from recharging.</summary>
    public bool StaminaRechargeBlocked { get; init; }
}
