namespace Ares.Common.Game.Players;

/// <summary>
/// The downed and death rules the game files do not hold, loaded from the <c>downed</c> section of
/// <c>player-damage.json</c>. Players go down only when damage is lethal (<see cref="PlayerDamageRules.Lethal"/>).
/// </summary>
/// <param name="CarryExcessDamage">
/// Whether the damage of the downing hit beyond the health it took also comes off the downed health; otherwise the raider
/// goes down with full downed health.
/// </param>
/// <param name="DownedImmunitySeconds">Seconds after going down during which damage does not reach the downed health; 0 for none.</param>
/// <param name="BodyLifetimeSeconds">Seconds a dead raider's body stays in the raid; 0 keeps it until the raid ends.</param>
/// <param name="KeepSafePocketOnDeath">Whether a dead raider keeps the items in their safe pocket rather than dropping them with the body.</param>
public sealed record PlayerDownedSettings(bool CarryExcessDamage, double DownedImmunitySeconds, double BodyLifetimeSeconds, bool KeepSafePocketOnDeath)
{
    /// <summary>
    /// The official behaviour as far as it is known: the downing hit's excess damage is dropped, no immunity, the body stays
    /// until the raid ends and the safe pocket is kept.
    /// </summary>
    public static PlayerDownedSettings Default { get; } = new(false, 0, 0, true);
}
