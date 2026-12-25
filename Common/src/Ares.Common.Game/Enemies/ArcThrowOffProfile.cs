using Ares.Structs.Game.Physics;

namespace Ares.Common.Game.Enemies;

/// <summary>
/// When an ARC throws players off who stand on it, and how. It does so once one of them has stood on it for long enough, or
/// hurt it enough from up there, and pushes everyone who is on it by then.
/// </summary>
/// <param name="OnTopSeconds">How long a player stands on it before it throws them off.</param>
/// <param name="OnTopDamage">The damage to its frame by a player on it after which it does so at once, or null when that does not matter.</param>
/// <param name="ForgetSeconds">Someone who gets off it and back on within this many seconds counts as having stayed.</param>
/// <param name="CombatOnly">Whether it does so only while it fights someone.</param>
/// <param name="WindUpSeconds">Seconds it winds up.</param>
/// <param name="WindDownSeconds">Seconds it winds down before it can do so again.</param>
/// <param name="Reach">Whoever stands on something that can move, above its middle and at most this far to the side of it (centimetres), stands on it.</param>
/// <param name="Push">How hard it pushes them.</param>
public sealed record ArcThrowOffProfile(double OnTopSeconds, double? OnTopDamage, double ForgetSeconds, bool CombatOnly, double WindUpSeconds, double WindDownSeconds,
    double Reach, ForceMagnitude Push);
