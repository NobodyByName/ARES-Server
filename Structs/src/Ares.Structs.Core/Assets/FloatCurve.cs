namespace Ares.Structs.Core.Assets;

/// <summary>The value of a float curve between its keys (<c>FRichCurve::Eval</c> without weighted tangents).</summary>
public static class FloatCurve
{
    /// <summary>
    /// A float curve's value at <paramref name="time"/>: the first key's value before it, the last key's after it, else
    /// as the earlier key of the segment interpolates; <paramref name="fallback"/> without keys.
    /// </summary>
    /// <param name="keys">The curve's keys, in increasing time.</param>
    /// <param name="time">Where to read it.</param>
    /// <param name="fallback">The value of a curve without keys.</param>
    /// <returns>The value.</returns>
    public static double Evaluate(IReadOnlyList<FloatCurveKey> keys, double time, double fallback)
    {
        ArgumentNullException.ThrowIfNull(keys);
        if (keys.Count == 0 || double.IsNaN(time))
        {
            return fallback;
        }

        if (time <= keys[0].Time)
        {
            return keys[0].Value;
        }

        if (time >= keys[^1].Time)
        {
            return keys[^1].Value;
        }

        int next = 1;
        while (keys[next].Time <= time)
        {
            next++;
        }

        FloatCurveKey from = keys[next - 1];
        FloatCurveKey to = keys[next];
        double span = to.Time - from.Time;
        double alpha = (time - from.Time) / span;
        return from.Interpolation switch
        {
            CurveInterpolation.Linear => from.Value + ((to.Value - from.Value) * alpha),
            CurveInterpolation.Cubic => Bezier(from.Value, from.Value + (from.LeaveTangent * span / 3), to.Value - (to.ArriveTangent * span / 3), to.Value, alpha),
            _ => from.Value,
        };
    }

    private static double Bezier(double p0, double p1, double p2, double p3, double alpha)
    {
        double inverse = 1 - alpha;
        return (inverse * inverse * inverse * p0) + (3 * inverse * inverse * alpha * p1) + (3 * inverse * alpha * alpha * p2) + (alpha * alpha * alpha * p3);
    }
}
