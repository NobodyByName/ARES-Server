using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Pings;

/// <summary>
/// What a client asks of its player controller's ping manager. Each parameter has a presence bit; one left out is zero or
/// empty.
/// </summary>
/// <param name="Function">The server function's name.</param>
public abstract record PingRequest(string Function)
{
    /// <summary>Name of the ping manager in the player controller.</summary>
    public const string ComponentName = "PingManager";

    /// <summary>Class of the ping manager.</summary>
    public const string ComponentClass = ClassPaths.PingManager;

    /// <summary>Writes the parameters.</summary>
    /// <param name="writer">Destination.</param>
    /// <param name="tagCount">Tags in the game's network tag list.</param>
    public abstract void WriteParameters(BitWriter writer, int tagCount);

    /// <summary>Reads a request.</summary>
    /// <param name="function">The server function's name.</param>
    /// <param name="payload">The call's parameters.</param>
    /// <param name="tagCount">Tags in the game's network tag list.</param>
    /// <returns>The request.</returns>
    /// <exception cref="InvalidPacketException">It does not decode, or names a kind the game does not have.</exception>
    public static PingRequest Read(string function, ActorFieldPayload payload, int tagCount)
    {
        ArgumentNullException.ThrowIfNull(payload);
        BitReader reader = new(payload.Payload, payload.PayloadBits);
        PingRequest request = function switch
        {
            FunctionNames.ServerSetNewPing => NewPingRequest.ReadParameters(reader, tagCount),
            FunctionNames.ServerPerformGroundPing => GroundPingRequest.ReadParameters(reader, tagCount),
            FunctionNames.ServerInteractWithExistingPing => PingReplyRequest.ReadParameters(reader),
            FunctionNames.ServerDetachPing => new DetachPingRequest(ReadInt(reader)),
            _ => throw new InvalidPacketException("Not a ping call"),
        };
        return reader.Remaining == 0 ? request : throw new InvalidPacketException("Trailing ping call bits");
    }

    private protected static void WriteInt(BitWriter writer, int value)
    {
        writer.WriteBit(value != 0);
        if (value != 0)
        {
            writer.WriteBits((uint)value, 32);
        }
    }

    private protected static int ReadInt(BitReader reader) => reader.ReadBit() ? (int)(uint)reader.ReadBits(32) : 0;

    private protected static void WriteEnum<T>(BitWriter writer, T value, int bits)
        where T : struct, Enum
    {
        uint number = Convert.ToUInt32(value, System.Globalization.CultureInfo.InvariantCulture);
        writer.WriteBit(number != 0);
        if (number != 0)
        {
            writer.WriteBits(number, bits);
        }
    }

    private protected static T ReadEnum<T>(BitReader reader, int bits)
        where T : struct, Enum
    {
        T value = (T)Enum.ToObject(typeof(T), reader.ReadBit() ? (int)reader.ReadBits(bits) : 0);
        return Enum.IsDefined(value) ? value : throw new InvalidPacketException($"Unknown {typeof(T).Name}");
    }

    private protected static void WriteVector(BitWriter writer, Vector3D value)
    {
        writer.WriteBit(value != default);
        if (value != default)
        {
            PingWire.WriteVector(writer, value);
        }
    }

    private protected static Vector3D ReadVector(BitReader reader) => reader.ReadBit() ? PingWire.ReadVector(reader) : default;

    private protected static void WriteTag(BitWriter writer, NetGameplayTag? tag, int tagCount)
    {
        writer.WriteBit(tag is not null);
        if (tag is not null)
        {
            PingWire.WriteTag(writer, tag, tagCount);
        }
    }

    private protected static NetGameplayTag? ReadTag(BitReader reader, int tagCount) => reader.ReadBit() ? PingWire.ReadTag(reader, tagCount) : null;
}

