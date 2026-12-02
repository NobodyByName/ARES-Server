using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Actors;

/// <summary>The geometry of an ARC's shots: muzzle positions, lead, spread and whether a bullet's path crosses a capsule.</summary>
internal static class ArcGunnery
{
    private const double ToRadians = Math.PI / 180;

    // Squared length below which a vector has no direction.
    private const double NoLength = 1e-8;

    /// <summary>Where a muzzle socket is in the world: its mesh-space transform turned and moved by the ARC's pose.</summary>
    /// <param name="pose">The ARC's pose (its mesh at the actor's origin, unrotated).</param>
    /// <param name="socket">The socket's transform in mesh space.</param>
    /// <returns>The muzzle, in world centimetres.</returns>
    public static Vector3D Muzzle(ArcPose pose, Transform socket)
    {
        Vector3D local = new(socket.Translation.X, socket.Translation.Y, socket.Translation.Z);
        Vector3D turned = new Rotator(pose.Pitch / ToRadians, pose.Yaw / ToRadians, pose.Roll / ToRadians).Rotate(local);
        return Add(pose.Location, turned, 1);
    }

    /// <summary>
    /// Where to aim to meet a moving target: its centre moved along its velocity for the bullet's flight time (refined once
    /// for the longer flight), the move scaled by the prediction weight, and turned back toward the centre so that the aim
    /// bends no more than the deviation limit from it.
    /// </summary>
    /// <param name="muzzle">The muzzle, in world centimetres.</param>
    /// <param name="centre">The target's centre, in world centimetres.</param>
    /// <param name="velocity">The target's velocity, in centimetres per second.</param>
    /// <param name="muzzleSpeed">The bullet's speed, in centimetres per second.</param>
    /// <param name="weight">Share of the predicted move to aim with.</param>
    /// <param name="maxDeviationDegrees">Most the aim may bend from the centre, in degrees.</param>
    /// <returns>The aim point, in world centimetres.</returns>
    public static Vector3D Lead(Vector3D muzzle, Vector3D centre, Vector3D velocity, double muzzleSpeed, double weight, double maxDeviationDegrees)
    {
        double flight = Distance(muzzle, centre) / muzzleSpeed;
        Vector3D predicted = Add(centre, velocity, flight * weight);
        flight = Distance(muzzle, predicted) / muzzleSpeed;
        predicted = Add(centre, velocity, flight * weight);
        Vector3D toCentre = Sub(centre, muzzle);
        Vector3D toPredicted = Sub(predicted, muzzle);
        double length = Length(toPredicted);
        if (!(Length(toCentre) > 0) || !(length > 0))
        {
            return predicted;
        }

        Vector3D from = Scale(toCentre, 1 / Length(toCentre));
        Vector3D to = Scale(toPredicted, 1 / length);
        double angle = Math.Acos(Math.Clamp(Dot(from, to), -1, 1));
        double limit = maxDeviationDegrees * ToRadians;
        if (angle <= limit)
        {
            return predicted;
        }

        // The direction the limit away from the centre, on the arc toward the predicted point.
        double sine = Math.Sin(angle);
        Vector3D bent = Add(Scale(from, Math.Sin(angle - limit) / sine), to, Math.Sin(limit) / sine);
        return Add(muzzle, bent, length);
    }

    /// <summary>The unit direction from a muzzle to an aim point; the ARC's heading when they coincide.</summary>
    /// <param name="muzzle">The muzzle.</param>
    /// <param name="aimPoint">The aim point.</param>
    /// <param name="pose">The ARC's pose.</param>
    /// <returns>The direction.</returns>
    public static Vector3D Direction(Vector3D muzzle, Vector3D aimPoint, ArcPose pose)
    {
        Vector3D toward = Sub(aimPoint, muzzle);
        double length = Length(toward);
        return length * length > NoLength ? Scale(toward, 1 / length) : new Vector3D(Math.Cos(pose.Yaw), Math.Sin(pose.Yaw), 0);
    }

