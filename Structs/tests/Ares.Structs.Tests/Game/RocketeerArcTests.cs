using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Game;

public sealed class RocketeerArcTests
{
    private static readonly ArcBlackboard s_rocketeer = Arcs.Rocketeer.Blackboard;

    [Fact]
    public void Its_blackboard_slots_follow_each_other_and_hold_the_variables_they_are_named_for()
    {
        int position = 0;
        foreach (PendulumVariable variable in s_rocketeer.InitialState)
        {
            Assert.Equal(position, variable.Position);
            position += variable.Size;
        }

        Assert.Equal(ArcDamageTable.LargeDescriptorId, Descriptor(s_rocketeer.DamageSlot));
        Assert.Equal(ArcTurretAim.DescriptorId, Descriptor(s_rocketeer.TurretAimSlot));
        Assert.Equal(ArcDebrisList.DescriptorId, Descriptor(s_rocketeer.DebrisSlot));
        Assert.Equal(ArcAiState.DescriptorId, Descriptor(s_rocketeer.AiStateSlot));
        Assert.Equal(ArcTransform.DescriptorId, Descriptor(s_rocketeer.TransformSlot));
        PendulumVariable animations = s_rocketeer.InitialState[RocketeerArc.AnimationsSlot];
        Assert.Equal(RocketeerArc.AnimationCount, ArcAnimations.Read(PendulumCodec.Default.Value(animations.DescriptorId, animations.Values)).Animations.Count);
        return;

        static int Descriptor(int slot) => s_rocketeer.InitialState.Single(variable => variable.Slot == slot).DescriptorId;
    }

    [Fact]
    public void Its_damage_table_holds_an_entry_for_each_of_its_parts()
    {
        ArcDamageTable table = new([.. Enumerable.Range(0, 37).Select(part => new ArcDamageEntry(new Vector3D(100, 200, 300), 0.5, -0.25, -10, 60,
            ArcDamageEntry.EventIdFlag | 1, true, (byte)part, ArcDamageSeverity.Normal, ArcDamageReason.Damaged, ArcDamageType.Blunt, 1, 42))], []);

        byte[] value = PendulumCodec.Default.Value(ArcDamageTable.LargeDescriptorId, table.Values(ArcDamageTable.LargeDescriptorId));

        Assert.Equal(Enumerable.Range(0, 37), ArcDamageTable.FromValue(value, ArcDamageTable.LargeDescriptorId).Entries.Select(entry => (int)entry.AffectedPartId));
        Assert.Throws<ArgumentException>(() => table.Values());
        Assert.Throws<ArgumentOutOfRangeException>(() => ArcDamageTable.CapacityOf(ArcTransform.DescriptorId));
    }

    [Fact]
    public void A_missile_s_prediction_component_holds_its_socket_and_velocity()
    {
        MissilePrediction prediction = new(4, new Vector3D(3480.2592900910076, 1346.3413431924541, -1440.5416555400188));

        ActorContentBlock block = prediction.ToBlock();

        Assert.Equal((233L, true), (block.PayloadBits, block.HasRepLayout));
        Assert.Equal("1408001C38745783096156816CC22312BB122A81A0F07F4F55042D810100", Convert.ToHexString(block.Payload));
        Assert.Equal(prediction, MissilePrediction.FromBlock(block));
        Assert.Throws<InvalidPacketException>(() => MissilePrediction.FromBlock(new ActorContentBlock([0], 8, true)));
        Assert.Throws<InvalidPacketException>(() => new MissilePrediction(4, new Vector3D(double.NaN, 0, 0)).ToBlock());
    }

    [Theory]
    [InlineData("30A06A8E6F22431020D91FFF4113B309952F0D00", 157, 4000)]
    [InlineData("30A0CA906F4643901AD91FFF41100000", 121, 0)]
    public void A_missile_s_movement_reads_as_its_flight_and_then_as_its_stop(string payload, int bits, double speed)
    {
        ActorContentBlock block = new(Convert.FromHexString(payload), bits, true);
        PropertyCodec codec = new(new ValueCodec(GameReplication.Catalog, [KnownEnums.NetRole], new Dictionary<ulong, string>()));

        RepMovement movement = Assert.IsType<RepMovement>(Assert.Single(codec.Decode(new PropertyLayout(GameReplication.Catalog, ArcMissiles.ActorClass), block,
            swapActorRoles: false)).Value);

        Assert.False(movement.RepPhysics);
        Assert.InRange(movement.Location.X, 453918, 470000);
        Assert.InRange(movement.Location.Y, 531714, 540000);
        Assert.InRange(movement.Location.Z, -46000, -38559);
        Assert.InRange(movement.Rotation.Yaw, 20, 22.5);
        Vector3D velocity = movement.LinearVelocity;
        Assert.InRange(Math.Sqrt((velocity.X * velocity.X) + (velocity.Y * velocity.Y) + (velocity.Z * velocity.Z)), speed - 2, speed + 2);
    }
}
