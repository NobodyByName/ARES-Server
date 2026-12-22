using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// A part held at a world rotation in an ARC's turret aim (<see cref="ArcTurretAim"/>). A rolling ARC sends one for its
/// head, in every frame and before the gun parts' entries: its body's rotation turns with the ball, so this is what tells
/// where it faces.
/// </summary>
/// <param name="PartId">The part.</param>
/// <param name="Rotation">Its world rotation, in degrees.</param>
/// <param name="UnknownStamp">A value that rises by <see cref="StampsPerSecond"/> as long as the ARC exists.</param>
public sealed record ArcPartFacing(int PartId, Rotator Rotation, int UnknownStamp)
{
    /// <summary>The entry's mode: the part is held at <see cref="Rotation"/>.</summary>
    public const int Mode = 1;

    /// <summary>How much <see cref="UnknownStamp"/> rises in a second.</summary>
    public const int StampsPerSecond = 30;

    private const int PitchField = 3;
    private const int YawField = 4;
    private const int RollField = 5;
    private const int UnknownStampField = 17;
    private const int PartIdField = 19;
    private const int ModeField = 21;
    private const double HalfTurn = 180;

    /// <summary>Quantization of each angle, in degrees.</summary>
    public static PendulumRange AngleRange { get; } = new(-1000000, 1000000, 24);

    /// <summary>The turret aim's values for a facing part and the gun parts' aims.</summary>
    /// <param name="facing">The part that faces somewhere, the first entry.</param>
    /// <param name="guns">The gun parts' aims, the entries after it; none while no weapon capability runs.</param>
    /// <returns>The values.</returns>
    /// <exception cref="ArgumentException">The turret aim holds more than <see cref="ArcTurretAim.Capacity"/> entries, or a value outside its field.</exception>
    public static IReadOnlyList<PendulumValue> TurretAim(ArcPartFacing facing, IReadOnlyList<ArcGunAim> guns)
    {
        ArgumentNullException.ThrowIfNull(facing);
        ArgumentNullException.ThrowIfNull(guns);
        if (guns.Count >= ArcTurretAim.Capacity)
        {
            throw new ArgumentException("A turret aim holds at most 10 entries");
        }

        List<PendulumValue> values = [];
        ArcSlotValues.AddList(values, ArcTurretAim.CountField, ArcTurretAim.EntriesField, [facing.Values(), .. guns.Select(gun => gun.Values())]);
        return values;
    }

    /// <summary>Reads the facing parts of a turret aim from the variable's value bytes.</summary>
    /// <param name="value">The value bytes (the descriptor's size).</param>
    /// <returns>The entries whose mode is <see cref="Mode"/>.</returns>
    public static IReadOnlyList<ArcPartFacing> Read(byte[] value)
    {
        ArgumentNullException.ThrowIfNull(value);
        IReadOnlyList<PendulumField> fields = ArcGunAim.Fields;
        return
        [
            .. ArcSlotValues.Elements(value, PendulumRegistry.Descriptors[ArcTurretAim.DescriptorId].Fields, ArcTurretAim.CountField, ArcTurretAim.EntriesField)
                .Where(element => PendulumCodec.Integer(fields[ModeField], element) == Mode)
                .Select(element => new ArcPartFacing(
                    (int)PendulumCodec.Integer(fields[PartIdField], element),
                    new Rotator(Angle(PitchField, element), Angle(YawField, element), Angle(RollField, element)),
                    (int)((long)PendulumCodec.Integer(fields[UnknownStampField], element) - Default(UnknownStampField)))),
        ];

        double Angle(int field, byte[] element) => AngleRange.Value(PendulumCodec.Integer(fields[field], element));
    }

    /// <summary>The entry's values that differ from their defaults.</summary>
    /// <returns>The values.</returns>
    public IReadOnlyList<PendulumValue> Values()
    {
        if (PartId is < 0 or >= byte.MaxValue || UnknownStamp < 0)
        {
            throw new ArgumentException("Part facing value outside its field");
        }

        List<PendulumValue> values = [];
        Add(values, PitchField, AngleRange.Quantize(Wrap(Rotation.Pitch)));
        Add(values, YawField, AngleRange.Quantize(Wrap(Rotation.Yaw)));
        Add(values, RollField, AngleRange.Quantize(Wrap(Rotation.Roll)));
        Add(values, UnknownStampField, (ulong)(Default(UnknownStampField) + UnknownStamp));
        Add(values, PartIdField, (ulong)PartId);
        Add(values, ModeField, Mode);
        return values;
    }

    private static double Wrap(double degrees) => degrees is >= -HalfTurn and <= HalfTurn ? degrees : Math.IEEERemainder(degrees, 2 * HalfTurn);

    private static long Default(int field) => ((PendulumScalarField)ArcGunAim.Fields[field]).Default;

    private static void Add(List<PendulumValue> values, int field, ulong value)
    {
        if (value != (ulong)Default(field))
        {
            values.Add(new PendulumIntegerValue(field, value));
        }
    }
}
