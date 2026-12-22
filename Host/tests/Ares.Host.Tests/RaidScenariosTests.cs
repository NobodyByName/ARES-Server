using System.Text.Json;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Host.Services.Matchmaking;
using Ares.Structs.Game;
using Ares.Structs.Game.World;

namespace Ares.Host.Tests;

/// <summary>The scenarios Host offers, from made-up raid maps.</summary>
public sealed class RaidScenariosTests
{
    [Fact]
    public void The_client_gets_the_dam_as_a_scenario_for_squads_of_three_at_its_location()
    {
        RaidScenarios scenarios = RaidScenarios.Of(SyntheticGameData.Create());

        Assert.Equal(GameNames.Maps.Dam, scenarios.Find("TheDam")?.Map);
        Assert.Equal(
            """{"matchmakingScenarios":[{"name":"TheDam","parameters":{"gameMode":"pioneer","mapName":"TheDam","roundsRequiredToPlay":0,"characterLevelRequiredToPlay":0,"maxSquadSize":3,"featureFlags":{}},"UISettings":{"visible":true,"disabled":false,"active":true,"visiblePeriods":[],"activePeriods":[]},"pioneerSettings":{"mapAssetId":-636184135,"mapConditions":{"isOptIn":false,"conditionSettings":[]}}}]}""",
            JsonSerializer.Serialize(scenarios.Response));
    }

    [Fact]
    public void Every_raid_map_with_data_is_offered_in_table_order_and_no_other()
    {
        RaidMap[] maps =
        [
            new(GameNames.Maps.Spaceport, "/Game/Maps/Spaceport", "Location.Spaceport", "Port", 7),
            new(GameNames.Maps.RivenTides, "/Game/Maps/Riven", "Location.Riven", "Tides", 8),
            new(GameNames.Maps.Dam, "/Game/Maps/Dam", "Location.Dam", "TheDam", 9),
        ];
        GameDataSet data = new SyntheticGameData().With(content => content with
        {
            RaidMaps = [.. maps],
            Maps = [.. content.Maps, content.Maps[0] with { World = content.Maps[0].World with { WorldName = GameNames.Maps.Spaceport } }],
        }).Build();

        RaidScenarios scenarios = RaidScenarios.Of(data);

        Assert.Equal([("Port", GameNames.Maps.Spaceport, 7), ("TheDam", GameNames.Maps.Dam, 9)],
            scenarios.All.Select(scenario => (scenario.Name, scenario.Map, scenario.Menu.GameSettings.MapAssetId)));
        Assert.Null(scenarios.Find("Tides"));
    }
}
