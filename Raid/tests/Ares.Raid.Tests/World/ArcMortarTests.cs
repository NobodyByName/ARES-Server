using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

/// <summary>An ARC whose weapon is a mortar, firing at a scripted player. It borrows the Rocketeer's body and launcher.</summary>
public sealed class ArcMortarTests
{
    private const double Step = 1.0 / 30;
    private const ulong Target = 0x5151;

    private static readonly Vector3D s_arc = new(100000, 100000, 1700);
    private static readonly Vector3D s_feet = new(103000, 100000, 500);

    /// <summary>The Rocketeer's launcher, made a mortar.</summary>
    internal static ArcWeapon Weapon(ArcMortar mortar)
    {
        ArcWeapon launcher = TestGameData.Arc(Arcs.Rocketeer).Weapon!;
        return launcher with { Missile = null, Mortar = mortar, Ability = launcher.Ability with { MuzzleSpeed = 30000, GravityScale = 3 } };
    }

    /// <summary>How grenades bounce in these tests.</summary>
    internal static ArcGrenadeProfile Grenades { get; } = new(10, 0.3, 0.4);

    /// <summary>An ARC as it is shipped, but the Rocketeer with a mortar.</summary>
    private static ArcBuild Armed(ArcBuild shipped, ArcMortar mortar) => ReferenceEquals(shipped, TestGameData.Arc(Arcs.Rocketeer))
        ? (shipped with { Profile = shipped.Profile with { Shooting = shipped.Profile.Shooting! with { Grenades = Grenades } } }).Armed(Arcs.Rocketeer, [Weapon(mortar)])
        : shipped;

