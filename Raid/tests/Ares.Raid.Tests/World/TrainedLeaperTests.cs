using Ares.Common.Testing;
using Ares.Raid.World.Enemies;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>A Leaper that walks as it learned to does all the other one does.</summary>
public sealed class TrainedLeaperTests : LeaperTests
{
    private protected override Func<ArcBuild, ArcBuild> Change => static build => build with { Gaits = TrainedLeaper.Gaits };

    // Where it stops it gets up as high as its legs reach.
    private protected override double Highest => 320;

    // Without strength it lies on its legs and may roll over on them.
    private protected override double Sinks => 80;

    private protected override double Lies => 150;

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
