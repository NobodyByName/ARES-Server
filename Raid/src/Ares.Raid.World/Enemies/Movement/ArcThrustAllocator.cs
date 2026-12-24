using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// Shares a hovering ARC's thrust along its body's Z axis and the torques about its body's X and Y axes among its working
/// thrusters. The thrusters give total thrust T = sum f, and torques about X and Y of sum f*y and -sum f*x; the torques are
/// weighed against the thrust over the thrusters' mean horizontal distance from the centre of mass. It finds the
/// thrusts that come closest to (T, tx, ty), the smallest such set when several give them exactly (f = A^T (A A^T)^-1 b,
/// lightly regularized). When a thrust would pass its limits, the torques come first: the total thrust is lowered as far
/// as needed for every thrust to fit, down to a least thrust when one is given. If even that is not enough, without a least
/// thrust each thruster gives its share as far as its limits allow; with one, it gives the largest share of the torques, in
/// their direction, that fits, as cutting one thruster's share alone can turn the torque of the rest the other way. Two thrusters cannot give a torque about the line through them, so whatever torque that axis needs is left out.
/// One thruster gives no torque at all: it gives the thrust as far as its limits allow. Thrusters whose normal matrix
/// cannot be inverted (all in one point) share the thrust evenly.
/// </summary>
internal sealed class ArcThrustAllocator
{
    private const double Regularization = 1e-9;

    // Halvings of the share of the torques it searches for the largest that fits (to within 2^-12 of the torques).
    private const int TorqueScaleSteps = 12;

    // Smallest determinant of the weighted normal matrix it inverts; below it the matrix counts as singular. The weighted
    // entries are of the order of one, and two thrusters give a determinant of the order of the regularization.
    private const double LeastDeterminant = 1e-12;

    private readonly Double3[] _offsets;
    private readonly bool[] _working;
    private readonly double _leverScale;
    private readonly double[] _perThrust;

    // It depends only on which thrusters work, so it stays until one stops.
    private double[,]? _inverse;

    /// <summary>Starts with every thruster working.</summary>
    /// <param name="offsets">Each thruster's position in the body's axes, relative to its centre of mass (centimetres).</param>
    public ArcThrustAllocator(IReadOnlyList<Double3> offsets)
    {
        ArgumentNullException.ThrowIfNull(offsets);
        ArgumentOutOfRangeException.ThrowIfZero(offsets.Count);
        _offsets = [.. offsets];
        _working = new bool[_offsets.Length];
        Array.Fill(_working, true);
        _perThrust = new double[_offsets.Length];
        double squares = _offsets.Sum(offset => (offset.X * offset.X) + (offset.Y * offset.Y));
        _leverScale = Math.Max(Math.Sqrt(squares / _offsets.Length), 1);
        Working = _offsets.Length;
        YawLever = squares;
        _inverse = Inverse();
    }

    /// <summary>How many thrusters still work.</summary>
    public int Working { get; private set; }

    /// <summary>The sum of the working thrusters' squared horizontal distances from the centre of mass (for yaw torque).</summary>
    public double YawLever { get; private set; }

    /// <summary>Whether a thruster still works.</summary>
    public bool IsWorking(int index) => _working[index];

    /// <summary>Takes a thruster out of the sharing for good.</summary>
    /// <returns>False when it had already stopped working.</returns>
    public bool Remove(int index)
    {
        if (!_working[index])
        {
            return false;
        }

        _working[index] = false;
        Working--;
        Double3 offset = _offsets[index];
        YawLever -= (offset.X * offset.X) + (offset.Y * offset.Y);
        _inverse = Inverse();
        return true;
    }

    /// <summary>Shares out the thrust and torques; thrusters that no longer work get 0.</summary>
    /// <param name="thrust">Total thrust along the body's Z axis, in kg·cm/s².</param>
    /// <param name="torqueX">Torque about the body's X axis, in kg·cm²/s².</param>
    /// <param name="torqueY">Torque about the body's Y axis, in kg·cm²/s².</param>
    /// <param name="least">Least thrust of one thruster (negative pulls).</param>
    /// <param name="most">Most thrust of one thruster.</param>
    /// <param name="thrusts">Receives each thruster's thrust.</param>
    /// <param name="leastThrust">
    /// The total thrust it lowers the thrust no further than for the torques, after which it gives the largest share of the
    /// torques that fits; null to lower it as far as needed and then give each thruster its share as far as its limits allow.
    /// </param>
    /// <returns>Whether it gives the whole torques.</returns>
    public bool Share(double thrust, double torqueX, double torqueY, double least, double most, double[] thrusts, double? leastThrust = null)
    {
        Array.Clear(thrusts);
        if (Working == 0)
        {
            return false;
        }

        if (Working == 1 || _inverse is not { } inverse)
        {
            double each = Math.Clamp(thrust / Working, least, most);
            for (int i = 0; i < _offsets.Length; i++)
            {
                thrusts[i] = _working[i] ? each : 0;
            }

            return torqueX == 0 && torqueY == 0;
        }

        double lowest = Math.Clamp(leastThrust ?? 0, 0, Math.Max(thrust, 0));
        if (Fits(inverse, thrust, torqueX, torqueY, least, most, lowest, thrusts))
        {
            return true;
        }

        if (leastThrust is not null && Fits(inverse, thrust, 0, 0, least, most, lowest, thrusts))
        {
            double fits = 0;
            double fails = 1;
            for (int step = 0; step < TorqueScaleSteps; step++)
            {
                double scale = (fits + fails) / 2;
                if (Fits(inverse, thrust, torqueX * scale, torqueY * scale, least, most, lowest, thrusts))
                {
                    fits = scale;
                }
                else
                {
                    fails = scale;
                }
            }

            Fits(inverse, thrust, torqueX * fits, torqueY * fits, least, most, lowest, thrusts);
            return false;
        }

        // No thrust down to the least lets every thrust fit: each thruster gives its share as far as its limits allow.
        double l0 = (inverse[0, 0] * thrust) + (inverse[0, 1] * torqueX) + (inverse[0, 2] * torqueY);
        double l1 = (inverse[1, 0] * thrust) + (inverse[1, 1] * torqueX) + (inverse[1, 2] * torqueY);
        double l2 = (inverse[2, 0] * thrust) + (inverse[2, 1] * torqueX) + (inverse[2, 2] * torqueY);
        for (int i = 0; i < _offsets.Length; i++)
        {
            thrusts[i] = _working[i] ? Math.Clamp(l0 + (l1 * _offsets[i].Y) - (l2 * _offsets[i].X), least, most) : 0;
        }

        return false;
    }

