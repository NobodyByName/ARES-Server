using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement.Trained;

/// <summary>
/// A leg of an ARC that physics moves: how its two joints are turned, where their drives want them, and the equations of its
/// four speeds (three of the hip, one of the knee), which only touch the body's own six.
/// </summary>
/// <param name="frame">How it is built.</param>
internal sealed class ArcLimb(ArcLimbFrame frame)
{
    /// <summary>How many speeds it has.</summary>
    public const int Speeds = 4;

    /// <summary>How many speeds the body has: three along, three around.</summary>
    public const int BodySpeeds = 6;

    private readonly double[] _matrix = new double[Speeds * Speeds];
    private readonly double[] _driven = new double[Speeds * Speeds];
    private readonly double[] _coupling = new double[BodySpeeds * Speeds];
    private readonly double[] _follow = new double[BodySpeeds * Speeds];
    private readonly double[] _push = new double[Speeds];
    private readonly double[] _drivenPush = new double[Speeds];
    private readonly Double3[] _axes = new Double3[Speeds - 1];
    private readonly double[] _errors = new double[Speeds];
    private readonly double[] _inverse = new double[Speeds];

    // For each drive that would push harder than it can, which way it pushes; 0 for one that follows its spring.
    private readonly int[] _held = new int[Speeds];

    // How far the hip is twisted, and how far twist and swing are past their limits, with what it takes to turn it back.
    private double _twist;
    private double _twistLimit;
    private double _twistInverse;
    private double _swingLimit;
    private double _swingInverse;
    private Double3 _swingAxis;

    /// <summary>How it is built.</summary>
    public ArcLimbFrame Frame => frame;

    /// <summary>Whether it has its upper part.</summary>
    public bool HasUpper { get; set; } = true;

    /// <summary>Whether it has its lower part; without the upper one it does not.</summary>
    public bool HasLower { get; set; } = true;

    /// <summary>How the upper part is turned in the world.</summary>
    public Quaternion Upper { get; set; }

    /// <summary>How fast the upper part turns against the body, in the world's axes (radians per second).</summary>
    public Double3 HipRate { get; set; }

    /// <summary>How far the knee is folded, in radians.</summary>
    public double Knee { get; set; }

    /// <summary>How fast the knee folds, in radians per second.</summary>
    public double KneeRate { get; set; }

    /// <summary>The axis the knee folds about, in the world.</summary>
    public Double3 KneeAxis { get; set; }

    /// <summary>How the drive of the hip wants it turned.</summary>
    public Quaternion HipTarget { get; set; } = frame.HipAtRest;

    /// <summary>How far the drive of the knee wants it folded, in radians.</summary>
    public double KneeTarget { get; set; } = frame.KneeAtRest;

    /// <summary>How fast the hip would turn if the body stood still; <see cref="Follow"/> adds what the body does.</summary>
    public Double3 FreeHip { get; set; }

    /// <summary>How fast the knee would fold if the body stood still.</summary>
    public double FreeKnee { get; set; }

    /// <summary>Starts the equations of a step.</summary>
    public void Clear()
    {
        Array.Clear(_matrix);
        Array.Clear(_coupling);
        Array.Clear(_push);
        Array.Clear(_held);
        for (int speed = HasUpper ? Speeds - 1 : 0; speed < Speeds; speed++)
        {
            // What is missing stands still by itself.
            if (!HasLower || speed < Speeds - 1)
            {
                _matrix[(speed * Speeds) + speed] = 1;
            }
        }
    }

