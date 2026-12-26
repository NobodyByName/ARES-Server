using Ares.Structs.Game.Characters;

namespace Ares.Raid.World.Players;

/// <summary>
/// The health a badly hurt character gets back on its own (the skill Back On Your Feet, <see cref="CriticalHealthRegeneration"/>):
/// a little every second once it took no damage for a while, up to a ceiling. Losing health ends it. A revived character
/// waits less. Times are the raid's world time, in seconds.
/// <para>Not thread-safe: the raid's game loop owns it.</para>
/// </summary>
public sealed class HealthRegeneration
{
    private readonly PlayerVitals _vitals;
    private readonly DamageCooldown _cooldown;
    private readonly double _healthPerPeriod;
    private double? _nextAt;

    /// <summary>Starts with nothing regenerating.</summary>
    /// <param name="vitals">The character's vitals.</param>
    /// <param name="healthPerPeriod">Health restored each period.</param>
    public HealthRegeneration(PlayerVitals vitals, double healthPerPeriod = CriticalHealthRegeneration.HealthPerPeriod)
    {
        _vitals = vitals ?? throw new ArgumentNullException(nameof(vitals));
        _healthPerPeriod = healthPerPeriod;
        _cooldown = new DamageCooldown(vitals, CriticalHealthRegeneration.CooldownAfterDamageSeconds);
        _vitals.Damaged += outcome =>
        {
            if (outcome.HealthDamage > 0)
            {
                _nextAt = null;
            }
        };
        _vitals.StatusChanged += status =>
        {
            _nextAt = null;
            if (status == PlayerStateStatus.Alive)
            {
                _cooldown.Restart(CriticalHealthRegeneration.CooldownAfterReviveSeconds);
            }
        };
    }

    /// <summary>Whether health comes back now.</summary>
    public bool IsRunning => _nextAt is not null;

    /// <summary>Gives the health due up to a time, the first at once when it starts.</summary>
    /// <param name="now">World time.</param>
    public void Advance(double now)
    {
        if (_vitals.Status != PlayerStateStatus.Alive || (_nextAt is null && !_cooldown.IsReady(now)))
        {
            return;
        }

        double next = _nextAt ?? now;
        while (next <= now && _vitals.Health < CriticalHealthRegeneration.Ceiling)
        {
            _vitals.Heal(_healthPerPeriod);
            next += CriticalHealthRegeneration.PeriodSeconds;
        }

        _nextAt = _vitals.Health < CriticalHealthRegeneration.Ceiling ? next : null;
    }
}
