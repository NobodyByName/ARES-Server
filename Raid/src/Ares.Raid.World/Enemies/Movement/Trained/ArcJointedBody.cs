using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement.Trained;

/// <summary>
/// The body and legs of an ARC, moved by physics: gravity pulls every part, drives turn the joints to where they are told,
/// and what touches something is pushed out of it and held by friction. The joints are exact: the speeds are those of the
/// body and of each joint, so legs cannot come apart.
/// </summary>
internal sealed partial class ArcJointedBody
{
    /// <summary>How fast things fall, in cm/s².</summary>
    public const double Gravity = -ArcHoverTuning.GravityZ;

    // How often the drives that push harder than they can are looked for again in a step.
    private const int MostPasses = 2;

    // In how many steps a tick is moved. With fewer it trembles where it stands.
    private const int Steps = 4;

    // Nothing of it ever gets this fast, in centimetres and radians per second.
    private const double MostSpeed = 1e5;
    private const double MostSpin = 1e3;

    // The share of its speed a part loses in a second.
    private const double Drag = 0.01;

    private readonly ArcWalkerFrame _frame;
    private readonly ArcSurroundings _surroundings;
    private readonly Double3[] _places;
    private readonly Quaternion[] _turns;
    private readonly double[] _matrix = new double[ArcLimb.BodySpeeds * ArcLimb.BodySpeeds];
    private readonly double[] _reduced = new double[ArcLimb.BodySpeeds * ArcLimb.BodySpeeds];
    private readonly double[] _push = new double[ArcLimb.BodySpeeds];
    private readonly double[] _reducedPush = new double[ArcLimb.BodySpeeds];

    /// <summary>Makes the body, as it stands at rest, at a place.</summary>
    /// <param name="frame">How it is built.</param>
    /// <param name="surroundings">What it stands on and bumps into.</param>
    public ArcJointedBody(ArcWalkerFrame frame, ArcSurroundings surroundings)
    {
        _frame = frame;
        _surroundings = surroundings;
        _places = new Double3[frame.Bodies];
        _turns = new Quaternion[frame.Bodies];
        _touches = new ArcTouch[frame.Bodies];
        _planes = new (ArcFeeler, Double3, Double3)[frame.Feelers.Length * ArcSurroundings.MostSurfaces];
        Limbs = [.. frame.Limbs.Select(limb => new ArcLimb(limb))];
        Reset(default, Quaternion.Identity);
    }

    /// <summary>The legs.</summary>
    public ArcLimb[] Limbs { get; }

    /// <summary>Where the body is.</summary>
    public Double3 Place { get; private set; }

    /// <summary>How the body is turned.</summary>
    public Quaternion Turn { get; private set; }

    /// <summary>How fast the body's place moves, in cm/s.</summary>
    public Double3 Velocity { get; set; }

    /// <summary>How fast the body turns, in radians per second about the world's axes.</summary>
    public Double3 Spin { get; private set; }

    /// <summary>What speeds up every part, in cm/s².</summary>
    public Double3 Pull { get; set; } = new(0, 0, -Gravity);

    /// <summary>How the drives of the joints pull.</summary>
    public ArcJointDrives Drives { get; set; }

    /// <summary>What turns the body besides, each tick (kg·cm²/s).</summary>
    public Double3 Twist { get; set; }

    /// <summary>Where each body is.</summary>
    public ReadOnlySpan<Double3> Places => _places;

    /// <summary>How each body is turned.</summary>
    public ReadOnlySpan<Quaternion> Turns => _turns;

    /// <summary>Where a foot is.</summary>
    /// <param name="limb">The leg.</param>
    /// <returns>The place.</returns>
    public Double3 FootOf(int limb)
    {
        int lower = ArcWalkerFrame.LowerOf(limb);
        return _places[lower] + ArcHoverMath.Rotate(_turns[lower], Limbs[limb].Frame.Foot);
    }

