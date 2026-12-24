using Ares.Common.GameData;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>The node variables of a ram: its own, those of its reaction, and what takes over from it.</summary>
public sealed class RamNodeLayoutTests
{
    private const uint Start = 86508;
    private const int Blend = 6;

    private static readonly RamState s_ram = new(new Vector3D(0, 1, 0), Start, Weak: true, Exhausting: false) { BlendTicks = Blend };
    private static readonly RamState s_hit = s_ram with { Reaction = RamReaction.Success };

    private static CharacterGraph Graph => TestGameData.Data.Movement.Graph;

    [Fact]
    public void A_ram_comes_and_goes_like_a_roll_with_nodes_of_its_own()
    {
        NodeLayout layout = Step(NodeLayout.Initial, 0, RollNodeStep.Start, s_ram);
        Assert.Equal((-1, null, layout.RollSlot), (layout.GroundSlot, layout.Roll, layout.ActiveSlot));
        Assert.Equal((true, false), (layout.Ram!.Value.Weak, layout.Ram!.Value.Exhausting));
        Assert.Equal([PawnRamState.DescriptorId], Nodes(layout));

        layout = Step(layout, 1, RollNodeStep.Exit, s_ram);
        Assert.Equal([Graph.Transition(CharacterGraphTransitionKind.RamExit)], ObservedNodes.Transitions(ObservedNodes.Seen(ObservedNodes.With(layout))));
        for (uint tick = 2; tick < 2 + PawnTransitionState.Ticks; tick++)
        {
            layout = layout.Next(Start + tick, null, 0);
            ObservedNodes.AllHaveValues([ObservedNodes.With(layout)]);
        }

        Assert.Equal((null, -1, -1), (layout.Ram, layout.RollSlot, layout.RollClipSlot));
        Assert.Equal([PawnGroundNodeState.DescriptorId], Nodes(layout));
    }

    [Fact]
    public void A_hit_blends_the_reaction_in_and_drops_the_rams_own_animation_after_that()
    {
        NodeLayout before = Step(Step(NodeLayout.Initial, 0, RollNodeStep.Start, s_ram), 1, RollNodeStep.Rolling, s_ram);
        NodeLayout layout = Step(before, 2, RollNodeStep.Rolling, s_hit);
        RamSlots hit = layout.Ram!.Value;
        Assert.Equal((RamReaction.Success, Start + 2, before.RollClipSlot), (hit.Reaction!.Value, hit.ReactionStart, layout.RollClipSlot));
        // The transition takes the lowest free slot, the reaction's clip the next one.
        Assert.True(hit.Entry >= 0 && hit.Entry < hit.Clip);

        for (uint tick = 3; tick < 2 + Blend; tick++)
        {
            layout = Step(layout, tick, RollNodeStep.Rolling, s_hit);
            Assert.Equal(hit.Entry, layout.Ram!.Value.Entry);
        }

        layout = Step(layout, 2 + Blend, RollNodeStep.Rolling, s_hit);
        Assert.Equal((-1, hit.Clip, -1), (layout.Ram!.Value.Entry, layout.Ram!.Value.Clip, layout.RollClipSlot));
        layout = Step(layout, 3 + Blend, RollNodeStep.Exit, s_hit);
        for (uint tick = 4; tick < 4 + PawnTransitionState.Ticks; tick++)
        {
            layout = layout.Next(Start + Blend + tick, null, 0);
        }

        Assert.Equal([PawnGroundNodeState.DescriptorId], Nodes(layout));
    }

