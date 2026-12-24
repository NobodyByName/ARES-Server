using Ares.Common.GameData;
using Ares.Raid.World.Actors;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>
/// A capability's procedural activation pattern: when it activates (fires, for a weapon) after the pattern starts, in
/// bursts. Built from the capability's <see cref="ArcActivationPattern"/> and a <see cref="ProceduralActivation"/>
/// exactly as the client builds it, so both sides agree on every activation.
/// </summary>
/// <remarks>
/// Activation <c>i</c> comes once more than <c>Delays[i]</c> seconds have passed since the previous one (since the start
/// of the pattern for the first). The pattern ends after the last delay's activation.
/// </remarks>
/// <param name="NumberOfActivations">The number of activations the pattern was planned with.</param>
/// <param name="Bursts">The planned activations per burst, in order (summing to <paramref name="NumberOfActivations"/>).</param>
/// <param name="Delays">The delay before each activation, in seconds; a burst's first one includes the pause before it.</param>
public sealed record ProceduralPattern(int NumberOfActivations, IReadOnlyList<byte> Bursts, IReadOnlyList<double> Delays)
{
    private const float MixedDurationScale = 0.74f;
    private const float ShortDurationScale = 0.71f;
    private const float LongDurationScale = 0.83f;
    private const double MinLengthScale = 0.6;
    private const double MaxLengthScale = 1.2;
    private const double LengthScaleSpread = 0.2;
    private const int MinBurstFloor = 3;
    private const float MixedMinBurst = 0.15f;
    private const float MixedMaxBurst = 0.7f;
    private const float ShortMinBurst = 0.15f;
    private const float ShortMaxBurst = 0.35f;
    private const float LongMinBurst = 0.2f;
    private const float LongMaxBurst = 0.8f;
    private const int MaxBurst = byte.MaxValue;
    private const float DelayMargin = 1e-4f;
    private const float NoSpread = 1e-8f;
    private const double MinPauseScale = 0.8;
    private const double MaxPauseScale = 1.25;
    private const double LengthScaleRange = 0.8;
    private const double MinPauseDelays = 3.0;
    private const double MaxPauseDelays = 9.0;

    /// <summary>How many times the capability activates: once per delay.</summary>
    public int ActivationCount => Delays.Count;

    /// <summary>When each activation comes, in seconds after the pattern starts, if each one comes right after its delay.</summary>
    public IReadOnlyList<double> ActivationTimes
    {
        get
        {
            double[] times = new double[Delays.Count];
            double time = 0;
            for (int i = 0; i < times.Length; i++)
            {
                time += Delays[i];
                times[i] = time;
            }

            return times;
        }
    }

    /// <summary>
    /// How many activations come in each burst, in order. Each planned burst but the last ends with a pause, which lies in
    /// the delay before its last activation: that activation opens the next burst, so the first burst activates once less
    /// than planned (and the last once more when the first activation is immediate).
    /// </summary>
    public IReadOnlyList<int> ActivationsPerBurst
    {
        get
        {
            int[] counts = new int[Bursts.Count];
            int start = 0;
            int pause = -1;
            for (int i = 0; i < Bursts.Count - 1; i++)
            {
                pause += Bursts[i];
                counts[i] = pause - start;
                start = pause;
            }

            if (counts.Length > 0)
            {
                counts[^1] = Delays.Count - start;
            }

            return counts;
        }
    }

    /// <summary>Builds the pattern the client builds for <paramref name="activation"/>.</summary>
    /// <param name="settings">The capability's activation pattern, of the kind <see cref="ArcActivationPatternKind.Procedural"/>.</param>
    /// <param name="activation">The calculation data and seed the server sends.</param>
    /// <returns>The pattern.</returns>
    public static ProceduralPattern Generate(ArcActivationPattern settings, ProceduralActivation activation)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(settings.TimeBetweenActivations);
        RandomStream random = new(activation.Seed);
        double durationScale = settings.BurstType switch
        {
            ArcProceduralBurstType.Short => ShortDurationScale,
            ArcProceduralBurstType.Long => LongDurationScale,
            _ => MixedDurationScale,
        };
        double duration = settings.DesiredPatternDuration * durationScale;
        double lengthScale = Lerp(MinLengthScale, MaxLengthScale, activation.Intensity) + random.FRandRange(0.0, LengthScaleSpread);
        int count = Math.Max(RoundToInt(duration * lengthScale / settings.TimeBetweenActivations), 1);
        (int minBurst, int maxBurst) = settings.BurstType switch
        {
            ArcProceduralBurstType.Short => (Math.Max(RoundToInt(count * ShortMinBurst), MinBurstFloor), RoundToInt(count * ShortMaxBurst)),
            ArcProceduralBurstType.Long => (Math.Max(RoundToInt(count * LongMinBurst), MinBurstFloor), RoundToInt(count * LongMaxBurst)),
            _ => (Math.Max(RoundToInt(count * MixedMinBurst), MinBurstFloor), RoundToInt(count * MixedMaxBurst)),
        };

        List<byte> bursts = [];
        int planned = 0;
        while (planned < count)
        {
            int burst = unchecked((byte)random.RandRange(minBurst, Math.Min(count - planned, maxBurst)));
            if (count - (burst + planned) < minBurst)
            {
                burst = unchecked((byte)Math.Min(count - planned, MaxBurst));
            }

            if (burst == 0)
            {
                throw new ArgumentException($"A pattern of {count} activations does not fit bursts of at most {MaxBurst}.", nameof(settings));
            }

            bursts.Add((byte)burst);
            planned += burst;
        }

        int delayCount = settings.AddImmediateInitialBurst ? count : count - 1;
        double[] delays = new double[delayCount];
        for (int i = 0; i < delayCount; i++)
        {
            if (settings.AddImmediateInitialBurst && i == 0)
            {
                continue;
            }

            double delay = settings.TimeBetweenActivations;
            double spread = Math.Min(settings.TimeBetweenActivationsRandomness, Math.Max(delay - DelayMargin, 0.0));
            delays[i] = spread <= NoSpread ? delay : random.FRandRange(delay - spread, delay + spread);
        }

        double pauseScale = Lerp(MinPauseScale, MaxPauseScale, 1.0 - ((lengthScale - MinLengthScale) / LengthScaleRange));
        int pause = -1;
        for (int i = 0; i < bursts.Count - 1; i++)
        {
            pause += bursts[i];
            delays[pause] *= random.FRandRange(MinPauseDelays, MaxPauseDelays) * pauseScale;
        }

        return new ProceduralPattern(count, bursts, delays);
    }

    private static double Lerp(double from, double to, double alpha) => from + (alpha * (to - from));

    private static int RoundToInt(double value) => (int)Math.Floor(value + 0.5);

    private static int RoundToInt(float value) => (int)MathF.Floor(value + 0.5f);
}
