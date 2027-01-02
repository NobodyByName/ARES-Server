using System.Runtime.InteropServices;
using Ares.Common.Game.Content;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Enemies.Movement.Trained;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.WalkTraining.Learning;
using Ares.WalkTraining.Places;
using Ares.WalkTraining.Recording;

namespace Ares.WalkTraining.Tests;

/// <summary>ARCs that learn to walk, and the walks they learned.</summary>
public sealed class WalkLearningTests : IDisposable
{
    private const double StepSeconds = ArcWalking.StepSeconds;

    private static readonly ArcWalkLesson s_small = new() { PointLayers = [8], Layers = [16], Points = 8, Rays = 2 };

    private readonly string _folder = Directory.CreateTempSubdirectory("ares-walk-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [RealDataTheory]
    [InlineData("flat")]
    [InlineData("rubble")]
    public void Who_learns_moves_exactly_as_in_a_raid_when_it_decides_the_same(string name)
    {
        // The same network once in the body a raid moves, and once beside one that is told what was decided.
        WalkSubject leaper = Leaper();
        ArcTrainedGaits gaits = WalkLessons.Load(leaper, Twitching(leaper));
        ArcWalkNetwork network = gaits.Choose(ArcTrainedGait.Walk, maimed: false).Network;
        ArcWalkScratch scratch = new();
        WalkPlace place = WalkPlaces.Find(name);
        CollisionWorld? world = place.Ground();
        (ArcTrainedRig raid, WalkGuide raidGuide) = Put(gaits);
        (ArcTrainedRig learns, WalkGuide guide) = Put(s_small.Unlearned(leaper));
        int decisions = 0;
        learns.Walker.Learns = (points, features) =>
        {
            network.Decide(points, features, learns.Walker.Actions, scratch);
            decisions++;
        };

        for (int step = 0; step < 300; step++)
        {
            raid.Step(StepSeconds, raidGuide.Next(300).Order);
            learns.Step(StepSeconds, guide.Next(300).Order);
            Assert.Equal(raid.Walker.Body.Places, learns.Walker.Body.Places);
            Assert.Equal(raid.Walker.Body.Turns, learns.Walker.Body.Turns);
        }

        Assert.Equal(150, decisions);
        Assert.True((raid.Location - learns.Location).Length() < 1e-9);
        Assert.Contains([.. raid.Walker.Actions], static action => Math.Abs(action) > 0.1);
        return;

        (ArcTrainedRig Rig, WalkGuide Guide) Put(ArcTrainedGaits walks)
        {
            ArcTrainedRig rig = new(leaper.Profile, walks, new ArcWalkScratch(), world, null, 5);
            return (rig, new WalkGuide(leaper, rig, new ArcSurroundings(world, 0), place, 0, 0, 0));
        }
    }

    [RealDataFact]
    public void What_everybody_feels_and_did_is_in_the_shared_file_and_the_same_for_the_same_decisions()
    {
        WalkSubject leaper = Leaper();
        float[] once = Walk("one", threads: 1);

        Assert.Equal(once, Walk("two", threads: 4));
        Assert.All(once, static value => Assert.True(float.IsFinite(value)));
        return;

        float[] Walk(string name, int threads)
        {
            string path = Path.Combine(_folder, name);
            WalkFieldLayout layout;
            using (WalkField field = new(leaper, s_small, new WalkExercise { Seconds = 1, Push = 300, PushSeconds = 0.5 }, 6, threads, 3, path))
            {
                layout = field.Layout;
                for (int step = 0; step < 40; step++)
                {
                    field.Step();
                }
            }

            byte[] bytes = File.ReadAllBytes(path);
            Assert.Equal(layout.Bytes, bytes.Length);
            int[] states = [.. MemoryMarshal.Cast<byte, int>(bytes.AsSpan((int)layout.StatesAt))];

            // A try of a second has 15 decisions, and then a new one begins: after 40 they are in the third.
            Assert.All(Enumerable.Range(0, 6), who => Assert.Equal((int)WalkPupilState.Goes, states[who * WalkFieldLayout.States]));
            return [.. MemoryMarshal.Cast<byte, float>(bytes.AsSpan((int)layout.FeaturesAt, (int)(layout.StatesAt - layout.FeaturesAt)))];
        }
    }

    [RealDataFact]
    public void A_try_ends_with_its_time_and_the_next_one_begins()
    {
        WalkSubject leaper = Leaper();
        WalkPupil pupil = new(leaper, s_small.Unlearned(leaper), new WalkGroundPool(1, 1), new WalkExercise { Seconds = 0.5, Standing = 1 }, 1);
        WalkPupilReport report = default;
        WalkPupilState[] states = [.. Enumerable.Range(0, 18).Select(_ => pupil.Step(new float[16], ref report))];

        Assert.Equal(WalkPupilState.Began, states[0]);
        Assert.Equal(WalkPupilState.Done, states[7]);
        Assert.Equal(WalkPupilState.Began, states[8]);
        Assert.Equal(2, states.Count(static state => state == WalkPupilState.Done));
        Assert.DoesNotContain(WalkPupilState.Fell, states);
    }

    [RealDataFact]
    public void Who_gets_along_goes_up_from_the_level_it_had_and_keeps_to_its_kind_of_ground()
    {
        WalkSubject leaper = Leaper();
        WalkExercise exercise = WalkExercise.Parse("""{ "seconds": 0.5, "standing": 1, "grounds": { "open": 1, "slope up": 1, "rubble": 1 }, "levels": { "slope up": [1], "rubble": [1] } }""");
        WalkPupil pupil = new(leaper, s_small.Unlearned(leaper), new WalkGroundPool(1, 1), exercise, 1);
        WalkPupilReport report = default;
        _ = pupil.Step(new float[16], ref report);
        int ground = pupil.Ground;
        Assert.True(WalkGrounds.Kinds[ground] is "slope up" or "rubble");
        Assert.Equal(1, pupil.Level);

        // Who is told to stand and does got along.
        HashSet<int> kinds = [];
        for (int step = 0, level = 1; step < 80; step++)
        {
            level += pupil.Step(new float[16], ref report) == WalkPupilState.Done && pupil.Kind == ground ? 1 : 0;
            _ = kinds.Add(pupil.Kind);
            Assert.Equal((ground, level), (pupil.Ground, pupil.Level));
        }

        Assert.Equal([-1, ground], kinds.Order());
        Assert.True(pupil.Level > 2);
    }

    [RealDataTheory]
    [InlineData("""{ "easier": 1 }""")]
    [InlineData("""{ "climbs": 0 }""")]
    public void Tries_on_easier_ground_and_those_that_are_not_to_climb_leave_the_level_as_it_is(string json)
    {
        WalkSubject leaper = Leaper();
        WalkExercise exercise = WalkExercise.Parse("""{ "seconds": 0.5, "standing": 1, "grounds": { "slope up": 1 }, "levels": { "slope up": [2] } }""");
        WalkExercise more = WalkExercise.Parse(json);
        WalkPupil pupil = new(leaper, s_small.Unlearned(leaper), new WalkGroundPool(1, 1), exercise with { Easier = more.Easier, Climbs = more.Climbs }, 1);
        WalkPupilReport report = default;
        WalkPupilState[] states = [.. Enumerable.Range(0, 60).Select(_ => pupil.Step(new float[16], ref report))];

        Assert.Contains(WalkPupilState.Done, states);
        Assert.DoesNotContain(WalkPupilState.Fell, states);
        Assert.Equal(2, pupil.Level);
    }

    [Fact]
    public void Where_somebody_fell_is_tried_again_from_ten_metres_before_until_one_gets_over_it()
    {
        WalkGroundPool pool = new(1, 1);
        Random random = new(1);
        Assert.Null(pool.Again(random));

        WalkPlace stretch = new("stretch", [default, new Vector3D(1500, 0, 0), new Vector3D(1500, 3000, 0)], 20);
        pool.Fell(stretch, new Double3(1600, 800, 100), random);
        WalkPlace rest = Assert.IsType<WalkPlace>(pool.Again(random));
        Assert.Equal([new Vector3D(1300, 0, 0), new Vector3D(1500, 0, 0), new Vector3D(1500, 3000, 0)], rest.Way);
        pool.Passed(rest);
        Assert.Null(pool.Again(random));

        pool.Fell(stretch, new Double3(400, 0, 0), random);
        Assert.Equal(stretch.Way, pool.Again(random)?.Way);
    }

    [RealDataTheory]
    [InlineData(0.0, 0, true)]
    [InlineData(1.0, 0, false)]
    [InlineData(1.0, 1, true)]
    public void Who_stands_though_it_was_told_to_go_has_failed_after_a_while(double patience, double standing, bool goesOn)
    {
        WalkSubject leaper = Leaper();
        WalkPupil pupil = new(leaper, s_small.Unlearned(leaper), new WalkGroundPool(1, 1), new WalkExercise { Patience = patience, Standing = standing }, 1);
        WalkPupilReport report = default;
        WalkPupilState[] states = [.. Enumerable.Range(0, 45).Select(_ => pupil.Step(new float[16], ref report))];

        Assert.Equal(goesOn, !states.Contains(WalkPupilState.Fell));
        Assert.DoesNotContain(WalkPupilState.Fell, states[..12]);
    }

    [RealDataTheory]
    [InlineData("""{"pointLayers": [8], "layers": [16], "points": 8, "rays": 2}""", 4)]
    [InlineData("""{"arc": "Bastion", "pointLayers": [8], "layers": [16], "points": 8, "rays": 2, "stiffness": 60000, "damping": 5000, "mostForce": 1.5e7}""", 6)]
    [InlineData("""{"arc": "Bombardier", "pointLayers": [8], "layers": [16], "points": 8, "rays": 2, "stiffness": 60000, "damping": 5000, "mostForce": 1.5e7}""", 6)]
    [InlineData("""{"arc": "Bully", "pointLayers": [8], "layers": [16], "points": 8, "rays": 2, "stiffness": 60000, "damping": 5000, "mostForce": 5e7}""", 4)]
    public void Who_stands_carries_its_weight_on_its_feet(string json, int feet)
    {
        ArcWalkLesson lesson = ArcWalkLesson.Parse(json);
        WalkSubject subject = Subject(Arcs.Find(lesson.Arc)!);
        WalkPupil pupil = new(subject, lesson.Unlearned(subject), new WalkGroundPool(1, 1), new WalkExercise { Standing = 1 }, 1);
        WalkPupilReport report = default;
        for (int step = 0; step < 75; step++)
        {
            _ = pupil.Step(new float[4 * feet], ref report);
        }

        Assert.Equal(feet, subject.Frame.Limbs.Length);
        float carried = Enumerable.Range(0, feet).Sum(foot => report[WalkPupilNumber.FirstFoot + foot]);
        Assert.InRange(carried, 0.95f, 1.2f);
        Assert.All(Enumerable.Range(feet, WalkPupilReport.MostFeet - feet), foot => Assert.Equal(0, report[WalkPupilNumber.FirstFoot + foot]));
        Assert.All(Enumerable.Range(0, feet), foot => Assert.Equal(0, report[WalkPupilNumber.FirstStride + foot]));

        // Where field.py finds which feet touch the ground.
        float[] touches = [.. pupil.Felt.Slice(10 + (27 * feet), feet)];
        Assert.Equal(Enumerable.Range(0, feet).Count(foot => report[WalkPupilNumber.FirstFoot + foot] > 0), touches.Count(static touch => touch > 0));
        Assert.InRange(report[WalkPupilNumber.Pull], 0.01f, 2f);
        Assert.InRange(report[WalkPupilNumber.Work], 0f, 10f);
        Assert.Equal(0, report[WalkPupilNumber.Scrape]);
        Assert.Equal(0, report[WalkPupilNumber.Lift]);
        Assert.InRange(report[WalkPupilNumber.Swing], 0f, 2 * report[WalkPupilNumber.Pull]);
    }

    [RealDataFact]
    public void Who_lost_a_leg_is_told_so_and_carries_nothing_on_it()
    {
        ArcWalkLesson lesson = s_small with { Missing = -1 };
        WalkSubject leaper = Leaper();
        WalkGroundPool pool = new(1, 1);
        WalkExercise exercise = new() { Seconds = 4, Standing = 1, Maimed = 1, Lowest = 0 };
        int[] lost =
        [
            .. Enumerable.Range(1, 8).Select(seed =>
            {
                WalkPupil pupil = new(leaper, lesson.Unlearned(leaper), pool, exercise, seed);
                WalkPupilReport report = default;
                for (int step = 0; step < 55; step++)
                {
                    _ = pupil.Step(new float[16], ref report);
                    Assert.All(Enumerable.Range(0, WalkPupilReport.Count), number => Assert.True(float.IsFinite(report[(WalkPupilNumber)number])));
                }

                // Where each foot is: what belongs to a lost one is missing.
                int[] gone = [.. Enumerable.Range(0, 4).Where(foot => !pupil.Felt.Slice(9 + (3 * foot), 3).ContainsAnyExcept(-1f))];
                Assert.All(gone, foot => Assert.Equal(0, report[WalkPupilNumber.FirstFoot + foot]));
                return gone.Length;
            }),
        ];

        Assert.All(lost, static count => Assert.InRange(count, 0, 1));
        Assert.Contains(1, lost);
    }

    [RealDataTheory]
    [InlineData(0, 0.8f, 1f)]
    [InlineData(1, -1f, 0.8f)]
    public void Who_is_told_to_walk_sideways_faces_something_else_than_its_way(double sideways, float least, float most)
    {
        ArcWalkLesson lesson = s_small with { Faces = true };
        WalkSubject leaper = Leaper();
        WalkGroundPool pool = new(1, 1);
        float[] facing =
        [
            .. Enumerable.Range(1, 12).Select(seed =>
            {
                WalkPupil pupil = new(leaper, lesson.Unlearned(leaper), pool, new WalkExercise { Standing = 0, Sideways = sideways }, seed);
                WalkPupilReport report = default;
                _ = pupil.Step(new float[16], ref report);
                _ = pupil.Step(new float[16], ref report);
                return report[WalkPupilNumber.Facing];
            }),
        ];

        Assert.InRange(facing.Average(), least, most);
    }

    [Fact]
    public void Only_what_a_foot_is_higher_than_a_metre_over_those_that_carry_counts_as_lifted()
    {
        Assert.Equal(0, WalkPupil.Lifted([0, 99, 40, -300], 0));
        Assert.Equal(0.25 + 1, WalkPupil.Lifted([0, 150, 200, 20], 0), 9);
        Assert.Equal(0, WalkPupil.Lifted([0, 150, 130, 20], 130));
    }

    [Fact]
    public void A_foot_that_is_only_dropped_is_not_stabbed_into_the_ground()
    {
        Assert.Equal(0, WalkPupil.Stomped(-200));
        Assert.Equal(0, WalkPupil.Stomped(300));
        Assert.Equal(4, WalkPupil.Stomped(500), 9);
    }

    [RealDataFact]
    public void Weights_that_do_not_fit_or_are_no_numbers_are_refused()
    {
        WalkSubject leaper = Leaper();
        string file = Twitching(leaper);
        string weights = Path.ChangeExtension(file, ".weights");
        byte[] good = File.ReadAllBytes(weights);

        File.WriteAllBytes(weights, good[4..]);
        Assert.Throws<ArgumentException>(() => WalkLessons.Load(leaper, file));
        File.WriteAllBytes(weights, [.. good[4..], .. BitConverter.GetBytes(float.NaN)]);
        Assert.Throws<ArgumentException>(() => WalkLessons.Load(leaper, file));
        Assert.Throws<ArgumentException>(static () => ArcWalkLesson.Parse("""{"points": 100000000}"""));
        Assert.Throws<ArgumentException>(static () => ArcWalkLesson.Parse("""{"stiffness": -1}"""));
    }

    // A walk nobody learned: its weights are random, so that it twitches.
    private string Twitching(WalkSubject leaper)
    {
        string file = Path.Combine(_folder, "walk.json");
        File.WriteAllText(file, """{"pointLayers": [8], "layers": [16], "points": 8, "rays": 2}""");
        Random random = new(3);
        float[] weights = [.. Enumerable.Range(0, s_small.Walk(leaper).WeightCount()).Select(_ => (float)(random.NextDouble() - 0.5) * 0.4f)];
        File.WriteAllBytes(Path.ChangeExtension(file, ".weights"), [.. MemoryMarshal.AsBytes(weights.AsSpan())]);
        return file;
    }

    private static WalkSubject Leaper() => Subject(Arcs.Leaper);

    private static WalkSubject Subject(ArcClass arc)
    {
        _ = RealGameData.Require();
        return WalkSubject.Of(arc, RealGameData.Data, ShippedContent.Value);
    }
}
