namespace Ares.Common.Game.Healing;

/// <summary>
/// A shield repair over time (<c>RepairOverTimeState</c>): after <see cref="InitialDelay"/> seconds, one step of
/// <see cref="StepAmount"/> every <see cref="ReceivePeriod"/> seconds until <see cref="Total"/> is received, the last
/// step taking only what is left. Elapsed time counts from the start of the repair; a caller that remembers how many
/// steps it applied can advance by any time step and catch up. The repair ends early once the shield is full.
/// </summary>
/// <param name="Total">Shield charge the repair restores in all (<c>TotalArmorToReceive</c>).</param>
/// <param name="StepAmount">Charge restored by a full step (<c>ArmorPerSecond</c> times <c>ReceivePeriod</c>).</param>
/// <param name="ReceivePeriod">Seconds between two steps (<c>ReceivePeriod</c>).</param>
/// <param name="InitialDelay">Extra seconds before the first period starts (<c>InitialExtraDelay</c>).</param>
/// <param name="TargetValue">Charge the shield is shown heading for (<c>ArmorHealTargetValue</c>).</param>
public readonly record struct ShieldRepair(double Total, double StepAmount, double ReceivePeriod, double InitialDelay, double TargetValue)
{
    /// <summary>Number of steps the whole repair takes.</summary>
    public int Steps => StepAmount > 0 ? (int)Math.Ceiling(Total / StepAmount) : 0;

    /// <summary>How many steps are due once <paramref name="elapsedSeconds"/> have passed since the start.</summary>
    public int StepsDueBy(double elapsedSeconds)
    {
        return HealingRules.StepsDueBy(elapsedSeconds, InitialDelay + ReceivePeriod, ReceivePeriod, Steps);
    }

    /// <summary>Charge restored by the first <paramref name="steps"/> steps.</summary>
    public double AmountAfter(int steps)
    {
        return Math.Min(Total, Math.Max(0, steps) * StepAmount);
    }
}
