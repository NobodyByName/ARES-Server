using Ares.Common.GameData;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Movement;

/// <summary>The values of the knockback's node variables in a pawn frame.</summary>
internal static class KnockbackNodeValues
{
    private static readonly PendulumQuaternionField s_direction =
        (PendulumQuaternionField)PendulumRegistry.Descriptors[PawnKnockbackState.DescriptorId].Fields[PawnKnockbackState.DirectionField];

    private static readonly PendulumQuaternionField s_clipOrientation =
        (PendulumQuaternionField)PendulumRegistry.Descriptors[PawnDeathClipState.DescriptorId].Fields[PawnDeathClipState.OrientationField];

    /// <summary>How the node holds the speed of a throw.</summary>
    public static PendulumRange CustomSpeed { get; } = new(0, KnockbackParameters.CustomSpeedMaximum, KnockbackParameters.CustomSpeedBits);

    /// <summary>
    /// The variable of a knockback's node slot: the transition into or out of it, the knockback node or its clip node.
    /// </summary>
    /// <param name="layout">The node layout.</param>
    /// <param name="node">The node slot.</param>
    /// <param name="slot">The slot as the client numbers it.</param>
    /// <param name="position">The page of its variable.</param>
    /// <param name="nodeSlots">How the client numbers the node slots.</param>
    /// <param name="graph">The character graph's node ids.</param>
    /// <returns>The variable, or null when the slot is not one of the knockback's.</returns>
    public static PendulumSlot? Slot(NodeLayout layout, int node, int slot, int position, NodeSlots nodeSlots, CharacterGraph graph)
    {
        if (layout.Knockback is not { } knockback)
        {
            return null;
        }

        if (node == knockback.Entry)
        {
            return Transition(knockback.EntryKind, knockback.Start, knockback.EntryFrom, knockback.Node);
        }

        if (node == knockback.Exit)
        {
            return Transition(CharacterGraphTransitionKind.KnockbackExit, knockback.ExitStart, knockback.Node, knockback.ExitTo);
        }

        if (node == knockback.Clip)
        {
            return Variable(PawnDeathClipState.DescriptorId,
            [
                new PendulumQuaternionValue(PawnDeathClipState.OrientationField, PendulumRotations.FromYaw(knockback.Knockback.Heading, s_clipOrientation)),
                new PendulumIntegerValue(PawnDeathClipState.ClipIdField, knockback.Knockback.ClipId),
            ]);
        }

        Push push = knockback.Knockback.Push;
        return node != knockback.Node
            ? null
            : Variable(PawnKnockbackState.DescriptorId,
            [
                new PendulumQuaternionValue(PawnKnockbackState.DirectionField, PendulumRotations.FromDirection(push.Direction.X, push.Direction.Y, push.Direction.Z, s_direction)),
                new PendulumIntegerValue(PawnKnockbackState.NodeIdField, PawnKnockbackState.NodeId),
                new PendulumIntegerValue(PawnKnockbackState.StartTimeField, Time(knockback.Start)),
                push.Throws
                    ? new PendulumIntegerValue(PawnKnockbackState.CustomSpeedField, CustomSpeed.Quantize(push.Speed))
                    : new PendulumIntegerValue(PawnKnockbackState.ClipSlotField, (ulong)nodeSlots.Slot(knockback.Clip)),
                new PendulumIntegerValue(PawnKnockbackState.StrengthField, (ulong)push.Strength),
            ]);

        PendulumSlot Transition(CharacterGraphTransitionKind kind, uint start, int from, int to) => Variable(PawnTransitionState.DescriptorId,
        [
            new PendulumIntegerValue(PawnTransitionState.UnknownField0, graph.Transition(kind)),
            new PendulumIntegerValue(PawnTransitionState.StartTimeField, Time(start)),
            new PendulumIntegerValue(PawnTransitionState.FromSlotField, (ulong)nodeSlots.Slot(from)),
            new PendulumIntegerValue(PawnTransitionState.ToSlotField, (ulong)nodeSlots.Slot(to)),
        ]);

        PendulumSlot Variable(int descriptor, List<PendulumValue> values) => new(slot, position, 1, descriptor, PendulumCodec.Default.Value(descriptor, values));
    }

    private static ulong Time(uint tick) => PawnSlideState.TimeBias + ((ulong)tick * PawnBlackboard.TimePerTick);
}
