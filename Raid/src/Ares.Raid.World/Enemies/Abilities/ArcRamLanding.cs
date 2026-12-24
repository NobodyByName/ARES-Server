using Ares.Common.Game.Players;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>An ARC's charge that hits a player.</summary>
/// <param name="Arc">The ARC.</param>
/// <param name="Target">The player's target component (see <see cref="ArcSensedPlayer"/>).</param>
/// <param name="Origin">Where the ARC is, in world centimetres.</param>
/// <param name="Impact">Where it hits them.</param>
/// <param name="Hit">What they take.</param>
public sealed record ArcRamLanding(WorldArc Arc, ulong Target, Vector3D Origin, Vector3D Impact, PlayerHit Hit)
{
    /// <summary>How the charge pushes them.</summary>
    public Push Push { get; init; } = Push.None;
}