    /// <summary>Adds one of its parts to the equations of its hip.</summary>
    /// <param name="mass">What the part weighs.</param>
    /// <param name="inertia">How hard it is to turn, in the world's axes.</param>
    /// <param name="fromBody">The middle of its mass from the body's place.</param>
    /// <param name="fromHip">The middle of its mass from the hip.</param>
    /// <param name="push">What pushes it during the step, its own movement included.</param>
    /// <param name="turn">What turns it.</param>
    public void Add(double mass, SymmetricMatrix inertia, Double3 fromBody, Double3 fromHip, Double3 push, Double3 turn)
    {
        SymmetricMatrix about = inertia + SymmetricMatrix.Away(mass, fromHip);
        _matrix[0] += about.Xx;
        _matrix[5] += about.Yy;
        _matrix[10] += about.Zz;
        _matrix[4] += about.Xy;
        _matrix[8] += about.Xz;
        _matrix[9] += about.Yz;
        AddAlong(mass, fromHip);
        double dot = mass * Double3.Dot(fromBody, fromHip);
        double[] to = _coupling;
        to[12] += inertia.Xx + dot - (mass * fromHip.X * fromBody.X);
        to[13] += inertia.Xy - (mass * fromHip.X * fromBody.Y);
        to[14] += inertia.Xz - (mass * fromHip.X * fromBody.Z);
        to[16] += inertia.Xy - (mass * fromHip.Y * fromBody.X);
        to[17] += inertia.Yy + dot - (mass * fromHip.Y * fromBody.Y);
        to[18] += inertia.Yz - (mass * fromHip.Y * fromBody.Z);
        to[20] += inertia.Xz - (mass * fromHip.Z * fromBody.X);
        to[21] += inertia.Yz - (mass * fromHip.Z * fromBody.Y);
        to[22] += inertia.Zz + dot - (mass * fromHip.Z * fromBody.Z);
        Double3 about3 = Double3.Cross(fromHip, push) + turn;
        _push[0] += about3.X;
        _push[1] += about3.Y;
        _push[2] += about3.Z;
    }

    /// <summary>Adds the lower part to the equations of the knee; <see cref="Add"/> has added it to the hip's.</summary>
    /// <param name="mass">What it weighs.</param>
    /// <param name="inertia">How hard it is to turn, in the world's axes.</param>
    /// <param name="fromBody">The middle of its mass from the body's place.</param>
    /// <param name="fromHip">The middle of its mass from the hip.</param>
    /// <param name="fromKnee">The middle of its mass from the knee.</param>
    /// <param name="push">What pushes it during the step.</param>
    /// <param name="turn">What turns it.</param>
    public void AddKnee(double mass, SymmetricMatrix inertia, Double3 fromBody, Double3 fromHip, Double3 fromKnee, Double3 push, Double3 turn)
    {
        Double3 along = Double3.Cross(KneeAxis, fromKnee);
        Double3 around = inertia * KneeAxis;
        Double3 hip = around + (Double3.Cross(fromHip, along) * mass);
        Double3 body = around + (Double3.Cross(fromBody, along) * mass);
        _matrix[12] = hip.X;
        _matrix[13] = hip.Y;
        _matrix[14] = hip.Z;
        _matrix[15] = Double3.Dot(KneeAxis, around) + (mass * along.LengthSquared());
        _coupling[3] = mass * along.X;
        _coupling[7] = mass * along.Y;
        _coupling[11] = mass * along.Z;
        _coupling[15] = body.X;
        _coupling[19] = body.Y;
        _coupling[23] = body.Z;
        _push[3] = Double3.Dot(along, push) + Double3.Dot(KneeAxis, turn);
    }

    /// <summary>
    /// Adds the drives and limits of the joints, and takes the leg out of the body's equations: what is left of them is as if
    /// the leg were stuck to the body.
    /// </summary>
    /// <param name="drives">How the drives pull.</param>
    /// <param name="seconds">The step.</param>
    /// <param name="steps">How many steps a tick has.</param>
    /// <param name="body">The body's equations, which lose what the leg takes of them.</param>
    /// <param name="push">What pushes the body.</param>
    public void Solve(in ArcJointDrives drives, double seconds, int steps, double[] body, double[] push)
    {
        _matrix.CopyTo(_driven, 0);
        _push.CopyTo(_drivenPush, 0);
        if (HasUpper)
        {
            Drive(drives, seconds, steps);
        }

        Factor();
        Span<double> free = stackalloc double[Speeds];
        _drivenPush.CopyTo(free);
        Divide(free);
        FreeHip = new Double3(free[0], free[1], free[2]);
        FreeKnee = free[3];
        for (int row = 0; row < BodySpeeds; row++)
        {
            Span<double> follow = _follow.AsSpan(row * Speeds, Speeds);
            ReadOnlySpan<double> coupling = _coupling.AsSpan(row * Speeds, Speeds);
            coupling.CopyTo(follow);
            push[row] -= (coupling[0] * free[0]) + (coupling[1] * free[1]) + (coupling[2] * free[2]) + (coupling[3] * free[3]);
            Divide(follow);
        }

        for (int row = 0; row < BodySpeeds; row++)
        {
            for (int column = 0; column <= row; column++)
            {
                int from = column * Speeds;
                int with = row * Speeds;
                body[(row * BodySpeeds) + column] -= (_coupling[with] * _follow[from]) + (_coupling[with + 1] * _follow[from + 1])
                    + (_coupling[with + 2] * _follow[from + 2]) + (_coupling[with + 3] * _follow[from + 3]);
            }
        }
    }

