namespace Ares.Structs.Core.Geometry;

/// <summary>An engine rotation in degrees (<c>FRotator</c>), in its serialized order.</summary>
public readonly record struct Rotator(double Pitch, double Yaw, double Roll)
{
    /// <summary>Rotates a vector like the engine's rotation matrix of this rotator.</summary>
    /// <param name="vector">The vector.</param>
    /// <returns>The rotated vector.</returns>
    public Vector3D Rotate(Vector3D vector)
    {
        (Vector3D x, Vector3D y, Vector3D z) = Axes();
        return new Vector3D(
            (vector.X * x.X) + (vector.Y * y.X) + (vector.Z * z.X),
            (vector.X * x.Y) + (vector.Y * y.Y) + (vector.Z * z.Y),
            (vector.X * x.Z) + (vector.Y * y.Z) + (vector.Z * z.Z));
    }

    /// <summary>Undoes <see cref="Rotate"/>: a vector in the axes this rotator turns to.</summary>
    /// <param name="vector">The vector.</param>
    /// <returns>The vector rotated back.</returns>
    public Vector3D Unrotate(Vector3D vector)
    {
        (Vector3D x, Vector3D y, Vector3D z) = Axes();
        return new Vector3D(Dot(vector, x), Dot(vector, y), Dot(vector, z));
    }

    private static double Dot(Vector3D a, Vector3D b) => (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);

    // The rows of the engine's rotation matrix: where the forward, right and up axes point.
    private (Vector3D X, Vector3D Y, Vector3D Z) Axes()
    {
        (double sp, double cp) = Math.SinCos(Pitch * Math.PI / 180);
        (double sy, double cy) = Math.SinCos(Yaw * Math.PI / 180);
        (double sr, double cr) = Math.SinCos(Roll * Math.PI / 180);
        return (new Vector3D(cp * cy, cp * sy, sp),
            new Vector3D((sr * sp * cy) - (cr * sy), (sr * sp * sy) + (cr * cy), -sr * cp),
            new Vector3D(-((cr * sp * cy) + (sr * sy)), (cy * sr) - (cr * sp * sy), cr * cp));
    }
}
