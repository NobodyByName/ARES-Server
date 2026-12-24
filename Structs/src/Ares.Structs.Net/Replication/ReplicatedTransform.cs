using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.Replication;

/// <summary>
/// The place of an actor that clients move smoothly themselves (<c>FReplicatedTransform</c>, the root transform of an
/// <c>EmbarkActorTransformInterpolatorComponent</c>), in the form a carried object sends it: seven flag bits, the location
/// in tenths of a centimetre and the rotation in 65536ths of a turn, each axis behind a bit that says whether it turns. No
/// other form is read.
/// </summary>
/// <param name="Location">Location.</param>
/// <param name="Rotation">Rotation in degrees.</param>
public sealed record ReplicatedTransform(Vector3D Location, Rotator Rotation)
{
    private const int FlagBits = 7;
    private const uint UnsettledFlag = 1U << 2;

    // The flags every carried object sends. The first two go with the location and the rotation; what the others say is not known.
    private const uint SentFlags = 0b0011011;
    private const int AxisSteps = 1 << AxisBits;
    private const int AxisBits = 16;

    /// <summary>
    /// The third flag: set in an object's first state and clear once it lies still. That it tells a moving object from one
    /// at rest is an assumption.
    /// </summary>
    public bool Unsettled { get; init; }

    /// <summary>Writes the transform.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteBits(SentFlags | (Unsettled ? UnsettledFlag : 0), FlagBits);
        QuantizedVector.Write(writer, Location, QuantizedVector.Tenths);
        foreach (double angle in (ReadOnlySpan<double>)[Rotation.Pitch, Rotation.Yaw, Rotation.Roll])
        {
            if (!double.IsFinite(angle))
            {
                throw new InvalidPacketException("Rotation must be finite");
            }

            // Rounds like the engine (FMath::RoundToInt) and keeps the low 16 bits.
            uint compressed = (uint)((int)Math.Floor(((angle % 360) * AxisSteps / 360) + 0.5) & (AxisSteps - 1));
            writer.WriteBit(compressed != 0);
            if (compressed != 0)
            {
                writer.WriteBits(compressed, AxisBits);
            }
        }
    }

    /// <summary>Reads a transform.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The transform, quantized as sent.</returns>
    public static ReplicatedTransform Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        uint flags = (uint)reader.ReadBits(FlagBits);
        if ((flags & ~UnsettledFlag) != SentFlags)
        {
            throw new InvalidPacketException("Unsupported replicated transform");
        }

        Vector3D location = QuantizedVector.Read(reader, QuantizedVector.Tenths);
        return new ReplicatedTransform(location, new Rotator(ReadAxis(reader), ReadAxis(reader), ReadAxis(reader))) { Unsettled = (flags & UnsettledFlag) != 0 };
    }

    private static double ReadAxis(BitReader reader) => reader.ReadBit() ? reader.ReadBits(AxisBits) * 360.0 / AxisSteps : 0;
}
