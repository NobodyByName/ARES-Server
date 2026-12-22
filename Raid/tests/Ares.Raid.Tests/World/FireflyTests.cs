using System.Numerics;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

/// <summary>A Firefly burning a scripted player through the raid's ARCs.</summary>
public sealed class FireflyTests
{
    private const double Step = 1.0 / 30;
    private const ulong Target = 0x5151;
    private const ulong Bystander = 0x5252;

    private static readonly Vector3D s_firefly = new(100000, 100000, 1000);

    // Seven metres ahead of it and lower, within its flame's reach.
    private static readonly Vector3D s_feet = new(100700, 100000, 600);

    private static ArcFlame Flame => TestGameData.Raid.ArcFlames.Of(Arcs.Firefly)!.Value.Flame;

    private static IReadOnlyList<FlamePatternStates> Patterns => Arcs.Firefly.Flamethrower!.Patterns;

    [Fact]
    public void Its_flamethrower_has_two_patterns_and_burns_with_a_known_effect()
    {
        Assert.Equal(Patterns.Count, Flame.Patterns.Count);
        Assert.Equal(BurningEffects.FireflyFlame.Definition.EffectClass, Flame.DamageEffect);
        Assert.Equal((1200.0, 45.0, 1200.0, 4.0), (Flame.Range, Flame.Radius, Flame.TravelSpeed, Flame.DurationSeconds));
        Assert.Equal([19], Flame.PartIds);
        Assert.Null(TestGameData.Raid.ArcShooting.Weapon(Arcs.Firefly));
    }

    [Fact]
    public void Its_first_pattern_is_the_long_one_and_the_next_the_short_one()
    {
        Fight fight = new();
        fight.Until(() => fight.States().Count(state => state.State.Levels[^1] is 92 or 44) == 2, 40);

        (double Time, CapabilityStatePath State)[] states = [.. fight.States()];
        (double Time, CapabilityStatePath State)[] first = [.. states.TakeWhile(state => state.State.Levels[0] == 100)];
        AssertCycle(first, Patterns[1]);
        AssertCycle([.. states.Skip(first.Length)], Patterns[0]);

        // Its last flame burns for four seconds in the pattern's end.
        double ended = first.First(state => state.State == Patterns[1].States.PatternEnd).Time;
        double cooled = first.First(state => state.State == Patterns[1].States.Cooldown).Time;
        Assert.InRange(cooled - ended, 3.8, 4.1);
        ArcPatternSummary pattern = fight.Arcs.ShotEvents[0].Pattern;
        Assert.Null(pattern.Interruption);
        Assert.Equal(pattern.Planned, pattern.Shots);
        Assert.True(pattern.ReachedTarget > 0, "no flame reached its target");
    }

    [Fact]
    public void Its_short_flames_go_out_before_the_next_ones()
    {
        Fight fight = new();
        List<(int Id, double Seconds)> flames = [];
        int burning = 0;
        double since = 0;
        fight.Until(() =>
        {
            int id = fight.Arcs.FlameOf(fight.Firefly);
            if (id != burning && burning != 0)
            {
                flames.Add((burning, fight.Now - since));
                Assert.Equal(0, id);
            }

            (burning, since) = id == burning ? (burning, since) : (id, fight.Now);

            return flames.Count > 0 && flames[^1].Seconds > 3;
        }, 20);

        Assert.Equal(Enumerable.Range(1, flames.Count), flames.Select(flame => flame.Id));
        Assert.All(flames.SkipLast(1), flame => Assert.InRange(flame.Seconds, 0.2, 0.8));
        Assert.InRange(flames[^1].Seconds, 3.9, 4.1);
    }

    [Fact]
    public void It_burns_whoever_stands_in_the_flame_and_no_one_beside_it()
    {
        Fight fight = new(fly: false);
        fight.Player(s_feet, (Bystander, s_feet with { X = s_feet.X - 200, Z = s_feet.Z + 80 }));
        fight.Until(() => fight.Landed.ContainsKey(Bystander) && fight.Landed.ContainsKey(Target), 15);

        Fight apart = new(fly: false);
        apart.Player(s_feet, (Bystander, s_feet with { Y = s_feet.Y + 400 }));
        apart.Until(() => apart.Landed.GetValueOrDefault(Target) > 30, 20);
        Assert.False(apart.Landed.ContainsKey(Bystander));
    }

    [Fact]
    public void A_wall_stops_its_flame()
    {
        Fight fight = new(fly: false, collision: Wall());
        fight.Run(20);
        Assert.True(fight.Arcs.ShotEvents.Count > 0 || fight.States().Any(state => state.State.Levels[^1] is 66 or 76), "it did not fire");
        Assert.Empty(fight.Landed);
    }

