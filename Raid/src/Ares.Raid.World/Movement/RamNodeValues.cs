using Ares.Common.GameData;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Movement;

/// <summary>The values of the ram's node variables in a pawn frame.</summary>
internal static class RamNodeValues
{
    private static readonly PendulumQuaternionField s_orientation =
        (PendulumQuaternionField)PendulumRegistry.Descriptors[PawnDeathClipState.DescriptorId].Fields[PawnDeathClipState.OrientationField];

    private static readonly ulong s_noOffset =
        ((PendulumScalarField)PendulumRegistry.Descriptors[PawnDeathClipState.DescriptorId].Fields[PawnDeathClipState.ClipTimeOffsetField]).Default;

    /// <summary>The variable of a ram's node slot: its node, its own clip node, or the transition into its reaction and that one's clip node.</summary>
    /// <param name="layout">The node layout.</param>
    /// <param name="node">The node slot.</param>
    /// <param name="slot">The slot as the client numbers it.</param>
    /// <param name="position">The page of its variable.</param>
    /// <param name="nodeSlots">How the client numbers the node slots.</param>
    /// <param name="graph">The character graph's node ids.</param>
    /// <returns>The variable, or null when the slot is not one of the ram's.</returns>
    public static PendulumSlot? Slot(NodeLayout layout, int node, int slot, int position, NodeSlots nodeSlots, CharacterGraph graph)
    {
        if (layout.Ram is not { } ram || node < 0)
        {
            return null;
        }

        // Times inside the node count from its start.
        ulong since = ram.Reaction is null ? 0 : (ulong)(ram.ReactionStart - layout.RollStart) * PawnBlackboard.TimePerTick;
        if (node == layout.RollClipSlot)
        {
            return Clip(graph.FirstClip(CharacterGraphClips.Ram), 0);
        }

        if (node == ram.Clip && ram.Reaction is { } reaction)
        {
            return Clip(graph.RamReactionClip(reaction), since);
        }

        if (node == ram.Entry)
        {
            return Variable(PawnTransitionState.DescriptorId,
            [
                new PendulumIntegerValue(PawnTransitionState.UnknownField0, graph.RamReactionTransition),
                new PendulumIntegerValue(PawnTransitionState.StartTimeField, PawnSlideState.TimeBias + since),
                new PendulumIntegerValue(PawnTransitionState.FromSlotField, (ulong)nodeSlots.Slot(layout.RollClipSlot)),
                new PendulumIntegerValue(PawnTransitionState.ToSlotField, (ulong)nodeSlots.Slot(ram.Clip)),
            ]);
        }

        if (node != layout.RollSlot)
        {
            return null;
        }

        int child = ram.Entry >= 0 ? ram.Entry : ram.Clip >= 0 ? ram.Clip : layout.RollClipSlot;
        List<PendulumValue> values =
        [
            new PendulumIntegerValue(PawnRamState.NodeIdField, PawnRamState.NodeId),
            new PendulumIntegerValue(PawnRamState.StartTimeField, PawnSlideState.TimeBias + ((ulong)layout.RollStart * PawnBlackboard.TimePerTick)),
            new PendulumIntegerValue(PawnRamState.FlagsField, (ram.Reaction is null ? 0 : PawnRamState.ReactingFlag)
                | (ram.Weak ? PawnRamState.WeakFlag : 0) | (ram.Exhausting ? PawnRamState.ExhaustingFlag : 0)),
            new PendulumIntegerValue(PawnRamState.ClipSlotField, (ulong)nodeSlots.Slot(child)),
        ];
        if (ram.Reaction is RamReaction.Success)
        {
            values.Add(new PendulumIntegerValue(PawnRamState.ImpactTimeField, PawnSlideState.TimeBias + since));
        }

        return Variable(PawnRamState.DescriptorId, values);

        PendulumSlot Clip(ulong id, ulong after)
        {
            List<PendulumValue> clip =
            [
                new PendulumQuaternionValue(PawnDeathClipState.OrientationField, PendulumRotations.FromYaw(Math.Atan2(ram.Heading.Y, ram.Heading.X), s_orientation)),
                new PendulumIntegerValue(PawnDeathClipState.ClipIdField, id),
            ];
            if (after > 0)
            {
                clip.Add(new PendulumIntegerValue(PawnDeathClipState.ClipTimeOffsetField, s_noOffset - Math.Min(after, s_noOffset)));
            }

            return Variable(PawnDeathClipState.DescriptorId, clip);
        }

        PendulumSlot Variable(int descriptor, List<PendulumValue> variable) => new(slot, position, 1, descriptor, PendulumCodec.Default.Value(descriptor, variable));
    }
}
