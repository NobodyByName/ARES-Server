using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World.Movement;

public sealed class NodeLayoutTests
{
    private const double Tick = 1.0 / 30;

    [Theory]
    [InlineData(5)]
    [InlineData(25)]
    public void A_roll_that_cuts_a_slide_short_returns_to_a_ground_layout(int slideTicks)
    {
        CharacterSimulation simulation = Sprinting(out uint frame);
        Step(simulation, frame++, MovementButtons.Sprint | MovementButtons.Crouch);
        for (int tick = 1; tick < slideTicks; tick++)
        {
            Step(simulation, frame++, MovementButtons.Sprint | MovementButtons.Crouch | MovementButtons.PreviousCrouch);
        }

        Assert.True(simulation.State.Nodes.SlideSlot >= 0);
        Step(simulation, frame++, MovementButtons.DodgeRoll);
        for (int tick = 0; tick < 60; tick++)
        {
            Step(simulation, frame++, MovementButtons.None);
        }

        AssertGround(simulation.State);
    }

    [Fact]
    public void A_roll_then_a_slide_lays_the_slide_out_again()
    {
        CharacterSimulation simulation = Sprinting(out uint frame);
        Step(simulation, frame++, MovementButtons.DodgeRoll);
        for (int tick = 0; tick < 50; tick++)
        {
            Step(simulation, frame++, MovementButtons.Sprint);
        }

        // The roll left its slots and its transition's laid out and empty (8, 12, 13) and the ground node in 14.
        CharacterState pressed = Step(simulation, frame++, MovementButtons.Sprint | MovementButtons.Crouch);
        Assert.Equal((14, PawnGroundNodeState.InitialSlot, 12), (pressed.Nodes.GroundSlot, pressed.Nodes.TransitionSlot, pressed.Nodes.SlideSlot));
        for (int tick = 0; tick < 120; tick++)
        {
            Step(simulation, frame++, MovementButtons.None);
        }

        AssertGround(simulation.State);
    }

    [Fact]
    public void A_sprint_roll_takes_the_ground_nodes_place_and_hands_back_through_a_transition()
    {
        // The press tick adds the roll node and its clip node in the lowest free slots
        // (the ground node still holding its own) and ends the ground node; the roll's last tick adds the transition
        // and a new ground node in the lowest free slots; the roll's variables end with the transition.
        CharacterSimulation simulation = Sprinting(out uint frame);
        uint press = frame;
        CharacterState pressed = Step(simulation, frame++, MovementButtons.Sprint | MovementButtons.DodgeRoll);
        Assert.Equal((12, 13, -1, -1, 12), (pressed.Nodes.RollSlot, pressed.Nodes.RollClipSlot, pressed.Nodes.GroundSlot, pressed.Nodes.TransitionSlot, pressed.Nodes.ActiveSlot));
        Assert.Equal(DodgeRollKind.Sprint, pressed.Roll!.Value.Kind);
        AssertRollVariables(pressed, press, contact: false);

        int duration = DodgeRollMovement.Duration(TestGameData.Data, DodgeRollKind.Sprint);
        List<CharacterState> roll = [];
        for (int tick = 0; tick < duration + PawnTransitionState.Ticks + 2; tick++)
        {
            roll.Add(Step(simulation, frame++, MovementButtons.Sprint));
        }

        // The body touches the ground 362 time units (19 ticks) after the press.
        AssertRollVariables(roll[17], press, contact: false);
        AssertRollVariables(roll[18], press, contact: true);
        Assert.All(roll.Take(duration), state => Assert.Equal((12, -1, -1), (state.Nodes.ActiveSlot, state.Nodes.GroundSlot, state.Nodes.TransitionSlot)));

        // The tick after the last roll step (the first without the roll's tags) blends back into a new ground node.
        CharacterState exit = roll[duration];
        Assert.False(exit.Rolling);
        Assert.Equal((PawnGroundNodeState.InitialSlot, 14, (12, 14), NodeTransition.DodgeRollExit, press + (uint)duration + 1, true),
            (exit.Nodes.TransitionSlot, exit.Nodes.GroundSlot, exit.Nodes.TransitionSlots, exit.Nodes.Transition, exit.Nodes.TransitionStart, exit.Nodes.GroundAdded));
        Assert.Equal(PawnGroundNodeState.InitialSlot, exit.Nodes.ActiveSlot);
        IReadOnlyDictionary<int, PendulumSlot> slots = PawnBlackboardFrames.State(TestGameData.Data, exit.Frame, new PawnMotion(default, Character: exit), 0);
        IReadOnlyList<PendulumField> transition = PendulumRegistry.Descriptors[PawnTransitionState.DescriptorId].Fields;
        Assert.Equal(TestGameData.Data.Movement.Graph.Transition(CharacterGraphTransitionKind.DodgeRollExit), PendulumCodec.Integer(transition[PawnTransitionState.UnknownField0], slots[PawnGroundNodeState.InitialSlot].Value));
        Assert.Equal(PawnDodgeRollState.DescriptorId, slots[12].DescriptorId);

        // When the transition is over only the ground node holds a variable; the other slots stay laid out.
        CharacterState during = roll[duration + PawnTransitionState.Ticks - 1];
        CharacterState after = roll[duration + PawnTransitionState.Ticks];
        Assert.Equal(PawnGroundNodeState.InitialSlot, during.Nodes.TransitionSlot);
        Assert.Equal((-1, -1, -1, 14), (after.Nodes.RollSlot, after.Nodes.RollClipSlot, after.Nodes.TransitionSlot, after.Nodes.ActiveSlot));
        AssertGround(after);
        slots = PawnBlackboardFrames.State(TestGameData.Data, after.Frame, new PawnMotion(default, Character: after), 0);
        Assert.Equal([null, null, null, PawnGroundNodeState.DescriptorId], new[] { PawnGroundNodeState.InitialSlot, 12, 13, 14 }.Select(slot => slots[slot].DescriptorId));
    }

