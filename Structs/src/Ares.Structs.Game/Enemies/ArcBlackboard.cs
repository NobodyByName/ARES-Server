using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// An ARC's blackboard: the Pendulum variables its actor replicates as one delta-serialized field. The client applies
/// each frame as the ARC's state; out of combat only the transform variable changes.
/// </summary>
/// <param name="Field">Index of the blackboard field in the ARC class's field list.</param>
/// <param name="FieldCount">Number of fields of the ARC class.</param>
/// <param name="TransformSlot">Slot of the transform variable (<see cref="ArcTransform"/>).</param>
/// <param name="AlertnessSlot">Slot of the variable holding the ARC's alertness (<see cref="ArcAlertness"/>).</param>
/// <param name="DamageSlot">Slot of the ARC's damage table (<see cref="ArcDamageTable"/>).</param>
/// <param name="DebrisSlot">Slot of the ARC's debris list (<see cref="ArcDebrisList"/>).</param>
/// <param name="InitialState">The variables of a freshly spawned ARC, by slot; fields not listed keep their defaults.</param>
public sealed record ArcBlackboard(int Field, int FieldCount, int TransformSlot, int AlertnessSlot, int DamageSlot, int DebrisSlot,
    IReadOnlyList<PendulumVariable> InitialState)
{
    /// <summary>The Wasp's blackboard.</summary>
    public static ArcBlackboard Wasp { get; } = new(14, 20, 6, 4, 0, 2,
    [
        new PendulumVariable(0, 0, 8, ArcDamageTable.DescriptorId, []),
        new PendulumVariable(1, 8, 5, 24, []),
        new PendulumVariable(2, 13, 4, ArcDebrisList.DescriptorId, []),
        new PendulumVariable(3, 17, 1, 29, []),
        new PendulumVariable(4, 18, 1, 15, [
            new PendulumIntegerValue(0, 8390136UL),
            new PendulumIntegerValue(4, 80UL),
        ]),
        new PendulumVariable(5, 19, 1, 25, []),
        new PendulumVariable(6, 20, 1, ArcTransform.DescriptorId, []),
        new PendulumVariable(7, 21, 1, 16, [
            new PendulumIntegerValue(0, 1UL),
        ]),
        new PendulumVariable(8, 22, 1, 33, []),
    ]);
}

/// <summary>
/// Fields of an ARC's transform variable: its rotation, linear and angular velocity and position. A freshly spawned
/// ARC's transform holds only its position; the others start at their defaults (no rotation, at rest).
/// </summary>
public static class ArcTransform
{
    /// <summary>Descriptor of the transform variable.</summary>
    public const int DescriptorId = 37;

    /// <summary>Field of the actor rotation (a quaternion).</summary>
    public const int RotationField = 0;

    /// <summary>First of the three velocity fields (X, Y, Z), in world units per second.</summary>
    public const int VelocityXField = 1;

    /// <summary>First of the three angular velocity fields (X, Y, Z), coded as <see cref="AngularVelocityRangeDegrees"/> says.</summary>
    public const int AngularVelocityXField = 4;

    /// <summary>First of the three position fields (X, Y, Z).</summary>
    public const int PositionXField = 7;

    /// <summary>
    /// Field of the thrusters' force levels: <see cref="ThrusterForceLevelBits"/> bits per thruster, thruster i in the bits
    /// from i times that, each level the thruster's share of the strongest recent thruster force, from 0 to
    /// <see cref="MaxThrusterForceLevel"/> (see <see cref="ThrusterForces"/>). It is 0 before the ARC flies.
    /// </summary>
    public const int ThrusterForcesField = 10;

    /// <summary>Bits of <see cref="ThrusterForcesField"/>.</summary>
    public const int ThrusterForcesBits = 16;

    /// <summary>Bits of one thruster's level in <see cref="ThrusterForcesField"/>.</summary>
    public const int ThrusterForceLevelBits = 2;

    /// <summary>Highest thruster force level: the thruster pushes as hard as the strongest recent thruster.</summary>
    public const int MaxThrusterForceLevel = 3;

    /// <summary><see cref="ThrusterForcesField"/> of a Wasp in its idle flight: each of its four thrusters at level 2.</summary>
    public const ulong IdleThrusterForces = 170;

    /// <summary>
    /// World units per second mapped onto a velocity field's range around its default (at rest):
    /// quantized = default + round(velocity * (maximum - 1) / (2 * VelocityRange)).
    /// </summary>
    public const double VelocityRange = 2000.0;

    /// <summary>
    /// World-space degrees per second mapped onto an angular velocity field's range around its default (at rest), coded
    /// like a velocity: quantized = default + round(degreesPerSecond * (maximum - 1) / (2 * AngularVelocityRangeDegrees)).
    /// </summary>
    public const double AngularVelocityRangeDegrees = 2000.0;

    /// <summary>
    /// World units mapped onto the 24-bit position range around the origin:
    /// quantized = round((world + PositionRange) * (2^24 - 1) / (2 * PositionRange)).
    /// </summary>
    public const double PositionRange = 800000.0;

    /// <summary>
    /// <see cref="ThrusterForcesField"/> for the thrusters' force shares: each share (0 to 1) as the nearest level of
    /// <see cref="MaxThrusterForceLevel"/>, packed from the first thruster in the lowest bits.
    /// </summary>
    /// <param name="shares">Each thruster's share, in thruster order; shares past what the field holds are left out.</param>
    /// <returns>The field's value.</returns>
    public static ulong ThrusterForces(ReadOnlySpan<double> shares)
    {
        int count = Math.Min(shares.Length, ThrusterForcesBits / ThrusterForceLevelBits);
        ulong packed = 0;
        for (int i = 0; i < count; i++)
        {
            double share = double.IsFinite(shares[i]) ? Math.Clamp(shares[i], 0, 1) : 0;
            ulong level = (ulong)Math.Round(share * MaxThrusterForceLevel, MidpointRounding.AwayFromZero);
            packed |= level << (i * ThrusterForceLevelBits);
        }

        return packed;
    }
}

/// <summary>
/// An ARC's alertness: a field of its blackboard's <see cref="ArcBlackboard.AlertnessSlot"/> variable, which the client
/// reads for the ARC's sounds and effects.
/// </summary>
public static class ArcAlertness
{
    /// <summary>Descriptor of the variable that holds the alertness.</summary>
    public const int DescriptorId = 15;

    /// <summary>Field of the alertness in that variable.</summary>
    public const int Field = 1;

    /// <summary>Not aware of any threat (its value when spawned).</summary>
    public const int Idle = 0;

    /// <summary>Aware of a threat.</summary>
    public const int Alerted = 1;

    /// <summary>Fighting.</summary>
    public const int Combat = 2;

    /// <summary>Highest value the field holds.</summary>
    public const int Highest = 4;
}
