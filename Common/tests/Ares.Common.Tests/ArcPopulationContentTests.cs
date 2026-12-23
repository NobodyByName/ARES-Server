using Ares.Common.Game.Content;
using Ares.Common.Game.Enemies;
using Ares.Common.Testing;
using Ares.Structs.Game;

namespace Ares.Common.Tests;

/// <summary><c>arc-population.json</c> in a content folder, and the settings it holds.</summary>
public sealed class ArcPopulationContentTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-arc-population-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void The_shipped_settings_fill_raids_and_give_every_profile_a_usable_range()
    {
        Assert.Contains(AresContent.ArcPopulationFile, AresContent.FileNames);
        ArcPopulationSettings settings = ShippedContent.Value.ArcPopulation;
        Assert.True(settings.Enabled);
        Assert.Equal(new ArcSpawnBudget(1020, 60, 0.9, 10, 20), settings.Budget);
        Assert.Equal(settings.Budget, settings.For(GameNames.Maps.Dam).Budget);
        Assert.Equal(settings.Budget with { Max = 1101 }, settings.For(GameNames.Maps.PendolaPass).Budget);
        Assert.Equal(new ArcSpawnPhases(720, 90, 480), settings.Phases);
        Assert.Equal(new ArcSpawnActivation(2, 10, 400, 0.5, 500), settings.Activation);
        Assert.Equal(new ArcSpawnArrival(5, 400, 200), settings.Arrival);
        Assert.All(settings.Profiles.Values.OfType<ArcSpawnerProfile>(), profile => Assert.InRange(profile.SpawnDistance, profile.MinDistanceToPlayer, profile.DespawnDistance));
        // A Frigate brings its own ARCs: its spawners never spawn by themselves.
        Assert.Equal(["FrigateStaticSpawner"], settings.Profiles.Where(entry => entry.Value is null).Select(entry => entry.Key));
    }

    [Theory]
    [InlineData("BP_StaticSpawner_GroundSmall")]
    [InlineData("BP_StaticSpawner_GroundSmall_NoRespawn")]
    [InlineData("BP_StaticSpawner_GroundLarge_Interior")]
    [InlineData("BP_SplineStaticSpawner_GroundLarge_Interior")]
    public void Indoor_ground_ARCs_do_not_come_back(string spawnerClass)
    {
        ArcSpawnerProfile profile = ShippedContent.Value.ArcPopulation.Profiles[spawnerClass]!;
        Assert.Equal((null, null, null), (profile.AirStrike, profile.Sneak, profile.RestockSeconds));
    }

    [Fact]
    public void Flying_ARCs_come_back_as_a_group_or_one_by_one()
    {
        ArcSpawnerProfile profile = ShippedContent.Value.ArcPopulation.Profiles["BP_SplineStaticSpawner_AirSmall"]!;
        Assert.Equal(new ArcAirStrikeRespawn(150, 5000, 0.1, 1), profile.AirStrike);
        Assert.Equal(new ArcSneakRespawn(240, 8000, 60000, 10), profile.Sneak);
        Assert.Equal(ArcFirstSpawn.Group, profile.FirstSpawn);
    }

    [Theory]
    [InlineData("\"max\": 1020", "\"max\": -1", "budget")]
    [InlineData("\"FrozenTrail_01_P\": 1.08", "\"FrozenTrail_01_P\": 0", "mapFactors")]
    [InlineData("\"FrozenTrail_01_P\": 1.08", "\"FrozenTrail\": 1.08", "mapFactors")]
    [InlineData("\"tightShare\": 0.9", "\"tightShare\": 1.1", "budget")]
    [InlineData("\"spawnsPerSecond\": 10", "\"spawnsPerSecond\": 0", "budget")]
    [InlineData("\"delayedWaveSeconds\": 90", "\"delayedWaveSeconds\": -90", "phases")]
    [InlineData("\"spawnersPerTick\": 2", "\"spawnersPerTick\": 0", "activation")]
    [InlineData("\"spacing\": 200", "\"spacing\": -1", "arrival")]
    [InlineData("\"minDistanceToPlayer\": 4000", "\"minDistanceToPlayer\": 80000", "minDistanceToPlayer")]
    [InlineData("\"despawnDistance\": 160000", "\"despawnDistance\": 100", "despawnDistance")]
    [InlineData("\"firstSpawn\": \"group\"", "\"firstSpawn\": \"later\"", "firstSpawn")]
    [InlineData("\"airStrike\": null", "\"airStrike\": { \"seconds\": 1, \"distance\": 0, \"memberMinSeconds\": 2, \"memberMaxSeconds\": 1 }", "airStrike")]
    [InlineData("\"retrySeconds\": 10", "\"retrySeconds\": 0", "sneak")]
    [InlineData("\"restockSeconds\": 900", "\"restockSeconds\": -1", "restockSeconds")]
    [InlineData("\"routeSpeed\": 500", "\"routeSpeed\": 500, \"extra\": 1", "")]
    public void Settings_out_of_range_or_incomplete_are_refused(string find, string replacement, string message)
    {
        ArcPopulationTextIsRefused(find, replacement, message);
    }

    [Fact]
    public void A_first_group_that_arrives_by_air_strike_needs_an_air_strike()
    {
        ArcPopulationTextIsRefused("\"airStrike\": { \"seconds\": 9999, \"distance\": 3000, \"memberMinSeconds\": 0, \"memberMaxSeconds\": 0 }", "\"airStrike\": null",
            "needs an airStrike");
    }

    private void ArcPopulationTextIsRefused(string find, string replacement, string message)
    {
        ShippedContent.CopyTo(_directory);
        string path = Path.Combine(_directory, AresContent.ArcPopulationFile);
        string text = File.ReadAllText(path);
        Assert.Contains(find, text, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace(find, replacement, StringComparison.Ordinal));

        AresContentException error = Assert.Throws<AresContentException>(() => AresContent.Load(_directory));
        Assert.Contains(AresContent.ArcPopulationFile, error.Message, StringComparison.Ordinal);
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }
}
