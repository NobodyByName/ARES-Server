using System.Runtime.CompilerServices;
using Ares.Common.Game.Inventory;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>
/// The way to the lift inside the fallen Emperor: the gate switches the electric field on, the weak points switch it off, and
/// what every client gets of it.
/// </summary>
public sealed class EmperorInteriorTests
{
    private const double Delay = 2;
    private const double Turn = 2;
    private const double Ride = 8;
    private const int First = 0;
    private const int Second = 1;
    private const int Later = 2;

    private static EmperorInterior Design { get; } = new(
        "/Game/Cell/Emperor",
        "Gate",
        new EmperorField("Field", Turn, 4),
        [new EmperorRelay("Relay_1", "/Game/BP_Relay.BP_Relay_C", ["Point_1", "Point_2"], 2, Delay, ["Point_3"]), new EmperorRelay("Relay_2", "/Game/BP_Relay.BP_Relay_C", ["Point_3"], 1, 0, [])],
        [new EmperorWeakPoint("Point_1", new Vector3D(100, 0, 0), 100, true), new EmperorWeakPoint("Point_2", new Vector3D(200, 0, 0), 100, true), new EmperorWeakPoint("Point_3", new Vector3D(300, 0, 0), 100, false)],
        [new PassivePlatform("/Game/Cell/Emperor", "Lift", Ride)]);

    [Fact]
    public void The_gate_switches_the_field_on_and_the_weak_points_switch_it_off_for_good()
    {
        StrongBox<bool> unlocked = new();
        EmperorInteriorStates states = new(Design, () => unlocked.Value);
        states.Advance(10);
        Assert.Equal((false, false, "field=waits for the gate counted=0/0"), (states.FieldOn, states.Told(states.Field), states.Describe()));
        unlocked.Value = true;
        states.Advance(20);
        Assert.Equal((true, true), (states.FieldOn, states.Told(states.Field)));
        Assert.Equal((20, EmperorInteriorMembers.NoTime), (states.View(states.Field).TurnsSince, states.View(states.Field).RestsSince));

        // The last one does not show yet, so nothing hurts it.
        states.Hurt(Later, 1000, 21);
        states.Hurt(First, 1000, 21);
        states.Hurt(Second, 60, 21);
        states.Advance(25);
        Assert.Equal((false, true, false), (states.Vulnerable(First), states.Vulnerable(Second), states.Vulnerable(Later)));
        states.Hurt(Second, 60, 30);
        states.Advance(30 + Delay - 0.1);
        Assert.False(states.Vulnerable(Later));
        states.Advance(30 + Delay);
        Assert.True(states.Vulnerable(Later));
        Assert.True(states.FieldOn);

        states.Hurt(Later, 1000, 40.2);
        states.Advance(40.2);
        Assert.Equal((false, true), (states.FieldOn, states.Told(states.Field)));

        // It looks as it did at first every quarter of a turn, and comes to rest from there.
        Assert.Equal((20, 40.5), (states.View(states.Field).TurnsSince, states.View(states.Field).RestsSince));
        Assert.Equal(SignalState.Inactive, states.View(states.Field).Signal.State);
        states.Advance(600);
        Assert.Equal("field=off counted=2/1", states.Describe());
    }

    /// <summary>Raiders with a good aim can destroy them all through the bars before anyone unlocks the gate.</summary>
    [Fact]
    public void Weak_points_destroyed_before_the_gate_opens_switch_the_field_off_as_soon_as_it_is_on()
    {
        StrongBox<bool> unlocked = new();
        EmperorInteriorStates states = new(Design, () => unlocked.Value);
        states.Hurt(First, 100, 1);
        states.Hurt(Second, 100, 1);
        states.Advance(5);
        states.Hurt(Later, 100, 6);
        states.Advance(10);
        unlocked.Value = true;
        states.Advance(11);
        Assert.False(states.FieldOn);
        Assert.True(states.Told(states.Field));
    }

    [Fact]
    public void The_lift_goes_back_and_forth_from_the_start_and_everybody_has_it_at_the_same_place()
    {
        EmperorInteriorStates states = new(Design, () => false);
        Assert.Equal((MovablePlatformState.MovingToEnd, 0.0), At(0));
        Assert.Equal((MovablePlatformState.MovingToEnd, 0.0), At(Ride - 0.1));
        Assert.Equal((MovablePlatformState.MovingToStart, Ride), At(Ride));
        Assert.Equal((MovablePlatformState.MovingToEnd, 10 * Ride), At((10 * Ride) + 3));
        return;

        (MovablePlatformState State, double Since) At(double world)
        {
            states.Advance(world);
            PlatformState platform = states.View(0).Platform;
            return (platform.State, platform.ChangedAt);
        }
    }