    /// <summary>Puts the whole ARC somewhere at rest, with its legs as they stand by themselves.</summary>
    /// <param name="place">Where the body goes.</param>
    /// <param name="turn">How it is turned.</param>
    public void Reset(Double3 place, Quaternion turn)
    {
        (Place, Turn, Velocity, Spin) = (place, turn, default, default);
        foreach (ArcLimb limb in Limbs)
        {
            ArcLimbFrame frame = limb.Frame;
            limb.Upper = ArcHoverMath.Multiply(ArcHoverMath.Multiply(ArcHoverMath.Multiply(turn, frame.HipAtBody), frame.HipAtRest), ArcHoverMath.Inverse(frame.HipAtUpper));
            (limb.HipRate, limb.Knee, limb.KneeRate) = (default, frame.KneeAtRest, 0);
            (limb.HipTarget, limb.KneeTarget) = (frame.HipAtRest, frame.KneeAtRest);
        }

        Settle();
    }

    /// <summary>Changes how fast the body turns; the legs keep turning as they do.</summary>
    /// <param name="spin">The new speed, in radians per second.</param>
    public void TurnAt(Double3 spin)
    {
        foreach (ArcLimb limb in Limbs)
        {
            limb.HipRate += Spin - spin;
        }

        Spin = spin;
    }

    /// <summary>Takes all speed from it.</summary>
    public void Stop()
    {
        (Velocity, Spin) = (default, default);
        foreach (ArcLimb limb in Limbs)
        {
            (limb.HipRate, limb.KneeRate) = (default, 0);
        }
    }

    /// <summary>
    /// Moves everything on. Should the forces ever get out of hand, it stands again, without any speed, where it was before.
    /// </summary>
    /// <param name="seconds">The time of a tick.</param>
    public void Tick(double seconds)
    {
        (Double3 place, Quaternion turn) = (Place, Turn);
        FindSurfaces(seconds);
        Array.Clear(_touches);
        for (int step = 0; step < Steps; step++)
        {
            Step(seconds / Steps);
        }

        if (IsSound())
        {
            return;
        }

        Reset(place, turn);
        Array.Clear(_touches);
    }

    // What is no number fails every comparison.
    private bool IsSound() =>
        Velocity.Length() < MostSpeed && Spin.Length() < MostSpin && Place.Length() < double.PositiveInfinity
        && Limbs.All(static limb => limb.HipRate.Length() < MostSpin && Math.Abs(limb.KneeRate) < MostSpin && Math.Abs(limb.Knee) < MostSpin);

    private void Step(double seconds)
    {
        Collect(seconds);
        FindContacts(seconds);
        Double3 along;
        Double3 around;
        for (int pass = 0; ; pass++)
        {
            _matrix.CopyTo(_reduced, 0);
            _push.CopyTo(_reducedPush, 0);
            foreach (ArcLimb limb in Limbs)
            {
                limb.Solve(Drives, seconds, Steps, _reduced, _reducedPush);
            }

            Factor(_reduced);
            (along, around) = Divide(new Double3(_reducedPush[0], _reducedPush[1], _reducedPush[2]), new Double3(_reducedPush[3], _reducedPush[4], _reducedPush[5]));
            (along, around) = Push(along, around);
            bool changed = false;
            foreach (ArcLimb limb in Limbs)
            {
                limb.Follow(along, around);
                changed |= limb.Hold(Drives, seconds, Steps);
            }

            if (!changed || pass == MostPasses)
            {
                break;
            }
        }

        KeepTouches();
        Place += along * seconds;
        Turn = ArcHoverMath.Normalize(ArcHoverMath.Multiply(ArcTurns.Rotation(around * seconds), Turn));
        foreach (ArcLimb limb in Limbs)
        {
            limb.Upper = ArcHoverMath.Normalize(ArcHoverMath.Multiply(ArcTurns.Rotation((around + limb.HipRate) * seconds), limb.Upper));
            limb.Knee += limb.KneeRate * seconds;
        }

        if (Loosen())
        {
            (along, around) = Sweep(along, around);
            foreach (ArcLimb limb in Limbs)
            {
                limb.Follow(along, around);
            }
        }

        double kept = 1 - (Drag * seconds);
        (Velocity, Spin) = (along * kept, around * kept);

        Settle();
    }

