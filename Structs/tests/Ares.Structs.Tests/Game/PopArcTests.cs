using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Game;

public sealed class PopArcTests
{
    private const int EntriesOffset = 8;
    private const int AimStride = 96;
    private const string Unplayed = "f7ff7f0000000000";

    private static readonly ArcBlackboard s_pop = PopArc.Class.Blackboard;

    [Fact]
    public void Its_slots_hold_the_typed_variables()
    {
        Assert.Equal(Enumerable.Range(0, 9), s_pop.InitialState.Select(variable => variable.Slot));
        Assert.Equal(ArcDamageTable.DescriptorId, Descriptor(s_pop.DamageSlot));
        Assert.Equal(ArcTurretAim.DescriptorId, Descriptor(s_pop.TurretAimSlot));
        Assert.Equal(ArcDebrisList.DescriptorId, Descriptor(s_pop.DebrisSlot));
        Assert.Equal(ArcAiState.DescriptorId, Descriptor(s_pop.AiStateSlot));
        Assert.Equal(ArcExplosions.DescriptorId, Descriptor(PopArc.ExplosionsSlot));
        Assert.Equal(ArcGroundTransform.DescriptorId, Descriptor(s_pop.TransformSlot));
        Assert.Equal(ArcAnimations.DescriptorId, Descriptor(PopArc.AnimationsSlot));
        Assert.DoesNotContain(s_pop.InitialState, variable => variable.Slot == s_pop.CombatRecordSlot);

        // Each variable starts where the one before it ends.
        Assert.All(s_pop.InitialState.Zip(s_pop.InitialState.Skip(1)), pair => Assert.Equal(pair.First.Position + pair.First.Size, pair.Second.Position));
        return;

        static int Descriptor(int slot) => Assert.Single(s_pop.InitialState, variable => variable.Slot == slot).DescriptorId;
    }

    [Fact]
    public void Its_wreck_is_the_root_piece_and_is_searched_at_the_hull()
    {
        Assert.Equal(0x8000_0000U, ArcDebrisEntry.OfPart(PopArc.RootPartId));
        Assert.Equal("C_RollBot_Pop_C_Part_Scavenge Part_3", Arcs.PartInteractionName(PopArc.Class, PopArc.HullPartKind, PopArc.HullPartId));
    }

    [Fact]
    public void A_spawned_pop_holds_the_bytes_official_sends()
    {
        Dictionary<int, PendulumSlot> spawned = Spawned();

        Assert.Equal("0300000000000000" + string.Concat(Enumerable.Repeat(Unplayed, ArcAnimations.Capacity)), Hex(spawned[PopArc.AnimationsSlot].Value));
        Assert.Equal("0000000000000000" + string.Concat(Enumerable.Repeat("0000008000000080", ArcExplosions.Capacity)), Hex(spawned[PopArc.ExplosionsSlot].Value));
        Assert.Equal("0000000000000000" + string.Concat(Enumerable.Repeat("f7ff7f000000800000000080", 10)), Hex(spawned[5].Value));
    }

    [Fact]
    public void A_spawn_frame_reads_back_from_the_wire()
    {
        Dictionary<int, PendulumSlot> spawned = Spawned();
        PendulumCodec codec = PendulumCodec.Others;
        ArcGroundTransform transform = new(PendulumRotations.FromYaw(0.5, ArcGroundTransform.RotationField), new Vector3D(300, 0, 0), new Vector3D(0, 10, 0), new Vector3D(1000, -2000, 300), 7);
        ArcPartFacing head = new(PopArc.CenterAxisPartId, new Rotator(0, 90, 0), 30);
        Set(s_pop.TransformSlot, transform.Values());
        Set(s_pop.TurretAimSlot, ArcPartFacing.TurretAim(head, []));

        BitWriter writer = new();
        codec.WriteFrame(writer, spawned.Values, new Dictionary<int, PendulumSlot>());
        Dictionary<int, PendulumSlot> read = codec.ReadFrame(new BitReader(writer.ToArray(), writer.Length), new Dictionary<int, PendulumSlot>());

        Assert.Equal(spawned.Keys.Order(), read.Keys.Order());
        Assert.All(spawned.Values, slot => Assert.Equal(Hex(slot.Value), Hex(read[slot.Slot].Value)));
        Assert.Equal(7, ArcGroundTransform.Read(read[s_pop.TransformSlot].Value).SurfaceTrackMoverId);
        Assert.Equal(90, Assert.Single(ArcPartFacing.Read(read[s_pop.TurretAimSlot].Value)).Rotation.Yaw, 0);
        return;

        void Set(int slot, IReadOnlyList<PendulumValue> values) =>
            spawned[slot] = spawned[slot] with { Value = codec.Value(spawned[slot].DescriptorId!.Value, values) };
    }

