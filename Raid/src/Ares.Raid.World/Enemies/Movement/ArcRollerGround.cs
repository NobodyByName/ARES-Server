using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// The map as a rolling ARC meets it: sweeps of its ball, looks straight down, and how far a way stays rollable. Without
/// collision nothing is in its way.
/// </summary>
/// <param name="profile">How the ARC rolls.</param>
/// <param name="collision">The map's collision, or null.</param>
internal sealed class ArcRollerGround(ArcRollingProfile profile, CollisionWorld? collision)
{
    // Length of the pieces a way is looked at in (centimetres).
    private const double PieceLength = 60;

    private const CollisionChannel Channel = GameCollisionChannels.Minion;

    private static readonly PlacementFlags s_mask = CollisionChannelMask.Of(Channel);

    /// <summary>Whether there is any collision.</summary>
    public bool Exists => collision is not null;

    /// <summary>Least upward part of the normal of ground it can roll on.</summary>
    public double LeastFloorNormal { get; } = Math.Cos(profile.MaxSlope * Math.PI / 180);

    /// <summary>How many times it has asked the map anything.</summary>
    public long Queries { get; private set; }

    /// <summary>The first surface the ball meets on a move, or null.</summary>
    /// <param name="from">The ball's centre, in world centimetres.</param>
    /// <param name="move">The move.</param>
    public CollisionHit? Sweep(Double3 from, Double3 move)
    {
        if (collision is null)
        {
            return null;
        }

        Queries++;
        return collision.SweepSphere(from.ToVector3D(), (from + move).ToVector3D(), profile.BodyRadius, Channel, CollisionComplexity.Simple);
    }

    /// <summary>Whether the ball lay on or against placed bodies that are gone.</summary>
    /// <param name="gone">The bodies, by index in the map's placements.</param>
    /// <param name="center">The ball's centre, in world centimetres.</param>
    public bool LayOn(IReadOnlyList<int> gone, Double3 center) => ArcSliding.LayOn(collision, gone, center, center, profile.BodyRadius);

    /// <summary>The first surface straight below a point that it can roll on, or null when there is none or something steeper comes first.</summary>
    /// <param name="from">The point, in world centimetres.</param>
    /// <param name="depth">How far down to look, in centimetres.</param>
    /// <returns>The surface's height, or null.</returns>
    public double? FloorBelow(Double3 from, double depth)
    {
        if (collision is null)
        {
            return null;
        }

        Queries++;
        return collision.Raycast(from.ToVector3D(), -Vector3.UnitZ, depth, s_mask) is { } hit && hit.Normal.Z >= LeastFloorNormal ? hit.Point.Z : null;
    }

    /// <summary>
    /// How far it can roll straight on: up to a wall, a step too high for it, ground too steep or a ledge too deep. It looks
    /// at the way in pieces, following the ground, with the ball lifted over what it can climb. A ball that is inside
    /// something, as when a door closed on it, can roll out of it.
    /// </summary>
    /// <param name="center">The ball's centre, in world centimetres.</param>
    /// <param name="way">The way it rolls (level, unit length).</param>
    /// <param name="length">How far to look, in centimetres.</param>
    /// <param name="maxDrop">Deepest ledge it goes over, in centimetres.</param>
    /// <returns>The distance, at most <paramref name="length"/>.</returns>
    public double Clear(Double3 center, Double3 way, double length, double maxDrop)
    {
        if (collision is null)
        {
            return length;
        }

        double radius = profile.BodyRadius;
        double gone = 0;
        while (gone < length)
        {
            double piece = Math.Min(PieceLength, length - gone);
            Double3 next = center + (way * piece);
            Double3 above = next with { Z = center.Z + profile.StepHeight };
            if (FloorBelow(above, profile.StepHeight + radius + maxDrop) is not { } floor)
            {
                return gone;
            }

            next = next with { Z = floor + radius };
            Double3 lifted = center with { Z = Math.Max(center.Z, next.Z) + profile.StepHeight };
            if ((gone > 0 ? Sweep(lifted, way * piece) : SweepOut(lifted, way * piece)) is { } hit)
            {
                return gone + hit.Distance;
            }

            center = next;
            gone += piece;
        }

        return length;
    }

    // The first surface it meets on a move that may start inside something: that is in its way only deeper into it.
    private CollisionHit? SweepOut(Double3 from, Double3 move)
    {
        Queries++;
        return collision?.SweepSphereOut(from.ToVector3D(), (from + move).ToVector3D(), profile.BodyRadius, Channel, CollisionComplexity.Simple);
    }
}
