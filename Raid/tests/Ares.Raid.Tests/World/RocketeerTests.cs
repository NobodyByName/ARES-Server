using System.Numerics;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

/// <summary>A Rocketeer fighting scripted players over a floor, through the raid's ARCs.</summary>
public sealed class RocketeerTests
{
    private const double Step = 1.0 / 30;
    private const ulong Target = 0x5151;
    private const ulong Other = 0x5252;
    private const double WallDistance = 1500;

    private static readonly Vector3D s_rocketeer = new(100000, 100000, 1700);

    // Thirty metres ahead of it and twelve lower.
    private static readonly Vector3D s_feet = new(103000, 100000, 500);

    private static ArcWeapon Launcher => TestGameData.Raid.ArcShooting.Weapon(Arcs.Rocketeer)!;

    [Fact]
    public void Its_launcher_fires_one_exploding_missile_and_no_weapon_is_left_out()
    {
        Assert.Empty(TestGameData.Raid.ArcShooting.Unsupported);
        Assert.Equal((ArcActivationPatternKind.Single, RocketeerLauncher.CapabilityId, RocketeerLauncher.StateMachineClass),
            (Launcher.Pattern.Kind, (byte)Launcher.CapabilityId, Launcher.StateMachineClass));
        Assert.Equal((4000.0, 0.0, 90.0), (Launcher.Ability.MuzzleSpeed, Launcher.Ability.GravityScale, Launcher.Damage.Amount));
        Assert.NotNull(Launcher.Missile);
        Assert.Null(TestGameData.Raid.ArcShooting.Weapon(Arcs.Wasp)!.Missile);
        Assert.Null(TestGameData.Raid.ArcShooting.Weapon(Arcs.Hornet)!.Missile);
    }

    [Fact]
    public void One_cycle_winds_up_fires_one_missile_without_a_bullet_and_cools_down()
    {
        Fight fight = new();
        fight.Player(Target, s_feet);
        fight.Until(() => fight.States().Any(state => state.State == RocketeerLauncher.States.Idle), 15);

        (double Time, CapabilityStatePath State)[] states = [.. fight.States()];
        TurretStates expected = RocketeerLauncher.States;
        Assert.Equal([expected.Windup, expected.Ready, expected.Shot, expected.Wait, expected.PatternEnd, expected.Cooldown, expected.Cooldown, expected.Idle],
            states.Select(state => state.State));
        ArcFireMessage[] messages = [.. fight.Arcs.FireLog(fight.Rocketeer).Since(0)];
        Assert.DoesNotContain(messages, message => message is ArcShotMessage or ArcActivationMessage);
        WorldMissile missile = Assert.Single(fight.Fired);
        double started = messages.OfType<ArcCapabilityEventMessage>().First(message => message.Event.Type == CapabilityEventType.Start).Time;
        Assert.InRange(missile.FiredAt - started, 1.2, 1.32);
        Assert.InRange(states[7].Time - missile.FiredAt, 1.75, 1.95);
    }

    [Fact]
    public void Its_missile_flies_straight_to_a_player_and_explodes_in_them()
    {
        Fight fight = new();
        fight.Player(Target, s_feet);
        fight.Until(() => fight.Fired.Count > 0, 15);
        WorldMissile missile = fight.Fired[0];
        Assert.InRange(ArcRoutes.Distance(missile.Muzzle, fight.Arcs.Pose(fight.Rocketeer).Location), 0, 250);
        Assert.InRange(missile.InitialVelocity.Length(), 3999, 4001);
        Vector3D before = missile.Location;
        fight.Run(0.2);
        Assert.InRange(ArcRoutes.Distance(before, missile.Location), 780, 820);
        Assert.Null(missile.EndedAt);
        Assert.Empty(fight.Blasts);

        fight.Until(() => missile.EndedAt is not null, 3);

        Assert.True(missile.Exploded);
        Assert.Equal(default, missile.Velocity);
        ArcBlastLanding blast = Assert.Single(fight.Blasts);
        Assert.Equal((fight.Rocketeer.Index, Target), (blast.Arc.Index, blast.Player.Target));
        Assert.InRange(blast.Player.Hit.Damage.Sum(part => part.Amount), 80, 90);
        Assert.Contains(fight.Arcs.DamageEvents, entry => entry.Name == WorldArcs.MissileEventName);
        fight.Until(() => !fight.Arcs.Missiles.Contains(missile), 6);
        Assert.Equal(1, fight.Blasts.Count(landed => landed == blast));
    }

    [Fact]
    public void Its_missile_explodes_on_the_wall_in_front_of_a_player_who_is_not_hurt()
    {
        Fight fight = new(wall: true);
        fight.Player(Target, s_feet);
        WorldMissile missile = fight.Launch(s_feet with { Z = s_feet.Z + 100 });
        fight.Until(() => missile.EndedAt is not null, 3);

        Assert.True(missile.Exploded);
        Assert.InRange(missile.Location.X, s_feet.X - WallDistance - 60, s_feet.X - WallDistance);
        Assert.Empty(fight.Blasts);
    }

