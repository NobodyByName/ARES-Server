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
/// has a frame at both of its ends; where the frames meet, the joint is straight. A head that turns on its own is one too:
/// its pivot tilts every way on the body, and it turns on that (<see cref="Springs"/>). Where the pivot is fixed to the body, the
/// head is an upper part that nothing hangs on.
/// </summary>
internal sealed record ArcLimbFrame
{
    /// <summary>The part id of the upper part.</summary>
    public required int Upper { get; init; }

    /// <summary>The part id of the lower part; null for a head whose pivot is fixed to the body, which has no knee either.</summary>
    public int? Lower { get; init; }

    /// <summary>Whether a network that was trained with mirrored legs means its swing 1 and its twist the other way round.</summary>
    public required bool Mirrored { get; init; }

    /// <summary>Where the upper part hangs, in the body's space.</summary>
    public required Double3 Hip { get; init; }

    /// <summary>How the hip's frame is turned in the body's space.</summary>
    public required Quaternion HipAtBody { get; init; }

    /// <summary>How the hip's frame is turned in the upper part's space.</summary>
    public required Quaternion HipAtUpper { get; init; }

    /// <summary>Where the lower part hangs, in the upper part's space.</summary>
    public Double3 Knee { get; init; }

    /// <summary>How the knee's frame is turned in the upper part's space.</summary>
    public Quaternion KneeAtUpper { get; init; } = Quaternion.Identity;

    /// <summary>How the knee's frame is turned in the lower part's space.</summary>
    public Quaternion KneeAtLower { get; init; } = Quaternion.Identity;

    /// <summary>Farthest swing of the hip about the third axis of its frame, in radians.</summary>
    public required double Swing1 { get; init; }

    /// <summary>Farthest swing of the hip about the second axis, in radians.</summary>
    public required double Swing2 { get; init; }

    /// <summary>Farthest twist of the hip about the first axis, in radians.</summary>
    public required double Twist { get; init; }

    /// <summary>How far the knee folds, in radians.</summary>
    public double Fold { get; init; }

    /// <summary>How the hip is turned at rest.</summary>
    public required Quaternion HipAtRest { get; init; }

    /// <summary>How far the knee is folded at rest, in radians.</summary>
    public double KneeAtRest { get; init; }

    /// <summary>Where the foot is, in the lower part's space; its middle for a head.</summary>
    public Double3 Foot { get; init; }

    /// <summary>What always turns the two joints of a head; null for a leg, whose drives go with the way the ARC walks.</summary>
    public (ArcJointDrives Hip, ArcJointDrives Knee)? Springs { get; init; }
}

/// <summary>
/// The body and legs of an ARC that learned to walk, as physics moves them. Bodies have an index here: the one the legs hang
/// from is 0, and leg <c>n</c> has <c>1 + 2n</c> (<see cref="UpperOf"/>) and <c>2 + 2n</c> (<see cref="LowerOf"/>). A head
/// that turns on its own comes after the legs, as if it was one more. What is fixed to the body is a part of it: one body less
/// is less to push, and a joint without play between a light part and a heavy one would still give under the head's weight.
/// </summary>
internal sealed class ArcWalkerFrame
{
    private const double Radians = Math.PI / 180;
    private const double HalfTurn = 180;

    // Long lower parts are cut into stretches of about this length, so that each capsule fits what is in it.
    private const double StretchLength = 130;

    // A shape that ends at most this far before the foot is what the leg stands on, in centimetres.
    private const double FootGap = 5;

    private ArcWalkerFrame(ArcWalker walker, ArcLimbFrame[] limbs, ArcLimbFrame? neck, ArcMass[] masses, ArcFeeler[] feelers)
    {
        (Limbs, Neck, Masses, Feelers, Walker) = (limbs, neck, masses, feelers, walker);
        Chains = neck is null ? limbs : [.. limbs, neck];
        Parts = PartsOf(walker, Chains);
    }

    /// <summary>The game data it was built from.</summary>
    public ArcWalker Walker { get; }

    /// <summary>The legs, in the order of the game data.</summary>
    public ArcLimbFrame[] Limbs { get; }

    /// <summary>The head on its pivot, or null for an ARC whose head is part of its body.</summary>
    public ArcLimbFrame? Neck { get; }

