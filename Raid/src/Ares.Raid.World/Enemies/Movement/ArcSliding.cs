using Ares.Raid.World.Collision;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>How a ball that falls moves through the map: to a surface, then along it, losing speed as it rubs.</summary>
internal static class ArcSliding
{
    // The gap kept from surfaces (cm), and the sweeps of one step's move: to a surface, then along up to two more.
    private const double ContactGap = 0.5;
    private const int SlidePasses = 3;

    // How far from a ball that lies still what it lies on may be.
    private const double TouchDistance = 2;

    // The share of the speed into a surface that it loses along the surface.
    private const double Friction = 0.6;

    /// <summary>Moves a ball.</summary>
    /// <param name="collision">The map's collision, or null to move through everything.</param>
    /// <param name="radius">Its radius, in centimetres.</param>
    /// <param name="at">Its middle; moved.</param>
    /// <param name="rest">How far it is to go.</param>
    /// <param name="velocity">Its velocity; what went into a surface is taken out, with friction.</param>
    /// <returns>Whether it touched something.</returns>
    public static bool Move(CollisionWorld? collision, double radius, ref Double3 at, Double3 rest, ref Double3 velocity)
    {
        if (collision is null)
        {
            at += rest;
            return false;
        }

        bool touching = false;
        for (int pass = 0; pass < SlidePasses && rest.LengthSquared() > 1e-6; pass++)
        {
            CollisionHit? found = collision.SweepSphere(at.ToVector3D(), (at + rest).ToVector3D(), radius, GameCollisionChannels.Minion, CollisionComplexity.Simple);
            if (found is not { } hit)
            {
                at += rest;
                break;
            }

            touching = true;
            Double3 normal = Double3.From(hit.Normal);
            if (hit.StartPenetrating)
            {
                // It began inside something: it is pushed out of it.
                at += normal * (hit.PenetrationDepth + ContactGap);
            }
            else
            {
                double length = rest.Length();
                Double3 travel = rest * (Math.Max(0, hit.Distance - ContactGap) / length);
                (at, rest) = (at + travel, rest - travel);
            }

            rest -= normal * Math.Min(0, Double3.Dot(rest, normal));
            velocity = Rub(velocity, normal);
        }

        return touching;
    }

    /// <summary>Whether a ball that lies still, or one at each end of a long part, lay on or against placed bodies that are gone.</summary>
    /// <param name="collision">The map's collision, or null for none.</param>
    /// <param name="gone">The bodies (<see cref="DoorCollision.TakeGone"/>).</param>
    /// <param name="from">The ball's middle, or the first one's.</param>
    /// <param name="to">The same, or the other one's.</param>
    /// <param name="radius">The radius, in centimetres.</param>
    /// <returns>True when it has to fall again.</returns>
    public static bool LayOn(CollisionWorld? collision, IReadOnlyList<int> gone, Double3 from, Double3 to, double radius) =>
        collision?.Touches(gone, from.ToVector3D(), to.ToVector3D(), radius + TouchDistance) == true;

    /// <summary>What is left of a velocity after a touch: nothing into the surface, and less along it the harder the touch was.</summary>
    /// <param name="velocity">The velocity.</param>
    /// <param name="normal">The surface's normal.</param>
    /// <returns>The velocity after it.</returns>
    public static Double3 Rub(Double3 velocity, Double3 normal)
    {
        double into = -Double3.Dot(velocity, normal);
        if (into <= 0)
        {
            return velocity;
        }

        Double3 along = velocity + (normal * into);
        double speed = along.Length();
        return speed > 0 ? along * (1 - (Math.Min(speed, Friction * into) / speed)) : along;
    }
}
