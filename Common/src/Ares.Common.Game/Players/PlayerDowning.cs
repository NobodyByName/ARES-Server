using Ares.Structs.Game.Characters;

namespace Ares.Common.Game.Players;

/// <summary>
/// When a raider goes down, and what they are revived with, without keeping any state. A raider goes down when lethal
/// damage takes their health to 0 or below: the health stops at 0 and the downed health starts at its maximum (less the
/// hit's damage beyond the health taken when <see cref="PlayerDownedSettings.CarryExcessDamage"/> is set). While damage
/// is not lethal the health floor keeps raiders up. From there <see cref="PlayerDownedState"/> runs the downed health.
/// </summary>
public static class PlayerDowning
{
    /// <summary>
    /// The smallest reviving speed multiplier that shortens a revive; below it a revive takes
    /// <see cref="SlowestReviveFactor"/> times its base time.
    /// </summary>
    public const double MinReviveSpeedMultiplier = 1e-4;

    /// <summary>How many times its base time a revive takes when the reviver's speed multiplier is below <see cref="MinReviveSpeedMultiplier"/>.</summary>
    public const double SlowestReviveFactor = 100;

    /// <summary>What a hit on a raider who is up does to their life state.</summary>
    /// <param name="rules">The player damage rules: raiders go down only when damage is lethal.</param>
    /// <param name="settings">The downed rules the game files do not hold.</param>
    /// <param name="maxDbnoHealth">The raider's maximum downed health (<see cref="PlayerHealthDefinition.MaxDbnoHealth"/>).</param>
    /// <param name="outcome">The hit's outcome from <see cref="PlayerDamageCalculator.Damage"/>.</param>
    /// <returns>Whether the raider goes down, and with what downed health.</returns>
    public static PlayerDowningOutcome Hit(PlayerDamageRules rules, PlayerDownedSettings settings, double maxDbnoHealth, PlayerDamageOutcome outcome)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(outcome);
        if (!rules.Lethal || !(outcome.PreviousHealth > 0) || outcome.CurrentHealth > 0 || !(outcome.HealthDamage > 0))
        {
            return new PlayerDowningOutcome(false, outcome.CurrentHealth, 0, 0);
        }

        double excess = Math.Max(0, outcome.HealthDamage - outcome.PreviousHealth);
        double start = maxDbnoHealth * PlayerDownedDefaults.StartingDbnoHealthFraction;
        double carried = settings.CarryExcessDamage ? Math.Min(excess, start) : 0;
        return new PlayerDowningOutcome(true, 0, start - carried, excess);
    }

    /// <summary>Seconds a revive takes for a reviver with <paramref name="speedMultiplier"/> (<c>RevivingSpeedMultiplier</c>).</summary>
    /// <param name="timeToRevive">The base time (<see cref="PlayerDownedDefinition.TimeToReviveFromDbno"/>).</param>
    /// <param name="speedMultiplier">The reviver's speed multiplier; 1 without a skill that changes it.</param>
    /// <returns>The revive's hold time in seconds.</returns>
    public static double ReviveSeconds(double timeToRevive, double speedMultiplier = 1) =>
        timeToRevive * (speedMultiplier >= MinReviveSpeedMultiplier ? 1 / speedMultiplier : SlowestReviveFactor);

    /// <summary>The health a revived raider gets up with (<see cref="PlayerDownedDefaults.ReviveWithHealth"/>), at most their maximum.</summary>
    /// <param name="maxHealth">The raider's maximum health.</param>
    /// <returns>The health.</returns>
    public static double ReviveHealth(double maxHealth) => Math.Min(maxHealth, PlayerDownedDefaults.ReviveWithHealth);
}

/// <summary>What a hit does to a raider's life state (see <see cref="PlayerDowning.Hit"/>).</summary>
/// <param name="Downed">Whether the raider goes down.</param>
/// <param name="Health">The raider's health after the hit (0 when they go down).</param>
/// <param name="DbnoHealth">The downed health they go down with; 0 when they stay up, and 0 when the carried damage kills them.</param>
/// <param name="ExcessDamage">The hit's health damage beyond the health it took (dropped unless carried).</param>
public sealed record PlayerDowningOutcome(bool Downed, double Health, double DbnoHealth, double ExcessDamage)
{
    /// <summary>Whether the raider goes down already dead (the carried damage took all the downed health).</summary>
    public bool DiesOnDowning => Downed && DbnoHealth <= 0;
}
