using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement.Trained;

/// <summary>
/// What holds the head of an ARC that physics moves: a spring keeps its pivot level on the body, and another one turns the head
/// on that. Where the pivot is a part of the body, the head's own spring does both, as far as its joint goes. They only pull, so the
/// head sways with the steps of the ARC, and its weight sways the ARC.
/// </summary>
/// <param name="body">The ARC's body.</param>
/// <param name="neck">The head on its pivot.</param>
internal sealed class ArcNeck(ArcJointedBody body, ArcLimb neck)
{
    // The head is held level up to some tilt of the body, and tilts along more and more beyond: the height of the body's up axis
    // from which on it only follows the body.
    private const double LeastUpright = 0.8;

    // The pivot is the body itself where it is fixed to that.
    private readonly int _pivot = neck.Frame.Lower is null ? 0 : ArcWalkerFrame.UpperOf(body.Limbs.Length);
    private readonly int _head = neck.Frame.Lower is null ? ArcWalkerFrame.UpperOf(body.Limbs.Length) : ArcWalkerFrame.LowerOf(body.Limbs.Length);

    /// <summary>Whether the pivot is a part of the body, so that only the head itself can be held level.</summary>
    public bool IsStiff => _pivot == 0;

    /// <summary>How much of the way from the body's tilt to level the head is held, from 0 to 1.</summary>
    public double Upright => Math.Clamp((ArcHoverMath.Rotate(body.Turn, ArcHoverMath.Up).Z - LeastUpright) / (1 - LeastUpright), 0, 1);

    /// <summary>How the pivot is turned, or the body where the pivot is a part of that.</summary>
    public Quaternion Pivot => body.Turns[_pivot];

    /// <summary>How the body is turned.</summary>
    public Quaternion Body => body.Turn;

    /// <summary>Where the head is and how it is turned.</summary>
    public (Double3 Place, Quaternion Turn) Head => (body.Places[_head], body.Turns[_head]);

    /// <summary>Where the head is and how it is turned in the body's own space.</summary>
    public (Double3 Place, Quaternion Turn) OnBody => (ArcHoverMath.RotateInverse(body.Turn, Head.Place - body.Place), Between(body.Turn, Head.Turn));

    /// <summary>How the pivot is to be turned so that it is as level as it is held on the body as that is turned now, facing where it does.</summary>
    /// <param name="rest">How it is turned against the body at rest.</param>
    /// <returns>The turn; one that is fixed to the body only goes with it.</returns>
    public Quaternion Level(Quaternion rest)
    {
        Quaternion carried = ArcHoverMath.Multiply(body.Turn, rest);
        if (IsStiff)
        {
            return carried;
        }

        Double3 ahead = ArcHoverMath.SafeNormal2D(ArcHoverMath.Rotate(ArcHoverMath.Multiply(Pivot, ArcHoverMath.Inverse(rest)), new Double3(1, 0, 0)));
        return ahead == default ? carried : ArcHoverMath.Slerp(carried, ArcHoverMath.Multiply(ArcHoverMath.FromZx(ArcHoverMath.Up, ahead), rest), Upright);
    }

    /// <summary>Changes where the springs pull to.</summary>
    /// <param name="pivot">How the pivot is to be turned; it can't be where it is a part of the body.</param>
    /// <param name="head">How the head is to be turned; only its turn on the pivot counts where that turns by itself.</param>
    public void Turn(Quaternion pivot, Quaternion head)
    {
        ArcLimbFrame frame = neck.Frame;
        if (IsStiff)
        {
            neck.HipTarget = AtBody(head);
            return;
        }

        neck.HipTarget = AtBody(pivot);
        Quaternion turned = Between(ArcHoverMath.Multiply(Pivot, frame.KneeAtUpper), ArcHoverMath.Multiply(head, frame.KneeAtLower));
        neck.KneeTarget = 2 * Math.Atan2(turned.X, turned.W);
    }

    /// <summary>Lets the springs hold both as they are against the body now.</summary>
    public void Hold() => Turn(Pivot, Head.Turn);

    // How the joint at the body has to be turned for what hangs there, the pivot or the head, to be turned so.
    private Quaternion AtBody(Quaternion turn) => Between(ArcHoverMath.Multiply(body.Turn, neck.Frame.HipAtBody), ArcHoverMath.Multiply(turn, neck.Frame.HipAtUpper));

    private static Quaternion Between(Quaternion first, Quaternion second) => ArcHoverMath.Multiply(ArcHoverMath.Inverse(first), second);
}
