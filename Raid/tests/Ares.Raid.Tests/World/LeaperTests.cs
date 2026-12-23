using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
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
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>A Leaper on a floor among scripted players, through the raid's ARCs.</summary>
public sealed class LeaperTests
{
    private const double Step = 1.0 / 30;
    private const ulong Target = 0x5151;
    private const double FloorHeight = 500;

    private static readonly Vector3D s_place = new(100000, 100000, FloorHeight + 200);
    private static readonly AbilityStates s_wave = LeaperArc.Class.Shockwaves[0].States;
    private static readonly AbilityStates s_jump = LeaperArc.Class.Jumps[0].States;

    [Fact]
    public void It_notices_a_player_in_front_of_it()
    {
        Yard yard = new();
        yard.Run(1);
        yard.Player(1500);
        yard.Until(() => yard.Arcs.Perception(yard.Arc).Alertness == ArcAiState.Combat, 15);
        Assert.Equal(Target, yard.Arcs.Perception(yard.Arc).Target);
    }

    [Fact]
    public void It_jumps_at_a_player_and_hurts_them_where_it_lands()
    {
        Yard yard = new();
        yard.Run(1);
        yard.Player(2000);
        yard.Fight();
        yard.Until(() => yard.States().Contains(s_jump.Active), 6);
        yard.Until(() => yard.Height > 400, 2);
        Assert.Empty(yard.Blasts);

        yard.Until(() => yard.Blasts.Count > 0, 4);
        ArcBlastLanding hit = Assert.Single(yard.Blasts);
        Assert.Equal((yard.Arc.Index, Target), (hit.Arc.Index, hit.Player.Target));
        Assert.True(hit.Player.Hit.Damage.Sum(part => part.Amount) > 0);
        Assert.InRange(yard.Distance(2000), 0, 450);

        // It stands on its legs again, and waits before it jumps once more.
        yard.Run(2);
        Assert.InRange(yard.Height, 60, 200);
        Assert.Contains(yard.Arcs.DamageEvents, entry => entry.Name == WorldArcs.JumpEventName && entry.Entry.Contains("reaching 1 players", StringComparison.Ordinal));
        Assert.Equal(1, yard.States().Count(state => state == s_jump.Active));
    }

    [Fact]
    public void A_player_who_runs_from_under_its_jump_is_not_hurt()
    {
        Yard yard = new();
        yard.Run(1);
        yard.Player(2000);
        yard.Fight();
        yard.Until(() => yard.States().Contains(s_jump.Active), 6);
        yard.Players.Clear();
        yard.Player(2000, 1500);
        yard.Until(() => yard.States().Contains(s_jump.WindDown), 5);
        Assert.Empty(yard.Blasts);
    }

    [Fact]
    public void Below_a_roof_it_walks_to_its_target_instead()
    {
        // Its jump would take it five metres up.
        Yard yard = new((new Vector3D(101000, 100000, FloorHeight + 560), new Vector3(3000, 3000, 20)));
        yard.Run(1);
        yard.Player(2000);
        yard.Fight();
        yard.Run(4);
        Assert.DoesNotContain(s_jump.WindUp, yard.States());
        Assert.True(yard.Distance(2000) < 1700);
    }

    [Fact]
    public void Beside_a_player_it_stops_and_lets_out_a_shockwave()
    {
        Yard yard = new();
        yard.Run(1);
        yard.Player(300);
        yard.Fight();
        yard.Until(() => yard.States().Contains(s_wave.WindUp), 3);
        double wound = yard.Now;
        yard.Run(1);
        Assert.InRange(ArcRoutes.Distance(default, yard.Pose.Velocity), 0, 60);
        yard.Until(() => yard.Blasts.Count > 0, 4);
        Assert.InRange(yard.Now - wound, 2.4, 2.7);
        Assert.Contains(yard.Arcs.DamageEvents, entry => entry.Name == WorldArcs.ShockwaveEventName);
        Assert.False(yard.Arcs.IsWreck(yard.Arc));

        // It does not jump right after.
        yard.Players.Clear();
        yard.Player(1500);
        yard.Run(3);
        Assert.DoesNotContain(s_jump.WindUp, yard.States());
    }

