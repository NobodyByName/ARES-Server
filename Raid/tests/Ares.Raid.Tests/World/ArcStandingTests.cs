using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Enemies.Movement.Trained;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>The ARCs on legs as physics stands them on a floor.</summary>
public sealed class ArcStandingTests
{
    [RealDataTheory]
    [InlineData("leaper", 1.5e7)]
    [InlineData("bastion", 1.5e7)]
    [InlineData("bombardier", 1.5e7)]
    [InlineData("bully", 5e7)]
    public void Its_legs_end_on_the_floor_and_not_in_it(string name, double mostForce)
    {
        _ = RealGameData.Require();
        ArcWalker walker = TestGameData.Arc(Arcs.All.Single(arc => arc.Name == name)).Walker!;
        ArcJointedBody body = new(ArcWalkerFrame.Of(walker)!, new ArcSurroundings(null, 0)) { Drives = new ArcJointDrives(60000, 5000, mostForce) };
        body.Reset(default, Quaternion.Identity);
        body.Reset(new Double3(0, 0, 10 - Lowest(0)), Quaternion.Identity);
        for (int tick = 0; tick < 150; tick++)
        {
            body.Tick(ArcWalking.StepSeconds);
        }

        Assert.All(Enumerable.Range(0, body.Limbs.Length), limb => Assert.InRange(Lowest(limb), -5, 5));
        return;

        // The lowest corner of everything that moves with its lower part, also of what that carries.
        double Lowest(int limb)
        {
            int lower = ArcWalkerFrame.LowerOf(limb);
            return walker.Shapes.Where(shape => shape.BodyPartId == body.Limbs[limb].Frame.Lower).SelectMany(static shape => shape.Points)
                .Min(corner => body.PlaceOf(lower, Double3.From(corner)).Z);
        }
    }
}
