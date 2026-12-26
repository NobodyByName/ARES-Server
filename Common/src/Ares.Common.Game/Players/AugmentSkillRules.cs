namespace Ares.Common.Game.Players;

/// <summary>
/// Server-side tunables for augment skills whose values are not exported in game data (<c>content/augment-skills.json</c>).
/// </summary>
/// <param name="AntiTickDetachDelaySeconds">Seconds before Anti-Tick Field automatically detaches grabbing Ticks.</param>
/// <param name="EmergencyAdrenalineStamina">Stamina granted when a character's shield breaks with Emergency Adrenaline.</param>
/// <param name="EmergencySmoke">Cooldown, duration, and radius for Emergency Smoke.</param>
/// <param name="RevivalTopUp">Bonus health, duration, and radius for Cloud of Renewal.</param>
public sealed record AugmentSkillRules(
    double AntiTickDetachDelaySeconds,
    double EmergencyAdrenalineStamina,
    EmergencySmokeRules EmergencySmoke,
    RevivalTopUpRules RevivalTopUp);

/// <summary>Server-side tunables for Emergency Smoke.</summary>
/// <param name="CooldownSeconds">Seconds before another shield break can deploy smoke.</param>
/// <param name="DurationSeconds">Duration of the smoke cloud, in seconds.</param>
/// <param name="Radius">Radius of the smoke cloud, in world centimetres.</param>
public sealed record EmergencySmokeRules(double CooldownSeconds, double DurationSeconds, double Radius);

/// <summary>Server-side tunables for Cloud of Renewal.</summary>
/// <param name="Health">Bonus health restored on revive.</param>
/// <param name="DurationSeconds">Duration of the healing cloud, in seconds.</param>
/// <param name="Radius">Radius of the healing cloud, in world centimetres.</param>
public sealed record RevivalTopUpRules(double Health, double DurationSeconds, double Radius);
