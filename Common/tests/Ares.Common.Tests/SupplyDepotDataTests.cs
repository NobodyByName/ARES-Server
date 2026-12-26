using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Game;
using Ares.Structs.Game.World;

namespace Ares.Common.Tests;

/// <summary>The supply depots in the real game data.</summary>
public sealed class SupplyDepotDataTests
{
    [Fact]
    public void Four_maps_have_depots_that_take_field_crates()
    {
        MapData[] maps = [.. RealGameData.Require().Maps.Where(map => map.SupplyDepots is not null).OrderByDescending(map => map.SupplyDepots!.Placed.Length)];
        Assert.SkipWhen(maps.Length == 0, "the game data is older than the supply depots");

        Assert.Equal(
            [(GameNames.Maps.Dam, 6), (GameNames.Maps.Spaceport, 5), (GameNames.Maps.BuriedCity, 3), (GameNames.Maps.RivenTides, 1)],
            maps.Select(map => (map.WorldName, map.SupplyDepots!.Placed.Length)));
        Assert.All(maps, map =>
        {
            SupplyDepots depots = map.SupplyDepots!;
            Assert.Equal((SupplyDepotClasses.LootType, SupplyDepotClasses.DefaultReopenDelay), (depots.Container.LootType, depots.ReopenSeconds));
            Assert.InRange(depots.HatchSeconds, 0.5, 10);
            Assert.NotEmpty(depots.Deliveries);
            HashSet<string> levels = [map.MapPackage, .. map.StreamingCells];
            Assert.All(depots.Placed, depot =>
            {
                Assert.Contains(depot.Cell, levels);
                Assert.Equal(["Carryable.ColonyFieldCrate"], depot.Hatch.Accepts);
            });
        });
    }
}
