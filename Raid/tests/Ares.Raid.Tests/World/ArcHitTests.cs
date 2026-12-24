using Ares.Common.Game.Enemies;
using Ares.Common.Testing;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Physics;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

public sealed class ArcHitTests
{
    private const double Step = 1.0 / 30;

    // Spin about an axis, in radians per second, above which a change of its sign counts as an overshoot.
    private const double ReversalSpin = 5 * Math.PI / 180;

    private static ArcMovementProfile Wasp => ShippedContent.Value.ArcProfiles[Arcs.Wasp].Flight!;

    [Fact]
    public void A_ferro_hit_through_the_centre_of_mass_pushes_a_wasp_by_force_times_multiplier_as_an_impulse()
    {
        ArcHitFlight hit = new(Wasp, new ArcPose(new Vector3D(1000, 2000, 5000), default, 0, 0, true), new Vector3D(1000, 2000, 5000), null, 0, 1);
        Vector3D centre = hit.Body.Position;

        Assert.True(hit.Hit(centre, new Vector3D(3, 0, 0), Wasp.Physics.HitImpulse(ForceMagnitude.Small)));

        // 40000 (small, a Ferro I bullet) x 4.5 (the Wasp's small multiplier) as an impulse, on 123.3 kg.
        Assert.Equal(40000 * 4.5 / 123.3, hit.Body.Velocity.X, 1e-6);
        Assert.Equal(1460, hit.Body.Velocity.X, 1.0);
        Assert.Equal((0.0, 0.0), (hit.Body.Velocity.Y, hit.Body.Velocity.Z));
        Assert.Equal(0, Length(hit.Body.AngularVelocity), 1e-9);
        Assert.Equal(1, hit.Hits);
        Assert.False(hit.Hit(centre, default, 1000));
        Assert.False(hit.Hit(centre, new Vector3D(1, 0, 0), 0));
    }

    [Fact]
    public void An_off_centre_hit_spins_it_by_the_impulse_s_moment_over_its_inertia()
    {
        ArcPhysicsProfile physics = Wasp.Physics;
        double impulse = physics.HitImpulse(ForceMagnitude.VerySmall);
        ArcHitFlight side = new(Wasp, new ArcPose(new Vector3D(0, 0, 5000), default, 0, 0, true), new Vector3D(0, 0, 5000), null, 0, 1);
        Vector3D centre = side.Body.Position;
        side.Hit(centre with { Y = centre.Y + 20 }, new Vector3D(1, 0, 0), impulse);
        // (0, 20, 0) x (J, 0, 0) = (0, 0, -20 J): it yaws clockwise seen from above.
        Assert.Equal(-20 * impulse / physics.Inertia.Z, side.Body.AngularVelocity.Z, 1e-6);
        Assert.Equal(0, Math.Abs(side.Body.AngularVelocity.X) + Math.Abs(side.Body.AngularVelocity.Y), 1e-9);
        Assert.Equal(impulse / physics.Mass, side.Body.Velocity.X, 1e-6);

        ArcHitFlight above = new(Wasp, new ArcPose(new Vector3D(0, 0, 5000), default, 0, 0, true), new Vector3D(0, 0, 5000), null, 0, 1);
        centre = above.Body.Position;
        above.Hit(centre with { Z = centre.Z + 20 }, new Vector3D(1, 0, 0), impulse);
        // (0, 0, 20) x (J, 0, 0) = (0, 20 J, 0): a hit high up from behind pitches it nose down.
        Assert.Equal(20 * impulse / physics.Inertia.Y, above.Body.AngularVelocity.Y, 1e-6);

        // A point beyond its body radius is taken at the radius.
        ArcHitFlight far = new(Wasp, new ArcPose(new Vector3D(0, 0, 5000), default, 0, 0, true), new Vector3D(0, 0, 5000), null, 0, 1);
        centre = far.Body.Position;
        far.Hit(centre with { Y = centre.Y + 1000 }, new Vector3D(1, 0, 0), impulse);
        Assert.Equal(-Wasp.BodyRadius * impulse / physics.Inertia.Z, far.Body.AngularVelocity.Z, 1e-6);
    }