    [Fact]
    public void A_facing_head_holds_the_bytes_official_sends()
    {
        ArcPartFacing head = new(PopArc.CenterAxisPartId, new Rotator(Angle(8388597), Angle(8388339), Angle(8390088)), 16610);

        byte[] value = Aim(head, []);

        Assert.Equal("0100000000000000", Hex(value.AsSpan(0, EntriesOffset)));
        Assert.Equal(
            "000080000000800000008000f5ff7f00f3fe7f00c8058000000080000000800000008000000080000000800000008000000200000002000000020000ffff7f00ffff7f00e24000800000000002ff01",
            Entry(value, 0));
        Assert.Equal(head, Assert.Single(ArcPartFacing.Read(value)));
    }

    [Fact]
    public void A_self_destruct_adds_the_frames_aim_after_the_head()
    {
        ArcPartFacing head = new(PopArc.CenterAxisPartId, new Rotator(Angle(8388920), Angle(8388865), Angle(8388344)), 11281);
        ArcGunAim frame = new(PopArc.FramePartId, ArcTurretAim.Tracking, default, (515, 511, 523), 11275, 15292, PopArc.Class.TurretAimKind);

        byte[] value = Aim(head, [frame]);

        Assert.Equal("0200000000000000", Hex(value.AsSpan(0, EntriesOffset)));
        Assert.Equal(
            "0000800000008000000080003801800001018000f8fe7f00000080000000800000008000000080000000800000008000000200000002000000020000ffff7f00ffff7f00112c00800000000002ff01",
            Entry(value, 0));
        Assert.Equal(
            "00008000000080000000800000008000000080000000800000008000000080000000800000008000000080000000800003020000ff0100000b020000ffff7f00ffff7f000b2c00800000000001ff0400bc3b",
            Entry(value, 1));
        Assert.Equal(head, Assert.Single(ArcPartFacing.Read(value)));
    }

    [Theory]
    [InlineData(270, -90)]
    [InlineData(-190, 170)]
    [InlineData(180, 180)]
    [InlineData(725, 5)]
    public void A_heading_is_sent_within_half_a_turn(double heading, double sent)
    {
        ArcPartFacing read = Assert.Single(ArcPartFacing.Read(Aim(new ArcPartFacing(PopArc.CenterAxisPartId, new Rotator(0, heading, 0), 0), [])));
        Assert.InRange(read.Rotation.Yaw, sent - 0.12, sent + 0.12);
    }

    [Fact]
    public void An_exploded_pop_holds_the_bytes_official_sends()
    {
        ArcExplosions exploded = new([new ArcPartExplosion(PopArc.FramePartId)]);

        byte[] value = PendulumCodec.Default.Value(ArcExplosions.DescriptorId, exploded.Values());

        Assert.Equal("0100000000000000" + "0100008000000080", Hex(value.AsSpan(0, 16)));
        Assert.Equal(exploded.Explosions, ArcExplosions.Read(value).Explosions);
        Assert.Empty(ArcExplosions.None.Values());
        Assert.Empty(ArcExplosions.Read(PendulumCodec.Default.DefaultValue(ArcExplosions.DescriptorId)).Explosions);
    }

    [Fact]
    public void An_unfolded_alerted_pop_holds_the_bytes_official_sends()
    {
        ArcAnimation[] animations = [.. ArcAnimations.Unplayed(PopArc.AnimationCount).Animations];
        animations[PopArc.FoldAnimation] = new ArcAnimation(ArcAnimationPlayMode.Backward);
        animations[PopArc.AlertedAnimation] = new ArcAnimation(ArcAnimationPlayMode.Forward);

        byte[] value = PendulumCodec.Default.Value(ArcAnimations.DescriptorId, new ArcAnimations(animations).Values());

        Assert.Equal("0300000000000000" + Unplayed + "f7ff7f0002000000" + "f7ff7f0001000000" + Unplayed, Hex(value.AsSpan(0, 40)));
        Assert.Equal(animations, ArcAnimations.Read(value).Animations);
    }

