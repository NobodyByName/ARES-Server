namespace Ares.Raid.World.Players;

/// <summary>What a player's character takes and loses while it is downed; the defaults are those of a character without skills.</summary>
/// <param name="DamageMultiplier">Multiplies the damage of a hit on the downed character.</param>
/// <param name="BleedRate">The rate its downed health bleeds at.</param>
public sealed record DownedModifiers(double DamageMultiplier = 1, double BleedRate = 1);
