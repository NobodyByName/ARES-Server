namespace Ares.Common.Game.Enemies;

/// <summary>
/// The engine's seeded random stream (Unreal's <c>FRandomStream</c>), bit for bit: a 32-bit linear congruential
/// generator whose fractions are built from the top 23 bits of the seed, with the engine's single-precision maths. The
/// client replays it from a seed the server sends, so both sides must draw the same numbers in the same order.
/// </summary>
/// <param name="seed">The initial seed.</param>
public sealed class RandomStream(int seed)
{
    private const uint Multiplier = 196314165;
    private const uint Increment = 907633515;
    private const uint OneBits = 0x3F800000;
    private const int MantissaShift = 9;

    private uint _seed = unchecked((uint)seed);

    /// <summary>The current seed, as the engine's <c>GetCurrentSeed</c> returns it.</summary>
    public int CurrentSeed => unchecked((int)_seed);

    /// <summary>Advances the stream and returns its new seed.</summary>
    /// <returns>The next raw 32-bit value.</returns>
    public uint GetUnsignedInt()
    {
        MutateSeed();
        return _seed;
    }

    /// <summary>Advances the stream and returns a fraction in [0, 1).</summary>
    /// <returns>The fraction, from the seed's top 23 bits.</returns>
    public float GetFraction()
    {
        MutateSeed();
        return BitConverter.UInt32BitsToSingle(OneBits | (_seed >> MantissaShift)) - 1.0f;
    }

    /// <summary>A fraction in [0, 1); the same draw as <see cref="GetFraction"/>.</summary>
    /// <returns>The fraction.</returns>
    public float FRand() => GetFraction();

    /// <summary>A whole number in [0, <paramref name="count"/>), or 0 without drawing when the count is not positive.</summary>
    /// <param name="count">How many values to choose from.</param>
    /// <returns>The value.</returns>
    public int RandHelper(int count) => count > 0 ? (int)(GetFraction() * count) : 0;

    /// <summary>A whole number in [<paramref name="min"/>, <paramref name="max"/>]; <paramref name="min"/> without drawing when the range is empty.</summary>
    /// <param name="min">The smallest value.</param>
    /// <param name="max">The largest value.</param>
    /// <returns>The value.</returns>
    public int RandRange(int min, int max) => unchecked(min + RandHelper(max - min + 1));

    /// <summary>A number in [<paramref name="min"/>, <paramref name="max"/>), in single precision.</summary>
    /// <param name="min">The lower bound.</param>
    /// <param name="max">The upper bound.</param>
    /// <returns>The value.</returns>
    public float FRandRange(float min, float max) => min + ((max - min) * FRand());

    /// <summary>A number in [<paramref name="min"/>, <paramref name="max"/>), in double precision (the scripts' form).</summary>
    /// <param name="min">The lower bound.</param>
    /// <param name="max">The upper bound.</param>
    /// <returns>The value.</returns>
    public double FRandRange(double min, double max) => min + ((max - min) * FRand());

    private void MutateSeed() => _seed = unchecked((_seed * Multiplier) + Increment);
}