    [Fact]
    public void A_roll_out_of_a_slide_blends_from_the_slide_until_its_last_tick()
    {
        // A roll pressed 12 ticks into a slide adds the transition from the slide (14), the
        // roll (15) and its clip (16); the transition into the slide (12) now blends into 14 and ends with the ground
        // node; the slide and the transition from it last until the roll's last tick, which adds the transition out of
        // the roll (8) and the ground node (12).
        CharacterSimulation simulation = Sliding(out uint frame, 12);
        uint slid = frame - 12;
        uint press = frame;
        NodeLayout pressed = Step(simulation, frame++, MovementButtons.Sprint | MovementButtons.DodgeRoll).Nodes;
        Assert.Equal((14, 15, 16, 13, 12, (PawnGroundNodeState.InitialSlot, 14), PawnGroundNodeState.InitialSlot, 12),
            (pressed.RollEntrySlot, pressed.RollSlot, pressed.RollClipSlot, pressed.SlideSlot, pressed.TransitionSlot, pressed.TransitionSlots, pressed.GroundSlot,
                pressed.ActiveSlot));
        List<NodeLayout> layouts = [];
        int duration = DodgeRollMovement.Duration(TestGameData.Data, pressed.Roll!.Value.Kind);
        for (int tick = 0; tick < duration + PawnTransitionState.Ticks + 2; tick++)
        {
            layouts.Add(Step(simulation, frame++, MovementButtons.None).Nodes);
        }

        // The transition into the slide ends with the ground node 15 ticks after the slide's press.
        NodeLayout entered = layouts[(int)(slid + PawnTransitionState.Ticks - press - 1)];
        Assert.Equal((-1, -1, 14, 14, 13), (entered.TransitionSlot, entered.GroundSlot, entered.RollEntrySlot, entered.ActiveSlot, entered.SlideSlot));
        NodeLayout last = layouts[duration - 1];
        Assert.Equal((14, 13), (last.RollEntrySlot, last.SlideSlot));
        NodeLayout exit = layouts[duration];
        Assert.Equal((-1, -1, PawnGroundNodeState.InitialSlot, (15, 12), 12, NodeTransition.DodgeRollExit),
            (exit.RollEntrySlot, exit.SlideSlot, exit.TransitionSlot, exit.TransitionSlots, exit.GroundSlot, exit.Transition));

        IReadOnlyDictionary<int, PendulumSlot> slots = PawnBlackboardFrames.State(TestGameData.Data, press, new PawnMotion(default, Character: simulation.State with { Nodes = pressed, Frame = press }), 0);
        IReadOnlyList<PendulumField> transition = PendulumRegistry.Descriptors[PawnTransitionState.DescriptorId].Fields;
        Assert.Equal((TestGameData.Data.Movement.Graph.Transition(CharacterGraphTransitionKind.SlideToDodgeRoll), PawnSlideState.TimeBias + ((ulong)press * PawnBlackboard.TimePerTick), 13UL, 15UL),
            (PendulumCodec.Integer(transition[PawnTransitionState.UnknownField0], slots[14].Value), PendulumCodec.Integer(transition[PawnTransitionState.StartTimeField], slots[14].Value),
                PendulumCodec.Integer(transition[PawnTransitionState.FromSlotField], slots[14].Value), PendulumCodec.Integer(transition[PawnTransitionState.ToSlotField], slots[14].Value)));
        Assert.Equal(14UL, PendulumCodec.Integer(transition[PawnTransitionState.ToSlotField], slots[12].Value));

        NodeLayout after = layouts[duration + PawnTransitionState.Ticks];
        Assert.Equal((-1, -1, -1, -1, 12), (after.RollSlot, after.RollEntrySlot, after.SlideSlot, after.TransitionSlot, after.ActiveSlot));
        NodeLayout read = NodeLayout.From(slots, press, TestGameData.Data.Movement.Graph);
        Assert.Equal((pressed.RollEntrySlot, pressed.RollSlot, pressed.TransitionSlot, pressed.TransitionSlots), (read.RollEntrySlot, read.RollSlot, read.TransitionSlot, read.TransitionSlots));
    }

