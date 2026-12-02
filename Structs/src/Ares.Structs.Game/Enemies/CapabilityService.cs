using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// An ARC's capability service, the stably named component (class <c>UPioneerConstructableCapabilityService</c>) that
/// runs its capabilities (weapons, scans) on the server. Clients only mirror it: they follow the capability events
/// (<see cref="CapabilityEvent"/>), the capability state machines' states (<see cref="CapabilityStateChange"/>) and the
/// procedural activation patterns (<see cref="ProceduralActivationCall"/>) it multicasts. The component is named to clients
/// with an export the first time it is used and gets no property block: each call goes in a content block of its own.
/// </summary>
public static class CapabilityService
{
    /// <summary>Name of the component in the ARC.</summary>
    public const string ComponentName = "CapabilityService";

    /// <summary>Network checksum of the component's class, given with its export.</summary>
    public const uint ExportChecksum = 0xCAAAEE3EU;

    /// <summary>
    /// Number of fields of the class: <c>bReplicates</c>, <c>bIsActive</c>, the two native multicasts
    /// (<see cref="EventsField"/>, <see cref="StatesField"/>), the six <c>UCapabilityServiceBase</c> multicasts by name
    /// and the three <c>UPioneerConstructableCapabilityService</c> multicasts by name.
    /// </summary>
    public const int FieldCount = 13;

    /// <summary>Field of the native multicast carrying capability events.</summary>
    public const int EventsField = 2;

    /// <summary>Field of the native multicast carrying capability state machine states.</summary>
    public const int StatesField = 3;

    /// <summary>Field of <c>Multicast_ProceduralActivation(int8 CapabilityID, uint8 CalculationData, int16 Seed)</c>.</summary>
    public const int ProceduralActivationField = 9;

    /// <summary>Most elements read from one events or states call.</summary>
    public const int MaxElements = 64;

    /// <summary>A content block holding one call.</summary>
    /// <param name="field">The call (from <see cref="Events"/>, <see cref="States"/> or <see cref="Activation"/>).</param>
    /// <returns>The block, for the component's <see cref="StableSubobjectContent"/>.</returns>
    public static ActorContentBlock Block(ActorFieldPayload field)
    {
        ArgumentNullException.ThrowIfNull(field);
        BitWriter writer = new();
        field.Write(writer, FieldCount);
        return new ActorContentBlock(writer.ToArray(), writer.Length, false);
    }

    /// <summary>The calls of a content block, in order.</summary>
    /// <param name="block">The block.</param>
    /// <returns>Its field payloads.</returns>
    public static IReadOnlyList<ActorFieldPayload> ReadBlock(ActorContentBlock block)
    {
        ArgumentNullException.ThrowIfNull(block);
        if (block.HasRepLayout)
        {
            throw new InvalidPacketException("The capability service sends no properties");
        }

        BitReader reader = new(block.Payload, block.PayloadBits);
        List<ActorFieldPayload> fields = [];
        while (reader.Remaining > 0)
        {
            fields.Add(fields.Count < MaxElements ? ActorFieldPayload.Read(reader, FieldCount) : throw new InvalidPacketException("Too many capability service calls"));
        }

        return fields;
    }

    /// <summary>The events call: a presence bit, a 16-bit count, then the events.</summary>
    /// <param name="events">The events (1 to <see cref="MaxElements"/>).</param>
    /// <returns>The call.</returns>
    public static ActorFieldPayload Events(IReadOnlyList<CapabilityEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        return WriteList(EventsField, events.Count, writer =>
        {
            foreach (CapabilityEvent element in events)
            {
                element.Write(writer);
            }
        });
    }

    /// <summary>Reads the events of an events call.</summary>
    /// <param name="payload">The call.</param>
    /// <returns>The events.</returns>
    public static IReadOnlyList<CapabilityEvent> ReadEvents(ActorFieldPayload payload) => ReadList(payload, EventsField, CapabilityEvent.Read);

    /// <summary>The states call: a presence bit, a 16-bit count, then the state changes.</summary>
    /// <param name="states">The state changes (1 to <see cref="MaxElements"/>).</param>
    /// <returns>The call.</returns>
    public static ActorFieldPayload States(IReadOnlyList<CapabilityStateChange> states)
    {
        ArgumentNullException.ThrowIfNull(states);
        return WriteList(StatesField, states.Count, writer =>
        {
            foreach (CapabilityStateChange element in states)
            {
                element.Write(writer);
            }
        });
    }

    /// <summary>Reads the state changes of a states call.</summary>
    /// <param name="payload">The call.</param>
    /// <returns>The state changes.</returns>
    public static IReadOnlyList<CapabilityStateChange> ReadStates(ActorFieldPayload payload) => ReadList(payload, StatesField, CapabilityStateChange.Read);

