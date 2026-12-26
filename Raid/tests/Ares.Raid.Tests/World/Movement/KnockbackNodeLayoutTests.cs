using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>The node variables of a knockback: into it, out of it, and what takes over from it.</summary>
public sealed class KnockbackNodeLayoutTests
{
    private const uint Start = 86508;

    private static readonly KnockbackNode s_push = new(CharacterGraphLayout.IdBias + 409, 0.5, new Push(ForceMagnitude.Medium, new Vector3D(0, 1, 0)));
    private static readonly HeavyLandingNodeStep s_landing = new(HeavyLandingNodeAction.Landing, new HeavyLandingNode(CharacterGraphLayout.IdBias + 1, 0.5, Recovery: false));

    [Fact]
    public void A_knockback_blends_in_and_out_for_three_ticks_and_hands_back_to_a_new_ground_node()
    {
        // Ground node 8; the first tick adds the transition into the knockback, its node and its clip node in 12, 13, 14.
        NodeLayout layout = NodeLayout.Initial.NextKnockback(Start, s_push);
        KnockbackSlots started = Assert.NotNull(layout.Knockback);
        Assert.Equal((12, 8, CharacterGraphTransitionKind.GroundToKnockback, 13, 14, 12), (started.Entry, started.EntryFrom, started.EntryKind, started.Node, started.Clip, layout.ActiveSlot));
        Seen(layout);

        layout = layout.NextKnockback(Start + 1, null).NextKnockback(Start + 2, null);
        Assert.Equal((12, 8), (layout.Knockback!.Value.Entry, layout.GroundSlot));
        layout = layout.NextKnockback(Start + 3, null);
        Assert.Equal((-1, -1, 13, true), (layout.Knockback!.Value.Entry, layout.GroundSlot, layout.ActiveSlot, layout.KnockbackRunning));
        Seen(layout);

        // The first tick of ground movement: the transition back and the new ground node.
        layout = layout.Next(Start + 20, null, 0);
        KnockbackSlots leaving = layout.Knockback!.Value;
        Assert.Equal((8, 12, 12, 8, true, false), (leaving.Exit, leaving.ExitTo, layout.GroundSlot, layout.ActiveSlot, layout.GroundAdded, layout.KnockbackRunning));
        Seen(layout);
        layout = layout.Next(Start + 21, null, 0).Next(Start + 22, null, 0);
        Assert.Equal((8, false), (layout.Knockback!.Value.Exit, layout.GroundAdded));
        layout = layout.Next(Start + 23, null, 0);
        Assert.Equal((null, 12, 12), (layout.Knockback, layout.GroundSlot, layout.ActiveSlot));
        Assert.Equal([PawnGroundNodeState.DescriptorId], Nodes(layout));
    }

    [Fact]
    public void A_knockback_that_ends_while_it_still_blends_in_leaves_no_variable_behind()
    {
        NodeLayout layout = NodeLayout.Initial.NextKnockback(Start, s_push).Next(Start + 1, null, 0);
        Seen(layout);
        Assert.Equal(-1, layout.Knockback!.Value.Entry);
        layout = layout.Next(Start + 2, null, 0).Next(Start + 3, null, 0).Next(Start + 4, null, 0);
        Assert.Null(layout.Knockback);
        Assert.Equal([PawnGroundNodeState.DescriptorId], Nodes(layout));
    }

    [Fact]
    public void A_heavy_landing_takes_over_from_a_knockback()
    {
        NodeLayout layout = NodeLayout.Initial.NextKnockback(Start, s_push);
        for (uint tick = Start + 1; tick < Start + 10; tick++)
        {
            layout = layout.NextKnockback(tick, null);
        }

        int pushed = layout.Knockback!.Value.Node;
        layout = layout.Next(Start + 10, null, 0, landing: s_landing);
        HeavyLandingSlots landing = Assert.NotNull(layout.HeavyLanding);
        Assert.Equal((pushed, true, landing.Entry, false, -1), (landing.EntryFrom, landing.OutOfKnockback, layout.ActiveSlot, layout.KnockbackRunning, layout.GroundSlot));
        Assert.Equal([TestGameData.Data.Movement.Graph.Transition(CharacterGraphTransitionKind.KnockbackToHeavyLanding)], ObservedNodes.Transitions(Seen(layout)));

        layout = layout.Next(Start + 11, null, 0, landing: s_landing).Next(Start + 12, null, 0, landing: s_landing).Next(Start + 13, null, 0, landing: s_landing);
        Assert.Equal((null, landing.Node), (layout.Knockback, layout.ActiveSlot));
        Assert.Equal([PawnHeavyLandingState.DescriptorId], Nodes(layout));
    }

