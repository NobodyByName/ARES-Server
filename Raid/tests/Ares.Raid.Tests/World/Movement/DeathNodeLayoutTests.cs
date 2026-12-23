using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>Which node a character that goes down in the middle of a move leaves, and how long others still see it.</summary>
public sealed class DeathNodeLayoutTests
{
    private const uint Start = 86508;
    private const uint LongestMove = 30;

    private static readonly VaultNode s_vault = new(CharacterGraphLayout.IdBias + 11, 180, default, 0, Over: true, StepUp: false, default);
    private static readonly HeavyLandingNode s_landing = new(CharacterGraphLayout.IdBias + 1, 0.5, Recovery: false);
    private static readonly DodgeRollState s_roll = new(DodgeRollKind.Sprint, new Vector3D(1, 0, 0));
    private static readonly DeathNode s_death = new(CharacterGraphLayout.IdBias + 2, 0, 128);

    [Theory]
    [InlineData(CharacterGraphTransitionKind.SlideToDeath, PawnSlideState.DescriptorId, null)]
    [InlineData(CharacterGraphTransitionKind.DodgeRollToDeath, PawnDodgeRollState.DescriptorId, PawnDodgeRollState.ClipDescriptorId)]
    [InlineData(CharacterGraphTransitionKind.HeavyLandingToDeath, PawnHeavyLandingState.DescriptorId, PawnHeavyLandingState.ClipDescriptorId)]
    [InlineData(CharacterGraphTransitionKind.VaultToDeath, PawnVaultState.DescriptorId, PawnVaultState.ClipDescriptorId)]
    [InlineData(CharacterGraphTransitionKind.VaultJumpToDeath, PawnVaultJumpState.DescriptorId, PawnVaultJumpState.ClipDescriptorId)]
    [InlineData(CharacterGraphTransitionKind.WallRunToDeath, PawnWallRunState.DescriptorId, null)]
    public void Others_see_the_move_a_character_goes_down_in_until_the_death_animation_took_over(CharacterGraphTransitionKind move, int node, int? clip)
    {
        for (uint ticks = 1; ticks < LongestMove; ticks++)
        {
            NodeLayout layout = Moving(move, ticks);
            uint tick = Start + ticks + 1;
            Assert.Equal(move, layout.LeftNode.IntoDeath);
            layout = layout.NextDowned(tick, Dies(layout));
            for (int blended = 0; blended < DeathMovementParameters.EntryTicks; blended++)
            {
                CharacterState state = ObservedNodes.With(layout);
                ObservedNodes.AllHaveValues([state]);
                Dictionary<int, PendulumSlot> frame = ObservedNodes.Seen(state);
                PendulumSlot transition = ObservedNodes.Only(frame, PawnTransitionState.DescriptorId);
                Assert.Equal(((ulong)ObservedNodes.Only(frame, node).Slot, (ulong)ObservedNodes.Only(frame, PawnDeathNodeState.DescriptorId).Slot),
                    (ObservedNodes.Field(transition, PawnTransitionState.FromSlotField), ObservedNodes.Field(transition, PawnTransitionState.ToSlotField)));
                Assert.Equal([TestGameData.Data.Movement.Graph.Transition(move)], ObservedNodes.Transitions(frame));
                Assert.Equal(clip is null ? 0 : 1, frame.Values.Count(slot => slot.DescriptorId == clip && clip is not null));
                Assert.DoesNotContain(frame.Values, slot => slot.DescriptorId == PawnGroundNodeState.DescriptorId);
                layout = layout.NextDowned(++tick, default);
            }

            // Then only the death node and its animation are left, and the downed node takes the place of the move.
            DeathSlots dying = layout.Death!.Value;
            Assert.Equal((null, dying.Node), (dying.Transition, layout.ActiveSlot));
            Assert.Equal([PawnDeathNodeState.DescriptorId, PawnDeathClipState.DescriptorId], Nodes(layout));
            NodeLayout lying = layout.NextDowned(tick, new DeathNodeStep(DeathNodeAction.Downed, CharacterGraphTransitionKind.DeathToDowned, Duration: DeathMovementParameters.DownedTicks));
            Assert.Equal(dying.Left, lying.Death!.Value.Downed);
        }
    }

    [Theory]
    [InlineData(CharacterGraphTransitionKind.SlideToDeath)]
    [InlineData(CharacterGraphTransitionKind.DodgeRollToDeath)]
    [InlineData(CharacterGraphTransitionKind.HeavyLandingToDeath)]
    [InlineData(CharacterGraphTransitionKind.VaultToDeath)]
    [InlineData(CharacterGraphTransitionKind.VaultJumpToDeath)]
    [InlineData(CharacterGraphTransitionKind.WallRunToDeath)]
    public void A_character_that_goes_down_after_a_move_leaves_the_ground_node(CharacterGraphTransitionKind move)
    {
        NodeLayout layout = Finished(move);
        Assert.Equal((layout.GroundSlot, CharacterGraphTransitionKind.GroundToDeath), layout.LeftNode);
        layout = layout.NextDowned(Start + LongestMove + 1, Dies(layout));
        ObservedNodes.AllHaveValues([ObservedNodes.With(layout)]);
        Assert.Equal([PawnGroundNodeState.DescriptorId, PawnDeathNodeState.DescriptorId, PawnDeathClipState.DescriptorId], Nodes(layout));
    }

