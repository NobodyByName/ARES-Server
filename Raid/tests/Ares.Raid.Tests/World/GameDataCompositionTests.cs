using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World;

namespace Ares.Raid.Tests.World;

/// <summary>The game data the Raid loads at startup reaches its world host and every raid.</summary>
public sealed class GameDataCompositionTests
{
    [Fact]
    public void The_world_host_and_the_raid_rules_require_game_data_and_content()
    {
        GameDataSet data = SyntheticGameData.Create();
        Assert.Throws<ArgumentNullException>(() => new RaidGameData(null!, data.Maps[0], ShippedContent.Value));
        Assert.Throws<ArgumentNullException>(() => new RaidGameData(data, null!, ShippedContent.Value));
        Assert.Throws<ArgumentNullException>(() => new RaidGameData(data, data.Maps[0], null!));
        Assert.Throws<ArgumentNullException>(() => new RaidWorlds(null!, () => 1));
    }

    [Fact]
    public void The_world_host_and_its_raids_hold_the_loaded_game_data()
    {
        RaidGameData data = TestGameData.Raid;
        RaidWorlds worlds = new(data, () => 1, random: () => 7);

        worlds.Prepare("a", [1]);

        Assert.Same(data, worlds.GameData);
        Assert.Same(data, worlds.Current!.GameData);
        Assert.Same(TestGameData.Dam, data.Map);
    }
}
