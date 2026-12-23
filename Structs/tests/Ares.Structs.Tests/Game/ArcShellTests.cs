using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Game;

/// <summary>What a client is told of the shells of ARCs with a mortar.</summary>
public sealed class ArcShellTests
{
    [Fact]
    public void A_shell_s_projectile_component_gives_its_velocity_as_three_doubles()
    {
        Vector3D velocity = new(1500.5, -2500.25, 3200);

        ActorContentBlock block = ArcShells.Launch(velocity);

        BitReader reader = new(block.Payload, block.PayloadBits);
        Assert.Equal(209, block.PayloadBits);
        Assert.False(reader.ReadBit());
        Assert.Equal(3U, reader.ReadPacked());
        Assert.Equal(velocity, new Vector3D(Double(reader), Double(reader), Double(reader)));
        Assert.Equal(0U, reader.ReadPacked());
        Assert.Equal(0, reader.Remaining);
        return;

        static double Double(BitReader source) => BitConverter.UInt64BitsToDouble(source.ReadBits(64));
    }

    [Fact]
    public void A_velocity_that_is_not_finite_is_refused() =>
        Assert.Throws<InvalidPacketException>(() => ArcShells.Launch(new Vector3D(double.NaN, 0, 0)));

    [Fact]
    public void A_shell_s_actor_has_the_call_that_it_hit() =>
        Assert.Equal(18, GameReplication.Catalog.FieldTable(ArcShells.ActorClass).Field(ArcShells.Hit).Index);
}
