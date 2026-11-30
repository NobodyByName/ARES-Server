using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.Replication;

/// <summary>
/// What a hit handle names (engine <c>FActorInstanceHandle</c>): an actor, or an instance inside an instance manager.
/// </summary>
/// <param name="Actor">The actor, or the object the instance belongs to.</param>
/// <param name="InstanceIndex">Instance index; -1 for none.</param>
/// <param name="Manager">The instance manager; none for a plain actor.</param>
public sealed record ActorInstanceHandle(NetObjectReference Actor, int InstanceIndex, NetObjectReference Manager)
{
    /// <summary>No actor.</summary>
    public static ActorInstanceHandle None { get; } = new(NetObjectReference.None, -1, NetObjectReference.None);

    /// <summary>A plain actor.</summary>
    /// <param name="actor">The actor's id.</param>
    /// <returns>The handle.</returns>
    public static ActorInstanceHandle Of(ulong actor) => new(new NetObjectReference(actor), -1, NetObjectReference.None);

    /// <summary>Writes the handle.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        Actor.Write(writer);
        writer.WriteBits((uint)InstanceIndex, 32);
        Manager.Write(writer);
    }

    /// <summary>Reads a handle.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The handle.</returns>
    public static ActorInstanceHandle Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        NetObjectReference actor = NetObjectReference.Read(reader);
        int instance = (int)(uint)reader.ReadBits(32);
        return new ActorInstanceHandle(actor, instance, NetObjectReference.Read(reader));
    }
}

/// <summary>
/// A trace or sweep hit as the network sends it (engine <c>FHitResult</c>). On the wire: 8 flag bits (blocking hit,
/// start penetrating, impact point equals location, impact normal equals normal, no item, no face index, no
/// penetration depth, no element index), the time (32-bit float), the location (<see cref="QuantizedVector"/>, whole
/// units), the normal (<see cref="QuantizedNormal"/>), the impact point and impact normal unless flagged equal, the
/// trace start and end (whole units), the penetration depth (32-bit float) and the item (32 bits) unless flagged
/// absent, the physical material, the hit object handle and the component (<see cref="NetObjectReference"/>), the bone
/// name (<see cref="NetworkName"/>), then the face index (32 bits) and the element index (8 bits) unless flagged absent.
/// </summary>
public sealed record HitResult
{
    private const int FlagBits = 8;
    private const uint BlockingHitFlag = 1 << 0;
    private const uint StartPenetratingFlag = 1 << 1;
    private const uint ImpactPointIsLocationFlag = 1 << 2;
    private const uint ImpactNormalIsNormalFlag = 1 << 3;
    private const uint NoItemFlag = 1 << 4;
    private const uint NoFaceIndexFlag = 1 << 5;
    private const uint NoPenetrationDepthFlag = 1 << 6;
    private const uint NoElementIndexFlag = 1 << 7;

    /// <summary>The element index a receiver uses when the sender flags it absent.</summary>
    public const byte NoElementIndex = byte.MaxValue;

    /// <summary>Whether the hit blocked the trace.</summary>
    public bool BlockingHit { get; init; }

    /// <summary>Whether the trace started inside what it hit.</summary>
    public bool StartPenetrating { get; init; }

    /// <summary>Where along the trace the hit is, from 0 (start) to 1 (end).</summary>
    public float Time { get; init; }

    /// <summary>Where the traced shape was at the hit, in centimetres (sent in whole units).</summary>
    public Vector3D Location { get; init; }

    /// <summary>Where the hit touched, in centimetres (sent in whole units).</summary>
    public Vector3D ImpactPoint { get; init; }

    /// <summary>Normal of the traced shape at the hit.</summary>
    public Vector3D Normal { get; init; }

    /// <summary>Normal of the hit surface.</summary>
    public Vector3D ImpactNormal { get; init; }

    /// <summary>Where the trace started, in centimetres (sent in whole units).</summary>
    public Vector3D TraceStart { get; init; }

    /// <summary>Where the trace was to end, in centimetres (sent in whole units).</summary>
    public Vector3D TraceEnd { get; init; }

    /// <summary>How deep the trace started inside what it hit, in centimetres.</summary>
    public float PenetrationDepth { get; init; }

    /// <summary>Item index of the hit body; -1 for none.</summary>
    public int Item { get; init; } = -1;

    /// <summary>Physical material of the hit surface.</summary>
    public NetObjectReference PhysMaterial { get; init; } = NetObjectReference.None;

    /// <summary>The hit actor (or instance).</summary>
    public ActorInstanceHandle HitObject { get; init; } = ActorInstanceHandle.None;

    /// <summary>The hit component.</summary>
    public NetObjectReference Component { get; init; } = NetObjectReference.None;

    /// <summary>The hit bone.</summary>
    public NetworkName BoneName { get; init; } = NetworkName.None;

    /// <summary>Hit face of a triangle mesh; -1 for none.</summary>
    public int FaceIndex { get; init; } = -1;

    /// <summary>Hit element of a body.</summary>
    public byte ElementIndex { get; init; }

