using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

public sealed class PendulumCodecTests
{
    private static PendulumCodec Codec => PendulumCodec.Default;

    [Fact]
    public void Frame_sequences_match_the_reference()
    {
        foreach (IReadOnlyList<(PendulumSlot[] Slots, string Encoded, long Bits)> sequence in PendulumCodecVectors.Sequences)
        {
            IReadOnlyDictionary<int, PendulumSlot> previous = new Dictionary<int, PendulumSlot>();
            foreach ((PendulumSlot[] slots, string encoded, long bits) in sequence)
            {
                IReadOnlyDictionary<int, PendulumSlot> baseline = previous;
                Assert.Equal((encoded, bits), Encode(writer => Codec.WriteFrame(writer, slots, baseline)));

                Dictionary<int, PendulumSlot> decoded = Codec.ReadFrame(new BitReader(Convert.FromHexString(encoded), bits), baseline);
                Assert.Equal(slots.Length, decoded.Count);
                Assert.Equal((encoded, bits), Encode(writer => Codec.WriteFrame(writer, decoded.Values, baseline)));
                previous = slots.ToDictionary(slot => slot.Slot);
            }
        }
    }

    [Fact]
    public void Pawn_frames_are_rebuilt_from_the_published_initial_state()
    {
        PendulumSlot[] reset = PawnSlots(5000, (1000.5, -2000.25, 300.0));
        Assert.Equal((PendulumCodecVectors.PawnReset, PendulumCodecVectors.PawnResetBits), Encode(writer => Codec.WriteFrame(writer, reset, new Dictionary<int, PendulumSlot>())));

        Dictionary<int, PendulumSlot> before = PawnSlots(5000, null).ToDictionary(slot => slot.Slot);
        Assert.Equal((PendulumCodecVectors.PawnSteady, PendulumCodecVectors.PawnSteadyBits), Encode(writer => Codec.WriteFrame(writer, PawnSlots(5003, null), before)));
    }

    [Fact]
    public void A_frame_is_the_same_whatever_order_its_slots_come_in()
    {
        Dictionary<int, PendulumSlot> before = PawnSlots(5000, null).ToDictionary(slot => slot.Slot);
        PendulumSlot[] slots = PawnSlots(5003, (1000.5, -2000.25, 300.0));
        PendulumSlot[] reversed = [.. slots.Reverse()];

        Assert.Equal(Encode(writer => Codec.WriteFrame(writer, slots, before)), Encode(writer => Codec.WriteFrame(writer, reversed, before)));
        Assert.Equal(Encode(writer => Codec.WriteFrame(writer, slots, new Dictionary<int, PendulumSlot>())),
            Encode(writer => Codec.WriteFrame(writer, reversed, new Dictionary<int, PendulumSlot>())));
    }

    [Fact]
    public void A_frame_with_a_slot_twice_is_refused()
    {
        PendulumSlot[] slots = PawnSlots(5000, null);
        Assert.Throws<ArgumentException>(() => Codec.WriteFrame(new BitWriter(), [.. slots, slots[0]], new Dictionary<int, PendulumSlot>()));
    }

    // The game reads the value of a slot a frame lays out anew whenever the slot holds a variable: the frame does not
    // name it as changed, and its value restarts from the descriptor's default.
    [Fact]
    public void A_slot_laid_out_anew_is_read_when_it_holds_a_variable()
    {
        Dictionary<int, PendulumSlot> before = PawnSlots(5000, null).ToDictionary(slot => slot.Slot);
        PendulumSlot graph = before[PawnBlackboard.GraphStateSlot];
        int descriptor = graph.DescriptorId!.Value;
        int page = before.Values.Max(slot => slot.Position + slot.Size);
        byte[] value = Codec.Value(descriptor, [new PendulumIntegerValue(PawnBlackboard.TickField, 7)]);

        BitWriter writer = new();
        writer.WriteBit(true);
        SlotMask(writer, 1UL << graph.Slot);
        SlotMask(writer, 0);
        writer.WriteBounded((uint)page, 64);
        writer.WriteBounded((uint)graph.Size, 63);
        writer.WriteBit(false);
        SlotMask(writer, 0);
        Codec.WriteValue(writer, descriptor, value, Codec.DefaultValue(descriptor));

        BitReader reader = new(writer.ToArray(), writer.Length);
        Dictionary<int, PendulumSlot> decoded = Codec.ReadFrame(reader, before);

        Assert.Equal(0, reader.Remaining);
        Assert.Equal((page, graph.Size, graph.DescriptorId), (decoded[graph.Slot].Position, decoded[graph.Slot].Size, decoded[graph.Slot].DescriptorId));
        Assert.Equal(value, decoded[graph.Slot].Value);
        Assert.All(before.Values.Where(slot => slot.Slot != graph.Slot), slot => Assert.Same(slot, decoded[slot.Slot]));
    }

    [Fact]
    public void Integer_fields_read_back_what_was_applied()
    {
        int descriptor = PendulumInput.SlotDescriptors[PendulumInput.InteractionSlot];
        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[descriptor].Fields;
        byte[] value = Codec.Value(descriptor, [
            new PendulumIntegerValue(PendulumInput.InteractionRequestField, PendulumInput.PressRequest),
            new PendulumIntegerValue(PendulumInput.InteractionTargetField, 0x200005UL),
        ]);

        Assert.Equal((ulong)PendulumInput.PressRequest, PendulumCodec.Integer(fields[PendulumInput.InteractionRequestField], value));
        Assert.Equal(0x200005UL, PendulumCodec.Integer(fields[PendulumInput.InteractionTargetField], value));
        Assert.Throws<InvalidPacketException>(() => PendulumCodec.Integer(fields.OfType<PendulumQuaternionField>().FirstOrDefault() ?? PendulumRegistry.Descriptors[WeaponProtocol.InputDescriptor].Fields[0], new byte[256]));
    }

