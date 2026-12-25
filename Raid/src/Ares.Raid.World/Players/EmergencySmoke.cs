namespace Ares.Raid.World.Players;

/// <summary>
/// Tracks when a character's shield break triggers a protective smoke cloud (the augment skill Emergency Smoke,
/// <c>DA_CharacterSkill_EmergencySmoke</c>).
/// <para>
/// Note: <c>GE_CharacterSkill_EmergencySmoke</c> exports no cooldown, radius, or duration modifiers in game data, so the
/// defaults use <see cref="DefaultCooldownSeconds"/>, <see cref="DefaultDurationSeconds"/>, and <see cref="DefaultRadius"/>.
/// Smoke cloud actor spawning/replication is tracked as a world event without applying toxic gas damage.
/// </para>
/// <para>Not thread-safe: the raid's game loop owns it.</para>
/// </summary>
public sealed class EmergencySmoke
{
    /// <summary>Default cooldown in seconds before another shield break can deploy smoke.</summary>
    public const double DefaultCooldownSeconds = 30.0;

    /// <summary>Default duration in seconds for the deployed smoke cloud.</summary>
    public const double DefaultDurationSeconds = 8.0;

    /// <summary>Default radius in world centimetres for the deployed smoke cloud.</summary>
    public const double DefaultRadius = 350.0;

    private double _readyAt = double.NegativeInfinity;
    private bool _triggered;

    /// <summary>Starts with emergency smoke ready.</summary>
    /// <param name="vitals">The character's vitals.</param>
    /// <param name="cooldownSeconds">Seconds before another shield break can deploy smoke.</param>
    /// <param name="durationSeconds">Duration of the deployed smoke cloud, in seconds.</param>
    /// <param name="radius">Radius of the deployed smoke cloud, in world centimetres.</param>
    public EmergencySmoke(PlayerVitals vitals, double cooldownSeconds = DefaultCooldownSeconds,
        double durationSeconds = DefaultDurationSeconds, double radius = DefaultRadius)
    {
        ArgumentNullException.ThrowIfNull(vitals);
        DurationSeconds = durationSeconds;
        Radius = radius;
        vitals.Damaged += outcome =>
        {
            if (!outcome.ShieldBroke || vitals.Time < _readyAt)
            {
                return;
            }

            _triggered = true;
            _readyAt = vitals.Time + cooldownSeconds;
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
