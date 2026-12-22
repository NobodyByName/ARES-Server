using System.Numerics;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

public sealed class PlayerFlareTests
{
    private const double Step = 0.25;

    [Fact]
    public void Going_down_fires_a_launcher_on_the_character_then_a_flare_that_climbs_and_both_are_destroyed_on_time()
    {
        (ScriptedPlayer session, double at) = Ready();
        session.Sent.Clear();
        Assert.True(session.Member.Vitals.Down());
        WorldFlare flare = Assert.Single(session.Raid.Flares.All);
        Assert.Equal((session.Player.Pawn, session.Principal.UserId, at), (flare.Pawn, flare.Player, flare.FiredAt));

        // The launcher opens on a flare channel at once: attached above the character, its class default exported first.
        for (int step = 0; step < 3; step++)
        {
            session.Service(at += 0.05);
        }

        Assert.True(session.Channels.HasFlareLauncher(0));
        ChannelRange channels = session.Raid.Channels.Flares;
        Assert.Contains(session.Sent, bunch => bunch.PackageExports && ExportRoots(bunch).SequenceEqual([session.Raid.Flares.LauncherArchetype, session.Raid.Flares.FlareArchetype]));
        ChannelBunch launcherOpen = Assert.Single(session.Sent, bunch => Opens(bunch, flare.Launcher));
        Assert.True(channels.Contains(launcherOpen.Channel));
        (ActorSpawn launcherSpawn, DownedFlareProperties launcher) = Open(session, launcherOpen, DownedFlares.LauncherActorClass);
        Assert.Equal(new ActorSpawn(flare.Launcher, session.Raid.Flares.LauncherArchetype, 0, flare.LauncherLocation), launcherSpawn);
        Assert.Equal(new DownedFlareProperties
        {
            Role = NetRole.Authority,
            RemoteRole = NetRole.SimulatedProxy,
            AttachParent = session.Player.Pawn,
            LocationOffset = new Vector3D(0, 0, 100),
            RelativeScale = new Vector3D(1, 1, 1),
            TotalTime = 35,
        }, launcher);

        // Half a second after the launcher, the flare opens at a hundredth of its size, then climbs with unreliable updates.
        while (at < flare.FiredAt + DownedFlares.FlareDelay + 1)
        {
            session.Service(at += 0.05);
        }

        Assert.True(session.Channels.HasFlare(0));
        flare = session.Raid.Flares.All[0];
        ChannelBunch flareOpen = Assert.Single(session.Sent, bunch => Opens(bunch, flare.Flare));
        (ActorSpawn flareSpawn, DownedFlareProperties opened) = Open(session, flareOpen, DownedFlares.FlareActorClass);
        Assert.Equal((new Vector3D(0.01, 0.01, 0.01), flare.Flare), (flareSpawn.Scale, flareSpawn.Guid));
        Assert.Equal((NetRole.Authority, NetRole.SimulatedProxy, 35.0, true), (opened.Role, opened.RemoteRole, opened.TotalTime, opened.Movement!.RepPhysics));
        // It spawns where it is at its open, within the first service steps of its climb.
        Assert.InRange(flareSpawn.Location.Z, flare.Origin!.Value.Z, flare.Origin.Value.Z + 300);
        List<DownedFlareProperties> updates = [.. session.Sent.Where(bunch => bunch.Channel == flareOpen.Channel && bunch is { Opened: false, Sequence: null, PayloadBits: > 0 })
            .Select(bunch => Update(session, bunch))];
        Assert.True(updates.Count >= 5);
        Assert.All(updates.Zip(updates.Skip(1)), pair => Assert.True(pair.Second.Movement!.Location.Z > pair.First.Movement!.Location.Z));
        Assert.All(updates, update => Assert.True(update.Movement!.LinearVelocity.Z > 2000));

        // The launcher goes three seconds after its spawn, the flare at the end of its lifetime.
        while (at < flare.LauncherEndsAt + 0.2)
        {
            session.Service(at += Step);
        }

        Assert.Equal(Bunches.Destroyed, session.Sent.Last(bunch => bunch.Channel == launcherOpen.Channel).CloseReason);
        Assert.False(session.Channels.HasFlareLauncher(0));
        Assert.True(session.Channels.HasFlare(0));
        Assert.Equal(session.Raid.Flares.All[0].LaunchedAt + TestGameData.Raid.DownedFlare.LifetimeSeconds, session.Raid.Flares.All[0].EndsAt, 6);
        while (at < flare.LaunchedAt + TestGameData.Raid.DownedFlare.LifetimeSeconds + 0.5)
        {
            session.Service(at += Step);
        }

        Assert.Equal(Bunches.Destroyed, session.Sent.Last(bunch => bunch.Channel == flareOpen.Channel).CloseReason);
        Assert.Equal(0, session.Channels.FlareChannelsInUse);
    }

