using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// The missiles ARCs fire: unlike a bullet, each is an actor. It opens with its velocity and with the content of its
/// prediction component (<see cref="MissilePrediction"/>); the client flies it and plays its trail from there. Its
/// replicated movement follows; a movement without speed stops it, and the client plays its explosion there.
/// </summary>
public static class ArcMissiles
{
    /// <summary>Class whose replication layout a missile uses.</summary>
    public const string ActorClass = ClassPaths.Actor;

    /// <summary>Name of the component that lets the client fly the missile by itself.</summary>
    public const string PredictionComponent = "PredictionComponent";

    /// <summary>Export checksum of the prediction component.</summary>
    public const uint PredictionExportChecksum = 3083953247;

    /// <summary>The scale a missile spawns with.</summary>
    public static Vector3D Scale { get; } = new(3, 3, 3);

    /// <summary>Distance within which a missile is relevant to a player, in centimetres.</summary>
    public const double NetCullDistance = 40000;
}

/// <summary>What a missile's prediction component tells the client when the missile opens.</summary>
/// <param name="Socket">Index of the socket it was fired from (<c>SocketRepIndex</c>).</param>
/// <param name="InitialVelocity">Its velocity when it was fired, in centimetres per second (<c>InitialVelocityRep</c>).</param>
public sealed record MissilePrediction(ushort Socket, Vector3D InitialVelocity)
{
    private const uint SocketHandle = 5;
    private const uint VelocityHandle = 7;
    private const uint EndHandle = 0;

    /// <summary>The component's content.</summary>
    /// <returns>The content block.</returns>
    public ActorContentBlock ToBlock()
    {
        BitWriter writer = new();
        writer.WriteBit(false);
        writer.WritePacked(SocketHandle);
        writer.WriteBits(Socket, 16);
        writer.WritePacked(VelocityHandle);
        foreach (double axis in (ReadOnlySpan<double>)[InitialVelocity.X, InitialVelocity.Y, InitialVelocity.Z])
        {
            if (!double.IsFinite(axis))
            {
                throw new InvalidPacketException("Missile velocity must be finite");
            }

            writer.WriteBits(BitConverter.DoubleToUInt64Bits(axis), 64);
        }

        writer.WritePacked(EndHandle);
        return new ActorContentBlock(writer.ToArray(), writer.Length, true);
    }

    /// <summary>Reads the component's content.</summary>
    /// <param name="block">The content block.</param>
    /// <returns>The prediction.</returns>
    /// <exception cref="InvalidPacketException">The content is not a missile's opening prediction.</exception>
    public static MissilePrediction FromBlock(ActorContentBlock block)
    {
        ArgumentNullException.ThrowIfNull(block);
        BitReader reader = new(block.Payload, block.PayloadBits);
        if (!block.HasRepLayout || reader.ReadBit() || reader.ReadPacked() != SocketHandle)
        {
            throw Invalid();
        }

        ushort socket = (ushort)reader.ReadBits(16);
        if (reader.ReadPacked() != VelocityHandle)
        {
            throw Invalid();
        }

        Vector3D velocity = new(Axis(), Axis(), Axis());
        return reader.ReadPacked() == EndHandle ? new MissilePrediction(socket, velocity) : throw Invalid();

        double Axis() => BitConverter.UInt64BitsToDouble(reader.ReadBits(64));
    }

    private static InvalidPacketException Invalid() => new("Not a missile's opening prediction");
}
