using System.Numerics;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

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

    // Where it sits in the niche, off the floor.
    private static readonly Vector3D s_niche = new(100000, 100000, 1000);

    private static ArcWeapon Launcher => TestGameData.Arc(Arcs.Rocketeer).Weapon!;

    [Fact]
    public void Its_launcher_fires_one_exploding_missile_and_no_weapon_is_left_out()
    {
        Assert.All(TestGameData.Raid.ArcBuilds.Values, arc => Assert.Null(arc.UnknownWeapon));
        Assert.Equal((ArcActivationPatternKind.Single, RocketeerLauncher.CapabilityId, RocketeerLauncher.StateMachineClass),
            (Launcher.Pattern.Kind, (byte)Launcher.CapabilityId, Launcher.StateMachineClass));
        Assert.Equal((4000.0, 0.0, 90.0), (Launcher.Ability.MuzzleSpeed, Launcher.Ability.GravityScale, Launcher.Damage.Amount));
        Assert.NotNull(Launcher.Missile);
        Assert.Null(TestGameData.Arc(Arcs.Wasp).Weapon!.Missile);
        Assert.Null(TestGameData.Arc(Arcs.Hornet).Weapon!.Missile);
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
    public void Its_launcher_hangs_below_it_and_does_not_fire_up_through_it_at_a_player_above()
    {
        // The launcher's reach upward, with the lead and the spread of the shot.
        const double MaxUp = 15;
        Fight fight = new();
        fight.Player(Target, s_rocketeer with { X = s_rocketeer.X + 700, Z = s_rocketeer.Z + 1500 });
        double highest = -90;
        int fired = 0;
        fight.Until(() =>
        {
            for (; fired < fight.Fired.Count; fired++)
            {
                WorldMissile missile = fight.Fired[fired];
                Vector3 way = missile.InitialVelocity;
                Vector3D ahead = new(missile.Muzzle.X + way.X, missile.Muzzle.Y + way.Y, missile.Muzzle.Z + way.Z);
                highest = Math.Max(highest, ArcGunnery.PitchTo(fight.Arcs.Pose(fight.Rocketeer), missile.Muzzle, ahead));
            }

            return fired == 3;
        }, 60);

        Assert.InRange(highest, -90, MaxUp);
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
    public void A_broken_thruster_drops_off_from_where_it_sat_in_the_same_frame_and_comes_to_lie_below()
    {
        Fight fight = new();
        fight.Player(Target, s_feet);
        fight.Run(5);
        Assert.Empty(fight.Debris);
        ArcPose pose = fight.Arcs.Pose(fight.Rocketeer);
        fight.Arcs.Break(fight.Rocketeer, "Thruster_L_01");

        ArcDebrisEntry dropped = Assert.Single(fight.Debris);
        Assert.Equal((17, ArcDebrisEntry.WreckState), (dropped.PartId, dropped.UnknownState));
        Assert.InRange(ArcRoutes.Distance(dropped.Location, pose.Location), 215, 220);
        fight.Run(0.2);
        Assert.InRange(dropped.Location.Z - Assert.Single(fight.Debris).Location.Z, 5, 100);
        fight.Run(10);

        ArcDebrisEntry lying = Assert.Single(fight.Debris);
        Assert.InRange(lying.Location.Z, s_feet.Z - 100, s_feet.Z + 150);
        Assert.InRange(ArcRoutes.Distance(lying.Location, dropped.Location with { Z = lying.Location.Z }), 0, 600);
        fight.Run(1);
        Assert.Equal(lying, Assert.Single(fight.Debris));
        Assert.False(fight.Arcs.IsWreck(fight.Rocketeer));
    }

    [Fact]
    public void Its_wreck_comes_apart_and_its_pieces_come_to_lie_around_it()
    {
        Fight fight = new();
        fight.Player(Target, s_feet);
        fight.Run(5);
        fight.Arcs.Break(fight.Rocketeer, "Thruster_L_01");
        fight.Run(3);
        Assert.True(fight.Arcs.Kill(fight.Rocketeer));

        int[] parts = [17, 0, 6, 8, 11, 12, 13, 15, 22, 27, 32];
        int[] named = [11, 12, 13, 15];
        Assert.Equal(parts, fight.Debris.Select(piece => piece.PartId));
        Assert.All(fight.Debris, piece => Assert.Equal(named.Contains(piece.PartId) ? 0 : ArcDebrisEntry.WreckState, piece.UnknownState));
        Assert.All(fight.Debris.Where(piece => named.Contains(piece.PartId)), piece => Assert.InRange(ArcRoutes.Distance(piece.Location, default), 0, 1));
        fight.Run(15);

        Vector3D wreck = fight.Arcs.Pose(fight.Rocketeer).Location;
        Assert.Equal(parts, fight.Debris.Select(piece => piece.PartId));
        Assert.All(fight.Debris.Where(piece => piece.UnknownState != 0), piece => Assert.InRange(piece.Location.Z, s_feet.Z - 200, s_feet.Z + 400));
        Assert.All(fight.Debris.Where(piece => piece.PartId is 6 or 8 or 22 or 27 or 32),
            piece => Assert.InRange(ArcRoutes.Distance(piece.Location, wreck with { Z = piece.Location.Z }), 100, 1500));
        // A client that meets the wreck now sees the thruster gone before the death takes the rest.
        Assert.Equal([17], DebrisOf(fight.Arcs.OpenState(fight.Rocketeer)).Select(piece => piece.PartId));
    }

    [Fact]
    public void A_hit_on_a_part_already_gone_lands_on_its_frame()
    {
        Fight fight = new();
        fight.Player(Target, s_feet);
        fight.Run(2);
        fight.Arcs.Break(fight.Rocketeer, "Thruster_L_01");
        ArcHealth health = fight.Arcs.Health(fight.Rocketeer)!;
        double before = health.FrameHealth;

        fight.Arcs.Shoot(fight.Rocketeer, "Thruster_L_01", ArcDamageSamples.FerroI, 1000, s_rocketeer, 7);

        Assert.True(health.FrameHealth < before);
        Assert.Equal(0, health.Health[17]);
    }

    [Theory]
    [InlineData(268, false, true)]
    [InlineData(268, true, false)]
    [InlineData(275, true, true)]
    public void Wedged_with_a_thruster_gone_it_backs_out_instead_of_pushing_on_until_it_destroys_itself(int half, bool front, bool roof)
    {
        Fight fight = new(niche: new Niche(half, front, roof), at: s_niche);
        fight.Player(Target, s_feet);
        fight.Run(0.5);
        fight.Arcs.Break(fight.Rocketeer, "Thruster_L_01");
        fight.Run(39.5);

        Assert.False(fight.Arcs.IsWreck(fight.Rocketeer));
        Assert.True(ArcRoutes.Distance(fight.Arcs.Pose(fight.Rocketeer).Location, s_niche) > 500);
        string[] entries = [.. fight.Arcs.DamageEvents.Where(entry => entry.Name == WorldArcs.BackOutEventName).Select(entry => entry.Entry)];
        Assert.Contains(" backs out to (", entries[0], StringComparison.Ordinal);
        Assert.Contains(entries, entry => entry.Contains(" goes on", StringComparison.Ordinal));
        Assert.DoesNotContain(fight.Arcs.DamageEvents, entry => entry.Name == WorldArcs.InsideEventName && entry.Entry.Contains("went through", StringComparison.Ordinal));
    }

    // Walls this far (cm) on either side of the niche, and whether one in front, or a roof and a floor, close it too.
    private sealed record Niche(int Half, bool Front, bool Roof);

    private static IReadOnlyList<ArcDebrisEntry> DebrisOf(IReadOnlyDictionary<int, PendulumSlot> state)
    {
        PendulumSlot slot = state[Arcs.Rocketeer.Blackboard.DebrisSlot];
        return ArcDebrisList.FromValue(slot.Value).Entries;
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

        public Fight(bool wall = false, Niche? niche = null, Vector3D? at = null)
        {
            _world = World(wall, niche);
            Arcs = new ArcYard { Collision = _world, Players = () => _players, BlastLanded = Blasts.Add }.Build();
            Rocketeer = Arcs.Spawn(Structs.Game.Enemies.Arcs.Rocketeer, at ?? s_rocketeer, default)!;
        }

        // The pieces its clients are told of now.
        public IReadOnlyList<ArcDebrisEntry> Debris => DebrisOf(Arcs.State(Rocketeer));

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
                new ArcBulletFlight(from, velocity, Launcher.Ability.Range, 0, impact, TestGameData.Arc(Structs.Game.Enemies.Arcs.Rocketeer).Profile.Shooting!));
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

        // A floor at the players' feet and, when asked for, a wall between them and the Rocketeer or a niche around it, open
        // only away from them.
        private static CollisionWorld World(bool wall, Niche? niche)
        {
            MapCollisionBuilder builder = SyntheticMaps.Builder();
            int cell = builder.AddCell("/Game/Cell", []);
            PlacementFlags mask = CollisionChannelMask.Of(GameCollisionChannels.Minion) | CollisionChannelMask.Of(ArcWeaponDefaults.BulletTraceChannel)
                | CollisionChannelMask.Of(ArcExplosionDefaults.OcclusionTraceChannel) | CollisionChannelMask.Of(ArcExplosionDefaults.PartOcclusionTraceChannel);
            Add("/Game/Test/SM_Floor.SM_Floor", new Vector3(20000, 20000, 10), s_feet with { Z = s_feet.Z - 10 });
            if (niche is not null)
            {
                int half = niche.Half;
                Vector3 side = new(half, 10, 600);
                Vector3 cover = new(half, half, 10);
                Add("/Game/Test/SM_NicheLeft.SM_NicheLeft", side, s_niche with { Y = s_niche.Y - half - 10 });
                Add("/Game/Test/SM_NicheRight.SM_NicheRight", side, s_niche with { Y = s_niche.Y + half + 10 });
                if (niche.Roof)
                {
                    Add("/Game/Test/SM_NicheRoof.SM_NicheRoof", cover, s_niche with { Z = s_niche.Z + half + 10 });
                    Add("/Game/Test/SM_NicheFloor.SM_NicheFloor", cover, s_niche with { Z = s_niche.Z - half - 10 });
                }

                if (niche.Front)
                {
                    Add("/Game/Test/SM_NicheFront.SM_NicheFront", new Vector3(10, half + 20, 600), s_niche with { X = s_niche.X + half + 10 });
                }
            }

            if (wall)
            {
                Add("/Game/Test/SM_Wall.SM_Wall", new Vector3(10, 2000, 3000), s_feet with { X = s_feet.X - WallDistance });
            }

            return new CollisionWorld(builder.Build());

            void Add(string name, Vector3 size, Vector3D at)
            {
                CollisionBody box = SyntheticMaps.Body(name, boxes: [SyntheticMaps.Box(size)]) with { TraceFlag = CollisionTraceFlag.SimpleAsComplex };
                builder.AddPlacement(builder.AddBody(box), cell, SyntheticMaps.At(at.X, at.Y, at.Z), mask);
            }
        }
    }
}
