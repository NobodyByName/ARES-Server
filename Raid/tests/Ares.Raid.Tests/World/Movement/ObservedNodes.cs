using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>Checks the nodes other players see a character in.</summary>
internal static class ObservedNodes
{
    /// <summary>Every tick shows other players an active node with values, and transitions between nodes with values.</summary>
    /// <param name="states">The character's states.</param>
    public static void AllHaveValues(IEnumerable<CharacterState> states) =>
        Assert.All(states, state => Assert.Empty(Missing(state with { Nodes = state.Nodes.Observed })));

    /// <summary>The slots a frame of the state names as active or blending although they hold no node.</summary>
    /// <param name="state">The character's state.</param>
    /// <returns>The slots.</returns>
    public static IReadOnlyList<int> Missing(CharacterState state)
    {
        IReadOnlyDictionary<int, PendulumSlot> frame = PawnBlackboardFrames.State(TestGameData.Data, 1000, new PawnMotion(new Vector3D(0, 0, 0), Character: state), 0);
        IEnumerable<ulong> blending = frame.Values.Where(slot => slot.DescriptorId == PawnTransitionState.DescriptorId)
            .SelectMany(slot => new[] { Field(slot, PawnTransitionState.FromSlotField), Field(slot, PawnTransitionState.ToSlotField) });
        return [.. blending.Append(Field(frame[PawnBlackboard.MovementStateSlot], PawnBlackboard.ActiveNodeSlotField)).Select(slot => (int)slot)
            .Where(slot => !frame.TryGetValue(slot, out PendulumSlot? node) || node.DescriptorId is null).Distinct()];
    }

    private static ulong Field(PendulumSlot slot, int field) =>
        PendulumCodec.Integer(PendulumRegistry.Descriptors[slot.DescriptorId!.Value].Fields[field], slot.Value);
}