    /// <summary>What a push on the leg does to the body through it: what the leg takes along.</summary>
    /// <param name="hip">The push around the hip.</param>
    /// <param name="knee">The push around the knee.</param>
    /// <returns>The push along the body and around it.</returns>
    public (Double3 Along, Double3 Around) Carried(Double3 hip, double knee) =>
        (new Double3(Row(0, hip, knee), Row(1, hip, knee), Row(2, hip, knee)), new Double3(Row(3, hip, knee), Row(4, hip, knee), Row(5, hip, knee)));

    /// <summary>What a push on the leg does to its own speeds while the body stands still.</summary>
    /// <param name="hip">The push around the hip.</param>
    /// <param name="knee">The push around the knee.</param>
    /// <returns>The speeds it gains.</returns>
    public (Double3 Hip, double Knee) Gained(Double3 hip, double knee)
    {
        Span<double> gained = [hip.X, hip.Y, hip.Z, knee];
        Divide(gained);
        return (new Double3(gained[0], gained[1], gained[2]), gained[3]);
    }

    /// <summary>Sets its speeds from the body's: what it does by itself, less what it does not follow.</summary>
    /// <param name="along">How fast the body moves.</param>
    /// <param name="around">How fast it turns.</param>
    public void Follow(Double3 along, Double3 around)
    {
        Span<double> taken = stackalloc double[Speeds];
        for (int speed = 0; speed < Speeds; speed++)
        {
            taken[speed] = (_follow[speed] * along.X) + (_follow[Speeds + speed] * along.Y) + (_follow[(2 * Speeds) + speed] * along.Z)
                + (_follow[(3 * Speeds) + speed] * around.X) + (_follow[(4 * Speeds) + speed] * around.Y) + (_follow[(5 * Speeds) + speed] * around.Z);
        }

        HipRate = FreeHip - new Double3(taken[0], taken[1], taken[2]);
        KneeRate = FreeKnee - taken[3];
    }

    /// <summary>Measures how the joints are turned, for their drives and limits. Call it once a step, before <see cref="Solve"/>.</summary>
    /// <param name="body">How the body is turned.</param>
    /// <param name="masses">What the body and the leg's two parts weigh.</param>
    /// <param name="lower">How the lower part is turned.</param>
    public void Measure(Quaternion body, (ArcMass Body, ArcMass Upper, ArcMass Lower) masses, Quaternion lower)
    {
        Quaternion parent = ArcHoverMath.Multiply(body, frame.HipAtBody);
        Quaternion child = ArcHoverMath.Multiply(Upper, frame.HipAtUpper);
        Double3 error = ArcTurns.Of(ArcHoverMath.Multiply(ArcHoverMath.Multiply(parent, HipTarget), ArcHoverMath.Inverse(child)));
        for (int axis = 0; axis < Speeds - 1; axis++)
        {
            _axes[axis] = ArcHoverMath.Rotate(child, axis switch { 0 => new Double3(1, 0, 0), 1 => new Double3(0, 1, 0), _ => new Double3(0, 0, 1) });
            _errors[axis] = Double3.Dot(error, _axes[axis]);
            _inverse[axis] = Ease(masses.Body, body, _axes[axis]) + Ease(masses.Upper, Upper, _axes[axis]);
        }

        _errors[^1] = KneeTarget - Knee;
        _inverse[^1] = Ease(masses.Upper, Upper, KneeAxis) + Ease(masses.Lower, lower, KneeAxis);

        (_twist, double swing1, double swing2) = Angles(body);
        _twistLimit = Math.Abs(_twist) - frame.Twist;
        _twistInverse = _inverse[0];
        double share1 = swing1 / frame.Swing1;
        double share2 = swing2 / frame.Swing2;
        double share = (share1 * share1) + (share2 * share2);
        _swingLimit = share > 1 ? (1 - (1 / Math.Sqrt(share))) * Math.Sqrt((swing1 * swing1) + (swing2 * swing2)) : 0;
        if (_swingLimit <= 0)
        {
            return;
        }

        _swingAxis = ArcHoverMath.Rotate(parent, new Double3(0, share2 / frame.Swing2, share1 / frame.Swing1).Normalized());
        _swingInverse = Ease(masses.Body, body, _swingAxis) + Ease(masses.Upper, Upper, _swingAxis);
    }

