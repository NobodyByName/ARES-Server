namespace Ares.Common.Game.Players;

/// <summary>What the skills of augments do where the game data does not say (<c>content/augment-skills.json</c>).</summary>
/// <param name="AntiTickDetachDelaySeconds">Seconds until Anti-Tick Field throws off the ARCs that hold on to a raider.</param>
/// <param name="EmergencyAdrenalineStamina">Stamina Emergency Adrenaline gives in all when a raider's shield breaks.</param>
/// <param name="EmergencyAdrenalineSeconds">Seconds over which it gives that stamina.</param>
/// <param name="EmergencyAdrenalineCooldownSeconds">Seconds before another break of the shield gives any.</param>
/// <param name="EmergencySmokeCooldownSeconds">Seconds before another break of the shield deploys Emergency Smoke again.</param>
/// <param name="RevivalTopUpDurationSeconds">Seconds the Cloud of Renewal healing cloud lasts after a revive.</param>
/// <param name="RevivalTopUpHealthPerSecond">Health per second Cloud of Renewal restores to the revived raider.</param>
/// <param name="RevivalTopUpPeriodSeconds">Seconds between two healing steps of Cloud of Renewal.</param>
public sealed record AugmentSkillRules(
    double AntiTickDetachDelaySeconds,
    double EmergencyAdrenalineStamina,
    double EmergencyAdrenalineSeconds,
    double EmergencyAdrenalineCooldownSeconds,
    double EmergencySmokeCooldownSeconds,
    double RevivalTopUpDurationSeconds,
    double RevivalTopUpHealthPerSecond,
    double RevivalTopUpPeriodSeconds);
