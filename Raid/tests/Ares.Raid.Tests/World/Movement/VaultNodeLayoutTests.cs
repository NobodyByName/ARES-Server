using System.Numerics;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World.Movement;

public sealed class VaultNodeLayoutTests
{
    private const uint Start = 1467;

    private static readonly VaultNode s_vault = new(CharacterGraphLayout.IdBias + 11, 180, new Vector3D(426871.4, 516785.7, -36948.2), 0.5, Over: true,
        StepUp: true, PhysicalSurfaceType.Default);

    [Fact]
    public void A_vault_that_ends_with_the_transition_into_it_takes_new_slots_for_its_exit()
    {
        // Ground node 8; the vault's first tick adds the transition into it, its node and its clip node in 12, 13, 14.
        NodeLayout started = NodeLayout.Initial.Next(Start, null, 0, vault: VaultNodeStep.Start, vaulted: s_vault);
        Assert.Equal((12, (8, 13), 13, 14, 8, 12), (started.VaultEntrySlot, started.VaultEntrySlots, started.VaultSlot, started.VaultClipSlot, started.GroundSlot,
            started.ActiveSlot));

        NodeLayout layout = Vaulting(started, 14);
        Assert.Equal((12, 8), (layout.VaultEntrySlot, layout.GroundSlot));

        // The 15th tick is the vault's last: the exit takes 15 and 16 before the transition into the vault and the old
        // ground node free 12 and 8.
        NodeLayout exit = layout.Next(Start + 15, null, 0, vault: VaultNodeStep.Exit);
        Assert.Equal((-1, 15, (13, 16), NodeTransition.VaultExit, 16, 15, 13, 14),
            (exit.VaultEntrySlot, exit.TransitionSlot, exit.TransitionSlots, exit.Transition, exit.GroundSlot, exit.ActiveSlot, exit.VaultSlot, exit.VaultClipSlot));
        Assert.True(exit.GroundAdded);

        // The vault's variables end with the transition out of it, 15 ticks later.
        layout = exit;
        for (uint tick = Start + 16; tick < Start + 30; tick++)
        {
            layout = layout.Next(tick, null, 0);
            Assert.Equal((15, 13), (layout.TransitionSlot, layout.VaultSlot));
        }

        layout = layout.Next(Start + 30, null, 0);
        Assert.Equal((-1, -1, -1, 16, 16), (layout.TransitionSlot, layout.VaultSlot, layout.VaultClipSlot, layout.GroundSlot, layout.ActiveSlot));
        Assert.Null(layout.Vault);
    }

    [Fact]
    public void A_vault_shorter_than_the_transition_into_it_blends_that_transition_into_its_exit_and_keeps_the_ground_node_it_left()
    {
        NodeLayout layout = Vaulting(NodeLayout.Initial.Next(Start, null, 0, vault: VaultNodeStep.Start, vaulted: s_vault), 11);
        NodeLayout exit = layout.Next(Start + 12, null, 0, vault: VaultNodeStep.Exit);
        Assert.Equal((12, (8, 15), 15, (13, 16), 16, 12), (exit.VaultEntrySlot, exit.VaultEntrySlots, exit.TransitionSlot, exit.TransitionSlots, exit.GroundSlot,
            exit.ActiveSlot));

        // The ground node the vault left keeps its variable until the transition into the vault is over.
        IReadOnlyDictionary<int, PendulumSlot> slots = Frame(exit, Start + 12);
        Assert.Equal((PawnGroundNodeState.DescriptorId, PawnGroundNodeState.DescriptorId), (slots[8].DescriptorId, slots[16].DescriptorId));
        Assert.Equal((PawnTransitionState.DescriptorId, PawnTransitionState.DescriptorId), (slots[12].DescriptorId, slots[15].DescriptorId));
        IReadOnlyList<PendulumField> transition = PendulumRegistry.Descriptors[PawnTransitionState.DescriptorId].Fields;
        Assert.Equal((TestGameData.Data.Movement.Graph.Transition(CharacterGraphTransitionKind.VaultExit), 13UL, 16UL), (PendulumCodec.Integer(transition[PawnTransitionState.UnknownField0], slots[15].Value),
            PendulumCodec.Integer(transition[PawnTransitionState.FromSlotField], slots[15].Value), PendulumCodec.Integer(transition[PawnTransitionState.ToSlotField], slots[15].Value)));
        Assert.Equal(15UL, PendulumCodec.Integer(transition[PawnTransitionState.ToSlotField], slots[12].Value));

        layout = exit.Next(Start + 13, null, 0).Next(Start + 14, null, 0).Next(Start + 15, null, 0);
        Assert.Equal((-1, 16, 15), (layout.VaultEntrySlot, layout.GroundSlot, layout.ActiveSlot));
        Assert.Null(Frame(layout, Start + 15)[8].DescriptorId);
    }

