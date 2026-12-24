using Ares.Raid.World.Collision;
using Ares.Raid.World.Sight;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>How an engaged ARC judges a point to look from (see <see cref="SightLines"/>).</summary>
/// <param name="Lines">The raid's sight lines.</param>
/// <param name="TargetHeight">Height above a standing player's feet, or above a noise, that it looks at, in centimetres.</param>
/// <param name="ConcealmentLength">Length of bush along a sight line, in centimetres, that hides a player completely; 0 for bushes that do not hide.</param>
/// <param name="CrouchedHeight">Height above a crouched player's feet that it looks at, in centimetres.</param>
public sealed record ArcEngagedSight(SightLines Lines, double TargetHeight, double ConcealmentLength, double CrouchedHeight)
{
    /// <summary>How clearly a point sees a spot at a height above it (see <see cref="SightLines.Clearness"/>).</summary>
    /// <param name="eye">The point it looks from, in world centimetres.</param>
    /// <param name="spot">The spot (a player's feet, the ground), in world centimetres.</param>
    /// <param name="height">The height above the spot it looks at.</param>
    internal double Clearness(Double3 eye, Double3 spot, double height) =>
        Lines.Clearness(eye.ToVector3D(), (spot + new Double3(0, 0, height)).ToVector3D(), ConcealmentLength);
}