    [Fact]
    public void Shot_down_while_it_winds_up_it_lets_out_nothing()
    {
        Yard yard = new();
        yard.Run(1);
        yard.Player(300);
        yard.Fight();
        yard.Until(() => yard.States().Contains(s_wave.WindUp), 3);
        Assert.True(yard.Arcs.Kill(yard.Arc));
        yard.Run(5);
        Assert.Empty(yard.Blasts);
        Assert.True(yard.Arcs.IsWreck(yard.Arc));
        Assert.True(yard.Arcs.WreckAtRest(yard.Arc));
    }

    [Fact]
    public void Shot_down_in_the_air_it_falls_to_the_floor()
    {
        Yard yard = new();
        yard.Run(1);
        yard.Player(2000);
        yard.Fight();
        yard.Until(() => yard.Height > 400, 8);
        Assert.True(yard.Arcs.Kill(yard.Arc));
        yard.Run(8);
        Assert.Empty(yard.Blasts);
        Assert.True(yard.Arcs.WreckAtRest(yard.Arc));
        Assert.InRange(yard.Height, 0, 120);
    }

    [Fact]
    public void Shut_in_it_jumps_to_get_free_and_at_last_blows_itself_up()
    {
        // No way leads out to its route, and walls and a roof keep its jumps in.
        const float Room = 450;
        const float High = FloorHeightF + 400;
        Yard yard = new(
            shutIn: true,
            (new Vector3D(100000 + Room, 100000, High), new Vector3(20, Room, 400)),
            (new Vector3D(100000 - Room, 100000, High), new Vector3(20, Room, 400)),
            (new Vector3D(100000, 100000 + Room, High), new Vector3(Room, 20, 400)),
            (new Vector3D(100000, 100000 - Room, High), new Vector3(Room, 20, 400)),
            (new Vector3D(100000, 100000, FloorHeight + 800), new Vector3(Room, Room, 20)));

        // Near enough to keep it awake, too far to be seen.
        yard.Player(15000);
        yard.Until(() => yard.States().Contains(s_jump.Active), 20);
        yard.Until(() => yard.Arcs.IsWreck(yard.Arc), 90);
        Assert.InRange(yard.States().Count(state => state == s_jump.Active), 3, 4);
        Assert.InRange(yard.Pose.Location.X, 100000 - Room, 100000 + Room);
        Assert.InRange(yard.Pose.Location.Y, 100000 - Room, 100000 + Room);
    }

    [Fact]
    public void Beside_a_comet_that_spawned_below_it_neither_is_pushed_through_the_floor()
    {
        Yard yard = new();
        WorldArc comet = yard.Arcs.Spawn(Arcs.Comet, s_place with { Z = FloorHeight + 60 }, default)!;
        yard.Run(5);
        Assert.InRange(yard.Arcs.Pose(comet).Location.Z, FloorHeight + 40, FloorHeight + 80);
        Assert.InRange(yard.Height, 60, 200);
    }

    private const float FloorHeightF = (float)FloorHeight;

    // A large floor with a Leaper on it, the raid clock advanced a frame at a time.
    private sealed class Yard
    {
        private int _frame;

        public Yard(params (Vector3D At, Vector3 Half)[] walls)
            : this(shutIn: false, walls)
        {
        }

