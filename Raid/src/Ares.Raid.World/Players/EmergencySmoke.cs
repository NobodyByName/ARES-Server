using Ares.Common.Game.Players;

namespace Ares.Raid.World.Players;

/// <summary>
/// Tracks when a character's shield break triggers a protective smoke cloud (the augment skill Emergency Smoke,
/// <c>DA_CharacterSkill_EmergencySmoke</c>).
/// <para>
/// Note: <c>GE_CharacterSkill_EmergencySmoke</c> exports no cooldown, radius, or duration modifiers in game data, so the
/// values come from <c>content/augment-skills.json</c>. Smoke cloud actor spawning/replication is tracked as a world event
/// without applying toxic gas damage.
/// </para>
/// <para>Not thread-safe: the raid's game loop owns it.</para>
/// </summary>
public sealed class EmergencySmoke
{
    private double _readyAt = double.NegativeInfinity;
    private bool _triggered;

    /// <summary>Starts with emergency smoke ready.</summary>
    /// <param name="vitals">The character's vitals.</param>
    /// <param name="rules">Cooldown, duration, and radius from content.</param>
    public EmergencySmoke(PlayerVitals vitals, EmergencySmokeRules rules)
    {
        ArgumentNullException.ThrowIfNull(vitals);
        ArgumentNullException.ThrowIfNull(rules);
        DurationSeconds = rules.DurationSeconds;
        Radius = rules.Radius;
        vitals.Damaged += outcome =>
        {
            if (!outcome.ShieldBroke || vitals.Time < _readyAt)
            {
                return;
            }

            _triggered = true;
            _readyAt = vitals.Time + rules.CooldownSeconds;
        };
    }

    /// <summary>Duration of the smoke cloud in seconds.</summary>
    public double DurationSeconds { get; }

    /// <summary>Radius of the smoke cloud in world centimetres.</summary>
    public double Radius { get; }

    /// <summary>Takes the pending smoke trigger since the last call.</summary>
    /// <returns>True when a shield break deployed smoke since the last call.</returns>
    public bool Take()
    {
        bool triggered = _triggered;
        _triggered = false;
        return triggered;
    }
}
