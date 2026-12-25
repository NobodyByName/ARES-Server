using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>Double-precision rotation math for hovering ARCs, with the engine's conventions (centimetres, degrees, Z up).</summary>
internal static class ArcHoverMath
{
    /// <summary>World up.</summary>
    public static readonly Double3 Up = new(0, 0, 1);

    // Squared length below which a vector has no direction (the engine's safe-normal tolerance).
    private const double NormalTolerance = 1e-8;

    /// <summary>The vector scaled to unit length, or zero when it is too short to have a direction.</summary>
    public static Double3 SafeNormal(Double3 value)
    {
        double squared = value.LengthSquared();
        return squared < NormalTolerance ? default : value * (1 / Math.Sqrt(squared));
    }

    /// <summary>The Hamilton product: the rotation <paramref name="right"/> followed by <paramref name="left"/>.</summary>
    public static Quaternion Multiply(Quaternion left, Quaternion right) => new(
        (left.W * right.X) + (left.X * right.W) + (left.Y * right.Z) - (left.Z * right.Y),
        (left.W * right.Y) - (left.X * right.Z) + (left.Y * right.W) + (left.Z * right.X),
        (left.W * right.Z) + (left.X * right.Y) - (left.Y * right.X) + (left.Z * right.W),
        (left.W * right.W) - (left.X * right.X) - (left.Y * right.Y) - (left.Z * right.Z));

    /// <summary>The rotation that undoes another.</summary>
    /// <param name="value">The rotation (unit).</param>
    /// <returns>Its inverse.</returns>
    public static Quaternion Inverse(Quaternion value) => new(-value.X, -value.Y, -value.Z, value.W);

    /// <summary>The quaternion scaled to unit length (identity when it has none).</summary>
    public static Quaternion Normalize(Quaternion value)
    {
        double length = Math.Sqrt((value.X * value.X) + (value.Y * value.Y) + (value.Z * value.Z) + (value.W * value.W));
        return length > 0 ? new Quaternion(value.X / length, value.Y / length, value.Z / length, value.W / length) : Quaternion.Identity;
    }

    /// <summary>Rotates a vector by a unit quaternion.</summary>
    public static Double3 Rotate(Quaternion rotation, Double3 vector)
    {
        Double3 axis = new(rotation.X, rotation.Y, rotation.Z);
        Double3 twice = Double3.Cross(axis, vector) * 2;
        return vector + (twice * rotation.W) + Double3.Cross(axis, twice);
    }

    /// <summary>Rotates a vector by the inverse of a unit quaternion.</summary>
    public static Double3 RotateInverse(Quaternion rotation, Double3 vector) =>
        Rotate(new Quaternion(-rotation.X, -rotation.Y, -rotation.Z, rotation.W), vector);

    /// <summary>Rotates a vector about an axis by an angle in degrees (the engine's <c>RotateAngleAxis</c>; a zero axis only scales it).</summary>
    public static Double3 RotateAngleAxis(Double3 vector, double degrees, Double3 axis)
    {
        (double s, double c) = Math.SinCos(degrees * Math.PI / 180);
        double xx = axis.X * axis.X;
        double yy = axis.Y * axis.Y;
        double zz = axis.Z * axis.Z;
        double xy = axis.X * axis.Y;
        double yz = axis.Y * axis.Z;
        double zx = axis.Z * axis.X;
        double xs = axis.X * s;
        double ys = axis.Y * s;
        double zs = axis.Z * s;
        double omc = 1 - c;
        return new Double3(
            (((omc * xx) + c) * vector.X) + (((omc * xy) - zs) * vector.Y) + (((omc * zx) + ys) * vector.Z),
            (((omc * xy) + zs) * vector.X) + (((omc * yy) + c) * vector.Y) + (((omc * yz) - xs) * vector.Z),
            (((omc * zx) - ys) * vector.X) + (((omc * yz) + xs) * vector.Y) + (((omc * zz) + c) * vector.Z));
    }

    /// <summary>The rotation of an engine rotator (degrees), as the engine's <c>FRotator::Quaternion</c>.</summary>
    public static Quaternion FromRotator(Rotator rotator)
    {
        (double sp, double cp) = Math.SinCos(rotator.Pitch * Math.PI / 360);
        (double sy, double cy) = Math.SinCos(rotator.Yaw * Math.PI / 360);
        (double sr, double cr) = Math.SinCos(rotator.Roll * Math.PI / 360);
        return new Quaternion(
            (cr * sp * sy) - (sr * cp * cy),
            (-cr * sp * cy) - (sr * cp * sy),
            (cr * cp * sy) - (sr * sp * cy),
            (cr * cp * cy) + (sr * sp * sy));
    }

