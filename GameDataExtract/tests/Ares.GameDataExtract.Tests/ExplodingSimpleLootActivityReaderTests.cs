using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.World;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Tests;

/// <summary>Reading <c>AExplodingSimpleLootActivity</c> defaults for Uncovered Caches.</summary>
public sealed class ExplodingSimpleLootActivityReaderTests
{
    [Fact]
    public void Blueprints_include_standard_and_frozen_trail_caches()
    {
        Assert.Equal(
            ["BP_RaiderCacheSelfDestruct_WA", "BP_RaiderCacheSelfDestructFrozenTrail_WA"],
            ExplodingSimpleLootActivityClasses.Blueprints);
    }

    [Fact]
    public void Reads_explosion_interval_and_safezone_radius_from_bag()
    {
        PropertyBag bag = UntypedBag.Of(new Dictionary<string, object>
        {
            [ExplodingSimpleLootActivityClasses.ExplosionTimeInterval] = UntypedBag.Of(new Dictionary<string, object>
            {
                [ExplodingSimpleLootActivityClasses.Min] = 780f,
                [ExplodingSimpleLootActivityClasses.Max] = 1500f,
            }),
            [ExplodingSimpleLootActivityClasses.ExplosionSafezoneRadius] = 200.0,
        });

        ExplodingSimpleLootActivityDefaults defaults = ExplodingSimpleLootActivityReader.Read(bag, "BP_RaiderCacheSelfDestruct_WA");

        Assert.Equal(780.0, defaults.ExplosionTimeMin);
        Assert.Equal(1500.0, defaults.ExplosionTimeMax);
        Assert.Equal(200.0, defaults.ExplosionSafezoneRadius);
    }

    [Theory]
    [InlineData(0f, 1500f, 200.0)]
    [InlineData(-5f, 1500f, 200.0)]
    [InlineData(1600f, 1500f, 200.0)]
    [InlineData(780f, 1500f, -1.0)]
    public void Rejects_invalid_interval_or_safezone(float min, float max, double safezone)
    {
        PropertyBag bag = UntypedBag.Of(new Dictionary<string, object>
        {
            [ExplodingSimpleLootActivityClasses.ExplosionTimeInterval] = UntypedBag.Of(new Dictionary<string, object>
            {
                [ExplodingSimpleLootActivityClasses.Min] = min,
                [ExplodingSimpleLootActivityClasses.Max] = max,
            }),
            [ExplodingSimpleLootActivityClasses.ExplosionSafezoneRadius] = safezone,
        });

        Assert.Throws<InvalidDataException>(() => ExplodingSimpleLootActivityReader.Read(bag, "invalid"));
    }

    [Fact]
    public void Rejects_missing_explosion_interval()
    {
        PropertyBag bag = UntypedBag.Of(new Dictionary<string, object>
        {
            [ExplodingSimpleLootActivityClasses.ExplosionSafezoneRadius] = 200.0,
        });

        Assert.Throws<InvalidDataException>(() => ExplodingSimpleLootActivityReader.Read(bag, "missing"));
    }
}
