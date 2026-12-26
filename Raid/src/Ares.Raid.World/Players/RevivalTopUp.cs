using Ares.Common.Game.Players;

namespace Ares.Raid.World.Players;

/// <summary>
/// Applies the healing top-up and cloud trigger when a character is revived (the augment skill Cloud of Renewal,
/// <c>DA_CharacterSkill_RevivalTopUp</c>).
/// <para>
/// Note: <c>GE_CharacterSkill_RevivalTopUp</c> exports no healing amount, radius, or duration modifiers in game data, so
/// the values come from <c>content/augment-skills.json</c>.
/// </para>
/// <para>Not thread-safe: the raid's game loop owns it.</para>
/// </summary>
public sealed class RevivalTopUp
{
    private bool _triggered;

    /// <summary>Starts listening for revives on <paramref name="vitals"/>.</summary>
    /// <param name="vitals">The character's vitals.</param>
    /// <param name="rules">Bonus health, duration, and radius from content.</param>
    public RevivalTopUp(PlayerVitals vitals, RevivalTopUpRules rules)
    {
        ArgumentNullException.ThrowIfNull(vitals);
        ArgumentNullException.ThrowIfNull(rules);
        TopUpHealth = rules.Health;
        DurationSeconds = rules.DurationSeconds;
        Radius = rules.Radius;
        vitals.Revived += () =>
        {
            if (TopUpHealth > 0)
            {
                vitals.Heal(TopUpHealth);
            }

            _triggered = true;
        };
    }

    /// <summary>Bonus health restored on revive.</summary>
    private double TopUpHealth { get; }

    /// <summary>Duration of the healing cloud in seconds.</summary>
    public double DurationSeconds { get; }

    /// <summary>Radius of the healing cloud in world centimetres.</summary>
    public double Radius { get; }

    /// <summary>Takes the pending cloud trigger since the last call.</summary>
    /// <returns>True when a revive triggered the healing cloud since the last call.</returns>
    public bool Take()
    {
        bool triggered = _triggered;
        _triggered = false;
        return triggered;
    }
}