    /// <summary>The engine rotator (degrees) of a unit quaternion, as the engine's <c>FQuat::Rotator</c>.</summary>
    public static Rotator ToRotator(Quaternion rotation)
    {
        const double SingularityThreshold = 0.4999995;
        const double ToDegrees = 180 / Math.PI;
        double singularity = (rotation.Z * rotation.X) - (rotation.W * rotation.Y);
        double yawY = 2 * ((rotation.W * rotation.Z) + (rotation.X * rotation.Y));
        double yawX = 1 - (2 * ((rotation.Y * rotation.Y) + (rotation.Z * rotation.Z)));
        double yaw = Math.Atan2(yawY, yawX) * ToDegrees;
        switch (singularity)
        {
            case < -SingularityThreshold:
                return new Rotator(-90, yaw, NormalizeAxis(-yaw - (2 * Math.Atan2(rotation.X, rotation.W) * ToDegrees)));
            case > SingularityThreshold:
                return new Rotator(90, yaw, NormalizeAxis(yaw - (2 * Math.Atan2(rotation.X, rotation.W) * ToDegrees)));
        }

        double pitch = Math.Asin(2 * singularity) * ToDegrees;
        double roll = Math.Atan2(-2 * ((rotation.W * rotation.X) + (rotation.Y * rotation.Z)), 1 - (2 * ((rotation.X * rotation.X) + (rotation.Y * rotation.Y)))) * ToDegrees;
        return new Rotator(pitch, yaw, roll);
    }

    /// <summary>
    /// The forward axis of the rotation whose up axis is <paramref name="z"/> and whose forward axis lies toward
    /// <paramref name="x"/> (the engine's <c>MakeFromZX</c>), with the engine's fallback when the two are parallel.
    /// </summary>
    public static Double3 ForwardFromZx(Double3 z, Double3 x)
    {
        Double3 newZ = SafeNormal(z);
        Double3 norm = SafeNormal(x);
        if (Math.Abs(Double3.Dot(newZ, norm)) > 1 - 1e-4)
        {
            norm = Math.Abs(newZ.Z) < 1 - 1e-4 ? new Double3(0, 0, 1) : new Double3(1, 0, 0);
        }

        Double3 newY = SafeNormal(Double3.Cross(newZ, norm));
        return Double3.Cross(newY, newZ);
    }

    /// <summary>
    /// The rotation whose up axis is <paramref name="z"/> and whose forward axis lies toward <paramref name="x"/> (the
    /// engine's <c>FQuat::MakeFromZX</c>).
    /// </summary>
    public static Quaternion FromZx(Double3 z, Double3 x)
    {
        Double3 up = SafeNormal(z);
        if (up.LengthSquared() == 0)
        {
            up = Up;
        }

        Double3 forward = ForwardFromZx(up, x);
        Double3 right = Double3.Cross(up, forward);
        double trace = forward.X + right.Y + up.Z;
        Quaternion rotation;
        if (trace > 0)
        {
            double s = 0.5 / Math.Sqrt(trace + 1);
            rotation = new Quaternion((right.Z - up.Y) * s, (up.X - forward.Z) * s, (forward.Y - right.X) * s, 0.25 / s);
        }
        else if (forward.X > right.Y && forward.X > up.Z)
        {
            double s = 2 * Math.Sqrt(1 + forward.X - right.Y - up.Z);
            rotation = new Quaternion(0.25 * s, (right.X + forward.Y) / s, (up.X + forward.Z) / s, (right.Z - up.Y) / s);
        }
        else if (right.Y > up.Z)
        {
            double s = 2 * Math.Sqrt(1 + right.Y - forward.X - up.Z);
            rotation = new Quaternion((right.X + forward.Y) / s, 0.25 * s, (up.Y + right.Z) / s, (up.X - forward.Z) / s);
        }
        else
        {
            double s = 2 * Math.Sqrt(1 + up.Z - forward.X - right.Y);
            rotation = new Quaternion((up.X + forward.Z) / s, (up.Y + right.Z) / s, 0.25 * s, (forward.Y - right.X) / s);
        }

        return Normalize(rotation);
    }

