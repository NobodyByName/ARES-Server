using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement.Trained;

/// <summary>A stretch of a body of an ARC that can touch something: a capsule around some of the corners of its shapes.</summary>
/// <param name="Body">The body.</param>
/// <param name="From">One end of the capsule's middle line, in the body's space.</param>
/// <param name="To">The other end.</param>
/// <param name="Radius">The capsule's radius.</param>
/// <param name="Corners">The corners, in the body's space.</param>
internal sealed record ArcFeeler(int Body, Double3 From, Double3 To, double Radius, Double3[] Corners);

/// <summary>
/// A leg as physics sees it: an upper part that turns every way at the body, and a lower part that only folds. Every joint
/// has a frame at both of its ends; where the frames meet, the joint is straight.
/// </summary>
internal sealed record ArcLimbFrame
{
    /// <summary>The part id of the upper part.</summary>
    public required int Upper { get; init; }

    /// <summary>The part id of the lower part.</summary>
    public required int Lower { get; init; }

    /// <summary>Whether the leg is on the left of the body.</summary>
    public required bool Left { get; init; }

    /// <summary>Where the upper part hangs, in the body's space.</summary>
    public required Double3 Hip { get; init; }

    /// <summary>How the hip's frame is turned in the body's space.</summary>
    public required Quaternion HipAtBody { get; init; }

    /// <summary>How the hip's frame is turned in the upper part's space.</summary>
    public required Quaternion HipAtUpper { get; init; }

    /// <summary>Where the lower part hangs, in the upper part's space.</summary>
    public required Double3 Knee { get; init; }

    /// <summary>How the knee's frame is turned in the upper part's space.</summary>
    public required Quaternion KneeAtUpper { get; init; }

    /// <summary>How the knee's frame is turned in the lower part's space.</summary>
    public required Quaternion KneeAtLower { get; init; }

    /// <summary>Farthest swing of the hip about the third axis of its frame, in radians.</summary>
    public required double Swing1 { get; init; }

    /// <summary>Farthest swing of the hip about the second axis, in radians.</summary>
    public required double Swing2 { get; init; }

    /// <summary>Farthest twist of the hip about the first axis, in radians.</summary>
    public required double Twist { get; init; }

    /// <summary>How far the knee folds, in radians.</summary>
    public required double Fold { get; init; }

    /// <summary>How the hip is turned at rest.</summary>
    public required Quaternion HipAtRest { get; init; }

    /// <summary>How far the knee is folded at rest, in radians.</summary>
    public required double KneeAtRest { get; init; }

    /// <summary>Where the foot is, in the lower part's space.</summary>
    public required Double3 Foot { get; init; }
}

/// <summary>
/// The body and legs of an ARC that learned to walk, as physics moves them. Bodies have an index here: the one the legs hang
/// from is 0, and leg <c>n</c> has <c>1 + 2n</c> (<see cref="UpperOf"/>) and <c>2 + 2n</c> (<see cref="LowerOf"/>).
/// </summary>
internal sealed class ArcWalkerFrame
{
    private const double Radians = Math.PI / 180;

    // Long lower parts are cut into stretches of about this length, so that each capsule fits what is in it.
    private const double StretchLength = 130;

    private ArcWalkerFrame(ArcWalker walker, ArcWalkerBody body, IReadOnlyList<ArcLimbFrame> limbs, ArcMass[] masses, ArcFeeler[] feelers)
    {
        Limbs = [.. limbs];
        Masses = masses;
        Feelers = feelers;
        Parts = [body.PartId, .. limbs.SelectMany(limb => new[] { limb.Upper, limb.Lower })];
        Walker = walker;
    }

    /// <summary>The game data it was built from.</summary>
    public ArcWalker Walker { get; }

    /// <summary>The legs, in the order of the game data.</summary>
    public ArcLimbFrame[] Limbs { get; }

    /// <summary>The part id of each body.</summary>
    public int[] Parts { get; }

    /// <summary>What each body weighs.</summary>
    public ArcMass[] Masses { get; }

    /// <summary>What can touch something.</summary>
    public ArcFeeler[] Feelers { get; }

    /// <summary>How many bodies there are.</summary>
    public int Bodies => Parts.Length;

    /// <summary>The body of a leg's upper part.</summary>
    public static int UpperOf(int limb) => 1 + (2 * limb);

    /// <summary>The body of a leg's lower part.</summary>
    public static int LowerOf(int limb) => 2 + (2 * limb);

    /// <summary>The leg a body belongs to; -1 for the body the legs hang from.</summary>
    public static int LimbOf(int body) => body == 0 ? -1 : (body - 1) / 2;

    /// <summary>Whether a body is the lower part of a leg.</summary>
    public static bool IsLower(int body) => body > 0 && body % 2 == 0;