    [Fact]
    public void A_character_that_dies_in_a_knockback_leaves_its_node()
    {
        NodeLayout layout = NodeLayout.Initial.NextKnockback(Start, s_push).NextKnockback(Start + 1, null);
        Assert.Equal((layout.Knockback!.Value.Node, CharacterGraphTransitionKind.KnockbackToDeath), layout.LeftNode);
        layout = layout.NextDowned(Start + 2, new DeathNodeStep(DeathNodeAction.Death, layout.LeftNode.IntoDeath, new DeathNode(CharacterGraphLayout.IdBias + 2, 0, 128), DeathMovementParameters.EntryTicks));
        Seen(layout);
        Assert.Equal([PawnKnockbackState.DescriptorId, PawnDeathNodeState.DescriptorId], Nodes(layout));
        for (uint tick = 3; tick < 3 + DeathMovementParameters.EntryTicks; tick++)
        {
            layout = layout.NextDowned(Start + tick, default);
        }

        Assert.Equal([PawnDeathNodeState.DescriptorId], Nodes(layout));
    }

    [Theory]
    [InlineData(CharacterGraphTransitionKind.SlideToKnockback)]
    [InlineData(CharacterGraphTransitionKind.DodgeRollToKnockback)]
    [InlineData(CharacterGraphTransitionKind.HeavyLandingToKnockback)]
    [InlineData(CharacterGraphTransitionKind.VaultToKnockback)]
    [InlineData(CharacterGraphTransitionKind.WallRunToKnockback)]
    public void A_push_in_the_middle_of_a_move_blends_out_of_that_move(CharacterGraphTransitionKind into)
    {
        for (uint ticks = 0; ticks < 12; ticks++)
        {
            NodeLayout layout = Moving(into, ticks).NextKnockback(Start + ticks + 1, s_push);
            Assert.Equal(into, layout.Knockback!.Value.EntryKind);
            Assert.Equal([TestGameData.Data.Movement.Graph.Transition(into)], ObservedNodes.Transitions(Seen(layout)));
            for (uint tick = 2; tick <= 1 + KnockbackParameters.EntryTicks; tick++)
            {
                layout = layout.NextKnockback(Start + ticks + tick, null);
                Seen(layout);
            }

            Assert.Equal([PawnKnockbackState.DescriptorId], Nodes(layout));
        }
    }

    [Theory]
    [InlineData(true, false, false, CharacterGraphTransitionKind.LadderToKnockback)]
    [InlineData(false, true, false, CharacterGraphTransitionKind.ZiplineToKnockback)]
    [InlineData(false, false, true, CharacterGraphTransitionKind.SnapHookToKnockback)]
    public void A_push_off_a_ladder_a_zipline_or_a_hook_says_so(bool ladder, bool zipline, bool pulled, CharacterGraphTransitionKind into) =>
        Assert.Equal(into, NodeLayout.Initial.NextKnockback(Start, s_push, ladder, zipline, pulled).Knockback!.Value.EntryKind);

    [Fact]
    public void A_vault_right_after_a_knockback_takes_the_ground_nodes_place()
    {
        VaultNode vaulted = new(CharacterGraphLayout.IdBias + 11, 180, default, 0, Over: true, StepUp: false, default);
        NodeLayout layout = NodeLayout.Initial.NextKnockback(Start, s_push).Next(Start + 5, null, 0).Next(Start + 6, null, 0, vault: VaultNodeStep.Start, vaulted: vaulted);
        Seen(layout);
        for (uint tick = Start + 7; tick <= Start + 6 + PawnTransitionState.Ticks; tick++)
        {
            layout = layout.Next(tick, null, 0, vault: VaultNodeStep.Vaulting, vaulted: vaulted);
            Seen(layout);
        }

        Assert.Null(layout.Knockback);
        Assert.Equal([PawnVaultState.DescriptorId], Nodes(layout));
    }

    [Fact]
    public void A_frame_holds_the_push_and_reads_back_as_the_same_layout()
    {
        NodeLayout layout = NodeLayout.Initial.NextKnockback(Start, s_push);
        IReadOnlyDictionary<int, PendulumSlot> frame = PawnBlackboardFrames.State(TestGameData.Data, Start, new PawnMotion(default, Character: new CharacterState(Start, default, false) { Nodes = layout }), 0);
        Assert.Equal(((ulong)ForceMagnitude.Medium, 14UL, PawnKnockbackState.NodeId),
            (ObservedNodes.Field(frame[13], PawnKnockbackState.StrengthField), ObservedNodes.Field(frame[13], PawnKnockbackState.ClipSlotField), ObservedNodes.Field(frame[13], PawnKnockbackState.NodeIdField)));
        Assert.Equal(s_push.ClipId, ObservedNodes.Field(frame[14], PawnDeathClipState.ClipIdField));

        KnockbackSlots read = Assert.NotNull(NodeLayout.From(frame, Start, TestGameData.Data.Movement.Graph).Knockback);
        Assert.Equal((12, 8, CharacterGraphTransitionKind.GroundToKnockback, 13, 14, Start), (read.Entry, read.EntryFrom, read.EntryKind, read.Node, read.Clip, read.Start));
        Assert.Equal((s_push.ClipId, ForceMagnitude.Medium), (read.Knockback.ClipId, read.Knockback.Push.Strength));
        Assert.Equal(0.5, read.Knockback.Heading, 0.01);
        Assert.Equal(1, read.Knockback.Push.Direction.Y, 0.01);
    }