    [Fact]
    public void A_fatal_landing_is_seen_until_the_downed_node_took_over()
    {
        NodeLayout layout = Moving(CharacterGraphTransitionKind.HeavyLandingToDeath, 20);
        int landing = layout.HeavyLanding!.Value.Node;
        uint tick = Start + 21;
        layout = layout.NextDowned(tick, new DeathNodeStep(DeathNodeAction.Downed, CharacterGraphTransitionKind.HeavyLandingToDowned, Duration: DeathMovementParameters.DownedTicks));
        Assert.Equal(landing, layout.Death!.Value.Transition!.Value.From);
        for (int blended = 0; blended < DeathMovementParameters.DownedTicks; blended++)
        {
            ObservedNodes.AllHaveValues([ObservedNodes.With(layout)]);
            Assert.Contains(PawnHeavyLandingState.DescriptorId, Nodes(layout));
            layout = layout.NextDowned(++tick, default);
        }

        Assert.Equal([PawnDownedNodeState.DescriptorId], Nodes(layout));
        Assert.Equal(layout.Death!.Value.Downed, layout.ActiveSlot);
    }

    [Fact]
    public void A_character_that_goes_down_right_after_it_stood_up_leaves_the_ground_node()
    {
        NodeLayout layout = NodeLayout.Initial.NextDowned(Start, Dies(NodeLayout.Initial));
        layout = layout.NextDowned(Start + 20, new DeathNodeStep(DeathNodeAction.Downed, CharacterGraphTransitionKind.DeathToDowned, Duration: 1));
        layout = layout.NextDowned(Start + 21, default);
        layout = layout.Next(Start + 22, null, 0,
            death: new DeathNodeStep(DeathNodeAction.Revived, CharacterGraphTransitionKind.DownedToGround, Duration: DeathMovementParameters.RevivedTicks));
        layout = layout.NextDowned(Start + 23, Dies(layout));
        Assert.Equal(CharacterGraphTransitionKind.GroundToDeath, layout.Death!.Value.Transition!.Value.Kind);
        ObservedNodes.AllHaveValues([ObservedNodes.With(layout)]);
        Assert.Equal([PawnGroundNodeState.DescriptorId, PawnDeathNodeState.DescriptorId, PawnDeathClipState.DescriptorId], Nodes(layout));
    }

    private static DeathNodeStep Dies(NodeLayout layout) => new(DeathNodeAction.Death, layout.LeftNode.IntoDeath, s_death, DeathMovementParameters.EntryTicks);

    // The kinds of the node variables others see, without the transitions between them.
    private static IEnumerable<int> Nodes(NodeLayout layout)
    {
        int[] kinds =
        [
            PawnGroundNodeState.DescriptorId, PawnSlideState.DescriptorId, PawnDodgeRollState.DescriptorId, PawnHeavyLandingState.DescriptorId, PawnVaultState.DescriptorId,
            PawnVaultJumpState.DescriptorId, PawnWallRunState.DescriptorId, PawnDeathNodeState.DescriptorId, PawnDeathClipState.DescriptorId, PawnDownedNodeState.DescriptorId,
        ];
        Dictionary<int, PendulumSlot> frame = ObservedNodes.Seen(ObservedNodes.With(layout));
        return kinds.Where(kind => frame.Values.Any(slot => slot.DescriptorId == kind));
    }

    // The layout of a character some ticks into a move, named after the transition from it into the death node.
    private static NodeLayout Moving(CharacterGraphTransitionKind move, uint ticks)
    {
        NodeLayout layout = NodeLayout.Initial;
        for (uint tick = 0; tick <= ticks; tick++)
        {
            uint frame = Start + tick;
            VaultNodeStep vault = tick == 0 ? VaultNodeStep.Start : VaultNodeStep.Vaulting;
            layout = move switch
            {
                CharacterGraphTransitionKind.SlideToDeath => layout.Next(frame, Slide((int)tick), 0),
                CharacterGraphTransitionKind.DodgeRollToDeath => layout.Next(frame, null, 0, tick == 0 ? RollNodeStep.Start : RollNodeStep.Rolling, s_roll),
                CharacterGraphTransitionKind.HeavyLandingToDeath => layout.Next(frame, null, 0, landing: new HeavyLandingNodeStep(HeavyLandingNodeAction.Landing, s_landing)),
                CharacterGraphTransitionKind.VaultToDeath => layout.Next(frame, null, 0, vault: vault, vaulted: s_vault),
                CharacterGraphTransitionKind.VaultJumpToDeath => layout.Next(frame, null, 0, vault: tick == 1 ? VaultNodeStep.JumpOff : vault, vaulted: s_vault),
                _ => layout.Next(frame, null, 0, wallRun: tick == 0 ? WallRunNodeStep.Start : WallRunNodeStep.Running),
            };
        }

        return layout;
    }

    // The layout on the last tick of a move, whose transition back to ground movement starts.
    private static NodeLayout Finished(CharacterGraphTransitionKind move)
    {
        NodeLayout layout = Moving(move, LongestMove - 1);
        const uint Frame = Start + LongestMove;
        return move switch
        {
            CharacterGraphTransitionKind.SlideToDeath => layout.Next(Frame, Slide((int)LongestMove), 1),
            CharacterGraphTransitionKind.DodgeRollToDeath => layout.Next(Frame, null, 0, RollNodeStep.Exit, s_roll),
            CharacterGraphTransitionKind.HeavyLandingToDeath => layout.Next(Frame, null, 0, landing: new HeavyLandingNodeStep(HeavyLandingNodeAction.Exit)),
            CharacterGraphTransitionKind.WallRunToDeath => layout.Next(Frame, null, 0, wallRun: WallRunNodeStep.Exit),
            _ => layout.Next(Frame, null, 0, vault: VaultNodeStep.Exit),
        };
    }

    private static SlideState Slide(int ticks) => new(new Vector3D(500, 0, 0), 0, ticks);
}
