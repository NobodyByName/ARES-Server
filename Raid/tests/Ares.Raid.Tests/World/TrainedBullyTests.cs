using Ares.Common.Game.Content;
using Ares.Common.Game.Enemies;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Enemies.Movement.Trained;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World;

/// <summary>
/// A Bully that physics moves. Its network only ever wants it to stand as it is built, so this is what it does besides walking.
/// </summary>
public sealed class TrainedBullyTests : IDisposable
{
    private const string Lesson = """{"arc": "Bully", "pointLayers": [4], "layers": [8], "points": 32, "rays": 16, "stiffness": 60000, "damping": 5000, "mostForce": 5e7}""";

    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-bully-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [RealDataFact]
    public void A_raid_lets_it_walk_as_it_learned_to_once_there_is_a_walk_for_it()
    {
        _ = RealGameData.Require();
        Assert.Null(TestGameData.Arc(Arcs.Bully).Gaits);

        string content = Path.Combine(_directory, "content");
        ShippedContent.CopyTo(content);
        _ = OwnWalkFiles.Write(content, ArcWalkUse.Walk, lesson: Lesson, arc: Arcs.Bully);
        RaidGameData game = new(RealGameData.Data, RealGameData.Dam, AresContent.Load(content));
        Assert.Contains(Arcs.Bully, game.OwnWalks.Keys);
        Assert.NotNull(game.ArcBuilds[Arcs.Bully].Gaits);
    }

    [RealDataFact]
    public void It_stands_on_its_legs_and_looks_at_the_player_it_shells()
    {
        WalkerYard yard = Yard(WalkerYard.StaysThere);
        yard.Run(3);
        Assert.InRange(yard.Height, 315, 345);
        yard.Player(3000, 5000);
        yard.Fight();
        yard.Until(() => yard.States().Contains(BullyLauncher.States.Shot), 15);
        Assert.InRange(yard.Height, 315, 345);
        (double lean, double yaw) = Head(yard);
        Assert.InRange(lean, 0, 5);
        Assert.InRange(yaw, 54, 64);
        yard.Until(() => yard.Blasts.Count > 0, 10);
    }

    [RealDataFact]
    public void It_fires_its_shotgun_at_a_player_near_it()
    {
        WalkerYard yard = Yard(WalkerYard.StaysThere);
        yard.Run(1);
        yard.Player(1500);
        yard.Fight();
        yard.Until(() => yard.States().Contains(Arcs.Bully.Shotgun!.States.Active), 10);
        yard.Until(() => yard.Bullets.Count > 0, 3);
    }

    [RealDataFact]
    public void It_drops_while_it_is_stunned_or_staggers_and_gets_up_again()
    {
        WalkerYard yard = Yard(WalkerYard.StaysThere);
        yard.Run(2);
        Assert.True(yard.Arcs.Stun(yard.Arc, yard.Now + 4, 0));
        yard.Run(3.5);
        Assert.InRange(yard.Height, 30, 200);
        yard.Run(5);
        Assert.InRange(yard.Height, 315, 345);

        // Its leg gives way for good, and its head hangs to the side of however the body tilts.
        (double height, double onBody) = (yard.Height, 0);
        yard.Arcs.Break(yard.Arc, "Weakpoint_01_L_01");
        Assert.True(yard.Arcs.IsStaggered(yard.Arc));
        yard.Until(
            () =>
            {
                onBody = Math.Max(onBody, OnBody(yard));
                return !yard.Arcs.IsStaggered(yard.Arc);
            },
            8);
        Assert.InRange(onBody, 14, 28);
        Assert.True(yard.Height < height - 20, $"{yard.Height:0} of {height:0}");
        yard.Run(3);
        Assert.InRange(OnBody(yard), 0, 30);
    }

    [RealDataFact]
    public void A_charge_that_gets_it_nowhere_is_over_in_time()
    {
        WalkerYard yard = Yard(null);
        yard.Run(1);
        yard.Player(5000);
        yard.Fight();
        yard.Until(() => yard.States().Contains(Arcs.Bully.Ram!.States.Active), 5);
        yard.Until(() => yard.States().Contains(Arcs.Bully.Ram!.States.WindDown), 12);
        Assert.InRange(yard.Height, 300, 345);
    }

    [RealDataFact]
    public void Its_wreck_comes_to_rest_with_its_head_on()
    {
        WalkerYard yard = Yard(WalkerYard.StaysThere);
        yard.Run(1);
        Vector3D before = HeadPlace(yard);
        Assert.True(yard.Arcs.Kill(yard.Arc));
        yard.Run(15);
        Assert.InRange(yard.Height, 30, 200);
        Assert.InRange((Double3.From(HeadPlace(yard)) - Double3.From(yard.Pose.Location)).Length(), 25, 60);
        Assert.True(HeadPlace(yard).Z < before.Z - 50);
    }

    private WalkerYard Yard(Func<ArcBuild, ArcBuild>? change)
    {
        _ = RealGameData.Require();
        ArcOwnWalk walk = OwnWalkFiles.Write(_directory, ArcWalkUse.Walk, lesson: Lesson, arc: Arcs.Bully);
        ArcTrainedGaits gaits = ArcTrainedGaits.OfOwn(TestGameData.Arc(Arcs.Bully).Walker!, [walk], ((ArcWalkingProfile)TestGameData.Arc(Arcs.Bully).Profile.Movement!).Rough)!;
        return new WalkerYard(Arcs.Bully, shutIn: false, build => (change?.Invoke(build) ?? build) with { Gaits = gaits });
    }

    private static Vector3D HeadPlace(WalkerYard yard) => yard.Arcs.PartPlace(yard.Arc, HeadPart);

    private static int HeadPart => TestGameData.Arc(Arcs.Bully).Walker!.Bodies.Single(static body => body.Bone == "Head_01").PartId;

    // How far its head leans, and where it looks, in degrees.
    private static (double Lean, double Yaw) Head(WalkerYard yard)
    {
        Quaternion turn = HeadTurn(yard);
        return (ArcHoverMath.Angle(ArcHoverMath.Rotate(turn, ArcHoverMath.Up), ArcHoverMath.Up), ArcHoverMath.ToRotator(turn).Yaw);
    }

    // How far its head leans on its body, in degrees.
    private static double OnBody(WalkerYard yard)
    {
        Quaternion body = ArcHoverMath.FromRotator(new Rotator(double.RadiansToDegrees(yard.Pose.Pitch), double.RadiansToDegrees(yard.Pose.Yaw), double.RadiansToDegrees(yard.Pose.Roll)));
        return ArcHoverMath.Angle(ArcHoverMath.Rotate(HeadTurn(yard), ArcHoverMath.Up), ArcHoverMath.Rotate(body, ArcHoverMath.Up));
    }

    private static Quaternion HeadTurn(WalkerYard yard)
    {
        ArcPartPose head = ArcPartPoses.FromValue(yard.Arcs.State(yard.Arc)[BastionArc.PartPosesSlot].Value).Parts.Single(static part => part.PartId == HeadPart);
        (double x, double y, double z, double w) = PendulumRotations.Components(head.Rotation, ArcPartPoses.RotationField);
        return new Quaternion(x, y, z, w);
    }
}