    /// <summary>Distance from the trace start to the impact point, in centimetres (not sent; derived).</summary>
    public double Distance
    {
        get
        {
            double x = ImpactPoint.X - TraceStart.X;
            double y = ImpactPoint.Y - TraceStart.Y;
            double z = ImpactPoint.Z - TraceStart.Z;
            return Math.Sqrt((x * x) + (y * y) + (z * z));
        }
    }

    /// <summary>Writes the hit.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (!float.IsFinite(Time) || !float.IsFinite(PenetrationDepth))
        {
            throw new InvalidPacketException("Hit numbers must be finite");
        }

        bool impactPointIsLocation = ImpactPoint == Location;
        bool impactNormalIsNormal = ImpactNormal == Normal;

        // A sender never flags the element index absent.
        uint flags = (BlockingHit ? BlockingHitFlag : 0) | (StartPenetrating ? StartPenetratingFlag : 0)
            | (impactPointIsLocation ? ImpactPointIsLocationFlag : 0) | (impactNormalIsNormal ? ImpactNormalIsNormalFlag : 0)
            | (Item == -1 ? NoItemFlag : 0) | (FaceIndex == -1 ? NoFaceIndexFlag : 0) | (PenetrationDepth == 0 ? NoPenetrationDepthFlag : 0);
        writer.WriteBits(flags, FlagBits);
        writer.WriteBits(BitConverter.SingleToUInt32Bits(Time), 32);
        QuantizedVector.Write(writer, Location, QuantizedVector.Whole);
        QuantizedNormal.Write(writer, Normal);
        if (!impactPointIsLocation)
        {
            QuantizedVector.Write(writer, ImpactPoint, QuantizedVector.Whole);
        }

        if (!impactNormalIsNormal)
        {
            QuantizedNormal.Write(writer, ImpactNormal);
        }

        QuantizedVector.Write(writer, TraceStart, QuantizedVector.Whole);
        QuantizedVector.Write(writer, TraceEnd, QuantizedVector.Whole);
        if (PenetrationDepth != 0)
        {
            writer.WriteBits(BitConverter.SingleToUInt32Bits(PenetrationDepth), 32);
        }

        if (Item != -1)
        {
            writer.WriteBits((uint)Item, 32);
        }

        PhysMaterial.Write(writer);
        HitObject.Write(writer);
        Component.Write(writer);
        BoneName.Write(writer);
        if (FaceIndex != -1)
        {
            writer.WriteBits((uint)FaceIndex, 32);
        }

        writer.WriteByte(ElementIndex);
    }

    /// <summary>Reads a hit.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The hit.</returns>
    public static HitResult Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        uint flags = (uint)reader.ReadBits(FlagBits);
        float time = ReadFloat(reader);
        Vector3D location = QuantizedVector.Read(reader, QuantizedVector.Whole);
        Vector3D normal = QuantizedNormal.Read(reader);
        Vector3D impactPoint = (flags & ImpactPointIsLocationFlag) != 0 ? location : QuantizedVector.Read(reader, QuantizedVector.Whole);
        Vector3D impactNormal = (flags & ImpactNormalIsNormalFlag) != 0 ? normal : QuantizedNormal.Read(reader);
        Vector3D traceStart = QuantizedVector.Read(reader, QuantizedVector.Whole);
        Vector3D traceEnd = QuantizedVector.Read(reader, QuantizedVector.Whole);
        float penetration = (flags & NoPenetrationDepthFlag) != 0 ? 0 : ReadFloat(reader);
        int item = (flags & NoItemFlag) != 0 ? -1 : (int)(uint)reader.ReadBits(32);
        NetObjectReference material = NetObjectReference.Read(reader);
        ActorInstanceHandle hitObject = ActorInstanceHandle.Read(reader);
        NetObjectReference component = NetObjectReference.Read(reader);
        NetworkName bone = NetworkName.Read(reader);
        int face = (flags & NoFaceIndexFlag) != 0 ? -1 : (int)(uint)reader.ReadBits(32);
        byte element = (flags & NoElementIndexFlag) != 0 ? NoElementIndex : reader.ReadByte();
        return new HitResult
        {
            BlockingHit = (flags & BlockingHitFlag) != 0,
            StartPenetrating = (flags & StartPenetratingFlag) != 0,
            Time = time,
            Location = location,
            ImpactPoint = impactPoint,
            Normal = normal,
            ImpactNormal = impactNormal,
            TraceStart = traceStart,
            TraceEnd = traceEnd,
            PenetrationDepth = penetration,
            Item = item,
            PhysMaterial = material,
            HitObject = hitObject,
            Component = component,
            BoneName = bone,
            FaceIndex = face,
            ElementIndex = element,
        };
    }

    private static float ReadFloat(BitReader reader)
    {
        float value = BitConverter.UInt32BitsToSingle((uint)reader.ReadBits(32));
        return float.IsFinite(value) ? value : throw new InvalidPacketException("Non-finite hit number");
    }
}
