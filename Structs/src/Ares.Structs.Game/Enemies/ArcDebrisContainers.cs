using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Enemies;

/// <summary>The item container of one part of an ARC, as its debris service names it.</summary>
/// <param name="ContainerId">Id of the item container, the one a player who opens it finds among their own containers.</param>
/// <param name="PartId">The part whose search opens it.</param>
public readonly record struct ArcDebrisContainer(int ContainerId, int PartId);

/// <summary>
/// The state of an ARC's debris service (<c>UDebrisServiceSimState</c>), a variable of its blackboard: which parts are gone
/// for good and which item container each searchable part holds. The client's search interaction of a part finds the
/// container to show here. The variable comes in four sizes that differ only in how many parts they hold.
/// </summary>
/// <param name="RemovedParts">Ids of the parts that are gone (searched empty).</param>
/// <param name="Containers">The containers of the parts that have one.</param>
public sealed record ArcDebrisContainers(IReadOnlyList<int> RemovedParts, IReadOnlyList<ArcDebrisContainer> Containers)
{
    internal const int RemovedCountField = 0;
    internal const int ContainerCountField = 1;
    internal const int RemovedPartsField = 3;
    internal const int ContainersField = 4;

    // Offsets the wire adds to a signed 16-bit and a signed 32-bit value.
    private const int ShortOffset = 0x8000;
    private const uint IntOffset = 0x8000_0000;

    // Descriptors of the variable, for 1, 30, 20 and 10 parts.
    private const int FirstDescriptorId = 29;
    private const int LastDescriptorId = 32;

    /// <summary>A state without containers or removed parts (a live ARC's).</summary>
    public static ArcDebrisContainers Empty { get; } = new([], []);

    /// <summary>Whether a descriptor is one of the variable's sizes.</summary>
    /// <param name="descriptorId">The descriptor.</param>
    /// <returns>True when a variable with it holds this state.</returns>
    public static bool Describes(int descriptorId) => descriptorId is >= FirstDescriptorId and <= LastDescriptorId;

    /// <summary>How many parts a size of the variable holds.</summary>
    /// <param name="descriptorId">The variable's descriptor (see <see cref="Describes"/>).</param>
    /// <returns>The most containers, and the most removed parts.</returns>
    public static int Capacity(int descriptorId) => ((PendulumArrayField)Fields(descriptorId)[ContainersField]).Capacity;

    /// <summary>The state as the variable's field values: the fields that differ from their defaults.</summary>
    /// <param name="descriptorId">The variable's descriptor (see <see cref="Describes"/>).</param>
    /// <returns>The values.</returns>
    /// <exception cref="ArgumentException">The state holds more parts than the variable.</exception>
    public IReadOnlyList<PendulumValue> Values(int descriptorId)
    {
        IReadOnlyList<PendulumField> fields = Fields(descriptorId);
        int capacity = Capacity(descriptorId);
        if (RemovedParts.Count > capacity || Containers.Count > capacity)
        {
            throw new ArgumentException("More parts than the debris service's variable holds");
        }

        IReadOnlyList<PendulumField> removed = ((PendulumArrayField)fields[RemovedPartsField]).ElementFields;
        IReadOnlyList<PendulumField> container = ((PendulumArrayField)fields[ContainersField]).ElementFields;
        List<PendulumValue> values = [];
        ArcSlotValues.AddList(values, RemovedCountField, RemovedPartsField, [.. RemovedParts.Select(part => ArcSlotValues.Changed(removed, [Short(part)]))]);
        ArcSlotValues.AddList(values, ContainerCountField, ContainersField,
            [.. Containers.Select(entry => ArcSlotValues.Changed(container, [unchecked((uint)entry.ContainerId) ^ IntOffset, Short(entry.PartId), 0]))]);

        // The counts and arrays of both lists go in the variable's field order.
        return [.. values.OrderBy(value => value.Field)];
    }

    /// <summary>Reads the state from the variable's value bytes.</summary>
    /// <param name="descriptorId">The variable's descriptor (see <see cref="Describes"/>).</param>
    /// <param name="value">The value bytes (the descriptor's size).</param>
    /// <returns>The state.</returns>
    public static ArcDebrisContainers FromValue(int descriptorId, byte[] value)
    {
        ArgumentNullException.ThrowIfNull(value);
        IReadOnlyList<PendulumField> fields = Fields(descriptorId);
        IReadOnlyList<PendulumField> removed = ((PendulumArrayField)fields[RemovedPartsField]).ElementFields;
        IReadOnlyList<PendulumField> container = ((PendulumArrayField)fields[ContainersField]).ElementFields;
        return new ArcDebrisContainers(
            [.. ArcSlotValues.Elements(value, fields, RemovedCountField, RemovedPartsField).Select(element => (int)PendulumCodec.Integer(removed[0], element) - ShortOffset)],
            [.. ArcSlotValues.Elements(value, fields, ContainerCountField, ContainersField).Select(element => new ArcDebrisContainer(
                unchecked((int)((uint)PendulumCodec.Integer(container[0], element) ^ IntOffset)),
                (int)PendulumCodec.Integer(container[1], element) - ShortOffset))]);
    }

    private static ulong Short(int part) => part is >= 0 and < ShortOffset ? (ulong)(part + ShortOffset) : throw new ArgumentException("Not a part id");

    private static IReadOnlyList<PendulumField> Fields(int descriptorId) => Describes(descriptorId)
        ? PendulumRegistry.Descriptors[descriptorId].Fields
        : throw new ArgumentOutOfRangeException(nameof(descriptorId), descriptorId, "Not a debris service's variable");
}
