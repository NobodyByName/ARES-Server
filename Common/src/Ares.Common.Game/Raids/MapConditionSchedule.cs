namespace Ares.Common.Game.Raids;

/// <summary>
/// Which map conditions each map offers, and when (<c>map-conditions.json</c>). A map condition is a raid with rules of its
/// own, not a weather. The game files hold the conditions; which map has which one at what time is the backend's to say.
/// </summary>
/// <param name="Turn">How long each entry of a rotation lasts.</param>
/// <param name="Maps">The rotations of each map, by scenario name.</param>
public sealed record MapConditionSchedule(TimeSpan Turn, IReadOnlyDictionary<string, MapConditionRotations> Maps);

/// <summary>The two rotations of a map. Each starts again after its last entry; entries are condition names, null for none.</summary>
/// <param name="Regular">The condition the map's regular raid has; null leaves it a plain raid.</param>
/// <param name="Optional">The condition of a second raid offered next to the regular one; null offers none.</param>
public sealed record MapConditionRotations(IReadOnlyList<string?> Regular, IReadOnlyList<string?> Optional);
