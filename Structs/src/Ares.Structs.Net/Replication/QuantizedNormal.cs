using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.Replication;

/// <summary>
/// A direction quantized for the network, as <c>FVector_NetQuantizeNormal</c> sends it: each component in -1 to 1,
/// scaled by 32767, rounded and sent biased by 32768 in 16 bits. Components outside the range are clamped.
/// </summary>
public static class QuantizedNormal
{
    /// <summary>Bits sent for the whole vector.</summary>
    public const int Bits = 3 * ComponentBits;

    private const int ComponentBits = 16;
    private const int Scale = (1 << (ComponentBits - 1)) - 1;
    private const int Bias = 1 << (ComponentBits - 1);
    private const int MaxDelta = (1 << ComponentBits) - 1;

    /// <summary>Writes a direction.</summary>
    /// <param name="writer">Destination.</param>
    /// <param name="value">The direction; its components must be finite.</param>
    public static void Write(BitWriter writer, Vector3D value)
    {
        ArgumentNullException.ThrowIfNull(writer);
        foreach (double component in (ReadOnlySpan<double>)[value.X, value.Y, value.Z])
        {
            if (!double.IsFinite(component))
            {
                throw new InvalidPacketException("Quantized normal components must be finite");
            }

            long delta = (long)Math.Floor((component * Scale) + 0.5) + Bias;
            writer.WriteBits((ulong)Math.Clamp(delta, 0, MaxDelta), ComponentBits);
        }
    }

    /// <summary>Reads a direction.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The direction.</returns>
    public static Vector3D Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new Vector3D(Component(reader), Component(reader), Component(reader));
    }

    private static double Component(BitReader reader) => ((int)reader.ReadBits(ComponentBits) - Bias) * (1.0 / Scale);
}
