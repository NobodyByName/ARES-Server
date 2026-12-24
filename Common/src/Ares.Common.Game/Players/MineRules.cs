namespace Ares.Common.Game.Players;

/// <summary>The rules of the mines raiders put down that the game files do not hold, loaded from <c>mines.json</c>.</summary>
/// <param name="Most">Most mines in a raid at once: one more takes the oldest away.</param>
/// <param name="CullDistance">Distance within which players see a mine, in centimetres.</param>
/// <param name="JumpSlowing">Share of its speed a mine that jumped loses each second, besides what gravity does.</param>
/// <param name="PushesThroughWalls">Whether a mine that pushes also pushes those behind a wall.</param>
/// <param name="ArcStun">What a mine that stuns does to ARCs.</param>
/// <param name="GasThroughWalls">Whether a cloud of gas also has its effect on those behind a wall.</param>
public sealed record MineRules(int Most, double CullDistance, double JumpSlowing, bool PushesThroughWalls, ArcStunRules ArcStun, bool GasThroughWalls);

/// <summary>What an electric shock does to an ARC.</summary>
/// <param name="Seconds">How long the ARC is stunned, in seconds.</param>
/// <param name="Thrust">The share of their force the thrusters of a flying ARC keep meanwhile, from 0 to 1.</param>
public sealed record ArcStunRules(double Seconds, double Thrust);