        // Shut in, it has a route and finds no way to it; otherwise it stands where it is and goes straight.
        public Yard(bool shutIn, params (Vector3D At, Vector3 Half)[] walls)
        {
            RaidGameData game = TestGameData.Raid;
            if (!game.Data.ArcJumps.ByClass.ContainsKey(Structs.Game.Enemies.Arcs.Leaper.Class.Class))
            {
                Assert.Skip("The game data was extracted before it had jumps");
            }

            ScriptedPlayer session = new();
            CollisionWorld floor = Floor(walls);
            Arcs = new WorldArcs(session.Raid.State.Replication, session.Raid.Imports, game.ArcMovement, floor, game.ArcDamage, 0, game.ArcAwareness)
            {
                Players = () => Players,
                GroundData = new ArcGroundData(game.ArcGround, shutIn ? new Dictionary<string, IGroundPaths> { [GroundAgents.ExtraSmall] = new NoWay() } : null) { Walkers = game.Data.ArcWalkers.ByClass },
                Shockwaves = new ArcShockwaveData(game.ArcShockwaves, game.Data.ArcExplosions.ByClass),
                Jumps = new ArcJumpingData(game.ArcJumps, game.Data.ArcJumps.ByClass),
                Blast = new ArcBlast(floor, PlayerStartCapsule.Group),
                BlastLanded = Blasts.Add,
            };
            ArcClass leaper = Structs.Game.Enemies.Arcs.Leaper;
            Arc = shutIn
                ? Arcs.Spawn(leaper, new ArcSpawner("1", "Spawner", "", s_place, 0, "", [], ["Away"], 0, 0),
                    [new SplinePathPlacement("Away", false) { Points = [s_place, s_place with { X = s_place.X + 8000 }] }], game.ArcGround[leaper], floor, 0)!
                : Arcs.Spawn(leaper, s_place, default)!;
        }

        public WorldArcs Arcs { get; }

        public WorldArc Arc { get; }

        public List<ArcSensedPlayer> Players { get; } = [];

        public List<ArcBlastLanding> Blasts { get; } = [];

        public double Now => _frame * Step;

        public ArcPose Pose => Arcs.Pose(Arc);

        // How high its middle is above the floor.
        public double Height => Pose.Location.Z - FloorHeight;

        // How far it is from a place on the floor ahead of where it started.
        public double Distance(double ahead) => double.Hypot(Pose.Location.X - s_place.X - ahead, Pose.Location.Y - s_place.Y);

        public void Fight() => Assert.True(Arcs.ForceAlertness(Arc, new ArcForcedAlertness(ArcAiState.Combat, Target)));

        public void Player(double ahead, double aside = 0) =>
            Players.Add(new ArcSensedPlayer(Target, new Vector3D(s_place.X + ahead, s_place.Y + aside, FloorHeight), default, CharacterStance.Stand, false, LocoMode.Still, null)
            {
                Status = PlayerStateStatus.Alive,
            });

        public IEnumerable<CapabilityStatePath> States() =>
            Arcs.FireLog(Arc).Since(0).OfType<ArcCapabilityStatesMessage>().SelectMany(message => message.States.Select(state => state.State));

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

            Assert.False(required, $"not reached within {seconds} s; it is at {Pose.Location}, states {string.Join(", ", States())}");
        }

        private static CollisionWorld Floor((Vector3D At, Vector3 Half)[] walls)
        {
            MapCollisionBuilder builder = SyntheticMaps.Builder();
            int cell = builder.AddCell("/Game/Cell", []);
            builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("/Game/Test/SM_Floor.SM_Floor", boxes: [SyntheticMaps.Box(new Vector3(20000, 20000, 10))])), cell,
                SyntheticMaps.At((float)s_place.X, (float)s_place.Y, FloorHeightF - 10), CollisionChannelMask.Of(GameCollisionChannels.Minion));
            for (int index = 0; index < walls.Length; index++)
            {
                (Vector3D at, Vector3 half) = walls[index];
                builder.AddPlacement(builder.AddBody(SyntheticMaps.Body($"/Game/Test/SM_Wall{index}.SM_Wall{index}", boxes: [SyntheticMaps.Box(half)])), cell,
                    SyntheticMaps.At((float)at.X, (float)at.Y, (float)at.Z), CollisionChannelMask.Of(GameCollisionChannels.Minion));
            }

            return new CollisionWorld(builder.Build());
        }
    }

    // Ground with nothing that leads from one place to another.
    private sealed class NoWay : IGroundPaths
    {
        public IReadOnlyList<Vector3D> Find(Vector3D from, Vector3D to) => [];

        public Vector3D? Nearest(Vector3D point, double maxDistance) => point;

        public Vector3D? Start(Vector3D near, IReadOnlyList<Vector3D> places, double maxDistance) => null;
    }
}