    [RealDataFact]
    public void The_way_to_the_lift_reads()
    {
        MapData map = Game().Map;
        EmperorInterior interior = map.EmperorInterior!;
        DoorPlacement gate = Assert.Single(map.Doors, door => door.Cell == interior.Cell && door.Actor == interior.Gate);
        Assert.True(gate.StartAsLocked);
        Assert.Equal(2, interior.Relays.Length);
        Assert.Equal([(4, 2.0, 4), (4, 0.0, 0)], interior.Relays.Select(relay => (relay.Required, relay.DelaySeconds, relay.Shows.Length)));
        Assert.Equal(8, interior.WeakPoints.Length);
        Assert.Equal(interior.Relays[0].Counts.Order(), interior.WeakPoints.Where(point => point.StartsExposed).Select(point => point.Actor).Order());
        Assert.Equal(interior.Relays[0].Shows.Order(), interior.Relays[1].Counts.Order());
        Assert.Equal(Ride, Assert.Single(interior.Platforms, platform => platform.Actor.StartsWith("BP_MovablePlatform_Collector_Elevator", StringComparison.Ordinal)).Seconds);
    }

    [RealDataFact]
    public void Everybody_gets_the_field_and_the_weak_points_as_they_are_who_comes_later_too()
    {
        ScriptedRaiders raid = new(Player());
        RaidWorld world = raid.First.Raid;
        EmperorInteriorStates states = world.Emperor!;
        ScriptedPlayer other = Join(43);
        raid.First.ReportVisible((states.Design.Cell, true, false));
        raid.Run(1);
        int field = Channel(states.Field);
        int[] points = [.. Enumerable.Range(0, states.Design.WeakPoints.Length).Select(point => Channel(states.WeakPoint(point))).Order()];
        Assert.All((ScriptedPlayer[])[raid.First, other], raider =>
        {
            int[] opened = [.. raider.Sent.Where(bunch => bunch.Opened).Select(bunch => bunch.Channel).Order()];
            Assert.DoesNotContain(field, opened);
            Assert.Equal(points, opened.Where(points.Contains));
        });

        Assert.True(world.DoorStates.Unlock(world.GameData.Map.Doors.Index().First(door => door.Item.Actor == states.Design.Gate).Index));
        raid.Run(0.5);
        Assert.All((ScriptedPlayer[])[raid.First, other], raider => Assert.Single(raider.Sent, bunch => bunch.Channel == field && bunch.Opened));
        Assert.Contains("field=on", other.Channels.EmperorInterior, StringComparison.Ordinal);

        Destroy(raid, 0);
        raid.Run(Delay + 0.5);
        int relay = Channel(states.Relay(0));
        Assert.All((ScriptedPlayer[])[raid.First, other], raider => Assert.Equal(5, raider.Sent.Count(bunch => bunch.Channel == relay)));
        int shown = Channel(states.WeakPoint(IndexOf(states, states.Design.Relays[1].Counts[0])));
        Assert.Equal(2, other.Sent.Count(bunch => bunch.Channel == shown));
        Destroy(raid, 1);
        raid.Run(0.5);
        Assert.Equal(2, other.Sent.Count(bunch => bunch.Channel == field));
        Assert.Contains("field=off counted=4/4", other.Channels.EmperorInterior, StringComparison.Ordinal);

        // Everything in the state it has now. Their client has the weak points from its level, so each goes away at once.
        ScriptedPlayer late = Join(44);
        raid.Run(1);
        Assert.Equal(1, late.Sent.Count(bunch => bunch.Channel == field));
        Assert.Equal(OpenOf(states.Field).Payload, late.Sent.Single(bunch => bunch.Channel == field).Payload);
        Assert.All(Enumerable.Range(0, states.Design.WeakPoints.Length), point => Assert.Equal([true, false],
            late.Sent.Where(bunch => bunch.Channel == Channel(states.WeakPoint(point))).Select(bunch => bunch.Opened)));
        return;

        int Channel(int device) => world.Channels.EmperorDevices.Channel(device);

        ChannelBunch OpenOf(int device)
        {
            ChannelBunch open = late.Sent.Single(bunch => bunch.Channel == Channel(device) && bunch.Opened);
            return world.EmperorCatalog!.OpenBunch(device, open.Channel, open.Sequence!.Value, states.View(device));
        }

        ScriptedPlayer Join(long id)
        {
            ScriptedPlayer player = raid.Join(id);
            player.ReportVisible((states.Design.Cell, true, false));
            return player;
        }
    }

