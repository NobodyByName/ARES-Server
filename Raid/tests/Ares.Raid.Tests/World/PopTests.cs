using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World;

/// <summary>A Pop on a floor among scripted players, through the raid's ARCs.</summary>
public sealed class PopTests
{
    private const double Step = 1.0 / 30;
    private const ulong Target = 0x5151;
    private const double FloorHeight = 500;

    private static readonly Vector3D s_pop = new(100000, 100000, FloorHeight + 200);
    private static readonly Vector3D s_feet = new(101500, 100000, FloorHeight);

    private static ArcExplosion Explosion => Assert.Single(TestGameData.Raid.Data.ArcExplosions.ByClass[Arcs.Pop.Class.Class].Explosions);

    [Fact]
    public void A_placed_pop_drops_to_the_floor()
    {
        Yard yard = new();
        yard.Run(2);

        ArcPose pose = yard.Pose(yard.Pop);
        Assert.InRange(pose.Location.Z, FloorHeight + 27.5, FloorHeight + 30.5);
        Assert.False(pose.Flying);
    }

    [Fact]
    public void One_that_falls_out_of_the_map_is_gone()
    {
        Yard yard = new();
        WorldArc beyond = yard.Arcs.Spawn(Arcs.Pop, s_pop with { X = s_pop.X + 30000 }, default)!;
        yard.Until(() => yard.Arcs.All[beyond.Index].Destroyed, 60);
        yard.Run(1);

        Assert.False(yard.Arcs.All[yard.Pop.Index].Destroyed);
        Assert.Empty(yard.Blasts);
    }

    [Fact]
    public void Idle_it_roams_near_its_home()
    {
        Yard yard = new();
        double farthest = 0;
        yard.Until(() =>
        {
            farthest = Math.Max(farthest, ArcRoutes.Distance(yard.Pose(yard.Pop).Location, s_pop));
            return false;
        }, 60, required: false);

        Assert.InRange(farthest, 200, 2200);
        Assert.Empty(yard.Blasts);
    }

    [Fact]
    public void It_chases_its_target_stops_beside_it_and_explodes_once()
    {
        Yard yard = new();
        yard.Player(s_feet);
        yard.Fight(yard.Pop);
        double fastest = 0;
        yard.Until(() =>
        {
            fastest = Math.Max(fastest, Speed(yard.Pose(yard.Pop).Velocity));
            return yard.Arcs.IsWreck(yard.Pop);
        }, 15);

        TurretStates states = PopSelfDestruct.States;
        Assert.InRange(fastest, 700, 1250);
        Assert.Equal([states.Windup, states.Ready, states.Shot, states.Wait, states.PatternEnd], yard.States().Select(state => state.State));
        Assert.InRange(yard.Now - yard.States().First().Time, 0.65, 0.8);
        ArcBlastLanding blast = Assert.Single(yard.Blasts);
        Assert.Equal((yard.Pop.Index, Target), (blast.Arc.Index, blast.Player.Target));
        Assert.InRange(blast.Player.Hit.Damage.Sum(part => part.Amount), 48, 60);

        ArcExplosions exploded = ArcExplosions.Read(yard.Arcs.State(yard.Pop)[PopArc.ExplosionsSlot].Value);
        Assert.Equal(PopArc.FramePartId, Assert.Single(exploded.Explosions).AffectedPartId);
        yard.Run(10);
        Assert.Single(yard.Blasts);
    }

    [Fact]
    public void Destroyed_before_it_explodes_it_does_not_go_off()
    {
        Yard yard = new();
        yard.Player(s_feet);
        yard.Fight(yard.Pop);
        yard.Until(() => yard.States().Any(), 15);
        Assert.True(yard.Arcs.Kill(yard.Pop));
        yard.Run(5);

        Assert.True(yard.Arcs.IsWreck(yard.Pop));
        Assert.True(yard.Arcs.WreckAtRest(yard.Pop));
        Assert.Empty(yard.Blasts);
        Assert.Empty(ArcExplosions.Read(yard.Arcs.State(yard.Pop)[PopArc.ExplosionsSlot].Value).Explosions);
        Assert.Contains(yard.Arcs.DamageEvents, entry => entry.Entry.Contains("cause Operator", StringComparison.Ordinal));
    }