    /// <summary>The procedural activation call.</summary>
    /// <param name="activation">Its parameters.</param>
    /// <returns>The call.</returns>
    public static ActorFieldPayload Activation(ProceduralActivationCall activation)
    {
        ArgumentNullException.ThrowIfNull(activation);
        BitWriter writer = new();
        activation.Write(writer);
        return new ActorFieldPayload(ProceduralActivationField, writer.ToArray(), writer.Length);
    }

    /// <summary>Reads a procedural activation call.</summary>
    /// <param name="payload">The call.</param>
    /// <returns>Its parameters.</returns>
    public static ProceduralActivationCall ReadActivation(ActorFieldPayload payload)
    {
        BitReader reader = Reader(payload, ProceduralActivationField);
        ProceduralActivationCall activation = ProceduralActivationCall.Read(reader);
        return reader.Remaining == 0 ? activation : throw new InvalidPacketException("Trailing procedural activation bits");
    }

    private static ActorFieldPayload WriteList(int field, int count, Action<BitWriter> elements)
    {
        if (count is < 1 or > MaxElements)
        {
            throw new ArgumentException("A capability service call holds 1 to 64 elements");
        }

        BitWriter writer = new();
        writer.WriteBit(true);
        writer.WriteBits((uint)count, 16);
        elements(writer);
        return new ActorFieldPayload(field, writer.ToArray(), writer.Length);
    }

    private static T[] ReadList<T>(ActorFieldPayload payload, int field, Func<BitReader, T> element)
    {
        BitReader reader = Reader(payload, field);
        int count = reader.ReadBit() ? (int)reader.ReadBits(16) : 0;
        if (count > MaxElements)
        {
            throw new InvalidPacketException("Too many capability service elements");
        }

        T[] elements = new T[count];
        for (int index = 0; index < count; index++)
        {
            elements[index] = element(reader);
        }

        return reader.Remaining == 0 ? elements : throw new InvalidPacketException("Trailing capability service bits");
    }

    private static BitReader Reader(ActorFieldPayload payload, int field)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return payload.Index == field
            ? new BitReader(payload.Payload, payload.PayloadBits)
            : throw new InvalidPacketException("Not the expected capability service call");
    }
}

/// <summary>What happened to a capability (2 bits on the wire).</summary>
public enum CapabilityEventType : byte
{
    /// <summary>The capability starts against a target.</summary>
    Start = 0,

    /// <summary>The capability's running pattern is cut short.</summary>
    Reset = 1,

    /// <summary>The capability stops.</summary>
    Stop = 2,
}

/// <summary>
/// A capability event. Events and state changes of one service share one sequence that rises by one for each element
/// sent, wrapping at 256.
/// </summary>
/// <param name="Type">What happened.</param>
/// <param name="Target">The target's <see cref="ArcAiState.TargetComponentName"/> component; 0 for none (a stop or reset).</param>
/// <param name="Location">The target location when the capability started; kept by later events of the same run.</param>
/// <param name="CapabilityId">The capability.</param>
/// <param name="Sequence">The service's sequence number for this element.</param>
public sealed record CapabilityEvent(CapabilityEventType Type, ulong Target, Vector3D Location, byte CapabilityId, byte Sequence)
{
    private const int TypeBits = 2;

    /// <summary>Writes the event.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if ((byte)Type >= 1 << TypeBits || !double.IsFinite(Location.X) || !double.IsFinite(Location.Y) || !double.IsFinite(Location.Z))
        {
            throw new InvalidPacketException("Capability event value outside its field");
        }

        writer.WriteBits((byte)Type, TypeBits);
        writer.WriteBit(Target != 0);
        if (Target != 0)
        {
            NetGuid.Write(writer, Target);
        }

        foreach (double component in (ReadOnlySpan<double>)[Location.X, Location.Y, Location.Z])
        {
            writer.WriteBits(BitConverter.DoubleToUInt64Bits(component), 64);
        }

        writer.WriteByte(CapabilityId);
        writer.WriteByte(Sequence);
    }

    /// <summary>Reads an event.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The event.</returns>
    public static CapabilityEvent Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        CapabilityEventType type = (CapabilityEventType)reader.ReadBits(TypeBits);
        ulong target = reader.ReadBit() ? NetGuid.Read(reader) : 0;
        Vector3D location = new(ReadDouble(reader), ReadDouble(reader), ReadDouble(reader));
        return new CapabilityEvent(type, target, location, reader.ReadByte(), reader.ReadByte());
    }

    private static double ReadDouble(BitReader reader)
    {
        double value = BitConverter.UInt64BitsToDouble(reader.ReadBits(64));
        return double.IsFinite(value) ? value : throw new InvalidPacketException("Non-finite capability event location");
    }
}

