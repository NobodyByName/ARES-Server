using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

/// <summary>What the Turret and the Sentinel are to clients: their blackboard and the states of their weapons.</summary>
public sealed class StandingArcTests
{
    [Fact]
    public void Their_blackboard_has_neither_a_transform_nor_a_combat_record()
    {
        Assert.All([Arcs.Turret, Arcs.Sentinel], arc => Assert.Same(ArcBlackboard.Standing, arc.Blackboard));
        ArcBlackboard blackboard = ArcBlackboard.Standing;
        Assert.Equal((-1, -1), (blackboard.TransformSlot, blackboard.CombatRecordSlot));
        int position = 0;
        foreach (PendulumVariable variable in blackboard.InitialState)
        {
            Assert.Equal(position, variable.Position);
            position += variable.Size;
        }

        Assert.Equal(
            [(blackboard.DamageSlot, ArcDamageTable.DescriptorId), (blackboard.TurretAimSlot, ArcTurretAim.DescriptorId), (blackboard.AiStateSlot, ArcAiState.DescriptorId)],
            blackboard.InitialState.Where(variable => variable.Slot == blackboard.DamageSlot || variable.Slot == blackboard.TurretAimSlot || variable.Slot == blackboard.AiStateSlot)
                .Select(variable => (variable.Slot, variable.DescriptorId)));
    }

    [Fact]
    public void A_turret_goes_from_one_burst_into_the_next_and_a_sentinel_does_not()
    {
        TurretStates turret = Arcs.Turret.TurretStates[TurretRifle.StateMachineClass];
        TurretStates sentinel = Arcs.Sentinel.TurretStates[SentinelRifle.StateMachineClass];
        Assert.Equal((true, false), (turret.Loops, sentinel.Loops));
        Assert.Equal([5, 16], turret.Shot.Levels);
        Assert.Equal([31, 19], sentinel.Shot.Levels);
    }

    [Fact]
    public void A_turret_dies_with_its_arm_a_broken_head_takes_the_arm_along_and_a_sentinel_dies_with_its_canister()
    {
        Assert.Equal([TurretArc.BodyPartId], Arcs.Turret.ChainedParts[TurretArc.ArmPartId]);
        Assert.Equal([TurretArc.BodyPartId, TurretArc.ArmPartId], Arcs.Turret.ChainedParts[TurretArc.HeadPartId]);
        Assert.Equal([SentinelArc.BodyPartId], Arcs.Sentinel.ChainedParts[SentinelArc.CanisterPartId]);
        Assert.NotNull(Arcs.Turret.WreckBody);
        Assert.Null(Arcs.Sentinel.WreckBody);
    }
}
