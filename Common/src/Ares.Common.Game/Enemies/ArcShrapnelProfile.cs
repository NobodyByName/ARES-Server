namespace Ares.Common.Game.Enemies;

/// <summary>
/// When an ARC throws shrapnel around itself, for what the game data does not hold (its timing, its fragments and its damage
/// come from the game data, <see cref="Ares.Common.GameData.ArcShrapnel"/>). In combat it throws as soon as its target is
/// this near, again each time it has wound down.
/// </summary>
/// <param name="MaxDistance">Farthest target it throws at, in centimetres.</param>
/// <param name="SensedSeconds">It throws only at a target it sensed at most this many seconds ago.</param>
/// <param name="Target">The size of a player its fragments hit.</param>
/// <param name="BulletEffectRange">Clients whose character is within this distance of it see its fragments, in centimetres.</param>
/// <param name="ImpactEffectRange">Clients whose character is within this distance of an impact see it, in centimetres.</param>
public sealed record ArcShrapnelProfile(double MaxDistance, double SensedSeconds, ArcTargetBody Target, double BulletEffectRange, double ImpactEffectRange);

/// <summary>The capsule an ARC's bullets hit a player in.</summary>
/// <param name="MiddleHeight">How far its middle is above the player's feet, in centimetres.</param>
/// <param name="Radius">Its radius, in centimetres.</param>
/// <param name="HalfHeight">Its half height, in centimetres.</param>
public readonly record struct ArcTargetBody(double MiddleHeight, double Radius, double HalfHeight);