    [Fact]
    public void A_hit_that_cannot_be_calculated_with_reaches_no_arc()
    {
        ScriptedPlayer session = new(loadout: WeaponTests.WithWeapons());
        session.Possess();
        WorldArcs arcs = session.Raid.Arcs;
        WorldArc arc = SpawnOnRoute(session);
        BulletHit hit = Shot(session.Member.Id, arc, arcs.Pose(arc).Location, new Vector3D(0, 1, 0)).FromHand(session.Raid);
        ArcAiState before = arcs.AiState(arc);
        Vector3D far = new(1.7e308, 0, 0);

        foreach (BulletHit endless in (BulletHit[])
        [
            hit with { Hit = hit.Hit with { TraceStart = new Vector3D(-1.7e308, 0, 0), TraceEnd = far } },
            hit with { Hit = hit.Hit with { ImpactPoint = far }, ActorLocation = new Vector3D(-1.7e308, 0, 0) },
            hit with { Hit = hit.Hit with { TraceEnd = new Vector3D(double.NaN, 0, 0) } },
        ])
        {
            session.Raid.BulletHits.Sink!.Hit(endless);
        }

        Assert.Equal(0, Assert.IsType<ArcHitReactions>(session.Raid.BulletHits.Sink).Applied);
        Assert.Null(arcs.HitFlight(arc));
        Assert.Equal(before, arcs.AiState(arc));
    }

    [Fact]
    public void A_hit_through_the_raid_sink_throws_a_route_wasp_off_its_idle_flight_until_it_is_calm_then_it_flies_on_without_a_jump()
    {
        ScriptedPlayer session = new(loadout: WeaponTests.WithWeapons());
        session.Possess();
        Assert.Equal(TestGameData.Items.FerroI.TechnicalName, session.Raid.Player(session.Member.Id)!.Weapons.Firearm);
        WorldArcs arcs = session.Raid.Arcs;
        // Its route is far from the player.
        arcs.Dormancy = false;
        WorldArc arc = SpawnOnRoute(session);
        double time = 1000;
        for (; time < 1010; time += Step)
        {
            arcs.Advance(time);
        }

        ArcPose before = arcs.Pose(arc);
        Assert.True(before.Flying);
        Assert.Equal(default, before.AngularVelocity);
        session.Raid.BulletHits.Sink!.Hit(Shot(session.Member.Id, arc, before.Location, new Vector3D(0, 1, 0)).FromHand(session.Raid));

        ArcHitFlight reaction = Assert.IsType<ArcHitFlight>(arcs.HitFlight(arc));
        Assert.Equal(1, Assert.IsType<ArcHitReactions>(session.Raid.BulletHits.Sink).Applied);
        // A Ferro I's bullets hit as small: the Wasp takes 1460 cm/s along the shot on top of its velocity.
        Assert.Equal(1460, reaction.Body.Velocity.Y - before.Velocity.Y, 1.0);
        Assert.Equal(0, reaction.Body.Velocity.X - before.Velocity.X, 1e-6);
        // Taking over keeps its pose.
        ArcPose taken = arcs.Pose(arc);
        Assert.True(Distance(before.Location, taken.Location) < 1e-6);
        Assert.Equal(before.Yaw, taken.Yaw, 1e-6);

        // The shooter is identified at once: combat on them.
        Assert.Equal((ArcAiState.Combat, ArcAiState.FullAwareness, session.Player.AiTarget), (arcs.AiState(arc).Alertness, arcs.AiState(arc).Awareness, arcs.Target(arc)));
        Assert.NotNull(taken.ThrusterForces);
        ArcPose previous = taken;
        double? handedBack = null;
        double fastest = 0;
        double maxSpin = 0;
        double handBackJump = 0;
        double handBackTurn = 0;
        for (time += Step; time < 1040; time += Step)
        {
            arcs.Advance(time);
            ArcPose pose = arcs.Pose(arc);
            double moved = Distance(previous.Location, pose.Location);
            double turned = Math.Max(Math.Abs(Math.IEEERemainder(pose.Yaw - previous.Yaw, 2 * Math.PI)),
                Math.Max(Math.Abs(pose.Pitch - previous.Pitch), Math.Abs(pose.Roll - previous.Roll))) * 180 / Math.PI;
            fastest = Math.Max(fastest, moved / Step);
            maxSpin = Math.Max(maxSpin, Length(pose.AngularVelocity));
            handedBack ??= arcs.HitFlight(arc) is null ? time : null;
            if (handedBack is { } back && time - back <= 0.5)
            {
                // The steps around going back to its idle flight move and turn it no more than its flight does.
                (handBackJump, handBackTurn) = (Math.Max(handBackJump, moved), Math.Max(handBackTurn, turned));
            }

            Assert.True(pose.Flying);
            previous = pose;
        }

        TestContext.Current.TestOutputHelper?.WriteLine(FormattableString.Invariant(
            $"handed back after {handedBack - 1010:F2} s; fastest {fastest:F0} cm/s, spin {maxSpin:F2} rad/s; around hand-back steps up to {handBackJump:F2} cm, {handBackTurn:F3} deg"));
        Assert.NotNull(handedBack);
        Assert.InRange(handedBack.Value - 1010, Wasp.Physics.CalmSeconds, Wasp.Physics.CalmSeconds + 10);
        Assert.InRange(fastest, 1000, 2000);
        Assert.True(maxSpin > 0, "frames carried its spin");
        Assert.InRange(handBackJump, 0, 15);
        Assert.InRange(handBackTurn, 0, 2);
        Assert.Null(arcs.HitFlight(arc));
        // It flies its route again.
        Vector3D resumed = arcs.Pose(arc).Location;
        for (; time < 1060; time += Step)
        {
            arcs.Advance(time);
        }

        Assert.True(Distance(resumed, arcs.Pose(arc).Location) > 100, "it flies on");
        Assert.Equal(default, arcs.Pose(arc).AngularVelocity);
        // Back to its idle thrusters.
        Assert.Null(arcs.Pose(arc).ThrusterForces);
    }