    [RealDataFact]
    public void A_bullet_and_an_explosion_hurt_a_weak_point_that_shows()
    {
        ScriptedPlayer player = Player(RealMaps.Collision(GameNames.Maps.PendolaPass), FirearmRig.Loadout("DA_Item_AssaultRifle_Burst_01", 20));
        player.Possess();
        player.Settle(30, 100);
        RaidWorld world = player.Raid;
        EmperorInteriorStates states = world.Emperor!;
        int shown = IndexOf(states, states.Design.Relays[0].Counts[0]);
        int hidden = IndexOf(states, states.Design.Relays[1].Counts[0]);
        for (int shot = 0; shot < 30; shot++)
        {
            Hit(hidden, 0);
            Hit(shown, 1500);
        }

        Assert.True(states.Vulnerable(shown));
        for (int shot = 0; shot < 30 && states.Vulnerable(shown); shot++)
        {
            Hit(shown, 0);
        }

        Assert.False(states.Vulnerable(shown));
        Assert.True(states.View(states.WeakPoint(shown)).Destroyed);
        Assert.False(states.View(states.WeakPoint(hidden)).Destroyed);

        int blasted = IndexOf(states, states.Design.Relays[0].Counts[1]);

        // They are on the outside of the column around the lift.
        Vector3D place = states.Places[blasted];
        Vector3D near = place with { X = place.X - ((-35995 - place.X) / 2), Y = place.Y - ((1586 - place.Y) / 2) };
        _ = world.Arcs.Explode(new ArcExplosion(0, "Test", [], 0, false, "", 0, 0, "", 0, "", [new ArcAttackDamage(ArcDamageType.Explosive, 1000)], new BlastArea("Area", 400, [], true), []),
            near, new RoundShooter(0, 0, 0, near, true), world.Clock());
        Assert.False(states.Vulnerable(blasted));
        return;

        void Hit(int point, double away)
        {
            Vector3D at = states.Places[point] with { Z = states.Places[point].Z + away };
            ulong actor = world.EmperorCatalog!.Actor(states.WeakPoint(point));
            HitResult hit = new() { BlockingHit = true, Location = at, ImpactPoint = at, TraceStart = at, TraceEnd = at, HitObject = ActorInstanceHandle.Of(actor) };
            world.BulletHits.Sink!.Hit(new BulletHit(player.Member.Id, "", 1, BulletHitTarget.World, actor, null, hit, 0, null, 0) { Shot = FirearmRig.InHand(player.Member.Inventory)! });
        }
    }

    /// <summary>The field lets nobody through while it is on, and raiders walk on its magnet once that does not turn any more.</summary>
    [RealDataFact]
    public void Nobody_gets_to_the_lift_while_the_field_is_on()
    {
        MapData map = Game().Map;
        EmperorInterior design = map.EmperorInterior!;
        StrongBox<bool> unlocked = new();
        EmperorInteriorStates states = new(design, () => unlocked.Value);
        DoorStates doors = new(map.Doors, []);
        CollisionWorld world = new(RealMaps.Trees(GameNames.Maps.PendolaPass)) { Doors = new DoorCollision(RealMaps.Collision(GameNames.Maps.PendolaPass), map.Doors, doors, others: [states]) };
        Vector3D outside = new(-35995 + 820, 1586, -11500);
        Assert.False(Blocked());
        unlocked.Value = true;
        states.Advance(10);
        Assert.True(Blocked());
        foreach (EmperorRelay relay in design.Relays)
        {
            foreach (string point in relay.Counts)
            {
                states.Hurt(IndexOf(states, point), 1000, 20);
            }

            states.Advance(30);
        }

        Assert.NotEmpty(world.Doors.TakeGone());
        states.Advance(40);
        Assert.False(Blocked());
        Assert.True(OnMagnet());
        return;

        bool Blocked() => world.SweepSphere(outside, outside with { X = outside.X - 400 }, 30, PlacementFlags.BlocksPawn) is not null;

        bool OnMagnet() => world.SweepSphere(outside with { X = -35995 + 400, Z = -11500 }, outside with { X = -35995 + 400, Z = -11690 }, 30, PlacementFlags.BlocksPawn) is not null;
    }

    private static RaidGameData Game()
    {
        RaidGameData game = RealMaps.Game(GameNames.Maps.PendolaPass);
        Assert.SkipWhen(game.LacksEmperorInterior, "the game data is older than what works inside the Emperor");
        return game;
    }

    private static ScriptedPlayer Player(MapCollision? collision = null, PlayerLoadout? loadout = null) => new(loadout: loadout, gameData: Game(), collision: collision) { Member = { Vanished = true } };

    private static int IndexOf(EmperorInteriorStates states, string point) => states.Design.WeakPoints.Index().First(placed => placed.Item.Actor == point).Index;

    private static void Destroy(ScriptedRaiders raid, int relay)
    {
        EmperorInteriorStates states = raid.First.Raid.Emperor!;
        foreach (string point in states.Design.Relays[relay].Counts)
        {
            states.Hurt(IndexOf(states, point), 1000, raid.World);
            raid.Run(0.2);
        }
    }
}
