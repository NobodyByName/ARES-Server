using Ares.Structs.Game.Enemies;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Game;

public sealed class ShredderArcTests
{
    private static readonly ArcBlackboard s_shredder = ShredderArc.Class.Blackboard;

    [Fact]
    public void Its_slots_hold_the_typed_variables()
    {
        Assert.Equal(Enumerable.Range(0, 8), s_shredder.InitialState.Select(variable => variable.Slot));
        Assert.Equal(ArcDamageTable.DescriptorId, Descriptor(s_shredder.DamageSlot));
        Assert.Equal(ArcTurretAim.DescriptorId, Descriptor(s_shredder.TurretAimSlot));
        Assert.Equal(ArcDebrisList.DescriptorId, Descriptor(s_shredder.DebrisSlot));
        Assert.Equal(ArcAiState.DescriptorId, Descriptor(s_shredder.AiStateSlot));
        Assert.Equal(ArcAnimations.DescriptorId, Descriptor(ShredderArc.AnimationsSlot));
        Assert.Equal(ShredderArc.TransformDescriptorId, Descriptor(s_shredder.TransformSlot));

        // Each variable starts where the one before it ends.
        Assert.All(s_shredder.InitialState.Zip(s_shredder.InitialState.Skip(1)), pair => Assert.Equal(pair.First.Position + pair.First.Size, pair.Second.Position));
        return;

        static int Descriptor(int slot) => Assert.Single(s_shredder.InitialState, variable => variable.Slot == slot).DescriptorId;
    }

    [Fact]
    public void Only_its_hatches_come_off_with_its_wreck()
    {
        Assert.Equal([5, 7, 9], ShredderArc.Class.Pieces.Where(piece => piece.WithWreck).Select(piece => piece.PartId));
        Assert.Equal([2, 3, 4], ShredderArc.Class.Pieces.Where(piece => !piece.WithWreck).Select(piece => piece.PartId));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(3, 9)]
    public void A_wave_names_its_capability(byte capability, int bits)
    {
        ActorFieldPayload call = CapabilityService.CustomActivation(capability);
        Assert.Equal((CapabilityService.CustomActivationField, bits), (call.Index, call.PayloadBits));
        Assert.Equal(capability, CapabilityService.ReadCustomActivation(call));
    }
}
