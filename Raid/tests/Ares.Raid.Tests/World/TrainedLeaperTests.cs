using Ares.Common.Game.Enemies;
using Ares.Common.Testing;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Enemies.Movement.Trained;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>A Leaper that walks as it learned to does all the other one does.</summary>
public sealed class TrainedLeaperTests : LeaperTests
{
    private protected override Func<ArcBuild, ArcBuild> Change => static build => build with { Gaits = TrainedLeaper.Gaits };

    // Where it stops it gets up as high as its legs reach.
    private protected override double Highest => 340;

    // Without strength it lies on its legs and may roll over on them.
    private protected override double Sinks => 80;

    private protected override double Lies => 150;

    [RealDataFact]
    public void It_walks_two_feet_at_a_time_with_long_heavy_steps()
    {
        const double Low = 8;
        const double High = 20;
        const double StandingSpeed = 100;
        const int Ticks = 30 * 40;
        ArcTrainedRig rig = new((ArcWalkingProfile)ShippedContent.Value.ArcProfiles[Arcs.Leaper].Movement!, TrainedLeaper.Gaits, new ArcWalkScratch(), null, null, 1);
        Walk(30 * 5);

        Double3[] feet = [.. rig.Poses.Select(static pose => pose.Foot)];
        bool[] swings = new bool[feet.Length];
        int[] steps = new int[feet.Length];
        (double start, double up, int pairs) = (rig.Location.X, 0, 0);
        for (int tick = 0; tick < Ticks; tick++)
        {
            Walk(1);
            up += rig.Velocity.Z * rig.Velocity.Z;
            int standing = 0;
            for (int leg = 0; leg < feet.Length; leg++)
            {
                Double3 foot = rig.Poses[leg].Foot;
                steps[leg] += !swings[leg] && foot.Z > High ? 1 : 0;
                swings[leg] = foot.Z > (swings[leg] ? Low : High);
                standing += ((foot - feet[leg]) with { Z = 0 }).Length() < StandingSpeed * ArcWalking.StepSeconds ? 1 : 0;
                feet[leg] = foot;
            }

            pairs += standing == 2 ? 1 : 0;
        }

        // It drags some of its feet, so the leg that lifts its foot every time tells how long a step takes.
        const double Seconds = Ticks * ArcWalking.StepSeconds;
        Assert.InRange((rig.Location.X - start) / Seconds, 260, 330);
        Assert.InRange(Seconds / steps.Max(), 1.2, 1.5);
        Assert.InRange(pairs / (double)Ticks, 0.7, 1);
        Assert.InRange(Math.Sqrt(up / Ticks), 65, 95);
        return;

        void Walk(int ticks)
        {
            for (int tick = 0; tick < ticks; tick++)
            {
                rig.Step(ArcWalking.StepSeconds, new ArcStrideOrder(new Double3(rig.Location.X + rig.LookAhead(300), 0, 0), 300, 1e6, null));
            }
        }
    }

    [RealDataFact]
    public void Wherever_it_stops_it_soon_stands_still()
    {
        ArcTrainedRig rig = new((ArcWalkingProfile)ShippedContent.Value.ArcProfiles[Arcs.Leaper].Movement!, TrainedLeaper.Gaits, new ArcWalkScratch(), null, null, 1);
        for (int walk = 0; walk < 4; walk++)
        {
            for (int tick = 0; tick < 200 + (walk * 7); tick++)
            {
                rig.Step(ArcWalking.StepSeconds, new ArcStrideOrder(new Double3(rig.Location.X + rig.LookAhead(300), 0, 0), 300, 1e6, null));
            }

            Assert.False(rig.Still);
            for (int tick = 0; tick < 30 * 6; tick++)
            {
                rig.Step(ArcWalking.StepSeconds, ArcStrideOrder.Stand() with { Rests = true });
            }

            Assert.True(rig.Still);
            Assert.Equal((default, default), (rig.Velocity, rig.Spin));
        }
    }

    [RealDataFact]
    public void Its_wreck_comes_to_rest_and_its_legs_lie_on_the_floor()
    {
        WalkerYard yard = Yard();
        yard.Player(5000);
        yard.Run(3);
        Assert.True(yard.Arcs.Kill(yard.Arc));
        yard.Until(() => yard.Arcs.WreckAtRest(yard.Arc), 20);
        Vector3D lies = yard.Pose.Location;
        yard.Run(2);
        Assert.Equal(lies, yard.Pose.Location);
        Assert.InRange(yard.Height, 20, 150);
        Assert.All(ArcPartPoses.FromValue(yard.Arcs.State(yard.Arc)[LeaperArc.PartPosesSlot].Value).Parts, static part => Assert.InRange(part.Location.Z - WalkerYard.FloorHeight, -5, 300));
    }

    [RealDataFact]
    public void Far_from_players_it_sleeps_without_moving_and_wakes_when_one_comes()
    {
        WalkerYard yard = Yard();
        yard.Arcs.Dormancy = true;
        yard.Player(30000);
        yard.Run(2);
        Assert.False(yard.Arcs.Sleeps(yard.Arc));

        yard.Players.Clear();
        yard.Until(() => yard.Arcs.Sleeps(yard.Arc), 60);
        Vector3D sleeps = yard.Pose.Location;
        Assert.Equal(default, yard.Pose.Velocity);
        yard.Run(5);
        Assert.Equal(sleeps, yard.Pose.Location);

        yard.Player(5000);
        yard.Fight();
        yard.Run(0.5);
        Assert.False(yard.Arcs.Sleeps(yard.Arc));
        yard.Until(() => yard.Distance(5000) < 3500, 20);
    }

    [RealDataTheory]
    [InlineData(1)]
    [InlineData(2)]
    public void It_still_comes_after_a_player_when_it_lost_legs(int lost)
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        string[] bones = ["LowerLeg_L_01", "LowerLeg_R_02"];
        foreach (string bone in bones.Take(lost))
        {
            Assert.NotNull(yard.Arcs.Break(yard.Arc, bone));
        }

        yard.Player(8000);
        yard.Fight();
        yard.Until(() => yard.Distance(8000) < 6000, 60);
        Assert.False(yard.Arcs.IsWreck(yard.Arc));
    }
}
