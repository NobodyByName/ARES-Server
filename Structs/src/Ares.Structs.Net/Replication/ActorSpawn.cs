using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.Replication;

/// <summary>Opening an actor channel for an actor that already exists in the map.</summary>
/// <param name="Guid">The actor's static id.</param>
public sealed record StaticActorReference(ulong Guid)
{
    /// <summary>Writes the reference.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        if (Guid < 3 || !NetGuid.IsStatic(Guid))
        {
            throw new InvalidPacketException("Static actor requires an exported static id");
        }

        NetGuid.Write(writer, Guid);
    }

    /// <summary>Reads a reference that fills the whole reader.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The reference.</returns>
    public static StaticActorReference Read(BitReader reader)
    {
        StaticActorReference result = new(NetGuid.Read(reader));
        result.Write(new BitWriter());
        return reader.Remaining == 0 ? result : throw new InvalidPacketException("Trailing static actor data");
    }
}

/// <summary>
/// Opening an actor channel for a newly spawned actor: its id, archetype, level, and location.
/// Rotation uses compressed short axes; scale and velocity, when given, go as full-precision vectors, else the actor
/// keeps its defaults (unit scale, no velocity).
/// </summary>
/// <param name="Guid">The actor's dynamic id.</param>
/// <param name="Archetype">Static id of the archetype (class default object).</param>
/// <param name="Level">Static id of the level, or 0 for the persistent level.</param>
/// <param name="Location">Spawn location; zero is sent as "no location".</param>
/// <param name="Rotation">Spawn rotation in degrees.</param>
public sealed record ActorSpawn(ulong Guid, ulong Archetype, ulong Level, Vector3D Location, Rotator Rotation = default)
{
    /// <summary>Spawn scale; null keeps the archetype's scale (not sent).</summary>
    public Vector3D? Scale { get; init; }

    /// <summary>Spawn velocity; null starts the actor at rest (not sent).</summary>
    public Vector3D? Velocity { get; init; }

    /// <summary>Writes the spawn.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (Guid < 2 || NetGuid.IsStatic(Guid) || Archetype < 3 || !NetGuid.IsStatic(Archetype) || Level == 1
            || !Finite(Location) || !Finite(Scale ?? default) || !Finite(Velocity ?? default)
            || !double.IsFinite(Rotation.Pitch) || !double.IsFinite(Rotation.Yaw) || !double.IsFinite(Rotation.Roll))
        {
            throw new InvalidPacketException("Invalid actor spawn");
        }

        NetGuid.Write(writer, Guid);
        NetGuid.Write(writer, Archetype);
        NetGuid.Write(writer, Level);
        WriteVector(writer, Location == default ? null : Location);
        bool hasRotation = Rotation != default;
        writer.WriteBit(hasRotation);
        if (hasRotation)
        {
            WriteAxis(writer, Rotation.Pitch);
            WriteAxis(writer, Rotation.Yaw);
            WriteAxis(writer, Rotation.Roll);
        }

        WriteVector(writer, Scale);
        WriteVector(writer, Velocity);
    }

    /// <summary>Reads a spawn that fills the whole reader.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The spawn.</returns>
    public static ActorSpawn Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ulong actor = NetGuid.Read(reader);
        ulong archetype = NetGuid.Read(reader);
        ulong level = NetGuid.Read(reader);
        Vector3D location = ReadVector(reader) ?? default;
        Rotator rotation = reader.ReadBit() ? new Rotator(ReadAxis(reader), ReadAxis(reader), ReadAxis(reader)) : default;
        Vector3D? scale = ReadVector(reader);
        Vector3D? velocity = ReadVector(reader);
        if (reader.Remaining != 0)
        {
            throw new InvalidPacketException("Trailing spawn data");
        }

        ActorSpawn result = new(actor, archetype, level, location, rotation) { Scale = scale, Velocity = velocity };
        result.Write(new BitWriter());
        return result;
    }

    // An optional vector of the initial transform: a presence bit, then a clear quantization bit and three doubles.
    private static void WriteVector(BitWriter writer, Vector3D? vector)
    {
        writer.WriteBit(vector is not null);
        if (vector is not { } value)
        {
            return;
        }

        writer.WriteBit(false);
        foreach (double component in (ReadOnlySpan<double>)[value.X, value.Y, value.Z])
        {
            writer.WriteBits(BitConverter.DoubleToUInt64Bits(component), 64);
        }
    }

    private static Vector3D? ReadVector(BitReader reader)
    {
        if (!reader.ReadBit())
        {
            return null;
        }

        return reader.ReadBit()
            ? throw new InvalidPacketException("Quantized spawn vectors are not supported")
            : new Vector3D(ReadDouble(reader), ReadDouble(reader), ReadDouble(reader));
    }

    private static bool Finite(Vector3D vector) => double.IsFinite(vector.X) && double.IsFinite(vector.Y) && double.IsFinite(vector.Z);

    private static void WriteAxis(BitWriter writer, double angle)
    {
        ushort compressed = (ushort)((int)Math.Floor(((angle % 360) * 65536 / 360) + 0.5) & 65535);
        writer.WriteBit(compressed != 0);
        if (compressed != 0)
        {
            writer.WriteBits(compressed, 16);
        }
    }

    private static double ReadAxis(BitReader reader) => reader.ReadBit() ? reader.ReadBits(16) * 360.0 / 65536 : 0;

    private static double ReadDouble(BitReader reader) => BitConverter.UInt64BitsToDouble(reader.ReadBits(64));
}

/// <summary>
/// Fields a player controller's channel carries after its spawn: they bind the controller to the
/// client's local player.
/// </summary>
/// <param name="PlayerIndex">Local player index.</param>
/// <param name="HandshakeId">Handshake id.</param>
/// <param name="ConnectionIdentifier">Connection identifier.</param>
public sealed record PlayerControllerOpen(byte PlayerIndex, uint HandshakeId, int ConnectionIdentifier)
{
    /// <summary>Writes the fields.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteByte(PlayerIndex);
        writer.WriteBits(HandshakeId, 32);
        writer.WriteBits((uint)ConnectionIdentifier, 32);
    }

    /// <summary>Reads the fields.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The fields.</returns>
    public static PlayerControllerOpen Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new PlayerControllerOpen(reader.ReadByte(), (uint)reader.ReadBits(32), (int)(uint)reader.ReadBits(32));
    }
}
