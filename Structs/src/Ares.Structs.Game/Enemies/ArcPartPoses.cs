using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Enemies;

/// <summary>Where one moving part of a walking ARC is.</summary>
/// <param name="PartId">The part (see <see cref="PartIdFlag"/>).</param>
/// <param name="Rotation">Its world rotation (see <see cref="ArcPartPoses.RotationField"/>), unless its state is <see cref="InBody"/>.</param>
/// <param name="Location">Its world location, in centimetres, unless its state is <see cref="InBody"/>.</param>
/// <param name="State"><see cref="OnBody"/>, <see cref="InBody"/>, <see cref="Gone"/>, or another number up to <see cref="MaxState"/> whose meaning isn't known.</param>
public sealed record ArcPartPose(int PartId, PendulumQuaternion Rotation, Vector3D Location, byte State = ArcPartPose.OnBody)
{
    /// <summary>The flag every part number carries on the wire.</summary>
    public const uint PartIdFlag = 0x8000_0000;

    /// <summary><see cref="State"/> of a part that is there, on the living ARC and in its wreck.</summary>
    public const byte OnBody = 3;

    /// <summary><see cref="State"/> of a part that is there and whose place and turn are in its ARC's own space, not in the world.</summary>
    public const byte InBody = 2;

    /// <summary><see cref="State"/> of a wreck's part that was searched empty.</summary>
    public const byte Gone = 0;

    /// <summary>The highest <see cref="State"/>.</summary>
    public const byte MaxState = 6;

    // Fields of an entry, in wire order.
    private const int Rotated = 0;
    private const int X = 1;
    private const int Id = 4;
    private const int StateField = 5;

    /// <summary>The pose as array element values: the fields that differ from their defaults.</summary>
    /// <returns>The element's values.</returns>
    /// <exception cref="ArgumentException">The part number or the state doesn't fit its field.</exception>
    internal IReadOnlyList<PendulumValue> Values()
    {
        if (PartId < 0 || State > MaxState)
        {
            throw new ArgumentException($"No part {PartId} in state {State} can be sent");
        }

        IReadOnlyList<PendulumField> fields = ArcPartPoses.ElementFields;
        List<PendulumValue> values = [];
        if (Rotation != ArcPartPoses.RotationField.Default)
        {
            values.Add(new PendulumQuaternionValue(Rotated, Rotation));
        }

        ArcMotionFields.Add(fields, values, X, ArcMotionFields.LocationRange.Quantize(Location.X));
        ArcMotionFields.Add(fields, values, X + 1, ArcMotionFields.LocationRange.Quantize(Location.Y));
        ArcMotionFields.Add(fields, values, X + 2, ArcMotionFields.LocationRange.Quantize(Location.Z));
        ArcMotionFields.Add(fields, values, Id, PartIdFlag | (uint)PartId);
        ArcMotionFields.Add(fields, values, StateField, State);
        return values;
    }

    /// <summary>Reads a pose from an array element's bytes.</summary>
    /// <param name="element">The element bytes (the array's stride).</param>
    /// <returns>The pose.</returns>
    internal static ArcPartPose FromElement(byte[] element)
    {
        IReadOnlyList<PendulumField> fields = ArcPartPoses.ElementFields;
        return new ArcPartPose(
            (int)(Get(Id) & ~(ulong)PartIdFlag),
            PendulumCodec.Quaternion(ArcPartPoses.RotationField, element),
            new Vector3D(Coordinate(0), Coordinate(1), Coordinate(2)),
            (byte)Get(StateField));

        double Coordinate(int axis) => ArcMotionFields.LocationRange.Value(Get(X + axis));

        ulong Get(int field) => PendulumCodec.Integer(fields[field], element);
    }
}

/// <summary>
/// The moving parts of a walking ARC, such as its legs: the variable that carries the server's pose, which the client
/// smooths and shows without working out a gait of its own.
/// </summary>
/// <param name="Parts">The parts, always in the same order.</param>
public sealed record ArcPartPoses(IReadOnlyList<ArcPartPose> Parts)
{
    /// <summary>Descriptor of the variable.</summary>
    public const int DescriptorId = 12;

    /// <summary>Most parts it holds.</summary>
    public const int Capacity = 63;

    private const int CountField = 0;
    private const int PartsField = 1;

    /// <summary>The field each part's rotation is stored in.</summary>
    public static PendulumQuaternionField RotationField => (PendulumQuaternionField)ElementFields[0];

    /// <summary>The fields of one part, in wire order.</summary>
    internal static IReadOnlyList<PendulumField> ElementFields => ((PendulumArrayField)PendulumRegistry.Descriptors[DescriptorId].Fields[PartsField]).ElementFields;

    /// <summary>The poses as the variable's field values: the fields that differ from their defaults.</summary>
    /// <returns>The values.</returns>
    /// <exception cref="ArgumentException">There are more than <see cref="Capacity"/> parts.</exception>
    public IReadOnlyList<PendulumValue> Values()
    {
        ArgumentNullException.ThrowIfNull(Parts);
        if (Parts.Count > Capacity)
        {
            throw new ArgumentException($"At most {Capacity} parts can be sent, not {Parts.Count}");
        }

        List<PendulumValue> values = [];
        ArcSlotValues.AddList(values, CountField, PartsField, [.. Parts.Select(part => part.Values())]);
        return values;
    }

    /// <summary>Reads the poses from the variable's value bytes.</summary>
    /// <param name="value">The value bytes (the descriptor's size).</param>
    /// <returns>The poses.</returns>
    public static ArcPartPoses FromValue(byte[] value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new ArcPartPoses([.. ArcSlotValues.Elements(value, PendulumRegistry.Descriptors[DescriptorId].Fields, CountField, PartsField)
            .Select(ArcPartPose.FromElement)]);
    }
}
