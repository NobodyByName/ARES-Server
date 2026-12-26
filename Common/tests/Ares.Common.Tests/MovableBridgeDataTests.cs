using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Game;
using Ares.Structs.Game.World;

namespace Ares.Common.Tests;

/// <summary>The bridges that move in the real game data.</summary>
public sealed class MovableBridgeDataTests
{
    [Fact]
    public void The_bridges_of_the_dam_and_of_stella_montis_start_upright_and_have_their_levers()
    {
        MapData[] maps = [.. RealGameData.Require().Maps.Where(map => !map.Bridges.IsEmpty)];
        Assert.SkipWhen(maps.Length == 0, "the game data is older than the bridges");

        Assert.Equal([GameNames.Maps.StellaMontis, GameNames.Maps.Dam], maps.Select(map => map.WorldName).Order(StringComparer.Ordinal));
        Assert.Equal([(3, 3, 5), (4, 8, 8)], maps.OrderBy(map => map.WorldName, StringComparer.Ordinal)
            .Select(map => (map.Bridges.Length, map.Bridges.Sum(group => group.Bridges.Length), map.Bridges.Sum(group => group.Levers.Length))));
        Assert.All(maps, map =>
        {
            HashSet<string> levels = [map.MapPackage, .. map.StreamingCells];
            Assert.All(map.Bridges, group =>
            {
                Assert.Equal((null, true, 12.0), (group.DataLayer, group.StartsRaised, group.MoveSeconds));
                Assert.All(group.Bridges, bridge => Assert.Contains(bridge.Cell, levels));
                Assert.All(group.Levers, lever =>
                {
                    Assert.Contains(lever.Cell, levels);
                    Assert.Equal((StandardInteractionType.Hold, 0.0, 0.5), (lever.Interaction.Type, lever.Interaction.HoldSeconds, lever.Interaction.AlignmentSeconds));
                    Assert.Empty(lever.RequiredItems);
                });
            });
        });
    }
}
