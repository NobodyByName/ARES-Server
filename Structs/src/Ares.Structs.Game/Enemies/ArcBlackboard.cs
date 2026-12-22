using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// An ARC's blackboard: the Pendulum variables its actor replicates as one delta-serialized field. The client applies
/// each frame as the ARC's state; out of combat only the transform variable changes.
/// </summary>
/// <param name="Field">Index of the blackboard field in the ARC class's field list.</param>
/// <param name="FieldCount">Number of fields of the ARC class.</param>
/// <param name="TransformSlot">Slot of the transform variable (<see cref="ArcTransform"/>).</param>
/// <param name="AiStateSlot">Slot of the ARC's AI state (<see cref="ArcAiState"/>).</param>
/// <param name="CombatRecordSlot">Slot of the ARC's combat record (<see cref="ArcCombatRecord"/>).</param>
/// <param name="DamageSlot">Slot of the ARC's damage table (<see cref="ArcDamageTable"/>).</param>
/// <param name="DebrisSlot">Slot of the ARC's debris list (<see cref="ArcDebrisList"/>).</param>
/// <param name="TurretAimSlot">Slot of the ARC's turret aim (<see cref="ArcTurretAim"/>).</param>
/// <param name="Thrusters">Number of thrusters whose force levels its transform carries (<see cref="ArcTransform.ThrusterForcesField"/>).</param>
/// <param name="InitialState">The variables of a freshly spawned ARC, by slot; fields not listed keep their defaults.</param>
public sealed record ArcBlackboard(int Field, int FieldCount, int TransformSlot, int AiStateSlot, int CombatRecordSlot, int DamageSlot, int DebrisSlot,
    int TurretAimSlot, int Thrusters, IReadOnlyList<PendulumVariable> InitialState)
{
    /// <summary>The blackboard of a small ARC that stands where it spawned: neither a transform nor a combat record.</summary>
    public static ArcBlackboard Standing { get; } = new(14, 20, -1, 4, -1, 0, 2, 1, 0,
    [
        new PendulumVariable(0, 0, 8, ArcDamageTable.DescriptorId, []),
        new PendulumVariable(1, 8, 5, ArcTurretAim.DescriptorId, []),
        new PendulumVariable(2, 13, 4, ArcDebrisList.DescriptorId, []),
        new PendulumVariable(3, 17, 1, 29, []),
        new PendulumVariable(4, 18, 1, ArcAiState.DescriptorId, []),
        new PendulumVariable(5, 19, 1, 25, []),
        new PendulumVariable(6, 20, 1, 33, []),
    ]);
}

/// <summary>
/// Fields of an ARC's transform variable: its rotation, linear and angular velocity and position. A freshly spawned
/// ARC's transform holds only its position; the others start at their defaults (no rotation, at rest).
/// </summary>
public static class ArcTransform
{
    /// <summary>Descriptor of the transform variable.</summary>
    public const int DescriptorId = 38;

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

    /// <summary>Force level of each thruster of an ARC in its idle flight.</summary>
    public const int IdleThrusterForceLevel = 2;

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

    /// <summary><see cref="ThrusterForcesField"/> of an ARC in its idle flight: each thruster at <see cref="IdleThrusterForceLevel"/>.</summary>
    /// <param name="thrusters">Number of thrusters; those past what the field holds are left out.</param>
    /// <returns>The field's value.</returns>
    public static ulong IdleThrusterForces(int thrusters)
    {
        int count = Math.Min(thrusters, ThrusterForcesBits / ThrusterForceLevelBits);
        ulong packed = 0;
        for (int i = 0; i < count; i++)
        {
            packed |= (ulong)IdleThrusterForceLevel << (i * ThrusterForceLevelBits);
        }

        return packed;
    }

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
/// An ARC's AI state, the variable in its blackboard's <see cref="ArcBlackboard.AiStateSlot"/>: how alert it is, its sight
/// cone, how aware it is of its target and that target. The client shows it: the ARC's light colour, sounds and effects
/// follow the alertness, its vision cone the sight range, half angle and awareness, and a target that is the local
/// player's character starts the tension music.
/// </summary>
/// <param name="Alertness">Its alertness: <see cref="Idle"/>, <see cref="Alert"/>, <see cref="Combat"/> or <see cref="Dormant"/>.</param>
/// <param name="SightRange">Length of its sight cone, in centimetres.</param>
/// <param name="SightHalfAngle">Half angle of its sight cone, in degrees.</param>
/// <param name="Awareness">How aware it is of its target, from 0 to <see cref="FullAwareness"/>.</param>
/// <param name="Target">The target's <see cref="TargetComponentName"/> component; 0 for none.</param>
public sealed record ArcAiState(int Alertness, int SightRange, int SightHalfAngle, int Awareness, ulong Target)
{
    /// <summary>Descriptor of the AI state variable.</summary>
    public const int DescriptorId = 15;

    /// <summary>Field of the sight range.</summary>
    public const int SightRangeField = 0;

    /// <summary>Field of the alertness.</summary>
    public const int AlertnessField = 1;

    /// <summary>Field of the sight cone's half angle.</summary>
    public const int SightHalfAngleField = 4;