    [Fact]
    public void A_flare_far_beyond_its_classes_cull_distance_still_reaches_every_player_and_names_no_character_the_client_lacks()
    {
        (ScriptedPlayer session, double at) = Ready();
        Assert.Null(session.Raid.Flares.CullDistance);
        Vector3D far = session.Member.Spawn.Location with { X = session.Member.Spawn.Location.X + (3 * DownedFlares.NetCullDistance) };
        WorldFlare flare = session.Raid.Flares.Fire(7, 0x99, far, at)!;
        session.Sent.Clear();
        for (int step = 0; step < 3; step++)
        {
            session.Service(at += 0.05);
        }

        Assert.True(session.Channels.HasFlareLauncher(flare.Index));
        (_, DownedFlareProperties launcher) = Open(session, Assert.Single(session.Sent, bunch => Opens(bunch, flare.Launcher)), DownedFlares.LauncherActorClass);
        Assert.Equal((null, null, null, 35.0), (launcher.AttachParent, launcher.LocationOffset, launcher.RelativeScale, launcher.TotalTime));
    }

    [Fact]
    public void A_raider_going_down_again_within_the_cooldown_fires_no_second_flare()
    {
        (ScriptedPlayer session, double at) = Ready();
        Assert.True(session.Member.Vitals.Down());
        session.Service(at += 1);
        Assert.True(session.Member.Vitals.Revive());
        session.Service(at += DownedFlares.Cooldown - 2);
        Assert.True(session.Member.Vitals.Down());
        WorldFlare first = Assert.Single(session.Raid.Flares.All);
        Assert.StartsWith("cooldown 42", session.Raid.Flares.Events[^1], StringComparison.Ordinal);

        Assert.True(session.Member.Vitals.Revive());
        session.Service(at + 2);
        Assert.True(session.Member.Vitals.Down());
        Assert.Equal(2, session.Raid.Flares.All.Count);
        Assert.NotEqual(first.Launcher, session.Raid.Flares.All[1].Launcher);
    }

    [Fact]
    public void A_flare_follows_the_flight_and_drifts_in_its_direction()
    {
        (ScriptedPlayer session, double at) = Ready();
        WorldFlares flares = session.Raid.Flares;
        WorldFlare fired = flares.Fire(7, 0x99, new Vector3D(1000, 2000, 300), at)!;
        Assert.Equal(new Vector3D(1000, 2000, 400), fired.LauncherLocation);
        Assert.Equal(1, Math.Sqrt((fired.Drift.X * fired.Drift.X) + (fired.Drift.Y * fired.Drift.Y)), 9);
        Assert.InRange(fired.PeakSideSpeed, 2000, 3300);
        Assert.Null(flares.Fire(7, 0x99, default, at + DownedFlares.Cooldown));

        flares.Advance(at + 0.4);
        Assert.Null(flares.All[^1].Origin);
        flares.Advance(at + 0.5);
        WorldFlare flare = flares.All[^1];
        Assert.Equal(fired.LauncherLocation, flare.Origin);
        Assert.Null(flare.StuckAfter);

        FlareState start = flares.State(flare, flare.LaunchedAt);
        Assert.Equal((fired.LauncherLocation, default(Vector3D), (double?)null), (start.Location, start.Velocity, start.FizzleOutValue));
        FlareState high = flares.State(flare, flare.LaunchedAt + 20);
        Assert.Equal(TestGameData.Raid.DownedFlare.Height(20), high.Location.Z - flare.Origin!.Value.Z, 6);
        double drift = flare.PeakSideSpeed * TestGameData.Raid.DownedFlare.SideDistanceShare(20);
        Assert.Equal(flare.Origin.Value.X + (flare.Drift.X * drift), high.Location.X, 6);
        Assert.Equal(flare.Origin.Value.Y + (flare.Drift.Y * drift), high.Location.Y, 6);
        Assert.Equal(new Vector3D(0, 0, -999), high.Velocity);
    }

