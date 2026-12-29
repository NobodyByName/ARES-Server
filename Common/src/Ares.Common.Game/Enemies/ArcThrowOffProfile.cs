using Ares.Structs.Game.Physics;

namespace Ares.Common.Game.Enemies;

/// <summary>
/// When an ARC throws players off who stand on it, and how. It does so once one of them has stood on it for long enough, or
/// hurt it enough from up there, and takes everyone who is on it by then.
/// </summary>
/// <param name="OnTopSeconds">How long a player stands on it before it throws them off.</param>
/// <param name="OnTopDamage">The damage to its frame by a player on it after which it does so at once, or null when that does not matter.</param>
/// <param name="ForgetSeconds">Someone who gets off it and back on within this many seconds counts as having stayed.</param>
/// <param name="CombatOnly">Whether it does so only while it fights someone.</param>
/// <param name="WaitsForGun">Whether it does not start to while its gun cools down.</param>
/// <param name="WindUpSeconds">Seconds it winds up.</param>
/// <param name="WindDownSeconds">Seconds it winds down before it can do so again.</param>
/// <param name="Reach">Whoever stands on something that can move, above its middle and at most this far to the side of it (centimetres), stands on it.</param>
/// <param name="Push">How hard it pushes them; <see cref="ForceMagnitude.None"/> for one that shakes its head.</param>
/// <param name="Shake">How it shakes its head to throw them off, or null for one that pushes them.</param>
public sealed record ArcThrowOffProfile(double OnTopSeconds, double? OnTopDamage, double ForgetSeconds, bool CombatOnly, bool WaitsForGun, double WindUpSeconds,
    double WindDownSeconds, double Reach, ForceMagnitude Push, ArcHeadShake? Shake);

/// <summary>
/// How an ARC shakes its head from side to side to throw players off: once to its left, once to its right. Halfway through, as
/// the head comes back past level, everyone who is still on it flies off to its right.
/// </summary>
/// <param name="DelaySeconds">Seconds it waits first; when no one is on it any more by then, it does not shake.</param>
/// <param name="Seconds">Seconds the whole shake takes.</param>
/// <param name="Degrees">How far the head leans to each side.</param>
/// <param name="ThrowSpeed">How fast players fly off to the side, in centimetres per second.</param>
/// <param name="ThrowRise">How fast they fly up, in centimetres per second.</param>
public sealed record ArcHeadShake(double DelaySeconds, double Seconds, double Degrees, double ThrowSpeed, double ThrowRise);
