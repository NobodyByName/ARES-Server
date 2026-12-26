namespace Ares.Raid.World.Healing;

/// <summary>Why a healing item cannot be used on a raider (<see cref="HealingRules.CanUse"/>).</summary>
public enum HealingRefusal
{
    /// <summary>The use is allowed.</summary>
    None,

    /// <summary>An item with infinite uses is still recharging after its last use (<c>Cooldown</c>).</summary>
    OnCooldown,

    /// <summary>The raider is downed and the item does not work on downed raiders (<c>bBlockUseWhenDbno</c>).</summary>
    Downed,

    /// <summary>A revive item needs a downed raider.</summary>
    NotDowned,

    /// <summary>The raider is at full health, or full stamina, and the item stops at the maximum (<c>bStopWhenAtMax</c>).</summary>
    AtMax,

    /// <summary>A run on fumes keeps the raider's stamina from recharging and the item waits for that to end.</summary>
    StaminaRechargeBlocked,

    /// <summary>A heal over time is running and the item waits for it (<c>bBlockUseWhenBeingHealedOverTime</c>).</summary>
    HealingOverTime,

    /// <summary>A shield repair over time is running and the item repairs over time too.</summary>
    ShieldRepairRunning,

    /// <summary>The raider has no shield equipped.</summary>
    NoShield,

    /// <summary>The equipped shield is at full charge.</summary>
    ShieldFull,
}
