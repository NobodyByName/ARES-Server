using System.Numerics;
using Ares.Common.Game.Enemies;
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
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World;

/// <summary>A Hornet fighting a scripted player through the raid's ARCs, with its movement and without collision.</summary>
public sealed class HornetTests
{
    private const double Step = 1.0 / 30;
    private const ulong Target = 0x5151;

    private static readonly Vector3D s_hornet = new(100000, 100000, 1000);

    // Twelve metres ahead of it and lower, within its attack distance.
    private static readonly Vector3D s_feet = new(101200, 100000, 500);

    private static ArcWeapon Taser => TestGameData.Raid.ArcShooting.Weapon(Arcs.Hornet)!;

    private static ArcShootingProfile Profile => TestGameData.Raid.ArcShooting.Profile(Arcs.Hornet)!;

    [Fact]
    public void Its_taser_fires_one_slow_bolt_and_no_other_weapon_is_left_out()
    {
        Assert.Empty(TestGameData.Raid.ArcShooting.Unsupported);
        Assert.Equal((ArcActivationPatternKind.Single, HornetTaser.CapabilityId, HornetTaser.StateMachineClass),
            (Taser.Pattern.Kind, (byte)Taser.CapabilityId, Taser.StateMachineClass));
        Assert.Equal((2500.0, 7500.0, 1.0), (Taser.Ability.MuzzleSpeed, Taser.Ability.Range, Taser.Ability.GravityScale));
        Assert.Equal((25.0, [8]), (Taser.Damage.Amount, Taser.PartIds.ToArray()), new TaserComparer());
    }

    [Fact]
    public void One_cycle_winds_up_fires_one_bolt_without_an_activation_and_cools_down()
    {
        Fight fight = new();
        fight.Until(() => fight.States().Any(state => state.State == HornetTaser.States.Idle), 12);

        (double Time, CapabilityStatePath State)[] states = [.. fight.States()];
        Assert.Equal(
        [
            HornetTaser.States.Windup, HornetTaser.States.Ready, HornetTaser.States.Shot, HornetTaser.States.Wait, HornetTaser.States.PatternEnd,
            HornetTaser.States.Cooldown, HornetTaser.States.Cooldown, HornetTaser.States.Idle,
        ], states.Select(state => state.State));
        ArcFireMessage[] messages = [.. fight.Messages()];
        Assert.DoesNotContain(messages, message => message is ArcActivationMessage);
        ArcShotMessage bolt = Assert.Single(messages.OfType<ArcShotMessage>());
        Assert.Equal(Taser.Ability.ProjectileClass, bolt.ProjectileClass);

        // Ready 1.2 s after its start, the bolt on the next update, the stop 0.93 s into the cool-down.
        double started = messages.OfType<ArcCapabilityEventMessage>().First(message => message.Event.Type == CapabilityEventType.Start).Time;
        Assert.InRange(states[1].Time - started, 1.19, 1.19 + (2 * Step));
        Assert.Equal(states[1].Time + Step, bolt.Time, 1e-6);
        Assert.InRange(states[7].Time - states[5].Time, 0.93, 0.93 + Step + 1e-6);
        ArcShotLogEntry logged = fight.Arcs.ShotEvents[0];
        Assert.Equal((1, 1, null), (logged.Pattern.Planned, logged.Pattern.Shots, logged.Pattern.Interruption));
    }

    [Fact]
    public void Its_turret_aim_carries_its_own_kind_on_its_one_gun()
    {
        Fight fight = new();
        fight.Until(() => fight.Arcs.TurretAim(fight.Hornet).Guns.Count > 0, 8);

        ArcGunAim gun = Assert.Single(ArcTurretAim.Read(fight.Arcs.State(fight.Hornet)[Arcs.Hornet.Blackboard.TurretAimSlot].Value).Guns);
        Assert.Equal((8, 2, Target), (gun.PartId, gun.UnknownKind, gun.Target));
    }

