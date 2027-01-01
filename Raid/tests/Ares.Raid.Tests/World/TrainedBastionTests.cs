using Ares.Common.Testing;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World;

/// <summary>A Bastion that walks as it learned to does all the other one does.</summary>
public sealed class TrainedBastionTests : BastionTests
{
    private protected override Func<ArcBuild, ArcBuild> Change => static build => build with { Gaits = TrainedWalks.Of(Arcs.Bastion) };

    [RealDataFact]
    public void Its_legs_give_way_while_it_staggers_and_its_head_hangs_to_the_side()
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        yard.Player(3000);
        yard.Fight();
        yard.Run(2);
        Assert.InRange(yard.Height, 110, 160);
        Assert.InRange(Lean(yard), 0, 10);
        yard.Arcs.Break(yard.Arc, "Weakpoint_02");
        yard.Run(3);
        Assert.InRange(yard.Height, 40, 100);
        Assert.InRange(Lean(yard), 12, 40);
        yard.Until(() => !yard.Arcs.IsStaggered(yard.Arc), 8);
        yard.Run(4);
        Assert.InRange(yard.Height, 105, 160);
        Assert.InRange(Lean(yard), 0, 10);
    }

    // How far what the head carries leans away from upright, in degrees.
    private static double Lean(WalkerYard yard)
    {
        ArcPartPose head = ArcPartPoses.FromValue(yard.Arcs.State(yard.Arc)[BastionArc.PartPosesSlot].Value).Parts[^1];
        (double x, double y, double z, double w) = PendulumRotations.Components(head.Rotation, ArcPartPoses.RotationField);
        return ArcHoverMath.Angle(ArcHoverMath.Rotate(new Quaternion(x, y, z, w), ArcHoverMath.Up), ArcHoverMath.Up);
    }
}
