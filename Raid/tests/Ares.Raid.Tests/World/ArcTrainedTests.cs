using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Enemies.Movement.Trained;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>The physics and the networks of ARCs that learned to walk, with a made-up ARC.</summary>
public sealed class ArcTrainedTests
{
    private const double Tick = ArcWalking.StepSeconds;

    private static ArcWalkingProfile Profile => (ArcWalkingProfile)ShippedContent.Value.ArcProfiles[Arcs.Leaper].Movement!;

    [Fact]
    public void A_box_weighs_in_its_middle_and_is_harder_to_turn_the_longer_it_is()
    {
        Double3[] box = [.. from x in new[] { 10.0, 50 } from y in new[] { 0.0, 20 } from z in new[] { -5.0, 5 } select new Double3(x, y, z)];

        // A corner within and one on a side change nothing.
        ArcMass mass = ArcMass.Of(12, [[.. box, new Double3(30, 5, 1), new Double3(30, 20, 0)]]).GetValueOrDefault();

        AssertNear(new Double3(30, 10, 0), mass.Middle, 0.01);
        Assert.Equal((20 * 20) + (10 * 10), mass.Inertia.Xx, 0.5);
        Assert.Equal((40 * 40) + (10 * 10), mass.Inertia.Yy, 0.5);
        Assert.Equal((40 * 40) + (20 * 20), mass.Inertia.Zz, 0.5);
        Assert.Equal(0, mass.Inertia.Xy, 0.5);

        // So does how finely its sides are cut up.
        Double3[] fine = [.. from x in Enumerable.Range(0, 9) from y in Enumerable.Range(0, 5) from z in Enumerable.Range(0, 3) select new Double3(10 + (x * 5), y * 5, -5 + (z * 5))];
        Assert.Equal(mass.Inertia.Zz, ArcMass.Of(12, [fine]).GetValueOrDefault().Inertia.Zz, 0.5);

        // Two halves are the same as the whole.
        Double3[][] halves = [[.. box.Select(corner => corner with { X = Math.Min(corner.X, 30) })], [.. box.Select(corner => corner with { X = Math.Max(corner.X, 30) })]];
        ArcMass both = ArcMass.Of(12, halves).GetValueOrDefault();
        AssertNear(mass.Middle, both.Middle, 0.01);
        Assert.Equal(mass.Inertia.Zz, both.Inertia.Zz, 0.5);
        Assert.Null(ArcMass.Of(12, [[.. box.Take(3)]]));
    }

    [Fact]
    public void A_network_gives_what_its_layers_add_up_to()
    {
        ArcTrainedWalk walk = TrainedShape.Walk(ArcTrainedGait.Walk) with { PointLayers = [5, 9], Layers = [21, 11, 22], Features = 17 };
        Random random = new(3);
        float[] weights = Numbers(walk.WeightCount());
        float[] points = Numbers(walk.Sight.Points * ArcTrainedWalk.PointValues);
        float[] features = Numbers(walk.Features);
        float[] actions = new float[walk.Actions];

        // What is 0 is left out on the way.
        (features[3], features[4]) = (0, 0);
        new ArcWalkNetwork(walk, weights).Decide(points, features, actions, new ArcWalkScratch());

        float[] expected = Expected(walk, weights, points, features);
        for (int action = 0; action < actions.Length; action++)
        {
            Assert.Equal(expected[action], actions[action], 1e-4f);
        }

        Assert.Throws<ArgumentException>(() => new ArcWalkNetwork(walk, weights.AsSpan(1)));
        return;

        float[] Numbers(int count) => [.. Enumerable.Range(0, count).Select(_ => (random.NextSingle() * 1.2f) - 0.6f)];
    }

    [Fact]
    public void In_the_air_its_middle_falls_like_a_stone_and_only_what_is_outside_turns_it()
    {
        ArcSurroundings nothing = new(null, double.NegativeInfinity);
        ArcJointedBody body = new(TrainedShape.Frame, nothing) { Drives = new ArcJointDrives(180000, 52500, 7e6) };
        body.Reset(new Double3(0, 0, 5000), Quaternion.Identity);
        body.Velocity = new Double3(300, 0, 200);
        body.TurnAt(new Double3(0.5, 0.2, 1));
        foreach (ArcLimb limb in body.Limbs)
        {
            // Its legs kick all the while.
            limb.KneeTarget = 0.4;
        }

        (Double3 middle, Double3 turning) = Whole(body);
        Double3 speed = Speed(body);
        const int Ticks = 15;
        for (int tick = 0; tick < Ticks; tick++)
        {
            body.Tick(Tick);
        }

        const double Time = Ticks * Tick;
        (Double3 after, Double3 turned) = Whole(body);
        AssertNear(middle + (speed * Time) + new Double3(0, 0, -0.5 * ArcJointedBody.Gravity * Time * Time), after, 4);
        AssertNear(turning, turned, turning.Length() * 0.05);
        Assert.InRange(body.Limbs[0].Knee, 0.3, 0.5);
    }