    // Shares out the thrust and torques, lowering the thrust as far as needed for every thrust to fit within the limits;
    // false when no thrust from the lowest to the one asked for lets every thrust fit.
    private bool Fits(double[,] inverse, double thrust, double torqueX, double torqueY, double least, double most, double lowest, double[] thrusts)
    {
        double l0 = (inverse[0, 1] * torqueX) + (inverse[0, 2] * torqueY);
        double l1 = (inverse[1, 1] * torqueX) + (inverse[1, 2] * torqueY);
        double l2 = (inverse[2, 1] * torqueX) + (inverse[2, 2] * torqueY);
        double low = lowest;
        double high = Math.Max(thrust, 0);
        for (int i = 0; i < _offsets.Length; i++)
        {
            if (!_working[i])
            {
                continue;
            }

            Double3 offset = _offsets[i];
            double fromTorque = l0 + (l1 * offset.Y) - (l2 * offset.X);
            double perThrust = inverse[0, 0] + (inverse[1, 0] * offset.Y) - (inverse[2, 0] * offset.X);
            thrusts[i] = fromTorque;
            _perThrust[i] = perThrust;
            if (Math.Abs(perThrust) < 1e-12)
            {
                if (fromTorque < least || fromTorque > most)
                {
                    return false;
                }

                continue;
            }

            double toLeast = (least - fromTorque) / perThrust;
            double toMost = (most - fromTorque) / perThrust;
            (low, high) = (Math.Max(low, Math.Min(toLeast, toMost)), Math.Min(high, Math.Max(toLeast, toMost)));
        }

        if (low > high)
        {
            return false;
        }

        for (int i = 0; i < _offsets.Length; i++)
        {
            if (_working[i])
            {
                thrusts[i] = Math.Clamp(thrusts[i] + (_perThrust[i] * high), least, most);
            }
        }

        return true;
    }

    // The inverse of the working thrusters' weighted normal matrix, mapped back to unweighted thrust and torques; null when
    // the matrix is singular.
    private double[,]? Inverse()
    {
        double scale = 1 / _leverScale;
        double n = 0;
        double sy = 0;
        double sx = 0;
        double syy = 0;
        double sxx = 0;
        double sxy = 0;
        for (int i = 0; i < _offsets.Length; i++)
        {
            if (!_working[i])
            {
                continue;
            }

            double x = _offsets[i].X * scale;
            double y = _offsets[i].Y * scale;
            n++;
            sx += x;
            sy += y;
            sxx += x * x;
            syy += y * y;
            sxy += x * y;
        }

        double regularization = Regularization * (n + sxx + syy);
        double[,] m =
        {
            { n + regularization, sy, -sx },
            { sy, syy + regularization, -sxy },
            { -sx, -sxy, sxx + regularization },
        };
        double c00 = (m[1, 1] * m[2, 2]) - (m[1, 2] * m[2, 1]);
        double c01 = (m[1, 2] * m[2, 0]) - (m[1, 0] * m[2, 2]);
        double c02 = (m[1, 0] * m[2, 1]) - (m[1, 1] * m[2, 0]);
        double determinant = (m[0, 0] * c00) + (m[0, 1] * c01) + (m[0, 2] * c02);
        if (!(Math.Abs(determinant) > LeastDeterminant))
        {
            return null;
        }

        // The weighted solve takes torques divided by the lever scale and gives multipliers of the weighted rows; both
        // scalings fold into the inverse: row and column k of the torque rows carry one scale factor each.
        double[] weight = [1, scale, scale];
        double[,] inverse =
        {
            { c00 / determinant, ((m[0, 2] * m[2, 1]) - (m[0, 1] * m[2, 2])) / determinant, ((m[0, 1] * m[1, 2]) - (m[0, 2] * m[1, 1])) / determinant },
            { c01 / determinant, ((m[0, 0] * m[2, 2]) - (m[0, 2] * m[2, 0])) / determinant, ((m[0, 2] * m[1, 0]) - (m[0, 0] * m[1, 2])) / determinant },
            { c02 / determinant, ((m[0, 1] * m[2, 0]) - (m[0, 0] * m[2, 1])) / determinant, ((m[0, 0] * m[1, 1]) - (m[0, 1] * m[1, 0])) / determinant },
        };
        for (int row = 0; row < 3; row++)
        {
            for (int column = 0; column < 3; column++)
            {
                inverse[row, column] *= weight[row] * weight[column];
            }
        }

        return inverse;
    }
}
