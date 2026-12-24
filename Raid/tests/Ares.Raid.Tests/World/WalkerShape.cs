using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>A made-up four-legged ARC with the Leaper's parts, for tests without the game's data: straight parts, and knees that bend up and down.</summary>
internal static class WalkerShape
{
    public const double UpperLength = 160;
    public const double LowerLength = 370;

    // How far the upper part rises and the lower one falls at rest, in degrees.
    private const double Rise = 50;
    private const double Fall = -55;

    public static ArcWalker Walker { get; } = new(LeaperArc.Class.Class.Class,
    [
        new ArcWalkerBody(LeaperArc.FramePartId, "Body", null, Quaternion.Identity, null),
        .. Leg(20, "L_01", 55, -50, -60), .. Leg(31, "L_02", -60, -40, -150), .. Leg(42, "R_01", 55, 50, 60), .. Leg(53, "R_02", -60, 40, 150),
    ]);

    private static ArcWalkerBody[] Leg(int part, string side, double x, double y, double yaw)
    {
        Vector3D ahead = new(1, 0, 0);
        Vector3D across = new(0, 1, 0);
        ArcJointFrame hip = new(new Vector3D(x, y, 30), ahead, across);
        ArcJointFrame start = new(default, ahead, across);

        // The knee bends about the parts' Y; the frame on the upper part stands as the lower one is bent at rest.
        Quaternion bend = ArcHoverMath.FromRotator(new Rotator(Fall - Rise, 0, 0));
        ArcJointFrame above = new(new Vector3D(UpperLength, 0, 0), across, ArcHoverMath.Rotate(bend, new Double3(1, 0, 0)).ToVector3D());
        ArcJointFrame below = new(default, across, ahead);
        return
        [
            new ArcWalkerBody(part, "UpperLeg_" + side, new ArcWalkerJoint(LeaperArc.FramePartId, start, hip, 30, 50, 16), ArcHoverMath.FromRotator(new Rotator(Rise, yaw, 0)), null),
            new ArcWalkerBody(part + 3, "LowerLeg_" + side, new ArcWalkerJoint(part, below, above, 0, 0, 60), bend, new Vector3D(LowerLength, 0, 0)),
        ];
    }
}
