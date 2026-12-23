using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

public sealed class TickArcTests
{
    private static readonly ArcBlackboard s_tick = TickArc.Class.Blackboard;

    [Fact]
    public void Its_slots_hold_the_typed_variables()
    {
        Assert.Equal(Enumerable.Range(0, 8), s_tick.InitialState.Select(variable => variable.Slot));
        Assert.Equal(ArcDamageTable.DescriptorId, Descriptor(s_tick.DamageSlot));
        Assert.Equal(ArcTurretAim.DescriptorId, Descriptor(s_tick.TurretAimSlot));
        Assert.Equal(ArcDebrisList.DescriptorId, Descriptor(s_tick.DebrisSlot));
        Assert.Equal(ArcAiState.DescriptorId, Descriptor(s_tick.AiStateSlot));
        Assert.Equal(ArcExplosions.DescriptorId, Descriptor(TickArc.ExplosionsSlot));
        Assert.Equal(ArcSurfaceTransform.DescriptorId, Descriptor(s_tick.TransformSlot));

        // Each variable starts where the one before it ends.
        Assert.All(s_tick.InitialState.Zip(s_tick.InitialState.Skip(1)), pair => Assert.Equal(pair.First.Position + pair.First.Size, pair.Second.Position));
        return;

        static int Descriptor(int slot) => Assert.Single(s_tick.InitialState, variable => variable.Slot == slot).DescriptorId;
    }

    [Fact]
    public void Its_wreck_is_searched_at_its_only_part() =>
        Assert.Equal("C_TickBot_C_Part_Frame_0", Arcs.PartInteractionName(TickArc.Class, "Frame", TickArc.FramePartId));

    [Fact]
    public void Its_transform_reads_back_from_the_wire()
    {
        PendulumCodec codec = PendulumCodec.Others;
        PendulumVariable variable = s_tick.InitialState.Single(candidate => candidate.Slot == TickArc.TransformSlot);
        ArcSurfaceTransform sent = new(PendulumRotations.FromYaw(0.5, ArcSurfaceTransform.RotationField), new Vector3D(300, -40, 5), new Vector3D(0, 0.5, 0),
            new Vector3D(1000, -2000, 300), new Vector3D(0, 0, -1000));
        PendulumSlot slot = new(variable.Slot, variable.Position, variable.Size, variable.DescriptorId, codec.Value(variable.DescriptorId, sent.Values()));

        BitWriter writer = new();
        codec.WriteFrame(writer, [slot], new Dictionary<int, PendulumSlot>());
        Dictionary<int, PendulumSlot> read = codec.ReadFrame(new BitReader(writer.ToArray(), writer.Length), new Dictionary<int, PendulumSlot>());

        ArcSurfaceTransform got = ArcSurfaceTransform.Read(read[TickArc.TransformSlot].Value);
        Near(sent.Velocity, got.Velocity, 8);
        Near(sent.AngularVelocity, got.AngularVelocity, 0.05);
        Near(sent.Location, got.Location, 0.1);
        Near(sent.Pull, got.Pull, 8);
        return;

        static void Near(Vector3D expected, Vector3D actual, double by)
        {
            Assert.InRange(actual.X, expected.X - by, expected.X + by);
            Assert.InRange(actual.Y, expected.Y - by, expected.Y + by);
            Assert.InRange(actual.Z, expected.Z - by, expected.Z + by);
        }
    }
}
