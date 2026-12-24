using Ares.Raid.World.Actors;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>
/// What the server sends to start a capability's procedural activation pattern; the client builds the same pattern from
/// it with <see cref="ProceduralPattern.Generate"/>.
/// </summary>
/// <param name="CalculationData">
/// The pattern's intensity (see <see cref="Intensity"/>): starting from one half, each unit of bits 0–3 (0 to 15)
/// lowers it by 1/30, and any of bits 4–7 set raises it by one half.
/// </param>
/// <param name="Seed">The seed of the pattern's <see cref="RandomStream"/>.</param>
public readonly record struct ProceduralActivation(byte CalculationData, short Seed)
{
    /// <summary>The highest intensity level <see cref="EncodeIntensity"/> takes (level 0 is intensity 0, this one intensity 1).</summary>
    public const int MaxIntensityLevel = 2 * LowSteps;

    private const int LowSteps = 15;
    private const int LowMask = 0x0F;
    private const int HighMask = 0xF0;
    private const int HighFlag = 0x10;
    private const double LowStepSize = 3.0;
    private const double LowRange = 45.0;
    private const double HighDivisor = 0.025;
    private const double HighRange = 600.0;

    /// <summary>
    /// The pattern's intensity in [0, 1], as the client decodes <see cref="CalculationData"/>: a higher one plans more
    /// activations with shorter pauses between bursts.
    /// </summary>
    public double Intensity
    {
        get
        {
            double low = Math.Clamp((CalculationData & LowMask) * LowStepSize / LowRange, 0.0, 1.0);
            double high = Math.Clamp((CalculationData & HighMask) / HighDivisor / HighRange, 0.0, 1.0);
            return (1.0 - low + high) * 0.5;
        }
    }

    /// <summary>The calculation data whose <see cref="Intensity"/> is <paramref name="level"/> / <see cref="MaxIntensityLevel"/>.</summary>
    /// <param name="level">The intensity level, from 0 to <see cref="MaxIntensityLevel"/>.</param>
    /// <returns>The calculation data.</returns>
    public static byte EncodeIntensity(int level)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(level);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(level, MaxIntensityLevel);
        return level <= LowSteps ? (byte)(LowSteps - level) : (byte)(HighFlag | (MaxIntensityLevel - level));
    }

    /// <summary>A new activation: an intensity level and a seed, each drawn uniformly.</summary>
    /// <param name="random">The source of the draws.</param>
    /// <returns>The activation.</returns>
    public static ProceduralActivation Pick(Random random)
    {
        byte calculationData = EncodeIntensity(random.Next(MaxIntensityLevel + 1));
        short seed = (short)random.Next(short.MinValue, short.MaxValue + 1);
        return new ProceduralActivation(calculationData, seed);
    }
}
