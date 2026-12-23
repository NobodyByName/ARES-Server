namespace Ares.Structs.Game.Movement;

/// <summary>
/// Script constants of the character's mood (<c>FPendulumMoodState.Update</c>, run every tick by the persistent action
/// layer): how long an action keeps the character in combat alertness.
/// </summary>
public static class MoodStateParameters
{
    /// <summary>
    /// Field of the action state (<see cref="PawnBlackboard.ActionStateSlot"/>) holding <c>InCombatCooldown</c>: seconds
    /// over <see cref="CooldownRangeSeconds"/> on the field's range less one, rounded.
    /// </summary>
    public const int InCombatCooldownField = 18;

    /// <summary>Field of the action state holding <c>Alertness</c> (<see cref="CombatAlertness"/>, <see cref="ExplorationAlertness"/>).</summary>
    public const int AlertnessField = 47;

    /// <summary>
    /// Action flag (<see cref="PawnBlackboard.ActionFlagsField"/>) <c>bLastFired</c>: the weapon in hand was firing on the
    /// previous tick (from the tick after a shot).
    /// </summary>
    public const ulong LastFiredActionFlag = 1UL << 4;

    /// <summary>
    /// Action flag (<see cref="PawnBlackboard.ActionFlagsField"/>) <c>bLastReloaded</c>: the weapon in hand was reloading on
    /// the previous tick (from the tick after a reload starts or resumes).
    /// </summary>
    public const ulong LastReloadedActionFlag = 1UL << 5;

    /// <summary><c>EAlertnessState.Combat</c>.</summary>
    public const int CombatAlertness = 0;

    /// <summary><c>EAlertnessState.Exploration</c>, the starting alertness.</summary>
    public const int ExplorationAlertness = 1;

    /// <summary>
    /// Seconds in combat after aiming, an equip, a reload or a gadget use ends, and the base of a shot's (in seconds).
    /// </summary>
    public const double CombatSeconds = 2.235;

    /// <summary>Seconds in combat after a shot fired while sprinting.</summary>
    public const double SprintingShotCombatSeconds = 1.0;

    /// <summary>Seconds in combat after a tick of a melee attack.</summary>
    public const double MeleeCombatSeconds = 0.1;

    /// <summary>Cooldown above which the character stays in combat alertness, in seconds.</summary>
    public const float CombatThresholdSeconds = 1e-4f;

    /// <summary>Range of the cooldown's timer encoding (<c>GetTimerFloat</c>: 0 to 4 seconds), in seconds.</summary>
    public const double CooldownRangeSeconds = 4.0;
}
