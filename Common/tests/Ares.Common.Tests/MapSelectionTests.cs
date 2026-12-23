using Ares.Common.Game.Content;
using Ares.Common.Game.Inventory;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Game;

namespace Ares.Common.Tests;

/// <summary>Loading some of the maps of a game data directory, and content that names the ones left out.</summary>
public sealed class MapSelectionTests
{
    // No game data holds it, so nothing is loaded and every extracted map is one of the others.
    private const string NoMap = "NoMap_P";

    [Fact]
    public void A_selection_includes_every_map_or_only_its_own()
    {
        Assert.True(MapSelection.All.Includes(GameNames.Maps.Dam));
        Assert.True(MapSelection.WithoutNavigation.Includes(GameNames.Maps.Dam));
        Assert.False(MapSelection.WithoutNavigation.Navigation);
        Assert.True(MapSelection.Only(GameNames.Maps.Dam).Includes(GameNames.Maps.Dam));
        Assert.False(MapSelection.Only(GameNames.Maps.Dam).Includes(GameNames.Maps.Spaceport));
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
