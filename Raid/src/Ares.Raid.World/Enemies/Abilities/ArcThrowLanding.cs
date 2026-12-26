using Ares.Raid.World.Movement;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>An ARC throws a player off who stands on it. It only pushes them.</summary>
/// <param name="Arc">The ARC.</param>
/// <param name="Target">The player's target component (see <see cref="ArcSensedPlayer"/>).</param>
/// <param name="Push">How it pushes them.</param>
public sealed record ArcThrowLanding(WorldArc Arc, ulong Target, Push Push);