    /// <summary>The shortest rotation taking one unit vector to another (the engine's <c>FQuat::FindBetweenNormals</c>).</summary>
    public static Quaternion FindBetween(Double3 from, Double3 to)
    {
        double w = 1 + Double3.Dot(from, to);
        return w >= 1e-6
            ? Normalize(new Quaternion((from.Y * to.Z) - (from.Z * to.Y), (from.Z * to.X) - (from.X * to.Z), (from.X * to.Y) - (from.Y * to.X), w))
            : Normalize(Math.Abs(from.X) > Math.Abs(from.Y) ? new Quaternion(-from.Z, 0, from.X, 0) : new Quaternion(0, -from.Z, from.Y, 0));
    }

    /// <summary>
    /// A rotation a share of the way from one to another along the shorter way, by blending the quaternions and normalizing
    /// (the engine's <c>FQuat::FastLerp</c>).
    /// </summary>
    public static Quaternion FastLerp(Quaternion from, Quaternion to, double share)
    {
        double bias = (from.X * to.X) + (from.Y * to.Y) + (from.Z * to.Z) + (from.W * to.W) >= 0 ? 1 : -1;
        double keep = bias * (1 - share);
        return Normalize(new Quaternion(
            (to.X * share) + (from.X * keep),
            (to.Y * share) + (from.Y * keep),
            (to.Z * share) + (from.Z * keep),
            (to.W * share) + (from.W * keep)));
    }

    /// <summary>The rotation a share of the way from one to another along the shorter way, at an even pace (the engine's <c>FQuat::Slerp</c>).</summary>
    public static Quaternion Slerp(Quaternion from, Quaternion to, double share)
    {
        double cosine = (from.X * to.X) + (from.Y * to.Y) + (from.Z * to.Z) + (from.W * to.W);
        double near = Math.Abs(cosine);
        double angle = Math.Acos(Math.Min(near, 1));
        (double keep, double take) = near < 0.9999 ? (Math.Sin((1 - share) * angle) / Math.Sin(angle), Math.Sin(share * angle) / Math.Sin(angle)) : (1 - share, share);
        take = cosine < 0 ? -take : take;
        return Normalize(new Quaternion(
            (from.X * keep) + (to.X * take),
            (from.Y * keep) + (to.Y * take),
            (from.Z * keep) + (to.Z * take),
            (from.W * keep) + (to.W * take)));
    }

    /// <summary>The horizontal part of a vector scaled to unit length, or zero (the engine's <c>GetSafeNormal2D</c>).</summary>
    public static Double3 SafeNormal2D(Double3 value) => SafeNormal(value with { Z = 0 });

    /// <summary>The angle between two unit vectors, in degrees.</summary>
    public static double Angle(Double3 from, Double3 to) => Math.Acos(Math.Clamp(Double3.Dot(from, to), -1, 1)) * 180 / Math.PI;

    /// <summary>A unit vector turned toward another by at most some degrees.</summary>
    /// <param name="from">The vector.</param>
    /// <param name="to">The other one.</param>
    /// <param name="most">How far it turns at most, in degrees.</param>
    /// <param name="around">The axis it turns around when the two are opposite.</param>
    /// <returns>The turned vector.</returns>
    public static Double3 Toward(Double3 from, Double3 to, double most, Double3 around)
    {
        if (Angle(from, to) <= most)
        {
            return to;
        }

        Double3 axis = Double3.Cross(from, to);
        return RotateAngleAxis(from, most, axis.LengthSquared() > 1e-9 ? axis.Normalized() : around).Normalized();
    }

    /// <summary>A random unit vector, uniform over the sphere (the engine's <c>FMath::VRand</c>).</summary>
    public static Double3 RandomUnit(Random random)
    {
        double z = (2 * random.NextDouble()) - 1;
        double angle = 2 * Math.PI * random.NextDouble();
        double ring = Math.Sqrt(Math.Max(0, 1 - (z * z)));
        return new Double3(ring * Math.Cos(angle), ring * Math.Sin(angle), z);
    }

    /// <summary>An angle in degrees wrapped to (-180, 180].</summary>
    public static double NormalizeAxis(double degrees)
    {
        double wrapped = degrees % 360;
        return wrapped switch
        {
            > 180 => wrapped - 360,
            <= -180 => wrapped + 360,
            _ => wrapped,
        };
    }

    /// <summary>The engine's <c>FMath::Lerp</c>.</summary>
    public static double Lerp(double from, double to, double alpha) => from + ((to - from) * alpha);
}
