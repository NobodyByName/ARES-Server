using Ares.Structs.Game.Scripts;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// The class defaults of the healing item scripts (<c>UItemBase</c>, <c>UDualUseItem</c>, <c>UHealingDualUseItem</c>,
/// <c>UShieldRepairItem</c>, <c>UIntegratedShieldRepairItem</c>, <c>UDefibItem</c>, <c>UIntegratedDefibItem</c>, the
/// <c>FArmorOverTimeConfig</c> struct and <c>UItemDataAsset</c>) that a healing item takes where its class default
/// object or data asset sets none of them. Members a derived script class changes are named after that class.
/// </summary>
public static class HealingItemDefaults
{
    /// <summary><c>UItemBase.bInfiniteUses</c>.</summary>
    public const bool InfiniteUses = false;

    /// <summary><c>bInfiniteUses</c> of the integrated items (<c>UIntegratedShieldRepairItem</c>, <c>UIntegratedDefibItem</c>).</summary>
    public const bool IntegratedInfiniteUses = true;

    /// <summary><c>UItemBase.bWalkOnPrimaryUse</c>.</summary>
    public const bool WalkOnPrimaryUse = false;

    /// <summary><c>bWalkOnPrimaryUse</c> of <c>UShieldRepairItem</c>.</summary>
    public const bool ShieldRepairWalkOnPrimaryUse = true;

    /// <summary><c>UItemBase.bBlockSprintDuringPrimaryUse</c>.</summary>
    public const bool BlockSprintDuringPrimaryUse = true;

    /// <summary><c>UDualUseItem.HoldDuration</c>, in seconds.</summary>
    public const double HoldDuration = 0;

    /// <summary><c>HoldDuration</c> of <c>UShieldRepairItem</c>, in seconds.</summary>
    public const double ShieldRepairHoldDuration = 5;

    /// <summary><c>UDefibItem.HoldDuration</c>, in seconds.</summary>
    public const double DefibHoldDuration = 1;

    /// <summary><c>UseDistance</c> of <c>UDualUseItem</c> and <c>UDefibItem</c>, in centimetres.</summary>
    public const double UseDistance = 300;

    /// <summary><c>UDualUseItem.bStopWhenAtMax</c>.</summary>
    public const bool StopWhenAtMax = true;

    /// <summary><c>UDualUseItem.bBlockUseWhileStaminaRegenBlockedByForrestRun</c>.</summary>
    public const bool BlockUseWhileStaminaRechargeBlocked = false;

    /// <summary><c>UHealingDualUseItem.Healing</c>.</summary>
    public const double Healing = 10;

    /// <summary><c>UHealingDualUseItem.bOverTime</c>.</summary>
    public const bool OverTime = false;

    /// <summary><c>UHealingDualUseItem.Duration</c>, in seconds.</summary>
    public const double Duration = 4;

    /// <summary><c>UHealingDualUseItem.bBlockUseWhenBeingHealedOverTime</c>.</summary>
    public const bool BlockUseWhenBeingHealedOverTime = false;

    /// <summary>Seconds between two heals of a heal over time (<c>UHealOverTimeEffectByCaller</c> <c>Period</c>).</summary>
    public const double HealOverTimePeriod = 1;

    /// <summary><c>Effect</c> of <c>UHealingDualUseItem</c>: the heal over time effect class.</summary>
    public const string HealingEffectClass = ScriptTypeSchemas.ScriptPackage + "HealOverTimeEffectByCaller";

    /// <summary><c>UShieldRepairItem.ArmorToRepair</c>.</summary>
    public const double ArmorToRepair = 50;

    /// <summary><c>UShieldRepairItem.bRepairOverTime</c>.</summary>
    public const bool RepairOverTime = false;

    /// <summary><c>FArmorOverTimeConfig.ArmorPerSecond</c>.</summary>
    public const double ArmorPerSecond = 2;

    /// <summary><c>FArmorOverTimeConfig.ReceivePeriod</c>, in seconds.</summary>
    public const double ReceivePeriod = 1;

    /// <summary><c>FArmorOverTimeConfig.InitialExtraDelay</c>, in seconds.</summary>
    public const double InitialExtraDelay = 1;

    /// <summary><c>UIntegratedShieldRepairItem.Cooldown</c>, in seconds.</summary>
    public const double IntegratedShieldRepairCooldown = 120;

    /// <summary><c>UDefibItem.ReviveWithHealth</c>.</summary>
    public const double ReviveWithHealth = 50;

    /// <summary><c>UIntegratedDefibItem.Cooldown</c>, in seconds.</summary>
    public const double IntegratedDefibCooldown = 240;

    /// <summary><c>FinishUseEffectSource</c> of <c>UDualUseItem</c> and <c>UDefibItem</c>.</summary>
    public const ItemUseEffectPositionSource FinishUseEffectSource = ItemUseEffectPositionSource.Character;

    /// <summary><c>UItemDataAsset.bConsumedOnUse</c>.</summary>
    public const bool ConsumedOnUse = false;

    /// <summary><c>UItemDataAsset.bEnablesPrediction</c>.</summary>
    public const bool EnablesPrediction = false;
}
