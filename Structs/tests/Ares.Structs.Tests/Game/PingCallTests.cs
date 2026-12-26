using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Pings;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Control;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Game;

public sealed class PingCallTests
{
    private const int TagCount = 19476;
    private const int TagBits = 15;

    private static readonly NetFieldTable s_table = new(GameReplication.Catalog, PingRequest.ComponentClass);

    private static Ping Enemy => new(7, new UniqueNetId(5, "42", "", false, false), PingIntent.Default, new Vector3D(1, 2, 3), new Vector3D(0, 0, 1), 1, 8, PingBroadcast.Squad,
        new PingInformation(PingCategory.Enemy, new StringTableText("/Game/T.T", "KEY"), "/Game/I.I", new NetGameplayTag(100, TagBits), null),
        new PingAnchor(new NetObjectReference(20), 3), 6)
    {
        RequiresSight = true,
        AttachedLimit = 5,
        Tags = [new NetGameplayTag(4, TagBits), new NetGameplayTag(5, TagBits)],
        VerticalOffset = 75,
        FollowsPlace = true,
    };

    [Fact]
    public void The_calls_follow_the_schema()
    {
        Assert.Equal(["PingId"], Parameters(FunctionNames.ClientRemovePing, RpcDirection.Client));
        Assert.Equal(["PingId"], Parameters(FunctionNames.ClientDetachPing, RpcDirection.Client));
        Assert.Equal(["Ping"], Parameters(FunctionNames.ClientSpawnNewPing, RpcDirection.Client));
        Assert.Equal(["UpdatedPositionsForPings"], Parameters(FunctionNames.ClientUpdateBackupWorldPositions, RpcDirection.Client));
        Assert.Equal(["PingId"], Parameters(FunctionNames.ServerDetachPing, RpcDirection.Server));
        Assert.Equal(["PingCreatorPawn", "InteractedPingId", "InteractorPawn", "InteractionIntent", "InteractionBroadcastType"],
            Parameters(FunctionNames.ServerInteractWithExistingPing, RpcDirection.Server));
        Assert.Equal(["Location", "PingBroadcastType", "ExistingPingOverlapThreshold", "PingIntent", "DialogueTag"], Parameters(FunctionNames.ServerPerformGroundPing, RpcDirection.Server));
        Assert.Equal(["Location", "Normal", "RelativeTransformSpace", "HitComponentOrStyle", "PingBroadcastType", "OverrideText", "OverrideIcon", "DialogueTag", "PingIntent"],
            Parameters(FunctionNames.ServerSetNewPing, RpcDirection.Server));
    }

    [Fact]
    public void An_empty_text_no_tag_and_no_icon_have_their_own_forms()
    {
        Ping bare = new(1, new UniqueNetId(5, "42", "", false, false), PingIntent.Location, default, default, 0, 8, PingBroadcast.Squad, PingInformation.Empty, null, 6);
        BitWriter full = new();
        bare.Write(full, TagCount);
        BitReader reader = new(full.ToArray(), full.Length);
        _ = reader.ReadBits(32);
        _ = UniqueNetId.Read(reader);
        Assert.Equal((uint)PingIntent.Location, reader.ReadBits(5));
        reader.ReadBitArray((6 * 64) + 32);
        Assert.Equal(8UL, NetGuid.Read(reader));
        Assert.Equal((0UL, 0UL), (reader.ReadBits(2), reader.ReadBits(4)));
        for (int text = 0; text < 3; text++)
        {
            Assert.Equal((0UL, 255UL, 0UL), (reader.ReadBits(32), reader.ReadBits(8), reader.ReadBits(32)));
        }

        Assert.Equal((true, ""), (reader.ReadBit(), reader.ReadString()));
        Assert.Equal(12UL, reader.ReadBits(6));
        for (int tag = 0; tag < 2; tag++)
        {
            Assert.Equal((true, TagCount + 1UL), (reader.ReadBit(), reader.ReadBits(TagBits)));
        }

        // No further tags, nothing counted, and two clear bits for a ping that is on nothing.
        Assert.Equal((true, 0UL, false, false, 0UL), (reader.ReadBit(), reader.ReadBits(2), reader.ReadBit(), reader.ReadBit(), reader.ReadBits(2)));
        Assert.Equal(6UL, NetGuid.Read(reader));
        Assert.Equal((false, false, double.MaxValue, 0.0), (reader.ReadBit(), reader.ReadBit(), BitConverter.UInt64BitsToDouble(reader.ReadBits(64)), BitConverter.UInt64BitsToDouble(reader.ReadBits(64))));
        Assert.Equal((false, true), (reader.ReadBit(), reader.ReadBit()));
        Assert.Equal(0UL, reader.ReadBits(4));
        Assert.Equal((0UL, false, 0L), (reader.ReadBits(64), reader.ReadBit(), reader.Remaining));
    }

