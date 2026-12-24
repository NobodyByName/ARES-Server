using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Game;

public sealed class CarryableTests
{
    private const ulong Carried = 1978;
    private const ulong Mesh = Carried + 10;
    private const ulong Fallen = 9876;
    private const ulong Pawn = 2000;

    private static ReplicationCatalog Catalog => GameReplication.Catalog;

    private static ValueCodec Values => new(Catalog, [KnownEnums.NetRole, DoorClasses.InteractionState, Carryables.InteractionAccess], new Dictionary<ulong, string>
    {
        [Mesh] = Carryables.MeshClass,
        [Fallen] = Carryables.ActorClass,
        [Pawn] = PlayerClasses.Pawn.Class,
    });

    [Theory]
    [InlineData("1b2c5af9d2da4a567375bee41800", 105, 497392.8, 584381.9, -40401.9, 35, false)]
    [InlineData("1feca0e6925892d6a16dbec7d100", 105, 495475.5, 591702.6, -41202.5, 295, true)]
    [InlineData("1b2cc8d850495d53f7853e00", 89, 441628.8, 507626.1, -38710.7, 0, false)]
    public void A_transform_codes_its_flags_its_place_in_tenths_and_its_rotation(string hex, long bits, double x, double y, double z, double yaw, bool unsettled)
    {
        ReplicatedTransform transform = ReplicatedTransform.Read(new BitReader(Convert.FromHexString(hex), bits));

        Assert.Equal((x, y, z), (Math.Round(transform.Location.X, 1), Math.Round(transform.Location.Y, 1), Math.Round(transform.Location.Z, 1)));
        Assert.Equal((0, yaw, 0), (transform.Rotation.Pitch, Math.Round(transform.Rotation.Yaw, 1), transform.Rotation.Roll));
        Assert.Equal(unsettled, transform.Unsettled);
        BitWriter writer = new();
        new ReplicatedTransform(new Vector3D(x, y, z), new Rotator(0, yaw, 0)) { Unsettled = unsettled }.Write(writer);
        Assert.Equal((hex, bits), (Convert.ToHexStringLower(writer.ToArray()), writer.Length));
    }

    [Fact]
    public void Another_form_of_a_transform_is_refused()
    {
        Assert.Throws<InvalidPacketException>(() => ReplicatedTransform.Read(new BitReader(Convert.FromHexString("3b00000000"), 40)));
        Assert.Throws<InvalidPacketException>(() => new ReplicatedTransform(default, new Rotator(0, double.NaN, 0)).Write(new BitWriter()));
    }

    [Fact]
    public void The_interactions_of_an_object_lying_around_have_their_known_form()
    {
        ComponentOrStyle prompt = new(Mesh);

        Assert.Equal(("0c123d4c44a5440f00", 71), Encoded(Carryables.InteractionClass, new Dictionary<string, object?>
        {
            [PropertyNames.AttachParent] = Mesh,
            [PropertyNames.CurrentInteractionState] = (ulong)CurrentInteractionState.Idle,
            [PropertyNames.ProxyPromptComponentOrStyle] = prompt,
        }));
        Assert.Equal(("0c123d48c8240000", 57), Encoded(Carryables.InteractionClass, new Dictionary<string, object?>
        {
            [PropertyNames.AttachParent] = Mesh,
            [PropertyNames.InteractionAccess] = (ulong)InteractionAccess.AllowedById,
            [PropertyNames.CurrentInteractionState] = (ulong)CurrentInteractionState.Disabled,
        }));
    }

    [Fact]
    public void A_raider_names_what_they_carry_and_says_when_they_let_go()
    {
        Assert.Equal(("4852340100", 33), Encoded(Carryables.CourierClass, new Dictionary<string, object?> { [PropertyNames.RepCarryable] = Fallen }));

        ActorContentBlock call = new RpcCodec(Values).Call(Carryables.CourierClass, Carryables.BeginDrop,
            new Dictionary<string, object?> { [PropertyNames.PickupDropKey] = 3 }, RpcDirection.Multicast);
        Assert.Equal(("52e800000000", 46), (Convert.ToHexStringLower(call.Payload), call.PayloadBits));
    }

    [Fact]
    public void An_object_names_its_carrier_and_its_place()
    {
        PropertyLayout component = new(Catalog, Carryables.CarryComponentClass);
        PropertyLayout transform = new(Catalog, Carryables.TransformComponentClass);

        Assert.Equal(3, component.Command(PropertyNames.RepCourier).Handle);
        Assert.Equal(3, transform.Command(PropertyNames.ReplicatedRootTransform).Handle);
        Assert.Equal(0x9234ABF2U, Catalog.Class(Carryables.CarryComponentClass).Checksum);
        PropertyCodec codec = new(Values);
        ReplicatedTransform place = new(new Vector3D(100.5, -200.23, 30), new Rotator(0, 90, 0));
        Dictionary<string, object?> read = codec.Decode(transform,
            codec.Encode(transform, new Dictionary<string, object?> { [PropertyNames.ReplicatedRootTransform] = place }), swapActorRoles: false);
        Assert.Equal(place with { Location = new Vector3D(100.5, -200.2, 30) }, read[PropertyNames.ReplicatedRootTransform]);
    }

    [Fact]
    public void Access_names_match_the_enum() => Assert.Equal(Enum.GetNames<InteractionAccess>(), Carryables.InteractionAccess.Names);

    [Fact]
    public void Vaulting_with_an_object_takes_three_blocks_away()
    {
        Assert.Equal(13, GameNames.CarryingTags.Granted.Distinct().Count());
        Assert.Equal(3, GameNames.CarryingTags.NotWithVaulting.Count(GameNames.CarryingTags.Granted.Contains));
    }

    private static (string Hex, long Bits) Encoded(string path, Dictionary<string, object?> values)
    {
        ActorContentBlock block = new PropertyCodec(Values).Encode(new PropertyLayout(Catalog, path), values);
        return (Convert.ToHexStringLower(block.Payload), block.PayloadBits);
    }
}
