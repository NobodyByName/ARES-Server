using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.Replication;

/// <summary>
/// An object reference inside a value, as a client writes it: the object's network id, or, for an object it has no
/// id for, the path-reference id <see cref="PathGuid"/> followed by export flags and, when the flags carry a path,
/// the outer's reference, the object's name and optionally its class checksum.
/// </summary>
/// <param name="Guid">Network id; 0 for none, <see cref="PathGuid"/> when the object is named by path.</param>
/// <param name="Outer">For a path reference with a path: the outer object's reference.</param>
/// <param name="Path">For a path reference with a path: the object's name inside its outer.</param>
/// <param name="Checksum">For a path reference with a path: the class checksum, when sent.</param>
/// <param name="NoLoad">For a path reference: whether the receiver must not load the object.</param>
public sealed record NetObjectReference(ulong Guid, NetObjectReference? Outer = null, string? Path = null, uint? Checksum = null, bool NoLoad = false)
{
    /// <summary>The id that announces a path reference.</summary>
    public const ulong PathGuid = 1;

    /// <summary>Longest accepted outer chain.</summary>
    public const int MaxDepth = 8;

    private const int PathLimit = 1024;
    private const byte PathFlag = 1;
    private const byte NoLoadFlag = 2;
    private const byte ChecksumFlag = 4;

    /// <summary>No object.</summary>
    public static NetObjectReference None { get; } = new(0);

    /// <summary>Whether the object is named by path rather than by id.</summary>
    public bool ByPath => Guid == PathGuid;

    /// <summary>
    /// The id of the object, or for a path reference the id of the nearest outer sent by id (0 when there is none).
    /// </summary>
    public ulong NearestGuid => ByPath ? Outer?.NearestGuid ?? 0 : Guid;

    /// <summary>Writes the reference.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        // The ids and flags go from the reference outward; the names follow from the outermost named reference inward.
        List<NetObjectReference> named = [];
        NetObjectReference? current = this;
        while (current is not null)
        {
            if (named.Count > MaxDepth)
            {
                throw new InvalidPacketException("Object reference chain too long");
            }

            current.WriteHead(writer);
            if (current.Path is null)
            {
                break;
            }

            named.Add(current);
            current = current.Outer;
        }

        for (int index = named.Count - 1; index >= 0; index--)
        {
            named[index].WriteName(writer);
        }
    }

    /// <summary>Reads a reference.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The reference.</returns>
    public static NetObjectReference Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        // The flags of each named reference, from the reference outward, until one without a name ends the chain.
        List<byte> named = [];
        while (true)
        {
            if (named.Count > MaxDepth)
            {
                throw new InvalidPacketException("Object reference chain too long");
            }

            ulong guid = NetGuid.Read(reader);
            if (guid != PathGuid)
            {
                return ReadNames(reader, named, guid == 0 ? None : new NetObjectReference(guid));
            }

            byte flags = reader.ReadByte();
            if ((flags & PathFlag) == 0)
            {
                return ReadNames(reader, named, new NetObjectReference(guid, NoLoad: (flags & NoLoadFlag) != 0));
            }

            named.Add(flags);
        }
    }

    /// <summary>Writes the reference as a call's parameter: a presence bit, then the reference unless it names no object.</summary>
    /// <param name="writer">Destination.</param>
    public void WriteParameter(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteBit(Guid != 0);
        if (Guid != 0)
        {
            Write(writer);
        }
    }

    /// <summary>Reads a call's parameter (see <see cref="WriteParameter"/>).</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The reference; <see cref="None"/> when it was left out.</returns>
    public static NetObjectReference ReadParameter(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return reader.ReadBit() ? Read(reader) : None;
    }

    // Reads the names of the named references, from the outermost inward, around the reference that ended the chain.
    private static NetObjectReference ReadNames(BitReader reader, List<byte> named, NetObjectReference outermost)
    {
        NetObjectReference reference = outermost;
        for (int index = named.Count - 1; index >= 0; index--)
        {
            byte flags = named[index];
            string path = reader.ReadString(PathLimit);
            uint? checksum = (flags & ChecksumFlag) != 0 ? (uint)reader.ReadBits(32) : null;
            reference = new NetObjectReference(PathGuid, reference, path, checksum, (flags & NoLoadFlag) != 0);
        }

        return reference;
    }

    // Writes the id and, for a path reference, the export flags.
    private void WriteHead(BitWriter writer)
    {
        NetGuid.Write(writer, Guid);
        if (!ByPath)
        {
            if (Outer is not null || Path is not null || Checksum is not null || NoLoad)
            {
                throw new InvalidPacketException("Only path references carry a path");
            }

            return;
        }

        if ((Path is null) != (Outer is null) || (Path is null && Checksum is not null))
        {
            throw new InvalidPacketException("A path reference needs both its outer and its path");
        }

        writer.WriteByte((byte)((Path is null ? 0 : PathFlag) | (NoLoad ? NoLoadFlag : 0) | (Checksum is null ? 0 : ChecksumFlag)));
    }

    // Writes the name and class checksum of a path reference with a path.
    private void WriteName(BitWriter writer)
    {
        writer.WriteString(Path!, PathLimit);
        if (Checksum is { } checksum)
        {
            writer.WriteBits(checksum, 32);
        }
    }
}