    [Fact]
    public void Only_so_many_hits_of_a_class_push_it_within_a_second()
    {
        ScriptedPlayer session = new();
        WorldArcs arcs = session.Raid.Arcs;
        Vector3D at = session.Member.Spawn.Location with { Z = session.Member.Spawn.Location.Z + 300 };
        WorldArc arc = arcs.Spawn(Arcs.Wasp, at, default)!;
        arcs.Advance(1000);

        Assert.Equal([true, true, false, false], Enumerable.Range(0, 4).Select(_ => Push(ForceMagnitude.Small)));
        Assert.Equal(2, arcs.HitFlight(arc)!.Hits);
        // Each class counts on its own.
        Assert.Equal([true, true, true, true, false], Enumerable.Range(0, 5).Select(_ => Push(ForceMagnitude.VerySmall)));
        arcs.Advance(1000.9);
        Assert.False(Push(ForceMagnitude.Small));
        arcs.Advance(1001);
        Assert.Equal([true, true, false], Enumerable.Range(0, 3).Select(_ => Push(ForceMagnitude.Small)));

        // A wreck is knocked by every hit.
        Assert.True(arcs.Kill(arc));
        Assert.True(Push(ForceMagnitude.Small));
        return;

        bool Push(ForceMagnitude magnitude) => arcs.ApplyBulletHit(arc, arcs.Pose(arc).Location, new Vector3D(1, 0, 0), magnitude);
    }