    /// <summary>The legs, and the head after them.</summary>
    public ArcLimbFrame[] Chains { get; }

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
    /// <returns>
    /// The frame, or null when it has other parts than a body, what is fixed to that, legs of two parts and a head on a pivot, or the
    /// game data lacks what they weigh or what holds the head.
    /// </returns>
    public static ArcWalkerFrame? Of(ArcWalker walker)
    {
        ArgumentNullException.ThrowIfNull(walker);
        if (walker.Bodies.Any(part => part.Mass is null) || walker.Bodies[0] is not { Joint: null } body)
        {
            return null;
        }

        ArcWalkerBody[] still = [.. walker.Bodies.Where(part => part.Joint is { Swing1: 0, Swing2: 0, Twist: 0 } joint && joint.ParentPartId == body.PartId)];
        ArcLimbFrame[] chains =
        [
            .. from upper in walker.Bodies.Except(still)
               let hangsOn = upper.Joint?.ParentPartId
               let holder = Array.Find(still, part => part.PartId == hangsOn)
               where holder is not null || hangsOn == body.PartId
               let chain = Chain(walker, upper, holder)
               where chain is not null
               select chain,
        ];
        ArcLimbFrame[] limbs = [.. chains.Where(chain => chain.Springs is null)];
        ArcLimbFrame[] necks = [.. chains.Where(chain => chain.Springs is not null)];
        int[] parts = PartsOf(walker, [.. limbs, .. necks]);
        if (parts.Length + still.Length != walker.Bodies.Count || necks.Length > 1)
        {
            return null;
        }

        Double3[][][] shapes = [.. parts.Select(part => ShapesOf(walker, part))];
        for (int limb = 0; limb < limbs.Length; limb++)
        {
            int lower = LowerOf(limb);
            shapes[lower] = [.. shapes[lower], .. SoleOf(walker, limbs[limb], shapes[lower])];
        }

        ArcMass?[] masses = [.. parts.Select((part, index) => MassOf(walker.Bodies.First(other => other.PartId == part), shapes[index]))];
        foreach (ArcWalkerBody part in still)
        {
            Double3[][] own = ShapesOf(walker, part.PartId);
            (Double3 place, Quaternion turn) = SeatOf(part);
            masses[0] += MassOf(part, own)?.At(place, turn);
            shapes[0] = [.. shapes[0], .. own.Select(corners => corners.Select(corner => place + ArcHoverMath.Rotate(turn, corner)).ToArray())];
        }

        return masses.Any(mass => mass is null)
            ? null
            : new ArcWalkerFrame(walker, limbs, necks.FirstOrDefault(), [.. masses.Select(mass => mass!.Value)],
                [.. shapes.SelectMany((part, index) => part.Length == 0 ? [] : Feel(index, [.. part.SelectMany(corners => corners)]))]);
    }

    private static int[] PartsOf(ArcWalker walker, IEnumerable<ArcLimbFrame> chains) =>
        [walker.Bodies[0].PartId, .. chains.SelectMany(chain => chain.Lower is { } lower ? new[] { chain.Upper, lower } : [chain.Upper])];

    private static Double3[][] ShapesOf(ArcWalker walker, int partId) =>
        [.. walker.Shapes.Where(shape => shape.PartId == partId).Select(shape => shape.Points.Select(Double3.From).ToArray())];

    // What a leg stands on where its lower part ends before the foot: the shapes of the parts that it carries there. The weight of the lower
    // part is spread over them too.
    private static IEnumerable<Double3[]> SoleOf(ArcWalker walker, ArcLimbFrame limb, Double3[][] own)
    {
        double length = limb.Foot.Length();
        return own.Any(Reaches)
            ? []
            : walker.Shapes.Where(shape => shape.BodyPartId == limb.Lower && shape.PartId != limb.Lower).Select(shape => shape.Points.Select(Double3.From).ToArray()).Where(Reaches);

        bool Reaches(Double3[] corners) => corners.Any(corner => Double3.Dot(corner, limb.Foot) >= (length - FootGap) * length);
    }

    // Where a part that is fixed to the body is in the body's space, and how it is turned there.
    private static (Double3 Place, Quaternion Turn) SeatOf(ArcWalkerBody part) => (Double3.From(part.Joint!.Parent.Location), ArcHoverMath.Normalize(part.Rotation));