    [Fact]
    public void One_whose_forces_get_out_of_hand_stands_again_where_it_was()
    {
        ArcJointedBody body = new(TrainedShape.Frame, new ArcSurroundings(null, 0)) { Drives = new ArcJointDrives(180000, 52500, 7e6) };
        Double3 place = new(100, 200, 500);
        body.Reset(place, Quaternion.Identity);
        foreach (double wrong in new[] { double.NaN, double.PositiveInfinity, 1e30 })
        {
            body.Velocity = new Double3(10, 0, 0);
            body.Twist = new Double3(wrong, 0, 0);
            body.Tick(Tick);
            Assert.Equal((place, default, default), (body.Place, body.Velocity, body.Spin));
        }

        body.Twist = default;
        body.Tick(Tick);
        Assert.InRange(body.Place.Z, 490, 500);
    }

    [Fact]
    public void Its_ways_of_walking_may_remember_another_number_of_points()
    {
        ArcTrainedRig rig = new(Profile, TrainedShape.Gaits(), new ArcWalkScratch(), null, null, 1);
        rig.Place(new Double3(500, 0, 30), 90);
        foreach (double speed in new double[] { 300, 2000, 300, 2000 })
        {
            Run(rig, 1, new ArcStrideOrder(new Double3(500, 5000, 30), speed, 5000, null));
        }

        Assert.InRange(rig.Location.Z, 30, 500);
    }

    [Fact]
    public void Its_joints_never_come_apart_and_without_strength_it_drops_to_the_ground()
    {
        ArcTrainedRig rig = new(Profile, TrainedShape.Gaits(), new ArcWalkScratch(), null, null, 1);
        rig.Place(new Double3(500, 0, 30), 90);
        Assert.InRange(rig.Ground.Z, 29, 31);
        double high = rig.Location.Z;
        Run(rig, 3, ArcStrideOrder.Stand());
        Assert.InRange(rig.Location.Z, high - 15, high + 15);
        Assert.False(rig.Still);

        // Where nobody is near it stops altogether.
        Run(rig, 2, ArcStrideOrder.Stand() with { Rests = true });
        Assert.True(rig.Still);
        Assert.Equal((default, default), (rig.Velocity, rig.Spin));
        Assert.InRange(Double3.Dot(rig.Ahead, new Double3(0, 1, 0)), 0.99, 1);

        Run(rig, 3, ArcStrideOrder.Stand() with { Weak = true });
        Assert.False(rig.Still);
        Assert.InRange(rig.Location.Z, 30, high - 40);
        for (int leg = 0; leg < rig.Legs.Count; leg++)
        {
            ArcLegPose pose = rig.Poses[leg];
            Assert.Equal(WalkerShape.UpperLength, (pose.Knee - pose.Hip).Length(), 1e-6);
            Assert.Equal(WalkerShape.LowerLength, (pose.Foot - pose.Knee).Length(), 1e-6);
            Assert.InRange(pose.Foot.Z, 10, 300);
        }
    }

    [Fact]
    public void A_dead_one_comes_to_rest_and_stays_there()
    {
        ArcTrainedRig rig = new(Profile, TrainedShape.Gaits(), new ArcWalkScratch(), null, null, 1);
        double high = rig.Location.Z;
        int ticks = 0;
        while (!rig.AtRest)
        {
            rig.Fall(Tick);
            Assert.True(++ticks < 30 * 25, "it comes to rest");
        }

        Assert.InRange(rig.Location.Z, 30, high - 40);
        Double3 lies = rig.Location;
        rig.Fall(Tick);
        Assert.Equal((lies, default, default), (rig.Location, rig.Velocity, rig.Spin));
    }

    [Fact]
    public void A_leg_that_breaks_off_no_longer_carries_it()
    {
        ArcTrainedRig rig = new(Profile, TrainedShape.Gaits(), new ArcWalkScratch(), null, null, 1);
        Run(rig, 1, ArcStrideOrder.Stand());
        int gone = rig.Legs[0].LowerPartId;
        rig.Break(part => part != gone);
        Run(rig, 2, ArcStrideOrder.Stand());

        Assert.Equal(0.75, rig.LegsLeft);
        Assert.False(rig.Stands(0));
        Assert.InRange(rig.Tilt, 5, 90);
    }

    [Fact]
    public void Thrown_into_the_air_it_lands_on_its_feet_where_it_was_thrown()
    {
        ArcTrainedRig rig = new(Profile, TrainedShape.Gaits(), new ArcWalkScratch(), null, null, 1);
        Run(rig, 1, ArcStrideOrder.Stand());
        const double Rise = 1;
        Double3 top = rig.Location + new Double3(0, 900, 600);
        Double3 velocity = ((top - rig.Location) * (1 / Rise)) + new Double3(0, 0, 0.5 * ArcJointedBody.Gravity * Rise);
        rig.Jump(new ArcJumpPlan(velocity, Rise, 3, top, top with { Z = 0 }));
        int ticks = 0;
        double highest = 0;
        while (rig.Airborne)
        {
            rig.Fly(Tick);
            highest = Math.Max(highest, rig.Location.Z);
            Assert.True(++ticks < 30 * 5, "it lands");
        }

        Assert.InRange(highest, top.Z - 100, top.Z + 100);
        Assert.InRange(rig.Location.Y, 850, 1250);
        Assert.InRange(Double3.Dot(rig.Ahead, new Double3(0, 1, 0)), 0.9, 1);
        Run(rig, 3, ArcStrideOrder.Stand());
        Assert.InRange(rig.Tilt, 0, 10);
    }