    // How the hip is turned: its twist about the first axis of its frame, then its swings about the third and the second, in radians.
    private (double Twist, double Swing1, double Swing2) Angles(Quaternion body)
    {
        Quaternion turn = ArcHoverMath.Multiply(ArcHoverMath.Inverse(ArcHoverMath.Multiply(body, frame.HipAtBody)), ArcHoverMath.Multiply(Upper, frame.HipAtUpper));
        double sign = turn.W < 0 ? -1 : 1;
        double length = sign * Math.Sqrt((turn.X * turn.X) + (turn.W * turn.W));
        Quaternion twist = Math.Abs(length) < 1e-9 ? Quaternion.Identity : new Quaternion(turn.X / length, 0, 0, turn.W / length);
        Quaternion swing = ArcHoverMath.Multiply(new Quaternion(turn.X * sign, turn.Y * sign, turn.Z * sign, turn.W * sign), ArcHoverMath.Inverse(twist));
        double side = swing.W < 0 ? -1 : 1;
        return (2 * Math.Atan2(twist.X, twist.W), 4 * Math.Atan2(swing.Z * side, 1 + (swing.W * side)), 4 * Math.Atan2(swing.Y * side, 1 + (swing.W * side)));
    }

    /// <summary>
    /// Finds the drives that push harder than they can, which then push as hard as they can, and those that no longer have to.
    /// </summary>
    /// <param name="drives">How the drives pull.</param>
    /// <param name="seconds">The step.</param>
    /// <param name="steps">How many steps a tick has.</param>
    /// <returns>Whether any changed, so the step has to be solved again.</returns>
    public bool Hold(in ArcJointDrives drives, double seconds, int steps)
    {
        if (!HasUpper)
        {
            return false;
        }

        bool changed = false;
        double most = drives.MostForce / steps;
        for (int drive = 0; drive < (HasLower ? Speeds : Speeds - 1); drive++)
        {
            double rate = drive < Speeds - 1 ? Double3.Dot(HipRate, _axes[drive]) : KneeRate;
            double pull = seconds * ((drives.Stiffness * _errors[drive]) - (((seconds * drives.Stiffness) + drives.Damping) * rate)) / _inverse[drive];
            int held = _held[drive] == 0 ? Math.Abs(pull) > most ? Math.Sign(pull) : 0 : pull * _held[drive] > most ? _held[drive] : 0;
            changed |= held != _held[drive];
            _held[drive] = held;
        }

        return changed;
    }

    private void Drive(in ArcJointDrives drives, double seconds, int steps)
    {
        double most = drives.MostForce / steps;
        for (int axis = 0; axis < Speeds - 1; axis++)
        {
            if (_held[axis] != 0)
            {
                Push(_axes[axis] * (_held[axis] * most));
            }
            else
            {
                Spring(_axes[axis], _errors[axis], _inverse[axis], drives.Stiffness, drives.Damping, seconds);
            }
        }

        if (_twistLimit > 0)
        {
            Spring(_axes[0], -Math.Sign(_twist) * _twistLimit, _twistInverse, ArcJointDrives.LimitStiffness, ArcJointDrives.LimitDamping, seconds);
        }

        if (_swingLimit > 0)
        {
            Spring(_swingAxis, -_swingLimit, _swingInverse, ArcJointDrives.LimitStiffness, ArcJointDrives.LimitDamping, seconds);
        }

        if (!HasLower)
        {
            return;
        }

        if (_held[^1] != 0)
        {
            _drivenPush[^1] += _held[^1] * most;
        }
        else
        {
            SpringKnee(_errors[^1], drives.Stiffness, drives.Damping, seconds);
        }

        double over = Math.Abs(Knee) - frame.Fold;
        if (over > 0)
        {
            SpringKnee(-Math.Sign(Knee) * over, ArcJointDrives.LimitStiffness, ArcJointDrives.LimitDamping, seconds);
        }
    }

