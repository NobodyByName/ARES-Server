using Ares.Common.GameData;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Movement;

/// <summary>The values of the death and downed nodes' variables in a pawn frame.</summary>
internal static class DeathNodeValues
{
    private static readonly PendulumQuaternionField s_clipOrientation =
        (PendulumQuaternionField)PendulumRegistry.Descriptors[PawnDeathClipState.DescriptorId].Fields[PawnDeathClipState.OrientationField];

    /// <summary>
    /// The variable of a death or downed node slot: their transitions, the death node and its clip node, the downed node
    /// and its temporary variable.
    /// </summary>
    /// <param name="character">The character state.</param>
    /// <param name="node">The node slot.</param>
    /// <param name="slot">The slot as the client numbers it.</param>
    /// <param name="position">The page of its variable.</param>
    /// <param name="nodeSlots">How the client numbers the node slots.</param>
    /// <param name="graph">The character graph's node ids.</param>
    /// <returns>The variable, or null when the slot is not one of theirs.</returns>
    public static PendulumSlot? Slot(CharacterState character, int node, int slot, int position, NodeSlots nodeSlots, CharacterGraph graph)
    {
        if (character.Nodes.Death is not { } death)
        {
            return null;
        }

        if (death.Transition is { } transition && node == transition.Slot)
        {
            List<PendulumValue> values =
            [
                new PendulumIntegerValue(PawnTransitionState.UnknownField0, graph.Transition(transition.Kind)),
                new PendulumIntegerValue(PawnTransitionState.StartTimeField, Time(transition.Start)),
                new PendulumIntegerValue(PawnTransitionState.FromSlotField, (ulong)nodeSlots.Slot(transition.From)),
                new PendulumIntegerValue(PawnTransitionState.ToSlotField, (ulong)nodeSlots.Slot(transition.To)),
            ];
            return new PendulumSlot(slot, position, 1, PawnTransitionState.DescriptorId, PendulumCodec.Default.Value(PawnTransitionState.DescriptorId, values));
        }

        if (node == death.Node)
        {
            List<PendulumValue> values =
            [
                new PendulumIntegerValue(PawnDeathNodeState.SteeringAngleField, death.Death.SteeringAngle),
                new PendulumIntegerValue(PawnDeathNodeState.NodeIdField, PawnDeathNodeState.NodeId),
                new PendulumIntegerValue(PawnDeathNodeState.StartTimeField, Time(death.NodeStart)),
                new PendulumIntegerValue(PawnDeathNodeState.ClipSlotField, (ulong)nodeSlots.Slot(death.Clip)),
            ];
            return new PendulumSlot(slot, position, 1, PawnDeathNodeState.DescriptorId, PendulumCodec.Default.Value(PawnDeathNodeState.DescriptorId, values));
        }

        if (node == death.Clip)
        {
            List<PendulumValue> values = [new PendulumQuaternionValue(PawnDeathClipState.OrientationField, PendulumRotations.FromYaw(death.Death.Heading, s_clipOrientation))];
            if (death.Death.ClipId != 0)
            {
                values.Add(new PendulumIntegerValue(PawnDeathClipState.ClipIdField, death.Death.ClipId));
            }

            return new PendulumSlot(slot, position, 1, PawnDeathClipState.DescriptorId, PendulumCodec.Default.Value(PawnDeathClipState.DescriptorId, values));
        }

        if (node == death.Downed)
        {
            // The crawl writes its slope scalar and maximum speed on every tick; the player input direction stays unwritten.
            DownedCharacter? down = character.Downed;
            List<PendulumValue> values =
            [
                new PendulumIntegerValue(PawnDownedNodeState.SlopeInputScalarField, PawnDownedNodeState.SlopeInput(down?.SlopeScalar ?? 1)),
                new PendulumIntegerValue(PawnDownedNodeState.CurrentMaxMoveSpeedField, PawnDownedNodeState.MaxMoveSpeed(down?.MaxSpeed ?? DownedMovementParameters.CrawlSpeed)),
                new PendulumIntegerValue(PawnDownedNodeState.NodeIdField, PawnDownedNodeState.NodeId),
                new PendulumIntegerValue(PawnDownedNodeState.StartTimeField, Time(death.DownedStart)),
                new PendulumIntegerValue(PawnDownedNodeState.ResultingInputDirectionField, (ulong)(down?.Direction ?? InputDirection.None)),
            ];
            if (down is { Node.OutOfDownedTick: > 0 })
            {
                // Counted from the node's start, unlike the start itself.
                values.Add(new PendulumIntegerValue(PawnDownedNodeState.OutOfDownedTimeField, Time((uint)down.Node.OutOfDownedTick)));
            }

            return new PendulumSlot(slot, position, 1, PawnDownedNodeState.DescriptorId, PendulumCodec.Default.Value(PawnDownedNodeState.DescriptorId, values));
        }

        if (node != death.Query)
        {
            return null;
        }

        List<PendulumValue> query = [new PendulumIntegerValue(PawnDiedAgainState.FlagsField, PawnDiedAgainState.DiedAgainFlag)];
        return new PendulumSlot(slot, position, 1, PawnDiedAgainState.DescriptorId, PendulumCodec.Default.Value(PawnDiedAgainState.DescriptorId, query));
    }

    private static ulong Time(uint tick) => PawnSlideState.TimeBias + ((ulong)tick * PawnBlackboard.TimePerTick);
}