    [Fact]
    public void A_flare_under_a_ceiling_sticks_there_then_fizzles_out_and_is_destroyed()
    {
        Vector3D root = new(5000, 5000, 1000);
        const double Ceiling = 1600;
        ScriptedPlayer session = new(collision: CeilingAt(root with { Z = Ceiling }));
        WorldFlares flares = session.Raid.Flares;
        const double At = 100;
        _ = flares.Fire(7, 0x99, root, At);
        flares.Advance(At + DownedFlares.FlareDelay);
        WorldFlare flare = flares.All[^1];

        // Stopped 10 cm below the ceiling, two seconds stuck, then three seconds of fizzle.
        double stuck = Assert.IsType<double>(flare.StuckAfter);
        Assert.Equal(Ceiling - 10 - (root.Z + 100), TestGameData.Raid.DownedFlare.Height(stuck), 3);
        Assert.Equal(flare.LaunchedAt + stuck + DownedFlares.TimeStuckThreshold + DownedFlares.FizzleOutTime, flare.EndsAt, 6);
        FlareState stopped = flares.State(flare, flare.LaunchedAt + stuck + 1);
        Assert.Equal(Ceiling - 10, stopped.Location.Z, 3);
        Assert.Equal((default(Vector3D), (double?)null), (stopped.Velocity, stopped.FizzleOutValue));
        Assert.Equal(1500, flares.State(flare, flare.LaunchedAt + stuck + 3.5).FizzleOutValue!.Value, 6);
        Assert.Equal(0, flares.State(flare, flare.LaunchedAt + stuck + 5).FizzleOutValue);
        Assert.False(WorldFlares.FlareExists(flare, flare.EndsAt));
    }

    private static (ScriptedPlayer Session, double At) Ready()
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout());
        session.Possess();
        (uint frame, double at) = session.Settle(30, 100);
        for (int step = 0; step < 10; step++)
        {
            session.Input(frame, frame + 3, position: session.Member.Spawn.Location);
            session.Service(at = Math.Max(at + 0.1, 100 + SpawnInEffect.Seconds + (0.1 * step)));
            frame += 3;
        }

        return (session, at);
    }

    private static MapCollision CeilingAt(Vector3D bottom)
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        int slab = builder.AddBody(SyntheticMaps.Body("ceiling", boxes: [SyntheticMaps.Box(new Vector3(1000, 1000, 10))]));
        builder.AddPlacement(slab, cell, SyntheticMaps.At(bottom.X, bottom.Y, bottom.Z + 10), CollisionChannelMask.Of(CollisionChannel.PhysicsBody));
        return builder.Build();
    }

    private static IReadOnlyList<ulong> ExportRoots(ChannelBunch bunch) => ObjectExports.Read(new BitReader(bunch.Payload, bunch.PayloadBits)).Roots;

    // Whether a bunch opens a channel spawning the actor.
    private static bool Opens(ChannelBunch bunch, ulong actor)
    {
        if (!bunch.Opened || bunch.CloseReason is not null || !bunch.MustBeMapped)
        {
            return false;
        }

        BitReader reader = new(bunch.Payload, bunch.PayloadBits);
        MustMapGuids.Read(reader);
        return NetGuid.Read(reader) == actor;
    }

    // The spawn and properties of the bunch that opens a launcher's or flare's channel.
    private static (ActorSpawn Spawn, DownedFlareProperties Properties) Open(ScriptedPlayer session, ChannelBunch bunch, string actorClass)
    {
        BitReader reader = new(bunch.Payload, bunch.PayloadBits);
        MustMapGuids.Read(reader);
        ActorSpawn spawn = new(NetGuid.Read(reader), NetGuid.Read(reader), NetGuid.Read(reader), Vector(reader) ?? default);
        Assert.False(reader.ReadBit());
        spawn = spawn with { Scale = Vector(reader), Velocity = Vector(reader) };
        ActorContentBlock block = ActorContentBlock.Read(reader);
        Assert.Equal(0, reader.Remaining);
        return (spawn, Properties(session, block, actorClass));
    }

    private static DownedFlareProperties Update(ScriptedPlayer session, ChannelBunch bunch)
    {
        BitReader reader = new(bunch.Payload, bunch.PayloadBits);
        ActorContentBlock block = ActorContentBlock.Read(reader);
        Assert.Equal(0, reader.Remaining);
        return Properties(session, block, DownedFlares.FlareActorClass);
    }

    private static DownedFlareProperties Properties(ScriptedPlayer session, ActorContentBlock block, string actorClass)
    {
        Dictionary<ulong, string> objects = new() { [session.Player.Pawn] = PlayerClasses.Pawn.Class };
        return DownedFlareProperties.FromValues(new PropertyCodec(new ValueCodec(GameReplication.Catalog, [KnownEnums.NetRole], objects))
            .Decode(new PropertyLayout(GameReplication.Catalog, actorClass), block, swapActorRoles: false));
    }

    private static Vector3D? Vector(BitReader reader)
    {
        if (!reader.ReadBit())
        {
            return null;
        }

        Assert.False(reader.ReadBit());
        return new Vector3D(Double(reader), Double(reader), Double(reader));

        static double Double(BitReader source) => BitConverter.UInt64BitsToDouble(source.ReadBits(64));
    }
}