    [Fact]
    public void An_animations_start_and_restarts_read_back()
    {
        ArcAnimation timed = new(ArcAnimationPlayMode.Forward, 3, 1234.5);
        ArcAnimation read = Assert.Single(ArcAnimations.Read(PendulumCodec.Default.Value(ArcAnimations.DescriptorId, new ArcAnimations([timed]).Values())).Animations);
        Assert.Equal(timed, read with { StartTime = timed.StartTime });
        Assert.InRange(read.StartTime, 1234.4, 1234.6);
    }

    [Fact]
    public void One_animation_is_the_combat_record()
    {
        Assert.Equal(
            PendulumCodec.Default.Value(ArcCombatRecord.DescriptorId, ArcCombatRecord.Values(ArcCombatRecord.Fighting)),
            PendulumCodec.Default.Value(ArcAnimations.DescriptorId, new ArcAnimations([new ArcAnimation(ArcAnimationPlayMode.Forward)]).Values()));
    }

    [Fact]
    public void Each_self_destruct_state_reads_from_its_official_record()
    {
        (CapabilityStatePath State, string Hex)[] records =
        [
            (PopSelfDestruct.States.Windup, "03000004864300"),
            (PopSelfDestruct.States.Ready, "03000004468000"),
            (PopSelfDestruct.States.Shot, "0300000406c300"),
            (PopSelfDestruct.States.Wait, "03000004c60b01"),
            (PopSelfDestruct.States.PatternEnd, "03000004464501"),
        ];
        for (int index = 0; index < records.Length; index++)
        {
            CapabilityStateChange change = Assert.Single(CapabilityService.ReadStates(new ActorFieldPayload(CapabilityService.StatesField, Convert.FromHexString(records[index].Hex), 54)));
            Assert.Equal(new CapabilityStateChange(PopSelfDestruct.CapabilityId, records[index].State, (byte)(index + 1)), change);
        }

        Assert.Same(PopSelfDestruct.States, PopArc.Class.TurretStates[PopSelfDestruct.StateMachineClass]);
    }

    [Fact]
    public void Values_outside_their_fields_are_refused()
    {
        ArcPartFacing head = new(PopArc.CenterAxisPartId, default, 0);
        ArcGunAim gun = new(PopArc.FramePartId, ArcTurretAim.Tracking, default, (512, 512, 512), 0, 0);
        Assert.Throws<ArgumentException>(() => (head with { PartId = 255 }).Values());
        Assert.Throws<ArgumentException>(() => (head with { UnknownStamp = -1 }).Values());
        Assert.Throws<ArgumentException>(() => ArcPartFacing.TurretAim(head, [.. Enumerable.Repeat(gun, ArcTurretAim.Capacity)]));
        Assert.Throws<ArgumentException>(() => new ArcExplosions([new ArcPartExplosion(-1)]).Values());
        Assert.Throws<ArgumentException>(() => new ArcExplosions([.. Enumerable.Repeat(new ArcPartExplosion(1), ArcExplosions.Capacity + 1)]).Values());
        Assert.Throws<ArgumentException>(() => ArcAnimations.Unplayed(ArcAnimations.Capacity + 1).Values());
        Assert.Throws<ArgumentException>(() => new ArcAnimations([new ArcAnimation((ArcAnimationPlayMode)3)]).Values());
    }

    private static Dictionary<int, PendulumSlot> Spawned() => s_pop.InitialState.ToDictionary(
        variable => variable.Slot,
        variable => new PendulumSlot(variable.Slot, variable.Position, variable.Size, variable.DescriptorId, PendulumCodec.Default.Value(variable.DescriptorId, variable.Values)));

    private static byte[] Aim(ArcPartFacing head, IReadOnlyList<ArcGunAim> guns) =>
        PendulumCodec.Default.Value(ArcTurretAim.DescriptorId, ArcPartFacing.TurretAim(head, guns));

    private static double Angle(ulong quantized) => ArcPartFacing.AngleRange.Value(quantized);

    // An entry's bytes up to its last one that is not zero.
    private static string Entry(byte[] value, int index)
    {
        string hex = Hex(value.AsSpan(EntriesOffset + (index * AimStride), AimStride));
        int length = hex.TrimEnd('0').Length;
        return hex[..(length + (length % 2))];
    }

    private static string Hex(ReadOnlySpan<byte> bytes) => Convert.ToHexStringLower(bytes);
}
