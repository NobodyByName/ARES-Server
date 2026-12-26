namespace Ares.Common.Game.Players;

/// <summary>
/// Server-side tunables for augment skills whose values are not exported in game data (<c>content/augment-skills.json</c>).
/// </summary>
/// <param name="AntiTickDetachDelaySeconds">Seconds before Anti-Tick Field automatically detaches grabbing Ticks.</param>
/// <param name="EmergencyAdrenalineStamina">Stamina granted when a character's shield breaks with Emergency Adrenaline.</param>
public sealed record AugmentSkillRules(
    double AntiTickDetachDelaySeconds,
    double EmergencyAdrenalineStamina);
