using Ares.Common.GameData;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Movement;

/// <summary>The values of the heavy landing's node variables in a pawn frame.</summary>
internal static class HeavyLandingNodeValues
{
    private static readonly PendulumQuaternionField s_clipOrientation =
        (PendulumQuaternionField)PendulumRegistry.Descriptors[PawnHeavyLandingState.ClipDescriptorId].Fields[PawnHeavyLandingState.ClipOrientationField];

    /// <summary>
    /// The variable of a heavy landing's node slot: the transition into or out of the landing, the landing node or its
    /// clip node.
    /// </summary>
    /// <param name="layout">The node layout.</param>
    /// <param name="node">The node slot.</param>
    /// <param name="slot">The slot as the client numbers it.</param>
    /// <param name="position">The page of its variable.</param>
    /// <param name="nodeSlots">How the client numbers the node slots.</param>
    /// <param name="graph">The character graph's node ids.</param>
    /// <returns>The variable, or null when the slot is not one of the landing's.</returns>
    public static PendulumSlot? Slot(NodeLayout layout, int node, int slot, int position, NodeSlots nodeSlots, CharacterGraph graph)
    {
        if (layout.HeavyLanding is not { } landing)
        {
            return null;
        }

        if (node == landing.Entry)
        {
            return Transition(slot, position, graph.Transition(landing.OutOfKnockback ? CharacterGraphTransitionKind.KnockbackToHeavyLanding : CharacterGraphTransitionKind.HeavyLandingEntry),
                landing.Start, nodeSlots.Slot(landing.EntryFrom), nodeSlots.Slot(landing.Node));
        }

        if (node == landing.Exit)
        {
            return Transition(slot, position, graph.Transition(landing.QuickExit ? CharacterGraphTransitionKind.HeavyLandingQuickExit : CharacterGraphTransitionKind.HeavyLandingFinishedExit),
                landing.ExitStart, nodeSlots.Slot(landing.Node), nodeSlots.Slot(landing.ExitTo));
        }

        if (node == landing.Node)
        {
            List<PendulumValue> values =
            [
                new PendulumIntegerValue(PawnHeavyLandingState.UnknownField3, PawnHeavyLandingState.UnknownField3Value),
                new PendulumIntegerValue(PawnHeavyLandingState.StartTimeField, PawnSlideState.TimeBias + ((ulong)landing.Start * PawnBlackboard.TimePerTick)),
                new PendulumIntegerValue(PawnHeavyLandingState.FlagsField, (landing.Landing.Recovery ? PawnHeavyLandingState.RecoveryRollFlag : 0)
                    | (landing.Landing.KilledByFall ? PawnHeavyLandingState.KilledByFallFlag : 0)),
                new PendulumIntegerValue(PawnHeavyLandingState.ClipSlotField, (ulong)nodeSlots.Slot(landing.Clip)),
            ];
            return new PendulumSlot(slot, position, 1, PawnHeavyLandingState.DescriptorId, PendulumCodec.Default.Value(PawnHeavyLandingState.DescriptorId, values));
        }

        if (node != landing.Clip)
        {
            return null;
        }

        List<PendulumValue> clip =
        [
            new PendulumQuaternionValue(PawnHeavyLandingState.ClipOrientationField, PendulumRotations.FromYaw(landing.Landing.Heading, s_clipOrientation)),
            new PendulumIntegerValue(PawnHeavyLandingState.ClipIdField, landing.Landing.ClipId),
            new PendulumIntegerValue(PawnHeavyLandingState.ClipSpeedScalingField, landing.Landing.Recovery || landing.Landing.KilledByFall ? 0UL : 1UL),
        ];
        return new PendulumSlot(slot, position, 1, PawnHeavyLandingState.ClipDescriptorId, PendulumCodec.Default.Value(PawnHeavyLandingState.ClipDescriptorId, clip));
    }

    // A transition variable from one node slot to another.
    private static PendulumSlot Transition(int slot, int position, ulong kind, uint start, int from, int to)
    {
        List<PendulumValue> values =
        [
            new PendulumIntegerValue(PawnTransitionState.UnknownField0, kind),
            new PendulumIntegerValue(PawnTransitionState.StartTimeField, PawnSlideState.TimeBias + ((ulong)start * PawnBlackboard.TimePerTick)),
            new PendulumIntegerValue(PawnTransitionState.FromSlotField, (ulong)from),
            new PendulumIntegerValue(PawnTransitionState.ToSlotField, (ulong)to),
        ];
        return new PendulumSlot(slot, position, 1, PawnTransitionState.DescriptorId, PendulumCodec.Default.Value(PawnTransitionState.DescriptorId, values));
    }
}