    [Fact]
    public void A_throw_holds_its_speed_and_plays_no_clip()
    {
        KnockbackNode thrown = new(0, 0.5, Push.Throw(new Vector3D(0, 500, 500)));
        NodeLayout layout = NodeLayout.Initial.NextKnockback(Start, thrown);
        KnockbackSlots started = Assert.NotNull(layout.Knockback);
        Assert.Equal((12, 13, -1), (started.Entry, started.Node, started.Clip));
        Dictionary<int, PendulumSlot> frame = Seen(layout);
        Assert.DoesNotContain(frame.Values, slot => slot.DescriptorId == PawnDeathClipState.DescriptorId);
        Assert.Equal((ulong)ForceMagnitude.Custom, ObservedNodes.Field(frame[13], PawnKnockbackState.StrengthField));

        // 2500 cm/s in 12 bits.
        Assert.Equal((ulong)Math.Round(500 * Math.Sqrt(2) * 4095 / 2500), ObservedNodes.Field(frame[13], PawnKnockbackState.CustomSpeedField));

        KnockbackSlots read = Assert.NotNull(NodeLayout.From(frame, Start, TestGameData.Data.Movement.Graph).Knockback);
        Assert.Equal((13, -1, true), (read.Node, read.Clip, read.Knockback.Push.Throws));
        Assert.Equal(500 * Math.Sqrt(2), read.Knockback.Push.Speed, 0.5);
        Assert.Equal(Math.Sqrt(0.5), read.Knockback.Push.Direction.Z, 0.02);

        layout = layout.NextKnockback(Start + 1, null).NextKnockback(Start + 2, null).NextKnockback(Start + 3, null);
        Assert.Equal([PawnKnockbackState.DescriptorId], Nodes(layout));
        layout = layout.Next(Start + 20, null, 0);
        Seen(layout);
        layout = layout.Next(Start + 21, null, 0).Next(Start + 22, null, 0).Next(Start + 23, null, 0);
        Assert.Equal([PawnGroundNodeState.DescriptorId], Nodes(layout));
    }

    private static NodeLayout Moving(CharacterGraphTransitionKind into, uint ticks)
    {
        NodeLayout layout = NodeLayout.Initial;
        for (uint tick = 0; tick <= ticks; tick++)
        {
            uint frame = Start + tick;
            layout = into switch
            {
                CharacterGraphTransitionKind.SlideToKnockback => layout.Next(frame, new SlideState(new Vector3D(500, 0, 0), 0, (int)tick), 0),
                CharacterGraphTransitionKind.DodgeRollToKnockback => layout.Next(frame, null, 0, tick == 0 ? RollNodeStep.Start : RollNodeStep.Rolling, new DodgeRollState(DodgeRollKind.Sprint, new Vector3D(1, 0, 0))),
                CharacterGraphTransitionKind.HeavyLandingToKnockback => layout.Next(frame, null, 0, landing: s_landing),
                CharacterGraphTransitionKind.VaultToKnockback => layout.Next(frame, null, 0, vault: tick == 0 ? VaultNodeStep.Start : VaultNodeStep.Vaulting,
                    vaulted: new VaultNode(CharacterGraphLayout.IdBias + 11, 180, default, 0, Over: true, StepUp: false, default)),
                _ => layout.Next(frame, null, 0, wallRun: tick == 0 ? WallRunNodeStep.Start : WallRunNodeStep.Running),
            };
        }

        return layout;
    }

    private static Dictionary<int, PendulumSlot> Seen(NodeLayout layout)
    {
        ObservedNodes.AllHaveValues([ObservedNodes.With(layout)]);
        return ObservedNodes.Seen(ObservedNodes.With(layout));
    }

    // The kinds of the movement nodes others see.
    private static IEnumerable<int> Nodes(NodeLayout layout)
    {
        int[] kinds =
        [
            PawnGroundNodeState.DescriptorId, PawnSlideState.DescriptorId, PawnDodgeRollState.DescriptorId, PawnHeavyLandingState.DescriptorId, PawnVaultState.DescriptorId,
            PawnWallRunState.DescriptorId, PawnKnockbackState.DescriptorId, PawnDeathNodeState.DescriptorId, PawnDownedNodeState.DescriptorId,
        ];
        Dictionary<int, PendulumSlot> frame = ObservedNodes.Seen(ObservedNodes.With(layout));
        return kinds.Where(kind => frame.Values.Any(slot => slot.DescriptorId == kind));
    }
}