    [Fact]
    public void A_hit_wasp_placed_by_hand_keeps_hovering_where_it_was_placed()
    {
        ScriptedPlayer session = new();
        WorldArcs arcs = session.Raid.Arcs;
        Vector3D at = session.Member.Spawn.Location with { Z = session.Member.Spawn.Location.Z + 300 };
        WorldArc arc = arcs.Spawn(Arcs.Wasp, at, default)!;
        arcs.Advance(1000);
        Assert.False(arcs.Pose(arc).Flying);

        Assert.True(arcs.ApplyBulletHit(arc, at, new Vector3D(1, 1, 0), ForceMagnitude.VerySmall));
        Assert.False(arcs.ApplyBulletHit(arc, at, default, ForceMagnitude.Heavy));
        Assert.False(arcs.ApplyBulletHit(arc, at, new Vector3D(1, 0, 0), ForceMagnitude.None));
        double farthest = 0;
        for (double time = 1000 + Step; time < 1020; time += Step)
        {
            arcs.Advance(time);
            farthest = Math.Max(farthest, Distance(arcs.Pose(arc).Location, at));
        }

        ArcHitFlight reaction = Assert.IsType<ArcHitFlight>(arcs.HitFlight(arc));
        Assert.True(reaction.Calm);
        Assert.InRange(farthest, 20, 1000);
        Assert.True(Distance(arcs.Pose(arc).Location, at) < 50, "it came back to its place");
        Assert.True(arcs.Pose(arc).Flying);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(9)]
    public void Once_it_settled_after_a_hit_it_stays_calm_where_it_was_hit(int seed)
    {
        Vector3D at = new(0, 0, 5000);
        ArcHitFlight hit = new(Wasp, new ArcPose(at, default, 0, 0, true), at, null, 0, seed);
        hit.Hit(at, new Vector3D(1, 1, 0), Wasp.Physics.HitImpulse(ForceMagnitude.VerySmall));
        double mostTilt = 0;
        double farthest = 0;
        int restless = 0;
        for (int index = 1; index <= 900; index++)
        {
            hit.Advance(index * Step);
            if (index <= 300)
            {
                continue;
            }

            mostTilt = Math.Max(mostTilt, hit.Tilt);
            farthest = Math.Max(farthest, Distance(hit.Pose.Location, at));
            restless += hit.Calm ? 0 : 1;
        }

        TestContext.Current.TestOutputHelper?.WriteLine(FormattableString.Invariant($"10-30 s on: {restless} steps not calm, tilt up to {mostTilt:F1} deg, up to {farthest:F0} cm off"));
        Assert.Equal(0, restless);
        Assert.InRange(farthest, 0, 50);
    }

    [Theory]
    [InlineData(20, 0)]
    [InlineData(0, 20)]
    [InlineData(15, 15)]
    public void A_ferro_hit_s_spin_and_speed_die_down_within_the_game_s_bands(double side, double up)
    {
        Vector3D at = new(0, 0, 5000);
        ArcHitFlight hit = new(Wasp, new ArcPose(at, default, 0, 0, true), at, null, 0, 4);
        for (int index = 1; index <= 90; index++)
        {
            hit.Advance(index * Step);
        }

        Vector3D centre = hit.Body.Position;
        hit.Hit(centre with { Y = centre.Y + side, Z = centre.Z + up }, new Vector3D(1, 0, 0), Wasp.Physics.HitImpulse(ForceMagnitude.Small));
        Vector3D spin = hit.Body.AngularVelocity;
        double speed = Length(hit.Body.Velocity);
        // The axis it spins most about, and its spin about it.
        int axis = Math.Abs(spin.Z) >= Math.Max(Math.Abs(spin.X), Math.Abs(spin.Y)) ? 2 : Math.Abs(spin.Y) >= Math.Abs(spin.X) ? 1 : 0;
        double peak = Component(spin, axis);
        double? halfLife = null;
        double previous = Length(spin);
        int reversals = 0;
        int sign = Math.Sign(peak);
        double speedHalf = speed;
        double speedOne = speed;
        double? knockGone = null;
        for (int index = 1; index <= 90; index++)
        {
            hit.Advance(3 + (index * Step));
            double now = Component(hit.Body.AngularVelocity, axis);
            double magnitude = Length(hit.Body.AngularVelocity);
            // Interpolated on a log scale between the steps around it.
            halfLife ??= magnitude < Length(spin) / 2 ? (index - 1 + (Math.Log(previous / (Length(spin) / 2)) / Math.Log(previous / magnitude))) * Step : null;
            previous = magnitude;
            if (Math.Abs(now) > ReversalSpin && Math.Sign(now) != sign)
            {
                (reversals, sign) = (reversals + 1, Math.Sign(now));
            }

            knockGone ??= hit.Body.Velocity.X < 0.2 * speed ? index * Step : null;
            speedHalf = index == 15 ? Length(hit.Body.Velocity) : speedHalf;
            speedOne = index == 30 ? Length(hit.Body.Velocity) : speedOne;
        }


        double brakingHalf = (speed - speedHalf) / 0.5 / 100;
        double brakingOne = (speedHalf - speedOne) / 0.5 / 100;
        TestContext.Current.TestOutputHelper?.WriteLine(FormattableString.Invariant(
            $"spin {Length(spin) * 180 / Math.PI:F0} deg/s (axis {axis}), half-life {halfLife:F3} s, reversals {reversals}; speed {speed:F0} cm/s, braking {brakingHalf:F1} m/s2 (0-0.5 s), {brakingOne:F1} m/s2 (0.5-1 s), knock under 20 % after {knockGone:F2} s"));
        Assert.InRange(halfLife ?? double.PositiveInfinity, 0.07, 0.17);
        // It overshoots and wobbles a few times as it brakes and rights itself.
        Assert.InRange(reversals, 1, 8);
        // Its knock along the shot is mostly braked away within a second and a half.
        Assert.InRange(knockGone ?? double.PositiveInfinity, 0.3, 1.6);
        return;

        static double Component(Vector3D value, int index) => index switch { 0 => value.X, 1 => value.Y, _ => value.Z };
    }