    /// <summary>Works out where every part is from the body and the joints.</summary>
    private void Settle()
    {
        (_places[0], _turns[0]) = (Place, Turn);
        for (int index = 0; index < Limbs.Length; index++)
        {
            ArcLimb limb = Limbs[index];
            ArcLimbFrame frame = limb.Frame;
            (int upper, int lower) = (ArcWalkerFrame.UpperOf(index), ArcWalkerFrame.LowerOf(index));
            Double3 hip = Place + ArcHoverMath.Rotate(Turn, frame.Hip);
            (_places[upper], _turns[upper]) = (hip, limb.Upper);
            _places[lower] = hip + ArcHoverMath.Rotate(limb.Upper, frame.Knee);
            Quaternion knee = ArcHoverMath.Multiply(limb.Upper, frame.KneeAtUpper);
            limb.KneeAxis = ArcHoverMath.Rotate(knee, new Double3(1, 0, 0));
            Quaternion fold = new(Math.Sin(limb.Knee / 2), 0, 0, Math.Cos(limb.Knee / 2));
            _turns[lower] = ArcHoverMath.Normalize(ArcHoverMath.Multiply(ArcHoverMath.Multiply(knee, fold), ArcHoverMath.Inverse(frame.KneeAtLower)));
        }
    }

    /// <summary>Sets up the equations of a step: what every part weighs against what pushes it, for the speeds of the body and the joints.</summary>
    private void Collect(double seconds)
    {
        Array.Clear(_matrix);
        Array.Clear(_push);
        Double3 middle = ArcHoverMath.Rotate(Turn, _frame.Masses[0].Middle);
        SymmetricMatrix inertia = Inertia(0);
        (Double3 push, Double3 turn) = Pushes(_frame.Masses[0].Mass, inertia, Velocity + Double3.Cross(Spin, middle), Spin,
            Double3.Cross(Spin, Double3.Cross(Spin, middle)), default, seconds);
        AddToBody(_frame.Masses[0].Mass, inertia, middle, push, turn);
        for (int index = 0; index < Limbs.Length; index++)
        {
            ArcLimb limb = Limbs[index];
            (int upper, int lower) = (ArcWalkerFrame.UpperOf(index), ArcWalkerFrame.LowerOf(index));
            limb.Clear();
            limb.Measure(Turn, (_frame.Masses[0], _frame.Masses[upper], _frame.Masses[lower]), _turns[lower]);
            if (!limb.HasUpper)
            {
                continue;
            }

            Double3 hip = _places[upper] - Place;
            Double3 hipSpeed = Velocity + Double3.Cross(Spin, hip);
            Double3 hipGain = Double3.Cross(Spin, Double3.Cross(Spin, hip));
            Double3 spin = Spin + limb.HipRate;
            middle = ArcHoverMath.Rotate(_turns[upper], _frame.Masses[upper].Middle);
            inertia = Inertia(upper);
            double mass = _frame.Masses[upper].Mass;
            (push, turn) = Pushes(mass, inertia, hipSpeed + Double3.Cross(spin, middle), spin, hipGain + Double3.Cross(spin, Double3.Cross(spin, middle)), default, seconds);
            AddToBody(mass, inertia, hip + middle, push, turn);
            limb.Add(mass, inertia, hip + middle, middle, push, turn);
            if (!limb.HasLower)
            {
                continue;
            }

            Double3 knee = _places[lower] - _places[upper];
            Double3 kneeSpeed = hipSpeed + Double3.Cross(spin, knee);
            Double3 kneeGain = hipGain + Double3.Cross(spin, Double3.Cross(spin, knee));
            Double3 folding = limb.KneeAxis * limb.KneeRate;
            Double3 spinGain = Double3.Cross(spin, folding);
            spin += folding;
            middle = ArcHoverMath.Rotate(_turns[lower], _frame.Masses[lower].Middle);
            inertia = Inertia(lower);
            mass = _frame.Masses[lower].Mass;
            (push, turn) = Pushes(mass, inertia, kneeSpeed + Double3.Cross(spin, middle), spin,
                kneeGain + Double3.Cross(spinGain, middle) + Double3.Cross(spin, Double3.Cross(spin, middle)), spinGain, seconds);
            AddToBody(mass, inertia, hip + knee + middle, push, turn);
            limb.Add(mass, inertia, hip + knee + middle, knee + middle, push, turn);
            limb.AddKnee(mass, inertia, hip + knee + middle, knee + middle, middle, push, turn);
        }

        _push[3] += Twist.X / Steps;
        _push[4] += Twist.Y / Steps;
        _push[5] += Twist.Z / Steps;
    }

