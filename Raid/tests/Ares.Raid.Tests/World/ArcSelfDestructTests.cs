using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Structs.Core.Assets;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary><see cref="ArcSelfDestruct"/> alone, updated 30 times a second.</summary>
public sealed class ArcSelfDestructTests
{
    private const double Step = 1.0 / 30;
    private const ulong Player = 0x5151;

    // Raid clock at the first update: not a whole number of updates, as in a running raid.
    private const double Begin = 262.946;

    private static readonly Vector3D s_target = new(50, 0, 100);

    // The health of the ARC's parts; the explosion is made of the second.
    private static readonly double[] s_whole = [1, 1];
    private static readonly double[] s_broken = [1, 0];

    // Without a leap it starts at once.
    private static readonly ArcSelfDestructProfile s_standing = ArcSelfDestructProfile.Default with { Leap = null };

    private static readonly TurretStates s_states = new(
        Windup: new CapabilityStatePath([9, 1]),
        Ready: new CapabilityStatePath([9, 2]),
        Shot: new CapabilityStatePath([9, 3]),
        Wait: new CapabilityStatePath([9, 4]),
        PatternEnd: new CapabilityStatePath([9, 5]),
        Cooldown: new CapabilityStatePath([9, 6]),
        Idle: new CapabilityStatePath([9, 7]),
        Interrupted: new CapabilityStatePath([9, 8]));

    /// <summary>A blast of 60 over 3 m, 0.1 s after it activates.</summary>
    internal static ArcExplosion Blast { get; } = new(2, "Explode", [1], 1, true, "/Game/CSM.CSM_C", 0.5, 3, "/Game/GA.GA_C", 0.1f, "/Game/GE.GE_C",
        [new ArcAttackDamage(ArcDamageType.Explosive, 60)],
        new BlastArea("/Game/GETT.GETT_C", 300,
        [
            new FloatCurveKey(0, 1, CurveInterpolation.Linear, 0, 0),
            new FloatCurveKey(0.8f, 1, CurveInterpolation.Linear, 0, 0),
            new FloatCurveKey(1, 0.8f, CurveInterpolation.Linear, 0, 0),
        ], true),
        [1]);

    [Fact]
    public void It_starts_winds_up_and_explodes_once_after_0_77_seconds()
    {
        Run run = new();
        double exploded = run.Until(self => self.Phase == ArcSelfDestructPhase.Exploded, 2);

        Assert.Equal(1, run.Explosions);
        Assert.Equal(23, (int)Math.Round(exploded / Step));
        Assert.Equal(["Start 0", "1 1", "2 19", "3 20", "4 21", "5 22"], run.Told());
        Assert.False(run.Self.HoldsStill);
        CapabilityEvent start = ((ArcCapabilityEventMessage)run.Log.Since(0).First()).Event;
        Assert.Equal(new CapabilityEvent(CapabilityEventType.Start, Player, s_target, 2, 0), start);
        Assert.Equal([1, 2, 3, 4, 5], run.Log.Since(0).OfType<ArcCapabilityStatesMessage>().SelectMany(message => message.States).Select(state => (int)state.Sequence));

        run.For(2);
        Assert.Equal((1, 6), (run.Explosions, run.Told().Count));
    }

    [Fact]
    public void It_holds_still_from_its_start_to_the_explosion()
    {
        Run run = new();
        Assert.False(run.Self.HoldsStill);
        for (int update = 0; update < 23; update++)
        {
            run.Tick();
            Assert.True(run.Self.HoldsStill, $"update {update}");
        }

        run.Tick();
        Assert.Equal((ArcSelfDestructPhase.Exploded, false), (run.Self.Phase, run.Self.HoldsStill));
    }

    [Theory]
    [InlineData(200, 0.5, true, Player, true)]
    [InlineData(201, 0.1, true, Player, false)]
    [InlineData(50, 0.6, true, Player, false)]
    [InlineData(50, 0.1, false, Player, false)]
    [InlineData(50, 0.1, true, 0, false)]
    public void It_starts_only_close_to_a_target_it_just_sensed_while_its_part_is_intact(double distance, double sensedAgo, bool works, ulong target, bool starts)
    {
        Run run = new() { Distance = distance, SensedAgo = sensedAgo, Works = works, Target = target };
        run.Tick();
        Assert.Equal(starts ? ArcSelfDestructPhase.Starting : ArcSelfDestructPhase.Idle, run.Self.Phase);
        Assert.Equal(starts ? 1 : 0, run.Log.End);
    }