    [Fact]
    public void After_a_hit_it_holds_where_it_was_hit_instead_of_heading_on_to_its_destination()
    {
        Vector3D at = new(0, 0, 5000);
        ArcHitFlight hit = new(Wasp, new ArcPose(at, default, 0, 0, true), new Vector3D(20000, 0, 5000), null, 0, 3);
        for (int index = 1; index <= 30; index++)
        {
            hit.Advance(index * Step);
        }

        Vector3D struck = hit.Pose.Location;
        Assert.True(struck.X > 10, "it heads for its destination until it is hit");
        hit.Hit(hit.Body.Position, new Vector3D(0, 1, 0), Wasp.Physics.HitImpulse(ForceMagnitude.Small));
        double farthest = 0;
        for (int index = 31; index <= 300; index++)
        {
            hit.Advance(index * Step);
            farthest = Math.Max(farthest, Distance(hit.Pose.Location, struck));
        }

        TestContext.Current.TestOutputHelper?.WriteLine(FormattableString.Invariant($"pushed up to {farthest:F0} cm, {Distance(hit.Pose.Location, struck):F0} cm off 9 s on"));
        // A Ferro I knocks a Wasp a few metres and it comes back tightly, where its destination is 200 m on.
        Assert.InRange(farthest, 300, 1200);
        Assert.InRange(Distance(hit.Pose.Location, struck), 0, 60);
    }

    [Fact]
    public void While_it_reacts_its_frames_carry_its_raw_velocity_varying_thruster_levels_and_combat_alertness()
    {
        Vector3D at = new(0, 0, 5000);
        ArcHitFlight hit = new(Wasp, new ArcPose(at, default, 0, 0, true), at, null, 0, 5);
        hit.Advance(Step);
        hit.Hit(hit.Body.Position with { Z = hit.Body.Position.Z + 15 }, new Vector3D(1, 0, 0), Wasp.Physics.HitImpulse(ForceMagnitude.Small));
        hit.Advance(2 * Step);
        // A step on, the frame (a step behind) shows the knock at full speed, unsmoothed.
        Assert.Equal(40000 * 4.5 / 123.3, hit.Pose.Velocity.X, 5.0);

        HashSet<ulong> seen = [];
        int[] levels = new int[ArcTransform.MaxThrusterForceLevel + 1];
        for (int index = 3; index <= 90; index++)
        {
            hit.Advance(index * Step);
            ArcPose pose = hit.Pose;
            ulong forces = Assert.IsType<ulong>(pose.ThrusterForces);
            seen.Add(forces);
            for (int thruster = 0; thruster < Wasp.Physics.Thrusters.Count; thruster++)
            {
                levels[(int)((forces >> (thruster * ArcTransform.ThrusterForceLevelBits)) & ArcTransform.MaxThrusterForceLevel)]++;
            }
        }

        TestContext.Current.TestOutputHelper?.WriteLine($"{seen.Count} distinct thruster values; levels 0-3: {string.Join(", ", levels)}");
        Assert.True(seen.Count >= 5, "its thruster levels change as it fights the hit");
        Assert.True(levels[ArcTransform.MaxThrusterForceLevel] > 0 && levels[0] + levels[1] > 0, "some thrusters push hard while others ease off");

        ArcBlackboard wasp = Arcs.Wasp.Blackboard;
        IReadOnlyDictionary<int, PendulumSlot> state = ArcFrames.State(wasp, hit.Pose, ArcAiStates.Idle);
        PendulumField forcesField = PendulumRegistry.Descriptors[ArcTransform.DescriptorId].Fields[ArcTransform.ThrusterForcesField];
        Assert.Equal(hit.Pose.ThrusterForces, PendulumCodec.Integer(forcesField, state[wasp.TransformSlot].Value));
        IReadOnlyDictionary<int, PendulumSlot> idle = ArcFrames.State(wasp, new ArcPose(at, default, 0, 0, true), ArcAiStates.Idle);
        Assert.Equal(ArcTransform.IdleThrusterForces(4), PendulumCodec.Integer(forcesField, idle[wasp.TransformSlot].Value));
    }

