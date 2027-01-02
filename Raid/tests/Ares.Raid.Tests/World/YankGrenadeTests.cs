using System.Numerics;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Physics;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Focused unit tests for Yank Grenade classification, pull force calculation, sticky impact, and replication.</summary>
public sealed class YankGrenadeTests
{
    private static readonly RoundShooter s_owner = new(1, 100, 1, new Vector3D(0, 0, 100), false);

    private static ThrowableDefinition YankGrenade(ThrowableTether? tether = null) => new(
        ThrownItems.YankGrenade.TechnicalName,
        "/Game/Pioneer/Items/Throwable/TetherGrenade/BP_Item_Throwable_TetherGrenade.BP_Item_Throwable_TetherGrenade_C",
        739516999,
        "/Game/Pioneer/Items/Throwable/TetherGrenade/BP_WItem_Throwable_TetherGrenade.BP_WItem_Throwable_TetherGrenade_C",
        RemoteTrigger: false,
        ThrowingDuration: 1,
        MaxLaunchVelocity: 2160,
        LowestLaunchVelocityFactor: 0.05,
        SpawnOnThrow: true,
        TriggerType: "Impact",
        FuseSeconds: null)
    {
        Tether = tether ?? new ThrowableTether(850, 50, 1010, 1, 1, 1, ForceMagnitude.Medium, 1, 0.75),
    };

    private static CollisionWorld FlatFloor()
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("floor", boxes: [SyntheticMaps.Box(new Vector3(100000, 100000, 10))])), cell,
            SyntheticMaps.At(0, 0, -10), CollisionChannelMask.Of(GameCollisionChannels.Minion));
        return new CollisionWorld(builder.Build());
    }

    private static ReplicationContext CreateReplication() => new(
        GameReplication.Catalog,
        [KnownEnums.NetRole, KnownEnums.WorldItemTrigger, HatchClasses.CollisionEnum],
        new Dictionary<ulong, string>());

    [Fact]
    public void Yank_grenade_is_registered_in_thrown_items_and_supported_only_with_tether()
    {
        ThrownItem? item = ThrownItems.Of("DA_Item_Throwable_TetherGrenade");
        Assert.NotNull(item);
        Assert.Equal(ClassPaths.StickyTetherGrenadeWorldItem, item.ActorClass);
        Assert.Equal(FunctionNames.MulticastOnLanded, item.EndCall);
        Assert.Equal(0, item.SecondsFromTouch);

        Assert.True(WorldGrenades.IsYank(YankGrenade()));
        Assert.True(WorldGrenades.IsSupported(YankGrenade()));
        Assert.False(WorldGrenades.IsYank(YankGrenade() with { Tether = null }));
    }

    [Fact]
    public void Pull_directs_force_from_target_toward_anchor()
    {
        Push pull = KnockbackMovement.Pull(new Vector3D(400, 0, 100), new Vector3D(0, 0, 100), ForceMagnitude.Medium);
        Assert.True(pull.Counts);
        Assert.Equal(ForceMagnitude.Medium, pull.Strength);
        Assert.True(pull.Direction.X < 0);
        Assert.Equal(0, pull.Direction.Y);
        Assert.Equal(0, pull.Direction.Z);

        Assert.Equal(Push.None, KnockbackMovement.Pull(new Vector3D(10, 20, 30), new Vector3D(10, 20, 30), ForceMagnitude.Medium));
        Assert.Equal(Push.None, KnockbackMovement.Pull(new Vector3D(400, 0, 100), new Vector3D(0, 0, 100), ForceMagnitude.None));
    }

    [Fact]
    public void Yank_grenade_sticks_on_floor_impact_and_detonates_with_stuck_time()
    {
        List<RaidGrenade> detonated = [];
        WorldGrenades grenades = new(FlatFloor(), detonated.Add);
        RaidGrenade thrown = grenades.Throw(s_owner, YankGrenade(), new Vector3D(0, 0, 100), new Vector3D(1, 0, -0.5), radius: 7, now: 0);

        grenades.Tick(2.0);

        RaidGrenade hit = Assert.Single(detonated);
        Assert.Same(thrown, hit);
        Assert.True(hit.Detonated);
        Assert.NotNull(hit.StuckAt);
        Assert.Equal(default, hit.Velocity);
    }

    [Fact]
    public void Yank_grenade_bunches_replicate_open_movement_and_landed_call()
    {
        ReplicationContext replication = CreateReplication();
        ThrowableDefinition yank = YankGrenade();
        GrenadeBunches bunches = new(replication, state: null, [yank]);
        WorldGrenades grenades = new(collision: null, _ => { });
        RaidGrenade thrown = grenades.Throw(s_owner, yank, new Vector3D(10, 20, 30), new Vector3D(1, 0, 0), radius: 7, now: 0);

        Assert.True(GrenadeBunches.ShowsEnd(thrown));

        ulong archetype = bunches.Archetype(thrown);
        ChannelBunch open = bunches.OpenBunch(thrown, channel: 100, sequence: 1, named: false);
        Assert.True(open.Opened);

        BitReader reader = new(open.Payload, open.PayloadBits);
        if (open.MustBeMapped)
        {
            MustMapGuids.Read(reader);
        }

        Assert.Equal((GrenadeBunches.Guid(thrown.Index), archetype, 0UL), (NetGuid.Read(reader), NetGuid.Read(reader), NetGuid.Read(reader)));

        ChannelBunch? end = bunches.EndBunch(thrown, channel: 100);
        Assert.NotNull(end);
        (string function, Dictionary<string, object?> parameters) = replication.Calls().ReadCall(
            ClassPaths.StickyTetherGrenadeWorldItem,
            ActorContentBlock.Read(new BitReader(end.Payload, end.PayloadBits)),
            RpcDirection.Multicast);
        Assert.Equal(FunctionNames.MulticastOnLanded, function);
        Assert.Equal(new Vector3D(0, 0, 1), parameters["Normal"]);
    }
}
