using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

public sealed class TaggingRpcTests
{
    private const ulong TargetGuid = 42001;

    [Fact]
    public void WorldState_encodes_ClientAddTag_and_ClientUpdateLocation_on_TaggingComponent()
    {
        WorldState state = new(TestGameData.Replication, TestGameData.Imports);
        WorldPlayer shooter = state.AddPlayer(new SessionPrincipal("user-1", "slot-1", "TagShooter"), new SpawnPlacement(default, 0));

        Vector3D offset = new(1, 2, 50);
        Vector3D location = new(1000, 2000, 300);

        StableSubobjectContent add = state.AddTag(shooter, TargetGuid, actor: TargetGuid, offset, ttlSeconds: 5.0, location);
        Assert.Equal(shooter.Tagging, add.Object);

        StableSubobjectContent update = state.UpdateTagLocation(shooter, TargetGuid, location);
        Assert.Equal(shooter.Tagging, update.Object);

        RpcCodec codec = new(new ValueCodec(GameReplication.Catalog, [], new Dictionary<ulong, string> { [TargetGuid] = ClassPaths.Actor }));
        (string addFn, Dictionary<string, object?> addParams) = codec.ReadCall(ClassPaths.TaggingComponent, add.Content, RpcDirection.Client);
        Assert.Equal(FunctionNames.ClientAddTag, addFn);
        Assert.Equal(TargetGuid, addParams[PropertyNames.NetGuid]);
        Assert.Equal(TargetGuid, addParams[PropertyNames.Actor]);
        Assert.Equal(5.0, addParams[PropertyNames.Ttl]);

        (string updFn, Dictionary<string, object?> updParams) = codec.ReadCall(ClassPaths.TaggingComponent, update.Content, RpcDirection.Client);
        Assert.Equal(FunctionNames.ClientUpdateLocation, updFn);
        Assert.Equal(TargetGuid, updParams[PropertyNames.NetGuid]);
        Assert.Equal(location, updParams[PropertyNames.Location]);
    }
}
