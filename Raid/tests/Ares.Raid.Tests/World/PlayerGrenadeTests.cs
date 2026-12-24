using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>What a client is sent about the shell of an ARC's mortar that bursts, and about its grenades.</summary>
public sealed class PlayerGrenadeTests
{
    private const double Step = 1.0 / 30;

    private static ArcWeapon Launcher => ArcMortarTests.Weapon(ArcGrenadeTests.Mortar);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void One_opens_as_a_simulated_body_and_tells_its_hop_and_why_it_is_destroyed(bool isGrenade)
    {
        (ScriptedPlayer session, WorldArc arc, double at) = PlayerShellTests.Ready();
        ReplicationContext replication = session.Raid.State.Replication;
        ArcGrenadeProfile bounce = ArcMortarTests.Grenades;
        Vector3D body = session.Raid.Arcs.Pose(arc).Location;
        Vector3 velocity = new(4000, 0, 0);

        // The raid of this session has no level, so the grenade gets a floor of its own to touch.
        IArcMissileFlight flight = isGrenade
            ? new ArcGrenadeFlight(ArcGrenadeTests.Mortar.Scatter!.Grenade with { HopSeconds = 0.3, ExplodeSeconds = 0.6, RandomSeconds = 0 }, bounce, body,
                new Vector3D(400, 0, 0), ArcMortarTests.Floor(body with { Z = body.Z - 50 }), new Random(1))
            : new ArcMissileFlight(new ArcBulletFlight(body, velocity, Launcher.Ability.Range, 0, null, TestGameData.Arc(Arcs.Rocketeer).Profile.Shooting!),
                ArcGrenadeTests.Mortar.Scatter! with { MaxSeconds = 0.5 }, body with { X = body.X + 100000 });
        WorldMissile fired = session.Raid.Arcs.AddMissile(arc, Launcher, body, isGrenade ? new Vector3(400, 0, 0) : velocity, at, flight);
        string layout = isGrenade ? ArcGrenades.GrenadeClass : ArcGrenades.ShellClass;
        Assert.Equal(isGrenade, fired.IsGrenade);
        Fly(session, at += 0.001);

        ChannelBunch open = Assert.Single(session.Sent, bunch => bunch.Opened && session.Raid.Channels.Missiles.Contains(bunch.Channel));
        BitReader reader = new(open.Payload, open.PayloadBits);
        if (open.MustBeMapped)
        {
            MustMapGuids.Read(reader);
        }

        Assert.Equal((fired.Guid, session.Raid.ArcProjectiles.Default(fired.ProjectileClass), 0UL), (NetGuid.Read(reader), NetGuid.Read(reader), NetGuid.Read(reader)));
        Assert.NotNull(PlayerMissileTests.Vector(reader));
        Assert.False(reader.ReadBit());
        Assert.False(reader.ReadBit());
        Assert.NotNull(PlayerMissileTests.Vector(reader));
        Dictionary<string, object?> spawned = PlayerShellTests.Values(ActorContentBlock.Read(reader), arc, layout);
        Assert.Equal((arc.Guid, 3UL, true), (spawned[PropertyNames.Instigator], spawned[PropertyNames.MyRepCollisionEnabled], spawned[PropertyNames.MyRepSimulatePhysics]));
        Assert.Equal(new NetworkName("PhysicsProjectile", 0), spawned[PropertyNames.MyRepCollisionProfile]);
        Assert.True(Assert.IsType<RepMovement>(spawned[PropertyNames.ReplicatedMovement]).RepPhysics);
        Assert.Equal(0, reader.Remaining);

        session.Sent.Clear();
        while (session.Sent.TrueForAll(bunch => bunch.CloseReason != Bunches.Destroyed || bunch.Channel != open.Channel))
        {
            Fly(session, at += Step);
            Assert.True(at < fired.FiredAt + 5);
        }

        ChannelBunch[] reliable = [.. session.Sent.Where(bunch => bunch.Channel == open.Channel && bunch.Sequence is not null)];
        Assert.Contains(session.Sent, bunch => bunch.Channel == open.Channel && bunch.Sequence is null);
        (string Function, Dictionary<string, object?> Parameters)[] calls =
            [.. reliable[..^1].Select(bunch => replication.Calls().ReadCall(layout, ActorContentBlock.Read(new BitReader(bunch.Payload, bunch.PayloadBits)), RpcDirection.Multicast))];
        string[] expected = isGrenade ? [ArcGrenades.Hop, ArcGrenades.Destroy] : [ArcGrenades.Destroy];
        Assert.Equal(expected, calls.Select(call => call.Function));
        Assert.Equal(isGrenade ? ArcGrenades.Exploded : ArcGrenades.Burst, calls[^1].Parameters[PropertyNames.DestructionTriggerType]);
    }

    private static void Fly(ScriptedPlayer session, double at)
    {
        session.Raid.Arcs.Advance(at);
        session.Service(at);
    }
}
