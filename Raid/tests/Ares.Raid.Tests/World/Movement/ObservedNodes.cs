using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>Checks the nodes other players see a character in.</summary>
internal static class ObservedNodes
{
    private const uint Tick = 1000;

    /// <summary>
    /// Every tick shows an active node with values, transitions between nodes with values, and a chain of transitions from
    /// the active one that ends at a node. A ram's node may hold one more, into its reaction.
    /// </summary>
    /// <param name="states">The character's states.</param>
    public static void AllHaveValues(IEnumerable<CharacterState> states)
    {
        // Skips the test without game data: skipped inside of the loop, it would count as failed.
        _ = TestGameData.Data;
        Assert.All(states, HasValues);
    }

    private static void HasValues(CharacterState state)
    {
        Dictionary<int, PendulumSlot> frame = Seen(state);
        IEnumerable<ulong> blending = frame.Values.Where(slot => slot.DescriptorId == PawnTransitionState.DescriptorId)
            .SelectMany(slot => new[] { Field(slot, PawnTransitionState.FromSlotField), Field(slot, PawnTransitionState.ToSlotField) });
        int active = (int)Field(frame[PawnBlackboard.MovementStateSlot], PawnBlackboard.ActiveNodeSlotField);
        Assert.All(blending.Append((ulong)active), slot => Assert.NotNull(frame.GetValueOrDefault((int)slot)?.DescriptorId));
        int transitions = frame.Values.Count(slot => slot.DescriptorId == PawnTransitionState.DescriptorId);
        for (; frame[active].DescriptorId == PawnTransitionState.DescriptorId; transitions--)
        {
            Assert.True(transitions > 0, "The transitions blend in a circle.");
            active = (int)Field(frame[active], PawnTransitionState.ToSlotField);
        }

        int inside = frame.Values.Count(slot => slot.DescriptorId == PawnRamState.DescriptorId
            && frame[(int)Field(slot, PawnRamState.ClipSlotField)].DescriptorId == PawnTransitionState.DescriptorId);
        Assert.Equal(inside, transitions);
    }

    /// <summary>A character at rest with a node layout.</summary>
    /// <param name="layout">The layout.</param>
    /// <returns>The character's state.</returns>
    public static CharacterState With(NodeLayout layout) => new(Tick, default, false) { Nodes = layout };

    /// <summary>The frame of a state as another client decodes it.</summary>
    /// <param name="state">The character's state.</param>
    /// <returns>The slots by index.</returns>
    public static Dictionary<int, PendulumSlot> Seen(CharacterState state)
    {
        BitWriter writer = new();
        PawnBlackboardFrames.Write(writer, PawnBlackboardFrames.State(TestGameData.Data, Tick, new PawnMotion(new Vector3D(0, 0, 0), Character: state), 0),
            new Dictionary<int, PendulumSlot>(), PendulumCodec.Others);
        return PendulumCodec.Others.ReadFrame(new BitReader(writer.ToArray(), writer.Length), new Dictionary<int, PendulumSlot>());
    }

    /// <summary>The only variable of a kind in a frame.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="descriptor">The kind's descriptor.</param>
    /// <returns>The variable.</returns>
    public static PendulumSlot Only(Dictionary<int, PendulumSlot> frame, int descriptor) => Assert.Single(frame.Values, slot => slot.DescriptorId == descriptor);

    /// <summary>The kinds of the transitions in a frame.</summary>
    /// <param name="frame">The frame.</param>
    /// <returns>The stored ids.</returns>
    public static IEnumerable<ulong> Transitions(Dictionary<int, PendulumSlot> frame) =>
        frame.Values.Where(slot => slot.DescriptorId == PawnTransitionState.DescriptorId).Select(slot => Field(slot, PawnTransitionState.UnknownField0));

    /// <summary>An integer field of a variable.</summary>
    /// <param name="slot">The variable.</param>
    /// <param name="field">The field.</param>
    /// <returns>Its stored value.</returns>
    public static ulong Field(PendulumSlot slot, int field) =>
        PendulumCodec.Integer(PendulumRegistry.Descriptors[slot.DescriptorId!.Value].Fields[field], slot.Value);

    /// <summary>Three fields of a variable that hold a vector.</summary>
    /// <param name="slot">The variable.</param>
    /// <param name="field">The X field.</param>
    /// <param name="range">What the fields span either way from zero; without a scale of their own, that of a slide's velocity.</param>
    /// <returns>The vector.</returns>
    public static Vector3D Vector(PendulumSlot slot, int field, double range = PawnSlideState.InitialDirectionRange)
    {
        return new Vector3D(Component(0), Component(1), Component(2));

        double Component(int axis)
        {
            uint maximum = ((PendulumScalarField)PendulumRegistry.Descriptors[slot.DescriptorId!.Value].Fields[field + axis]).Maximum;
            return (Field(slot, field + axis) * 2 * range / (maximum - 1.0)) - range;
        }
    }
}
