using Ares.Common.Game.Content;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Enemies.Movement.Trained;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>ARCs that walk as they learned to with ARES's own training: which of their walks they use when.</summary>
public sealed class ArcOwnWalkTests : IDisposable
{
    private const double Tick = ArcWalking.StepSeconds;

    // What the network for even ground decides, the one for rough ground, and the one for a run.
    private const float Even = 0.1f;
    private const float Rough = -0.1f;
    private const float Run = 0.05f;

    private const string RunLesson = """{"pointLayers": [4], "layers": [8], "points": 32, "rays": 16, "mostSpeed": 900, "pace": 800}""";

    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-own-walks-" + Guid.NewGuid().ToString("N"));

    private static ArcWalkingProfile Profile => (ArcWalkingProfile)ShippedContent.Value.ArcProfiles[Arcs.Leaper].Movement!;

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void Only_what_sticks_out_of_a_plane_is_uneven()
    {
        const double Scale = 1000;
        Double3[] slope = [.. from x in Enumerable.Range(-4, 9) from y in Enumerable.Range(-4, 9) select new Double3(x * 50, y * 50, -150 + (x * 20) - (y * 10))];
        Assert.InRange(ArcUnevenness.Of(Seen(slope), Scale, 500), 0, 0.1);

        // Every other point 5 above it and every other one 5 below.
        Double3[] bumps = [.. slope.Select((place, index) => place with { Z = place.Z + (index % 2 == 0 ? 5 : -5) })];
        Assert.InRange(ArcUnevenness.Of(Seen(bumps), Scale, 500), 4.9, 5.1);

        // What is far off doesn't count, and neither does what it has not seen yet.
        Double3[] wall = [.. slope, new(600, 0, 300), new(0, -700, 300), default, default];
        Assert.InRange(ArcUnevenness.Of(Seen(wall), Scale, 500), 0, 0.1);
        Assert.Equal(0, ArcUnevenness.Of(Seen([new Double3(0, 0, -100), new Double3(50, 0, -20), new Double3(0, 50, -60)]), Scale, 500));
        return;

        static float[] Seen(Double3[] places) => [.. places.SelectMany(static place => new[] { (float)(place.X / Scale), (float)(place.Y / Scale), (float)(place.Z / Scale), 0, 0, 1 })];
    }

    [Fact]
    public void It_is_quick_to_take_its_walk_for_rough_ground_and_slow_to_come_back()
    {
        ArcTrainedRig rig = new(Profile, Gaits(Write(ArcWalkUse.Walk, Even), Write(ArcWalkUse.Rough, Rough))!, new ArcWalkScratch(), Blocks(), null, 1);
        rig.Place(new Double3(3000, 0, 0), 0);
        Step(rig, 1);
        Assert.False(rig.Walker.OnRoughGround);
        Assert.Equal(MathF.Tanh(Even), rig.Walker.Actions[0], 1e-5f);

        // It gets among the blocks.
        rig.Walker.Body.Reset(new Double3(0, 0, 250), Quaternion.Identity);
        int over = Until(rig, static rig => rig.Walker.OnRoughGround);
        Assert.InRange(over * Tick, 0.1, 1);
        Assert.Equal(MathF.Tanh(Rough), rig.Walker.Actions[0], 1e-5f);

        // And out again: both have a share until it is back.
        rig.Walker.Body.Reset(new Double3(3000, 0, 150), Quaternion.Identity);
        bool both = false;
        int back = Until(rig, one =>
        {
            both |= one.Walker.Actions[0] is > -0.05f and < 0.05f;
            return !one.Walker.OnRoughGround;
        });
        Assert.InRange(back * Tick, 1.6, 3);
        Assert.True(both);
        Assert.Equal(MathF.Tanh(Even), rig.Walker.Actions[0], 1e-5f);
    }