    /// <summary>A direction drawn uniformly within a cone around a unit direction.</summary>
    /// <param name="direction">The cone's axis (unit).</param>
    /// <param name="halfAngleDegrees">The cone's half angle, in degrees.</param>
    /// <param name="random">The draw.</param>
    /// <returns>The drawn unit direction.</returns>
    public static Vector3D Spread(Vector3D direction, double halfAngleDegrees, Random random)
    {
        double cosine = 1 - (random.NextDouble() * (1 - Math.Cos(halfAngleDegrees * ToRadians)));
        double sine = Math.Sqrt(Math.Max(0, 1 - (cosine * cosine)));
        double around = random.NextDouble() * 2 * Math.PI;
        // Two unit axes square to the direction.
        Vector3D helper = Math.Abs(direction.Z) < 0.9 ? new Vector3D(0, 0, 1) : new Vector3D(1, 0, 0);
        Vector3D side = Normalize(Cross(direction, helper));
        Vector3D up = Cross(side, direction);
        return Add(Add(Scale(direction, cosine), side, sine * Math.Cos(around)), up, sine * Math.Sin(around));
    }

    /// <summary>Whether a straight path comes within a vertical capsule.</summary>
    /// <param name="start">The path's start.</param>
    /// <param name="end">The path's end.</param>
    /// <param name="centre">The capsule's centre.</param>
    /// <param name="radius">The capsule's radius.</param>
    /// <param name="halfHeight">Half the capsule's height, caps included.</param>
    /// <returns>True when the path passes within the capsule.</returns>
    public static bool PassesCapsule(Vector3D start, Vector3D end, Vector3D centre, double radius, double halfHeight)
    {
        double axis = Math.Max(halfHeight - radius, 0);
        Vector3D bottom = centre with { Z = centre.Z - axis };
        Vector3D top = centre with { Z = centre.Z + axis };
        return SegmentDistance(start, end, bottom, top) <= radius;
    }

    // Shortest distance between two segments.
    private static double SegmentDistance(Vector3D p1, Vector3D q1, Vector3D p2, Vector3D q2)
    {
        Vector3D d1 = Sub(q1, p1);
        Vector3D d2 = Sub(q2, p2);
        Vector3D r = Sub(p1, p2);
        double a = Dot(d1, d1);
        double e = Dot(d2, d2);
        double f = Dot(d2, r);
        double s;
        double t;
        switch (a)
        {
            case <= NoLength when e <= NoLength:
                return Distance(p1, p2);
            case <= NoLength:
                (s, t) = (0, Math.Clamp(f / e, 0, 1));
                break;
            default:
            {
                double c = Dot(d1, r);
                if (e <= NoLength)
                {
                    (s, t) = (Math.Clamp(-c / a, 0, 1), 0);
                }
                else
                {
                    double b = Dot(d1, d2);
                    double denominator = (a * e) - (b * b);
                    s = denominator > 0 ? Math.Clamp(((b * f) - (c * e)) / denominator, 0, 1) : 0;
                    t = ((b * s) + f) / e;
                    (s, t) = t switch
                    {
                        < 0 => (Math.Clamp(-c / a, 0, 1), 0),
                        > 1 => (Math.Clamp((b - c) / a, 0, 1), 1),
                        _ => (s, t),
                    };
                }

                break;
            }
        }

        return Distance(Add(p1, d1, s), Add(p2, d2, t));
    }

    private static Vector3D Add(Vector3D a, Vector3D b, double scale) => new(a.X + (b.X * scale), a.Y + (b.Y * scale), a.Z + (b.Z * scale));

    private static Vector3D Sub(Vector3D a, Vector3D b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    private static Vector3D Scale(Vector3D a, double scale) => new(a.X * scale, a.Y * scale, a.Z * scale);

    private static double Dot(Vector3D a, Vector3D b) => (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);

    private static Vector3D Cross(Vector3D a, Vector3D b) => new((a.Y * b.Z) - (a.Z * b.Y), (a.Z * b.X) - (a.X * b.Z), (a.X * b.Y) - (a.Y * b.X));

    private static double Length(Vector3D a) => Math.Sqrt(Dot(a, a));

    private static Vector3D Normalize(Vector3D a) => Scale(a, 1 / Length(a));

    private static double Distance(Vector3D a, Vector3D b) => Length(Sub(a, b));
}