    [Fact]
    public void What_a_client_is_sent_reads_back()
    {
        PingCall spawned = Assert.Single(PingCalls.Read(PingCalls.Spawn(Enemy, TagCount), TagCount));
        Assert.Equal(FunctionNames.ClientSpawnNewPing, spawned.Function);
        Assert.Equal(Enemy with { Tags = [] }, spawned.Ping! with { Tags = Enemy.Tags.Count == 0 ? spawned.Ping!.Tags : [] });
        Assert.Equal(Enemy.Tags, spawned.Ping!.Tags);

        Assert.Equal((FunctionNames.ClientRemovePing, 9), Named(PingCalls.Remove(9)));
        Assert.Equal((FunctionNames.ClientDetachPing, 10), Named(PingCalls.Detach(10)));
        Assert.Equal((FunctionNames.ClientInteractWithExistingPing, 11), Named(PingCalls.Interact(11, Enemy, TagCount)));

        PingPlace[] places = [new(1, new Vector3D(4, 5, 6), null), new(2, new Vector3D(7, 8, 9), new PingAnchor(new NetObjectReference(12)))];
        Assert.Equal(places, Assert.Single(PingCalls.Read(PingCalls.Places(places), TagCount)).Places);
        Assert.Throws<ArgumentException>(() => PingCalls.Places([]));
    }

    [Fact]
    public void What_a_client_asks_for_reads_back()
    {
        NetObjectReference mesh = new(NetObjectReference.PathGuid, new NetObjectReference(20), "Mesh", 0x1234U);
        PingRequest[] requests =
        [
            new NewPingRequest(new Vector3D(1, 2, 3), new Vector3D(0, 0, 1), PingSpace.Component, new PingAnchor(mesh), PingBroadcast.Global, new StringTableText("/Game/T.T", "KEY"), "/Game/I.I",
                new NetGameplayTag(3, TagBits), PingIntent.Attack),
            new NewPingRequest(default, default, PingSpace.World, null, PingBroadcast.Squad, null, "", null, PingIntent.Default),
            new GroundPingRequest(new Vector3D(1, 2, 3), PingBroadcast.Squad, 266.5, PingIntent.Pin, new NetGameplayTag(3, TagBits)),
            new PingReplyRequest(new NetObjectReference(6), 4, new NetObjectReference(12), PingIntent.Accept, PingBroadcast.Squad),
            new DetachPingRequest(4),
        ];
        Assert.Equal(requests, requests.Select(request => PingRequest.Read(request.Function, Payload(PingCalls.Request(request, TagCount)), TagCount)));
    }

    [Fact]
    public void Broken_requests_are_refused()
    {
        // A place that is no number, a kind the game does not have, bits after the call and a call cut short.
        BitWriter nowhere = new();
        nowhere.WriteBit(true);
        nowhere.WriteBits(BitConverter.DoubleToUInt64Bits(double.NaN), 64);
        nowhere.WriteBits(0, 64);
        nowhere.WriteBits(0, 64);
        nowhere.WriteBits(0, 4);
        Refused(FunctionNames.ServerPerformGroundPing, nowhere);

        BitWriter unknown = new();
        unknown.WriteBits(0, 3);
        unknown.WriteBit(true);
        unknown.WriteBits(31, 5);
        unknown.WriteBit(false);
        Refused(FunctionNames.ServerPerformGroundPing, unknown);

        BitWriter longer = new();
        longer.WriteBits(0, 2);
        Refused(FunctionNames.ServerDetachPing, longer);

        BitWriter cut = new();
        cut.WriteBit(true);
        cut.WriteBits(1, 8);
        Refused(FunctionNames.ServerDetachPing, cut);
        Refused(FunctionNames.ClientRemovePing, cut);
    }

    private static void Refused(string function, BitWriter parameters) =>
        Assert.Throws<InvalidPacketException>(() => PingRequest.Read(function, new ActorFieldPayload(s_table.Field(function).Index, parameters.ToArray(), parameters.Length), TagCount));

    private static (string Function, int PingId) Named(ActorContentBlock block) => PingCalls.Read(block, TagCount) is [var call] ? (call.Function, call.PingId) : default;

    private static ActorFieldPayload Payload(ActorContentBlock block) => ActorFieldPayload.Read(new BitReader(block.Payload, block.PayloadBits), s_table.Count);

    private static IEnumerable<string> Parameters(string function, RpcDirection direction) =>
        s_table.Field(function).RequireDirection(direction).Function!.Parameters.Select(parameter => GameReplication.Catalog.Property(parameter).Name);
}