    [Fact]
    public void A_roll_variable_reads_back_from_a_frame()
    {
        CharacterSimulation simulation = Sprinting(out uint frame);
        Step(simulation, frame++, MovementButtons.Sprint | MovementButtons.DodgeRoll);
        CharacterState rolling = Step(simulation, frame, MovementButtons.Sprint);
        IReadOnlyDictionary<int, PendulumSlot> slots = PawnBlackboardFrames.State(TestGameData.Data, rolling.Frame, new PawnMotion(default, Character: rolling), 0);
        NodeLayout read = NodeLayout.From(slots, rolling.Frame, TestGameData.Data.Movement.Graph);
        Assert.Equal((rolling.Nodes.LaidOut, rolling.Nodes.RollSlot, rolling.Nodes.RollClipSlot, rolling.Nodes.RollStart, rolling.Nodes.GroundSlot),
            (read.LaidOut, read.RollSlot, read.RollClipSlot, read.RollStart, read.GroundSlot));
        Assert.Equal(rolling.Nodes.Roll!.Value.Kind, read.Roll!.Value.Kind);
        Assert.True(Math.Abs(Math.Atan2(rolling.Nodes.Roll!.Value.Direction.Y, rolling.Nodes.Roll!.Value.Direction.X)
            - Math.Atan2(read.Roll!.Value.Direction.Y, read.Roll!.Value.Direction.X)) < 0.02);
    }

    [Fact]
    public void A_ladder_or_a_followed_vault_after_a_slide_leaves_a_ground_layout()
    {
        foreach (bool ladder in new[] { true, false })
        {
            CharacterSimulation simulation = Sliding(out uint frame, 20);
            for (int tick = 0; tick < 10; tick++, frame++)
            {
                if (ladder)
                {
                    simulation.StepOnLadder(new CharacterInput(frame, 0), new MovementInput(frame, 126, 0, MovementButtons.None), 0, Tick, null, null,
                        tick == 0 ? LadderMovement.Begin(LadderLine.From(TestGameData.Dam.Ladders[0]), topEntry: false) : null);
                }
                else
                {
                    simulation.StepFollowingVault(new CharacterInput(frame, 0), new MovementInput(frame, 126, 0, MovementButtons.None), Tick,
                        new Vector3D(frame, 0, 0), new Vector3D(frame - 1, 0, 0), 0);
                }
            }

            for (int tick = 0; tick < 30; tick++)
            {
                Step(simulation, frame++, MovementButtons.None);
            }

            AssertGround(simulation.State);
        }
    }