/// <summary>A ping on what the player points at (<c>ServerSetNewPing</c>).</summary>
/// <param name="Location">Where, relative to <paramref name="Space"/>.</param>
/// <param name="Normal">Which way the surface faces.</param>
/// <param name="Space">What the location is relative to.</param>
/// <param name="Target">What the player points at, or null.</param>
/// <param name="Broadcast">Who hears the line.</param>
/// <param name="Text">A name of the client's own for the ping, or null.</param>
/// <param name="Icon">An icon of the client's own, or empty.</param>
/// <param name="DialogueTag">The tag that adds to the line, or null.</param>
/// <param name="Intent">The ping's kind.</param>
public sealed record NewPingRequest(Vector3D Location, Vector3D Normal, PingSpace Space, PingAnchor? Target, PingBroadcast Broadcast, LocalizedText? Text, string Icon,
    NetGameplayTag? DialogueTag, PingIntent Intent)
    : PingRequest(FunctionNames.ServerSetNewPing)
{
    private const int SpaceBits = 3;

    /// <inheritdoc />
    public override void WriteParameters(BitWriter writer, int tagCount)
    {
        ArgumentNullException.ThrowIfNull(writer);
        WriteVector(writer, Location);
        WriteVector(writer, Normal);
        WriteEnum(writer, Space, SpaceBits);
        writer.WriteBit(Target is not null);
        if (Target is not null)
        {
            PingAnchor.Write(writer, Target);
        }

        WriteEnum(writer, Broadcast, Ping.BroadcastBits);
        writer.WriteBit(Text is not null);
        if (Text is not null)
        {
            PingWire.WriteText(writer, Text);
        }

        writer.WriteBit(Icon.Length > 0);
        if (Icon.Length > 0)
        {
            PingWire.WriteIcon(writer, Icon);
        }

        WriteTag(writer, DialogueTag, tagCount);
        WriteEnum(writer, Intent, Ping.IntentBits);
    }

    internal static NewPingRequest ReadParameters(BitReader reader, int tagCount) => new(
        ReadVector(reader),
        ReadVector(reader),
        ReadEnum<PingSpace>(reader, SpaceBits),
        reader.ReadBit() ? PingAnchor.Read(reader) : null,
        ReadEnum<PingBroadcast>(reader, Ping.BroadcastBits),
        reader.ReadBit() ? PingWire.ReadText(reader) : null,
        reader.ReadBit() ? PingWire.ReadIcon(reader) : "",
        ReadTag(reader, tagCount),
        ReadEnum<PingIntent>(reader, Ping.IntentBits));
}

/// <summary>A ping on the ground below or above a place of the map (<c>ServerPerformGroundPing</c>).</summary>
/// <param name="Location">The place, at a height of the client's choosing.</param>
/// <param name="Broadcast">Who hears the line.</param>
/// <param name="OverlapThreshold">How near another ping the client means that one, in centimetres.</param>
/// <param name="Intent">The ping's kind.</param>
/// <param name="DialogueTag">The tag that adds to the line, or null.</param>
public sealed record GroundPingRequest(Vector3D Location, PingBroadcast Broadcast, double OverlapThreshold, PingIntent Intent, NetGameplayTag? DialogueTag)
    : PingRequest(FunctionNames.ServerPerformGroundPing)
{
    /// <inheritdoc />
    public override void WriteParameters(BitWriter writer, int tagCount)
    {
        ArgumentNullException.ThrowIfNull(writer);
        WriteVector(writer, Location);
        WriteEnum(writer, Broadcast, Ping.BroadcastBits);
        writer.WriteBit(OverlapThreshold != 0);
        if (OverlapThreshold != 0)
        {
            PingWire.WriteDouble(writer, OverlapThreshold);
        }

        WriteEnum(writer, Intent, Ping.IntentBits);
        WriteTag(writer, DialogueTag, tagCount);
    }

    internal static GroundPingRequest ReadParameters(BitReader reader, int tagCount) => new(
        ReadVector(reader),
        ReadEnum<PingBroadcast>(reader, Ping.BroadcastBits),
        reader.ReadBit() ? PingWire.ReadDouble(reader) : 0,
        ReadEnum<PingIntent>(reader, Ping.IntentBits),
        ReadTag(reader, tagCount));
}

/// <summary>An answer to a ping, or its removal by who made it (<c>ServerInteractWithExistingPing</c>).</summary>
/// <param name="CreatorPawn">The character of the ping's maker.</param>
/// <param name="PingId">The ping.</param>
/// <param name="Pawn">The character of who answers.</param>
/// <param name="Intent">The answer.</param>
/// <param name="Broadcast">Who hears the line.</param>
public sealed record PingReplyRequest(NetObjectReference CreatorPawn, int PingId, NetObjectReference Pawn, PingIntent Intent, PingBroadcast Broadcast)
    : PingRequest(FunctionNames.ServerInteractWithExistingPing)
{
    /// <inheritdoc />
    public override void WriteParameters(BitWriter writer, int tagCount)
    {
        ArgumentNullException.ThrowIfNull(writer);
        CreatorPawn.WriteParameter(writer);
        WriteInt(writer, PingId);
        Pawn.WriteParameter(writer);
        WriteEnum(writer, Intent, Ping.IntentBits);
        WriteEnum(writer, Broadcast, Ping.BroadcastBits);
    }

    internal static PingReplyRequest ReadParameters(BitReader reader) => new(
        NetObjectReference.ReadParameter(reader),
        ReadInt(reader),
        NetObjectReference.ReadParameter(reader),
        ReadEnum<PingIntent>(reader, Ping.IntentBits),
        ReadEnum<PingBroadcast>(reader, Ping.BroadcastBits));
}

/// <summary>The maker's client no longer sees what its ping is attached to, or the time it may stay so is up (<c>ServerDetachPing</c>).</summary>
/// <param name="PingId">The ping.</param>
public sealed record DetachPingRequest(int PingId) : PingRequest(FunctionNames.ServerDetachPing)
{
    /// <inheritdoc />
    public override void WriteParameters(BitWriter writer, int tagCount)
    {
        ArgumentNullException.ThrowIfNull(writer);
        WriteInt(writer, PingId);
    }
}
