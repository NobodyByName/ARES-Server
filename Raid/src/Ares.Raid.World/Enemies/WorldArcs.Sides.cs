using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies;

/// <summary>The raid's ARCs whose ball opens a side while it rests (<see cref="ArcAnimationSet.Sides"/>).</summary>
public sealed partial class WorldArcs
{
    // Such a ball opens the side it lies on in each pause of its roaming that leaves time for it, for a while
    // (ArcRoamProfile.OpenSeconds), and closes at once when anything stirs it.
    private static void OpenSides(ArcAnimator animator, IReadOnlyList<ArcSide> sides, ArcRolling ball, bool calm, double now)
    {
        if (!calm || ball.OpenSeconds <= 0)
        {
            animator.CloseSide();
        }
        else if (animator.SideOpenedAt is { } opened)
        {
            if (now - opened >= ball.OpenSeconds || !ball.PausesFor(now, double.NegativeInfinity))
            {
                animator.CloseSide();
            }
        }
        else if (ball.PausesFor(now, ball.OpenSeconds))
        {
            animator.OpenSide(now, sides.MaxBy(side => ArcHoverMath.Rotate(ball.Ball.Rotation, Double3.From(side.Up)).Z)!.Animation);
        }
    }
}
