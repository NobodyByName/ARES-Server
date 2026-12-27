using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

/// <summary>What the Turret and the Sentinel are to clients: their blackboard and the states of their weapons.</summary>
public sealed class StandingArcTests
{
    [Fact]
    public void Their_blackboard_has_neither_a_transform_nor_a_combat_record()
    {
        Assert.All([Arcs.Turret, Arcs.Sentinel, Arcs.Hydra, Arcs.FrigateCannon], arc => Assert.Same(ArcBlackboard.Standing, arc.Blackboard));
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

        TurretStates hydra = Arcs.Hydra.TurretStates[HydraGatling.StateMachineClass];
        TurretStates frigateCannon = Arcs.FrigateCannon.TurretStates[FrigateCannonBarrage.StateMachineClass];
        Assert.Equal([8], hydra.Shot.Levels);
        Assert.Equal([12], frigateCannon.Shot.Levels);
    }

    [Fact]
    public void A_turret_dies_with_its_arm_a_broken_head_takes_the_arm_along_and_a_sentinel_dies_with_its_canister()
    {
        Assert.Equal([TurretArc.BodyPartId], Arcs.Turret.ChainedParts[TurretArc.ArmPartId]);
        Assert.Equal([TurretArc.BodyPartId, TurretArc.ArmPartId], Arcs.Turret.ChainedParts[TurretArc.HeadPartId]);
        Assert.Equal([SentinelArc.BodyPartId], Arcs.Sentinel.ChainedParts[SentinelArc.CanisterPartId]);
        Assert.NotNull(Arcs.Turret.WreckBody);
    }

    [Fact]
    public void A_dead_sentinel_s_body_falls_and_stands_on_the_ground_as_it_stood()
    {
        ArcPieceBody body = Assert.IsType<ArcPieceBody>(Arcs.Sentinel.WreckBody);
        Assert.Equal(body.Center.Z, body.Radius);
    }

    [Fact]
    public void A_part_is_held_until_the_last_part_on_it_goes()
    {
        Random random = new(1);
        ArcPieceHold hold = new(2, 0.5, 0.2, 3.3);
        double?[] held = [.. Enumerable.Range(0, 1000).Select(_ => hold.Draw(random))];

        // Both go at once one time in four.
        Assert.InRange(held.Count(static seconds => seconds is null), 200, 300);
        Assert.All(held.OfType<double>(), static seconds => Assert.InRange(seconds, 0.2, 3.3));
        Assert.Equal(0, new ArcPieceHold(1, 1, 0, 0).Draw(random));
    }
}