    // A spring that is at rest when the error is gone. It counts with the speeds at the end of the step, so a stiff one does not shake.
    private void Spring(Double3 axis, double error, double inverse, double stiffness, double damping, double seconds)
    {
        double brake = seconds * ((seconds * stiffness) + damping) / inverse;
        Push(axis * (seconds * stiffness * error / inverse));
        _driven[0] += brake * axis.X * axis.X;
        _driven[4] += brake * axis.Y * axis.X;
        _driven[5] += brake * axis.Y * axis.Y;
        _driven[8] += brake * axis.Z * axis.X;
        _driven[9] += brake * axis.Z * axis.Y;
        _driven[10] += brake * axis.Z * axis.Z;
    }

    private void SpringKnee(double error, double stiffness, double damping, double seconds)
    {
        _drivenPush[^1] += seconds * stiffness * error / _inverse[^1];
        _driven[^1] += seconds * ((seconds * stiffness) + damping) / _inverse[^1];
    }

    private void Push(Double3 around)
    {
        _drivenPush[0] += around.X;
        _drivenPush[1] += around.Y;
        _drivenPush[2] += around.Z;
    }

    // The body's speed along a line pushes a part that hangs from the hip at the end of an arm.
    private void AddAlong(double mass, Double3 arm)
    {
        _coupling[1] += mass * arm.Z;
        _coupling[2] -= mass * arm.Y;
        _coupling[4] -= mass * arm.Z;
        _coupling[6] += mass * arm.X;
        _coupling[8] += mass * arm.Y;
        _coupling[9] -= mass * arm.X;
    }

    private double Row(int row, Double3 hip, double knee) =>
        (_follow[row * Speeds] * hip.X) + (_follow[(row * Speeds) + 1] * hip.Y) + (_follow[(row * Speeds) + 2] * hip.Z) + (_follow[(row * Speeds) + 3] * knee);

    // Splits the matrix into a lower triangle and its mirror; the diagonal keeps the inverse.
    private void Factor()
    {
        double[] l = _driven;
        for (int row = 0; row < Speeds; row++)
        {
            for (int column = 0; column <= row; column++)
            {
                double sum = l[(row * Speeds) + column];
                for (int before = 0; before < column; before++)
                {
                    sum -= l[(row * Speeds) + before] * l[(column * Speeds) + before];
                }

                l[(row * Speeds) + column] = row == column ? 1 / Math.Sqrt(sum) : sum * l[(column * Speeds) + column];
            }
        }
    }

    // Divides four speeds by the matrix.
    private void Divide(Span<double> values)
    {
        double[] l = _driven;
        double a = values[0] * l[0];
        double b = (values[1] - (l[4] * a)) * l[5];
        double c = (values[2] - (l[8] * a) - (l[9] * b)) * l[10];
        double d = (values[3] - (l[12] * a) - (l[13] * b) - (l[14] * c)) * l[15];
        d *= l[15];
        c = (c - (l[14] * d)) * l[10];
        b = (b - (l[13] * d) - (l[9] * c)) * l[5];
        values[0] = (a - (l[12] * d) - (l[8] * c) - (l[4] * b)) * l[0];
        values[1] = b;
        values[2] = c;
        values[3] = d;
    }

    // How easily a body turns about an axis.
    private static double Ease(in ArcMass mass, Quaternion turn, Double3 axis)
    {
        Double3 own = ArcHoverMath.RotateInverse(turn, axis);
        return (own.X * own.X / mass.Inertia.Xx) + (own.Y * own.Y / mass.Inertia.Yy) + (own.Z * own.Z / mass.Inertia.Zz);
    }
}

/// <summary>How the drives of an ARC's joints pull, measured by the turning they cause and not by force, so that heavy and light parts follow alike.</summary>
/// <param name="Stiffness">How hard they pull to where the joint should be.</param>
/// <param name="Damping">How hard they brake.</param>
/// <param name="MostForce">The most one gives in a tick.</param>
internal readonly record struct ArcJointDrives(double Stiffness, double Damping, double MostForce)
{
    /// <summary>How hard a joint is stopped at its limit.</summary>
    public const double LimitStiffness = 5e6;

    /// <summary>How hard it is braked there.</summary>
    public const double LimitDamping = 5000;

    /// <summary>
    /// Joints without strength: nothing turns them, and they rub. That is a guess: too little to hold a leg up, and enough
    /// for the body to come to rest on them instead of slowly rolling over.
    /// </summary>
    public static ArcJointDrives Slack { get; } = new(0, 60, 3e5);
}
