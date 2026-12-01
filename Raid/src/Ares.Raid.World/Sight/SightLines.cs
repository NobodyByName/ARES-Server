using System.Numerics;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Sight;

/// <summary>
/// How clearly an ARC sees along a sight line in one raid: what blocks the AI visibility channel of the map's collision
/// (walls, rocks, tree trunks) hides the far end completely, and bushes and tree canopies (<see cref="VisibilityBlockerIndex"/>)
/// hide it in proportion to how much of them the line crosses. Read-only, so queries may run on any thread.
/// </summary>
/// <param name="collision">The raid's collision; without, nothing blocks.</param>
/// <param name="blockers">The raid's bushes and canopies; without, nothing conceals.</param>
public sealed class SightLines(CollisionWorld? collision, VisibilityBlockerIndex? blockers)
{
    // The line stops this far short of its end, so the surface the target stands on or touches does not block it.
    private const double EndGap = 5;

    /// <summary>How clearly the far end of a sight line shows.</summary>
    /// <param name="eye">Where the line starts, in world centimetres.</param>
    /// <param name="target">Where it ends, in world centimetres.</param>
    /// <param name="concealmentLength">Length of bush along the line, in centimetres, that hides the end completely; 0 for bushes that do not hide.</param>
    /// <returns>0 when blocked, else 1 less the share of <paramref name="concealmentLength"/> the line crosses, at least 0.</returns>
    public double Clearness(Vector3D eye, Vector3D target, double concealmentLength)
    {
        double dx = target.X - eye.X;
        double dy = target.Y - eye.Y;
        double dz = target.Z - eye.Z;
        double length = Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
        if (collision is not null && length > EndGap
            && collision.Raycast(eye, new Vector3((float)dx, (float)dy, (float)dz), length - EndGap, GameCollisionChannels.AiVisibility, CollisionComplexity.Simple) is not null)
        {
            return 0;
        }

        return blockers is null || !(concealmentLength > 0) ? 1 : Math.Max(0, 1 - (blockers.CrossedLength(eye, target) / concealmentLength));
    }
}
