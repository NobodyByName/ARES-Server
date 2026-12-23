using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// An ARC's item container component (<c>UConstructableItemContainerComponent</c>), which stands for the containers of all
/// its parts. It replicates no property of its own for them: the containers are in <see cref="ArcDebrisContainers"/>, and
/// the sound of a part's search goes to every client as a call, <c>MulticastSetSoundState</c>.
/// </summary>
public static class ArcItemContainer
{
    /// <summary>Name of the component in the ARC.</summary>
    public const string ComponentName = "ItemContainerComponent";

    /// <summary>Number of fields of the class: those of a scene component, <c>SoundData</c> and the sound call.</summary>
    public const int FieldCount = 19;

    /// <summary>Field of the sound call.</summary>
    public const int SoundStateField = 18;

    /// <summary>The volume the game plays a search at.</summary>
    public const double FullVolume = 1;

    private const int StateBits = 3;
    private const int DoubleBits = 64;

    /// <summary>
    /// The sound call: each parameter behind a bit that says whether it is there; the silent state is left out.
    /// </summary>
    /// <param name="sound">The sound state.</param>
    /// <param name="arc">Object id of the ARC.</param>
    /// <param name="partId">The searched part, where the sound plays.</param>
    /// <param name="volume">The volume, which a skill of the searching character lowers.</param>
    /// <returns>The content block, for the component's <see cref="StableSubobjectContent"/>.</returns>
    public static ActorContentBlock SoundBlock(ItemContainerSoundState sound, ulong arc, int partId, double volume = FullVolume)
    {
        BitWriter call = new();
        call.WriteBit(sound != ItemContainerSoundState.None);
        if (sound != ItemContainerSoundState.None)
        {
            call.WriteBits((ulong)sound, StateBits);
        }

        call.WriteBit(true);
        call.WriteBits(BitConverter.DoubleToUInt64Bits(volume), DoubleBits);
        call.WriteBit(true);
        ComponentOrStyle.Style(arc, checked((ushort)partId)).Write(call);
        BitWriter writer = new();
        new ActorFieldPayload(SoundStateField, call.ToArray(), call.Length).Write(writer, FieldCount);
        return new ActorContentBlock(writer.ToArray(), writer.Length, false);
    }

    /// <summary>Reads a sound call.</summary>
    /// <param name="block">The component's content block.</param>
    /// <returns>The sound state, where it plays and its volume.</returns>
    public static (ItemContainerSoundState Sound, ComponentOrStyle At, double Volume) ReadSoundBlock(ActorContentBlock block)
    {
        ArgumentNullException.ThrowIfNull(block);
        ActorFieldPayload field = ActorFieldPayload.Read(new BitReader(block.Payload, block.PayloadBits), FieldCount);
        if (field.Index != SoundStateField)
        {
            throw new InvalidPacketException("Not a sound state call");
        }

        BitReader reader = new(field.Payload, field.PayloadBits);
        ItemContainerSoundState sound = reader.ReadBit() ? (ItemContainerSoundState)reader.ReadBits(StateBits) : ItemContainerSoundState.None;
        double volume = reader.ReadBit() ? BitConverter.UInt64BitsToDouble(reader.ReadBits(DoubleBits)) : 0;
        return reader.ReadBit() ? (sound, ComponentOrStyle.Read(reader), volume) : throw new InvalidPacketException("A sound state call names where it plays");
    }
}