    [Fact]
    public void Its_explosion_destroys_a_pop_beside_it_without_setting_it_off()
    {
        Yard yard = new();
        yard.Player(s_feet);
        yard.Fight(yard.Pop);
        yard.Until(() => yard.States().Any(), 15);
        // Placed this late, it has no time to set itself off first.
        Vector3D beside = yard.Pose(yard.Pop).Location;
        WorldArc other = yard.Arcs.Spawn(Arcs.Pop, beside with { Y = beside.Y + 100 }, default)!;
        yard.Until(() => yard.Arcs.IsWreck(yard.Pop), 2);

        Assert.True(yard.Arcs.IsWreck(other));
        yard.Run(3);
        Assert.Equal(yard.Pop.Index, Assert.Single(yard.Blasts).Arc.Index);
    }

    [Fact]
    public void A_bullet_knocks_it_away()
    {
        Yard yard = new();
        yard.Run(2);
        Assert.True(yard.Arcs.ApplyBulletHit(yard.Pop, yard.Pose(yard.Pop).Location, new Vector3D(0, 1, 0), ForceMagnitude.Small));
        yard.Run(2 * Step);

        Assert.True(yard.Pose(yard.Pop).Velocity.Y > 50);
    }

    [Fact]
    public void What_clients_receive_shows_the_rolling_ball_and_where_it_faces()
    {
        Yard yard = new();
        yard.Player(s_feet);
        yard.Fight(yard.Pop);
        yard.Until(() => Speed(yard.Pose(yard.Pop).Velocity) > 600, 10);
        IReadOnlyDictionary<int, PendulumSlot> state = yard.Arcs.State(yard.Pop);
        ArcPose pose = yard.Pose(yard.Pop);

        ArcGroundTransform transform = ArcGroundTransform.Read(state[Arcs.Pop.Blackboard.TransformSlot].Value);
        Assert.InRange(ArcRoutes.Distance(pose.Location, transform.Location), 0, 0.2);
        // Rolling along X, it spins about Y: forward over the top.
        Assert.InRange(transform.AngularVelocity.Y, pose.Velocity.X / 28.5 * 0.9, pose.Velocity.X / 28.5 * 1.1);
        ArcPartFacing facing = Assert.Single(ArcPartFacing.Read(state[Arcs.Pop.Blackboard.TurretAimSlot].Value));
        Assert.Equal(PopArc.CenterAxisPartId, facing.PartId);
        Assert.InRange(facing.Rotation.Yaw, -15, 15);
        ArcAnimations animations = ArcAnimations.Read(state[PopArc.AnimationsSlot].Value);
        Assert.Equal(ArcAnimationPlayMode.Forward, animations.Animations[PopArc.AlertedAnimation].PlayMode);
    }

    [Fact]
    public void The_shipped_pop_moves_as_its_default_profile_says()
    {
        ArcRollingProfile shipped = TestGameData.Raid.ArcRolling[Arcs.Pop];
        ArcRollingProfile expected = ArcRollingProfile.Default;
        Assert.Equal(expected.HitMultipliers.OrderBy(pair => pair.Key), shipped.HitMultipliers.OrderBy(pair => pair.Key));
        Assert.Equal(expected.SlopeFactors, shipped.SlopeFactors);
        Assert.Equal(expected, shipped with { HitMultipliers = expected.HitMultipliers, SlopeFactors = expected.SlopeFactors });
        Assert.Equal(ArcSelfDestructProfile.Default, TestGameData.Raid.ArcSelfDestruct[Arcs.Pop]);
        Assert.Equal(300, Explosion.Area.Radius);
    }

