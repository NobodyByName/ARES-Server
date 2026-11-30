namespace Ares.Structs.Game.Pendulum;

/// <summary>
/// A real number quantized onto an unsigned field: <see cref="Bits"/> bits spread evenly from <see cref="Minimum"/>
/// (0) to <see cref="Maximum"/> (2^Bits - 1): quantized = round((value - Minimum) * <see cref="Scale"/>).
/// </summary>
/// <param name="Minimum">Value of quantized 0.</param>
/// <param name="Maximum">Value of the highest quantized value.</param>
/// <param name="Bits">Number of bits (1 to 32).</param>
public sealed record PendulumRange(double Minimum, double Maximum, int Bits)
{
    /// <summary>The highest quantized value, 2^Bits - 1.</summary>
    public ulong Highest => Bits is >= 1 and <= 32 ? (1UL << Bits) - 1 : throw new InvalidOperationException("A range has 1 to 32 bits");

    /// <summary>Quantized steps per unit: (2^Bits - 1) / (Maximum - Minimum).</summary>
    public double Scale => Highest / (Maximum - Minimum);

    /// <summary>The quantized value nearest to a value, which is clamped to the range first.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The quantized value, 0 to <see cref="Highest"/>.</returns>
    /// <exception cref="ArgumentException">The value is not a number.</exception>
    public ulong Quantize(double value)
    {
        if (double.IsNaN(value))
        {
            throw new ArgumentException("A quantized value must be a number", nameof(value));
        }

        double steps = Math.Round((Math.Clamp(value, Minimum, Maximum) - Minimum) * Scale, MidpointRounding.AwayFromZero);
        return Math.Min((ulong)steps, Highest);
    }

    /// <summary>The value a quantized value stands for.</summary>
    /// <param name="quantized">The quantized value; values above <see cref="Highest"/> read as the highest.</param>
    /// <returns>The value.</returns>
    public double Value(ulong quantized) => Minimum + (Math.Min(quantized, Highest) / Scale);
}