    [Fact]
    public void Its_explosion_hurts_everyone_near_less_the_farther_they_are()
    {
        Fight fight = new();
        fight.Player(Target, s_feet);
        fight.Player(Other, s_feet with { Y = s_feet.Y + 250 });
        fight.Player(0x5353, s_feet with { Y = s_feet.Y + 700 });
        WorldMissile missile = fight.Launch(s_feet with { Z = s_feet.Z + 100 });
        fight.Until(() => missile.EndedAt is not null, 3);

        Dictionary<ulong, double> damage = fight.Blasts.ToDictionary(blast => blast.Player.Target, blast => blast.Player.Hit.Damage.Sum(part => part.Amount));
        Assert.Equal([Target, Other], damage.Keys.Order());
        Assert.InRange(damage[Other], 22, damage[Target] - 10);
    }

    [Fact]
    public void Its_explosion_damages_another_arc_but_not_itself()
    {
        Fight fight = new();
        WorldArc pop = fight.Arcs.Spawn(Arcs.Pop, s_feet with { Z = s_feet.Z + 40 }, default)!;
        fight.Run(0.5);
        WorldMissile missile = fight.Launch(fight.Arcs.Pose(pop).Location);
        fight.Until(() => missile.EndedAt is not null, 3);
        fight.Run(Step);

        Assert.True(fight.Arcs.IsWreck(pop));
        Assert.False(fight.Arcs.IsWreck(fight.Rocketeer));
    }

    [Theory]
    [InlineData("Thruster_L_01")]
    [InlineData("Thruster_R_01")]
    [InlineData("Thruster_L_02")]
    [InlineData("Thruster_R_02")]
    public void It_stays_up_and_fighting_with_one_thruster_gone(string bone)
    {
        Fight fight = new();
        fight.Player(Target, s_feet);
        fight.Run(5);
        fight.Arcs.Break(fight.Rocketeer, bone);
        int fired = fight.Fired.Count;
        double lowest = double.MaxValue;
        fight.Until(() =>
        {
            lowest = Math.Min(lowest, fight.Arcs.Pose(fight.Rocketeer).Location.Z - s_feet.Z);
            return false;
        }, 25, required: false);

        Assert.False(fight.Arcs.IsWreck(fight.Rocketeer));
        Assert.True(lowest > 265, $"it sank to {lowest:0} cm");
        Assert.True(fight.Fired.Count > fired, "it stopped shooting");
    }

    [Fact]
    public void Destroyed_it_falls_to_a_wreck_and_its_missile_in_flight_still_explodes()
    {
        Fight fight = new();
        fight.Player(Target, s_feet);
        fight.Until(() => fight.Fired.Count > 0, 15);
        Assert.True(fight.Arcs.Kill(fight.Rocketeer));
        fight.Run(15);

        Assert.True(fight.Arcs.IsWreck(fight.Rocketeer));
        Assert.True(fight.Arcs.WreckAtRest(fight.Rocketeer));
        Assert.InRange(fight.Arcs.Pose(fight.Rocketeer).Location.Z, s_feet.Z - 50, s_feet.Z + 400);
        Assert.True(Assert.Single(fight.Fired).Exploded);
    }

    [Fact]
    public void An_operator_places_it_clear_of_the_player_and_the_client_gets_it()
    {
        ScriptedPlayer session = new();
        session.Possess();
        (_, double at) = session.Settle(30, 100);
        Assert.Equal(AdminRefusal.None, session.Channels.SpawnArc(Arcs.Rocketeer, out WorldArc? arc));
        Vector3D feet = session.Member.Spawn.Location;
        double body = TestGameData.Raid.ArcPopulation.MovementOf(Arcs.Rocketeer)!.BodyRadius;
        Assert.InRange(ArcRoutes.Distance(arc!.Location, feet), 2 * body, 5 * body);
        Assert.True(arc.Location.Z - feet.Z > body);
        for (int step = 0; step < 10; step++)
        {
            session.Service(at += 0.1);
        }

        Assert.True(session.Channels.HasArc(arc.Index));
        Assert.Empty(session.Channels.ArcFailures);
    }

    [Fact]
    public void A_raid_can_spawn_it_naturally()
    {
        Assert.NotNull(TestGameData.Raid.ArcPopulation.MovementOf(Arcs.Rocketeer));
        Assert.Equal(25, TestGameData.Raid.ArcPopulation.Costs[Arcs.Rocketeer.Class.Class]);
        Assert.Contains(TestGameData.Raid.ArcSpawners, spawner => spawner.EnemyTypes.Contains(Arcs.Rocketeer.EnemyType));
    }

