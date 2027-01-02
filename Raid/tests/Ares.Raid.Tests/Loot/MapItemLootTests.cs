using Ares.Common.Game.Loot;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Structs.Game;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.Loot;

/// <summary>Items that belong to one map, such as the Insulation Roll of Pendola Pass.</summary>
public sealed class MapItemLootTests
{
    private const string OfMaps = "Item.Drop.Category.Map";

    [RealDataFact]
    public void The_items_of_a_map_drop_there_and_nowhere_else()
    {
        GameDataSet data = RealGameData.Require();
        string[] items = [.. data.Items.All.Where(item => item.DropTags.Any(tag => LootTags.IsTagOrBelow(tag, OfMaps + ".FrozenTrail"))).Select(item => item.TechnicalName).Order(StringComparer.Ordinal)];
        Assert.Contains("DA_Item_Salvage_FrozenTrailMat3", items);

        RaidGameData pass = RealMaps.Game(GameNames.Maps.PendolaPass);
        Assert.Equal([], items.Except(InContainers(pass)));
        Assert.Equal([], items.Except(Loose(pass)));
        Assert.Equal([], items.Intersect(InContainers(TestGameData.Raid).Concat(Loose(TestGameData.Raid))));
    }

    [Theory]
    [InlineData(OfMaps, "FrozenTrail", true)]
    [InlineData(OfMaps, "TheDam", false)]
    [InlineData(OfMaps, null, false)]
    [InlineData(OfMaps + ".FrozenTrail", "FrozenTrail", false)]
    public void Only_the_raids_own_map_keeps_an_item_from_being_excluded_by_the_tag_of_all_maps(string excluded, string? map, bool drops)
    {
        ItemDefinition item = TestGameData.RubberDuck with { DropTags = [OfMaps + ".FrozenTrail"] };
        LootContentSettings settings = ShippedContent.Value.LootContents(TestGameData.Data) with { ExcludedDropTags = [excluded], Map = map };
        Assert.Equal(drops, settings.MayDrop(item));
        // Door keys are named after maps too: an operator who takes them out gets none.
        Assert.False((settings with { ExcludedDropTags = ["Item.Drop.Type.Salvage"] }).MayDrop(item with { DropTags = [$"Item.Drop.Type.Salvage.Key.{map ?? "TheDam"}"] }));
        Assert.True(settings.MayDrop(item with { DropTags = ["Item.Drop.Tier.High"] }));
    }

    // What the containers, and what the loose item sockets of a raid's map can hold.
    private static IEnumerable<string> InContainers(RaidGameData raid) =>
        raid.Map.LootSockets.Select(socket => socket.ContainerTag).Distinct(StringComparer.OrdinalIgnoreCase).SelectMany(raid.LootRolls.Candidates).Select(item => item.TechnicalName);

    private static IEnumerable<string> Loose(RaidGameData raid) =>
        raid.Map.LooseItemSockets.Select(socket => socket.Tag).Distinct(StringComparer.OrdinalIgnoreCase).SelectMany(raid.LooseRolls.TableItems).Select(item => item.TechnicalName);
}
