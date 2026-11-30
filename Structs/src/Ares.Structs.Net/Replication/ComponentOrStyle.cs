using Ares.Structs.Core.Serialization;

namespace Ares.Structs.Net.Replication;

/// <summary>
/// A reference to a component of an actor or to a style of an actor (<c>FComponentOrStyle</c>). The component form is
/// two flag bits (set, then clear) followed by the component's id; the style form is two set flag bits, the actor's id
/// and <see cref="StyleValueBits"/> bits naming the style within it (<see cref="UnknownStyleValue"/>, 0 for an ARC's
/// own style).
/// </summary>
/// <param name="Component">Object id of the scene component, or of the actor for a style reference.</param>
public sealed record ComponentOrStyle(ulong Component)
{
    /// <summary>Bits of <see cref="UnknownStyleValue"/> after the actor's id in the style form.</summary>
    public const int StyleValueBits = 16;

    /// <summary>Whether the reference names a style of the actor <see cref="Component"/> rather than a component.</summary>
    public bool IsStyle { get; init; }

    /// <summary>The value that names the style within the actor (style form only).</summary>
    public ushort UnknownStyleValue { get; init; }

    /// <summary>A reference to a style of an actor.</summary>
    /// <param name="actor">Object id of the actor.</param>
    /// <param name="unknownStyleValue">The value naming the style within it.</param>
    /// <returns>The reference.</returns>
    public static ComponentOrStyle Style(ulong actor, ushort unknownStyleValue = 0) => new(actor) { IsStyle = true, UnknownStyleValue = unknownStyleValue };

    /// <summary>Writes the reference.</summary>
    /// <param name="writer">Destination.</param>
    public void Write(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (Component < 2)
        {
            throw new InvalidPacketException("Component or style reference requires an object id");
        }

        writer.WriteBit(true);
        writer.WriteBit(IsStyle);
        NetGuid.Write(writer, Component);
        if (IsStyle)
        {
            writer.WriteBits(UnknownStyleValue, StyleValueBits);
        }
    }

    /// <summary>Reads a reference.</summary>
    /// <param name="reader">Source.</param>
    /// <returns>The reference.</returns>
    public static ComponentOrStyle Read(BitReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        if (!reader.ReadBit())
        {
            throw new InvalidPacketException("Empty component or style references are not supported");
        }

        bool style = reader.ReadBit();
        ComponentOrStyle result = new(NetGuid.Read(reader)) { IsStyle = style };
        if (style)
        {
            result = result with { UnknownStyleValue = (ushort)reader.ReadBits(StyleValueBits) };
        }

        return result.Component >= 2 ? result : throw new InvalidPacketException("Component or style reference requires an object id");
    }
}
