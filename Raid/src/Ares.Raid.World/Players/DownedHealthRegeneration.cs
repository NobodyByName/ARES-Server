using Ares.Structs.Game.Characters;

namespace Ares.Raid.World.Players;

/// <summary>
/// Downed health regeneration while downed and stationary (the augment skill Emergency Tourniquet,
/// <c>DA_CharacterSkill_FullBodyTourniquet</c>): pauses bleed-out and restores downed health up to 75% of
/// <see cref="PlayerVitals.DbnoMaxHealth"/>. Moving (crawling) or leaving the downed state pauses/ends it.
/// Never self-revives and never triggers while alive or dead.
/// <para>
/// Note: <c>GE_CharacterSkill_FullBodyTourniquet</c> has no exported modifiers in game data, so the heal rate defaults
/// to 1 downed HP per 1s period (matching <see cref="CriticalHealthRegeneration.HealthPerPeriod"/> / <see cref="CriticalHealthRegeneration.PeriodSeconds"/>).
/// </para>
/// <para>Not thread-safe: the raid's game loop owns it.</para>
/// </summary>
public sealed class DownedHealthRegeneration
{
    /// <summary>Maximum fraction of <see cref="PlayerVitals.DbnoMaxHealth"/> that may be regenerated.</summary>
    public const double CeilingFraction = 0.75;

    /// <summary>Assumed downed health restored each period (game data exports no modifier for this switched skill).</summary>
    public const double DefaultHealthPerPeriod = CriticalHealthRegeneration.HealthPerPeriod;

    /// <summary>Seconds between heal ticks (matches <c>GE_DBNOBleed</c> and <see cref="CriticalHealthRegeneration.PeriodSeconds"/>).</summary>
    public const double DefaultPeriodSeconds = CriticalHealthRegeneration.PeriodSeconds;

    private readonly PlayerVitals _vitals;
    private readonly double _healthPerPeriod;
    private readonly double _periodSeconds;
    private double? _nextAt;

    /// <summary>Starts with nothing regenerating.</summary>
    /// <param name="vitals">The character's vitals.</param>
    /// <param name="healthPerPeriod">Downed health restored each period.</param>
    /// <param name="periodSeconds">Seconds between heal ticks.</param>
    public DownedHealthRegeneration(PlayerVitals vitals, double healthPerPeriod = DefaultHealthPerPeriod, double periodSeconds = DefaultPeriodSeconds)
    {
        _vitals = vitals ?? throw new ArgumentNullException(nameof(vitals));
        _healthPerPeriod = healthPerPeriod;
        _periodSeconds = periodSeconds;
        _vitals.StatusChanged += _ => _nextAt = null;
    }

    /// <summary>Whether downed health regeneration is currently active.</summary>
    public bool IsRunning => _nextAt is not null;

    /// <summary>Advances downed regeneration up to <paramref name="now"/>.</summary>
    /// <param name="now">World time in seconds.</param>
    public void Advance(double now)
    {
        if (_vitals.Status != PlayerStateStatus.Dbno || _vitals.DbnoHealth <= 0 || _vitals.Crawling)
        {
            _nextAt = null;
            _vitals.SetDbnoBleedBlocked(false);
            return;
        }

        double ceiling = _vitals.DbnoMaxHealth * CeilingFraction;
        if (_vitals.DbnoHealth > ceiling)
        {
            _nextAt = null;
            _vitals.SetDbnoBleedBlocked(false);
            return;
        }

        _vitals.SetDbnoBleedBlocked(true);
        double next = _nextAt ?? (now + _periodSeconds);
        while (next <= now && _vitals.DbnoHealth < ceiling)
        {
            _vitals.HealDbno(_healthPerPeriod, ceiling);
            next += _periodSeconds;
        }

        _nextAt = _vitals.DbnoHealth < ceiling ? next : null;
    }
}
