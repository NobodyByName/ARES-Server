using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

public sealed class ArcTransformTests
{
    [Fact]
    public void Thruster_force_shares_pack_as_two_bit_levels_from_the_first_thruster_up()
    {
        // Half of the strongest force is level 2 on each thruster: the idle value.
        Assert.Equal(170UL, ArcTransform.ThrusterForces([0.5, 0.5, 0.5, 0.5]));
        Assert.Equal(170UL, ArcTransform.IdleThrusterForces(4));
        Assert.Equal(2730UL, ArcTransform.IdleThrusterForces(6));
        Assert.Equal(0xAAAAUL, ArcTransform.IdleThrusterForces(10));
        // 1 -> 3, 0.2 -> 1, 0 -> 0, 0.66 -> 2.
        Assert.Equal(3UL | (1UL << 2) | (2UL << 6), ArcTransform.ThrusterForces([1, 0.2, 0, 0.66]));
        // Out of range or not a number is clamped (NaN counts as 0); shares past the field's width are left out.
        Assert.Equal(3UL, ArcTransform.ThrusterForces([7, -1, double.NaN]));
        Assert.Equal(0xFFFFUL, ArcTransform.ThrusterForces([.. Enumerable.Repeat(1.0, 10)]));
    }

    [Fact]
    public void The_thruster_forces_and_alertness_fields_fit_their_descriptors()
    {
        PendulumScalarField forces = (PendulumScalarField)PendulumRegistry.Descriptors[ArcTransform.DescriptorId].Fields[ArcTransform.ThrusterForcesField];
        Assert.Equal(1U << ArcTransform.ThrusterForcesBits, forces.Maximum);
        PendulumScalarField alertness = (PendulumScalarField)PendulumRegistry.Descriptors[ArcAiState.DescriptorId].Fields[ArcAiState.AlertnessField];
        Assert.Equal((uint)ArcAiState.Highest + 1, alertness.Maximum);
        Assert.Equal(ArcAiState.DescriptorId, Arcs.Wasp.Blackboard.InitialState[Arcs.Wasp.Blackboard.AiStateSlot].DescriptorId);
        Assert.Equal(ArcCombatRecord.DescriptorId, Arcs.Wasp.Blackboard.InitialState[Arcs.Wasp.Blackboard.CombatRecordSlot].DescriptorId);
    }
}
