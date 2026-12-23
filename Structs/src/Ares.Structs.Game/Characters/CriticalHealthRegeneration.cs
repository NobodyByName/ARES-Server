namespace Ares.Structs.Game.Characters;

/// <summary>
/// How the health of a badly hurt raider with the skill for it comes back on its own: the script values of the ability
/// <c>UCharacterAbilityCriticalHealthRegenSkill</c> and its effect <c>UCriticalHealthRegenEffect</c>, and the waits of
/// <c>APioneerPlayerCharacter</c> before it.
/// </summary>
public static class CriticalHealthRegeneration
{
    /// <summary>The ability starts only below this health, and ends once it is reached.</summary>
    public const double Ceiling = 40;

    /// <summary>Health each execution of the effect gives.</summary>
    public const double HealthPerPeriod = 1;

    /// <summary>Seconds between two executions; the first comes as the effect is applied.</summary>
    public const double PeriodSeconds = 1;

    /// <summary>Seconds after the last damage before it starts (<c>HealthRegenCooldownAfterDamage</c>).</summary>
    public const double CooldownAfterDamageSeconds = 30;

    /// <summary>Seconds before it starts once nothing blocks it any more (<c>Ability.Block.HealthRegen</c>, which a downed raider has).</summary>
    public const double CooldownAfterReviveSeconds = 5;
}
