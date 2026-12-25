using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Players;

/// <summary>
/// The stamina boost granted when a character's shield breaks (the augment skill Emergency Adrenaline,
/// <c>DA_CharacterSkill_EmergencyADDS</c>).
/// <para>
/// Note: <c>GE_CharacterSkill_EmergencyADDS</c> exports no magnitude or cooldown modifiers in game data, so the boost
/// defaults to <see cref="DefaultStaminaBoost"/> and the cooldown to <see cref="DefaultCooldownSeconds"/>.
/// </para>
/// <para>Not thread-safe: the raid's game loop owns it.</para>
/// </summary>
public sealed class ShieldBreakStaminaBoost
{
    /// <summary>Default stamina granted when the shield breaks (a full stamina bar).</summary>
    public const double DefaultStaminaBoost = 100;

    /// <summary>Default cooldown in seconds before another shield break may grant the boost.</summary>
    public const double DefaultCooldownSeconds = StaminaParameters.DamageBoostCooldownSeconds;

    private readonly double _amount;
    private readonly double _cooldownSeconds;
    private readonly Func<bool>? _blocked;
    private double _readyAt = double.NegativeInfinity;
    private float _waiting;

    /// <summary>Starts with the boost ready.</summary>
    /// <param name="vitals">The character's vitals.</param>
    /// <param name="amount">Stamina granted when the shield breaks.</param>
    /// <param name="cooldownSeconds">Seconds before another shield break can trigger the boost.</param>
    /// <param name="blocked">Whether something keeps the character from getting stamina now: the boost is skipped and stays ready.</param>
    public ShieldBreakStaminaBoost(PlayerVitals vitals, double amount = DefaultStaminaBoost,
        double cooldownSeconds = DefaultCooldownSeconds, Func<bool>? blocked = null)
    {
        ArgumentNullException.ThrowIfNull(vitals);
        _amount = amount;
        _cooldownSeconds = cooldownSeconds;
        _blocked = blocked;
        vitals.Damaged += outcome =>
        {
            if (!outcome.ShieldBroke || vitals.Time < _readyAt || _blocked?.Invoke() == true)
            {
                return;
            }

            _waiting += (float)_amount;
            _readyAt = vitals.Time + _cooldownSeconds;
        };
    }

    /// <summary>Takes the stamina given since the last call, for the character's simulation to add.</summary>
    /// <returns>The stamina; 0 when no shield break granted any.</returns>
    public float Take()
    {
        float taken = _waiting;
        _waiting = 0;
        return taken;
    }
}
