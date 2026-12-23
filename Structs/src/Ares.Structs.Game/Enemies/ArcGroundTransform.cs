using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// The transform variable of an ARC that moves on the ground, in its blackboard's <see cref="ArcBlackboard.TransformSlot"/>.
/// It holds what a flying ARC's does (<see cref="ArcTransform"/>, whose field numbers and ranges it shares), with the
/// surface track the ARC draws in place of the thruster forces. The rotation is the body's: a rolling ARC's turns with the
/// ball, and where it faces is in its turret aim (<see cref="ArcPartFacing"/>).
/// </summary>
/// <param name="Rotation">The body's world rotation (build it with <see cref="PendulumRotations"/> and <see cref="RotationField"/>).</param>
/// <param name="Velocity">Its velocity, in centimetres per second; each axis is held to what its field can say.</param>
/// <param name="AngularVelocity">
/// Its angular velocity about the world axes, in radians per second. Each axis is held to what its field can say, on its
/// own: a ball rolling along one axis faster than <see cref="ArcTransform.AngularVelocityRangeDegrees"/> keeps the exact
/// value of the others.
/// </param>
/// <param name="Location">Its world location, in centimetres.</param>
/// <param name="SurfaceTrackMoverId">Which mover of the surface tracks it is, below <see cref="MaxSurfaceTrackMoverId"/>; an ARC keeps its number.</param>
public sealed record ArcGroundTransform(PendulumQuaternion Rotation, Vector3D Velocity, Vector3D AngularVelocity, Vector3D Location, int SurfaceTrackMoverId)
{
    /// <summary>Descriptor of the ground transform variable.</summary>
    public const int DescriptorId = 117;

    /// <summary>Field of the surface track mover id.</summary>
    public const int SurfaceTrackMoverIdField = 10;

    /// <summary>The mover ids end below this.</summary>
    public const int MaxSurfaceTrackMoverId = 1024;

    private static readonly IReadOnlyList<PendulumField> s_fields = PendulumRegistry.Descriptors[DescriptorId].Fields;

    /// <summary>The rotation field, for <see cref="PendulumRotations"/>.</summary>
    public static PendulumQuaternionField RotationField => (PendulumQuaternionField)s_fields[ArcTransform.RotationField];

    /// <summary>Quantization of each location axis.</summary>
    public static PendulumRange LocationRange => ArcMotionFields.LocationRange;

    /// <summary>The variable's values that differ from its defaults.</summary>
    /// <returns>The values.</returns>
    public IReadOnlyList<PendulumValue> Values()
    {
        if (SurfaceTrackMoverId is < 0 or >= MaxSurfaceTrackMoverId)
        {
            throw new ArgumentException("Surface track mover id outside its field");
        }

        List<PendulumValue> values = ArcMotionFields.Values(s_fields, Rotation, Velocity, AngularVelocity, Location);
        ArcMotionFields.Add(s_fields, values, SurfaceTrackMoverIdField, (ulong)SurfaceTrackMoverId);
        return values;
    }

    /// <summary>Reads a transform from the variable's value bytes.</summary>
    /// <param name="value">The value bytes (the descriptor's size).</param>
    /// <returns>The transform.</returns>
    public static ArcGroundTransform Read(byte[] value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new ArcGroundTransform(
            PendulumCodec.Quaternion(RotationField, value),
            ArcMotionFields.Velocity(s_fields, value, ArcTransform.VelocityXField),
            ArcMotionFields.AngularVelocity(s_fields, value),
            ArcMotionFields.Location(s_fields, value),
            (int)PendulumCodec.Integer(s_fields[SurfaceTrackMoverIdField], value));
    }
}
