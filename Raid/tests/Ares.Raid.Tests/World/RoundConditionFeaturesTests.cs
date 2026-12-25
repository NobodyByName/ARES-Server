using Ares.Raid.World.Players;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Raid.Tests.World;

/// <summary>Unit tests for <see cref="RoundConditionFeatures"/> and the missing map-condition content tag constants.</summary>
public sealed class RoundConditionFeaturesTests
{
    [Fact]
    public void Content_tag_constants_match_gamedata_tags()
    {
        Assert.Equal("RoundConfiguration.CacheThemAll", RoundConfigurationAssets.CacheThemAllContentTag);
        Assert.Equal("RoundConfiguration.ProbeHeist", RoundConfigurationAssets.ProbeHeistContentTag);
        Assert.Equal("RoundConfiguration.HuskusPocus", RoundConfigurationAssets.HuskusPocusContentTag);
        Assert.Equal("RoundConfiguration.BuriedTreasure", RoundConfigurationAssets.BuriedTreasureContentTag);
    }

    [Fact]
    public void Null_and_default_rounds_enable_no_flags()
    {
        RoundConditionFeatures fromNull = RoundConditionFeatures.Of(null);
        RoundConditionFeatures fromDefault = RoundConditionFeatures.Of(Round(
            "Default",
            "RoundConfiguration.Standard",
            "RoundConfiguration.Extraction",
            "RoundConfiguration.Loot.Standard"));

        Assert.Equal(RoundConditionFeatures.None, fromNull);
        Assert.False(fromNull.HasAny);
        Assert.Equal(RoundConditionFeatures.None, fromDefault);
        Assert.False(fromDefault.HasAny);
    }

    [Fact]
    public void Uncovered_caches_sets_only_its_flag()
    {
        RoundConditionFeatures features = RoundConditionFeatures.Of(Round(
            "CacheThemAll",
            RoundConfigurationAssets.CacheThemAllContentTag,
            "RoundConfiguration.Extraction",
            "RoundConfiguration.Loot.Standard"));

        Assert.True(features.UncoveredCaches);
        Assert.False(features.ProspectingProbes);
        Assert.False(features.HuskGraveyard);
        Assert.False(features.Beachcombing);
        Assert.True(features.HasAny);
    }

    [Fact]
    public void Prospecting_probes_sets_only_its_flag()
    {
        RoundConditionFeatures features = RoundConditionFeatures.Of(Round(
            "ProbeHeist",
            RoundConfigurationAssets.ProbeHeistContentTag,
            "RoundConfiguration.Extraction",
            "RoundConfiguration.Loot.Standard"));

        Assert.False(features.UncoveredCaches);
        Assert.True(features.ProspectingProbes);
        Assert.False(features.HuskGraveyard);
        Assert.False(features.Beachcombing);
        Assert.True(features.HasAny);
    }

    [Fact]
    public void Husk_graveyard_sets_only_its_flag()
    {
        RoundConditionFeatures features = RoundConditionFeatures.Of(Round(
            "HuskusPocus",
            RoundConfigurationAssets.HuskusPocusContentTag,
            "RoundConfiguration.Extraction",
            "RoundConfiguration.Loot.Standard"));

        Assert.False(features.UncoveredCaches);
        Assert.False(features.ProspectingProbes);
        Assert.True(features.HuskGraveyard);
        Assert.False(features.Beachcombing);
        Assert.True(features.HasAny);
    }

    [Fact]
    public void Beachcombing_sets_only_its_flag()
    {
        RoundConditionFeatures features = RoundConditionFeatures.Of(Round(
            "BuriedTreasure",
            "RoundConfiguration.Extraction",
            "RoundConfiguration.Standard",
            "RoundConfiguration.Loot.Standard",
            RoundConfigurationAssets.BuriedTreasureContentTag));

        Assert.False(features.UncoveredCaches);
        Assert.False(features.ProspectingProbes);
        Assert.False(features.HuskGraveyard);
        Assert.True(features.Beachcombing);
        Assert.True(features.HasAny);
    }

    [Fact]
    public void Combined_content_query_enables_all_matching_flags()
    {
        RoundConditionFeatures features = RoundConditionFeatures.Of(Round(
            "Combined",
            RoundConfigurationAssets.CacheThemAllContentTag,
            RoundConfigurationAssets.ProbeHeistContentTag,
            RoundConfigurationAssets.HuskusPocusContentTag,
            RoundConfigurationAssets.BuriedTreasureContentTag));

        Assert.True(features.UncoveredCaches);
        Assert.True(features.ProspectingProbes);
        Assert.True(features.HuskGraveyard);
        Assert.True(features.Beachcombing);
        Assert.True(features.HasAny);
    }

    private static RoundConfiguration Round(string name, params string[] tags)
    {
        byte[] tokens = [0, 1, 1, (byte)tags.Length, .. Enumerable.Range(0, tags.Length).Select(i => (byte)i)];
        GameplayTagQuery query = new(tags, tokens);
        return new RoundConfiguration(
            Name: name,
            Package: $"/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_{name}",
            Identifier: $"Online.RoundConfiguration.{name}",
            AssetId: 1,
            FilterPlayerStarts: false,
            ContentQuery: query,
            ContentQueryPvE: query,
            DataLayers: [],
            Tags: []);
    }
}
