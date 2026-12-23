using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Players;

/// <summary>
/// The stamina a character gets when it is hurt (the skill Fight Or Flight): the first hit gives it, and it takes a while
/// without any damage before another one does.
/// <para>Not thread-safe: the raid's game loop owns it.</para>
/// </summary>
public sealed class DamageStaminaBoost
{
    private float _waiting;

    /// <summary>Starts with the boost available.</summary>
    /// <param name="vitals">The character's vitals.</param>
    /// <param name="amount">The stamina a hit gives.</param>
    public DamageStaminaBoost(PlayerVitals vitals, double amount) =>
        _ = new DamageCooldown(vitals, StaminaParameters.DamageBoostCooldownSeconds, () => _waiting += (float)amount);

    /// <summary>Takes the stamina given since the last call, for the character's simulation to add.</summary>
    /// <returns>The stamina; 0 when no hit gave any.</returns>
    public float Take()
    {
        float taken = _waiting;
        _waiting = 0;
        return taken;
    }
}