    /// <summary>A level that is only a wide floor.</summary>
    internal static CollisionWorld Floor(Vector3D middle)
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("/Game/Test/SM_Floor.SM_Floor", boxes: [SyntheticMaps.Box(new Vector3(20000, 20000, 10))])), cell,
            SyntheticMaps.At(middle.X, middle.Y, middle.Z - 10), CollisionChannelMask.Of(GameCollisionChannels.Minion));
        return new CollisionWorld(builder.Build());
    }

    [Fact]
    public void Its_shell_flies_up_and_over_and_explodes_at_the_player()
    {
        Fight fight = new(ArcMortarAimTests.Mortar);
        WorldMissile shell = fight.Fired(15);
        double top = shell.Muzzle.Z;
        fight.Until(() =>
        {
            top = Math.Max(top, shell.Location.Z);
            return shell.EndedAt is not null;
        }, 10);

        Assert.True(shell.InitialVelocity.Z > 0);
        Assert.True(top > shell.Muzzle.Z + 100, $"it rose {top - shell.Muzzle.Z:0} cm");
        Assert.True(shell.Exploded);
        Assert.InRange(ArcRoutes.Distance(s_feet, shell.Location), 0, 250);
        Assert.InRange(shell.HitNormal.X * shell.HitNormal.X + (shell.HitNormal.Y * shell.HitNormal.Y) + (shell.HitNormal.Z * shell.HitNormal.Z), 0.99, 1.01);
        ArcBlastLanding landed = Assert.Single(fight.Landed);
        Assert.Equal((fight.Arc.Index, Target), (landed.Arc.Index, landed.Player.Target));
        Assert.True(landed.Player.Hit.Damage.Sum(part => part.Amount) > 0);
    }

    [Fact]
    public void It_does_not_even_start_while_there_is_no_way_to_the_player_and_does_once_there_is()
    {
        Fight fight = new(ArcMortarAimTests.Mortar, roof: true);
        fight.Until(() => fight.Arcs.Missiles.Count > 0, 10, required: false);
        Assert.Empty(fight.Arcs.Missiles);
        Assert.DoesNotContain(fight.Arcs.FireLog(fight.Arc).Since(0).OfType<ArcCapabilityEventMessage>(), message => message.Event.Type == CapabilityEventType.Start);

        fight.Move(s_feet with { Y = s_feet.Y + 3000 });
        fight.Fired(15);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Its_explosion_hurts_the_arc_that_fired_only_when_the_shell_does(bool hurtsOwner)
    {
        Fight fight = new(ArcMortarAimTests.Mortar with { HurtsOwner = hurtsOwner });
        ArcHealth health = fight.Arcs.Health(fight.Arc)!;
        double before = health.Health.Sum();
        Vector3D beside = fight.Arcs.Pose(fight.Arc).Location;
        Vector3 velocity = new(0, 0, 100);
        ArcBulletImpact impact = new(beside with { Z = beside.Z + 10 }, new Vector3(0, 0, -1), new Vector3(0, 0, 1), 0.1);
        WorldMissile shell = fight.Arcs.LaunchMissile(fight.Arc, Weapon(ArcMortarAimTests.Mortar with { HurtsOwner = hurtsOwner }), beside, velocity, fight.Now,
            new ArcBulletFlight(beside, velocity, 1000, 0, impact, TestGameData.Arc(Arcs.Rocketeer).Profile.Shooting!));
        fight.Until(() => shell.EndedAt is not null, 2);
        fight.Until(() => false, Step, required: false);

        Assert.Equal(hurtsOwner, health.Health.Sum() < before);
    }

    /// <summary>An ARC in combat with a player on a floor, with or without a closed hut over the player.</summary>
    internal sealed class Fight
    {
        private readonly List<ArcSensedPlayer> _players = [];
        private int _frame;

        public Fight(ArcMortar mortar, bool roof = false)
        {
            Arcs = new ArcYard { Collision = World(roof), Players = () => _players, Change = shipped => Armed(shipped, mortar), BlastLanded = Landed.Add }.Build();
            Arc = Arcs.Spawn(Structs.Game.Enemies.Arcs.Rocketeer, s_arc, default)!;
            Move(s_feet);
            Assert.True(Arcs.ForceAlertness(Arc, new ArcForcedAlertness(ArcAiState.Combat, Target)));
        }

        public WorldArcs Arcs { get; }

        public WorldArc Arc { get; }

        public List<ArcBlastLanding> Landed { get; } = [];

        public double Now => _frame * Step;

        public void Move(Vector3D feet)
        {
            _players.Clear();
            _players.Add(new ArcSensedPlayer(Target, feet, default, CharacterStance.Stand, false, LocoMode.Still, null) { Status = PlayerStateStatus.Alive });
        }

        public WorldMissile Fired(double seconds)
        {
            Until(() => Arcs.Missiles.Count > 0, seconds);
            return Arcs.Missiles[0];
        }

        public void Until(Func<bool> done, double seconds, bool required = true)
        {
            for (int end = _frame + (int)Math.Round(seconds / Step); _frame < end;)
            {
                _frame++;
                Arcs.Advance(Now);
                if (done())
                {
                    return;
                }
            }

            Assert.False(required, $"not reached within {seconds} s");
        }

        // The hut stops shells only, so the ARC still sees who is inside.
        private static CollisionWorld World(bool roof)
        {
            MapCollisionBuilder builder = SyntheticMaps.Builder();
            int cell = builder.AddCell("/Game/Cell", []);
            PlacementFlags shells = CollisionChannelMask.Of(CollisionChannel.WorldStatic);
            Add("/Game/Test/SM_Floor.SM_Floor", new Vector3(20000, 20000, 10), s_feet with { Z = s_feet.Z - 10 },
                shells | CollisionChannelMask.Of(GameCollisionChannels.Minion) | CollisionChannelMask.Of(ArcWeaponDefaults.BulletTraceChannel));
            if (!roof)
            {
                return new CollisionWorld(builder.Build());
            }

            Add("/Game/Test/SM_Hut.SM_Hut", new Vector3(1000, 1000, 10), s_feet with { Z = s_feet.Z + 300 }, shells);
            Add("/Game/Test/SM_Front.SM_Front", new Vector3(10, 1000, 200), s_feet with { X = s_feet.X - 1000, Z = s_feet.Z + 100 }, shells);
            return new CollisionWorld(builder.Build());

            void Add(string name, Vector3 half, Vector3D at, PlacementFlags mask) =>
                builder.AddPlacement(builder.AddBody(SyntheticMaps.Body(name, boxes: [SyntheticMaps.Box(half)]) with { TraceFlag = CollisionTraceFlag.SimpleAsComplex }),
                    cell, SyntheticMaps.At(at.X, at.Y, at.Z), mask);
        }
    }
}