    [Fact]
    public void One_that_is_also_told_what_to_face_as_it_stands_stands_as_it_walks_on_rough_ground()
    {
        const string Turns = """{"pointLayers": [4], "layers": [8], "points": 32, "rays": 16, "faces": true}""";
        ArcTrainedRig rig = new(Profile, Gaits(Write(ArcWalkUse.Walk, Even), Write(ArcWalkUse.Rough, Rough), Write(ArcWalkUse.Stand, 0.2f, Turns))!, new ArcWalkScratch(), Blocks(), null, 1);
        rig.Place(new Double3(3000, 0, 0), 0);
        Step(rig, 1);
        Assert.Equal(MathF.Tanh(0.2f), rig.Walker.Actions[0], 1e-5f);

        rig.Walker.Body.Reset(new Double3(0, 0, 250), Quaternion.Identity);
        _ = Until(rig, static rig => rig.Walker.OnRoughGround);
        Step(rig, 0.1);
        Assert.Equal(MathF.Tanh(Rough), rig.Walker.Actions[0], 1e-5f);

        rig.Walker.Body.Reset(new Double3(3000, 0, 150), Quaternion.Identity);
        _ = Until(rig, static rig => !rig.Walker.OnRoughGround);
        Step(rig, 0.1);
        Assert.Equal(MathF.Tanh(0.2f), rig.Walker.Actions[0], 1e-5f);
    }

    [Fact]
    public void It_runs_as_fast_as_it_learned_to_but_not_on_rough_ground()
    {
        ArcTrainedGaits gaits = Gaits(Write(ArcWalkUse.Walk, Even), Write(ArcWalkUse.Rough, Rough), Write(ArcWalkUse.Run, Run, RunLesson))!;
        Assert.Equal((400, 800), (gaits.WalkSpeed, gaits.MostSpeed));
        ArcTrainedRig rig = new(Profile, gaits, new ArcWalkScratch(), Blocks(), null, 1);
        rig.Place(new Double3(3000, 0, 0), 0);
        ArcStrideOrder chase = new(new Double3(9000, 0, 0), 2000, 1e6, null);

        Step(rig, 0.2, chase);
        Assert.Equal(800, rig.Walker.Fastest);
        Assert.Equal(MathF.Tanh(Run), rig.Walker.Actions[0], 1e-5f);

        rig.Walker.Body.Reset(new Double3(0, 0, 250), Quaternion.Identity);
        _ = Until(rig, static rig => rig.Walker.OnRoughGround, chase);
        Step(rig, 0.1, chase);
        Assert.Equal(400, rig.Walker.Fastest);
        Assert.Equal(MathF.Tanh(Rough), rig.Walker.Actions[0], 1e-5f);

        // Without a run it gets no faster than it walks.
        Assert.Equal(400, Gaits(Write(ArcWalkUse.Walk))!.MostSpeed);
    }

    [Fact]
    public void Another_walk_stands_in_for_one_it_has_not()
    {
        ArcOwnWalk walk = Write(ArcWalkUse.Walk, Even);
        ArcOwnWalk rough = Write(ArcWalkUse.Rough, Rough);
        ArcOwnWalk stand = Write(ArcWalkUse.Stand, 0.2f);
        ArcOwnWalk lostLeg = Write(ArcWalkUse.LostLeg, 0.3f);

        ArcTrainedGaits alone = Gaits(walk)!;
        Assert.Null(alone.RoughGround);
        Assert.Equal(
            new Dictionary<ArcWalkUse, ArcWalkUse> { [ArcWalkUse.Walk] = ArcWalkUse.Walk, [ArcWalkUse.Rough] = ArcWalkUse.Walk, [ArcWalkUse.Stand] = ArcWalkUse.Walk }, alone.Own!);
        Assert.Same(alone.Choose(ArcTrainedGait.Walk, maimed: false), alone.Choose(ArcTrainedGait.Walk, maimed: true));
        Assert.Same(alone.Choose(ArcTrainedGait.Walk, maimed: false).Network, alone.Choose(ArcTrainedGait.Stand, maimed: false).Network);

        Assert.Equal(ArcWalkUse.Rough, Gaits(rough)!.Own![ArcWalkUse.Walk]);
        Assert.Null(Gaits(rough)!.RoughGround);

        ArcTrainedGaits all = Gaits(walk, rough, stand, lostLeg)!;
        Assert.Same(all.Choose(ArcTrainedGait.Walk, maimed: false).Rough, all.Choose(ArcTrainedGait.Stand, maimed: false).Rough);
        Assert.NotSame(all.Choose(ArcTrainedGait.Walk, maimed: false).Network, all.Choose(ArcTrainedGait.Stand, maimed: false).Network);
        Assert.Null(all.Choose(ArcTrainedGait.Walk, maimed: true).Rough);
        Assert.Same(all.Choose(ArcTrainedGait.Walk, maimed: true).Network, all.Choose(ArcTrainedGait.Stand, maimed: true).Network);

        // Nothing to walk slowly with.
        Assert.Null(Gaits(stand, lostLeg, Write(ArcWalkUse.Run, Run, RunLesson)));
        Assert.Null(Gaits());
    }

