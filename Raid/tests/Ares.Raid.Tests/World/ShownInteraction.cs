using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World;

/// <summary>The interactor fields a watching client animates another character's interaction from.</summary>
internal readonly record struct ShownInteractor(LastInteractionEvent Event, ulong Current, ulong Sequence, ulong Animation, ulong RequestedAt, ulong StartedAt,
    bool Tagged)
{
    /// <summary>A character's interactor state and whether it holds the interaction tags, as another client decodes them.</summary>
    public static ShownInteractor Interactor(Dictionary<int, PendulumSlot> state)
    {
        PendulumSlot interactor = state[PawnBlackboard.InteractorSlot];
        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[interactor.DescriptorId!.Value].Fields;
        PendulumSlot graph = state[PawnBlackboard.GraphStateSlot];
        IReadOnlyList<PendulumField> graphFields = PendulumRegistry.Descriptors[graph.DescriptorId!.Value].Fields;
        GraphStateFlags tags = TestGameData.Data.Names.GraphFlags;
        bool tagged = (PendulumCodec.Integer(graphFields[PawnBlackboard.GraphTagsField], graph.Value) & tags.InteractionTags) == tags.InteractionTags
            && (PendulumCodec.Integer(graphFields[PawnBlackboard.GraphUpperTagsField], graph.Value) & tags.InteractionUpperTags) == tags.InteractionUpperTags;
        return new ShownInteractor((LastInteractionEvent)Field(PawnBlackboard.LastInteractionEventField), Field(PawnBlackboard.CurrentInteractionField),
            Field(PawnBlackboard.InteractionSequenceField), Field(PawnBlackboard.InteractionAnimationField), Field(PawnBlackboard.InteractionRequestedTimeField),
            Field(PawnBlackboard.InteractionStartedTimeField), tagged);

        ulong Field(int index) => PendulumCodec.Integer(fields[index], interactor.Value);
    }
}

/// <summary>
/// The interact node a watching client plays another character's root-motion interaction in: the container it names
/// (or NoContainer), its unknown field 8, the interaction, its clips' ids, the kinds of transition laid out with it, and
/// whether the character holds the node's tags.
/// </summary>
internal readonly record struct ShownInteractNode(ulong? Container, ulong Unknown8, ulong Interaction, ulong[] Clips, ulong[] Transitions, bool Tagged)
{
    /// <summary>The interact node a client decodes from a character's state (no container while none is laid out).</summary>
    public static ShownInteractNode ShownNode(Dictionary<int, PendulumSlot> state)
    {
        IReadOnlyList<PendulumField> transitionFields = PendulumRegistry.Descriptors[PawnTransitionState.DescriptorId].Fields;
        ulong[] transitions = [.. state.Values.Where(slot => slot.DescriptorId == PawnTransitionState.DescriptorId)
            .Select(slot => PendulumCodec.Integer(transitionFields[PawnTransitionState.UnknownField0], slot.Value))];
        if (state.Values.FirstOrDefault(slot => slot.DescriptorId == PawnInteractNodeState.DescriptorId) is not { } node)
        {
            return new ShownInteractNode(null, 0, 0, [], transitions, false);
        }

        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[PawnInteractNodeState.DescriptorId].Fields;
        IReadOnlyList<PendulumField> clipFields = PendulumRegistry.Descriptors[PawnInteractNodeState.ClipDescriptorId].Fields;
        PendulumSlot graph = state[PawnBlackboard.GraphStateSlot];
        ulong tags = TestGameData.Data.Names.GraphFlags.InteractionRootMotionNodeTags & ~TestGameData.Tags.AbilityBlockEquipItemPendulumMove.Mask;
        return new ShownInteractNode(PendulumCodec.Integer(fields[PawnInteractNodeState.ContainerField], node.Value),
            PendulumCodec.Integer(fields[PawnInteractNodeState.UnknownField8], node.Value), PendulumCodec.Integer(fields[PawnInteractNodeState.InteractionField], node.Value),
            [.. state.Values.Where(slot => slot.DescriptorId == PawnInteractNodeState.ClipDescriptorId)
                .Select(slot => PendulumCodec.Integer(clipFields[PawnInteractNodeState.ClipIdField], slot.Value))],
            transitions, (PendulumCodec.Integer(PendulumRegistry.Descriptors[graph.DescriptorId!.Value].Fields[PawnBlackboard.GraphTagsField], graph.Value) & tags) == tags);
    }
}
