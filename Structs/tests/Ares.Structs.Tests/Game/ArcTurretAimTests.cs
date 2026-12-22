using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

public sealed class ArcTurretAimTests
{
    private const int EntriesOffset = 8;
    private const int Stride = 96;

    [Fact]
    public void A_locked_wasp_aim_holds_the_words_official_sends()
    {
        Vector3D aimPoint = new(Dequantize(12121753), Dequantize(13080110), Dequantize(8062377));
        ArcTurretAim aim = new(
        [
            new ArcGunAim(9, ArcTurretAim.Locked, aimPoint, (411, 515, 563), 6670, 15870),
            new ArcGunAim(10, ArcTurretAim.Locked, aimPoint, (411, 515, 563), 6670, 15870),
        ]);

        byte[] value = PendulumCodec.Default.Value(ArcTurretAim.DescriptorId, aim.Values());

        Assert.Equal(2U, Word(value, 0));
        Assert.Equal(0U, Word(value, 4));
        uint[] official = [12121753, 13080110, 8062377, 8388608, 8388608, 8388608, 8388608, 8388608, 8388608, 8388608, 8388608, 8388608, 411, 515, 563, 8388607, 8388607, 2147490318, 0, 16973577, 15870, 0];
        Assert.Equal(official, Entry(value, 0));
        official[19] = 16973578;
        Assert.Equal(official, Entry(value, 1));
    }

    [Fact]
    public void A_tracking_gun_leaves_the_aim_point_at_its_default()
    {
        ArcTurretAim aim = new([new ArcGunAim(9, ArcTurretAim.Tracking, default, (464, 503, 485), 6561, 15870)]);

        uint[] entry = Entry(PendulumCodec.Default.Value(ArcTurretAim.DescriptorId, aim.Values()), 0);

        Assert.Equal([8388608U, 8388608U, 8388608U], entry[..3]);
        Assert.Equal((2147490209U, 17104649U, 15870U), (entry[17], entry[19], entry[20]));
    }

    [Fact]
    public void An_aim_reads_back_as_it_was_written()
    {
        ArcGunAim gun = new(10, ArcTurretAim.Locked, new Vector3D(Dequantize(12122091), Dequantize(13080874), Dequantize(8062444)), (421, 502, 576), 6827, 15870);
        byte[] value = PendulumCodec.Default.Value(ArcTurretAim.DescriptorId, new ArcTurretAim([gun]).Values());

        ArcGunAim read = Assert.Single(ArcTurretAim.Read(value).Guns);

        Assert.Equal(gun with { AimPoint = default }, read with { AimPoint = default });
        Assert.Equal(value, PendulumCodec.Default.Value(ArcTurretAim.DescriptorId, new ArcTurretAim([read]).Values()));
        Assert.Empty(ArcTurretAim.Read(PendulumCodec.Default.DefaultValue(ArcTurretAim.DescriptorId)).Guns);
        Assert.Empty(ArcTurretAim.None.Values());
    }

    [Fact]
    public void The_wasp_blackboard_holds_the_turret_aim_in_slot_one()
    {
        ArcBlackboard wasp = Arcs.Wasp.Blackboard;
        PendulumVariable slot = Assert.Single(wasp.InitialState, variable => variable.Slot == wasp.TurretAimSlot);
        Assert.Equal((1, ArcTurretAim.DescriptorId), (wasp.TurretAimSlot, slot.DescriptorId));
    }

    [Fact]
    public void Values_outside_their_fields_are_refused()
    {
        ArcGunAim gun = new(9, ArcTurretAim.Locked, default, (ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset, ArcTurretAim.NeutralOffset), 0, 0);
        Assert.Throws<ArgumentException>(() => (gun with { Mode = 3 }).Values());
        Assert.Throws<ArgumentException>(() => (gun with { PartId = 255 }).Values());
        Assert.Throws<ArgumentException>(() => (gun with { UnknownOffsets = (1024, 0, 0) }).Values());
        Assert.Throws<ArgumentException>(() => (gun with { Target = (ulong)uint.MaxValue + 1 }).Values());
        Assert.Throws<ArgumentException>(() => new ArcTurretAim([.. Enumerable.Repeat(gun, ArcTurretAim.Capacity + 1)]).Values());
    }

    private static double Dequantize(ulong quantized) => ArcTurretAim.AimPointRange.Value(quantized);

    private static uint Word(byte[] value, int offset) => BitConverter.ToUInt32(value, offset);

    // The entry's first 22 words: up to the low half of its target.
    private static uint[] Entry(byte[] value, int index) =>
        [.. Enumerable.Range(0, 22).Select(word => Word(value, EntriesOffset + (index * Stride) + (word * 4)))];
}