    [Fact]
    public void A_lost_leg_changes_the_walk_at_once()
    {
        ArcTrainedRig rig = new(Profile, Gaits(Write(ArcWalkUse.Walk, Even), Write(ArcWalkUse.LostLeg, 0.3f))!, new ArcWalkScratch(), null, null, 1);
        rig.Place(default, 0);
        Step(rig, 0.2);
        Assert.Equal(MathF.Tanh(Even), rig.Walker.Actions[0], 1e-5f);

        int gone = TrainedShape.Frame.Limbs[0].Lower!.Value;
        rig.Break(part => part != gone);
        Step(rig, 0.2);
        Assert.Equal(MathF.Tanh(0.3f), rig.Walker.Actions[0], 1e-5f);
    }

    [RealDataFact]
    public void A_raid_takes_them_where_it_has_nothing_else_or_is_told_to()
    {
        string content = Path.Combine(_directory, "content");
        ShippedContent.CopyTo(content);
        _ = OwnWalkFiles.Write(content, ArcWalkUse.Walk);
        AresContent with = AresContent.Load(content);

        // Without the weights of the game's own ones.
        RaidGameData alone = new(RealGameData.Data, RealGameData.Dam, with);
        Assert.Equal([Arcs.Leaper], alone.OwnWalks.Keys);
        Assert.DoesNotContain(Arcs.Leaper, alone.UntrainedWalkers);

        bool game = RealGameData.Data.ArcTrainedWalks.ByClass.Contains(Arcs.Leaper.Class.Class);
        Assert.Equal(!game, new RaidGameData(RealGameData.Data, RealGameData.Dam, with, weights: RealGameData.Weights).OwnWalks.ContainsKey(Arcs.Leaper));

        string leaper = Path.Combine(content, AresContent.ArcFile(Arcs.Leaper));
        File.WriteAllText(leaper, File.ReadAllText(leaper).Replace("\"trained\": true,", "\"trained\": true, \"ownWalks\": true,", StringComparison.Ordinal));
        Assert.Contains(Arcs.Leaper, new RaidGameData(RealGameData.Data, RealGameData.Dam, AresContent.Load(content), weights: RealGameData.Weights).OwnWalks.Keys);
    }

    private static ArcTrainedGaits? Gaits(params ArcOwnWalk[] walks) => ArcTrainedGaits.OfOwn(TrainedShape.Walker, walks, Profile.Rough);

    // Each in a folder of its own, so that a test can have two for the same use.
    private ArcOwnWalk Write(ArcWalkUse use, float decides = 0, string lesson = OwnWalkFiles.Lesson) => OwnWalkFiles.Write(Path.Combine(_directory, Guid.NewGuid().ToString("N")), use, decides, lesson);

    // Blocks of many heights around the origin, and level ground from 1000 on.
    private static CollisionWorld Blocks()
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        Add("Ground", new Double3(20000, 20000, 50), new Double3(0, 0, -50));
        for (int x = -8; x <= 8; x++)
        {
            for (int y = -8; y <= 8; y++)
            {
                Add($"Block{x + 8}x{y + 8}", new Double3(40, 40, 20 + (((x * 7) + (y * 5) + 91) % 4 * 15)), new Double3(x * 100, y * 100, 0));
            }
        }

        return new CollisionWorld(builder.Build());

        void Add(string name, Double3 half, Double3 middle)
        {
            int body = builder.AddBody(SyntheticMaps.Body($"/Game/Test/SM_{name}.SM_{name}", boxes: [SyntheticMaps.Box(half.ToVector3())]));
            builder.AddPlacement(body, cell, SyntheticMaps.At(middle.X, middle.Y, middle.Z, Quaternion.Identity), CollisionChannelMask.Of(GameCollisionChannels.Minion));
        }
    }

    private static void Step(ArcTrainedRig rig, double seconds, ArcStrideOrder? order = null)
    {
        for (int tick = 0; tick < seconds / Tick; tick++)
        {
            rig.Step(Tick, order ?? ArcStrideOrder.Stand());
        }
    }

    // How many steps it takes until something is so.
    private static int Until(ArcTrainedRig rig, Func<ArcTrainedRig, bool> isSo, ArcStrideOrder? order = null)
    {
        int ticks = 0;
        while (!isSo(rig))
        {
            rig.Step(Tick, order ?? ArcStrideOrder.Stand());
            Assert.True(++ticks < 10 / Tick, "it happens");
        }

        return ticks;
    }
}
