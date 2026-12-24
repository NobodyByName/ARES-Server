using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>A player near a charging ARC, who burns. It says so in every tick they are near it.</summary>
/// <param name="Arc">The ARC.</param>
/// <param name="Target">The player's target component (see <see cref="ArcSensedPlayer"/>).</param>
/// <param name="Effect">Class path of the effect that burns them.</param>
/// <param name="Origin">Where the ARC is, in world centimetres.</param>
/// <param name="Impact">Where the player is.</param>
public sealed record ArcBurnLanding(WorldArc Arc, ulong Target, string Effect, Vector3D Origin, Vector3D Impact);
