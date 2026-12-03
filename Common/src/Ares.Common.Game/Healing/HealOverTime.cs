namespace Ares.Common.Game.Healing;

/// <summary>
/// A heal over time (<c>UHealOverTimeEffectByCaller</c>): <see cref="Executions"/> equal heals, the first when it is
/// applied and then one every <see cref="HealingRules.HealOverTimePeriod"/> seconds. Elapsed time counts from the
/// application; a caller that remembers how many executions it applied can advance by any time step and catch up.
/// The heal is removed early once the raider's health is full (<c>Status.Health.Full</c>).
/// </summary>
/// <param name="Executions">Number of heals, application included.</param>
/// <param name="PerExecution">Health restored by each heal.</param>
/// <param name="TargetValue">Health the raider is shown heading for (<c>OngoingHealOverTimeTargetValue</c>).</param>
public readonly record struct HealOverTime(int Executions, double PerExecution, double TargetValue)
{
    /// <summary>Seconds the effect lasts (<c>GameplayEffect.SetByCaller.Duration</c>): a tenth of a period past the last heal.</summary>
    public double Duration => (Executions - 1 + 0.1) * HealingRules.HealOverTimePeriod;

    /// <summary>Health restored by all the heals together.</summary>
    public double Total => Executions * PerExecution;

    /// <summary>How many heals are due once <paramref name="elapsedSeconds"/> have passed since the application.</summary>
    public int ExecutionsDueBy(double elapsedSeconds)
    {
        return HealingRules.StepsDueBy(elapsedSeconds, 0, HealingRules.HealOverTimePeriod, Executions);
    }
}
