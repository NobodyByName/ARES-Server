namespace Ares.Structs.Game.Movement;

/// <summary>The value of a curve of weighted cubic keys between its keys (<c>FRichCurve::Eval</c> with weighted tangents).</summary>
public static class WeightedCurve
{
    /// <summary>Halvings that find where on a segment a time is.</summary>
    private const int Iterations = 40;

    /// <summary>The curve's value at <paramref name="time"/>: the first key's value before it, the last key's from it on.</summary>
    /// <param name="keys">The curve's keys, at least one, in increasing time.</param>
    /// <param name="time">Where to read it.</param>
    /// <returns>The value.</returns>
    public static double Evaluate(IReadOnlyList<WeightedCurveKey> keys, double time)
    {
        ArgumentNullException.ThrowIfNull(keys);
        if (time <= keys[0].Time)
        {
            return keys[0].Value;
        }

        for (int index = 1; index < keys.Count; index++)
        {
            if (time < keys[index].Time)
            {
                return Between(keys[index - 1], keys[index], time);
            }
        }

        return keys[^1].Value;
    }

    private static double Between(WeightedCurveKey start, WeightedCurveKey end, double time)
    {
        double leave = Math.Atan(start.LeaveTangent);
        double arrive = Math.Atan(end.ArriveTangent);
        double x1 = start.Time + (Math.Cos(leave) * start.LeaveWeight);
        double y1 = start.Value + (Math.Sin(leave) * start.LeaveWeight);
        double x2 = end.Time - (Math.Cos(arrive) * end.ArriveWeight);
        double y2 = end.Value - (Math.Sin(arrive) * end.ArriveWeight);
        double low = 0;
        double high = 1;
        for (int iteration = 0; iteration < Iterations; iteration++)
        {
            double middle = (low + high) / 2;
            if (Bezier(start.Time, x1, x2, end.Time, middle) < time)
            {
                low = middle;
            }
            else
            {
                high = middle;
            }
        }

        return Bezier(start.Value, y1, y2, end.Value, (low + high) / 2);
    }

    private static double Bezier(double first, double second, double third, double fourth, double amount)
    {
        double inverse = 1 - amount;
        return (inverse * inverse * inverse * first) + (3 * inverse * inverse * amount * second)
            + (3 * inverse * amount * amount * third) + (amount * amount * amount * fourth);
    }
}
