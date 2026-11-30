using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Actors;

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