    [Fact]
    public void A_vault_node_ended_without_its_exit_hands_back_through_a_transition_on_the_next_tick()
    {
        NodeLayout layout = Vaulting(NodeLayout.Initial.Next(Start, null, 0, vault: VaultNodeStep.Start, vaulted: s_vault), 20);
        NodeLayout ground = layout.Next(Start + 21, null, 0);
        // The transition into the vault and the ground node it left are over: the exit takes their slots.
        Assert.Equal((NodeTransition.VaultExit, 8, (13, 12), 12), (ground.Transition, ground.TransitionSlot, ground.TransitionSlots, ground.GroundSlot));
        Assert.False(ground.VaultRunning);
    }

    [Fact]
    public void A_simulated_vault_shows_its_clip_from_its_first_step_and_hands_back_to_one_ground_node()
    {
        // A floor and a wall 115 high across the way; the character walks at it and asks for the vault.
        const uint First = 30;
        const uint Request = First + 12;
        CollisionWorld world = ScriptedClient.World((new Vector3D(0, 0, -10), new Vector3(4000, 4000, 10)), (new Vector3D(100, 0, 57.5), new Vector3(10, 500, 57.5f)));
        Dictionary<uint, CharacterState> states = ReferenceRun.Run(world, new Vector3D(-100, 0, 0), First + 2, Request + 60, frame => ReferenceRun.Input(frame,
            Input(frame), Input(frame - 1)));
        uint start = states.Keys.Order().First(frame => states[frame].Vault is not null);
        uint last = states.Keys.Order().First(frame => states[frame].VaultFinished);
        NodeLayout entered = states[start].Nodes;
        VaultState vault = states[start].Vault!.Value;
        VaultDefinitionSet set = TestGameData.Data.Movement.Vaults(armed: false, exhausted: false);
        Assert.Equal((start, TestGameData.Data.Movement.VaultClipId(set, vault.Clip), vault.Kind == VaultKind.Over),
            (entered.VaultStart, entered.Vault!.Value.ClipId, entered.Vault.Value.Over));
        Assert.Equal(entered.VaultEntrySlot, entered.ActiveSlot);
        Assert.All(states.Where(pair => pair.Key > start && pair.Key < last), pair => Assert.True(pair.Value.Nodes.VaultRunning));
        Assert.Equal(NodeTransition.VaultExit, states[last].Nodes.Transition);
        NodeLayout after = states[last + PawnTransitionState.Ticks].Nodes;
        Assert.Equal((-1, -1, -1, after.GroundSlot), (after.VaultSlot, after.VaultEntrySlot, after.TransitionSlot, after.ActiveSlot));
        return;

        static ScriptedFrame Input(uint frame) => new(default, frame >= First + 2 ? (sbyte)126 : (sbyte)0,
            Claims: frame == Request ? 1UL << VaultParameters.RequestBit : 0);
    }

    [Fact]
    public void The_vault_variables_hold_its_clip_placement_and_start_and_reach_other_players_whole()
    {
        NodeLayout layout = NodeLayout.Initial.Next(Start, null, 0, vault: VaultNodeStep.Start, vaulted: s_vault);
        IReadOnlyDictionary<int, PendulumSlot> slots = Frame(layout, Start);

        // Other clients decode the same variables.
        BitWriter writer = new();
        PawnBlackboardFrames.Write(writer, slots, new Dictionary<int, PendulumSlot>(), PendulumCodec.Others);
        Dictionary<int, PendulumSlot> seen = PendulumCodec.Others.ReadFrame(new BitReader(writer.ToArray(), writer.Length), new Dictionary<int, PendulumSlot>());
        foreach (int slot in new[] { 12, 13, 14 })
        {
            Assert.Equal(slots[slot].DescriptorId, seen[slot].DescriptorId);
            Assert.Equal(slots[slot].Value, seen[slot].Value);
        }

        IReadOnlyList<PendulumField> transition = PendulumRegistry.Descriptors[PawnTransitionState.DescriptorId].Fields;
        Assert.Equal((TestGameData.Data.Movement.Graph.Transition(CharacterGraphTransitionKind.VaultEntry), PawnSlideState.TimeBias + ((ulong)Start * PawnBlackboard.TimePerTick), 8UL, 13UL),
            (PendulumCodec.Integer(transition[PawnTransitionState.UnknownField0], seen[12].Value), PendulumCodec.Integer(transition[PawnTransitionState.StartTimeField], seen[12].Value),
                PendulumCodec.Integer(transition[PawnTransitionState.FromSlotField], seen[12].Value), PendulumCodec.Integer(transition[PawnTransitionState.ToSlotField], seen[12].Value)));

        IReadOnlyList<PendulumField> node = PendulumRegistry.Descriptors[PawnVaultState.DescriptorId].Fields;
        Assert.Equal((PawnVaultState.DescriptorId, PawnVaultState.UnknownField7Value, PawnSlideState.TimeBias + ((ulong)Start * PawnBlackboard.TimePerTick),
                PawnVaultState.OverFlag | PawnVaultState.StepUpFlag, 14UL),
            (seen[13].DescriptorId, PendulumCodec.Integer(node[PawnVaultState.UnknownField7], seen[13].Value),
                PendulumCodec.Integer(node[PawnVaultState.StartTimeField], seen[13].Value), PendulumCodec.Integer(node[PawnVaultState.FlagsField], seen[13].Value),
                PendulumCodec.Integer(node[PawnVaultState.ClipSlotField], seen[13].Value)));
        PendulumQuaternionField orientation = (PendulumQuaternionField)node[PawnVaultState.OrientationField];
        Assert.InRange(PendulumRotations.Yaw(PendulumCodec.Quaternion(orientation, seen[13].Value), orientation), 0.49, 0.51);

        IReadOnlyList<PendulumField> clip = PendulumRegistry.Descriptors[PawnVaultState.ClipDescriptorId].Fields;
        Assert.Equal((PawnVaultState.ClipDescriptorId, s_vault.ClipId, 2046UL + 180, PawnVaultState.ClipUnknownField13Value),
            (seen[14].DescriptorId, PendulumCodec.Integer(clip[PawnVaultState.ClipIdField], seen[14].Value),
                PendulumCodec.Integer(clip[PawnVaultState.ClipTimeOffsetField], seen[14].Value), PendulumCodec.Integer(clip[PawnVaultState.ClipUnknownField13], seen[14].Value)));

        // The node and its clip node both hold the placement; a frame reads back as the same layout.
        NodeLayout read = NodeLayout.From(seen, Start, TestGameData.Data.Movement.Graph);
        Assert.Equal((12, (8, 13), 13, 14, Start, 12), (read.VaultEntrySlot, read.VaultEntrySlots, read.VaultSlot, read.VaultClipSlot, read.VaultStart, read.ActiveSlot));
        VaultNode back = Assert.NotNull(read.Vault);
        Assert.Equal((s_vault.ClipId, s_vault.TimeOffset, true, true), (back.ClipId, back.TimeOffset, back.Over, back.StepUp));
        Assert.True(Distance(s_vault.Location, back.Location) < 0.1);
        Assert.True(Distance(s_vault.Location, VaultNodeLocation(clip, seen[14].Value)) < 0.1);
    }