    private static ArcMass? MassOf(ArcWalkerBody body, Double3[][] shapes) =>
        shapes.Length == 0 && body.BallRadius is { } radius ? ArcMass.Ball(body.Mass!.Value, radius) : ArcMass.Of(body.Mass!.Value, shapes);

    // A part that hangs on the body with the one that hangs on it: a leg, or a head on its pivot or on its own. A head may also hang on
    // what is fixed to the body. Null for anything else.
    private static ArcLimbFrame? Chain(ArcWalker walker, ArcWalkerBody upper, ArcWalkerBody? holder)
    {
        ArcWalkerJoint hip = upper.Joint!;
        if (hip is not { Swing1: > 0, Swing2: > 0 })
        {
            return null;
        }

        (Quaternion hipAtBody, Quaternion hipAtUpper) = (Turn(hip.Parent), Turn(hip.Child));
        ArcLimbFrame hung = new()
        {
            Upper = upper.PartId,
            // Game data of before it held that has only ARCs whose left legs are mirrored.
            Mirrored = hip.Mirrored ?? hip.Parent.Location.Y < 0,
            Hip = Double3.From(hip.Parent.Location),
            HipAtBody = hipAtBody,
            HipAtUpper = hipAtUpper,
            Swing1 = Most(hip.Swing1),
            Swing2 = Most(hip.Swing2),
            Twist = Most(hip.Twist),
            HipAtRest = Rest(hipAtBody, upper.Rotation, hipAtUpper),
        };
        if (holder is not null)
        {
            (Double3 place, Quaternion turn) = SeatOf(holder);
            hung = hung with { Hip = place + ArcHoverMath.Rotate(turn, hung.Hip), HipAtBody = ArcHoverMath.Multiply(turn, hipAtBody) };
        }

        switch (walker.Bodies.Where(part => part.Joint?.ParentPartId == upper.PartId).ToArray())
        {
            case [] when hip.Spring is { } spring:
                return hung with { Springs = (Drives(spring), default) };
            case [{ Joint: { Swing1: 0, Swing2: 0 } knee } lower] when (lower.Foot is not null && holder is null) || (hip.Spring is not null && knee.Spring is not null):
                (Quaternion kneeAtUpper, Quaternion kneeAtLower) = (Turn(knee.Parent), Turn(knee.Child));
                Quaternion folded = Rest(kneeAtUpper, lower.Rotation, kneeAtLower);
                return hung with
                {
                    Lower = lower.PartId,
                    Knee = Double3.From(knee.Parent.Location),
                    KneeAtUpper = kneeAtUpper,
                    KneeAtLower = kneeAtLower,
                    Fold = Most(knee.Twist),
                    KneeAtRest = Math.IEEERemainder(2 * Math.Atan2(folded.X, folded.W), 2 * Math.PI),
                    Foot = lower.Foot is { } foot ? Double3.From(foot) : default,
                    Springs = hip.Spring is { } first && knee.Spring is { } second ? (Drives(first), Drives(second)) : null,
                };
            default:
                return null;
        }

        static Quaternion Rest(Quaternion parent, Quaternion turn, Quaternion child) =>
            ArcHoverMath.Multiply(ArcHoverMath.Multiply(ArcHoverMath.Inverse(parent), ArcHoverMath.Normalize(turn)), child);

        // A joint that can turn half the way round both ways has no limit.
        static double Most(double degrees) => degrees < HalfTurn ? degrees * Radians : double.PositiveInfinity;

        static ArcJointDrives Drives(ArcJointSpring spring) => new(spring.Stiffness, spring.Damping, spring.MostForce ?? double.PositiveInfinity);
    }

    /// <summary>How the frame of a joint's end is turned in its body's space.</summary>
    private static Quaternion Turn(ArcJointFrame frame)
    {
        Double3 first = Double3.From(frame.Primary);
        return ArcHoverMath.FromZx(Double3.Cross(first, Double3.From(frame.Secondary)), first);
    }

    // The capsules around a body's corners, along its first axis: no corner lies outside.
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
            yield return new ArcFeeler(body, new Double3(from, y, z), new Double3(to, y, z), radius, within);
        }
    }
}