    [Theory]
    [InlineData(RamReaction.Success)]
    [InlineData(RamReaction.FailSmall)]
    [InlineData(RamReaction.FailBig)]
    public void A_frame_holds_the_reaction_and_reads_back_as_the_same_layout(RamReaction reaction)
    {
        const int Later = 5;
        NodeLayout layout = Step(NodeLayout.Initial, 0, RollNodeStep.Start, s_ram);
        for (uint tick = 1; tick < Later; tick++)
        {
            layout = Step(layout, tick, RollNodeStep.Rolling, s_ram);
        }

        layout = Step(layout, Later, RollNodeStep.Rolling, s_ram with { Reaction = reaction });
        RamSlots shown = layout.Ram!.Value;
        IReadOnlyDictionary<int, PendulumSlot> frame = PawnBlackboardFrames.State(TestGameData.Data, Start, new PawnMotion(default, Character: new CharacterState(Start, default, false) { Nodes = layout }), 0);

        // Times inside the node count from its start: when it hit, and how much later the reaction's animation begins.
        const ulong Since = Later * PawnBlackboard.TimePerTick;
        PendulumSlot node = frame[layout.RollSlot];
        Assert.Equal((PawnRamState.DescriptorId, PawnRamState.ReactingFlag | PawnRamState.WeakFlag, (ulong)shown.Entry),
            (node.DescriptorId, ObservedNodes.Field(node, PawnRamState.FlagsField), ObservedNodes.Field(node, PawnRamState.ClipSlotField)));
        Assert.Equal(reaction == RamReaction.Success, ObservedNodes.Field(node, PawnRamState.ImpactTimeField) == PawnSlideState.TimeBias + Since);
        PendulumSlot entry = frame[shown.Entry];
        Assert.Equal((Graph.RamReactionTransition, PawnSlideState.TimeBias + Since), (ObservedNodes.Field(entry, PawnTransitionState.UnknownField0), ObservedNodes.Field(entry, PawnTransitionState.StartTimeField)));
        PendulumSlot clip = frame[shown.Clip];
        Assert.Equal(Graph.RamReactionClip(reaction), ObservedNodes.Field(clip, PawnDeathClipState.ClipIdField));
        Assert.Equal(Since, ObservedNodes.Field(frame[layout.RollClipSlot], PawnDeathClipState.ClipTimeOffsetField) - ObservedNodes.Field(clip, PawnDeathClipState.ClipTimeOffsetField));

        NodeLayout read = NodeLayout.From(frame, Start + Later, Graph);
        RamSlots seen = read.Ram!.Value;
        Assert.Equal((layout.RollSlot, layout.RollClipSlot, Start, layout.LaidOut), (read.RollSlot, read.RollClipSlot, read.RollStart, read.LaidOut));
        Assert.Equal((shown.Weak, shown.Exhausting, reaction, Start + Later, shown.Entry, shown.Clip), (seen.Weak, seen.Exhausting, seen.Reaction!.Value, seen.ReactionStart, seen.Entry, seen.Clip));
        Assert.Equal(1, seen.Heading.Y, 0.01);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_character_pushed_or_killed_in_a_ram_leaves_its_node(bool reacting)
    {
        NodeLayout layout = Step(NodeLayout.Initial, 0, RollNodeStep.Start, s_ram);
        layout = Step(layout, 1, RollNodeStep.Rolling, reacting ? s_hit : s_ram);
        Assert.Equal((layout.RollSlot, CharacterGraphTransitionKind.RamToDeath), layout.LeftNode);

        KnockbackNode push = new(CharacterGraphLayout.IdBias + 409, 0.5, new Push(ForceMagnitude.Medium, new Vector3D(0, 1, 0)));
        NodeLayout pushed = layout.NextKnockback(Start + 2, push);
        Assert.Equal(CharacterGraphTransitionKind.RamToKnockback, pushed.Knockback!.Value.EntryKind);
        ObservedNodes.AllHaveValues([ObservedNodes.With(pushed)]);
        for (uint tick = 3; tick <= 2 + KnockbackParameters.EntryTicks; tick++)
        {
            pushed = pushed.NextKnockback(Start + tick, null);
        }

        Assert.Null(pushed.Ram);
        Assert.Equal([PawnKnockbackState.DescriptorId], Nodes(pushed));
    }

    private static NodeLayout Step(NodeLayout layout, uint tick, RollNodeStep step, RamState ram)
    {
        NodeLayout next = layout.Next(Start + tick, null, 0, step, rammed: ram);
        ObservedNodes.AllHaveValues([ObservedNodes.With(next)]);
        return next;
    }

    // The movement nodes a layout shows, without transitions and clips.
    private static IEnumerable<int> Nodes(NodeLayout layout) => ObservedNodes.Seen(ObservedNodes.With(layout)).Values.Select(slot => slot.DescriptorId ?? 0)
        .Where(descriptor => descriptor is PawnRamState.DescriptorId or PawnGroundNodeState.DescriptorId or PawnKnockbackState.DescriptorId or PawnDodgeRollState.DescriptorId);
}
