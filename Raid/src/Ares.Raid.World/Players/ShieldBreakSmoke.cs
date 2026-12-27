using Ares.Common.Game.Players;
using Ares.Structs.Game.Characters;

namespace Ares.Raid.World.Players;

/// <summary>
/// The smoke cloud a character with an augment for it deploys when its shield breaks (the skill Emergency Smoke).
/// Once deployed, it takes <see cref="AugmentSkillRules.EmergencySmokeCooldownSeconds"/> before another break triggers one.
/// Times are the raid's world time, in seconds.
/// <para>Not thread-safe: the raid's game loop owns it.</para>
/// </summary>
public sealed class ShieldBreakSmoke
{
    private readonly double _cooldownSeconds;
    private double _readyAt = double.NegativeInfinity;
    private bool _pending;

    /// <summary>Starts with Emergency Smoke ready.</summary>
    /// <param name="vitals">The character's vitals.</param>
    /// <param name="rules">How often a shield break deploys smoke.</param>
    public ShieldBreakSmoke(PlayerVitals vitals, AugmentSkillRules rules)
    {
        ArgumentNullException.ThrowIfNull(vitals);
        ArgumentNullException.ThrowIfNull(rules);
        _cooldownSeconds = rules.EmergencySmokeCooldownSeconds;
        vitals.Damaged += outcome =>
        {
            if (!outcome.ShieldBroke || vitals.Status != PlayerStateStatus.Alive || vitals.Time < _readyAt)
            {
                return;
            }

            _readyAt = vitals.Time + _cooldownSeconds;
            TriggeredAt = vitals.Time;
            TriggerCount++;
            _pending = true;
        };
    }

    /// <summary>World time of the most recent deployment, in seconds; null before the first.</summary>
    public double? TriggeredAt { get; private set; }

    /// <summary>How many times Emergency Smoke has deployed.</summary>
    public int TriggerCount { get; private set; }

    /// <summary>Consumes a pending deployment notification.</summary>
    /// <returns>True once per shield-break deployment.</returns>
    public bool TakeTrigger()
    {
        if (!_pending)
        {
            return false;
        }

        _pending = false;
        return true;
    }
}