    [Fact]
    public void It_does_not_start_on_a_target_beyond_its_reach()
    {
        Fight fight = new(s_feet with { X = s_firefly.X + 3000 }, fly: false);
        fight.Run(12);
        Assert.Empty(fight.Arcs.FireLog(fight.Firefly).Since(0));
    }

    [Fact]
    public void It_closes_in_on_a_target_and_burns_it()
    {
        Fight fight = new(s_feet with { X = s_firefly.X + 4000 }, floor: true);
        fight.Until(() => fight.Landed.GetValueOrDefault(Target) > 0, 40);
        Assert.InRange(ArcRoutes.Distance(fight.Arcs.Pose(fight.Firefly).Location, fight.Feet), 0, 1300);
    }

    [Fact]
    public void Losing_its_target_puts_its_flame_out()
    {
        Fight fight = new(fly: false);
        fight.Until(() => fight.Arcs.FlameOf(fight.Firefly) != 0, 15);
        Assert.True(fight.Arcs.ForceAlertness(fight.Firefly, new ArcForcedAlertness(ArcAiState.Idle, 0)));
        fight.Run(2 * Step);
        Assert.Equal(0, fight.Arcs.FlameOf(fight.Firefly));
        Assert.Equal("target", fight.Arcs.ShotEvents[^1].Pattern.Interruption);
        Assert.Contains(fight.Events(), element => element.Type == CapabilityEventType.Reset);
        fight.Run(2);
        Assert.Equal(CapabilityEventType.Stop, fight.Events().Last().Type);
    }

    [Fact]
    public void Its_death_puts_its_flame_out_at_once_and_leaves_a_wreck()
    {
        Fight fight = new(floor: true);
        fight.Until(() => fight.Arcs.FlameOf(fight.Firefly) != 0, 15);
        Assert.NotNull(fight.Arcs.Break(fight.Firefly, "0"));
        fight.Run(Step);
        Assert.True(fight.Arcs.IsWreck(fight.Firefly));
        Assert.Equal(0, fight.Arcs.FlameOf(fight.Firefly));
        Assert.Equal("death", fight.Arcs.ShotEvents[^1].Pattern.Interruption);
        Assert.Equal(CapabilityEventType.Stop, fight.Events().Last().Type);

        fight.Run(1.5);
        int landed = fight.Landed.GetValueOrDefault(Target);
        fight.Run(5);
        Assert.Equal(landed, fight.Landed.GetValueOrDefault(Target));
    }

    [Theory]
    [InlineData("Thruster_L_01")]
    [InlineData("Thruster_R_01")]
    [InlineData("Thruster_L_02")]
    [InlineData("Thruster_R_02")]
    public void It_stays_up_and_burning_with_one_thruster_gone(string bone)
    {
        Fight fight = new(floor: true);
        fight.Run(8);
        Assert.NotNull(fight.Arcs.Break(fight.Firefly, bone));
        int patterns = fight.Arcs.ShotEvents.Count;
        double lowest = double.MaxValue;
        fight.Until(() =>
        {
            lowest = Math.Min(lowest, fight.Arcs.Pose(fight.Firefly).Location.Z - s_feet.Z);
            return false;
        }, 30, required: false);
        Assert.False(fight.Arcs.IsWreck(fight.Firefly));
        Assert.True(lowest > 100, $"it sank to {lowest:0} cm");
        Assert.True(fight.Arcs.ShotEvents.Count > patterns, "it stopped burning");
    }

    [Fact]
    public void The_operator_can_make_it_burn_a_player()
    {
        Fight fight = new(fly: false, engaged: false);
        Assert.True(fight.Arcs.ForceFire(fight.Firefly, Target));
        Assert.False(fight.Arcs.ForceFire(fight.Firefly, Target));
        fight.Until(() => fight.Landed.GetValueOrDefault(Target) > 0, 5);
        fight.Until(() => fight.Arcs.ShotEvents.Count == 1, 15);
        Assert.True(fight.Arcs.ShotEvents[0].Pattern.Forced);
    }