    [Fact]
    public void Its_reaction_is_deterministic()
    {
        Assert.Equal(Run(), Run());
        return;

        static List<ArcPose> Run()
        {
            ArcHitFlight hit = new(Wasp, new ArcPose(new Vector3D(0, 0, 5000), new Vector3D(300, 0, 0), 0.3, -0.1, true, 0.05), new Vector3D(500, 0, 5000), null, 0, 9);
            hit.Hit(hit.Body.Position with { Y = hit.Body.Position.Y + 15 }, new Vector3D(0, 1, 0.2), Wasp.Physics.HitImpulse(ForceMagnitude.Medium));
            List<ArcPose> poses = [];
            for (int index = 1; index <= 150; index++)
            {
                hit.Advance(index * Step);
                poses.Add(hit.Pose);
            }

            return poses;
        }
    }

    [Fact]
    public void Idle_frames_leave_the_angular_velocity_at_rest_and_hit_frames_carry_it()
    {
        ArcBlackboard wasp = Arcs.Wasp.Blackboard;
        ArcPose idle = new(new Vector3D(1100, 2000, 300), new Vector3D(320, 0, -15.6), Math.PI / 2, -17 * Math.PI / 180, true);
        IReadOnlyDictionary<int, PendulumSlot> state = ArcFrames.State(wasp, idle, ArcAiStates.Idle);
        byte[] defaults = PendulumCodec.Default.DefaultValue(ArcTransform.DescriptorId);
        PendulumField[] angular = [.. Enumerable.Range(ArcTransform.AngularVelocityXField, 3).Select(field => PendulumRegistry.Descriptors[ArcTransform.DescriptorId].Fields[field])];
        Assert.All(angular, field => Assert.Equal(PendulumCodec.Integer(field, defaults), PendulumCodec.Integer(field, state[wasp.TransformSlot].Value)));

        // 1000 deg/s each way: half the range.
        const double Spin = 1000 * Math.PI / 180;
        IReadOnlyDictionary<int, PendulumSlot> spinning = ArcFrames.State(wasp, idle with { AngularVelocity = new Vector3D(0, -Spin, Spin) }, ArcAiStates.Idle);
        Assert.Equal([256UL, 128UL, 384UL], angular.Select(field => PendulumCodec.Integer(field, spinning[wasp.TransformSlot].Value)));
    }

    internal static WorldArc SpawnOnRoute(ScriptedPlayer session)
    {
        ArcSpawner spawner = TestGameData.Raid.ArcSpawners.First(item => item is { EnemyTable: "EGT_StaticWorld_WaspSingle", Routes.Count: 1 });
        return session.Raid.Arcs.Spawn(Arcs.Wasp, spawner, TestGameData.Dam.SplinePaths, Wasp, null, 5)!;
    }

    internal static BulletHit Shot(long shooter, WorldArc arc, Vector3D at, Vector3D direction)
    {
        Vector3D start = new(at.X - (1000 * direction.X), at.Y - (1000 * direction.Y), at.Z - (1000 * direction.Z));
        Vector3D end = new(at.X + (1000 * direction.X), at.Y + (1000 * direction.Y), at.Z + (1000 * direction.Z));
        HitResult result = new() { BlockingHit = true, Location = at, ImpactPoint = at, TraceStart = start, TraceEnd = end };
        return new BulletHit(shooter, FunctionNames.ServerHandleClientHitOnPawn, 1, BulletHitTarget.Arc, arc.Guid, arc, result, 19000, at, 0);
    }

    private static double Distance(Vector3D left, Vector3D right) =>
        Math.Sqrt(((left.X - right.X) * (left.X - right.X)) + ((left.Y - right.Y) * (left.Y - right.Y)) + ((left.Z - right.Z) * (left.Z - right.Z)));

    private static double Length(Vector3D value) => Math.Sqrt((value.X * value.X) + (value.Y * value.Y) + (value.Z * value.Z));
}
