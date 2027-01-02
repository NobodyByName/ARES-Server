using Ares.Common.Game.Loot;
using Ares.Raid.World.Loot;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.Loot;

public sealed class DoorKeyLootTests
{
    private const string ResidentialTag = "Socket.LootContainer.Residential.Drawer";
    private const string FridgeTag = "Socket.LootContainer.Residential.Refrigerator_01";
    private const string CommercialTag = "Socket.LootContainer.Commercial.GvtDesk.Drawer";
    private const string LooseTableTag = "Socket.Loot.Table";
    private const string LooseNatureTag = "Socket.Loot.Nature.Cactus";
    private const string ContainerClass = "/Game/Synthetic/Container.Container_C";

    [Fact]
    public void Map_key_tag_extracts_map_name_from_location_tag_or_plain_name()
    {
        LootKeys keys = new("Item.Drop.Type.Salvage.Key", 0.015, 0.01);

        Assert.Equal("Item.Drop.Type.Salvage.Key.TheDam", LootContentRolls.MapKeyTag(keys, "GameMode.Location.TheDam"));
        Assert.Equal("Item.Drop.Type.Salvage.Key.BuriedCity", LootContentRolls.MapKeyTag(keys, "BuriedCity"));
        Assert.Null(LootContentRolls.MapKeyTag(null, "TheDam"));
        Assert.Null(LootContentRolls.MapKeyTag(keys, string.Empty));
    }

    [Fact]
    public void Containers_and_loose_spots_match_only_allowed_keys_of_the_raids_own_map()
    {
        LootContentRolls containerRolls = TestGameData.Raid.LootRolls;
        LooseItemRolls looseRolls = TestGameData.Raid.LooseRolls;

        IReadOnlyList<ItemDefinition> damKeys = containerRolls.KeysFor(ResidentialTag, "GameMode.Location.TheDam");
        IReadOnlyList<ItemDefinition> cityKeys = containerRolls.KeysFor(ResidentialTag, "GameMode.Location.BuriedCity");
        IReadOnlyList<ItemDefinition> spaceportKeys = containerRolls.KeysFor(ResidentialTag, "GameMode.Location.Spaceport");
        IReadOnlyList<ItemDefinition> rivenKeys = containerRolls.KeysFor(ResidentialTag, "GameMode.Location.RivenTides");

        Assert.NotEmpty(damKeys);
        Assert.NotEmpty(cityKeys);
        Assert.NotEmpty(spaceportKeys);
        Assert.NotEmpty(rivenKeys);

        Assert.All(damKeys, key => Assert.Contains(key.DropTags, tag => LootTags.IsTagOrBelow(tag, "Item.Drop.Type.Salvage.Key.TheDam")));
        Assert.All(cityKeys, key => Assert.Contains(key.DropTags, tag => LootTags.IsTagOrBelow(tag, "Item.Drop.Type.Salvage.Key.BuriedCity")));
        Assert.All(spaceportKeys, key => Assert.Contains(key.DropTags, tag => LootTags.IsTagOrBelow(tag, "Item.Drop.Type.Salvage.Key.Spaceport")));
        Assert.All(rivenKeys, key => Assert.Contains(key.DropTags, tag => LootTags.IsTagOrBelow(tag, "Item.Drop.Type.Salvage.Key.RivenTides")));

        // Keys are excluded from fridges and nature loose spots, and keys without lootPlacements never appear.
        Assert.Empty(containerRolls.KeysFor(FridgeTag, "GameMode.Location.TheDam"));
        Assert.NotEmpty(looseRolls.KeysFor(LooseTableTag, "GameMode.Location.TheDam"));
        Assert.Empty(looseRolls.KeysFor(LooseNatureTag, "GameMode.Location.TheDam"));
        Assert.Empty(containerRolls.KeysFor(ResidentialTag, "GameMode.Location.TheBlueGate"));
        Assert.Empty(containerRolls.KeysFor(ResidentialTag, "GameMode.Location.MountainCompound"));
        Assert.Empty(containerRolls.KeysFor(ResidentialTag, "GameMode.Location.PatrolCar"));

        // Commercial desks allow keys on their own map.
        Assert.NotEmpty(containerRolls.KeysFor(CommercialTag, "GameMode.Location.TheDam"));
    }

    [Fact]
    public void Shipped_loot_contents_drops_real_keys_on_their_own_map()
    {
        LootContentRolls containerRolls = TestGameData.Raid.LootRolls;
        LooseItemRolls looseRolls = TestGameData.Raid.LooseRolls;
        HashSet<ItemDefinition> damKeys = [.. containerRolls.KeysFor(ResidentialTag, "GameMode.Location.TheDam")];
        HashSet<ItemDefinition> cityKeys = [.. containerRolls.KeysFor(ResidentialTag, "GameMode.Location.BuriedCity")];

        int containerKeys = 0;
        int looseKeys = 0;
        Random random = new(42);
        for (int i = 0; i < 600; i++)
        {
            LootContents rolled = containerRolls.Roll(ResidentialTag, ContainerClass, 6, PointOfInterestLootValue.Medium, random, "GameMode.Location.TheDam");
            Assert.DoesNotContain(rolled.Stacks, stack => cityKeys.Contains(stack.Item));
            if (rolled.Stacks.Any(stack => damKeys.Contains(stack.Item)))
            {
                containerKeys++;
            }

            LootStack? loose = looseRolls.Roll(LooseTableTag, PointOfInterestLootValue.Medium, random, "GameMode.Location.TheDam");
            if (loose is null)
            {
                continue;
            }

            Assert.DoesNotContain(loose.Item, cityKeys);
            if (damKeys.Contains(loose.Item))
            {
                looseKeys++;
            }
        }

        Assert.InRange(containerKeys, 1, 40);
        Assert.InRange(looseKeys, 1, 30);
    }
}
