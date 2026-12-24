using Ares.Common.GameData;
using Ares.Raid.World.Enemies.Abilities;

namespace Ares.Raid.Tests.World;

/// <summary>
/// <see cref="ProceduralPattern"/> with a Wasp rifle's settings (0.06 s between shots, no spread, a planned 2 s, no
/// immediate first shot, mixed bursts) against the bursts official Wasps fire for the same calculation data and seed.
/// </summary>
public sealed class ProceduralPatternTests
{
    private const double TimeBetweenShots = 0.06;

    /// <summary>One server tick: official shots and pauses land on the first tick after their delay.</summary>
    private const double Tick = 1.0 / 30;

    private static readonly ArcActivationPattern s_rifle = new(ArcActivationPatternKind.Procedural, 1, TimeBetweenShots, 0, 2.0, false, ArcProceduralBurstType.Mixed);

    /// <summary>
    /// Calculation data, seed, shots fired, shots per burst and the pause before each burst after the first, as official
    /// Wasps fire them. Their shots inside a burst come one tick apart (0.067 s for a 0.06 s delay). Their first shot is
    /// followed by an extra tick or two, and once a single shot by a 0.1 s hiccup, which a pause threshold reads as lone
    /// bursts of one; those are counted with the burst they belong to.
    /// </summary>
    public static TheoryData<byte, short, int, int[], double[]> OfficialPatterns => new()
    {
        { 122, 1621, 25, [16, 9], [0.4] },
        { 166, 28770, 27, [15, 5, 7], [0.233, 0.183] },
        { 5, 11085, 23, [14, 9], [0.2] },
        { 2, -27626, 23, [11, 12], [0.467] },
        { 66, 18319, 30, [9, 13, 8], [0.433, 0.233] },
    };

    [Theory]
    [MemberData(nameof(OfficialPatterns))]
    public void It_fires_the_official_number_of_shots_in_the_official_bursts(byte calculationData, short seed, int shots, int[] perBurst, double[] pauses)
    {
        ProceduralPattern pattern = ProceduralPattern.Generate(s_rifle, new ProceduralActivation(calculationData, seed));

        Assert.Equal(shots, pattern.ActivationCount);
        Assert.Equal(shots + 1, pattern.NumberOfActivations);
        Assert.Equal(perBurst, pattern.ActivationsPerBurst);
        int first = 0;
        for (int i = 0; i < pauses.Length; i++)
        {
            first += perBurst[i];
            Assert.Equal(pauses[i], pattern.Delays[first], Tick);
        }
    }

    [Fact]
    public void A_pattern_cut_short_after_nine_shots_fired_them_all_in_its_first_burst()
    {
        ProceduralPattern pattern = ProceduralPattern.Generate(s_rifle, new ProceduralActivation(84, 27530));

        Assert.Equal([20, 9], pattern.ActivationsPerBurst);
    }

    [Fact]
    public void Shots_inside_a_burst_wait_the_time_between_shots_and_times_add_up_the_delays()
    {
        ProceduralPattern pattern = ProceduralPattern.Generate(s_rifle, new ProceduralActivation(122, 1621));

        Assert.Equal(25, pattern.ActivationTimes.Count);
        Assert.All(pattern.Delays.Where((_, i) => i != 16), delay => Assert.Equal(TimeBetweenShots, delay));
        Assert.Equal(pattern.Delays.Sum(), pattern.ActivationTimes[^1], 1e-12);
    }

    [Fact]
    public void An_immediate_first_shot_adds_one_shot_with_no_delay()
    {
        ArcActivationPattern settings = s_rifle with { AddImmediateInitialBurst = true };

        ProceduralPattern pattern = ProceduralPattern.Generate(settings, new ProceduralActivation(122, 1621));

        Assert.Equal(26, pattern.ActivationCount);
        Assert.Equal(0, pattern.Delays[0]);
        Assert.Equal([16, 10], pattern.ActivationsPerBurst);
    }

    [Fact]
    public void Each_intensity_level_decodes_to_its_share_of_the_highest()
    {
        for (int level = 0; level <= ProceduralActivation.MaxIntensityLevel; level++)
        {
            ProceduralActivation activation = new(ProceduralActivation.EncodeIntensity(level), 0);

            Assert.Equal((double)level / ProceduralActivation.MaxIntensityLevel, activation.Intensity, 1e-12);
        }
    }

    [Fact]
    public void Any_high_bit_adds_the_upper_half_of_the_intensity()
    {
        Assert.Equal(1 - (10.0 / 30), new ProceduralActivation(122, 0).Intensity, 1e-12);
        Assert.Equal(0.5 - (5.0 / 30), new ProceduralActivation(5, 0).Intensity, 1e-12);
    }

    [Fact]
    public void Picked_activations_follow_the_callers_random_source()
    {
        ProceduralActivation first = ProceduralActivation.Pick(new Random(7));
        ProceduralActivation again = ProceduralActivation.Pick(new Random(7));

        Assert.Equal(first, again);
        Assert.InRange(first.Intensity, 0, 1);
    }
}
