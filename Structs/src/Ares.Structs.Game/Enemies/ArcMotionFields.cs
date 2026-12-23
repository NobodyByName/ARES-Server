using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// The fields every ARC's transform variable starts with, whatever its descriptor: rotation, velocity, angular velocity and
/// location, with the field numbers and ranges of <see cref="ArcTransform"/>.
/// </summary>
internal static class ArcMotionFields
{
    private const double DegreesPerRadian = 180 / Math.PI;

    /// <summary>Quantization of each location axis.</summary>
    public static PendulumRange LocationRange { get; } = new(-ArcTransform.PositionRange, ArcTransform.PositionRange, 24);

    /// <summary>The values of these fields that differ from their defaults.</summary>
    /// <param name="fields">The descriptor's fields.</param>
    /// <param name="rotation">The body's world rotation.</param>
    /// <param name="velocity">Its velocity, in centimetres per second.</param>
    /// <param name="angularVelocity">Its angular velocity about the world axes, in radians per second.</param>
    /// <param name="location">Its world location, in centimetres.</param>
    /// <returns>The values, for the variable's own fields to follow.</returns>
    public static List<PendulumValue> Values(IReadOnlyList<PendulumField> fields, PendulumQuaternion rotation, Vector3D velocity, Vector3D angularVelocity, Vector3D location)
    {
        ArgumentNullException.ThrowIfNull(rotation);
        List<PendulumValue> values = [];
        if (rotation != ((PendulumQuaternionField)fields[ArcTransform.RotationField]).Default)
        {
            values.Add(new PendulumQuaternionValue(ArcTransform.RotationField, rotation));
        }

        AddVelocity(fields, values, ArcTransform.VelocityXField, velocity);
        AddRates(fields, values, ArcTransform.AngularVelocityXField, angularVelocity, DegreesPerRadian, ArcTransform.AngularVelocityRangeDegrees);
        Add(fields, values, ArcTransform.PositionXField, LocationRange.Quantize(location.X));
        Add(fields, values, ArcTransform.PositionXField + 1, LocationRange.Quantize(location.Y));
        Add(fields, values, ArcTransform.PositionXField + 2, LocationRange.Quantize(location.Z));
        return values;
    }

    /// <summary>Adds a velocity's three components, each held to what its field can say.</summary>
    /// <param name="fields">The descriptor's fields.</param>
    /// <param name="values">The values to add to.</param>
    /// <param name="xField">The field of the X component; Y and Z follow it.</param>
    /// <param name="velocity">The velocity, in centimetres per second.</param>
    public static void AddVelocity(IReadOnlyList<PendulumField> fields, List<PendulumValue> values, int xField, Vector3D velocity) =>
        AddRates(fields, values, xField, velocity, 1, ArcTransform.VelocityRange);

    /// <summary>Adds a value unless it is its field's default.</summary>
    /// <param name="fields">The descriptor's fields.</param>
    /// <param name="values">The values to add to.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    public static void Add(IReadOnlyList<PendulumField> fields, List<PendulumValue> values, int field, ulong value)
    {
        if (value != ((PendulumScalarField)fields[field]).Default)
        {
            values.Add(new PendulumIntegerValue(field, value));
        }
    }

    /// <summary>Reads a velocity, in centimetres per second.</summary>
    /// <param name="fields">The descriptor's fields.</param>
    /// <param name="value">The variable's value bytes.</param>
    /// <param name="xField">The field of the X component.</param>
    /// <returns>The velocity.</returns>
    public static Vector3D Velocity(IReadOnlyList<PendulumField> fields, byte[] value, int xField) => Rates(fields, value, xField, 1, ArcTransform.VelocityRange);

    /// <summary>Reads the angular velocity, in radians per second.</summary>
    /// <param name="fields">The descriptor's fields.</param>
    /// <param name="value">The variable's value bytes.</param>
    /// <returns>The angular velocity.</returns>
    public static Vector3D AngularVelocity(IReadOnlyList<PendulumField> fields, byte[] value) =>
        Rates(fields, value, ArcTransform.AngularVelocityXField, DegreesPerRadian, ArcTransform.AngularVelocityRangeDegrees);

    /// <summary>Reads the location, in centimetres.</summary>
    /// <param name="fields">The descriptor's fields.</param>
    /// <param name="value">The variable's value bytes.</param>
    /// <returns>The location.</returns>
    public static Vector3D Location(IReadOnlyList<PendulumField> fields, byte[] value) => new(
        LocationRange.Value(PendulumCodec.Integer(fields[ArcTransform.PositionXField], value)),
        LocationRange.Value(PendulumCodec.Integer(fields[ArcTransform.PositionXField + 1], value)),
        LocationRange.Value(PendulumCodec.Integer(fields[ArcTransform.PositionXField + 2], value)));

    // Three components as steps from the fields' default (at rest).
    private static void AddRates(IReadOnlyList<PendulumField> fields, List<PendulumValue> values, int xField, Vector3D rate, double unit, double range)
    {
        ReadOnlySpan<double> components = [rate.X, rate.Y, rate.Z];
        for (int axis = 0; axis < components.Length; axis++)
        {
            if (!double.IsFinite(components[axis]))
            {
                throw new ArgumentException("A velocity must be finite");
            }

            PendulumScalarField field = (PendulumScalarField)fields[xField + axis];
            double steps = field.Default + Math.Round(components[axis] * unit * (field.Maximum - 1) / (2 * range));
            Add(fields, values, xField + axis, (ulong)Math.Clamp(steps, 0, field.Maximum - 1));
        }
    }

    private static Vector3D Rates(IReadOnlyList<PendulumField> fields, byte[] value, int xField, double unit, double range)
    {
        return new Vector3D(Component(0), Component(1), Component(2));

        double Component(int axis)
        {
            PendulumScalarField field = (PendulumScalarField)fields[xField + axis];
            return ((double)PendulumCodec.Integer(field, value) - field.Default) * 2 * range / (field.Maximum - 1) / unit;
        }
    }
}