    [Theory]
    [MemberData(nameof(PendulumCodecVectors.InputHeaders), MemberType = typeof(PendulumCodecVectors))]
    public void Input_headers_match_the_reference(uint baseline, uint latest, string encoded)
    {
        PendulumInputHeader? header = PendulumInputHeader.Read(new BitReader(Convert.FromHexString(encoded)));
        Assert.Equal(new PendulumInputHeader(baseline, latest), header);
        Assert.Null(PendulumInputHeader.Read(new BitReader([0])));
    }

    [Fact]
    public void Blackboard_updates_match_the_reference()
    {
        foreach ((uint baseline, uint latest, bool reset, int flags, string body, long bodyBits, string encoded, long bits) in PendulumCodecVectors.Updates)
        {
            PendulumFieldFlags fields = (PendulumFieldFlags)flags;
            byte[]? frame = body.Length == 0 ? null : Convert.FromHexString(body);
            Assert.Equal((encoded, bits), Encode(writer => BlackboardUpdate.Write(writer, baseline, latest, reset, fields, frame, bodyBits)));
            Assert.Equal(new BlackboardUpdateHeader(baseline, latest, reset, fields), BlackboardUpdate.ReadHeader(new BitReader(Convert.FromHexString(encoded), bits)));
        }

        Assert.Throws<InvalidPacketException>(() => BlackboardUpdate.Write(new BitWriter(), 5, 5, false, PendulumFieldFlags.Owner, null, 0));
        Assert.Throws<InvalidPacketException>(() => BlackboardUpdate.Write(new BitWriter(), 5, 6, false, PendulumFieldFlags.None, null, 0));
    }

    [Fact]
    public void Observed_blackboard_open_uses_the_short_header()
    {
        Assert.Equal(("0000f009000004", 52L),
            Encode(writer => BlackboardUpdate.Write(writer, 0, 318, true, PendulumFieldFlags.Others, [], 0, preferShortHeader: true)));
    }

    // The receiver reads a body with the field set its header names, so every header form must name the set the
    // body was written with: a short baseline, the last one the short header holds, and wider ones.
    [Theory]
    [InlineData(0U, false)]
    [InlineData(318U, false)]
    [InlineData(0x7FFFU, false)]
    [InlineData(BlackboardUpdate.ShortBaselineRange - 1, false)]
    [InlineData(BlackboardUpdate.ShortBaselineRange, true)]
    [InlineData(200_000U, true)]
    public void Blackboard_update_headers_name_the_field_set_of_the_body(uint baseline, bool wide)
    {
        foreach (PendulumFieldFlags fields in new[] { PendulumFieldFlags.Owner, PendulumFieldFlags.Others })
        {
            BitWriter writer = new();
            BlackboardUpdate.Write(writer, baseline, baseline + 40, baseline == 0, fields, [], 0, preferShortHeader: true);
            BitReader reader = new(writer.ToArray(), writer.Length);
            Assert.Equal(wide, new BitReader(writer.ToArray(), writer.Length).ReadBit());
            Assert.Equal(new BlackboardUpdateHeader(baseline, baseline + 40, baseline == 0, fields), BlackboardUpdate.ReadHeader(reader));
            Assert.Equal(0, reader.Remaining);
        }
    }

    private static PendulumSlot[] PawnSlots(int tick, (double X, double Y, double Z)? position)
    {
        List<PendulumSlot> slots = [];
        foreach (PendulumVariable variable in PawnBlackboard.InitialState)
        {
            List<PendulumValue> values = [.. variable.Values];
            switch (variable.Slot)
            {
                case PawnBlackboard.GraphStateSlot:
                    values.Add(new PendulumIntegerValue(PawnBlackboard.TickField, (ulong)tick));
                    values.Add(new PendulumIntegerValue(PawnBlackboard.TimeField, (ulong)(tick * PawnBlackboard.TimePerTick)));
                    break;
                case PawnBlackboard.MovementStateSlot when position is { } location:
                    values.Add(new PendulumIntegerValue(PawnBlackboard.PositionXField, Quantize(location.X)));
                    values.Add(new PendulumIntegerValue(PawnBlackboard.PositionYField, Quantize(location.Y)));
                    values.Add(new PendulumIntegerValue(PawnBlackboard.PositionZField, Quantize(location.Z)));
                    break;
            }

            slots.Add(new PendulumSlot(variable.Slot, variable.Position, variable.Size, variable.DescriptorId, Codec.Value(variable.DescriptorId, values)));
        }

        return [.. slots];
    }

    // A slot mask as frames code it: per eight slots, a bit for none of them, or their eight bits.
    private static void SlotMask(BitWriter writer, ulong mask)
    {
        for (int offset = 0; offset < PendulumCodec.SlotCount; offset += 8)
        {
            ulong unit = (mask >> offset) & 0xFF;
            writer.WriteBit(unit == 0);
            if (unit != 0)
            {
                writer.WriteBits(unit, 8);
            }
        }
    }

    private static ulong Quantize(double world) => (ulong)Math.Round((world + PawnBlackboard.PositionRange) * ((1 << 24) - 1) / (2 * PawnBlackboard.PositionRange), MidpointRounding.ToEven);

    private static (string Encoded, long Bits) Encode(Action<BitWriter> write)
    {
        BitWriter writer = new();
        write(writer);
        return (Convert.ToHexStringLower(writer.ToArray()), writer.Length);
    }
}
