using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// How far the lower legs of a <see cref="SkulkerArc"/> are turned from their rest, in degrees, each up to
/// <see cref="Most"/> either way; clients ease the legs there.
/// </summary>
/// <param name="LeftPitch">The left leg's pitch, positive with its front end up.</param>
/// <param name="LeftYaw">The left leg's yaw.</param>
/// <param name="RightPitch">The right leg's pitch, positive with its front end up.</param>
/// <param name="RightYaw">The right leg's yaw.</param>
public sealed record ArcLegAngles(double LeftPitch, double LeftYaw, double RightPitch, double RightYaw)
{
    /// <summary>Descriptor of the variable.</summary>
    public const int DescriptorId = 115;

    /// <summary>The farthest a leg turns, in degrees.</summary>
    public const double Most = 35;

    // Each angle is a signed byte, whose 0 is the field's default.
    private const int Steps = 127;
    private const int Rest = 128;

    /// <summary>Legs at their rest.</summary>
    public static ArcLegAngles AtRest { get; } = new(0, 0, 0, 0);

    /// <summary>The angles as the variable's field values: the fields that differ from their defaults.</summary>
    /// <returns>The values.</returns>
    public IReadOnlyList<PendulumValue> Values() =>
        ArcSlotValues.Changed(PendulumRegistry.Descriptors[DescriptorId].Fields, [Quantize(LeftPitch), Quantize(LeftYaw), Quantize(RightPitch), Quantize(RightYaw)]);

    /// <summary>Reads the angles from the variable's value bytes.</summary>
    /// <param name="value">The value bytes (the descriptor's size).</param>
    /// <returns>The angles.</returns>
    public static ArcLegAngles FromValue(byte[] value)
    {
        ArgumentNullException.ThrowIfNull(value);
        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[DescriptorId].Fields;
        return new ArcLegAngles(Angle(0), Angle(1), Angle(2), Angle(3));

        double Angle(int field) => ((int)PendulumCodec.Integer(fields[field], value) - Rest) * Most / Steps;
    }

    private static ulong Quantize(double angle) => (ulong)(Rest + (int)Math.Round(Math.Clamp(angle, -Most, Most) * Steps / Most));
}
