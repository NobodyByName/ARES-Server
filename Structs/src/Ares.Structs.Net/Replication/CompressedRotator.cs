using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.Replication;

/// <summary>
/// The engine's compressed rotation: for each axis (pitch, yaw, roll) a bit that says whether it is turned, then the angle in
/// 65536ths of a turn.
/// </summary>
internal static class CompressedRotator
{
    private const int Steps = 65536;

    /// <summary>Writes a rotation.</summary>
    /// <param name="writer">Destination.</param>
    /// <param name="rotation">The rotation; its angles must be finite.</param>
    public static void Write(BitWriter writer, Rotator rotation)
    {
        WriteAxis(writer, rotation.Pitch);
        WriteAxis(writer, rotation.Yaw);
        WriteAxis(writer, rotation.Roll);
    }

    /// <summary>Reads a rotation.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The rotation, each angle from 0 up to 360 degrees.</returns>
    public static Rotator Read(BitReader reader) => new(ReadAxis(reader), ReadAxis(reader), ReadAxis(reader));

    private static void WriteAxis(BitWriter writer, double angle)
    {
        ushort compressed = (ushort)((int)Math.Floor(((angle % 360) * Steps / 360) + 0.5) & (Steps - 1));
        writer.WriteBit(compressed != 0);
        if (compressed != 0)
        {
            writer.WriteBits(compressed, 16);
        }
    }

    private static double ReadAxis(BitReader reader) => reader.ReadBit() ? reader.ReadBits(16) * 360.0 / Steps : 0;
}
