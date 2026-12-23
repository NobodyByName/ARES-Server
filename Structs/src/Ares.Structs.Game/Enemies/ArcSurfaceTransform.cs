using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// The transform variable of an ARC that crawls over floors, walls and ceilings, in its blackboard's
/// <see cref="ArcBlackboard.TransformSlot"/>. It holds what a flying ARC's does (<see cref="ArcTransform"/>, whose field
/// numbers and ranges it shares), with its pull to the surface in place of the thruster forces.
/// </summary>
/// <param name="Rotation">The body's world rotation (build it with <see cref="PendulumRotations"/> and <see cref="RotationField"/>).</param>
/// <param name="Velocity">Its velocity, in centimetres per second; each axis is held to what its field can say.</param>
/// <param name="AngularVelocity">Its angular velocity about the world axes, in radians per second; each axis is held to what its field can say.</param>
/// <param name="Location">Its world location, in centimetres.</param>
/// <param name="Pull">
/// The direction into the surface it clings to, as long as the top speed of its gait, in centimetres per second, also while
/// it stands still or jumps; zero until it has moved.
/// </param>
public sealed record ArcSurfaceTransform(PendulumQuaternion Rotation, Vector3D Velocity, Vector3D AngularVelocity, Vector3D Location, Vector3D Pull)
{
    /// <summary>Descriptor of the surface transform variable.</summary>
    public const int DescriptorId = 18;

    /// <summary>First of the three fields of <see cref="Pull"/> (X, Y, Z), coded like a velocity.</summary>
    public const int PullXField = 10;

    private static readonly IReadOnlyList<PendulumField> s_fields = PendulumRegistry.Descriptors[DescriptorId].Fields;

    /// <summary>The rotation field, for <see cref="PendulumRotations"/>.</summary>
    public static PendulumQuaternionField RotationField => (PendulumQuaternionField)s_fields[ArcTransform.RotationField];

    /// <summary>The variable's values that differ from its defaults.</summary>
    /// <returns>The values.</returns>
    public IReadOnlyList<PendulumValue> Values()
    {
        List<PendulumValue> values = ArcMotionFields.Values(s_fields, Rotation, Velocity, AngularVelocity, Location);
        ArcMotionFields.AddVelocity(s_fields, values, PullXField, Pull);
        return values;
    }

    /// <summary>Reads a transform from the variable's value bytes.</summary>
    /// <param name="value">The value bytes (the descriptor's size).</param>
    /// <returns>The transform.</returns>
    public static ArcSurfaceTransform Read(byte[] value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new ArcSurfaceTransform(
            PendulumCodec.Quaternion(RotationField, value),
            ArcMotionFields.Velocity(s_fields, value, ArcTransform.VelocityXField),
            ArcMotionFields.AngularVelocity(s_fields, value),
            ArcMotionFields.Location(s_fields, value),
            ArcMotionFields.Velocity(s_fields, value, PullXField));
    }
}
