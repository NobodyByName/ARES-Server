using Ares.Common.GameData;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Movement;

/// <summary>A zipline ride as its node variable shows it.</summary>
/// <param name="Line">The ridden line actor, as the client knows it.</param>
/// <param name="Direction">The riding direction, fixed for the whole ride.</param>
/// <param name="Start">The ride's first tick.</param>
/// <param name="Flags">The ride's flags on this tick (<see cref="PawnZiplineState.FlagsField"/>).</param>
public readonly record struct ZiplineNode(ulong Line, ZiplineTravelDirection Direction, uint Start, ulong Flags);

/// <summary>The values of the zipline ride's variables in a pawn frame: the ride's node and the transition out of it.</summary>
public static class ZiplineNodeValues
{
    /// <summary>The ride node's variable.</summary>
    /// <param name="ride">The ride.</param>
    /// <param name="slot">The slot as the client numbers it.</param>
    /// <param name="position">The page of its variable.</param>
    /// <returns>The variable.</returns>
    public static PendulumSlot Node(ZiplineNode ride, int slot, int position) =>
        new(slot, position, 1, PawnZiplineState.DescriptorId, PendulumCodec.Default.Value(PawnZiplineState.DescriptorId,
        [
            new PendulumIntegerValue(PawnZiplineState.NodeDataField, PawnZiplineState.NodeDataValue),
            new PendulumIntegerValue(PawnZiplineState.StartTimeField, Time(ride.Start)),
            new PendulumIntegerValue(PawnZiplineState.FlagsField, ride.Flags),
            new PendulumIntegerValue(PawnZiplineState.UnknownField6, PawnZiplineState.UnknownField6Value),
            new PendulumIntegerValue(PawnZiplineState.TravelDirectionField, (ulong)ride.Direction),
            new PendulumIntegerValue(PawnZiplineState.LineField, ride.Line),
        ]));

    /// <summary>The variable of the transition from the ride back to ground movement.</summary>
    /// <param name="start">The ride's last tick, which starts the transition.</param>
    /// <param name="from">Slot of the ride's variable, as the client numbers it.</param>
    /// <param name="to">Slot of the new ground node's variable, as the client numbers it.</param>
    /// <param name="slot">The transition's slot as the client numbers it.</param>
    /// <param name="position">The page of its variable.</param>
    /// <param name="graph">The character graph's node ids.</param>
    /// <returns>The variable.</returns>
    public static PendulumSlot ExitTransition(uint start, int from, int to, int slot, int position, CharacterGraph graph) =>
        new(slot, position, 1, PawnTransitionState.DescriptorId, PendulumCodec.Default.Value(PawnTransitionState.DescriptorId,
        [
            new PendulumIntegerValue(PawnTransitionState.UnknownField0, graph.Transition(CharacterGraphTransitionKind.ZiplineExit)),
            new PendulumIntegerValue(PawnTransitionState.StartTimeField, Time(start)),
            new PendulumIntegerValue(PawnTransitionState.FromSlotField, (ulong)from),
            new PendulumIntegerValue(PawnTransitionState.ToSlotField, (ulong)to),
        ]));

    private static ulong Time(uint tick) => PawnSlideState.TimeBias + ((ulong)tick * PawnBlackboard.TimePerTick);
}
