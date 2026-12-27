using Ares.Raid.World;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

public sealed class WorldImportsDedupTests
{
    [Fact]
    public void WithItemClasses_registers_all_item_classes_without_duplicates()
    {
        RaidGameData raid = TestGameData.Raid;

        ReplicationCatalog extended = WorldImports.WithItemClasses(GameReplication.Catalog, raid);

        Assert.All(raid.Items.HealingItems.Values, item => Assert.True(extended.Classes.ContainsKey(item.ItemClass) || extended.ReferenceClasses.ContainsKey(item.ItemClass)));
        Assert.All(raid.Items.Mines.Values, mine => Assert.True(extended.Classes.ContainsKey(mine.ItemClass) || extended.ReferenceClasses.ContainsKey(mine.ItemClass)));
        Assert.All(raid.Data.Items.EmperorBeacons, beacon => Assert.True(extended.Classes.ContainsKey(beacon.ItemClass) || extended.ReferenceClasses.ContainsKey(beacon.ItemClass)));
    }
}
