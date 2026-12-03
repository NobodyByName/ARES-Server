using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// A shield item object's durability and armor value as one property delta (class <c>ArmorItemBase</c>, a subclass of
/// <c>ItemBase</c>): <c>DurabilityVal</c> (the item base's handle <see cref="DurabilityHandle"/>, a double) then
/// <c>ArmorValue</c> (handle <see cref="ArmorValueHandle"/>, the armor class's replicated member after the item base's, a
/// double). The armor value is the shield's remaining health, as the character's health component has it.
/// </summary>
/// <param name="Durability">The item's durability, 0 to 1.</param>
/// <param name="ArmorValue">The shield's remaining health.</param>
public sealed record ArmorItemProperties(double Durability, double ArmorValue)
{
    /// <summary>Handle of <c>ArmorValue</c>: the one replicated member the armor item class adds to the item base.</summary>
    public const int ArmorValueHandle = 13;

    /// <summary>
    /// Checksum the game expects when a shield item class is exported: its replicated members are the item base's and the
    /// armor item class's, which no shield blueprint adds to.
    /// </summary>
    public const uint ExportChecksum = 0xCD5489B3U;

    /// <summary>Handle of <c>DurabilityVal</c> in the item base's layout.</summary>
    public static int DurabilityHandle { get; } = new PropertyLayout(GameReplication.Catalog, ClassPaths.ItemBase).Command(PropertyNames.DurabilityVal).Handle;

    /// <summary>The property delta.</summary>
    /// <returns>The content block, with property layout.</returns>
    public ActorContentBlock ToBlock()
    {
        BitWriter writer = new();
        writer.WriteBit(false);
        WriteDouble(writer, DurabilityHandle, Durability);
        WriteDouble(writer, ArmorValueHandle, ArmorValue);
        writer.WritePacked(0);
        return new ActorContentBlock(writer.ToArray(), writer.Length, true);
    }

    /// <summary>Reads a property delta holding exactly these two members.</summary>
    /// <param name="block">The content block.</param>
    /// <returns>The values.</returns>
    public static ArmorItemProperties Read(ActorContentBlock block)
    {
        ArgumentNullException.ThrowIfNull(block);
        BitReader reader = new(block.Payload, block.PayloadBits);
        if (!block.HasRepLayout || reader.ReadBit())
        {
            throw new InvalidPacketException("Expected a property delta");
        }

        double durability = ReadDouble(reader, DurabilityHandle);
        double armor = ReadDouble(reader, ArmorValueHandle);
        return reader.ReadPacked() == 0 && reader.Remaining == 0
            ? new ArmorItemProperties(durability, armor)
            : throw new InvalidPacketException("Unexpected armor item members");
    }

    private static void WriteDouble(BitWriter writer, int handle, double value)
    {
        writer.WritePacked((uint)handle);
        writer.WriteBits(BitConverter.DoubleToUInt64Bits(double.IsFinite(value) ? value : throw new InvalidPacketException("Armor item numbers must be finite")), 64);
    }

    private static double ReadDouble(BitReader reader, int handle)
    {
        if (reader.ReadPacked() != handle)
        {
            throw new InvalidPacketException("Unexpected armor item members");
        }

        double value = BitConverter.UInt64BitsToDouble(reader.ReadBits(64));
        return double.IsFinite(value) ? value : throw new InvalidPacketException("Non-finite armor item number");
    }
}