    [Fact]
    public void Its_flame_sets_a_player_on_fire()
    {
        ScriptedPlayer session = new();
        session.Possess();
        session.Settle(30, 100);
        WorldArc arc = new(0, Arcs.Firefly, 0x7777, default, default);
        double now = session.Raid.WorldSeconds(session.Raid.Clock());
        session.Raid.ApplyArcFlame(new ArcFlameHit(arc, session.Player.AiTarget, Flame, TestGameData.Raid.ArcFlames.Of(Arcs.Firefly)!.Value.Profile, default, default, default));

        Assert.True(session.Member.Burning.IsBurning);
        Assert.Equal("firefly 0 flame", Assert.Single(session.Member.Burning.Burns).Source.Name);
        int executions = 0;
        session.Member.Burning.Advance(now + 5, (_, _) => executions++);
        Assert.Equal(6, executions);
        Assert.False(session.Member.Burning.IsBurning);
    }

    private static void AssertCycle((double Time, CapabilityStatePath State)[] cycle, FlamePatternStates pattern)
    {
        TurretStates states = pattern.States;
        Assert.Equal([pattern.Entry, states.Windup, states.Ready], cycle.Take(3).Select(state => state.State));
        Assert.Equal([states.PatternEnd, states.Cooldown, states.Cooldown, states.Idle], cycle.TakeLast(4).Select(state => state.State));
        CapabilityStatePath[] flames = [.. cycle.Skip(3).SkipLast(4).Select(state => state.State)];
        Assert.True(flames.Length >= 2 && flames.Length % 2 == 0, "each flame needs its wait");
        Assert.All(flames.Chunk(2), pair => Assert.Equal([states.Shot, states.Wait], pair));
        Assert.InRange(cycle[2].Time - cycle[1].Time, 1.1, 1.3);
    }

    // A wall across the way between them, or a floor at the player's feet.
    private static CollisionWorld Wall() => Box(new Vector3(10, 2000, 2000), new Vector3((float)s_firefly.X + 350, (float)s_feet.Y, (float)s_feet.Z));

    private static CollisionWorld Floor() => Box(new Vector3(20000, 20000, 10), new Vector3((float)s_feet.X, (float)s_feet.Y, (float)s_feet.Z - 10));

    private static CollisionWorld Box(Vector3 size, Vector3 at)
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("/Game/Test/SM_Box.SM_Box", boxes: [SyntheticMaps.Box(size)])), cell, SyntheticMaps.At(at.X, at.Y, at.Z),
            CollisionChannelMask.Of(GameCollisionChannels.Minion) | CollisionChannelMask.Of(GameCollisionChannels.AiTraceProjectile));
        return new CollisionWorld(builder.Build());
    }

    // A Firefly held in combat on a player who stands still, the raid clock advanced a frame at a time.
    private sealed class Fight
    {
        private readonly List<ArcSensedPlayer> _players = [];
        private int _frame;

        public Fight(Vector3D? feet = null, bool fly = true, bool floor = false, bool engaged = true, CollisionWorld? collision = null)
        {
            ScriptedPlayer session = new();
            Arcs = new WorldArcs(session.Raid.State.Replication, session.Raid.Imports, fly ? TestGameData.Raid.ArcMovement : null, floor ? Floor() : collision,
                TestGameData.Raid.ArcDamage, 0, TestGameData.Raid.ArcAwareness)
            {
                Players = () => _players,
                Shooting = TestGameData.Raid.ArcShooting,
                Flames = TestGameData.Raid.ArcFlames,
                FlameLanded = hit => Landed[hit.Target] = Landed.GetValueOrDefault(hit.Target) + 1,
            };
            Firefly = Arcs.Spawn(Structs.Game.Enemies.Arcs.Firefly, s_firefly, default)!;
            Feet = feet ?? s_feet;
            Player(Feet);
            Assert.True(!engaged || Arcs.ForceAlertness(Firefly, new ArcForcedAlertness(ArcAiState.Combat, Target)));
        }

        public WorldArcs Arcs { get; }

        public WorldArc Firefly { get; }

        public Vector3D Feet { get; }

        public Dictionary<ulong, int> Landed { get; } = [];

        public double Now => _frame * Step;

        public void Player(Vector3D feet, params (ulong Target, Vector3D Feet)[] others)
        {
            _players.Clear();
            foreach ((ulong target, Vector3D at) in others.Prepend((Target, feet)))
            {
                _players.Add(new ArcSensedPlayer(target, at, default, CharacterStance.Stand, false, LocoMode.Still, null) { Status = PlayerStateStatus.Alive });
            }
        }

        public IEnumerable<CapabilityEvent> Events() => Arcs.FireLog(Firefly).Since(0).OfType<ArcCapabilityEventMessage>().Select(message => message.Event);

        public IEnumerable<(double Time, CapabilityStatePath State)> States() =>
            Arcs.FireLog(Firefly).Since(0).OfType<ArcCapabilityStatesMessage>().SelectMany(message => message.States.Select(state => (message.Time, state.State)));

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
    }
}
