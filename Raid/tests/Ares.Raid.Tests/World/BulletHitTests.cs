using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

public sealed class BulletHitTests
{
    private const int ControllerChannel = 2;
    private const string ComponentPath = "SkeletalMeshStyleComponent_GEN_VARIABLE";

    private static readonly NetFieldTable s_table = new(GameReplication.Catalog, BulletProxyCall.ComponentClass);

    [Fact]
    public void A_pawn_hit_on_an_arc_reaches_the_raid_sink_once_committed()
    {
        ScriptedPlayer session = new();
        session.Possess();
        WorldArc arc = session.Raid.Arcs.Spawn(Arcs.Wasp, session.Member.Spawn.Location, default)!;
        RecordingSink sink = new();
        session.Raid.BulletHits.Sink = sink;
        Vector3D at = new(Math.Round(arc.Location.X), Math.Round(arc.Location.Y), Math.Round(arc.Location.Z));
        HitResult hit = Hit(arc.Guid, at) with
        {
            Component = new NetObjectReference(NetObjectReference.PathGuid, new NetObjectReference(arc.Guid), ComponentPath, 0x1234U),
            BoneName = new NetworkName("Head_01", 0),
        };
        BulletHitReport report = new(FunctionNames.ServerHandleClientHitOnPawn, 7, 19000f, [hit], [new BulletHitActor(hit.HitObject.Actor, arc.Location, 12.5f)]);

        session.ComponentCall(ControllerChannel, session.Player.Controller, BulletProxyCall.ComponentName, Block(report));

        BulletHit landed = Assert.Single(sink.Hits);
        Assert.Equal((session.Member.Id, FunctionNames.ServerHandleClientHitOnPawn, 7, BulletHitTarget.Arc, arc.Guid, 19000f),
            (landed.Shooter, landed.Function, landed.BulletId, landed.Target, landed.Actor, landed.RangeLeft));
        Assert.Same(arc, landed.Arc);
        Assert.Equal((ComponentPath, at, (Vector3D?)arc.Location), (landed.Component, landed.ImpactPoint, landed.ActorLocation));
        Assert.Equal((1, 0, 0, 0, 0), session.Channels.BulletHitCounts);
        Assert.DoesNotContain("path:" + BulletProxyCall.ComponentName, session.Channels.IgnoredCalls.Keys);
        Assert.Contains("arc #0 wasp", Assert.Single(session.Raid.BulletHits.Events), StringComparison.Ordinal);
        Assert.StartsWith($"{session.Member.Id} ", Assert.Single(session.Raid.BulletHits.RawPayloads), StringComparison.Ordinal);
    }

    [Fact]
    public void Hits_off_the_arcs_are_sorted_and_undecoded_calls_are_counted_not_rejected()
    {
        ScriptedPlayer session = new();
        session.Possess();
        RecordingSink sink = new();
        session.Raid.BulletHits.Sink = sink;
        Vector3D at = session.Member.Spawn.Location;

        session.ComponentCall(ControllerChannel, session.Player.Controller, BulletProxyCall.ComponentName, Block(new BulletHitReport(FunctionNames.ServerHandleClientHit, 1, 5f, [Hit(0, at)], [])));
        session.ComponentCall(ControllerChannel, session.Player.Controller, BulletProxyCall.ComponentName, Block(new BulletHitReport(FunctionNames.ServerHandleClientHit, 2, 5f, [Hit(0x7FFF0000, at)], [])));
        session.ComponentCall(ControllerChannel, session.Player.Controller, BulletProxyCall.ComponentName, Payload(FunctionNames.ServerHandleClientHit, [0x01], 3));

        Assert.Equal([BulletHitTarget.World, BulletHitTarget.Unresolved], sink.Hits.Select(hit => hit.Target));
        Assert.Equal((0, 0, 1, 1, 1), session.Channels.BulletHitCounts);
        Assert.Contains("undecoded", session.Raid.BulletHits.Events[^1], StringComparison.Ordinal);
    }

    [Fact]
    public void Each_hit_of_a_report_on_another_players_pawn_damages_that_player_and_one_on_the_shooters_own_pawn_nobody()
    {
        ScriptedPlayer shooter = new(loadout: WeaponTests.WithWeapons());
        shooter.Possess();
        ScriptedPlayer victim = new(shooter, 43);
        victim.Possess();
        Vector3D at = victim.Member.Spawn.Location;
        HitResult[] hits =
        [
            Hit(victim.Player.Pawn, at) with { BoneName = new NetworkName("spine_03", 0) },
            Hit(victim.Player.Pawn, at) with { BoneName = new NetworkName("thigh_l", 0) },
            Hit(shooter.Player.Pawn, at),
        ];

        shooter.ComponentCall(ControllerChannel, shooter.Player.Controller, BulletProxyCall.ComponentName, Block(new BulletHitReport(FunctionNames.ServerHandleClientPenetrationHits, 1, 5f, hits, [])));

        Assert.Equal((0, 2, 1, 0, 0), shooter.Channels.BulletHitCounts);
        Assert.Contains($"player {victim.Member.Id} ", shooter.Raid.BulletHits.Events[0], StringComparison.Ordinal);
        Assert.Equal((2, 0), (victim.Member.Hits.End, shooter.Member.Hits.End));
        Assert.Equal(victim.Member.Vitals.MaxHealth - victim.Member.Hits.Since(0).Sum(hit => hit.Outcome.HealthDealt), victim.Member.Vitals.Health, 1e-9);
        Assert.True(shooter.Member.Vitals.IsFullHealth);
    }

    [Fact]
    public void Only_the_first_bullet_calls_keep_their_raw_content()
    {
        ScriptedPlayer session = new();
        session.Possess();
        for (int index = 0; index < BulletHits.RawPayloadLimit + 3; index++)
        {
            session.ComponentCall(ControllerChannel, session.Player.Controller, BulletProxyCall.ComponentName, Block(new BulletHitReport(FunctionNames.ServerHandleClientHit, index + 1, 5f, [Hit(0, default)], [])));
        }

        Assert.Equal(BulletHits.RawPayloadLimit, session.Raid.BulletHits.RawPayloads.Count);
        Assert.Equal(BulletHits.RawPayloadLimit + 3, session.Raid.BulletHits.Events.Count);
    }

    private static HitResult Hit(ulong actor, Vector3D at) => new()
    {
        BlockingHit = true,
        Location = at,
        ImpactPoint = at,
        Normal = new Vector3D(0, 0, 1),
        ImpactNormal = new Vector3D(0, 0, 1),
        TraceStart = at with { X = at.X - 1000 },
        TraceEnd = at with { X = at.X + 1000 },
        HitObject = ActorInstanceHandle.Of(actor),
    };

    private static ActorContentBlock Block(BulletProxyCall call)
    {
        BitWriter parameters = new();
        call.WriteParameters(parameters);
        return Payload(call.Function, parameters.ToArray(), parameters.Length);
    }

    private static ActorContentBlock Payload(string function, byte[] parameters, long bits)
    {
        BitWriter block = new();
        new ActorFieldPayload(s_table.Field(function).Index, parameters, bits).Write(block, s_table.Count);
        return new ActorContentBlock(block.ToArray(), block.Length, false);
    }

    private sealed class RecordingSink : IBulletHitSink
    {
        public List<BulletHit> Hits { get; } = [];

        public void Hit(BulletHit hit) => Hits.Add(hit);
    }
}