    [Theory]
    // Clip ids the official server sent, with the clip each vault played (set, table row, kind). The current build
    // shortened the armed exhausted list and reordered the unarmed one: the unarmed ids marked "derived" follow from
    // the extracted sets.
    [InlineData(true, "fallCatch", "350", 0, false, 4)]
    [InlineData(true, "fallCatch", "350", 0, true, 5)]
    [InlineData(true, "ground", "StepUp", 0, true, 11)]
    [InlineData(false, "fallCatch", "50", 0, false, 42)]
    [InlineData(false, "inAir", "0", 0, false, 48)] // derived
    [InlineData(false, "inAir", "175", 0, true, 51)] // derived
    [InlineData(false, "ground", "100", 1, false, 60)] // derived
    [InlineData(false, "ground", "300,0", 0, false, 66)] // derived
    public void Vault_clip_ids_number_the_sets_animation_lists_armed_then_armed_exhausted_then_unarmed(bool armed, string table, string row, int speedIndex, bool over,
        int offset)
    {
        VaultDefinitionSet set = TestGameData.Data.Movement.Vaults(armed, exhausted: false);
        IReadOnlyList<VaultHeightDefinition> rows = table switch
        {
            "fallCatch" => set.FallCatch,
            "inAir" => set.InAir,
            _ => set.Ground,
        };
        VaultSpeedDefinition speed = rows.Single(candidate => candidate.Name == row).Speeds[speedIndex];
        Assert.Equal(TestGameData.Data.Movement.Graph.FirstClip(CharacterGraphClips.Vault) + (ulong)offset, TestGameData.Data.Movement.VaultClipId(set, over ? speed.Over : speed.Onto));
    }

    private static NodeLayout Vaulting(NodeLayout layout, int ticks)
    {
        for (uint tick = 1; tick <= ticks; tick++)
        {
            layout = layout.Next(Start + tick, null, 0, vault: VaultNodeStep.Vaulting);
        }

        return layout;
    }

    private static IReadOnlyDictionary<int, PendulumSlot> Frame(NodeLayout layout, uint tick) =>
        PawnBlackboardFrames.State(TestGameData.Data, tick, new PawnMotion(s_vault.Location, Character: new CharacterState(tick, s_vault.Location, false) { Nodes = layout }), 0);

    private static Vector3D VaultNodeLocation(IReadOnlyList<PendulumField> clip, byte[] value)
    {
        return new Vector3D(World(PawnVaultState.ClipLocationXField), World(PawnVaultState.ClipLocationXField + 1), World(PawnVaultState.ClipLocationXField + 2));

        double World(int field) => (PendulumCodec.Integer(clip[field], value) * 2 * PawnBlackboard.PositionRange / ((1 << 24) - 1.0)) - PawnBlackboard.PositionRange;
    }

    private static double Distance(Vector3D a, Vector3D b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2) + Math.Pow(a.Z - b.Z, 2));
}
