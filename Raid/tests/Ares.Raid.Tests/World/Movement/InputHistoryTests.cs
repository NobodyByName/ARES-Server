using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World.Movement;

public sealed class InputHistoryTests
{
    [Theory]
    [InlineData(0U, -800000.0)]
    [InlineData(2097151U, 800000.0)]
    [InlineData(1725612U, 516538.10336022545)]
    [InlineData(1739939U, 527468.742117282)]
    public void Reported_positions_use_both_endpoints_of_the_quantization_range(uint quantized, double expected)
    {
        Vector3D position = ReadPosition(quantized);
        Assert.Equal(expected, position.X, 8);
        Assert.Equal(expected, position.Y, 8);
        Assert.Equal(expected, position.Z, 8);
    }

    [Theory]
    [InlineData(0U)]
    [InlineData(1U)]
    [InlineData(1048574U)]
    [InlineData(1048576U)]
    [InlineData(1725612U)]
    [InlineData(1739939U)]
    [InlineData(2097150U)]
    [InlineData(2097151U)]
    public void Repeated_stationary_frames_preserve_the_clients_report_on_every_axis(uint quantized)
    {
        uint current = quantized;
        for (uint frame = 30; frame < 50; frame++)
        {
            PendulumSlot movement = PawnBlackboardFrames.State(TestGameData.Data, frame, new PawnMotion(ReadPosition(current)), 0)[PawnBlackboard.MovementStateSlot];
            IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[movement.DescriptorId!.Value].Fields;
            foreach (int field in (int[])[PawnBlackboard.PositionXField, PawnBlackboard.PositionYField, PawnBlackboard.PositionZField])
            {
                ulong coordinate = PendulumCodec.Integer(fields[field], movement.Value);
                double world = (coordinate / 10.485759375) - 800000.0;
                current = (uint)Math.Round((world + 800000.0) * 1.310719375);
                Assert.Equal(quantized, current);
            }
        }
    }

    [Fact]
    public void Stock_client_input_names_descriptors_by_their_index_in_the_input_list()
    {
        // A stock client's first two input payloads after spawning, both coded against the defaults (frames 1 and 1-2).
        // The frames were re-encoded field by field for the current input layout.
        InputHistory history = new();
        Assert.Equal(1U, history.Read(Convert.FromHexString(
            "010000001cfaffff03411008c1201481111c0112f4ffafb13164dfbf63530804783620c081858110508081ffff5f13cecc4bc3cee3e55effeb3f26")).Latest);
        Assert.Equal(2U, history.Read(Convert.FromHexString(
            "010000002cfaffff03411008c1201481111c0112f4ffafb13164dfbf63530804783620c081858110508081ffff5f13cecc4bc3cee3e55effeb3f2664fc6f0ae14b330fc111764c2d17452d22b4b80866249038ae550f6b88ff37cc1b8700bc31f37f48a3ece500")).Latest);
        Assert.NotNull(history.Movement(2));
        Assert.NotNull(history.Claims(2));
        Assert.NotNull(history.Yaw(2));
    }

    [Fact]
    public void A_position_a_delta_leads_out_of_the_world_stays_at_its_edge_and_can_be_shown()
    {
        InputHistory history = ReadTwoFrames(PendulumInput.PositionSlot, Position(2097151), Position(2097161));
        Vector3D edge = Assert.IsType<Vector3D>(history.Position(2));
        Assert.Equal(new Vector3D(800000, 800000, 800000), edge);

        // Also where the simulation carries a character past the edge.
        foreach (double beyond in (double[])[edge.X, 800050, -800050])
        {
            PendulumSlot shown = PawnBlackboardFrames.State(TestGameData.Data, 30, new PawnMotion(new Vector3D(beyond, 0, 0)), 0)[PawnBlackboard.MovementStateSlot];
            Assert.Equal(beyond > 0 ? (1UL << 24) - 1 : 0, PendulumCodec.Integer(PendulumRegistry.Descriptors[shown.DescriptorId!.Value].Fields[PawnBlackboard.PositionXField], shown.Value));
        }

        return;

        static byte[] Position(uint quantized) => PendulumCodec.Default.Value(PendulumInput.SlotDescriptors[PendulumInput.PositionSlot],
        [
            new PendulumIntegerValue(PendulumInput.PositionXField, quantized),
            new PendulumIntegerValue(PendulumInput.PositionYField, quantized),
            new PendulumIntegerValue(PendulumInput.PositionZField, quantized),
        ]);
    }

    [Fact]
    public void An_action_rotation_a_delta_leads_past_its_bound_is_not_passed_on()
    {
        InputHistory history = ReadTwoFrames(PendulumInput.ControlRotationSlot, Rotation(63), Rotation(66));
        Assert.Equal(63U, history.ActionRotation(1)?.Component2);
        Assert.Null(history.ActionRotation(2));
        Assert.NotNull(history.Yaw(2));
        return;

        static byte[] Rotation(uint largest) => PendulumCodec.Default.Value(PendulumInput.SlotDescriptors[PendulumInput.ControlRotationSlot],
            [new PendulumQuaternionValue(PendulumInput.ActionRotationField, new PendulumQuaternion(0, 0, largest, 0, 15, 0, 1, 2))]);
    }

