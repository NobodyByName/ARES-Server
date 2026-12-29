using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

public sealed class SkulkerArcTests
{
    private static readonly ArcBlackboard s_skulker = SkulkerArc.Class.Blackboard;

    [Fact]
    public void Its_slots_hold_the_typed_variables()
    {
        Assert.Equal(Enumerable.Range(0, 11), s_skulker.InitialState.Select(variable => variable.Slot));
        Assert.Equal(ArcDamageTable.DescriptorId, Descriptor(s_skulker.DamageSlot));
        Assert.Equal(ArcTurretAim.DescriptorId, Descriptor(s_skulker.TurretAimSlot));
        Assert.Equal(ArcDebrisList.DescriptorId, Descriptor(s_skulker.DebrisSlot));
        Assert.Equal(ArcAiState.DescriptorId, Descriptor(s_skulker.AiStateSlot));
        Assert.Equal(ArcAnimations.DescriptorId, Descriptor(SkulkerArc.AnimationsSlot));
        Assert.Equal(ShredderArc.TransformDescriptorId, Descriptor(s_skulker.TransformSlot));
        Assert.Equal(ArcLegAngles.DescriptorId, Descriptor(SkulkerArc.Class.LegAnglesSlot!.Value));

        // Each variable starts where the one before it ends.
        Assert.All(s_skulker.InitialState.Zip(s_skulker.InitialState.Skip(1)), pair => Assert.Equal(pair.First.Position + pair.First.Size, pair.Second.Position));
        return;

        static int Descriptor(int slot) => Assert.Single(s_skulker.InitialState, variable => variable.Slot == slot).DescriptorId;
    }

    [Fact]
    public void Its_legs_turn_by_a_signed_byte_each_and_no_farther_than_they_can()
    {
        Assert.Empty(ArcLegAngles.AtRest.Values());
        byte[] value = PendulumCodec.Default.Value(ArcLegAngles.DescriptorId, new ArcLegAngles(17.5, 0, -90, 35).Values());
        Assert.Equal([0xC0, 0x80, 0x01, 0xFF], value);

        ArcLegAngles read = ArcLegAngles.FromValue(value);
        Assert.Equal(17.5, read.LeftPitch, 0.2);
        Assert.Equal(new ArcLegAngles(read.LeftPitch, 0, -ArcLegAngles.Most, ArcLegAngles.Most), read);
    }

    [Fact]
    public void Its_pieces_fit_the_debris_list_and_its_gun_goes_with_the_arm()
    {
        // The wreck itself takes one place.
        Assert.InRange(SkulkerArc.Class.Pieces.Count, 1, ArcDebrisList.Capacity - 1);
        Assert.Equal(SkulkerArc.ArmPartId, Assert.Single(SkulkerArc.Class.Pieces, piece => piece.Body is not null).PartId);
        Assert.DoesNotContain(SkulkerArc.Class.Pieces, piece => piece.PartId is SkulkerArc.FramePartId or SkulkerArc.GunPartId);
    }

    [Fact]
    public void Each_range_of_its_gun_has_states_of_its_own()
    {
        TurretStates[] ranges = [.. SkulkerGun.States.Nearer, SkulkerGun.States];
        Assert.Equal(3, ranges.Length);
        CapabilityStatePath[] states = [.. ranges.SelectMany(range => new[] { range.Windup, range.Ready, range.Shot, range.Wait, range.PatternEnd, range.Cooldown, range.Idle })];
        Assert.Equal(21, states.Distinct().Count());
        Assert.All(ranges, range => Assert.Equal(range.Cooldown, range.Interrupted));
    }
}