    // A Rocketeer held in combat on the target once there is one, the raid clock advanced a frame at a time.
    private sealed class Fight
    {
        private readonly List<ArcSensedPlayer> _players = [];
        private readonly CollisionWorld _world;
        private int _frame;

        public Fight(bool wall = false)
        {
            ScriptedPlayer session = new();
            _world = World(wall);
            Arcs = new WorldArcs(session.Raid.State.Replication, session.Raid.Imports, TestGameData.Raid.ArcMovement, _world, TestGameData.Raid.ArcDamage, 0,
                TestGameData.Raid.ArcAwareness)
            {
                Players = () => _players,
                Shooting = TestGameData.Raid.ArcShooting,
                RollingData = new ArcRollingData(TestGameData.Raid.ArcRolling, TestGameData.Raid.ArcSelfDestruct, TestGameData.Raid.Data.ArcExplosions.ByClass, null),
                Blast = new ArcBlast(_world, TestGameData.Raid.Map.PlayerStartCapsule),
                BlastLanded = Blasts.Add,
            };
            Rocketeer = Arcs.Spawn(Structs.Game.Enemies.Arcs.Rocketeer, s_rocketeer, default)!;
        }

        public WorldArcs Arcs { get; }

        public WorldArc Rocketeer { get; }

        public List<ArcBlastLanding> Blasts { get; } = [];

        public List<WorldMissile> Fired { get; } = [];

        public void Player(ulong target, Vector3D feet)
        {
            _players.Add(new ArcSensedPlayer(target, feet, default, CharacterStance.Stand, false, LocoMode.Still, null) { Status = PlayerStateStatus.Alive });
            if (target == Target)
            {
                Assert.True(Arcs.ForceAlertness(Rocketeer, new ArcForcedAlertness(ArcAiState.Combat, Target)));
            }
        }

        // Fires a missile at a point now, whatever the Rocketeer is doing.
        public WorldMissile Launch(Vector3D at)
        {
            Vector3D from = Arcs.Pose(Rocketeer).Location;
            Vector3 way = Vector3.Normalize(new Vector3((float)(at.X - from.X), (float)(at.Y - from.Y), (float)(at.Z - from.Z)));
            Vector3 velocity = way * (float)Launcher.Ability.MuzzleSpeed;
            ArcBulletImpact? impact = ArcBulletTrace.Trace(_world, from, velocity, (float)Launcher.Ability.Range, 0);
            return Arcs.LaunchMissile(Rocketeer, Launcher, from, velocity, _frame * Step,
                new ArcBulletFlight(from, velocity, Launcher.Ability.Range, 0, impact, TestGameData.Raid.ArcShooting.Profile(Structs.Game.Enemies.Arcs.Rocketeer)!));
        }

        public IEnumerable<(double Time, CapabilityStatePath State)> States() => Arcs.FireLog(Rocketeer).Since(0).OfType<ArcCapabilityStatesMessage>()
            .SelectMany(message => message.States.Select(state => (message.Time, state.State)));

        public void Run(double seconds) => Until(() => false, seconds, required: false);

        public void Until(Func<bool> done, double seconds, bool required = true)
        {
            for (int end = _frame + (int)Math.Round(seconds / Step); _frame < end;)
            {
                _frame++;
                Arcs.Advance(_frame * Step);
                Fired.AddRange(Arcs.Missiles.Where(missile => !Fired.Contains(missile)));
                if (done())
                {
                    return;
                }
            }

            Assert.False(required, $"not reached within {seconds} s");
        }

        // A floor at the players' feet and, when asked for, a wall between them and the Rocketeer.
        private static CollisionWorld World(bool wall)
        {
            MapCollisionBuilder builder = SyntheticMaps.Builder();
            int cell = builder.AddCell("/Game/Cell", []);
            PlacementFlags mask = CollisionChannelMask.Of(GameCollisionChannels.Minion) | CollisionChannelMask.Of(ArcWeaponDefaults.BulletTraceChannel)
                | CollisionChannelMask.Of(ArcExplosionDefaults.OcclusionTraceChannel) | CollisionChannelMask.Of(ArcExplosionDefaults.PartOcclusionTraceChannel);
            Add("/Game/Test/SM_Floor.SM_Floor", new Vector3(20000, 20000, 10), s_feet with { Z = s_feet.Z - 10 });
            if (wall)
            {
                Add("/Game/Test/SM_Wall.SM_Wall", new Vector3(10, 2000, 3000), s_feet with { X = s_feet.X - WallDistance });
            }

            return new CollisionWorld(builder.Build());

            void Add(string name, Vector3 half, Vector3D at)
            {
                CollisionBody box = SyntheticMaps.Body(name, boxes: [SyntheticMaps.Box(half)]) with { TraceFlag = CollisionTraceFlag.SimpleAsComplex };
                builder.AddPlacement(builder.AddBody(box), cell, SyntheticMaps.At(at.X, at.Y, at.Z), mask);
            }
        }
    }
}
