using Ares.Common.Game.Inventory;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Synthetic unit tests for standard timed grenade throwing, flight, detonation, and <c>AGrenadeWorldItem</c> replication.</summary>
public sealed class GrenadeTests
{
    private static readonly RoundShooter s_owner = new(1, 100, 1, new Vector3D(0, 0, 100), false);

    private static ThrowableDefinition HeGrenade() => new(
        "DA_Item_HEGrenade",
        "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/BP_Item_HEGrenade.BP_Item_HEGrenade_C",
        787027311,
        "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/BP_WItem_HEGrenade.BP_WItem_HEGrenade_C",
        RemoteTrigger: false,
        ThrowingDuration: 0,
        MaxLaunchVelocity: 2160,
        LowestLaunchVelocityFactor: 1,
        SpawnOnThrow: false,
        TriggerType: "Start",
        FuseSeconds: 3,
        Blast: new JumpMineBlast(
            new BlastArea("GETT_HEGrenade_C", 750, [], true),
            true,
            [],
            new ArcAttackDamage(ArcDamageType.Explosive, 80)));

    [Fact]
    public void Standard_timed_filter_accepts_he_grenade_and_rejects_non_timed()
    {
        ThrowableDefinition he = HeGrenade();
        Assert.True(WorldGrenades.IsStandardTimed(he));
        Assert.False(WorldGrenades.IsStandardTimed(he with { TriggerType = "Impact" }));
        Assert.False(WorldGrenades.IsStandardTimed(he with { TriggerType = "Manual" }));
        Assert.False(WorldGrenades.IsStandardTimed(he with { FuseSeconds = null }));
        Assert.False(WorldGrenades.IsStandardTimed(he with { MaxLaunchVelocity = 0 }));
        Assert.False(WorldGrenades.IsStandardTimed(he with { Blast = null }));
    }

    [Fact]
    public void Hand_item_use_enables_standard_timed_grenade_and_consumes_one()
    {
        ThrowableDefinition he = HeGrenade();
        HandItemUse? use = HandItemUse.Of(new ItemTraits(145) { Throwable = he });
        Assert.NotNull(use);
        Assert.True(use.Consumes);
        Assert.Equal(he, use.Throwable);

        Assert.Null(HandItemUse.Of(new ItemTraits(146) { Throwable = he with { TriggerType = "Impact" } }));
    }

    [Fact]
    public void Throw_advances_under_gravity_and_detonates_once_at_fuse()
    {
        List<RaidGrenade> detonated = [];
        WorldGrenades grenades = new(collision: null, detonated.Add);
        ThrowableDefinition he = HeGrenade();

        RaidGrenade thrown = grenades.Throw(s_owner, he, new Vector3D(0, 0, 200), new Vector3D(1, 0, 0), 10.0);
        Assert.Equal(2160, thrown.Velocity.X, precision: 3);
        Assert.Equal(3.0, thrown.FuseSeconds);

        grenades.Tick(11.0);
        Assert.False(thrown.Detonated);
        Assert.Empty(detonated);
        Assert.True(thrown.Location.X > 2000);
        Assert.True(thrown.Location.Z < 200);

        grenades.Tick(13.0);
        Assert.True(thrown.Detonated);
        Assert.Equal(13.0, thrown.DetonatedAt);
        Assert.Equal(default, thrown.Velocity);
        Assert.Single(detonated);

        grenades.Tick(15.0);
        Assert.Single(detonated);
    }

    [Fact]
    public void Grenade_bunches_use_real_grenade_world_item_class_and_explode_rpc()
    {
        Assert.Equal(ClassPaths.GrenadeWorldItem, GrenadeBunches.ActorClass);
        Assert.NotEqual(JumpMines.ActorClass, GrenadeBunches.ActorClass);

        ReplicationContext replication = new(
            GameReplication.Catalog,
            [KnownEnums.NetRole, KnownEnums.WorldItemTrigger, HatchClasses.CollisionEnum],
            new Dictionary<ulong, string>());
        ThrowableDefinition he = HeGrenade();
        GrenadeBunches bunches = new(replication, state: null, [he]);
        WorldGrenades grenades = new(collision: null, _ => { });
        RaidGrenade thrown = grenades.Throw(s_owner, he, new Vector3D(10, 20, 30), new Vector3D(1, 0, 0), 0);

        ulong archetype = bunches.Archetype(thrown);
        ChannelBunch export = bunches.ExportBunch(archetype);
        Assert.Equal(0, export.Channel);

        ChannelBunch open = bunches.OpenBunch(thrown, channel: 100, sequence: 1, named: false);
        Assert.Equal(100, open.Channel);
        Assert.True(open.Opened);

        BitReader reader = new(open.Payload, open.PayloadBits);
        if (open.MustBeMapped)
        {
            MustMapGuids.Read(reader);
        }

        Assert.Equal((GrenadeBunches.Guid(thrown.Index), archetype, 0UL), (NetGuid.Read(reader), NetGuid.Read(reader), NetGuid.Read(reader)));

        ChannelBunch explode = bunches.ExplodeBunch(100);
        Assert.Equal(100, explode.Channel);
        (string function, Dictionary<string, object?> parameters) = replication.Calls().ReadCall(
            ClassPaths.GrenadeWorldItem,
            ActorContentBlock.Read(new BitReader(explode.Payload, explode.PayloadBits)),
            RpcDirection.Multicast);
        Assert.Equal(ArcGrenades.Destroy, function);
        Assert.Equal(ArcGrenades.Exploded, parameters[PropertyNames.DestructionTriggerType]);
    }
}
