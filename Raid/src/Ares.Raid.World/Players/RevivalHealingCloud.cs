using Ares.Common.Game.Players;
using Ares.Structs.Game.Characters;

namespace Ares.Raid.World.Players;

/// <summary>
/// The healing cloud a character with an augment for it releases when it revives a raider (the skill Cloud of Renewal).
/// It restores health over time to the revived raider until the cloud's duration ends, the raider reaches full health, or
/// the raider goes down or dies. Times are the raid's world time, in seconds.
/// <para>Not thread-safe: the raid's game loop owns it.</para>
/// </summary>
public sealed class RevivalHealingCloud
{
    private readonly double _duration;
    private readonly double _period;
    private readonly double _healthPerPeriod;
    private PlayerVitals? _target;
    private double _endsAt;
    private double _nextAt;
    private double? _pendingEffectDuration;

    /// <summary>Starts with no cloud running.</summary>
    /// <param name="rules">How long the cloud lasts and how much health it restores.</param>
    public RevivalHealingCloud(AugmentSkillRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        _duration = rules.RevivalTopUpDurationSeconds;
        _period = rules.RevivalTopUpPeriodSeconds;
        _healthPerPeriod = rules.RevivalTopUpHealthPerSecond * _period;
    }

    /// <summary>Whether the healing cloud is currently active.</summary>
    public bool IsActive => _target is not null;

    /// <summary>Starts the healing cloud for a newly revived raider and queues its multicast effect duration.</summary>
    /// <param name="target">The revived raider's vitals.</param>
    /// <param name="now">World time when the revive completed, in seconds.</param>
    public void Trigger(PlayerVitals target, double now)
    {
        ArgumentNullException.ThrowIfNull(target);
        if (target.Status != PlayerStateStatus.Alive)
        {
            return;
        }

        _target = target;
        _endsAt = now + _duration;
        _nextAt = now + _period;
        _pendingEffectDuration = _duration;
    }

    /// <summary>Consumes the duration of the pending <c>MulticastPlayHealingCloudEffect</c> call, if one was triggered.</summary>
    /// <returns>The cloud duration in seconds, or null when none is pending.</returns>
    public double? TakeEffectDuration()
    {
        double? duration = _pendingEffectDuration;
        _pendingEffectDuration = null;
        return duration;
    }

    /// <summary>Advances the healing cloud up to <paramref name="now"/>, applying any due healing steps.</summary>
    /// <param name="now">World time, in seconds.</param>
    public void Advance(double now)
    {
        if (_target is not { } target)
        {
            return;
        }

        if (target.Status != PlayerStateStatus.Alive || target.IsFullHealth || now > _endsAt && _nextAt > _endsAt)
        {
            _target = null;
            return;
        }

        while (_nextAt <= now && _nextAt <= _endsAt)
        {
            target.Heal(_healthPerPeriod);
            _nextAt += _period;
            if (!target.IsFullHealth)
            {
                continue;
            }

            _target = null;
            return;
        }

        if (now >= _endsAt)
        {
            _target = null;
        }
    }
}
