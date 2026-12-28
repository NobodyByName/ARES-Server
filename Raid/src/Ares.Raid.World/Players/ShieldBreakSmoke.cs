using Ares.Common.Game.Players;
using Ares.Structs.Game.Characters;

namespace Ares.Raid.World.Players;

/// <summary>
/// The smoke cloud a character with an augment for it deploys when its shield breaks (the skill Emergency Smoke).
/// <para>
/// Verified from Paks (<c>BP_WItem_Throwable_SmokeGrenade_Small</c>): <c>MaxEffectDuration</c> is 6.0 s.
/// <c>VisionObstructingRadius</c>/<c>SphereRadius</c> and the Emergency Smoke cooldown ("Has a fixed cooldown.")
/// are strictly native/Angelscript-only and not serialized in Paks (144,309 packages scanned).
/// </para>
/// Times are the raid's world time, in seconds.
/// <para>Not thread-safe: the raid's game loop owns it.</para>
/// </summary>
public sealed class ShieldBreakSmoke
{
    // TODO: Emergency Smoke cooldown is strictly native/Angelscript-only ("Has a fixed cooldown.") and not serialized in Paks.
    private readonly double _cooldownSeconds;
    private double _readyAt = double.NegativeInfinity;
    private bool _pending;

    /// <summary>Starts with Emergency Smoke ready.</summary>
    /// <param name="vitals">The character's vitals.</param>
    /// <param name="rules">Verified small smoke grenade duration from <c>content/augment-skills.json</c>.</param>
    /// <param name="cooldownSeconds">Optional cooldown override in seconds; 0 until the native value is confirmed.</param>
    public ShieldBreakSmoke(PlayerVitals vitals, AugmentSkillRules rules, double cooldownSeconds = 0)
    {
        ArgumentNullException.ThrowIfNull(vitals);
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentOutOfRangeException.ThrowIfNegative(cooldownSeconds);
        EffectDurationSeconds = rules.EmergencySmokeDurationSeconds;
        _cooldownSeconds = cooldownSeconds;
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

    /// <summary>Verified cloud duration of the deployed small smoke grenade (<c>MaxEffectDuration</c>), in seconds.</summary>
    public double EffectDurationSeconds { get; }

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
