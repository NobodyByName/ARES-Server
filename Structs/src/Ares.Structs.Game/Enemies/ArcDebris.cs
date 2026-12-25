using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// One server-simulated piece of an ARC in its debris list (<see cref="ArcDebrisList"/>): where a broken-off part, or
/// the wreck of a destroyed ARC, is while it tumbles.
/// </summary>
/// <param name="Rotation">The piece's world rotation (build it with <see cref="PendulumRotations"/> and <see cref="RotationField"/>).</param>
/// <param name="Location">
/// The piece's world location (see <see cref="LocationRange"/>); for one the server no longer moves, where it last was, and
/// zero when the server never moved it.
/// </param>
/// <param name="Id">The piece's id: <see cref="PartFlag"/> with the part id (see <see cref="OfPart"/>).</param>
/// <param name="UnknownState">A state from 0 to 7: 3 for a piece the server moves, 0 for one that is the client's.</param>
public sealed record ArcDebrisEntry(PendulumQuaternion Rotation, Vector3D Location, uint Id, byte UnknownState)
{
    /// <summary>The flag a piece's <see cref="Id"/> carries above the part id.</summary>
    public const uint PartFlag = 0x8000_0000;

    /// <summary>The <see cref="UnknownState"/> of a piece the server moves, such as a destroyed ARC's wreck.</summary>
    public const byte WreckState = 3;

    /// <summary>The <see cref="UnknownState"/> of a piece the server does not move, or no longer.</summary>
    public const byte ClientState = 0;

    /// <summary>Quantization of each location axis.</summary>
    public static PendulumRange LocationRange { get; } = new(-800000, 800000, 24);

    /// <summary>The rotation field, for <see cref="PendulumRotations"/>.</summary>
    public static PendulumQuaternionField RotationField => (PendulumQuaternionField)Fields[0];

    /// <summary>The element fields, in wire order.</summary>
    internal static IReadOnlyList<PendulumField> Fields =>
        ((PendulumArrayField)PendulumRegistry.Descriptors[ArcDebrisList.DescriptorId].Fields[ArcDebrisList.EntriesField]).ElementFields;

    /// <summary>The part id in <see cref="Id"/>.</summary>
    public int PartId => (int)(Id & ~PartFlag);

    /// <summary>The <see cref="Id"/> of a part's piece.</summary>
    /// <param name="partId">The part id (0 for the frame, which is the whole wreck).</param>
    /// <returns>The id.</returns>
    public static uint OfPart(int partId) => partId >= 0 ? PartFlag | (uint)partId : throw new ArgumentOutOfRangeException(nameof(partId));

    /// <summary>The entry as array element values: the fields that differ from their defaults.</summary>
    /// <returns>The element's values.</returns>
    public IReadOnlyList<PendulumValue> Values()
    {
        ArgumentNullException.ThrowIfNull(Rotation);
        List<PendulumValue> values = [];
        if (Rotation != RotationField.Default)
        {
            values.Add(new PendulumQuaternionValue(0, Rotation));
        }

        values.AddRange(ArcSlotValues.Changed(
            [.. Fields.Skip(1)],
            [LocationRange.Quantize(Location.X), LocationRange.Quantize(Location.Y), LocationRange.Quantize(Location.Z), Id, UnknownState])
            .Cast<PendulumIntegerValue>()
            .Select(value => value with { Field = value.Field + 1 }));
        return values;
    }

    /// <summary>Reads an entry from an array element's bytes.</summary>
    /// <param name="element">The element bytes (the array's stride).</param>
    /// <returns>The entry.</returns>
    public static ArcDebrisEntry FromElement(byte[] element)
    {
        ArgumentNullException.ThrowIfNull(element);
        IReadOnlyList<PendulumField> fields = Fields;
        return new ArcDebrisEntry(
            PendulumCodec.Quaternion((PendulumQuaternionField)fields[0], element),
            new Vector3D(LocationRange.Value(Get(1)), LocationRange.Value(Get(2)), LocationRange.Value(Get(3))),
            (uint)Get(4),
            (byte)Get(5));

        ulong Get(int field) => PendulumCodec.Integer(fields[field], element);
    }
}

/// <summary>
/// An ARC's debris list: the variable in <see cref="ArcBlackboard.DebrisSlot"/>, the pieces of the ARC the server
/// simulates and the client places where the list says (a destroyed ARC's wreck among them).
/// </summary>
/// <param name="Entries">The pieces, at most <see cref="Capacity"/>.</param>
public sealed record ArcDebrisList(IReadOnlyList<ArcDebrisEntry> Entries)
{
    /// <summary>Descriptor of the debris list variable.</summary>
    public const int DescriptorId = 0;

    /// <summary>Most pieces the list holds.</summary>
    public const int Capacity = 20;

    internal const int CountField = 0;
    internal const int EntriesField = 1;

    /// <summary>A list without pieces (a live ARC's).</summary>
    public static ArcDebrisList Empty { get; } = new([]);

    /// <summary>The list as the variable's field values: the fields that differ from their defaults.</summary>
    /// <returns>The values.</returns>
    /// <exception cref="ArgumentException">The list holds more than <see cref="Capacity"/> pieces.</exception>
    public IReadOnlyList<PendulumValue> Values()
    {
        ArgumentNullException.ThrowIfNull(Entries);
        if (Entries.Count > Capacity)
        {
            throw new ArgumentException("A debris list holds at most 20 pieces");
        }

        List<PendulumValue> values = [];
        ArcSlotValues.AddList(values, CountField, EntriesField, [.. Entries.Select(entry => entry.Values())]);
        return values;
    }

    /// <summary>Reads a list from the variable's value bytes.</summary>
    /// <param name="value">The value bytes (the descriptor's size).</param>
    /// <returns>The list.</returns>
    public static ArcDebrisList FromValue(byte[] value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new ArcDebrisList([.. ArcSlotValues.Elements(value, PendulumRegistry.Descriptors[DescriptorId].Fields, CountField, EntriesField)
            .Select(ArcDebrisEntry.FromElement)]);
    }
}