    [Fact]
    public void Its_explosion_hurts_the_player_it_reaches()
    {
        ScriptedPlayer session = new();
        session.Possess();
        session.Settle(30, 100);
        WorldArc pop = session.Raid.Arcs.Spawn(Arcs.Pop, s_pop, default)!;
        double before = session.Member.Vitals.Health + session.Member.Vitals.Shield.Health;
        PlayerHit hit = ArcExplosionRules.PlayerHit(Explosion, 1)!;

        Assert.NotNull(session.Raid.ApplyArcBlast(new ArcBlastLanding(pop, s_pop, new ArcBlastPlayerHit(session.Player.AiTarget, 1, hit, new Vector3D(1, 0, 0)))));
        Assert.True(session.Member.Vitals.Health + session.Member.Vitals.Shield.Health < before);
        Assert.Null(session.Raid.ApplyArcBlast(new ArcBlastLanding(pop, default, new ArcBlastPlayerHit(0xdead, 1, hit, default))));
    }

    [RealDataFact]
    public void A_raid_on_the_dam_spawns_them_and_they_chase_players_down()
    {
        RaidGameData game = new(RealGameData.Data, ShippedContent.Value);
        CollisionWorld world = new(MapCollisionLoader.Load(RealGameData.Directory, game.Map.WorldName, out string? problem) ?? throw new InvalidOperationException(problem));
        ScriptedPlayer session = new();
        List<ArcSensedPlayer> players = [];
        List<ArcBlastLanding> blasts = [];
        WorldArcs arcs = new(session.Raid.State.Replication, session.Raid.Imports, game.ArcMovement, world, game.ArcDamage, 0, game.ArcAwareness)
        {
            Players = () => players,
            RollingData = new ArcRollingData(game.ArcRolling, game.ArcSelfDestruct, game.Data.ArcExplosions.ByClass, new GroundNavigation(game.GroundMesh!)),
            Blast = new ArcBlast(world, game.Map.PlayerStartCapsule),
            BlastLanded = blasts.Add,
        };
        ArcPopulation population = new(game.ArcPopulation, ArcPopulationRaid.Standard, 1, arcs, world, (_, _) => false);
        ArcSpawner[] spawners = [.. game.ArcSpawners.Where(spawner => spawner.EnemyTypes.Contains(Arcs.Pop.EnemyType))];
        (int frame, int chased) = (0, 0);
        foreach (ArcSpawner spawner in spawners.TakeWhile(_ => chased < 3))
        {
            // Someone comes within reach of the spawner, but not too near.
            int before = arcs.All.Count;
            for (int end = frame + (int)(20 / Step); frame < end; frame++)
            {
                double now = frame * Step;
                population.Advance(now, 60, 1200, [new ArcSpawnObserver(spawner.Location with { X = spawner.Location.X + 6000 }, default)]);
                arcs.Advance(now);
            }

            WorldArc[] pops = [.. arcs.All.Skip(before).Where(arc => arc.Class == Arcs.Pop)];
            Assert.All(pops, pop => Assert.False(pop.Destroyed));
            if (pops.Length == 0)
            {
                continue;
            }

            // Then stands on the ground some way from the first of them.
            WorldArc hunter = pops[0];
            Vector3D from = arcs.Pose(hunter).Location;
            GroundNavigation ways = new(game.GroundMesh!);
            Vector3D[] near = [.. new Vector3D[] { new(1500, 0, 0), new(0, 1500, 0), new(-1500, 0, 0), new(0, -1500, 0) }
                .Select(offset => ways.Nearest(new Vector3D(from.X + offset.X, from.Y + offset.Y, from.Z), 300)).OfType<Vector3D>()
                .Where(place => ways.Find(from, place) is [.., var last] && ArcRoutes.Distance(last, place) < 50)];
            if (near.Length == 0)
            {
                continue;
            }

            Vector3D feet = near[0];

            players.Add(new ArcSensedPlayer(Target, feet, default, CharacterStance.Stand, false, LocoMode.Still, null) { Status = PlayerStateStatus.Alive });
            Assert.True(arcs.ForceAlertness(hunter, new ArcForcedAlertness(ArcAiState.Combat, Target)));
            for (int end = frame + (int)(20 / Step); frame < end && !arcs.IsWreck(hunter); frame++)
            {
                arcs.Advance(frame * Step);
            }

            players.Clear();
            chased++;
            TestContext.Current.TestOutputHelper?.WriteLine(
                $"{spawner.Label}: {pops.Length} spawned, player {ArcRoutes.Distance(feet, from) / 100:0.0} m away, exploded {arcs.IsWreck(hunter)}, "
                + $"{ArcRoutes.Distance(arcs.Pose(hunter).Location, feet) / 100:0.0} m from the player");
        }

        TestContext.Current.TestOutputHelper?.WriteLine($"{spawners.Length} spawners, {arcs.All.Count(arc => arc.Class == Arcs.Pop)} spawned, {chased} chases, {blasts.Count} hits");
        Assert.Equal(3, chased);
        Assert.Equal(chased, blasts.Select(blast => blast.Arc.Index).Distinct().Count());
    }