    [Fact]
    public void The_trigger_distance_is_the_operators()
    {
        Run run = new(s_standing with { TriggerDistance = 500 }) { Distance = 450 };
        run.Tick();
        Assert.Equal((ArcSelfDestructPhase.Starting, Player), (run.Self.Phase, run.Self.Target));
    }

    [Fact]
    public void With_a_leap_it_starts_a_moment_after_it_and_explodes_even_when_that_misses()
    {
        Run run = new(ArcSelfDestructProfile.Default);
        run.Tick();
        Assert.Equal((ArcSelfDestructPhase.Leaping, true, false, 0L), (run.Self.Phase, run.Self.HoldsStill, run.Self.Started, run.Log.End));
        run.Distance = 3000;
        double exploded = run.Until(self => self.Phase == ArcSelfDestructPhase.Exploded, 3);

        Assert.Equal(["Start 8", "1 9", "2 27", "3 28", "4 29", "5 30"], run.Told());
        Assert.Equal(31, (int)Math.Round(exploded / Step));
    }

    [Fact]
    public void Killed_on_its_leap_it_ends_without_a_word()
    {
        Run run = new(ArcSelfDestructProfile.Default);
        run.Tick();
        run.Dead = true;
        run.For(3);
        Assert.Equal((ArcSelfDestructPhase.Idle, 0UL, 0L, 0), (run.Self.Phase, run.Self.Target, run.Log.End, run.Explosions));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(20)]
    [InlineData(22)]
    public void Killed_before_the_explosion_it_stops_at_once_and_never_explodes(int updates)
    {
        Run run = new();
        run.For(updates * Step);
        long told = run.Log.End;
        run.Dead = true;
        run.Works = false;
        run.Tick();

        Assert.Equal((ArcSelfDestructPhase.Idle, 0UL, false), (run.Self.Phase, run.Self.Target, run.Self.HoldsStill));
        ArcFireMessage[] end = [.. run.Log.Since(told)];
        Assert.Equal([s_states.Interrupted, s_states.Idle], ((ArcCapabilityStatesMessage)end[0]).States.Select(state => state.State));
        Assert.Equal([CapabilityEventType.Reset, CapabilityEventType.Stop], end.Skip(1).Select(message => ((ArcCapabilityEventMessage)message).Event.Type));
        run.For(2);
        Assert.Equal((0, told + 3), (run.Explosions, run.Log.End));
    }

    [Fact]
    public void It_explodes_even_when_its_target_runs_away_during_the_wind_up()
    {
        Run run = new();
        run.For(5 * Step);
        (run.Distance, run.SensedAgo, run.Target) = (3000, 60, 0);
        run.For(1);
        Assert.Equal(1, run.Explosions);
    }

    [Fact]
    public void Set_to_stop_without_a_target_it_winds_down_and_may_start_again()
    {
        Run run = new(s_standing with { CarryOnWithoutTarget = false });
        run.For(5 * Step);
        run.Distance = 3000;
        run.Tick();
        Assert.Equal((ArcSelfDestructPhase.WindingDown, false), (run.Self.Phase, run.Self.HoldsStill));
        Assert.Equal(["Start 0", "1 1", "8 5", "Reset 5"], run.Told());

        run.Distance = 50;
        double stopped = run.Until(self => self.Phase == ArcSelfDestructPhase.Idle, 5);
        Assert.Equal((5 * Step) + 3, stopped, 1e-6);
        Assert.Equal(["8 95", "7 95", "Stop 95"], run.Told().Skip(4));
        run.For(1);
        Assert.Equal(1, run.Explosions);
    }

    [Fact]
    public void One_that_waits_wound_up_goes_off_that_much_later()
    {
        ArcSelfDestruct self = new(Blast with { ReadySeconds = 0.5 }, s_states, s_standing, new ArcFireLog());
        int updates = 0;
        while (self.Phase != ArcSelfDestructPhase.Exploded && updates < 100)
        {
            self.Update(Begin + (updates++ * Step), Near(Player, Begin, 50));
        }

        // 15 updates later than the one that does not wait, whose first counts as the activation's.
        Assert.InRange(updates - 1, 23 + 14, 23 + 15);
    }