/// <summary>
/// A capability state machine entering a state. The state is a 13-bit code, constant per state of a capability's state
/// machine (<see cref="WaspRifleStates"/> for the Wasp's rifle), sent after a byte whose meaning is unknown.
/// </summary>
/// <param name="CapabilityId">The capability.</param>
/// <param name="UnknownKind">Byte sent before the state; 2 for the Wasp's capabilities.</param>
/// <param name="State">The state code (13 bits, the first bit sent lowest).</param>
/// <param name="Sequence">The service's sequence number for this element (shared with <see cref="CapabilityEvent"/>).</param>
public sealed record CapabilityStateChange(byte CapabilityId, byte UnknownKind, ushort State, byte Sequence)
{
    /// <summary>Bits of a state code.</summary>
    public const int StateBits = 13;

    /// <summary>Writes the state change.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (State >= 1 << StateBits)
        {
            throw new InvalidPacketException("Capability state outside its field");
        }

        writer.WriteByte(CapabilityId);
        writer.WriteByte(UnknownKind);
        writer.WriteBits(State, StateBits);
        writer.WriteByte(Sequence);
    }

    /// <summary>Reads a state change.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The state change.</returns>
    public static CapabilityStateChange Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CapabilityStateChange(reader.ReadByte(), reader.ReadByte(), (ushort)reader.ReadBits(StateBits), reader.ReadByte());
    }
}

/// <summary>
/// <c>Multicast_ProceduralActivation</c>: the client builds the capability's activation pattern (its shot timings) from
/// the calculation data and seed. Each parameter has a presence bit and is left out when zero.
/// </summary>
/// <param name="CapabilityId">The capability (the function's signed byte, sent as its 8 bits).</param>
/// <param name="CalculationData">The pattern's calculation data.</param>
/// <param name="Seed">The pattern's random seed.</param>
public sealed record ProceduralActivationCall(byte CapabilityId, byte CalculationData, short Seed)
{
    /// <summary>Writes the parameters.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        WriteOptional(writer, CapabilityId, 8);
        WriteOptional(writer, CalculationData, 8);
        WriteOptional(writer, (ushort)Seed, 16);
    }

    /// <summary>Reads the parameters.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The parameters.</returns>
    public static ProceduralActivationCall Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        byte capability = (byte)ReadOptional(reader, 8);
        byte calculation = (byte)ReadOptional(reader, 8);
        return new ProceduralActivationCall(capability, calculation, (short)ReadOptional(reader, 16));
    }

    private static void WriteOptional(BitWriter writer, ulong value, int bits)
    {
        writer.WriteBit(value != 0);
        if (value != 0)
        {
            writer.WriteBits(value, bits);
        }
    }

    private static ulong ReadOptional(BitReader reader, int bits) => reader.ReadBit() ? reader.ReadBits(bits) : 0;
}

/// <summary>
/// The Wasp's rifle capability and the codes of its state machine's states (<see cref="CapabilityStateChange.State"/>).
/// A pattern runs Start, <see cref="Windup"/>, <see cref="Ready"/>, the procedural activation, then
/// <see cref="Shot"/> and <see cref="Wait"/> per shot, <see cref="PatternEnd"/>, <see cref="Cooldown"/>, and Stop with
/// <see cref="Idle"/>; an interrupted pattern enters <see cref="Interrupted"/>.
/// </summary>
public static class WaspRifleStates
{
    /// <summary>The rifle's capability id.</summary>
    public const byte CapabilityId = 0;

    /// <summary><see cref="CapabilityStateChange.UnknownKind"/> of the rifle's state changes.</summary>
    public const byte UnknownKind = 2;

    /// <summary>Winding up after Start: the telegraph and laser run while the guns track the target.</summary>
    public const ushort Windup = 0x605;

    /// <summary>Wound up: the aim locks on the target's location.</summary>
    public const ushort Ready = 0x4A5;

    /// <summary>One shot fired.</summary>
    public const ushort Shot = 0x2C5;

    /// <summary>Waiting for the next shot.</summary>
    public const ushort Wait = 0xA5;

    /// <summary>The activation pattern ended.</summary>
    public const ushort PatternEnd = 0x1C5;

    /// <summary>Winding down after the pattern.</summary>
    public const ushort Cooldown = 0x225;

    /// <summary>Not running (sent with Stop).</summary>
    public const ushort Idle = 0x5A5;

    /// <summary>The pattern was cut short.</summary>
    public const ushort Interrupted = 0x265;
}