    [Fact]
    public void A_rotation_that_names_a_component_twice_is_none()
    {
        int descriptor = PendulumInput.SlotDescriptors[PendulumInput.ControlRotationSlot];
        byte[] valid = PendulumCodec.Default.DefaultValue(descriptor);
        byte[] repeated = [.. valid];
        foreach (int index in (int[])[PendulumInput.ControlRotationField, PendulumInput.ActionRotationField])
        {
            // All three sent components are the last one, so the first is the one left out.
            int order = PendulumRegistry.Descriptors[descriptor].Fields[index].Offset + 17;
            ((byte[])[3, 3, 3, 0]).CopyTo(repeated, order);
        }

        InputHistory history = ReadTwoFrames(PendulumInput.ControlRotationSlot, valid, repeated);
        Assert.NotNull(history.Yaw(1));
        Assert.Null(history.Yaw(2));
        Assert.Null(history.Pitch(2));
        Assert.Null(history.ActionRotation(2));
    }

    [Fact]
    public void An_aim_a_delta_leads_past_its_fields_stays_at_their_ends()
    {
        byte[] facing = PendulumCodec.Default.DefaultValue(PendulumInput.SlotDescriptors[PendulumInput.ControlRotationSlot]);
        InputHistory history = ReadTwoFrames((PendulumInput.PositionSlot, Aim(0), Aim(5)), (PendulumInput.ControlRotationSlot, facing, facing));

        Assert.Equal(new Vector3D(PendulumInput.CameraPositionRange, PendulumInput.CameraPositionRange, PendulumInput.CameraPositionRange), history.CameraOffset(2));
        Assert.Equal(Assert.IsType<WeaponAim>(history.Aim(1)), history.Aim(2));
        return;

        // The barrel, the camera and the distance to the target, so many steps past the last value of each field.
        static byte[] Aim(uint past)
        {
            int descriptor = PendulumInput.SlotDescriptors[PendulumInput.PositionSlot];
            int[] fields = [.. Enumerable.Range(AimProtocol.BarrelXField, 3), .. Enumerable.Range(PendulumInput.CameraPositionXField, 3), AimProtocol.TargetDistanceField];
            return PendulumCodec.Default.Value(descriptor,
            [
                new PendulumIntegerValue(PendulumInput.PositionXField, 1739939),
                .. fields.Select(field => new PendulumIntegerValue(field, ((PendulumScalarField)PendulumRegistry.Descriptors[descriptor].Fields[field]).Maximum - 1 + past)),
            ]);
        }
    }

    private static InputHistory ReadTwoFrames(int slot, byte[] first, byte[] second) => ReadTwoFrames((slot, first, second));

    // The history of a client whose frames 1 and 2 carry slots with the given values, the second coded against the first.
    private static InputHistory ReadTwoFrames(params (int Slot, byte[] First, byte[] Second)[] slots)
    {
        BitWriter writer = new();
        writer.WriteBit(true);
        writer.WriteBounded(0, PendulumFrames.BaselineRange);
        PendulumFrames.WriteRelative(writer, 2, 0);
        Dictionary<int, PendulumSlot> previous = [];
        foreach (bool later in (bool[])[false, true])
        {
            PendulumSlot[] sent = [.. slots.Select((entry, index) => new PendulumSlot(entry.Slot, index, 1, PendulumInput.SlotDescriptors[entry.Slot], later ? entry.Second : entry.First))];
            PendulumCodec.Input.WriteFrame(writer, sent, previous);
            previous = sent.ToDictionary(slot => slot.Slot);
        }

        InputHistory history = new();
        history.Read(writer.ToArray());
        return history;
    }

    private static Vector3D ReadPosition(uint quantized)
    {
        int descriptor = PendulumInput.SlotDescriptors[PendulumInput.PositionSlot];
        byte[] value = PendulumCodec.Default.Value(descriptor,
        [
            new PendulumIntegerValue(PendulumInput.PositionXField, quantized),
            new PendulumIntegerValue(PendulumInput.PositionYField, quantized),
            new PendulumIntegerValue(PendulumInput.PositionZField, quantized),
        ]);
        BitWriter writer = new();
        writer.WriteBit(true);
        writer.WriteBounded(0, PendulumFrames.BaselineRange);
        PendulumFrames.WriteRelative(writer, 1, 0);
        PendulumCodec.Input.WriteFrame(writer,
            [new PendulumSlot(PendulumInput.PositionSlot, 0, 1, descriptor, value)], new Dictionary<int, PendulumSlot>());

        InputHistory history = new();
        history.Read(writer.ToArray());
        return Assert.IsType<Vector3D>(history.Position(1));
    }
}
