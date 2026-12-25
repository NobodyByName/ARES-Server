namespace Ares.Raid.World.Players;

/// <summary>
/// Applies the healing top-up and cloud trigger when a character is revived (the augment skill Cloud of Renewal,
/// <c>DA_CharacterSkill_RevivalTopUp</c>).
/// <para>
/// Note: <c>GE_CharacterSkill_RevivalTopUp</c> exports no healing amount, radius, or duration modifiers in game data, so
/// the defaults use <see cref="DefaultTopUpHealth"/>, <see cref="DefaultDurationSeconds"/>, and <see cref="DefaultRadius"/>.
/// </para>
/// <para>Not thread-safe: the raid's game loop owns it.</para>
/// </summary>
public sealed class RevivalTopUp
{
    /// <summary>Default bonus health restored immediately upon revive.</summary>
    public const double DefaultTopUpHealth = 25.0;

    /// <summary>Default duration in seconds for the healing cloud.</summary>
    public const double DefaultDurationSeconds = 5.0;

    /// <summary>Default radius in world centimetres for the healing cloud.</summary>
    public const double DefaultRadius = 300.0;

    private bool _triggered;

    /// <summary>Starts listening for revives on <paramref name="vitals"/>.</summary>
    /// <param name="vitals">The character's vitals.</param>
    /// <param name="topUpHealth">Bonus health restored on revive.</param>
    /// <param name="durationSeconds">Duration of the healing cloud, in seconds.</param>
    /// <param name="radius">Radius of the healing cloud, in world centimetres.</param>
    public RevivalTopUp(PlayerVitals vitals, double topUpHealth = DefaultTopUpHealth,
        double durationSeconds = DefaultDurationSeconds, double radius = DefaultRadius)
    {
        ArgumentNullException.ThrowIfNull(vitals);
        TopUpHealth = topUpHealth;
        DurationSeconds = durationSeconds;
        Radius = radius;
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
    public double TopUpHealth { get; }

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