    [Fact]
    public void A_time_it_has_already_been_updated_to_changes_nothing()
    {
        ArcFireLog log = new();
        ArcSelfDestruct self = new(Blast, s_states, s_standing, log);
        ArcSituation situation = Near(Player, Begin, 50);
        Assert.False(self.Update(Begin, situation));
        Assert.False(self.Update(Begin, situation));
        Assert.False(self.Update(Begin - 1, situation));
        Assert.Equal((1, ArcSelfDestructPhase.Starting), (log.End, self.Phase));
    }

    [Fact]
    public void Held_by_something_else_it_does_not_start_until_that_is_over()
    {
        Run run = new() { Held = true };
        run.For(1);
        Assert.Equal((ArcSelfDestructPhase.Idle, 0L), (run.Self.Phase, run.Log.End));

        run.Held = false;
        run.Tick();
        Assert.Equal(ArcSelfDestructPhase.Starting, run.Self.Phase);
    }

    [Fact]
    public void One_that_loses_its_target_on_its_leap_starts_where_it_is()
    {
        Run run = new(ArcSelfDestructProfile.Default);
        run.Tick();
        run.Target = 0;
        run.Until(self => self.Phase == ArcSelfDestructPhase.Starting, 1);

        CapabilityEvent start = Assert.IsType<ArcCapabilityEventMessage>(Assert.Single(run.Log.Since(0))).Event;
        Assert.Equal((CapabilityEventType.Start, Player, s_target with { X = s_target.X - run.Distance }), (start.Type, start.Target, start.Location));
    }

    // An unhurt ARC in combat that far from its target; one without a target knows of no place either.
    private static ArcSituation Near(ulong target, double sensedAt, double distance) =>
        new(Dead: false, s_whole, InCombat: true, s_target with { X = s_target.X - distance }) { Target = target, TargetLocation = target == 0 ? null : s_target, SensedAt = sensedAt };

    /// <summary>A self-destruct with a player next to it, unless a test says otherwise.</summary>
    private sealed class Run(ArcSelfDestructProfile? profile = null)
    {
        private int _updates;

        public ArcFireLog Log { get; } = new();

        public ArcSelfDestruct Self => field ??= new ArcSelfDestruct(Blast, s_states, profile ?? s_standing, Log);

        public double Distance { get; set; } = 50;

        public double SensedAgo { get; set; }

        public bool Works { get; set; } = true;

        public bool Held { get; set; }

        public bool Dead { get; set; }

        public ulong Target { get; set; } = Player;

        public int Explosions { get; private set; }

        public void Tick()
        {
            double now = Begin + (_updates++ * Step);
            Explosions += Self.Update(now, Near(Target, now - SensedAgo, Distance) with { Dead = Dead, Health = Works ? s_whole : s_broken, Held = Held }) ? 1 : 0;
        }

        public void For(double seconds)
        {
            for (int left = (int)Math.Round(seconds / Step); left > 0; left--)
            {
                Tick();
            }
        }

        /// <summary>Runs until something holds.</summary>
        /// <returns>Seconds from the first update to the one at which it does.</returns>
        public double Until(Func<ArcSelfDestruct, bool> holds, double limit)
        {
            for (int left = (int)Math.Round(limit / Step); left > 0; left--)
            {
                Tick();
                if (holds(Self))
                {
                    return (_updates - 1) * Step;
                }
            }

            throw new InvalidOperationException($"still {Self.Phase} after {limit} s");
        }

        /// <summary>What clients were told: each event's type or state's last number, and the update it came at.</summary>
        public List<string> Told() =>
        [
            .. Log.Since(0).SelectMany(message => message switch
            {
                ArcCapabilityStatesMessage states => states.States.Select(state => $"{state.State.Levels[^1]} {UpdateOf(message)}"),
                ArcCapabilityEventMessage element => [$"{element.Event.Type} {UpdateOf(message)}"],
                _ => throw new InvalidOperationException(message.ToString()),
            }),
        ];

        private static int UpdateOf(ArcFireMessage message) => (int)Math.Round((message.Time - Begin) / Step);
    }
}