    [Theory]
    [InlineData(400, 1, MovementButtons.Sprint, true)]
    [InlineData(200, 1, MovementButtons.Sprint, false)]
    [InlineData(200, 0.5, MovementButtons.Sprint, true)]
    [InlineData(400, 1, MovementButtons.None, false)]
    public void A_slide_cut_short_goes_on_with_a_fast_sprint_whatever_cuts_it_short(double speed, double runScale, MovementButtons buttons, bool goesOn)
    {
        Func<CharacterSimulation, CharacterInput, MovementInput, CharacterState>[] cuts =
        [
            (simulation, input, movement) => simulation.StepOnLadder(input, movement, 0, Tick, null, null,
                LadderMovement.Begin(LadderLine.From(TestGameData.Dam.Ladders[0]), topEntry: false), runScale: runScale),
            (simulation, input, movement) => simulation.StepPulled(input, movement, 0, Tick, false, null, null, runScale: runScale),
            (simulation, input, movement) => simulation.StepFollowingVault(input, movement, Tick, new Vector3D(1, 0, 0), new Vector3D(0, 0, 0), 0, runScale: runScale),
        ];
        foreach (Func<CharacterSimulation, CharacterInput, MovementInput, CharacterState> cut in cuts)
        {
            CharacterState sliding = Sliding(out uint frame, 20).State;
            Assert.True(sliding.Nodes.SlideSlot >= 0);
            CharacterSimulation simulation = CharacterSimulation.From(TestGameData.Data, sliding with { Velocity = new Vector3D(speed, 0, 0) });
            CharacterState state = cut(simulation, new CharacterInput(frame, 0), new MovementInput(frame, 126, 0, buttons));
            Assert.True(state.Nodes.GroundAdded);
            Assert.Equal(goesOn, state.GroundNode.SprintGoesOn);

            // The sprint counts as past its burst.
            Assert.Equal(goesOn, state.SprintStartedAt < sliding.SprintStartedAt);
        }
    }

    [Theory]
    [InlineData(3)]
    [InlineData(30)]
    public void A_slide_ended_without_its_exit_frees_its_slots_and_starts_the_ground_node_again(int slideTicks)
    {
        // A jump, a fall, a heavy landing or a re-seed ends the slide state without the slide's finishing tick.
        SlideState slide = new(default, 0) { StartFrame = 100 };
        NodeLayout layout = NodeLayout.Initial;
        for (int tick = 0; tick < slideTicks; tick++)
        {
            layout = layout.Next(100 + (uint)tick, slide with { Ticks = tick }, 0);
        }

        layout = layout.Next(100 + (uint)slideTicks, null, 0);
        Assert.Equal((-1, -1, layout.GroundSlot), (layout.SlideSlot, layout.TransitionSlot, layout.ActiveSlot));
        Assert.Equal(slideTicks >= PawnTransitionState.Ticks, layout.GroundAdded);
        Assert.Equal(PawnGroundNodeState.InitialSlot, layout.GroundSlot);

        // The next slide lays out as after any slide.
        layout = layout.Next(200, slide with { StartFrame = 200 }, 0);
        Assert.Equal((PawnGroundNodeState.InitialSlot, 12, 13), (layout.GroundSlot, layout.TransitionSlot, layout.SlideSlot));
    }

    [Theory]
    [InlineData(1, 12, 34)]
    [InlineData(2, 13, 35)]
    public void Node_slots_follow_the_equipped_weapons(int weapons, int groundSlot, int groundPosition)
    {
        // After a slide the ground node sits in the first node slot after the other variables.
        NodeLayout layout = NodeLayout.Initial with { LaidOut = (1UL << PawnGroundNodeState.InitialSlot) | (1UL << 12) | (1UL << 13), GroundSlot = 12 };
        CharacterState character = new(40, default, Flashlight: false) { Nodes = layout };
        PendulumVariable first = PawnBlackboard.InitialState.First(variable => variable.Slot == WeaponProtocol.FirstWeaponSlot);
        List<PendulumVariable> equipped = [first];
        if (weapons == 2)
        {
            equipped.Add(first with { Slot = WeaponProtocol.FirstWeaponSlot + 1, Position = first.Position + first.Size });
        }

        IReadOnlyDictionary<int, PendulumSlot> slots = PawnBlackboardFrames.State(TestGameData.Data, 40, new PawnMotion(default, Character: character), 0, weapons: equipped);
        Assert.Equal(PawnGroundNodeState.DescriptorId, slots[groundSlot].DescriptorId);
        Assert.Equal(groundPosition, slots[groundSlot].Position);
        Assert.Equal(first.DescriptorId, slots[WeaponProtocol.FirstWeaponSlot + weapons - 1].DescriptorId);
        Assert.Null(slots[PawnGroundNodeState.InitialSlot].DescriptorId);
        PendulumSlot movement = slots[PawnBlackboard.MovementStateSlot];
        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[movement.DescriptorId!.Value].Fields;
        Assert.Equal((ulong)groundSlot, PendulumCodec.Integer(fields[PawnBlackboard.ActiveNodeSlotField], movement.Value));
    }

