using Ares.Common.Game.Content;
using Ares.Common.Game.Inventory;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Game;

namespace Ares.Common.Tests;

/// <summary>Loading some of the maps of a game data directory, and content that names the ones left out.</summary>
public sealed class MapSelectionTests : IDisposable
{
    // No game data holds it, so nothing is loaded and every extracted map is one of the others.
    private const string NoMap = "NoMap_P";

    private readonly string _directory = Directory.CreateTempSubdirectory("ares-maps-").FullName;

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    [Fact]
    public void A_selection_includes_every_map_or_only_its_own()
    {
        Assert.True(MapSelection.All.Includes(GameNames.Maps.Dam, "TheDam"));
        Assert.True(MapSelection.Only(GameNames.Maps.Dam).Includes(GameNames.Maps.Dam, "TheDam"));
        Assert.False(MapSelection.Only(GameNames.Maps.Dam).Includes(GameNames.Maps.Spaceport, "Spaceport"));
    }

    [Fact]
    public void A_server_that_offers_some_scenarios_includes_only_their_maps()
    {
        Assert.False(MapSelection.Offered([]).Navigation);
        Assert.True(MapSelection.Offered([]).Includes(GameNames.Maps.Dam, null));
        MapSelection offered = MapSelection.Offered(["thedam", "Spaceport"]);
        Assert.True(offered.Includes(GameNames.Maps.Dam, "TheDam"));
        Assert.True(offered.Includes(GameNames.Maps.Spaceport, "Spaceport"));
        Assert.False(offered.Includes(GameNames.Maps.BlueGate, "TheBlueGate"));
        Assert.False(offered.Includes(NoMap, null));
    }

    [RealDataTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_broken_map_stops_only_the_servers_that_offer_it(bool missing)
    {
        // The real data, whose files are linked, but for one table of the Spaceport.
        string broken = Path.Combine(_directory, "maps", GameNames.Maps.Spaceport, "world.json");
        foreach (string file in Directory.EnumerateFiles(RealGameData.Directory!, "*", SearchOption.AllDirectories))
        {
            string link = Path.Combine(_directory, Path.GetRelativePath(RealGameData.Directory!, file));
            Directory.CreateDirectory(Path.GetDirectoryName(link)!);
            if (link != broken)
            {
                File.CreateSymbolicLink(link, file);
            }
            else if (!missing)
            {
                File.WriteAllText(link, "[]");
            }
        }

        GameDataSet data = GameDataSet.Load(_directory, MapSelection.Offered(["TheDam"]));
        Assert.Equal([GameNames.Maps.Dam], data.Maps.Select(map => map.WorldName));
        Assert.Equal(RealGameData.Data.Maps.Select(map => map.WorldName).Except([GameNames.Maps.Dam]), data.LeftOutMaps);
        GameDataException error = Assert.Throws<GameDataException>(() => GameDataSet.Load(_directory, MapSelection.Offered([])));
        Assert.Contains(broken, error.Message, StringComparison.Ordinal);
    }

    [RealDataFact]
    public void Only_the_selected_map_is_loaded_and_the_rest_stay_known()
    {
        GameDataSet dam = GameDataSet.Load(RealGameData.Directory!, MapSelection.Only(GameNames.Maps.Dam) with { Navigation = false });
        Assert.Equal([GameNames.Maps.Dam], dam.Maps.Select(map => map.WorldName));
        Assert.Equal(GameNames.Maps.All.Except([GameNames.Maps.Dam]).Order(StringComparer.Ordinal), dam.OtherMaps.Order(StringComparer.Ordinal));
        Assert.Empty(dam.Map(GameNames.Maps.Dam).AirNavigation.Octrees);
        Assert.Empty(dam.Map(GameNames.Maps.Dam).GroundNavigation.Meshes);
        Assert.NotEmpty(RealGameData.Dam.AirNavigation.Octrees);

        // Data of fewer maps knows the raid maps it lacks, too.
        Assert.Equal(GameNames.Maps.All.Except(RealGameData.Data.Maps.Select(map => map.WorldName)), RealGameData.Data.OtherMaps);
    }

    [RealDataFact]
    public void Content_may_name_what_only_a_map_left_out_has()
    {
        GameDataSet data = GameDataSet.Load(RealGameData.Directory!, MapSelection.Only(NoMap));
        Assert.Empty(data.Maps);
        Assert.Contains(GameNames.Maps.Dam, data.OtherMaps);
        AresContent content = ShippedContent.Value;
        LoadoutDefinitions items = content.ItemDefinitions(data);
        Assert.NotNull(content.LootRules(data, items));
        Assert.NotNull(content.LootSpawn(data));
        Assert.NotNull(content.VisibilityBlockers(data));
        Assert.Empty(content.ArcSpawners(data));
    }
}