    [Fact]
    public void A_walk_for_another_body_is_not_used()
    {
        ArcTrainedWalk walk = TrainedShape.Walk(ArcTrainedGait.Walk);
        ArcTrainedStep[] steps = [.. new[] { ArcTrainedGait.Walk, ArcTrainedGait.Sprint, ArcTrainedGait.Stand }.Select(gait => Step(walk with { Gait = gait }))];

        Assert.NotNull(ArcTrainedGaits.Of(TrainedShape.Walker, steps));
        Assert.Null(ArcTrainedGaits.Of(TrainedShape.Walker, steps.Skip(1)));
        Assert.Null(ArcTrainedGaits.Of(TrainedShape.Walker, [Step(walk with { Features = walk.Features + 1 }), .. steps.Skip(1)]));

        // Game data of before it held what the parts weigh.
        Assert.Null(ArcTrainedGaits.Of(WalkerShape.Walker, steps));
        return;

        static ArcTrainedStep Step(ArcTrainedWalk walk) => new(walk, new ArcWalkNetwork(walk, new float[walk.WeightCount()]));
    }

    private static void Run(ArcTrainedRig rig, double seconds, ArcStrideOrder order)
    {
        for (int tick = 0; tick < seconds / Tick; tick++)
        {
            rig.Step(Tick, order);
        }
    }

    // The middle of all its mass, and how hard the whole turns about it.
    private static (Double3 Middle, Double3 Turning) Whole(ArcJointedBody body)
    {
        ArcMass[] masses = TrainedShape.Frame.Masses;
        Double3[] middles = [.. masses.Select((mass, part) => body.Places[part] + ArcHoverMath.Rotate(body.Turns[part], mass.Middle))];
        double all = masses.Sum(mass => mass.Mass);
        Double3 middle = masses.Select((mass, part) => middles[part] * (mass.Mass / all)).Aggregate((sum, part) => sum + part);
        Double3 turning = default;
        for (int part = 0; part < masses.Length; part++)
        {
            Double3 spin = ArcHoverMath.RotateInverse(body.Turns[part], SpinOf(body, part));
            turning += Double3.Cross(middles[part] - middle, body.SpeedAt(part, middles[part]) * masses[part].Mass) + ArcHoverMath.Rotate(body.Turns[part], masses[part].Inertia * spin);
        }

        return (middle, turning);
    }

    private static Double3 Speed(ArcJointedBody body)
    {
        ArcMass[] masses = TrainedShape.Frame.Masses;
        return masses.Select((mass, part) => body.SpeedAt(part, body.Places[part] + ArcHoverMath.Rotate(body.Turns[part], mass.Middle)) * (mass.Mass / masses.Sum(one => one.Mass)))
            .Aggregate((sum, part) => sum + part);
    }

    private static Double3 SpinOf(ArcJointedBody body, int part)
    {
        if (part == 0)
        {
            return body.Spin;
        }

        ArcLimb limb = body.Limbs[ArcWalkerFrame.LimbOf(part)];
        return body.Spin + limb.HipRate + (ArcWalkerFrame.IsLower(part) ? limb.KneeAxis * limb.KneeRate : default);
    }

    // The network written out plainly.
    private static float[] Expected(ArcTrainedWalk walk, float[] weights, float[] points, float[] features)
    {
        int at = 0;
        float[][] seen = [.. points.Chunk(ArcTrainedWalk.PointValues)];
        foreach (int outputs in walk.PointLayers)
        {
            int from = at;
            seen = [.. seen.Select(point => { at = from; return Layer(point, outputs, cut: true); })];
        }

        float[] values = [.. Enumerable.Range(0, seen[0].Length).Select(value => seen.Max(point => point[value])), .. features];
        for (int layer = 0; layer < walk.Layers.Length; layer++)
        {
            values = Layer(values, walk.Layers[layer], cut: layer < walk.Layers.Length - 1);
        }

        return [.. values.Select(value => MathF.Tanh(Math.Clamp(value, -5, 5)))];

        float[] Layer(float[] read, int outputs, bool cut)
        {
            float[] given = new float[outputs];
            for (int output = 0; output < outputs; output++)
            {
                given[output] = weights[at + (read.Length * outputs) + output] + read.Select((value, input) => value * weights[at + (output * read.Length) + input]).Sum();
                given[output] = cut ? Math.Max(given[output], 0) : given[output];
            }

            at += (read.Length + 1) * outputs;
            return given;
        }
    }

    private static void AssertNear(Double3 expected, Double3 actual, double within) =>
        Assert.True((expected - actual).Length() <= within, $"{actual} is not within {within} of {expected}");
}
