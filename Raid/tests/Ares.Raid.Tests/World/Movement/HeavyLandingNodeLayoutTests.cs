using System.Numerics;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World.Movement;

public sealed class HeavyLandingNodeLayoutTests
{
    private const uint Start = 86508;

    private static readonly HeavyLandingNode s_landing = new(CharacterGraphLayout.IdBias + 1, 0.5, Recovery: false);

    private static readonly CollisionWorld s_floor = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(4000, 4000, 10)));

    [Fact]
    public void A_landing_blends_in_for_three_ticks_and_out_through_a_new_ground_node_for_a_second()
    {
        // Ground node 8; the first tick adds the transition into the landing, its node and its clip node in 12, 13, 14.
        NodeLayout layout = NodeLayout.Initial.Next(Start, null, 0, landing: Landing());
        HeavyLandingSlots started = Assert.NotNull(layout.HeavyLanding);
        Assert.Equal((12, 8, 13, 14, Start, 8, 12), (started.Entry, started.EntryFrom, started.Node, started.Clip, started.Start, layout.GroundSlot, layout.ActiveSlot));

        // The transition into it lasts three ticks; then it ends with the ground node it left.
        layout = layout.Next(Start + 1, null, 0, landing: Landing()).Next(Start + 2, null, 0, landing: Landing());
        Assert.Equal((12, 8), (layout.HeavyLanding!.Value.Entry, layout.GroundSlot));
        layout = layout.Next(Start + 3, null, 0, landing: Landing());
        Assert.Equal((-1, -1, 13), (layout.HeavyLanding!.Value.Entry, layout.GroundSlot, layout.ActiveSlot));
        Assert.True(layout.HeavyLandingRunning);

        for (uint tick = Start + 4; tick < Start + 30; tick++)
        {
            layout = layout.Next(tick, null, 0, landing: Landing());
        }

        // The tick after the last step: the transition out of it takes 8 and the new ground node 12.
        NodeLayout exit = layout.Next(Start + 30, null, 0, landing: new HeavyLandingNodeStep(HeavyLandingNodeAction.Exit));
        HeavyLandingSlots leaving = exit.HeavyLanding!.Value;
        Assert.Equal((8, 12, Start + 30, false, 12, 8), (leaving.Exit, leaving.ExitTo, leaving.ExitStart, leaving.QuickExit, exit.GroundSlot, exit.ActiveSlot));
        Assert.True(exit.GroundAdded);
        Assert.False(exit.HeavyLandingRunning);

        layout = exit;
        for (uint tick = Start + 31; tick < Start + 30 + PawnHeavyLandingState.FinishedExitTicks; tick++)
        {
            layout = layout.Next(tick, null, 0);
            Assert.Equal(8, layout.HeavyLanding!.Value.Exit);
        }

        layout = layout.Next(Start + 30 + PawnHeavyLandingState.FinishedExitTicks, null, 0);
        Assert.Equal((null, 12, 12), (layout.HeavyLanding, layout.GroundSlot, layout.ActiveSlot));
    }

    [Fact]
    public void A_recovery_roll_leaves_through_the_quick_exit_which_lasts_three_ticks()
    {
        NodeLayout layout = NodeLayout.Initial.Next(Start, null, 0, landing: Landing());
        for (uint tick = Start + 1; tick < Start + 27; tick++)
        {
            layout = layout.Next(tick, null, 0, landing: Landing());
        }

        layout = layout.Next(Start + 27, null, 0, landing: new HeavyLandingNodeStep(HeavyLandingNodeAction.Exit, QuickExit: true));
        Assert.Equal(TestGameData.Data.Movement.Graph.Transition(CharacterGraphTransitionKind.HeavyLandingQuickExit), Integer(Frame(layout, Start + 27)[8], PawnTransitionState.DescriptorId, PawnTransitionState.UnknownField0));
        layout = layout.Next(Start + 28, null, 0).Next(Start + 29, null, 0);
        Assert.NotNull(layout.HeavyLanding);
        Assert.Null(layout.Next(Start + 30, null, 0).HeavyLanding);
    }

    [Fact]
    public void A_landing_while_a_roll_blends_out_takes_that_transitions_place_as_its_target()
    {
        // The roll's exit transition blends into a ground node; the landing's entry takes that place, then its node.
        NodeLayout rolled = NodeLayout.Initial.Next(Start, null, 0, RollNodeStep.Start, new DodgeRollState(DodgeRollKind.Standard, new Vector3D(1, 0, 0)));
        NodeLayout layout = rolled.Next(Start + 1, null, 0, RollNodeStep.Exit);
        Assert.Equal(NodeTransition.DodgeRollExit, layout.Transition);
        int rollExit = layout.TransitionSlot;
        int ground = layout.GroundSlot;

        layout = layout.Next(Start + 2, null, 0, landing: Landing());
        HeavyLandingSlots landing = layout.HeavyLanding!.Value;
        Assert.Equal((ground, landing.Entry, rollExit), (landing.EntryFrom, layout.TransitionSlots.To, layout.ActiveSlot));

        layout = layout.Next(Start + 3, null, 0, landing: Landing()).Next(Start + 4, null, 0, landing: Landing()).Next(Start + 5, null, 0, landing: Landing());
        Assert.Equal((landing.Node, -1, rollExit), (layout.TransitionSlots.To, layout.GroundSlot, layout.ActiveSlot));
    }

    [Fact]
    public void A_landing_node_ended_without_its_exit_hands_back_through_a_transition_on_the_next_tick()
    {
        NodeLayout layout = NodeLayout.Initial;
        for (uint tick = Start; tick < Start + 10; tick++)
        {
            layout = layout.Next(tick, null, 0, landing: Landing());
        }

        NodeLayout ground = layout.Next(Start + 10, null, 0);
        Assert.Equal((8, 12, false), (ground.HeavyLanding!.Value.Exit, ground.GroundSlot, ground.HeavyLandingRunning));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(20)]
    [InlineData(60)]
    public void A_vault_while_a_landing_blends_out_takes_the_ground_nodes_place(uint length)
    {
        VaultNode vaulted = new(CharacterGraphLayout.IdBias + 11, 180, default, 0, Over: true, StepUp: false, default);
        AssertBlendsWhole(Left(), (layout, tick) => layout.Next(tick, null, 0,
            vault: tick == 0 ? VaultNodeStep.Start : tick < length ? VaultNodeStep.Vaulting : tick == length ? VaultNodeStep.Exit : VaultNodeStep.None, vaulted: vaulted));
    }

    [Fact]
    public void A_roll_while_a_landing_blends_out_takes_the_ground_nodes_place()
    {
        DodgeRollState rolled = new(DodgeRollKind.Standard, new Vector3D(1, 0, 0));
        AssertBlendsWhole(Left(), (layout, tick) => layout.Next(tick, null, 0,
            tick == 0 ? RollNodeStep.Start : tick < 15 ? RollNodeStep.Rolling : tick == 15 ? RollNodeStep.Exit : RollNodeStep.None, rolled));
    }

    [Fact]
    public void A_slide_while_a_landing_blends_out_takes_the_ground_nodes_place() =>
        AssertBlendsWhole(Left(), (layout, tick) => layout.Next(tick, tick <= 15 ? new SlideState(new Vector3D(500, 0, 0), 0, (int)tick) : null, tick == 15 ? 1 : 0));

    [Theory]
    [InlineData(5)]
    [InlineData(20)]
    [InlineData(40)]
    public void Other_players_see_nodes_with_values_in_a_wall_run_while_a_landing_blends_out(uint length) =>
        ObservedNodes.AllHaveValues(Moving((layout, tick) => layout.Next(tick, null, 0,
            wallRun: tick == 0 ? WallRunNodeStep.Start : tick < length ? WallRunNodeStep.Running : tick == length ? WallRunNodeStep.Exit : WallRunNodeStep.None)));

    [Theory]
    [InlineData(2)]
    [InlineData(8)]
    public void Other_players_see_nodes_with_values_in_a_jump_off_a_vault_while_a_landing_blends_out(uint jump)
    {
        VaultNode vaulted = new(CharacterGraphLayout.IdBias + 11, 180, default, 0, Over: true, StepUp: false, default);
        ObservedNodes.AllHaveValues(Moving((layout, tick) => layout.Next(tick, null, 0,
            vault: tick == 0 ? VaultNodeStep.Start : tick == jump ? VaultNodeStep.JumpOff : tick < jump + 14 ? VaultNodeStep.Vaulting
                : tick == jump + 14 ? VaultNodeStep.Exit : VaultNodeStep.None, vaulted: vaulted)));
    }

    [Fact]
    public void The_landing_variables_hold_its_clip_heading_and_start_and_reach_other_players_whole()
    {
        NodeLayout layout = NodeLayout.Initial.Next(Start, null, 0, landing: Landing());
        IReadOnlyDictionary<int, PendulumSlot> slots = Frame(layout, Start);
        BitWriter writer = new();
        PawnBlackboardFrames.Write(writer, slots, new Dictionary<int, PendulumSlot>(), PendulumCodec.Others);
        Dictionary<int, PendulumSlot> seen = PendulumCodec.Others.ReadFrame(new BitReader(writer.ToArray(), writer.Length), new Dictionary<int, PendulumSlot>());
        foreach (int slot in new[] { 12, 13, 14 })
        {
            Assert.Equal(slots[slot].DescriptorId, seen[slot].DescriptorId);
            Assert.Equal(slots[slot].Value, seen[slot].Value);
        }

        const ulong StartTime = PawnSlideState.TimeBias + ((ulong)Start * PawnBlackboard.TimePerTick);
        Assert.Equal((TestGameData.Data.Movement.Graph.Transition(CharacterGraphTransitionKind.HeavyLandingEntry), StartTime, 8UL, 13UL),
            (Integer(seen[12], PawnTransitionState.DescriptorId, PawnTransitionState.UnknownField0), Integer(seen[12], PawnTransitionState.DescriptorId, PawnTransitionState.StartTimeField),
                Integer(seen[12], PawnTransitionState.DescriptorId, PawnTransitionState.FromSlotField), Integer(seen[12], PawnTransitionState.DescriptorId, PawnTransitionState.ToSlotField)));

        // Node and clip node as the official server sends them: no crash pad, the landing tag already written.
        IReadOnlyList<PendulumField> node = PendulumRegistry.Descriptors[PawnHeavyLandingState.DescriptorId].Fields;
        Assert.Equal((67108863UL, PawnHeavyLandingState.UnknownField3Value, StartTime, 0UL, 14UL),
            (PendulumCodec.Integer(node[0], seen[13].Value), Integer(seen[13], PawnHeavyLandingState.DescriptorId, PawnHeavyLandingState.UnknownField3),
                Integer(seen[13], PawnHeavyLandingState.DescriptorId, PawnHeavyLandingState.StartTimeField), Integer(seen[13], PawnHeavyLandingState.DescriptorId, PawnHeavyLandingState.FlagsField),
                Integer(seen[13], PawnHeavyLandingState.DescriptorId, PawnHeavyLandingState.ClipSlotField)));
        IReadOnlyList<PendulumField> clip = PendulumRegistry.Descriptors[PawnHeavyLandingState.ClipDescriptorId].Fields;
        Assert.Equal((s_landing.ClipId, 2046UL, 1UL),
            (Integer(seen[14], PawnHeavyLandingState.ClipDescriptorId, PawnHeavyLandingState.ClipIdField), PendulumCodec.Integer(clip[2], seen[14].Value),
                Integer(seen[14], PawnHeavyLandingState.ClipDescriptorId, PawnHeavyLandingState.ClipSpeedScalingField)));
        PendulumQuaternionField orientation = (PendulumQuaternionField)clip[PawnHeavyLandingState.ClipOrientationField];
        Assert.InRange(PendulumRotations.Yaw(PendulumCodec.Quaternion(orientation, seen[14].Value), orientation), 0.49, 0.51);

        // A recovery roll sets its flag and plays at its own speed.
        IReadOnlyDictionary<int, PendulumSlot> recovery = Frame(NodeLayout.Initial.Next(Start, null, 0, landing: Landing(s_landing with { Recovery = true })), Start);
        Assert.Equal((PawnHeavyLandingState.RecoveryRollFlag, 0UL), (Integer(recovery[13], PawnHeavyLandingState.DescriptorId, PawnHeavyLandingState.FlagsField),
            Integer(recovery[14], PawnHeavyLandingState.ClipDescriptorId, PawnHeavyLandingState.ClipSpeedScalingField)));

        // A frame reads back as the same layout.
        NodeLayout read = NodeLayout.From(seen, Start, TestGameData.Data.Movement.Graph);
        HeavyLandingSlots back = Assert.NotNull(read.HeavyLanding);
        Assert.Equal((12, 8, 13, 14, Start, s_landing.ClipId, false, 12, 8), (back.Entry, back.EntryFrom, back.Node, back.Clip, back.Start, back.Landing.ClipId, back.Landing.Recovery,
            read.ActiveSlot, read.GroundSlot));
        Assert.Equal(-1, read.TransitionSlot);
    }

    [Theory]
    // Clip ids the official server and the client sent, with the landing each one played (level, impact direction).
    [InlineData(false, 0, InputDirection.Forward, 1)]
    [InlineData(false, 0, InputDirection.Left, 2)]
    [InlineData(false, 0, InputDirection.Right, 3)]
    [InlineData(false, 1, InputDirection.Forward, 6)]
    [InlineData(false, 1, InputDirection.Left, 7)]
    [InlineData(true, 0, InputDirection.None, 12)]
    public void Landing_clip_ids_number_the_levels_animations_backward_forward_left_right_no_direction_then_the_recovery_roll(bool recovery, int level,
        InputDirection direction, int offset)
    {
        HeavyLandingLevel row = (recovery ? TestGameData.Data.Movement.RecoveryLandingLevels : TestGameData.Data.Movement.HeavyLandingLevels)[level];
        HeavyLandingClip clip = direction switch
        {
            InputDirection.Forward => row.Forward!,
            InputDirection.Left => row.Left!,
            InputDirection.Right => row.Right!,
            _ => row.NoDirection,
        };
        Assert.Equal(TestGameData.Data.Movement.Graph.FirstClip(CharacterGraphClips.HeavyLanding) + (ulong)offset,
            TestGameData.Data.Movement.HeavyLandingClipId(clip));
    }

    [Fact]
    public void A_simulated_heavy_landing_shows_its_node_from_its_first_step_and_hands_back_to_one_ground_node()
    {
        CharacterSimulation simulation = new(TestGameData.Data, new Vector3D(0, 0, 900), world: s_floor);
        Dictionary<uint, CharacterState> states = [];
        for (uint frame = 1; frame < 200; frame++)
        {
            states[frame] = simulation.StepOnGround(new CharacterInput(frame, 0), new MovementInput(frame, 0, 0, MovementButtons.None), 0, 1.0 / 30,
                GroundMovementParameters.Unarmed, steerAboveMaximum: true, fixBrakingOvershoot: true, sprint: SprintMovementParameters.Unarmed,
                slide: SlideMovementParameters.Default, vaults: TestGameData.Data.Movement.Vaults(armed: false, exhausted: false));
        }

        uint first = states.Keys.Order().First(frame => states[frame].HeavyLandingTicks == 1);
        uint finished = states.Keys.Order().First(frame => states[frame].LandingFinished);
        HeavyLandingState landing = states[first].Landing!.Value;
        HeavyLandingSlots started = Assert.NotNull(states[first].Nodes.HeavyLanding);
        Assert.Equal((first, TestGameData.Data.Movement.HeavyLandingClipId(landing.Clip)),
            (started.Start, started.Landing.ClipId));
        Assert.Equal(started.Entry, states[first].Nodes.ActiveSlot);
        Assert.All(states.Where(pair => pair.Key >= first && pair.Key <= finished), pair => Assert.True(pair.Value.Nodes.HeavyLandingRunning));

        NodeLayout exit = states[finished + 1].Nodes;
        Assert.Equal((finished + 1, false), (exit.HeavyLanding!.Value.ExitStart, exit.HeavyLanding.Value.QuickExit));
        Assert.Equal(finished + 1 - first, (uint)HeavyLandingMovement.Duration(landing.Clip));
        NodeLayout after = states[finished + 1 + PawnHeavyLandingState.FinishedExitTicks].Nodes;
        Assert.Equal((null, after.GroundSlot), (after.HeavyLanding, after.ActiveSlot));
    }

    // The layout a few ticks after a landing's last step, whose transition out blends for a second.
    private static NodeLayout Left()
    {
        NodeLayout layout = NodeLayout.Initial;
        for (uint tick = Start; tick < Start + 10; tick++)
        {
            layout = layout.Next(tick, null, 0, landing: Landing());
        }

        layout = layout.Next(Start + 10, null, 0, landing: new HeavyLandingNodeStep(HeavyLandingNodeAction.Exit));
        return layout.Next(Start + 11, null, 0).Next(Start + 12, null, 0);
    }

    // The states of a move that starts while a landing blends out.
    private static List<CharacterState> Moving(Func<NodeLayout, uint, NodeLayout> next)
    {
        NodeLayout layout = Left();
        List<CharacterState> states = [];
        for (uint tick = 0; tick < 80; tick++)
        {
            layout = next(layout, tick);
            states.Add(new CharacterState(Start + 13 + tick, default, false) { Nodes = layout });
        }

        return states;
    }

    // On every tick of a move, the transitions blend into one another from the active one on, and between nodes that hold values.
    private static void AssertBlendsWhole(NodeLayout layout, Func<NodeLayout, uint, NodeLayout> next)
    {
        const uint Move = Start + 13;
        Assert.NotNull(layout.HeavyLanding);
        for (uint tick = Move; tick < Move + 80; tick++)
        {
            layout = next(layout, tick - Move);
            IReadOnlyDictionary<int, PendulumSlot> frame = Frame(layout, tick);
            List<PendulumSlot> transitions = [.. frame.Values.Where(slot => slot.DescriptorId == PawnTransitionState.DescriptorId)];
            PendulumSlot state = frame[PawnBlackboard.MovementStateSlot];
            int at = (int)Integer(state, state.DescriptorId!.Value, PawnBlackboard.ActiveNodeSlotField);
            for (int blending = transitions.Count; blending > 0; blending--)
            {
                Assert.Equal(PawnTransitionState.DescriptorId, frame[at].DescriptorId);
                Assert.NotNull(frame[(int)Integer(frame[at], PawnTransitionState.DescriptorId, PawnTransitionState.FromSlotField)].DescriptorId);
                at = (int)Integer(frame[at], PawnTransitionState.DescriptorId, PawnTransitionState.ToSlotField);
            }

            Assert.False(frame[at].DescriptorId is null or PawnTransitionState.DescriptorId, $"Tick {tick - Move} blends into no node.");
        }

        Assert.Null(layout.HeavyLanding);
    }

    private static HeavyLandingNodeStep Landing(HeavyLandingNode? node = null) => new(HeavyLandingNodeAction.Landing, node ?? s_landing);

    private static ulong Integer(PendulumSlot slot, int descriptor, int field) => PendulumCodec.Integer(PendulumRegistry.Descriptors[descriptor].Fields[field], slot.Value);

    private static IReadOnlyDictionary<int, PendulumSlot> Frame(NodeLayout layout, uint tick) =>
        PawnBlackboardFrames.State(TestGameData.Data, tick, new PawnMotion(default, Character: new CharacterState(tick, default, false) { Nodes = layout }), 0);
}