    private static void AssertRollVariables(CharacterState state, uint press, bool contact)
    {
        IReadOnlyDictionary<int, PendulumSlot> slots = PawnBlackboardFrames.State(TestGameData.Data, state.Frame, new PawnMotion(default, Character: state), 0);
        IReadOnlyList<PendulumField> roll = PendulumRegistry.Descriptors[PawnDodgeRollState.DescriptorId].Fields;
        IReadOnlyList<PendulumField> clip = PendulumRegistry.Descriptors[PawnDodgeRollState.ClipDescriptorId].Fields;
        PendulumSlot node = slots[12];
        PendulumSlot clipNode = slots[13];
        Assert.Equal((PawnDodgeRollState.DescriptorId, PawnDodgeRollState.ClipDescriptorId), (node.DescriptorId, clipNode.DescriptorId));
        Assert.Null(slots[PawnGroundNodeState.InitialSlot].DescriptorId);
        Assert.Equal(
            (PawnDodgeRollState.UnknownField0Value, PawnSlideState.TimeBias + ((ulong)press * PawnBlackboard.TimePerTick), PawnSlideState.TimeBias + 362,
                contact ? PawnDodgeRollState.BodyContactFlag : 0, 13UL),
            (PendulumCodec.Integer(roll[PawnDodgeRollState.UnknownField0], node.Value), PendulumCodec.Integer(roll[PawnDodgeRollState.StartTimeField], node.Value),
                PendulumCodec.Integer(roll[PawnDodgeRollState.ContactTimeField], node.Value), PendulumCodec.Integer(roll[PawnDodgeRollState.FlagsField], node.Value),
                PendulumCodec.Integer(roll[PawnDodgeRollState.ClipSlotField], node.Value)));
        Assert.Equal(PawnDodgeRollState.ClipUnknownField1Value(DodgeRollKind.Sprint, TestGameData.Data.Movement.Graph.FirstClip(CharacterGraphClips.DodgeRoll)),
            PendulumCodec.Integer(clip[PawnDodgeRollState.ClipUnknownField1], clipNode.Value));

        // The clip holds the roll's heading: straight ahead of the control heading (0) for a forward roll.
        PendulumQuaternionField orientation = (PendulumQuaternionField)clip[PawnDodgeRollState.ClipOrientationField];
        Assert.True(Math.Abs(PendulumRotations.Yaw(PendulumCodec.Quaternion(orientation, clipNode.Value), orientation)) < 0.02);
        PendulumSlot movement = slots[PawnBlackboard.MovementStateSlot];
        Assert.Equal(12UL, PendulumCodec.Integer(PendulumRegistry.Descriptors[movement.DescriptorId!.Value].Fields[PawnBlackboard.ActiveNodeSlotField], movement.Value));
    }

    private static void AssertGround(CharacterState state)
    {
        NodeLayout layout = state.Nodes;
        Assert.True(layout.GroundSlot >= 0);
        Assert.Equal((-1, -1), (layout.RollSlot, layout.RollClipSlot));
        Assert.Equal((-1, -1, layout.GroundSlot), (layout.SlideSlot, layout.TransitionSlot, layout.ActiveSlot));
        Assert.NotEqual(0UL, layout.LaidOut & (1UL << layout.GroundSlot));
    }

    private static CharacterSimulation Sprinting(out uint frame)
    {
        CharacterSimulation simulation = new(TestGameData.Data, default);
        for (frame = 1; frame <= 45; frame++)
        {
            Step(simulation, frame, MovementButtons.Sprint);
        }

        return simulation;
    }

    private static CharacterSimulation Sliding(out uint frame, int ticks)
    {
        CharacterSimulation simulation = Sprinting(out frame);
        Step(simulation, frame++, MovementButtons.Sprint | MovementButtons.Crouch);
        for (int tick = 1; tick < ticks; tick++)
        {
            Step(simulation, frame++, MovementButtons.Sprint | MovementButtons.Crouch | MovementButtons.PreviousCrouch);
        }

        return simulation;
    }

    private static CharacterState Step(CharacterSimulation simulation, uint frame, MovementButtons buttons) =>
        simulation.StepOnGround(new CharacterInput(frame, 0), new MovementInput(frame, 126, 0, buttons), 0, Tick,
            GroundMovementParameters.Armed, steerAboveMaximum: true, fixBrakingOvershoot: false,
            sprint: SprintMovementParameters.Armed, slide: SlideMovementParameters.Default);
}