    /// <summary>The frame of a walking ARC.</summary>
    /// <param name="walker">Its bodies and joints.</param>
    /// <returns>The frame, or null when it has other parts than a body and legs of two parts, or the game data lacks what they weigh.</returns>
    public static ArcWalkerFrame? Of(ArcWalker walker)
    {
        ArgumentNullException.ThrowIfNull(walker);
        if (walker.Bodies.Any(part => part.Mass is null) || walker.Bodies[0] is not { Joint: null } body || walker.Bodies.Count % 2 == 0)
        {
            return null;
        }

        List<ArcLimbFrame> limbs = [];
        List<ArcWalkerBody> parts = [body];
        foreach (ArcWalkerBody upper in walker.Bodies.Where(part => part.Joint?.ParentPartId == body.PartId))
        {
            if (walker.Bodies.Where(part => part.Joint?.ParentPartId == upper.PartId).ToArray() is not [{ Joint: { Swing1: 0, Swing2: 0 } knee, Foot: { } foot } lower])
            {
                return null;
            }

            ArcWalkerJoint hip = upper.Joint!;
            if (hip is not { Swing1: > 0, Swing2: > 0 })
            {
                return null;
            }

            (Quaternion hipAtBody, Quaternion hipAtUpper) = (Turn(hip.Parent), Turn(hip.Child));
            (Quaternion kneeAtUpper, Quaternion kneeAtLower) = (Turn(knee.Parent), Turn(knee.Child));
            Quaternion folded = Rest(kneeAtUpper, lower.Rotation, kneeAtLower);
            parts.AddRange([upper, lower]);
            limbs.Add(new ArcLimbFrame
            {
                Upper = upper.PartId,
                Lower = lower.PartId,
                Left = hip.Parent.Location.Y < 0,
                Hip = Double3.From(hip.Parent.Location),
                HipAtBody = hipAtBody,
                HipAtUpper = hipAtUpper,
                Knee = Double3.From(knee.Parent.Location),
                KneeAtUpper = kneeAtUpper,
                KneeAtLower = kneeAtLower,
                Swing1 = hip.Swing1 * Radians,
                Swing2 = hip.Swing2 * Radians,
                Twist = hip.Twist * Radians,
                Fold = knee.Twist * Radians,
                HipAtRest = Rest(hipAtBody, upper.Rotation, hipAtUpper),
                KneeAtRest = Math.IEEERemainder(2 * Math.Atan2(folded.X, folded.W), 2 * Math.PI),
                Foot = Double3.From(foot),
            });
        }

        Double3[][][] shapes = [.. parts.Select(part => walker.Shapes.Where(shape => shape.PartId == part.PartId).Select(shape => shape.Points.Select(Double3.From).ToArray()).ToArray())];
        ArcMass[] masses = [.. parts.Select((part, index) => ArcMass.Of(part.Mass!.Value, shapes[index])).OfType<ArcMass>()];
        return parts.Count != walker.Bodies.Count || masses.Length != parts.Count
            ? null
            : new ArcWalkerFrame(walker, body, limbs, masses,
                [.. shapes.SelectMany((part, index) => Feel(index, [.. part.SelectMany(corners => corners)]))]);

        static Quaternion Rest(Quaternion parent, Quaternion turn, Quaternion child) =>
            ArcHoverMath.Multiply(ArcHoverMath.Multiply(ArcHoverMath.Inverse(parent), ArcHoverMath.Normalize(turn)), child);
    }

    /// <summary>How the frame of a joint's end is turned in its body's space.</summary>
    private static Quaternion Turn(ArcJointFrame frame)
    {
        Double3 first = Double3.From(frame.Primary);
        return ArcHoverMath.FromZx(Double3.Cross(first, Double3.From(frame.Secondary)), first);
    }

    // The capsules around a body's corners, along its first axis.
    private static IEnumerable<ArcFeeler> Feel(int body, Double3[] corners)
    {
        double least = corners.Min(corner => corner.X);
        double most = corners.Max(corner => corner.X);
        int count = IsLower(body) ? Math.Max(1, (int)Math.Round((most - least) / StretchLength)) : 1;
        double length = (most - least) / count;
        for (int stretch = 0; stretch < count; stretch++)
        {
            double from = least + (stretch * length);
            double to = from + length;
            bool isLast = stretch == count - 1;
            Double3[] within = [.. corners.Where(corner => corner.X >= from && (isLast || corner.X < to))];
            if (within.Length == 0)
            {
                continue;
            }

            double y = (within.Min(corner => corner.Y) + within.Max(corner => corner.Y)) / 2;
            double z = (within.Min(corner => corner.Z) + within.Max(corner => corner.Z)) / 2;
            double radius = within.Max(corner => Math.Sqrt(((corner.Y - y) * (corner.Y - y)) + ((corner.Z - z) * (corner.Z - z))));
            double half = Math.Max((length / 2) - radius, 0);
            yield return new ArcFeeler(body, new Double3(((from + to) / 2) - half, y, z), new Double3(((from + to) / 2) + half, y, z), radius, within);
        }
    }
}
