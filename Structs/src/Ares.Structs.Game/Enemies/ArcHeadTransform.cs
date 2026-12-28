using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// The transform variable of a rolling ARC whose head the client holds by its movement state, in its blackboard's
/// <see cref="ArcBlackboard.TransformSlot"/>. It holds what another rolling ARC's does (<see cref="ArcGroundTransform"/>)
/// and where its head looks. The client reads the head from it in every frame of the ARC's life without checking that it is
/// there, in the one loop that updates every ARC: such an ARC must never have another transform variable.
/// The turns of its two wheels (fields 12 and 13) stay at their defaults.
/// </summary>
/// <param name="Rotation">The body's world rotation, which turns with the ball (build it with <see cref="PendulumRotations"/> and <see cref="RotationField"/>).</param>
/// <param name="Velocity">Its velocity, in centimetres per second; each axis is held to what its field can say.</param>
/// <param name="AngularVelocity">Its angular velocity about the world axes, in radians per second; each axis is held to what its field can say.</param>
/// <param name="Location">Its world location, in centimetres.</param>
/// <param name="Head">Where its head looks, in degrees. Its roll is not sent.</param>
/// <param name="SurfaceTrackMoverId">Which mover of the surface tracks it is, below <see cref="ArcGroundTransform.MaxSurfaceTrackMoverId"/>; an ARC keeps its number.</param>
public sealed record ArcHeadTransform(PendulumQuaternion Rotation, Vector3D Velocity, Vector3D AngularVelocity, Vector3D Location, Rotator Head, int SurfaceTrackMoverId)
{
    /// <summary>Descriptor of the variable.</summary>
    public const int DescriptorId = 113;

    /// <summary>Field of the head's yaw.</summary>
    public const int YawField = 10;

    /// <summary>Field of the head's pitch.</summary>
    public const int PitchField = 11;

    /// <summary>Field of the surface track mover id.</summary>
    public const int SurfaceTrackMoverIdField = 14;

    private static readonly IReadOnlyList<PendulumField> s_fields = PendulumRegistry.Descriptors[DescriptorId].Fields;

    /// <summary>The rotation field, for <see cref="PendulumRotations"/>.</summary>
    public static PendulumQuaternionField RotationField => (PendulumQuaternionField)s_fields[ArcTransform.RotationField];

    /// <summary>Quantization of the head's yaw, in degrees.</summary>
    public static PendulumRange YawRange { get; } = new(-180, 180, 8);

    /// <summary>Quantization of the head's pitch, in degrees.</summary>
    public static PendulumRange PitchRange { get; } = new(-90, 90, 7);

    /// <summary>The variable's values that differ from its defaults.</summary>
    /// <returns>The values.</returns>
    public IReadOnlyList<PendulumValue> Values()
    {
        if (SurfaceTrackMoverId is < 0 or >= ArcGroundTransform.MaxSurfaceTrackMoverId)
        {
            throw new ArgumentException("Surface track mover id outside its field");
        }

        List<PendulumValue> values = ArcMotionFields.Values(s_fields, Rotation, Velocity, AngularVelocity, Location);
        ArcMotionFields.Add(s_fields, values, YawField, YawRange.Quantize(Math.IEEERemainder(Head.Yaw, 360)));
        ArcMotionFields.Add(s_fields, values, PitchField, PitchRange.Quantize(Head.Pitch));
        ArcMotionFields.Add(s_fields, values, SurfaceTrackMoverIdField, (ulong)SurfaceTrackMoverId);
        return values;
    }

    /// <summary>Reads a transform from the variable's value bytes.</summary>
    /// <param name="value">The value bytes (the descriptor's size).</param>
    /// <returns>The transform.</returns>
    public static ArcHeadTransform Read(byte[] value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new ArcHeadTransform(
            PendulumCodec.Quaternion(RotationField, value),
            ArcMotionFields.Velocity(s_fields, value, ArcTransform.VelocityXField),
            ArcMotionFields.AngularVelocity(s_fields, value),
            ArcMotionFields.Location(s_fields, value),
            new Rotator(
                PitchRange.Value(PendulumCodec.Integer(s_fields[PitchField], value)),
                YawRange.Value(PendulumCodec.Integer(s_fields[YawField], value)),
                0),
            (int)PendulumCodec.Integer(s_fields[SurfaceTrackMoverIdField], value));
    }
}