    [Fact]
    public void It_stops_to_shoot_then_flies_to_another_side_of_its_target()
    {
        Fight fight = new();
        fight.Until(() => fight.Messages().OfType<ArcShotMessage>().Any(), 12);
        Vector3D shotFrom = fight.Pose.Location;
        Assert.InRange(Speed(fight.Pose.Velocity), 0, 120);

        fight.Until(() => fight.States().Any(state => state.State == HornetTaser.States.Idle), 3);
        Assert.InRange(ArcRoutes.Distance(shotFrom, fight.Pose.Location), 0, 100);

        double fastest = 0;
        double farthest = 0;
        for (int cycle = 0; cycle < 4; cycle++)
        {
            int shots = fight.Messages().OfType<ArcShotMessage>().Count();
            fight.Until(() =>
            {
                fastest = Math.Max(fastest, Speed(fight.Pose.Velocity));
                farthest = Math.Max(farthest, ArcRoutes.Distance(shotFrom, fight.Pose.Location));
                return fight.Messages().OfType<ArcShotMessage>().Count() > shots;
            }, 15);
        }

        Assert.True(fastest > 300, $"it dashed at {fastest:0} cm/s");
        Assert.True(farthest > 200, $"it moved {farthest:0} cm");
    }

    [Fact]
    public void It_does_not_start_on_a_target_beyond_its_attack_distance()
    {
        Fight fight = new(s_feet with { X = s_hornet.X + 6000 }, fly: false);
        fight.Run(12);
        Assert.Empty(fight.Messages());
        fight.Player(s_feet);
        fight.Until(() => fight.Messages().Any(), 8);
        Assert.True(ArcRoutes.Distance(fight.Pose.Location, s_feet) <= Profile.MaxDistance);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(-1, 0)]
    public void Its_bolt_catches_a_player_who_keeps_running_and_misses_one_who_turns_back(int turn, int landed)
    {
        // They run from side to side until the aim locks, then on or back the other way.
        Fight fight = new();
        double side = 0;
        double run = 450;
        fight.Until(() =>
        {
            run = Math.Abs(side) > 200 ? -Math.Sign(side) * 450 : run;
            Move();
            return fight.States().Any(state => state.State == HornetTaser.States.Ready);
        }, 12);
        fight.Until(() =>
        {
            Move(turn);
            return false;
        }, 1.5, required: false);

        Assert.Single(fight.Messages().OfType<ArcShotMessage>());
        Assert.Equal(landed, fight.Landed);
        return;

        // One step the way they run, or back.
        void Move(int way = 1)
        {
            side += run * way * Step;
            fight.Player(s_feet with { Y = s_feet.Y + side }, new Vector3D(0, run * way, 0));
        }
    }

    [Theory]
    [InlineData("Thruster_L_01")]
    [InlineData("Thruster_R_01")]
    [InlineData("Thruster_L_02")]
    [InlineData("Thruster_R_02")]
    public void It_stays_up_and_fighting_under_fire_with_one_thruster_gone(string bone)
    {
        Fight fight = new(floor: true);
        fight.Run(8);
        fight.Arcs.Break(fight.Hornet, bone);
        int shots = fight.Messages().OfType<ArcShotMessage>().Count();
        double lowest = double.MaxValue;
        int frame = 0;
        fight.Until(() =>
        {
            // Three rifle bullets every three seconds, off its middle.
            if (frame % 90 is 0 or 3 or 6)
            {
                Vector3D at = fight.Pose.Location;
                Vector3D point = new(at.X, at.Y + (frame % 180 < 90 ? 30 : -30), at.Z + 10);
                fight.Arcs.ApplyBulletHit(fight.Hornet, point, new Vector3D(point.X - s_feet.X, point.Y - s_feet.Y, point.Z - s_feet.Z - 150), ForceMagnitude.Small);
            }

            frame++;
            lowest = Math.Min(lowest, fight.Pose.Location.Z - s_feet.Z);
            return false;
        }, 25, required: false);

        Assert.False(fight.Arcs.IsWreck(fight.Hornet));
        Assert.True(lowest > 200, $"it sank to {lowest:0} cm");
        Assert.True(fight.Messages().OfType<ArcShotMessage>().Count() > shots + 1, "it stopped shooting");
    }

