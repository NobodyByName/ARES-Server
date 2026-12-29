namespace Ares.Common.Game.Raids;

/// <summary>What the strong wind of a storm leaves ARCs of their senses. The game files do not hold it (<c>map-conditions.json</c>).</summary>
/// <param name="Sight">The share of their sight range they keep, from 0 to 1.</param>
/// <param name="Hearing">The share of their hearing range they keep, from 0 to 1.</param>
public sealed record StormSenses(double Sight, double Hearing);