    /// <summary>Field of the awareness of the target.</summary>
    public const int AwarenessField = 5;

    /// <summary>Field of the target.</summary>
    public const int TargetField = 6;

    /// <summary>Not aware of any threat (its value when spawned).</summary>
    public const int Idle = 0;

    /// <summary>Aware of a possible threat, looking for it.</summary>
    public const int Alert = 1;

    /// <summary>Fighting its target.</summary>
    public const int Combat = 2;

    /// <summary>Asleep: no player is near enough for it to do anything.</summary>
    public const int Dormant = 3;

    /// <summary>Highest value the alertness field holds.</summary>
    public const int Highest = 4;

    /// <summary>Awareness of a target the ARC has fully identified.</summary>
    public const int FullAwareness = 255;

    /// <summary>Name of the character component an ARC targets, a stable subobject of the character.</summary>
    public const string TargetComponentName = "AITargetComponent";

    private static readonly IReadOnlyList<PendulumField> s_fields = PendulumRegistry.Descriptors[DescriptorId].Fields;

    /// <summary>The variable's values that differ from its defaults.</summary>
    /// <returns>The values.</returns>
    public IReadOnlyList<PendulumValue> Values()
    {
        if (Alertness is < Idle or > Highest || SightHalfAngle is < 0 or > 255 || Awareness is < 0 or > FullAwareness || Target > uint.MaxValue)
        {
            throw new ArgumentException("AI state value outside its field");
        }

        PendulumScalarField range = (PendulumScalarField)s_fields[SightRangeField];
        long sightRange = range.Default + SightRange;
        if (sightRange < 0 || sightRange >= range.Maximum)
        {
            throw new ArgumentException("Sight range outside its field");
        }

        List<PendulumValue> values = [];
        Add(values, SightRangeField, (ulong)sightRange);
        Add(values, AlertnessField, (ulong)Alertness);
        Add(values, SightHalfAngleField, (ulong)SightHalfAngle);
        Add(values, AwarenessField, (ulong)Awareness);
        Add(values, TargetField, Target);
        return values;
    }

    /// <summary>Reads a state from the variable's value bytes.</summary>
    /// <param name="value">The value bytes (the descriptor's size).</param>
    /// <returns>The state.</returns>
    public static ArcAiState Read(byte[] value)
    {
        PendulumScalarField range = (PendulumScalarField)s_fields[SightRangeField];
        return new ArcAiState(
            (int)PendulumCodec.Integer(s_fields[AlertnessField], value),
            (int)((long)PendulumCodec.Integer(range, value) - range.Default),
            (int)PendulumCodec.Integer(s_fields[SightHalfAngleField], value),
            (int)PendulumCodec.Integer(s_fields[AwarenessField], value),
            PendulumCodec.Integer(s_fields[TargetField], value));
    }

    private static void Add(List<PendulumValue> values, int field, ulong value)
    {
        ulong fieldDefault = s_fields[field] is PendulumScalarField scalar ? scalar.Default : 0;
        if (value != fieldDefault)
        {
            values.Add(new PendulumIntegerValue(field, value));
        }
    }
}

/// <summary>
/// An ARC's combat record, the variable in its blackboard's <see cref="ArcBlackboard.CombatRecordSlot"/>: one entry saying
/// whether the ARC has fought since it spawned and whether it still is.
/// </summary>
public static class ArcCombatRecord
{
    /// <summary>Descriptor of the combat record variable.</summary>
    public const int DescriptorId = 16;

    /// <summary>Not fought since it spawned.</summary>
    public const int NeverFought = 0;

    /// <summary>Fighting now.</summary>
    public const int Fighting = 1;

    /// <summary>Fought, and left combat since.</summary>
    public const int LeftCombat = 2;

    private const int CountField = 0;
    private const int EntriesField = 1;
    private const int StateField = 1;

    /// <summary>The variable's values for a combat state.</summary>
    /// <param name="state"><see cref="NeverFought"/>, <see cref="Fighting"/> or <see cref="LeftCombat"/>.</param>
    /// <returns>The values: one entry holding the state.</returns>
    public static IReadOnlyList<PendulumValue> Values(int state)
    {
        if (state is < NeverFought or > LeftCombat)
        {
            throw new ArgumentOutOfRangeException(nameof(state), state, "Not a combat record state");
        }

        List<PendulumValue> values = [];
        ArcSlotValues.AddList(values, CountField, EntriesField, [state == NeverFought ? [] : [new PendulumIntegerValue(StateField, (ulong)state)]]);
        return values;
    }

    /// <summary>Reads the state from the variable's value bytes.</summary>
    /// <param name="value">The value bytes (the descriptor's size).</param>
    /// <returns>The first entry's state; <see cref="NeverFought"/> without entries.</returns>
    public static int Read(byte[] value)
    {
        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[DescriptorId].Fields;
        IReadOnlyList<PendulumField> entry = ((PendulumArrayField)fields[EntriesField]).ElementFields;
        return ArcSlotValues.Elements(value, fields, CountField, EntriesField).Select(element => (int)PendulumCodec.Integer(entry[StateField], element)).FirstOrDefault();
    }
}