    private static double Speed(Vector3D velocity) => ArcRoutes.Distance(default, velocity);

    // A large floor with a Pop above it, the raid clock advanced a frame at a time.
    private sealed class Yard
    {
        private readonly List<ArcSensedPlayer> _players = [];
        private int _frame;

        public Yard()
        {
            ScriptedPlayer session = new();
            CollisionWorld floor = Floor();
            Arcs = new WorldArcs(session.Raid.State.Replication, session.Raid.Imports, TestGameData.Raid.ArcMovement, floor, TestGameData.Raid.ArcDamage, 0,
                TestGameData.Raid.ArcAwareness)
            {
                Players = () => _players,
                RollingData = new ArcRollingData(TestGameData.Raid.ArcRolling, TestGameData.Raid.ArcSelfDestruct, TestGameData.Raid.Data.ArcExplosions.ByClass, null),
                Blast = new ArcBlast(floor, TestGameData.Raid.Map.PlayerStartCapsule),
                BlastLanded = Blasts.Add,
            };
            Pop = Arcs.Spawn(Structs.Game.Enemies.Arcs.Pop, s_pop, default)!;
        }

        public WorldArcs Arcs { get; }

        public WorldArc Pop { get; }

        public List<ArcBlastLanding> Blasts { get; } = [];

        public double Now => _frame * Step;

        public ArcPose Pose(WorldArc arc) => Arcs.Pose(arc);

        public void Fight(WorldArc arc) => Assert.True(Arcs.ForceAlertness(arc, new ArcForcedAlertness(ArcAiState.Combat, Target)));

        public void Player(Vector3D feet) =>
            _players.Add(new ArcSensedPlayer(Target, feet, default, CharacterStance.Stand, false, LocoMode.Still, null) { Status = PlayerStateStatus.Alive });

        public IEnumerable<(double Time, CapabilityStatePath State)> States() => Arcs.FireLog(Pop).Since(0).OfType<ArcCapabilityStatesMessage>()
            .SelectMany(message => message.States.Select(state => (message.Time, state.State)));

        public void Run(double seconds) => Until(() => false, seconds, required: false);

        public void Until(Func<bool> done, double seconds, bool required = true)
        {
            for (int end = _frame + (int)Math.Round(seconds / Step); _frame < end;)
            {
                _frame++;
                Arcs.Advance(_frame * Step);
                if (done())
                {
                    return;
                }
            }

            Assert.False(required, $"not reached within {seconds} s");
        }

        private static CollisionWorld Floor()
        {
            MapCollisionBuilder builder = SyntheticMaps.Builder();
            int cell = builder.AddCell("/Game/Cell", []);
            builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("/Game/Test/SM_Floor.SM_Floor", boxes: [SyntheticMaps.Box(new Vector3(20000, 20000, 10))])), cell,
                SyntheticMaps.At((float)s_pop.X, (float)s_pop.Y, (float)FloorHeight - 10), CollisionChannelMask.Of(GameCollisionChannels.Minion));
            return new CollisionWorld(builder.Build());
        }
    }
}
