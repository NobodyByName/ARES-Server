using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

/// <summary>Items players hold that the raid carries without gameplay of their own yet: higher qualities and augments without a frame.</summary>
public sealed class HeldItemSupportTests
{
    [Fact]
    public void A_higher_quality_ferro_is_carried_as_the_ferro_and_comes_home_with_its_quality()
    {
        long quality = TestGameData.Items.FerroI.QualityAssetIds[^1];
        RaidInventory inventory = new(TestGameData.Items, WeaponTests.WithWeapons(weapon: quality));

        ContainerItem carried = inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.Firearm1Slot]!;
        Assert.Equal(TestGameData.Items.FerroIIndex, carried.AssetIndex);
        Assert.Equal(TestGameData.Items.FerroI.AssetId, TestGameData.Items.AssetIds[TestGameData.Items.FerroIIndex]);
        InventoryItem home = inventory.CarriedHome(RaidOutcomes.Extracted).Single(item => item.Place == CarriedPlaces.MainWeapon).Item;
        Assert.Equal((carried.Id.ToString("D"), quality), (home.InstanceId, home.GameAssetId));
    }

    [Fact]
    public void An_augment_without_a_frame_is_carried_in_the_backpack_and_comes_home()
    {
        ItemDefinition augment = TestGameData.Data.Items.All.First(item => item.Category == ItemCategory.Augment
            && !TestGameData.Items.Definitions.SupportsAugment(item.AssetId));
        RaidInventory inventory = new(TestGameData.Items, InventoryTests.StandardLoadout(spareAugmentAssetId: augment.AssetId));

        Assert.Null(inventory.AugmentAssetId);
        Assert.Contains(inventory.Containers[inventory.Backpack].Items, item => item?.AssetIndex == augment.UsableIndex);
        Assert.Contains(inventory.CarriedHome(RaidOutcomes.Extracted), item => item.Place == CarriedPlaces.Backpack && item.Item.GameAssetId == augment.AssetId);
    }
}
