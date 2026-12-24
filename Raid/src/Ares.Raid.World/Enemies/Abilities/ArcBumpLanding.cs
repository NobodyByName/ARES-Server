using Ares.Common.Game.Players;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>A walking ARC's body or leg that runs into a player. It says so in every tick it touches them; whether they can be hit again is theirs to know.</summary>
/// <param name="Arc">The ARC.</param>
/// <param name="Target">The player's target component (see <see cref="ArcSensedPlayer"/>).</param>
/// <param name="Origin">Where the ARC is, in world centimetres.</param>
/// <param name="Impact">Where it touches them.</param>
/// <param name="Hit">What they take.</param>
/// <param name="Push">How it pushes them.</param>
/// <param name="ImmuneSeconds">How long no ARC's body hits them again.</param>
public sealed record ArcBumpLanding(WorldArc Arc, ulong Target, Vector3D Origin, Vector3D Impact, PlayerHit Hit, Push Push, double ImmuneSeconds);
