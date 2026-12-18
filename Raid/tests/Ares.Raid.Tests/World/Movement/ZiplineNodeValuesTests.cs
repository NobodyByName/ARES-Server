using Ares.Common.GameData;
using Ares.Raid.World.Movement;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World.Movement;

public sealed class ZiplineNodeValuesTests
{
    private static readonly IReadOnlyList<PendulumField> s_node = PendulumRegistry.Descriptors[PawnZiplineState.DescriptorId].Fields;

    private static readonly IReadOnlyList<PendulumField> s_transition = PendulumRegistry.Descriptors[PawnTransitionState.DescriptorId].Fields;

    [Fact]
    public void The_ride_node_holds_its_start_flags_direction_and_line()
    {
        // A ride up a line from its bottom, on its catch-phase tick (fall damage allowed).
        PendulumSlot slot = ZiplineNodeValues.Node(new ZiplineNode(2205, ZiplineTravelDirection.Away, 15107, PawnZiplineState.AllowFallDamageFlag), 13, 40);

        Assert.Equal((13, 40, PawnZiplineState.DescriptorId), (slot.Slot, slot.Position, slot.DescriptorId));
        Assert.Equal(
            [8388608UL, 8388608, 8388608, 2147483654, 2147785788, 16, 254, 1, 2205],
            Enumerable.Range(0, s_node.Count).Select(field => PendulumCodec.Integer(s_node[field], slot.Value)));
    }

    [Fact]
    public void A_ride_down_while_letting_go_has_the_detach_flags()
    {
        PendulumSlot slot = ZiplineNodeValues.Node(
            new ZiplineNode(2205, ZiplineTravelDirection.Home, 13318, PawnZiplineState.ShouldDetachFlag | PawnZiplineState.HasStartedDetachingFlag), 13, 40);

        Assert.Equal((6UL, 2UL), (PendulumCodec.Integer(s_node[PawnZiplineState.FlagsField], slot.Value), PendulumCodec.Integer(s_node[PawnZiplineState.TravelDirectionField], slot.Value)));
        Assert.Equal(2147750008UL, PendulumCodec.Integer(s_node[PawnZiplineState.StartTimeField], slot.Value));
    }

    [Fact]
    public void The_exit_transition_blends_from_the_ride_into_the_new_ground_node()
    {
        CharacterGraph graph = TestGameData.Data.Movement.Graph;
        PendulumSlot slot = ZiplineNodeValues.ExitTransition(15384, 13, 15, 14, 41, graph);

        Assert.Equal((14, 41, PawnTransitionState.DescriptorId), (slot.Slot, slot.Position, slot.DescriptorId));
        Assert.Equal(
            [graph.Transition(CharacterGraphTransitionKind.ZiplineExit), 2147791328, 13, 15],
            Enumerable.Range(0, s_transition.Count).Select(field => PendulumCodec.Integer(s_transition[field], slot.Value)));
    }
}
