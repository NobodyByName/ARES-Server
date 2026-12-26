using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Game;
using Ares.Structs.Game.World;

namespace Ares.Common.Tests;

/// <summary>The flocks of birds in the real game data.</summary>
public sealed class BirdFlockDataTests
{
    [Fact]
    public void Five_maps_have_birds()
    {
        MapData[] maps = [.. RealGameData.Require().Maps.Where(map => !map.BirdFlocks.IsEmpty).OrderByDescending(map => map.BirdFlocks.Length)];
        Assert.SkipWhen(maps.Length == 0, "the game data is older than the flocks of birds");

        Assert.Equal(
            [(GameNames.Maps.BuriedCity, 53), (GameNames.Maps.Spaceport, 24), (GameNames.Maps.BlueGate, 16), (GameNames.Maps.Dam, 13), (GameNames.Maps.RivenTides, 11)],
            maps.Select(map => (map.WorldName, map.BirdFlocks.Length)));
        Assert.All(maps, map =>
        {
            HashSet<string> levels = [map.MapPackage, .. map.StreamingCells];
            Assert.All(map.BirdFlocks, flock =>
            {
                Assert.Contains(flock.Cell, levels);
                Assert.InRange(flock.TriggerRadius, 100, 10_000);
            });
            Assert.Equal(map.BirdFlocks.Length, map.BirdFlocks.Select(flock => (flock.Cell, flock.Actor)).Distinct().Count());
        });
    }

    [Fact]
    public void Buried_City_has_more_of_them_in_Bird_City()
    {
        MapData map = RealGameData.Require().Maps.Single(candidate => candidate.WorldName == GameNames.Maps.BuriedCity);
        Assert.SkipWhen(map.BirdFlocks.IsEmpty, "the game data is older than the flocks of birds");
        DataLayer layer = Assert.Single(map.DataLayers, candidate => candidate.Asset.EndsWith("RoundConfiguration_BirdCity", StringComparison.Ordinal));
        Assert.Equal(DataLayerRuntimeState.Unloaded, layer.InitialRuntimeState);
        Assert.Equal(35, map.BirdFlocks.Count(flock => flock.DataLayer == layer.Name));
    }
}
