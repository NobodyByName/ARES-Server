using Ares.Raid.World.Actors;

namespace Ares.Raid.Tests.World;

/// <summary><see cref="RandomStream"/> against sequences worked out from the engine's algorithm.</summary>
public sealed class RandomStreamTests
{
    [Fact]
    public void Each_draw_multiplies_and_offsets_the_seed_modulo_two_to_the_32()
    {
        RandomStream random = new(0);

        Assert.Equal([907633515u, 2641306770u, 4111285669u], [random.GetUnsignedInt(), random.GetUnsignedInt(), random.GetUnsignedInt()]);
    }

    [Fact]
    public void A_negative_seed_starts_from_its_twos_complement_and_wraps()
    {
        RandomStream random = new(-1);

        Assert.Equal(711319350u, random.GetUnsignedInt());
        Assert.Equal(3909775769u, random.GetUnsignedInt());
        Assert.Equal(-385191527, random.CurrentSeed);
    }

    [Fact]
    public void Fractions_come_from_the_seeds_top_23_bits()
    {
        RandomStream random = new(-27626);

        Assert.Equal([0.483404279f, 0.635093212f, 0.884147763f], [random.GetFraction(), random.FRand(), random.GetFraction()]);
        Assert.Equal(-497581117, random.CurrentSeed);
    }

    [Fact]
    public void Ranges_scale_the_fraction_and_truncate_whole_numbers()
    {
        RandomStream whole = new(1621);
        RandomStream single = new(1621);
        RandomStream precise = new(1621);

        Assert.Equal([7, 16, 14, 12, 5], [whole.RandRange(3, 18), whole.RandRange(3, 18), whole.RandRange(3, 18), whole.RandRange(3, 18), whole.RandRange(3, 18)]);
        Assert.Equal([13.0391731f, 18.7134399f], [single.FRandRange(10f, 20f), single.FRandRange(10f, 20f)]);
        Assert.Equal(13.039172887802124, precise.FRandRange(10.0, 20.0));
    }

    [Fact]
    public void An_empty_range_returns_its_minimum_without_drawing()
    {
        RandomStream random = new(5);
        int seed = random.CurrentSeed;

        Assert.Equal(9, random.RandRange(9, 8));
        Assert.Equal(0, random.RandHelper(0));
        Assert.Equal(seed, random.CurrentSeed);
    }
}
