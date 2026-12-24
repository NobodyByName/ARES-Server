using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>
/// A jump in two stages: it is thrown to a place above and a little before its target, then loses its speed along the ground
/// and is pulled down hard onto it.
/// </summary>
/// <param name="Velocity">What it is thrown with, in centimetres per second.</param>
/// <param name="RiseSeconds">How long the first stage takes.</param>
/// <param name="FallFactor">How many times its weight pulls it down in the second, on top of its weight.</param>
/// <param name="Top">Where the first stage ends, in world centimetres.</param>
/// <param name="Landing">The ground it is to land on.</param>
internal readonly record struct ArcJumpPlan(Double3 Velocity, double RiseSeconds, double FallFactor, Double3 Top, Double3 Landing)
{
    // The airtime counts how far behind its target it lands this often on top of the way there.
    private const double BehindShare = 3.5;

    // The ball that must fit through the map along both stages, in centimetres.
    private const double PassRadius = 100;

    // Pieces the curve of the first stage is checked in.
    private const int Pieces = 8;

    /// <summary>The jump onto a target.</summary>
    /// <param name="jump">How the ARC jumps (game data).</param>
    /// <param name="from">Its middle, in world centimetres.</param>
    /// <param name="target">The ground below the target.</param>
    /// <param name="targetVelocity">How the target moves.</param>
    /// <returns>The jump, or null when it would have to be thrown harder or more steeply than it can be.</returns>
    public static ArcJumpPlan? Onto(ArcJump jump, Double3 from, Double3 target, Double3 targetVelocity)
    {
        Double3 way = target - from;
        double far = way.Length();
        double steep = far > 0 ? Math.Abs(Math.Asin(Math.Clamp(way.Z / far, -1, 1))) * 180 / Math.PI : 0;
        double behind = FloatCurve.Evaluate(jump.BehindOffset, steep, 0);
        double seconds = FloatCurve.Evaluate(jump.Airtime, far + (BehindShare * behind), ArcJumpDefaults.AirtimeSeconds);
        double speed = targetVelocity.Length();
        Double3 moved = targetVelocity * (FloatCurve.Evaluate(jump.Prediction, seconds, 0) * (speed > 0 ? Math.Min(1, ArcJumpDefaults.TargetSpeed / speed) : 0));
        Double3 landing = target + (ArcHoverMath.SafeNormal2D(way) * behind);
        Double3 top = landing + (ArcHoverMath.SafeNormal2D(from - landing) * jump.TargetOffset) + (ArcHoverMath.Up * jump.HeightAboveTarget) + moved;
        return To(jump, from, top, landing + moved, seconds);
    }

    /// <summary>The jump to a place in the air, and down from there.</summary>
    /// <param name="jump">How the ARC jumps (game data).</param>
    /// <param name="from">Its middle, in world centimetres.</param>
    /// <param name="top">The place.</param>
    /// <returns>The jump, or null when it would have to be thrown harder or more steeply than it can be.</returns>
    public static ArcJumpPlan? Over(ArcJump jump, Double3 from, Double3 top) =>
        To(jump, from, top, top, FloatCurve.Evaluate(jump.Airtime, (top - from).Length(), ArcJumpDefaults.AirtimeSeconds));

    /// <summary>Whether it passes through the map on its way.</summary>
    /// <param name="collision">The map's collision, or null.</param>
    /// <param name="from">Its middle, in world centimetres.</param>
    /// <param name="height">How high its middle is above the ground it stands on, in centimetres.</param>
    /// <returns>Whether nothing is in its way.</returns>
    public bool Fits(CollisionWorld? collision, Double3 from, double height)
    {
        if (collision is null)
        {
            return true;
        }

        Double3 at = from;
        for (int piece = 1; piece <= Pieces; piece++)
        {
            double time = RiseSeconds * piece / Pieces;
            Double3 next = from + (Velocity * time) + (ArcHoverMath.Up * (0.5 * ArcHoverTuning.GravityZ * time * time));
            if (Blocked(collision, at, next))
            {
                return false;
            }

            at = next;
        }

        return !Blocked(collision, at, Landing + (ArcHoverMath.Up * height));
    }

    private static bool Blocked(CollisionWorld collision, Double3 from, Double3 to) =>
        collision.SweepSphere(from.ToVector3D(), to.ToVector3D(), PassRadius, GameCollisionChannels.Minion, CollisionComplexity.Simple) is not null;

    private static ArcJumpPlan? To(ArcJump jump, Double3 from, Double3 top, Double3 landing, double seconds)
    {
        Double3 velocity = ((top - from) * (1 / seconds)) - (ArcHoverMath.Up * (0.5 * ArcHoverTuning.GravityZ * seconds));
        double speed = velocity.Length();
        double angle = speed > 0 ? Math.Asin(Math.Clamp(velocity.Z / speed, -1, 1)) * 180 / Math.PI : 0;
        return speed <= jump.MaxLaunchSpeed && angle <= jump.MaxLaunchAngle ? new ArcJumpPlan(velocity, seconds, jump.FallFactor, top, landing) : null;
    }
}
