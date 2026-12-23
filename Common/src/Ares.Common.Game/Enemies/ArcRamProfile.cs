namespace Ares.Common.Game.Enemies;

/// <summary>
/// When and how fast an ARC charges at its target, for what the game data does not hold (its timing, its reach and its damage
/// come from the game data, <see cref="Ares.Common.GameData.ArcRam"/>). It charges once each time it goes into combat, as soon
/// as it sees its target in this range with nothing in the way.
/// </summary>
/// <param name="MinDistance">Nearest target it charges at, in centimetres.</param>
/// <param name="MaxDistance">Farthest target it charges at, in centimetres.</param>
/// <param name="Gait">How fast it charges.</param>
public sealed record ArcRamProfile(double MinDistance, double MaxDistance, ArcRollingGait Gait);