    // What a part would do by itself during the step: what it does now, pulled by gravity and by being swung around.
    private (Double3 Along, Double3 Around) Pushes(double mass, SymmetricMatrix inertia, Double3 speed, Double3 spin, Double3 gain, Double3 spinGain, double seconds)
    {
        Double3 held = inertia * spin;
        return ((speed - ((gain - Pull) * seconds)) * mass, held - (((inertia * spinGain) + Double3.Cross(spin, held)) * seconds));
    }

    private SymmetricMatrix Inertia(int body)
    {
        Quaternion turn = _turns[body];
        return _frame.Masses[body].Inertia.Turned(
            ArcHoverMath.Rotate(turn, new Double3(1, 0, 0)), ArcHoverMath.Rotate(turn, new Double3(0, 1, 0)), ArcHoverMath.Rotate(turn, new Double3(0, 0, 1)));
    }

    // Only the lower half of the matrix counts.
    private void AddToBody(double mass, SymmetricMatrix inertia, Double3 from, Double3 push, Double3 turn)
    {
        double[] matrix = _matrix;
        matrix[0] += mass;
        matrix[7] += mass;
        matrix[14] += mass;
        matrix[19] -= mass * from.Z;
        matrix[20] += mass * from.Y;
        matrix[24] += mass * from.Z;
        matrix[26] -= mass * from.X;
        matrix[30] -= mass * from.Y;
        matrix[31] += mass * from.X;
        SymmetricMatrix about = inertia + SymmetricMatrix.Away(mass, from);
        matrix[21] += about.Xx;
        matrix[27] += about.Xy;
        matrix[28] += about.Yy;
        matrix[33] += about.Xz;
        matrix[34] += about.Yz;
        matrix[35] += about.Zz;
        Double3 around = Double3.Cross(from, push) + turn;
        _push[0] += push.X;
        _push[1] += push.Y;
        _push[2] += push.Z;
        _push[3] += around.X;
        _push[4] += around.Y;
        _push[5] += around.Z;
    }

    // Splits the matrix into a lower triangle and its mirror; the diagonal keeps the inverse.
    private static void Factor(double[] l)
    {
        const int Size = ArcLimb.BodySpeeds;
        for (int row = 0; row < Size; row++)
        {
            for (int column = 0; column <= row; column++)
            {
                double sum = l[(row * Size) + column];
                for (int before = 0; before < column; before++)
                {
                    sum -= l[(row * Size) + before] * l[(column * Size) + before];
                }

                l[(row * Size) + column] = row == column ? 1 / Math.Sqrt(sum) : sum * l[(column * Size) + column];
            }
        }
    }

    /// <summary>The speeds the body gains from a push, the legs coming along.</summary>
    private (Double3 Along, Double3 Around) Divide(Double3 along, Double3 around)
    {
        double[] l = _reduced;
        double a = along.X * l[0];
        double b = (along.Y - (l[6] * a)) * l[7];
        double c = (along.Z - (l[12] * a) - (l[13] * b)) * l[14];
        double d = (around.X - (l[18] * a) - (l[19] * b) - (l[20] * c)) * l[21];
        double e = (around.Y - (l[24] * a) - (l[25] * b) - (l[26] * c) - (l[27] * d)) * l[28];
        double f = (around.Z - (l[30] * a) - (l[31] * b) - (l[32] * c) - (l[33] * d) - (l[34] * e)) * l[35];
        f *= l[35];
        e = (e - (l[34] * f)) * l[28];
        d = (d - (l[33] * f) - (l[27] * e)) * l[21];
        c = (c - (l[32] * f) - (l[26] * e) - (l[20] * d)) * l[14];
        b = (b - (l[31] * f) - (l[25] * e) - (l[19] * d) - (l[13] * c)) * l[7];
        a = (a - (l[30] * f) - (l[24] * e) - (l[18] * d) - (l[12] * c) - (l[6] * b)) * l[0];
        return (new Double3(a, b, c), new Double3(d, e, f));
    }
}