    [Fact]
    public void Its_bolt_hurts_and_stuns_the_player_it_lands_on_and_a_wasp_s_bullet_only_hurts()
    {
        ScriptedPlayer session = new();
        session.Possess();
        session.Settle(30, 100);
        double now = session.Raid.WorldSeconds(session.Raid.Clock());
        ArcWeapon rifle = TestGameData.Raid.ArcShooting.Weapon(Arcs.Wasp)!;

        Assert.NotNull(session.Raid.ApplyArcBullet(Bullet(Arcs.Wasp, rifle)));
        Assert.False(session.Member.Electrification.IsStunned(now));

        double before = session.Member.Vitals.Health;
        Assert.NotNull(session.Raid.ApplyArcBullet(Bullet(Arcs.Hornet, Taser)));
        Assert.True(session.Member.Vitals.Health < before);
        Assert.True(session.Member.Electrification.IsStunned(now));
        return;

        ArcBulletHit Bullet(ArcClass arc, ArcWeapon weapon) => new(0, arc, 0x7777, session.Player.AiTarget, weapon, default, default, default, 0.5, 0);
    }

    private static double Speed(Vector3D velocity) => ArcRoutes.Distance(default, velocity);

    private sealed class TaserComparer : IEqualityComparer<(double Amount, int[] Parts)>
    {
        public bool Equals((double Amount, int[] Parts) x, (double Amount, int[] Parts) y) => x.Amount.Equals(y.Amount) && x.Parts.SequenceEqual(y.Parts);

        public int GetHashCode((double Amount, int[] Parts) obj) => obj.Amount.GetHashCode();
    }

    // A floor at the player's feet.
    private static CollisionWorld Floor()
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("/Game/Test/SM_Floor.SM_Floor", boxes: [SyntheticMaps.Box(new Vector3(20000, 20000, 10))])), cell,
            SyntheticMaps.At((float)s_feet.X, (float)s_feet.Y, (float)s_feet.Z - 10), CollisionChannelMask.Of(GameCollisionChannels.Minion));
        return new CollisionWorld(builder.Build());
    }

    // A Hornet held in combat on a player who stands still unless moved, the raid clock advanced a frame at a time.
    private sealed class Fight
    {
        private readonly List<ArcSensedPlayer> _players = [];
        private int _frame;

        public Fight(Vector3D? feet = null, bool fly = true, bool floor = false)
        {
            ScriptedPlayer session = new();
            Arcs = new WorldArcs(session.Raid.State.Replication, session.Raid.Imports, fly ? TestGameData.Raid.ArcMovement : null, floor ? Floor() : null,
                TestGameData.Raid.ArcDamage, 0, TestGameData.Raid.ArcAwareness)
            {
                Players = () => _players,
                Shooting = TestGameData.Raid.ArcShooting,
                BulletLanded = _ => Landed++,
            };
            Hornet = Arcs.Spawn(Structs.Game.Enemies.Arcs.Hornet, s_hornet, default)!;
            Player(feet ?? s_feet);
            Assert.True(Arcs.ForceAlertness(Hornet, new ArcForcedAlertness(ArcAiState.Combat, Target)));
        }

        public WorldArcs Arcs { get; }

        public WorldArc Hornet { get; }

        public ArcPose Pose => Arcs.Pose(Hornet);

        public int Landed { get; private set; }

        public void Player(Vector3D feet, Vector3D velocity = default)
        {
            _players.Clear();
            _players.Add(new ArcSensedPlayer(Target, feet, velocity, CharacterStance.Stand, false, LocoMode.Still, null) { Status = PlayerStateStatus.Alive });
        }

        public IEnumerable<ArcFireMessage> Messages() => Arcs.FireLog(Hornet).Since(0);

        public IEnumerable<(double Time, CapabilityStatePath State)> States() =>
            Messages().OfType<ArcCapabilityStatesMessage>().SelectMany(message => message.States.Select(state => (message.Time, state.State)));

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
